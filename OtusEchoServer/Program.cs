using System;
using System.Net;
using System.IO;
using System.Net.Sockets;
using System.Text;

int port = 9000;
int maxClients = 10;

var serverSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
serverSocket.Bind(new IPEndPoint(IPAddress.Any, port));
serverSocket.Listen(maxClients);

Console.WriteLine("EchoServer start listening on port " + port);

var clients = new List<Socket>();

while (true)
{
    var clientSocket = await serverSocket.AcceptAsync();
    clientSocket.NoDelay = true;
    clients.Add(clientSocket);
    Console.WriteLine($"Client {clientSocket.RemoteEndPoint} accepted");
    Task.Run(async () => { await ProcessClientSocketAsync(clientSocket); });
}

async Task ProcessClientSocketAsync(Socket socket)
{
    while (true)
    {
        Console.WriteLine($"{Thread.CurrentThread.ManagedThreadId} Read client socket {socket.RemoteEndPoint}");
        
        var buffer = new byte[4096];
        int n = await socket.ReceiveAsync(buffer);
    
        var clientMessage = Encoding.UTF8.GetString(buffer, 0, n);
        
        Console.WriteLine($"{Thread.CurrentThread.ManagedThreadId} Client {socket.RemoteEndPoint} send: {clientMessage}");

        var serverMessage = $"{clientMessage} processed at {DateTime.Now}";

        foreach (var c in clients)
        {
            if (c == socket || c == serverSocket)
            {
                continue;
            }
            await c.SendAsync(Encoding.UTF8.GetBytes(serverMessage));
        }
        
    }
}