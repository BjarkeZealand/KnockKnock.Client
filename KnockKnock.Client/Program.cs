using System.Net.Sockets;
using System.Text;

namespace KnockKnock.Client
{
    /// <summary>
    /// Console client for the Knock Knock server.
    /// Usage: dotnet run -- [host] [port]   (default: 127.0.0.1 5000)
    /// </summary>
    public class Program
    {
        private const string DefaultHost = "127.0.0.1";
        private const int DefaultPort = 5000;

        public static void Main(string[] args)
        {
            string host = DefaultHost;
            int port = DefaultPort;

            if (args.Length > 0)
            {
                host = args[0];
            }
            if (args.Length > 1 && !int.TryParse(args[1], out port))
            {
                port = DefaultPort;
            }

            try
            {
                using (TcpClient client = new TcpClient())
                {
                    client.Connect(host, port);
                    Console.WriteLine($"Forbundet til {host}:{port}. Skriv dit svar og tryk Enter.");

                    RunConversation(client);
                }
            }
            catch (SocketException ex)
            {
                Console.Error.WriteLine($"Kunne ikke forbinde til {host}:{port}: {ex.Message}");
            }
            catch (IOException)
            {
                Console.WriteLine("Forbindelsen er lukket.");
            }
        }

        private static void RunConversation(TcpClient client)
        {
            // Protocol: one UTF-8 encoded message per line.
            UTF8Encoding encoding = new UTF8Encoding(false);

            using (NetworkStream stream = client.GetStream())
            using (StreamReader reader = new StreamReader(stream, encoding))
            using (StreamWriter writer = new StreamWriter(stream, encoding))
            {
                writer.AutoFlush = true;
                writer.NewLine = "\n";

                // A background thread prints everything the server sends, so the client notices right away
                // when the server closes the connection (e.g. when the joke is over or the server is full).
                Thread receiver = new Thread(() => ReceiveMessages(reader));
                receiver.IsBackground = true;
                receiver.Start();

                // The main thread sends what the user types.
                string? input = Console.ReadLine();
                while (input != null)
                {
                    writer.WriteLine(input);
                    input = Console.ReadLine();
                }
            }
        }

        /// <summary>
        /// Runs on the background thread: prints the server's messages until the connection is closed.
        /// </summary>
        private static void ReceiveMessages(StreamReader reader)
        {
            try
            {
                string? line = reader.ReadLine();
                while (line != null)
                {
                    Console.WriteLine($"SERVER: {line}");
                    line = reader.ReadLine();
                }
            }
            catch (IOException)
            {
                // The connection was interrupted.
            }
            catch (ObjectDisposedException)
            {
                // The connection was closed by the main thread.
            }

            Console.WriteLine("Forbindelsen er lukket.");
            Environment.Exit(0);
        }
    }
}
