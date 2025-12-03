using System;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MinimalCoffeeClient
{
    // Models (must match server)
    public class ChatRequest
    {
        public string UserId { get; set; }
        public string Message { get; set; }
    }

    public class ChatResponse
    {
        public string Message { get; set; }
        public bool IsError { get; set; }
    }

    public partial class Form1 : Form
    {
        private TcpClient _client;
        private NetworkStream _stream;
        private StreamReader _reader;
        private StreamWriter _writer;
        private bool _isConnected = false;
        private CancellationTokenSource _cts;

        private const string SERVER_IP = "127.0.0.1";
        private const int SERVER_PORT = 8888;

        // UI Controls
        private TextBox chatBox;
        private TextBox inputBox;
        private Button sendButton;
        private Button connectButton;
        private Button disconnectButton;

        public Form1()
        {
            InitializeComponent();
            SetupUI();
        }

        private void SetupUI()
        {
            this.Text = "☕ Coffee Shop Client";
            this.Size = new System.Drawing.Size(600, 500);

            // Chat display
            chatBox = new TextBox
            {
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical,
                Location = new System.Drawing.Point(10, 10),
                Size = new System.Drawing.Size(560, 350),
                Font = new System.Drawing.Font("Consolas", 10)
            };

            // Input box
            inputBox = new TextBox
            {
                Location = new System.Drawing.Point(10, 370),
                Size = new System.Drawing.Size(400, 25),
                Font = new System.Drawing.Font("Segoe UI", 10)
            };

            // Send button
            sendButton = new Button
            {
                Text = "Send",
                Location = new System.Drawing.Point(420, 370),
                Size = new System.Drawing.Size(70, 25)
            };
            sendButton.Click += (s, e) => SendMessage();

            // Connect button
            connectButton = new Button
            {
                Text = "Connect",
                Location = new System.Drawing.Point(10, 410),
                Size = new System.Drawing.Size(100, 30),
                BackColor = System.Drawing.Color.Green,
                ForeColor = System.Drawing.Color.White
            };
            connectButton.Click += async (s, e) => await ConnectToServer();

            // Disconnect button
            disconnectButton = new Button
            {
                Text = "Disconnect",
                Location = new System.Drawing.Point(120, 410),
                Size = new System.Drawing.Size(100, 30),
                BackColor = System.Drawing.Color.Red,
                ForeColor = System.Drawing.Color.White,
                Enabled = false
            };
            disconnectButton.Click += (s, e) => Disconnect();

            // Add controls
            this.Controls.Add(chatBox);
            this.Controls.Add(inputBox);
            this.Controls.Add(sendButton);
            this.Controls.Add(connectButton);
            this.Controls.Add(disconnectButton);

            // Keyboard shortcuts
            inputBox.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    SendMessage();
                    e.SuppressKeyPress = true;
                }
            };

            // Form closing
            this.FormClosing += (s, e) => Disconnect();
        }

        private async Task ConnectToServer()
        {
            if (_isConnected)
            {
                AppendMessage("System", "Already connected!");
                return;
            }

            try
            {
                connectButton.Enabled = false;
                connectButton.Text = "Connecting...";
                AppendMessage("System", "Connecting to server...");

                _client = new TcpClient();
                await _client.ConnectAsync(SERVER_IP, SERVER_PORT);

                _stream = _client.GetStream();
                _reader = new StreamReader(_stream, Encoding.UTF8);
                _writer = new StreamWriter(_stream, Encoding.UTF8) { AutoFlush = true };

                _isConnected = true;
                connectButton.Text = "Connected";
                connectButton.BackColor = System.Drawing.Color.DarkGreen;
                disconnectButton.Enabled = true;

                AppendMessage("System", "✓ Connected to server!");

                // Read welcome message
                string welcomeJson = await _reader.ReadLineAsync();
                if (!string.IsNullOrEmpty(welcomeJson))
                {
                    var response = JsonSerializer.Deserialize<ChatResponse>(welcomeJson);
                    AppendMessage("Bot", response.Message);
                }

                // Start listening
                _cts = new CancellationTokenSource();
                _ = ListenAsync(_cts.Token);
            }
            catch (Exception ex)
            {
                AppendMessage("Error", $"Connection failed: {ex.Message}");
                connectButton.Enabled = true;
                connectButton.Text = "Connect";
                connectButton.BackColor = System.Drawing.Color.Green;
            }
        }

        private void Disconnect()
        {
            if (!_isConnected) return;

            try
            {
                _cts?.Cancel();
                _writer?.Close();
                _reader?.Close();
                _stream?.Close();
                _client?.Close();

                _isConnected = false;
                connectButton.Enabled = true;
                connectButton.Text = "Connect";
                connectButton.BackColor = System.Drawing.Color.Green;
                disconnectButton.Enabled = false;

                AppendMessage("System", "Disconnected from server.");
            }
            catch (Exception ex)
            {
                AppendMessage("Error", $"Disconnect error: {ex.Message}");
            }
        }

        private void SendMessage()
        {
            if (!_isConnected)
            {
                MessageBox.Show("Please connect to the server first!");
                return;
            }

            string message = inputBox.Text.Trim();
            if (string.IsNullOrEmpty(message)) return;

            try
            {
                AppendMessage("You", message);
                inputBox.Clear();

                var request = new ChatRequest
                {
                    UserId = "client",
                    Message = message
                };

                string json = JsonSerializer.Serialize(request);
                _writer.WriteLine(json);
            }
            catch (Exception ex)
            {
                AppendMessage("Error", $"Send failed: {ex.Message}");
            }
        }

        private async Task ListenAsync(CancellationToken token)
        {
            try
            {
                while (!token.IsCancellationRequested && _isConnected)
                {
                    string json = await _reader.ReadLineAsync();

                    if (string.IsNullOrEmpty(json))
                    {
                        AppendMessage("System", "Server closed connection.");
                        _isConnected = false;
                        break;
                    }

                    try
                    {
                        var response = JsonSerializer.Deserialize<ChatResponse>(json);
                        AppendMessage("Bot", response.Message);
                    }
                    catch (JsonException ex)
                    {
                        AppendMessage("Error", $"JSON error: {ex.Message}");
                    }
                }
            }
            catch (Exception ex)
            {
                if (!token.IsCancellationRequested)
                {
                    AppendMessage("Error", $"Connection error: {ex.Message}");
                }
                _isConnected = false;
            }
        }

        private void AppendMessage(string sender, string message)
        {
            if (InvokeRequired)
            {
                this.Invoke(new Action(() => AppendMessage(sender, message)));
                return;
            }

            string time = DateTime.Now.ToString("HH:mm:ss");
            chatBox.AppendText($"[{time}] {sender}: {message}{Environment.NewLine}{Environment.NewLine}");
        }
    }
}
