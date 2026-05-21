using System;
using System.IO;
using System.IO.Compression;
using System.Net;
using System.Net.Sockets;
using System.Threading;

namespace CompressionServer
{
    class Program
    {
        static TcpListener server;

        static void Main(string[] args)
        {
            int port = 5000;

            server = new TcpListener(IPAddress.Any, port);
            server.Start();

            Console.WriteLine("Server Started...");
            Console.WriteLine($"Listening on port {port}");

            while (true)
            {
                TcpClient client = server.AcceptTcpClient();

                Console.WriteLine("Client Connected");

                Thread t = new Thread(() => HandleClient(client));
                t.Start();
            }
        }

        static void HandleClient(TcpClient client)
        {
            try
            {
                NetworkStream stream = client.GetStream();

                // استقبال اسم الملف
                byte[] nameLengthBytes = new byte[4];
                stream.Read(nameLengthBytes, 0, 4);

                int nameLength = BitConverter.ToInt32(nameLengthBytes, 0);

                byte[] nameBytes = new byte[nameLength];
                stream.Read(nameBytes, 0, nameLength);

                string fileName = System.Text.Encoding.UTF8.GetString(nameBytes);

                Console.WriteLine($"Receiving File: {fileName}");

                // استقبال حجم الملف
                byte[] sizeBytes = new byte[8];
                stream.Read(sizeBytes, 0, 8);

                long fileSize = BitConverter.ToInt64(sizeBytes, 0);

                // استقبال الملف
                byte[] fileData = new byte[fileSize];

                int totalRead = 0;

                while (totalRead < fileSize)
                {
                    int read = stream.Read(
                        fileData,
                        totalRead,
                        (int)(fileSize - totalRead));

                    totalRead += read;
                }

                Console.WriteLine("File Received");

                // ضغط الملف
                byte[] compressedData = Compress(fileData);

                Console.WriteLine("File Compressed");

                // إرسال الحجم بعد الضغط
                byte[] compressedSize =
                    BitConverter.GetBytes((long)compressedData.Length);

                stream.Write(compressedSize, 0, compressedSize.Length);

                // إرسال الملف المضغوط
                stream.Write(compressedData, 0, compressedData.Length);

                Console.WriteLine("Compressed File Sent");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                client.Close();
            }
        }

        static byte[] Compress(byte[] data)
        {
            using (MemoryStream ms = new MemoryStream())
            {
                using (GZipStream gzip =
                    new GZipStream(ms, CompressionMode.Compress))
                {
                    gzip.Write(data, 0, data.Length);
                }

                return ms.ToArray();
            }
        }
    }
}