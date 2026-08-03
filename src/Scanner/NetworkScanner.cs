using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Collections.Concurrent;
using NetworkScanner.Models;
using NetworkScanner.Utils;
using IPNetwork = NetworkScanner.Utils.IPNetwork;

namespace NetworkScanner.Scanner
{
  public class NetworkScanner
  {
    private readonly int _timeout;
    private readonly int _maxThreads;
    private readonly object _lockObject = new();

    public NetworkScanner(int timeout = 2000, int maxThreads = 100)
    {
      _timeout = timeout;
      _maxThreads = maxThreads;
    }

    public async Task<List<ScanResult>> ScanAsync(string networkCidr)
    {
      var network = IPNetwork.Parse(networkCidr);
      var hosts = network.ListIPAddresses().ToList();

      Console.WriteLine($"[*] Iniciando scan na rede {networkCidr}");
      Console.WriteLine($"[*] Total de hosts: {hosts.Count}");
      Console.WriteLine($"[*] Timeout: {_timeout}ms");
      Console.WriteLine($"[*] Threads: {_maxThreads}\n");

      var stopwatch = System.Diagnostics.Stopwatch.StartNew();

      Console.WriteLine("[+] Fase 1: Descobrindo hosts ativos...");
      var scanResults = await DiscoverHostResultsAsync(hosts);
      var activeHosts = scanResults.Where(result => result.IsAlive).ToList();

      Console.WriteLine($"\n[+] Hosts ativos encontrados: {activeHosts.Count}");

      if (!activeHosts.Any())
      {
        Console.WriteLine("[!] Nenhum host ativo encontrado.");
        return scanResults;
      }

      Console.WriteLine("\n[+] Fase 2: Escaneando portas...");
      await ScanPortsAsync(activeHosts);

      stopwatch.Stop();
      Console.WriteLine($"\n[+] Scan concluído em {stopwatch.Elapsed.TotalSeconds:F2} segundos");

      return scanResults;
    }

    private async Task<List<ScanResult>> DiscoverHostResultsAsync(List<IPAddress> hosts)
    {
      var scanResults = new ConcurrentBag<ScanResult>();
      var tasks = new List<Task>();
      var semaphore = new SemaphoreSlim(_maxThreads);

      foreach (var host in hosts)
      {
        await semaphore.WaitAsync();
        tasks.Add(Task.Run(async () =>
        {
          var result = new ScanResult
          {
            IpAddress = host,
            Hostname = host.ToString(),
            OperatingSystem = "Unknown"
          };

          try
          {
            if (await IsHostAliveAsync(host, result))
            {
              Console.WriteLine($"  [+] Host ativo: {host}");
            }
          }
          finally
          {
            scanResults.Add(result);
            semaphore.Release();
          }
        }));
      }

      await Task.WhenAll(tasks);
      return scanResults
        .OrderBy(result => result.IpAddress?.ToString())
        .ToList();
    }

    private async Task<bool> IsHostAliveAsync(IPAddress ip, ScanResult result)
    {
      try
      {
        using var ping = new Ping();
        var reply = await ping.SendPingAsync(ip, _timeout);

        result.IsAlive = reply.Status == IPStatus.Success;
        result.PingTime = reply.Status == IPStatus.Success ? reply.RoundtripTime : 0;

        if (result.IsAlive)
        {
          try
          {
            var hostEntry = await Dns.GetHostEntryAsync(ip);
            result.Hostname = hostEntry.HostName;
          }
          catch
          {
            result.Hostname = ip.ToString();
          }
        }

        return result.IsAlive;
      }
      catch
      {
        result.IsAlive = false;
        return false;
      }
    }

    private async Task ScanPortsAsync(List<ScanResult> hosts)
    {
      var tasks = new List<Task>();
      var semaphore = new SemaphoreSlim(_maxThreads);

      foreach (var host in hosts)
      {
        await semaphore.WaitAsync();
        tasks.Add(Task.Run(async () =>
        {
          try
          {
            await ScanHostAsync(host);
          }
          finally
          {
            semaphore.Release();
          }
        }));
      }

      await Task.WhenAll(tasks);
    }

    private async Task ScanHostAsync(ScanResult result)
    {
      var ip = result.IpAddress!;
      result.IsAlive = true;
      result.Hostname = string.IsNullOrWhiteSpace(result.Hostname) ? ip.ToString() : result.Hostname;

      var ports = new[] { 21, 22, 23, 25, 53, 80, 110, 111, 135, 139, 143,
                               443, 445, 993, 995, 1723, 3306, 3389, 5432, 5900,
                               6379, 8080, 8443, 27017 };

      var openPorts = new List<PortInfo>();
      var tasks = new List<Task>();
      var semaphore = new SemaphoreSlim(20);

      foreach (var port in ports)
      {
        await semaphore.WaitAsync();
        tasks.Add(Task.Run(async () =>
        {
          try
          {
            var portInfo = await ScanPortAsync(ip, port);
            if (portInfo != null && portInfo.State == "open")
            {
              lock (_lockObject)
              {
                openPorts.Add(portInfo);
                Console.WriteLine($"    [+] {ip}:{port} ({portInfo.Service}) - ABERTA");
              }
            }
          }
          finally
          {
            semaphore.Release();
          }
        }));
      }

      await Task.WhenAll(tasks);
      result.OpenPorts = openPorts;
    }

    private async Task<PortInfo?> ScanPortAsync(IPAddress ip, int port)
    {
      try
      {
        using var tcpClient = new TcpClient();
        var connectTask = tcpClient.ConnectAsync(ip, port);

        if (await Task.WhenAny(connectTask, Task.Delay(_timeout)) == connectTask)
        {
          if (tcpClient.Connected)
          {
            var portInfo = new PortInfo
            {
              Port = port,
              Service = PortInfo.GetServiceName(port),
              State = "open"
            };

            try
            {
              using var stream = tcpClient.GetStream();
              stream.ReadTimeout = 1000;
              if (stream.CanRead)
              {
                var buffer = new byte[256];
                var bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
                if (bytesRead > 0)
                {
                  portInfo.Banner = System.Text.Encoding.ASCII.GetString(buffer, 0, bytesRead)
                      .Trim('\0', ' ');
                }
              }
            }
            catch { }

            tcpClient.Close();
            return portInfo;
          }
        }
      }
      catch (SocketException)
      {
      }
      catch (Exception)
      {
      }

      return null;
    }
  }
}