using System.Net;
using System.Net.Sockets;
using System.Text;

TcpListener server = new TcpListener(IPAddress.Any, 6379);
server.Start();

while (true)
{
    var client = await server.AcceptSocketAsync();
    await HandleClientAsync(client);
}

async Task HandleClientAsync(Socket client)
{
    while (client.Connected)
    {
        byte[] buffer = new byte[1024];
        int bytesRead = await client.ReceiveAsync(buffer);

        if (bytesRead <= 0) continue;

        await client.SendAsync(Encoding.UTF8.GetBytes("+PONG\r\n"));

    }

    client.Shutdown(SocketShutdown.Both);
    client.Close();
}


