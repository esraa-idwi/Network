using System;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Windows.Forms;

namespace CompressionClient
{
    public partial class Form1 : Form
    {
        string selectedFile = "";

        public Form1()
        {
            InitializeComponent();
        }

        private void btnChoose_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                selectedFile = openFileDialog1.FileName;

                lblFile.Text = selectedFile;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                selectedFile = openFileDialog1.FileName;

                lblFile.Text = selectedFile;
            }
        }
        private void btnSend_Click(object sender, EventArgs e)
        {
            if (selectedFile == "")
            {
                MessageBox.Show("Choose File First");
                return;
            }

            try
            {
                TcpClient client = new TcpClient();

                client.Connect("127.0.0.1", 5000);

                NetworkStream stream = client.GetStream();

                byte[] fileData = File.ReadAllBytes(selectedFile);

                string fileName = Path.GetFileName(selectedFile);

                // إرسال اسم الملف
                byte[] nameBytes = Encoding.UTF8.GetBytes(fileName);

                byte[] nameLength =
                    BitConverter.GetBytes(nameBytes.Length);

                stream.Write(nameLength, 0, nameLength.Length);

                stream.Write(nameBytes, 0, nameBytes.Length);

                // إرسال حجم الملف
                byte[] fileSize =
                    BitConverter.GetBytes((long)fileData.Length);

                stream.Write(fileSize, 0, fileSize.Length);

                // إرسال الملف
                stream.Write(fileData, 0, fileData.Length);

                progressBar1.Value = 50;

                // استقبال الحجم المضغوط
                byte[] compressedSizeBytes = new byte[8];

                stream.Read(compressedSizeBytes, 0, 8);

                long compressedSize =
                    BitConverter.ToInt64(compressedSizeBytes, 0);

                // استقبال الملف المضغوط
                byte[] compressedData = new byte[compressedSize];

                int totalRead = 0;

                while (totalRead < compressedSize)
                {
                    int read = stream.Read(
                        compressedData,
                        totalRead,
                        (int)(compressedSize - totalRead));

                    totalRead += read;
                }

                string savePath =
                    Path.Combine(
                        Path.GetDirectoryName(selectedFile),
                        fileName + ".gz");

                File.WriteAllBytes(savePath, compressedData);

                progressBar1.Value = 100;

                MessageBox.Show("Compressed File Received");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void lblFile_Click(object sender, EventArgs e)
        {

        }
    }
}