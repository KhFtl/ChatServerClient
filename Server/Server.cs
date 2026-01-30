using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;

namespace Server
{
    public class Server
    {
        private TcpListener? _listener;
        private ConcurrentDictionary<string, ClientHandler> _clients = new ConcurrentDictionary<string, ClientHandler>();
        private HashSet<string> _bannedUsers = new HashSet<string>();

        public async Task StartAsync(string ip, int port)
        {
            _listener = new TcpListener(IPAddress.Parse(ip), port);
            _listener.Start();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Сервер запущено на {ip}:{port}");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("Адмін команди: /list, /kick <name>, /ban <name>, /unban <name>");
            Console.ResetColor();
            _ = AcceptClientAsync();
            await ReadAdminCommands();
        }

        private async Task AcceptClientAsync()
        {
            while (true)
            {
                var tcpClient = await _listener!.AcceptTcpClientAsync();
                var clientHandler = new ClientHandler(tcpClient, this);
                _ = clientHandler.ProcessAsync(); //патерн "Fire and Forget" (Запустив і забув)
            }
        }

        private async Task ReadAdminCommands()
        {
            while (true)
            {
                string? cmd = await Task.Run(() => Console.ReadLine());
                if (string.IsNullOrWhiteSpace(cmd))
                {
                    continue;
                }
                string[] parts = cmd.Split(' ');
                string command = parts[0].ToLower();
                string targetUser = parts.Length > 1 ? parts[1] : string.Empty;
                switch (command)
                {
                    case "/kick":
                        KickUser(targetUser);
                        break;
                    case "/ban":
                        BanUser(targetUser);
                        break;
                    case "/unban":
                        if (_bannedUsers.Remove(targetUser))
                        {
                            Console.WriteLine($"Користувача {targetUser} розбанено");
                        }
                        break;
                    case "/list":
                        Console.WriteLine($"Підключені користувачі: {_clients.Count}");
                        if (_clients.Count == 0)
                        {
                            Console.WriteLine("В чаті нікого не має :(");
                        }
                        else
                        {
                            foreach (var user in _clients.Keys)
                            {
                                Console.WriteLine($"- {user}");
                            }
                        }
                        break;
                    default:
                        BroadcastMessage($"[Admin]: {cmd}", null);
                        break;
                }
            }
        }

        private void BanUser(string targetUser)
        {
            _bannedUsers.Add(targetUser);
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine($"Користувача {targetUser} додано до чорного списку.");
            Console.ResetColor();
            KickUser(targetUser);
        }

        private void KickUser(string targetUser)
        {
            if (_clients.TryGetValue(targetUser, out var client))
            { 
                _ = client.SendMessageAsync("[Server]: Ви були кікнуті з сервера адміністратором.");
                client.Client.Close();
                Console.ForegroundColor = ConsoleColor.Magenta;
                Console.WriteLine($"Користувача {targetUser} було кікнуто з сервера.");
                Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"Користувача {targetUser} не знайдено серед підключених.");
                Console.ResetColor();
            }
        }

        public void BroadcastMessage(string message, ClientHandler? clientHandler)
        {
            foreach (var client in _clients.Values)
            {
                //if (client != clientHandler) //Не віправляти самому собі
                //{
                    _ = client.SendMessageAsync(message);
                //}
            }
        }

        public bool IsBanned(string userName)
        {
            return _bannedUsers.Contains(userName);
        }

        public void RemoveClient(ClientHandler clientHandler)
        {
            if (!string.IsNullOrEmpty(clientHandler.UserName))
            {
                _clients.TryRemove(clientHandler.UserName, out _);
                BroadcastMessage($"[Server]: {clientHandler.UserName} покинув чат.", null);
                Console.ForegroundColor = ConsoleColor.Magenta;
                Console.WriteLine($"{clientHandler.UserName} відключився");
                Console.ResetColor();
            }
        }

        public bool RegisterClient(string userName, ClientHandler clientHandler)
        {
            return _clients.TryAdd(userName, clientHandler);
        }
    }
}
