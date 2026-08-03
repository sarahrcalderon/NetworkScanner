using System.Net;

namespace NetworkScanner.Utils
{
  public class IPNetwork
  {
    public IPAddress NetworkAddress { get; }
    public int PrefixLength { get; }
    public IPAddress BroadcastAddress { get; }

    private IPNetwork(IPAddress networkAddress, int prefixLength)
    {
      NetworkAddress = networkAddress;
      PrefixLength = prefixLength;
      BroadcastAddress = CalculateBroadcast();
    }

    public static IPNetwork Parse(string cidrNotation)
    {
      var parts = cidrNotation.Split('/');
      if (parts.Length != 2)
        throw new ArgumentException("Formato inválido. Use: 192.168.1.0/24");

      var ipAddress = IPAddress.Parse(parts[0]);
      var prefixLength = int.Parse(parts[1]);

      return new IPNetwork(ipAddress, prefixLength);
    }

    public IEnumerable<IPAddress> ListIPAddresses()
    {
      var networkBytes = NetworkAddress.GetAddressBytes();

      for (int i = 1; i < GetTotalHosts() - 1; i++)
      {
        yield return new IPAddress(AddToBytes(networkBytes, i));
      }
    }

    private int GetTotalHosts()
    {
      return (int)Math.Pow(2, 32 - PrefixLength);
    }

    private IPAddress CalculateBroadcast()
    {
      var networkBytes = NetworkAddress.GetAddressBytes();
      var maskBytes = GetSubnetMaskBytes();

      var broadcastBytes = new byte[4];
      for (int i = 0; i < 4; i++)
      {
        broadcastBytes[i] = (byte)(networkBytes[i] | ~maskBytes[i]);
      }

      return new IPAddress(broadcastBytes);
    }

    private byte[] GetSubnetMaskBytes()
    {
      uint mask = 0xFFFFFFFF << (32 - PrefixLength);
      var bytes = BitConverter.GetBytes(IPAddress.HostToNetworkOrder((int)mask));
      return bytes.Reverse().ToArray();
    }

    private static byte[] AddToBytes(byte[] bytes, int value)
    {
      var result = new byte[4];
      var intValue = BitConverter.ToInt32(bytes.Reverse().ToArray(), 0) + value;
      return BitConverter.GetBytes(intValue).Reverse().ToArray();
    }
  }
}