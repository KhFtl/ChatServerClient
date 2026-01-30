using System.Net.Sockets;
using System.Text;

namespace Server
{
    public class ClientHandler
    {
        public string? UserName { get; private set; }
        public TcpClient Client { get; }
        private StreamReader? _reader;
        private StreamWriter? _writer;
        private Server _server;
        public ClientHandler(TcpClient client, Server server)
        {
            Client = client;
            _server = server;
        }
        public async Task ProcessAsync()
        {
            try
            {
                var stream = Client.GetStream();
                _reader = new StreamReader(stream, Encoding.UTF8);
                _writer = new StreamWriter(stream, Encoding.UTF8) { AutoFlush = true };
                await SendMessageAsync("Введіть ваш нікнейм: ");
                UserName = await _reader.ReadLineAsync() ?? $"Користувач{new Random().Next(1000, 1000000)}";
                if (_server.IsBanned(UserName))
                {
                    await SendMessageAsync("Ви забанені на цьому сервері.");
                    Client.Close();
                    return;
                }
                _server.RegisterClient(UserName, this);
                _server.BroadcastMessage($"[Server]: {UserName} приєднався до чату.", this);
                Console.WriteLine($"{UserName} під'єднався");
                while (true)
                {
                    string? message = await _reader.ReadLineAsync();
                    if (message == null) break; // Клієнт відключився
                    {
                        Console.WriteLine($"[{UserName}]: {message}");
                        _server.BroadcastMessage($"[{UserName}]: {message}", this);
                    }
                }
            }
            //catch (Exception ex)
            //{
            //    Console.ForegroundColor = ConsoleColor.Red;
            //    Console.WriteLine($"Помилка з клієнтом {UserName}: {ex.Message}");
            //    Console.ResetColor();
            //}
            finally
            {
                _server.RemoveClient(this);
                Client.Close();
            }
        }

        public async Task SendMessageAsync(string message)
        {
            if (Client.Connected && _writer != null)
            {
                await _writer.WriteLineAsync(message);
            }
        }
    }
}
