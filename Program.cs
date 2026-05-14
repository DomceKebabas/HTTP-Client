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

byte[] responseBytes = chunks.ToArray();

int headerEnd = 0;
for (int i = 0; i < responseBytes.Length - 3; i++)
{
    if (responseBytes[i] == '\r' && responseBytes[i+1 ] == '\n' && responseBytes[i+2 ] == '\r' && responseBytes[i+3] == '\n')
    {
        headerEnd = i + 4;
        break;
    }
}

string headers = Encoding.UTF8.GetString(responseBytes[..headerEnd]);
Console.WriteLine(headers);

byte[] body = responseBytes[headerEnd..];

Console.Write("enter output file path: ");
string filePath = Console.ReadLine()!;
File.WriteAllBytes(filePath, body);
Console.WriteLine($"saved to {filePath}");