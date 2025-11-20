using UNO_Server.WebSocket;
class Program
{
    static async Task Main(string[] args)
    {
        Console.WriteLine("Servidor UNO iniciando...");
        var server = new WebSocketServer("http://localhost:5000/ws/");
        await server.StartAsync();
    }
}

