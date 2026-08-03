using System.Text;
using NetworkScanner.Models;
using Newtonsoft.Json;

namespace NetworkScanner.Services
{
  public class ReportGenerator
  {
    private readonly List<ScanResult> _results;

    public ReportGenerator(List<ScanResult> results)
    {
      _results = results;
    }

    public void DisplaySummary()
    {
      var totalHosts = _results.Count;
      var totalOpenPorts = _results.Sum(r => r.OpenPorts?.Count ?? 0);
      var hostsWithOpenPorts = _results.Count(r => r.HasOpenPorts);

      Console.WriteLine("\nRESUMO DO SCAN");
      Console.WriteLine("═" + new string('═', 40));
      Console.WriteLine($"Total de Hosts Escaneados: {totalHosts}");
      Console.WriteLine($"Hosts com Portas Abertas: {hostsWithOpenPorts}");
      Console.WriteLine($"Total de Portas Abertas:  {totalOpenPorts}");
      Console.WriteLine($"Hosts Inativos:           {totalHosts - hostsWithOpenPorts}");
      Console.WriteLine("═" + new string('═', 40));
    }

    public void DisplayOpenPorts()
    {
      if (!_results.Any())
      {
        Console.WriteLine("Nenhum resultado disponível.");
        return;
      }

      Console.WriteLine("\nPORTAS ABERTAS ENCONTRADAS");
      Console.WriteLine("═" + new string('═', 80));
      Console.WriteLine($"{"IP",-20} {"Porta",-8} {"Serviço",-15} {"Banner",-30}");
      Console.WriteLine(new string('-', 80));

      foreach (var result in _results.Where(r => r.HasOpenPorts))
      {
        foreach (var port in result.OpenPorts)
        {
          var banner = port.Banner?.Length > 30
              ? port.Banner.Substring(0, 27) + "..."
              : port.Banner ?? "-";

          Console.WriteLine($"{result.IpAddress,-20} {port.Port,-8} {port.Service,-15} {banner,-30}");
        }
      }
      Console.WriteLine("═" + new string('═', 80));
    }

    public void ExportToCsv(string? filename = null)
    {
      filename ??= $"reports/scan_{DateTime.Now:yyyyMMdd_HHmmss}.csv";

      var directory = Path.GetDirectoryName(filename);
      if (!Directory.Exists(directory))
        Directory.CreateDirectory(directory!);

      using var writer = new StreamWriter(filename);

      writer.WriteLine("IP,Hostname,Porta,Serviço,Protocolo,Banner");

      foreach (var result in _results)
      {
        if (result.HasOpenPorts)
        {
          foreach (var port in result.OpenPorts)
          {
            writer.WriteLine($"{result.IpAddress},{result.Hostname},{port.Port},{port.Service},{port.Protocol},{port.Banner ?? ""}");
          }
        }
      }

      Console.WriteLine($"[+] Relatório CSV salvo em: {filename}");
    }

    public void ExportToJson(string? filename = null)
    {
      filename ??= $"reports/scan_{DateTime.Now:yyyyMMdd_HHmmss}.json";

      var directory = Path.GetDirectoryName(filename);
      if (!Directory.Exists(directory))
        Directory.CreateDirectory(directory!);

      var json = JsonConvert.SerializeObject(_results, Formatting.Indented);
      File.WriteAllText(filename, json);

      Console.WriteLine($"[+] Relatório JSON salvo em: {filename}");
    }

    public void ExportToHtml(string? filename = null)
    {
      filename ??= $"reports/scan_{DateTime.Now:yyyyMMdd_HHmmss}.html";

      var directory = Path.GetDirectoryName(filename);
      if (!Directory.Exists(directory))
        Directory.CreateDirectory(directory!);

      var html = GenerateHtml();
      File.WriteAllText(filename, html);

      Console.WriteLine($"[+] Relatório HTML salvo em: {filename}");
    }

    private string GenerateHtml()
    {
      var sb = new StringBuilder();

      sb.AppendLine(@"
<!DOCTYPE html>
<html>
<head>
    <meta charset='UTF-8'>
    <title>Relatório de Scan de Rede</title>
    <style>
        body { font-family: 'Segoe UI', Arial, sans-serif; margin: 40px; background: #f5f7fa; }
        .container { max-width: 1200px; margin: 0 auto; }
        .header { background: linear-gradient(135deg, #667eea 0%, #764ba2 100%); 
                  color: white; padding: 30px; border-radius: 10px; }
        .stats { display: grid; grid-template-columns: repeat(4, 1fr); gap: 20px; margin: 20px 0; }
        .stat-card { background: white; padding: 20px; border-radius: 10px; 
                     box-shadow: 0 2px 10px rgba(0,0,0,0.1); text-align: center; }
        .stat-number { font-size: 2.5em; font-weight: bold; color: #667eea; }
        .stat-label { color: #7f8c8d; margin-top: 5px; }
        table { width: 100%; border-collapse: collapse; background: white; 
                border-radius: 10px; overflow: hidden; box-shadow: 0 2px 10px rgba(0,0,0,0.1); }
        th { background: #667eea; color: white; padding: 12px; text-align: left; }
        td { padding: 12px; border-bottom: 1px solid #ecf0f1; }
        .badge { display: inline-block; padding: 3px 10px; border-radius: 20px; 
                 font-size: 0.8em; font-weight: bold; }
        .badge-open { background: #d4edda; color: #155724; }
        .badge-closed { background: #f8d7da; color: #721c24; }
    </style>
</head>
<body>
    <div class='container'>");

      sb.AppendLine($@"
        <div class='header'>
            <h1>Relatório de Scan de Rede</h1>
            <p>Gerado em: {DateTime.Now:dd/MM/yyyy HH:mm:ss}</p>
        </div>");

      sb.AppendLine(@"<div class='stats'>");
      sb.AppendLine($@"
        <div class='stat-card'>
            <div class='stat-number'>{_results.Count}</div>
            <div class='stat-label'>Total de Hosts</div>
        </div>
        <div class='stat-card'>
            <div class='stat-number'>{_results.Count(r => r.HasOpenPorts)}</div>
            <div class='stat-label'>Hosts com Portas Abertas</div>
        </div>
        <div class='stat-card'>
            <div class='stat-number'>{_results.Sum(r => r.OpenPorts?.Count ?? 0)}</div>
            <div class='stat-label'>Total de Portas Abertas</div>
        </div>
        <div class='stat-card'>
            <div class='stat-number'>{_results.Count(r => !r.HasOpenPorts)}</div>
            <div class='stat-label'>Hosts Inativos</div>
        </div>
    </div>");

      sb.AppendLine(@"
        <h2>Detalhamento dos Hosts</h2>
        <table>
            <tr>
                <th>IP</th>
                <th>Hostname</th>
                <th>Portas Abertas</th>
                <th>Serviços</th>
            </tr>");

      foreach (var result in _results.Where(r => r.HasOpenPorts))
      {
        var services = string.Join(", ", result.OpenPorts.Select(p =>
            $"{p.Port} ({p.Service})"));

        sb.AppendLine($@"
            <tr>
                <td><strong>{result.IpAddress}</strong></td>
                <td>{result.Hostname}</td>
                <td><span class='badge badge-open'>{result.OpenPorts?.Count ?? 0}</span></td>
                <td>{services}</td>
            </tr>");
      }

      sb.AppendLine(@"
        </table>
        
        <h2>Detalhamento das Portas</h2>
        <table>
            <tr>
                <th>IP</th>
                <th>Porta</th>
                <th>Serviço</th>
                <th>Banner</th>
            </tr>");

      foreach (var result in _results.Where(r => r.HasOpenPorts))
      {
        foreach (var port in result.OpenPorts)
        {
          sb.AppendLine($@"
            <tr>
                <td>{result.IpAddress}</td>
                <td>{port.Port}</td>
                <td>{port.Service}</td>
                <td>{port.Banner ?? "-"}</td>
            </tr>");
        }
      }

      sb.AppendLine(@"</table></div></body></html>");

      return sb.ToString();
    }
  }
}