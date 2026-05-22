using System.Net;
using System.Net.Sockets;
using System.Text.Json;
using static System.Text.Encoding;

namespace Server
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            IPEndPoint localEP = new IPEndPoint(IPAddress.Parse("26.187.229.25"), 3000);
            Socket listener = new(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);

            listener.Bind(localEP);

            listener.Listen();

            using Socket handler = listener.Accept();
            byte[] buffer = new byte[4096];
            int bytesRead = 0;
            while (true)
            {
                try
                {
                    bytesRead = handler.Receive(buffer);
                    break;
                }
                catch
                {
                    Thread.Sleep(1000);
                }
            }
            string recieved_data = System.Text.Encoding.UTF8.GetString(buffer, 0, bytesRead);
            byte[] answer = new byte[4096];
            if (recieved_data == "DATE")
            {
                DateOnly dateOnly = DateOnly.FromDateTime(DateTime.Now);
                string date = JsonSerializer.Serialize(dateOnly);
                answer = UTF8.GetBytes(date);
            }
            else if (recieved_data == "TIME")
            {
                TimeOnly timeOnly = TimeOnly.FromDateTime(DateTime.Now);
                string time = JsonSerializer.Serialize(timeOnly);
                answer = UTF8.GetBytes(time);
            }

            handler.Send(answer);

            handler.Shutdown(SocketShutdown.Both);
            handler.Close();
        }


    }

}
