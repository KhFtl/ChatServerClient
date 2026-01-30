using System.Net.Sockets;
using System.Threading.Tasks;

namespace Client
{
    public partial class MainForm : Form
    {
        private TcpClient? _client;
        private StreamReader? _reader;
        private StreamWriter? _writer;
        private bool _isConnected = false;

        public MainForm()
        {
            InitializeComponent();
        }

        private async Task ReceivedMessagesAsync()
        {
            try
            {
                while (_isConnected)
                {
                    string? message = await _reader!.ReadLineAsync();
                    if (message == null)
                    {
                        CloseConnection("З'єднання розірвано з сервером.");
                        break;
                    }
                    if (message == "Введіть ваш нікнейм: ")
                    {
                        await _writer!.WriteLineAsync(txt_Nick.Text);
                    }
                    else
                    {
                        Invoke(new Action(() =>
                        {
                            chatBox.AppendText(message + "\n");
                            chatBox.ScrollToCaret();
                        }));
                    }
                }
            }
            catch { }
            //catch (Exception ex)
            //{
            //    CloseConnection($"Помилка: {ex.Message}");
            //}
        }

        private void CloseConnection(string message)
        {
            _isConnected = false;
            _client?.Close();
            if (InvokeRequired)
            {
                Invoke(new Action(() =>
                {
                    CloseConnection(message);
                    return;
                }));
            }
            chatBox.AppendText($"Відключено {message}\n");
            btn_Connect.Enabled = true;
        }

        private async void btn_Connect_Click(object sender, EventArgs e)
        {
            if (_isConnected)
            {
                return;
            }
            try
            {
                _client = new TcpClient();
                string ip = txt_IpServer.Text;
                int port = Convert.ToInt32(txt_ServerPort.Text);
                string userName = txt_Nick.Text;
                await _client.ConnectAsync(ip, port);
                var stream = _client.GetStream();
                _reader = new StreamReader(stream);
                _writer = new StreamWriter(stream) { AutoFlush = true };
                _isConnected = true;
                ConnectDisconnectButtons();
                chatBox.AppendText($"До серверу {ip} {port} приєднано!.\n");
                _ = ReceivedMessagesAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка: {ex.Message}", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }

        private async void btn_SendMessage_Click(object sender, EventArgs e)
        {
            if (!_isConnected || string.IsNullOrWhiteSpace(txt_Message.Text))
            {
                MessageBox.Show("Ви не підключені до сервера або повідомлення порожнє.", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            try
            {
                await _writer!.WriteLineAsync(txt_Message.Text);
                txt_Message.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка при відправці повідомлення: {ex.Message}", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                CloseConnection($"Помилка при відправці повідомлення: {ex.Message}");
            }
        }

        private void txt_Message_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btn_SendMessage.PerformClick();
                e.SuppressKeyPress = true;
            }
        }

        private void Btn_Disconnect_Click(object sender, EventArgs e)
        {
            CloseConnection(" користувачем.");
            ConnectDisconnectButtons();
        }
        private void ConnectDisconnectButtons()
        {
            btn_Connect.Enabled = !_isConnected;
            Btn_Disconnect.Enabled = _isConnected;
        }
    }
}
