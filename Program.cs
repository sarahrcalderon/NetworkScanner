using NetworkScanner.Models;
using NetworkScanner.Scanner;
using NetworkScanner.Services;

namespace NetworkScanner
{
  class Program
  {
    [STAThread]
    static async Task Main(string[] args)
    {
      string network = "192.168.1.0/24";
      int timeout = 2000;
      int maxThreads = 100;

      for (int i = 0; i < args.Length; i++)
      {
        if (args[i] == "--network" && i + 1 < args.Length)
          network = args[++i];
        else if (args[i] == "--timeout" && i + 1 < args.Length)
          timeout = int.Parse(args[++i]);
        else if (args[i] == "--threads" && i + 1 < args.Length)
          maxThreads = int.Parse(args[++i]);
        else if (args[i] == "--help" || args[i] == "-h")
        {
          ShowHelp();
          return;
        }
      }

      try
      {
        var scanner = new NetworkScanner.Scanner.NetworkScanner(timeout, maxThreads);
        var results = await scanner.ScanAsync(network);

        ApplicationConfiguration.Initialize();
        Application.Run(new NetworkScanner.UI.Form1(results));
      }
      catch (Exception ex)
      {
        MessageBox.Show(ex.Message, "NetworkScanner", MessageBoxButtons.OK, MessageBoxIcon.Error);
      }
    }

    static void ShowHelp()
    {
      Console.WriteLine(@"
Uso: dotnet run -- [opções]

Opções:
  --network <CIDR>    Rede para escanear (ex: 192.168.1.0/24)
  --timeout <ms>      Timeout em milissegundos (padrão: 2000)
  --threads <n>       Número de threads (padrão: 100)
  --help, -h          Mostra esta ajuda

Exemplos:
  dotnet run -- --network 192.168.0.0/24
  dotnet run -- --network 10.0.0.0/24 --timeout 1000 --threads 50
            ");
    }
  }
}