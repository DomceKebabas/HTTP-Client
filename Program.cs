using System.Net.Sockets;
using System.Text;

Console.Write("enter host: ");
string host = Console.ReadLine()!;

Console.Write("enter port: ");
int port = int.Parse(Console.ReadLine()!);

Console.Write("enter path: ");
string path = Console.ReadLine()!;

if (!path.StartsWith("/"))
    path = "/" + path;

byte[] request = Encoding.ASCII.GetBytes(
    $"GET {path} HTTP/1.1\r\n" +
    $"Host: {host}\r\n" +
    "Connection: close\r\n" +
    "\r\n"
);

using TcpClient client = new TcpClient(host, port);
using NetworkStream stream = client.GetStream();

stream.Write(request, 0, request.Length);
stream.Flush();

List<byte> chunks = new();
byte[] buffer = new byte[1024];

while (true)
{
    int bytesRead = stream.Read(buffer, 0, buffer.Length);
    if (bytesRead == 0)
        break;
    chunks.AddRange(buffer[..bytesRead]);
}

string response = Encoding.UTF8.GetString(chunks.ToArray());
Console.WriteLine(response);

Console.Write("enter output file path: ");
string filePath = Console.ReadLine()!;
File.WriteAllText(filePath, response);
Console.WriteLine($"saved to {filePath}");