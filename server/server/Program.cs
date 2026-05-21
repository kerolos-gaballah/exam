using System;
using System.IO;
using System.IO.Compression;
using System.Net;
using System.Net.Sockets;
using System.Threading;

namespace server
{
    internal class Program
    {
        static TcpListener server;

        static void Main(string[] args)
        {
            server = new TcpListener(IPAddress.Any, 5000);

            server.Start();

            Console.WriteLine("Server Started");

            while (true)
            {
                TcpClient client = server.AcceptTcpClient();

                Thread t = new Thread(() =>
                {
                    HandleClient(client);
                });

                t.Start();
            }
        }

        static void HandleClient(TcpClient client)
        {
            try
            {
                NetworkStream ns = client.GetStream();

                byte[] sizeBytes = new byte[8];

                ns.Read(sizeBytes, 0, 8);

                long fileSize = BitConverter.ToInt64(sizeBytes, 0);

                byte[] fileData = new byte[fileSize];

                int total = 0;

                while (total < fileSize)
                {
                    int r = ns.Read(fileData, total, fileData.Length - total);

                    if (r == 0)
                        break;

                    total += r;
                }

                MemoryStream ms = new MemoryStream();

                using (GZipStream gz = new GZipStream(ms, CompressionMode.Compress))
                {
                    gz.Write(fileData, 0, fileData.Length);
                }

                byte[] compressed = ms.ToArray();

                byte[] compressedSize = BitConverter.GetBytes((long)compressed.Length);

                ns.Write(compressedSize, 0, compressedSize.Length);

                ns.Write(compressed, 0, compressed.Length);

                Console.WriteLine("File Compressed");
            }
            catch
            {
                Console.WriteLine("Error");
            }

            client.Close();
        }
    }
}