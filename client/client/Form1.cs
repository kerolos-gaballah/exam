
using System;
using System.IO;
using System.Net.Sockets;
using System.Windows.Forms;

namespace client
{
    public partial class Form1 : Form
    {
        TcpClient client;
        NetworkStream ns;

        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                client = new TcpClient("127.0.0.1", 5000);
                ns = client.GetStream();

                MessageBox.Show("Connected");
            }
            catch
            {
                MessageBox.Show("Connection Failed");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                OpenFileDialog op = new OpenFileDialog();

                if (op.ShowDialog() == DialogResult.OK)
                {
                    byte[] file = File.ReadAllBytes(op.FileName);

                    byte[] size = BitConverter.GetBytes((long)file.Length);

                    ns.Write(size, 0, size.Length);

                    ns.Write(file, 0, file.Length);

                    byte[] newSize = new byte[8];

                    ns.Read(newSize, 0, 8);

                    long compressedSize = BitConverter.ToInt64(newSize, 0);

                    byte[] compressedFile = new byte[compressedSize];

                    int total = 0;

                    while (total < compressedSize)
                    {
                        int r = ns.Read(compressedFile, total, compressedFile.Length - total);

                        if (r == 0)
                            break;

                        total += r;
                    }

                    SaveFileDialog sv = new SaveFileDialog();

                    sv.FileName = "compressed.gz";

                    if (sv.ShowDialog() == DialogResult.OK)
                    {
                        File.WriteAllBytes(sv.FileName, compressedFile);
                    }

                    MessageBox.Show("File Sent");
                }
            }
            catch
            {
                MessageBox.Show("Error");
            }
        }
    }
}

