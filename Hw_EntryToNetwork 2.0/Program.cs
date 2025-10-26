using System.Net.Sockets;
using System.Net;
using System.Text;

namespace Hw_EntryToNetwork_2._0
{
    internal class Program
    {
        static List<string> messages = new List<string>();

        static async Task Main()
        {
            Console.InputEncoding = Encoding.UTF8;
            Console.OutputEncoding = Encoding.UTF8;

            TcpListener listener = new TcpListener(IPAddress.Any, 8888);
            listener.Start();

            Console.WriteLine("Chat Server started on port 8888...");

            while (true)
            {
                TcpClient client = await listener.AcceptTcpClientAsync();
                _ = HandleClientAsync(client);
            }
        }

        static async Task HandleClientAsync(TcpClient tcpClient)
        {
            NetworkStream stream = tcpClient.GetStream();
            byte[] buffer = new byte[1024];

            int byteCount = await stream.ReadAsync(buffer, 0, buffer.Length);
            string username = Encoding.UTF8.GetString(buffer, 0, byteCount).Trim();
            Console.WriteLine($"{username} підключився.");

            int lastMessageIndex = 0;

            try
            {
                while (true)
                {
                    byteCount = await stream.ReadAsync(buffer, 0, buffer.Length);
                    if (byteCount == 0) break;

                    string message = Encoding.UTF8.GetString(buffer, 0, byteCount).Trim();

                    if (message == "!")
                    {
                        var newMessages = GetNewMessages(lastMessageIndex);
                        lastMessageIndex = messages.Count;

                        string response = string.Join("\n", newMessages);
                        if (response == "") response = "(немає нових повідомлень)";
                        byte[] data = Encoding.UTF8.GetBytes(response + "\n");
                        await stream.WriteAsync(data, 0, data.Length);
                    }
                    else
                    {     
                        string formatted = $"[{username}]: {message}";
                        Console.WriteLine(formatted);
                        messages.Add(formatted);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка з {username}: {ex.Message}");
            }
            finally
            {
                tcpClient.Close();
                Console.WriteLine($"{username} відключився.");
            }
        }

        static List<string> GetNewMessages(int lastIndex)
        {
            lock (messages)
            {
                if (lastIndex < messages.Count)
                    return messages.GetRange(lastIndex, messages.Count - lastIndex);
                else
                    return new List<string>();
            }
        }
    }
}
