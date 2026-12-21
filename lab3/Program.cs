// Oprogramowanie komunikacyjne dla Internetu Rzeczy, lab 3 (cwiczenie 4): komunikacja unicastowa IPv6, TCP i UDP
// Juliusz Radziszewski, nr indeksu 000000

using System.Net;
using System.Net.Sockets;
using System.Text;

const string INDEX = "000000";
int port = 40000 + int.Parse(INDEX[^3..]);

string mode = args.Length > 0 ? args[0] : "";
string message = args.Length > 2 ? args[2] : $"Hello from {INDEX}";

switch (mode)
{
    case "tcp-server": TcpServer(); break;
    case "udp-server": UdpServer(); break;
    case "tcp-client" when args.Length > 1: TcpClientRun(args[1]); break;
    case "udp-client" when args.Length > 1: UdpClientRun(args[1]); break;
    default:
        Console.WriteLine("Usage: dotnet run -- tcp-server | udp-server | tcp-client <address> [message] | udp-client <address> [message]");
        break;
}

string Echo(string data, EndPoint from, string to) =>
    $"Echo: {data} | from {from} to {to} | {DateTime.Now:yyyy-MM-dd HH:mm:ss}";

string ReadAll(NetworkStream stream)
{
    var buffer = new MemoryStream();
    stream.CopyTo(buffer);
    return Encoding.UTF8.GetString(buffer.ToArray());
}

void TcpServer()
{
    var listener = new TcpListener(IPAddress.IPv6Any, port);
    listener.Server.DualMode = true;
    listener.Start();
    Console.WriteLine($"TCP server listening on port {port}");

    while (true)
    {
        using var client = listener.AcceptTcpClient();
        var remote = client.Client.RemoteEndPoint!;
        try
        {
            var stream = client.GetStream();
            string data = ReadAll(stream);
            Console.WriteLine($"Received from {remote}: {data}");
            stream.Write(Encoding.UTF8.GetBytes(Echo(data, remote, client.Client.LocalEndPoint!.ToString()!)));
        }
        catch (IOException)
        {
            Console.WriteLine($"Connection lost: {remote}");
        }
    }
}

void TcpClientRun(string host)
{
    var address = Dns.GetHostAddresses(host)[0];
    using var client = new TcpClient(address.AddressFamily);
    client.Connect(address, port);
    var server = client.Client.RemoteEndPoint;
    var stream = client.GetStream();
    stream.Write(Encoding.UTF8.GetBytes(message));
    client.Client.Shutdown(SocketShutdown.Send);
    Console.WriteLine($"Sent to {server}: {message}");
    Console.WriteLine($"Received from {server}: {ReadAll(stream)}");
}

void UdpServer()
{
    using var socket = new Socket(AddressFamily.InterNetworkV6, SocketType.Dgram, ProtocolType.Udp);
    socket.DualMode = true;
    socket.SetSocketOption(SocketOptionLevel.IPv6, SocketOptionName.PacketInformation, true);
    socket.Bind(new IPEndPoint(IPAddress.IPv6Any, port));
    Console.WriteLine($"UDP server listening on port {port}");

    byte[] buffer = new byte[65535];
    while (true)
    {
        EndPoint remote = new IPEndPoint(IPAddress.IPv6Any, 0);
        var flags = SocketFlags.None;
        int size;
        IPPacketInformation info;
        try
        {
            size = socket.ReceiveMessageFrom(buffer, 0, buffer.Length, ref flags, ref remote, out info);
        }
        catch (SocketException)
        {
            continue;
        }
        string data = Encoding.UTF8.GetString(buffer, 0, size);
        Console.WriteLine($"Received from {remote}: {data}");
        socket.SendTo(Encoding.UTF8.GetBytes(Echo(data, remote, $"[{info.Address}]:{port}")), remote);
    }
}

void UdpClientRun(string host)
{
    var address = Dns.GetHostAddresses(host)[0];
    using var client = new UdpClient(address.AddressFamily);
    client.Client.ReceiveTimeout = 2000;
    client.Connect(address, port);
    byte[] data = Encoding.UTF8.GetBytes(message);
    client.Send(data, data.Length);
    Console.WriteLine($"Sent to {client.Client.RemoteEndPoint}: {message}");

    try
    {
        var remote = new IPEndPoint(IPAddress.IPv6Any, 0);
        byte[] reply = client.Receive(ref remote);
        Console.WriteLine($"Received from {remote}: {Encoding.UTF8.GetString(reply)}");
    }
    catch (SocketException)
    {
        Console.WriteLine("No reply");
    }
}
