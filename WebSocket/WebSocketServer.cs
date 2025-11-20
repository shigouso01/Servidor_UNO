using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Net.WebSockets;

namespace UNO_Server.WebSocket
{
    public class WebSocketServer
    {
        private readonly HttpListener _listener;
        private readonly List<ClientConnection> _clients = new();

        public WebSocketServer(string url)
        {
            _listener = new HttpListener();
            _listener.Prefixes.Add(url);
        }

        public async Task StartAsync()
        {
            _listener.Start();
            Console.WriteLine("Servidor WebSocket corriendo...");

            while (true)
            {
                var context = await _listener.GetContextAsync();

                if (context.Request.IsWebSocketRequest)
                {
                    var wsContext = await context.AcceptWebSocketAsync(null);
                    var connection = new ClientConnection(wsContext.WebSocket);

                    _clients.Add(connection);
                    Console.WriteLine("Nuevo cliente conectado.");

                    _ = HandleClientAsync(connection);
                }
                else
                {
                    context.Response.StatusCode = 400;
                    context.Response.Close();
                }
            }
        }

        private async Task HandleClientAsync(ClientConnection client)
        {
            await client.ListenAsync(async (msg) =>
            {
                Console.WriteLine($"Mensaje recibido: {msg}");

                foreach (var c in _clients)
                    await c.SendAsync(msg); // broadcast

            });
        }
    }
}
