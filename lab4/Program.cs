// Oprogramowanie komunikacyjne dla Internetu Rzeczy, lab 4 (cwiczenie 5): komunikacja multicastowa IPv6
// Juliusz Radziszewski, nr indeksu 000000

using System.Net;
using System.Net.Sockets;
using System.Text;

const string INDEX = "000000";
int port = 40000 + int.Parse(INDEX[^3..]);
string iface = args.Length > 0 ? args[0] : "eth0";
string name = args.Length > 1 ? args[1] : $"{INDEX}@{Dns.GetHostName()}";

var group = IPAddress.Parse($"ff12::1:{INDEX[^4..]}%{iface}");
int ifindex = (int)group.ScopeId;
var groupEP = new IPEndPoint(group, port);

using var udp = new UdpClient(AddressFamily.InterNetworkV6);
udp.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true);
udp.Client.Bind(new IPEndPoint(IPAddress.IPv6Any, port));
udp.Client.SetSocketOption(SocketOptionLevel.IPv6, SocketOptionName.MulticastInterface, ifindex);
udp.JoinMulticastGroup(ifindex, group);
udp.Client.ReceiveTimeout = 1000;
Console.WriteLine($"Joined multicast group {group} on port {port}, Ctrl+C to end");

bool running = true;
Console.CancelKeyPress += (_, e) => { e.Cancel = true; running = false; };

var sender = Task.Run(() =>
{
    while (running)
    {
        string text = $"{name} {DateTime.Now:yyyy-MM-dd HH:mm:ss}";
        byte[] data = Encoding.UTF8.GetBytes(text);
        udp.Send(data, data.Length, groupEP);
        Console.WriteLine($"Sent to {groupEP}: {text}");
        Thread.Sleep(2000);
    }
});

while (running)
{
    try
    {
        var remote = new IPEndPoint(IPAddress.IPv6Any, 0);
        byte[] data = udp.Receive(ref remote);
        Console.WriteLine($"Received from {remote}: {Encoding.UTF8.GetString(data)}");
    }
    catch (SocketException)
    {
    }
}

sender.Wait();
udp.DropMulticastGroup(group, ifindex);
Console.WriteLine($"Left multicast group {group}");
