using System;
using System.Net;
using System.IO;
using System.Net.Sockets;
using System.Text;

int port = 9000;
var client = new TcpClient("127.0.0.1", port);
var stream = client.GetStream();
var reader = new StreamReader(stream, Encoding.UTF8);
var writer = new StreamWriter(stream, Encoding.UTF8) { AutoFlush = true };

var t = new Thread(() =>
{
    while (true)
    {
        Console.WriteLine(reader.ReadLine());
    }
});
t.Start();

while (true)
{
    Console.Write("> ");
    var userInput = Console.ReadLine();
    writer.WriteLine(userInput);
}