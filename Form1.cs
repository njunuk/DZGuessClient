using System.Net;
using System.Net.Sockets;
using System.Text;

namespace DZGuessClient
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            using Socket socket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);

            try
            {
                EndPoint IPEP = new IPEndPoint(IPAddress.Loopback, 9000);

                string message = textBox1.Text;
                byte[] data = Encoding.UTF8.GetBytes(message);
                socket.SendTo(data, 0, data.Length, SocketFlags.None, IPEP);

                byte[] buffer = new byte[1024];
                int read = socket.ReceiveFrom(buffer, ref IPEP);
                string answear = Encoding.UTF8.GetString(buffer, 0, read);
                textBox2.AppendText(answear+"\r\n");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
