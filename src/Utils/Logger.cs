namespace NetworkScanner.Utils
{
  public static class Logger
  {
    private static readonly string _logFile = $"logs/scan_{DateTime.Now:yyyyMMdd_HHmmss}.log";

    static Logger()
    {
      var directory = Path.GetDirectoryName(_logFile);
      if (!Directory.Exists(directory))
        Directory.CreateDirectory(directory!);
    }

    public static void Info(string message)
    {
      WriteLog("INFO", message);
      Console.WriteLine($"[*] {message}");
    }

    public static void Success(string message)
    {
      WriteLog("SUCCESS", message);
      Console.ForegroundColor = ConsoleColor.Green;
      Console.WriteLine($"[+] {message}");
      Console.ResetColor();
    }

    public static void Warning(string message)
    {
      WriteLog("WARNING", message);
      Console.ForegroundColor = ConsoleColor.Yellow;
      Console.WriteLine($"[!] {message}");
      Console.ResetColor();
    }

    public static void Error(string message)
    {
      WriteLog("ERROR", message);
      Console.ForegroundColor = ConsoleColor.Red;
      Console.WriteLine($"[X] {message}");
      Console.ResetColor();
    }

    private static void WriteLog(string level, string message)
    {
      var logEntry = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} [{level}] {message}";
      File.AppendAllText(_logFile, logEntry + Environment.NewLine);
    }
  }
}