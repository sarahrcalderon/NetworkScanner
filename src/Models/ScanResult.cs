using System.Net;

namespace NetworkScanner.Models
{
  public class ScanResult
  {
    public IPAddress? IpAddress { get; set; }
    public string Hostname { get; set; } = string.Empty;
    public bool IsAlive { get; set; }
    public long PingTime { get; set; }
    public List<PortInfo> OpenPorts { get; set; } = new();
    public DateTime ScanTime { get; set; } = DateTime.Now;
    public string OperatingSystem { get; set; } = "Unknown";

    public int OpenPortCount => OpenPorts?.Count ?? 0;
    public bool HasOpenPorts => OpenPorts != null && OpenPorts.Any();

    public override string ToString()
    {
      return $"{IpAddress} - {OpenPortCount} portas abertas";
    }
  }
}