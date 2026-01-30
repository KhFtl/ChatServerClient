namespace Server
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            Console.Title = "Чат сервер";
            var config = ServerConfig.LoadOrAsk();
            var server = new Server();
            if (config != null)
            {
                await server.StartAsync(config.IpAdress, config.Port);
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Щось пішло не так с конфігурацією, видаліть файл конфігурації");
                Console.ResetColor();
            }
        }
    }
}
