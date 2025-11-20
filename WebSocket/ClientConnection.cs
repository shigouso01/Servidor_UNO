using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.WebSockets;
using System.Text;
using System.Threading.Tasks;
using ElWebSocket = System.Net.WebSockets.WebSocket;


namespace UNO_Server.WebSocket
{
    public class ClientConnection
    {
        private readonly ElWebSocket _socket;

        public ClientConnection(ElWebSocket socket)
        {
            _socket = socket;
        }

        public async Task ListenAsync(Func<string, Task> onMessage)
        {
            var buffer = new byte[1024];

            while (_socket.State == WebSocketState.Open)
            {
                var result = await _socket.ReceiveAsync(buffer, CancellationToken.None);

                if (result.MessageType == WebSocketMessageType.Close)
                {
                    await _socket.CloseAsync(WebSocketCloseStatus.NormalClosure, "", CancellationToken.None);
                    break;
                }

                var msg = Encoding.UTF8.GetString(buffer, 0, result.Count);
                await onMessage(msg);
            }
        }

        public async Task SendAsync(string message)
        {
            var bytes = Encoding.UTF8.GetBytes(message);
            await _socket.SendAsync(bytes, WebSocketMessageType.Text, true, CancellationToken.None);
        }
    }
}