namespace NetworkScanner.Models
{
  public class PortInfo
  {
    public int Port { get; set; }
    public string Protocol { get; set; } = "TCP";
    public string Service { get; set; } = "Unknown";
    public string State { get; set; } = "open";
    public string? Banner { get; set; }
    public string? Version { get; set; }

    public static readonly Dictionary<int, string> WellKnownPorts = new()
        {
            { 20, "FTP-Data" },
            { 21, "FTP" },
            { 22, "SSH" },
            { 23, "Telnet" },
            { 25, "SMTP" },
            { 53, "DNS" },
            { 80, "HTTP" },
            { 110, "POP3" },
            { 111, "RPC" },
            { 135, "MSRPC" },
            { 139, "NetBIOS" },
            { 143, "IMAP" },
            { 443, "HTTPS" },
            { 445, "SMB" },
            { 993, "IMAPS" },
            { 995, "POP3S" },
            { 1723, "PPTP" },
            { 3306, "MySQL" },
            { 3389, "RDP" },
            { 5432, "PostgreSQL" },
            { 5900, "VNC" },
            { 6379, "Redis" },
            { 8080, "HTTP-Alt" },
            { 8443, "HTTPS-Alt" },
            { 27017, "MongoDB" }
        };

    public static string GetServiceName(int port)
    {
      return WellKnownPorts.TryGetValue(port, out var name) ? name : "Unknown";
    }
  }
}