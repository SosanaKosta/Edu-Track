// See https://aka.ms/new-console-template for more information
using System.Net.Sockets;
using System.Net;

Console.WriteLine("Hello, World!");
namespace Client
{
    class Programs
    {
        static void Main()
        {
            int port = 13000;
            String IpAddress = "127.0.0.156";
            Socket ServerListener = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            IPEndPoint ep = new IPEndPoint(IPAddress.Parse(IpAddress), port);
            ServerListener.Bind(ep);
            ServerListener.Listen(100);
            Console.WriteLine("Server is Listening...");
            Socket ClientSocket = default(Socket);
            int counter = 0;
            Programs p = new Programs();
            while (true)
            {
                counter++;
                ClientSocket = ServerListener.Accept();
                Console.WriteLine(counter + "Clients Connected");
                Thread UserrThread = new Thread(new ThreadStart(() => p.User(ClientSocket)));
            }
        }

        public void User(Socket client)
        {
            while (true)
            {
                byte[] msg = new byte[1024];
                int size = client.Receive(msg);

                client.Send(msg, 0, size, SocketFlags.None);
            }
        }
    }
   
}