using System.Net;
using System.Net.Sockets;
using System.Text;

namespace Lab_1_4_SocketServerMT
{
    internal class Program
    {
        const int MAX_CONNECTION_IN_QUEUE = 20;
        const int PORT = 1111;
        const int MAX_THREADS = 20;

        static void Main(string[] args)
        {
            ThreadPool.SetMaxThreads(MAX_THREADS, MAX_THREADS);

            IPEndPoint ipPoint = new(IPAddress.Any, PORT);
            using Socket socket = new(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            socket.Bind(ipPoint);
            socket.Listen(MAX_CONNECTION_IN_QUEUE);
            int req = 0;
            var s = new object();
            while (true)
            {
                Socket client = socket.Accept();

                _ = Task.Run(() =>
                {
                    try
                    {
                        Console.Write($"Удаленный клиент: {client.RemoteEndPoint} ");
                        using var stream = new NetworkStream(client);
                        using var r = new StreamReader(stream, Encoding.UTF8);
                        using var w = new StreamWriter(stream, Encoding.UTF8);
                        string? result = r.ReadLine();
                        int reqInternal = 0;
                        lock (s) reqInternal = ++req;
                        Console.WriteLine($"Получено: {result}, Запросов обработано: {req}");
                        Thread.Sleep(50);
                        w.WriteLine(result?.ToUpper());
                        w.Flush();                        
                    }
                    finally
                    {
                        client.Dispose();
                    }
                });
            }
        }
    }
}
