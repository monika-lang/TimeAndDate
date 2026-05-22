using System.Diagnostics.Metrics;
using System.Net;
using System.Net.Sockets;
using System.Text.Json;
using System.Text.Json.Nodes;
using static System.Text.Encoding;

namespace NetworkApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Socket socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            IPEndPoint remoteEP = new(IPAddress.Parse("26.187.229.25"), 3000);
            try
            {
                socket.Connect(remoteEP);
                Console.Write(@"
DATE
TIME
Enter which to get:");
                string selection = Console.ReadLine();
                var buffer = UTF8.GetBytes(selection);
                socket.Send(buffer);
                byte[] reply = new byte[4096];
                int byteCount = socket.Receive(reply);
                string answer = UTF8.GetString(reply, 0, byteCount);
                DateOnly date = new DateOnly();
                TimeOnly time = new TimeOnly();
                if (selection == "DATE")
                {
                    date = JsonSerializer.Deserialize<DateOnly>(answer);
                    Console.WriteLine(date);
                }
                else if (selection == "TIME")
                {
                    time = JsonSerializer.Deserialize<TimeOnly>(answer);
                    Console.WriteLine(time);
                }

                socket.Shutdown(SocketShutdown.Both);
                socket.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine("EXCEPTION: {0}", ex.Message);
            }
        }
    }
}
