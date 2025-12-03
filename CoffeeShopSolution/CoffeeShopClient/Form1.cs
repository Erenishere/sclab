using CoffeeShopCommon;
using System;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CoffeeShopClient
{
    public partial class Form1 : Form
    {
        // Networking
        private TcpClient _tcpClient;
        private NetworkStream _networkStream;
        private StreamReader _streamReader;
        private StreamWriter _streamWriter;
        private bool _isConnected = false;
        private const string SERVER_IP = "127.0.0.1";
        private const int SERVER_PORT = 5000;
        private CancellationTokenSource _cancellationTokenSource;

        // UI controls (kept as fields so we can update them)
        private TextBox chatBox;
        private TextBox inputBox;
        private Button sendButton;
        private Button connectButton;
        private Button disconnectButton;
        private ListView menuListView;
        private ListView orderListView;
        private Button addSelectedButton;
        private Button removeSelectedButton;
        private Button clearOrderButton;

        public Form1()
        {
            InitializeComponent();
            this.Text = "☕ Coffee Shop ChatBot";
            this.Size = new System.Drawing.Size(1200, 750);
            this.MinimumSize = new System.Drawing.Size(1000, 600);
            this.BackColor = System.Drawing.Color.FromArgb(240, 240, 245);
            InitializeUI();
        }

        private void InitializeUI()
        {
            // Main 3-column layout: Sidebar | Chat | Menu/Order
            var mainLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 1,
                BackColor = System.Drawing.Color.FromArgb(240, 240, 245),
                Padding = new System.Windows.Forms.Padding(0)
            };
            
            // Column widths: Sidebar (200px) | Chat (flexible) | Menu/Order (400px)
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 200F));
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 400F));

            // ═══════════════════════════════════════════════════════════
            // LEFT SIDEBAR - Connection & Quick Actions
            // ═══════════════════════════════════════════════════════════
            var sidebar = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = System.Drawing.Color.FromArgb(45, 45, 48),
                Padding = new System.Windows.Forms.Padding(10)
            };

            var sidebarLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 10,
                BackColor = System.Drawing.Color.FromArgb(45, 45, 48)
            };

            // Logo/Title
            var titleLabel = new Label
            {
                Text = "☕\nCOFFEE\nSHOP",
                Dock = DockStyle.Fill,
                TextAlign = System.Drawing.ContentAlignment.MiddleCenter,
                Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold),
                ForeColor = System.Drawing.Color.White,
                Height = 100
            };

            // Connection Status
            var statusLabel = new Label
            {
                Text = "● Disconnected",
                Dock = DockStyle.Fill,
                TextAlign = System.Drawing.ContentAlignment.MiddleCenter,
                Font = new System.Drawing.Font("Segoe UI", 9F),
                ForeColor = System.Drawing.Color.FromArgb(255, 100, 100),
                Height = 30
            };

            // Connect Button
            connectButton = new Button
            {
                Text = "🔌 Connect",
                Dock = DockStyle.Fill,
                Height = 45,
                BackColor = System.Drawing.Color.FromArgb(0, 122, 204),
                ForeColor = System.Drawing.Color.White,
                Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            connectButton.FlatAppearance.BorderSize = 0;
            connectButton.Click += (s, e) => ConnectToServer();

            // Disconnect Button
            disconnectButton = new Button
            {
                Text = "🔌 Disconnect",
                Dock = DockStyle.Fill,
                Height = 45,
                BackColor = System.Drawing.Color.FromArgb(200, 50, 50),
                ForeColor = System.Drawing.Color.White,
                Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Enabled = false,
                Cursor = Cursors.Hand
            };
            disconnectButton.FlatAppearance.BorderSize = 0;
            disconnectButton.Click += (s, e) => DisconnectFromServer();

            // Spacer
            var spacer1 = new Panel { Dock = DockStyle.Fill, Height = 20, BackColor = System.Drawing.Color.FromArgb(45, 45, 48) };

            // Quick Actions Label
            var actionsLabel = new Label
            {
                Text = "QUICK ACTIONS",
                Dock = DockStyle.Fill,
                TextAlign = System.Drawing.ContentAlignment.MiddleLeft,
                Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold),
                ForeColor = System.Drawing.Color.FromArgb(180, 180, 180),
                Height = 25
            };

            // Menu Button
            var menuButton = new Button
            {
                Text = "☕ View Menu",
                Dock = DockStyle.Fill,
                Height = 40,
                BackColor = System.Drawing.Color.FromArgb(60, 60, 65),
                ForeColor = System.Drawing.Color.White,
                Font = new System.Drawing.Font("Segoe UI", 10F),
                FlatStyle = FlatStyle.Flat,
                TextAlign = System.Drawing.ContentAlignment.MiddleLeft,
                Padding = new System.Windows.Forms.Padding(10, 0, 0, 0),
                Cursor = Cursors.Hand
            };
            menuButton.FlatAppearance.BorderSize = 0;
            menuButton.Click += (s, e) => SendChatCommand("menu");

            // View Order Button
            var viewOrderButton = new Button
            {
                Text = "🛒 View Order",
                Dock = DockStyle.Fill,
                Height = 40,
                BackColor = System.Drawing.Color.FromArgb(60, 60, 65),
                ForeColor = System.Drawing.Color.White,
                Font = new System.Drawing.Font("Segoe UI", 10F),
                FlatStyle = FlatStyle.Flat,
                TextAlign = System.Drawing.ContentAlignment.MiddleLeft,
                Padding = new System.Windows.Forms.Padding(10, 0, 0, 0),
                Cursor = Cursors.Hand
            };
            viewOrderButton.FlatAppearance.BorderSize = 0;
            viewOrderButton.Click += (s, e) => SendChatCommand("view order");

            // Help Button
            var helpButton = new Button
            {
                Text = "❓ Help",
                Dock = DockStyle.Fill,
                Height = 40,
                BackColor = System.Drawing.Color.FromArgb(60, 60, 65),
                ForeColor = System.Drawing.Color.White,
                Font = new System.Drawing.Font("Segoe UI", 10F),
                FlatStyle = FlatStyle.Flat,
                TextAlign = System.Drawing.ContentAlignment.MiddleLeft,
                Padding = new System.Windows.Forms.Padding(10, 0, 0, 0),
                Cursor = Cursors.Hand
            };
            helpButton.FlatAppearance.BorderSize = 0;
            helpButton.Click += (s, e) => SendChatCommand("help");

            // Add to sidebar
            sidebarLayout.Controls.Add(titleLabel);
            sidebarLayout.Controls.Add(statusLabel);
            sidebarLayout.Controls.Add(connectButton);
            sidebarLayout.Controls.Add(disconnectButton);
            sidebarLayout.Controls.Add(spacer1);
            sidebarLayout.Controls.Add(actionsLabel);
            sidebarLayout.Controls.Add(menuButton);
            sidebarLayout.Controls.Add(viewOrderButton);
            sidebarLayout.Controls.Add(helpButton);

            sidebar.Controls.Add(sidebarLayout);

            // ═══════════════════════════════════════════════════════════
            // CENTER - Chat Area
            // ═══════════════════════════════════════════════════════════
            var chatPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = System.Drawing.Color.White,
                Padding = new System.Windows.Forms.Padding(15)
            };

            var chatLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                BackColor = System.Drawing.Color.White
            };
            chatLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));  // Header
            chatLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F)); // Chat
            chatLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F)); // Input

            // Chat Header
            var chatHeader = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = System.Drawing.Color.FromArgb(250, 250, 250)
            };
            var chatTitle = new Label
            {
                Text = "💬 Chat with CoffeeBot",
                Dock = DockStyle.Fill,
                Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold),
                ForeColor = System.Drawing.Color.FromArgb(50, 50, 50),
                TextAlign = System.Drawing.ContentAlignment.MiddleLeft,
                Padding = new System.Windows.Forms.Padding(10, 0, 0, 0)
            };
            chatHeader.Controls.Add(chatTitle);

            // Chat Box
            chatBox = new TextBox
            {
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical,
                Dock = DockStyle.Fill,
                BackColor = System.Drawing.Color.White,
                Font = new System.Drawing.Font("Consolas", 10F),
                BorderStyle = BorderStyle.None,
                Padding = new System.Windows.Forms.Padding(10)
            };

            // Input Area
            var inputArea = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = System.Drawing.Color.FromArgb(250, 250, 250),
                Padding = new System.Windows.Forms.Padding(5)
            };
            inputArea.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 85F));
            inputArea.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15F));

            inputBox = new TextBox
            {
                Dock = DockStyle.Fill,
                Font = new System.Drawing.Font("Segoe UI", 11F),
                BorderStyle = BorderStyle.FixedSingle,
                PlaceholderText = "Type your message..."
            };
            inputBox.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter && !e.Shift)
                {
                    SendMessage();
                    e.SuppressKeyPress = true;
                }
            };

            sendButton = new Button
            {
                Text = "Send ➤",
                Dock = DockStyle.Fill,
                BackColor = System.Drawing.Color.FromArgb(0, 122, 204),
                ForeColor = System.Drawing.Color.White,
                Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            sendButton.FlatAppearance.BorderSize = 0;
            sendButton.Click += (s, e) => SendMessage();

            inputArea.Controls.Add(inputBox, 0, 0);
            inputArea.Controls.Add(sendButton, 1, 0);

            chatLayout.Controls.Add(chatHeader, 0, 0);
            chatLayout.Controls.Add(chatBox, 0, 1);
            chatLayout.Controls.Add(inputArea, 0, 2);

            chatPanel.Controls.Add(chatLayout);

            // ═══════════════════════════════════════════════════════════
            // RIGHT PANEL - Menu & Order
            // ═══════════════════════════════════════════════════════════
            var rightPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = System.Drawing.Color.FromArgb(250, 250, 250),
                Padding = new System.Windows.Forms.Padding(10)
            };

            var rightLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                BackColor = System.Drawing.Color.FromArgb(250, 250, 250)
            };
            rightLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));  // Menu
            rightLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 35F));  // Order
            rightLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 15F));  // Actions

            // Menu Section
            var menuSection = new GroupBox
            {
                Text = "☕ Coffee Menu",
                Dock = DockStyle.Fill,
                Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold),
                ForeColor = System.Drawing.Color.FromArgb(50, 50, 50)
            };

            menuListView = new ListView
            {
                Dock = DockStyle.Fill,
                View = View.Details,
                FullRowSelect = true,
                GridLines = true,
                Font = new System.Drawing.Font("Segoe UI", 9F),
                BackColor = System.Drawing.Color.White
            };
            menuListView.Columns.Add("ID", 35);
            menuListView.Columns.Add("Name", 90);
            menuListView.Columns.Add("Price", 55);
            menuListView.Columns.Add("Info", 180);
            menuListView.ItemActivate += (s, e) => AddSelectedMenuItem();
            menuSection.Controls.Add(menuListView);

            // Order Section
            var orderSection = new GroupBox
            {
                Text = "🛒 Your Order",
                Dock = DockStyle.Fill,
                Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold),
                ForeColor = System.Drawing.Color.FromArgb(50, 50, 50)
            };

            orderListView = new ListView
            {
                Dock = DockStyle.Fill,
                View = View.Details,
                FullRowSelect = true,
                GridLines = true,
                Font = new System.Drawing.Font("Segoe UI", 9F),
                BackColor = System.Drawing.Color.White
            };
            orderListView.Columns.Add("Item", 130);
            orderListView.Columns.Add("Qty", 40);
            orderListView.Columns.Add("Price", 70);
            orderListView.Columns.Add("Total", 70);
            orderSection.Controls.Add(orderListView);

            // Action Buttons
            var actionPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 4,
                BackColor = System.Drawing.Color.FromArgb(250, 250, 250)
            };

            addSelectedButton = new Button
            {
                Text = "➕ Add to Order",
                Dock = DockStyle.Fill,
                BackColor = System.Drawing.Color.FromArgb(76, 175, 80),
                ForeColor = System.Drawing.Color.White,
                Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            addSelectedButton.FlatAppearance.BorderSize = 0;
            addSelectedButton.Click += (s, e) => AddSelectedMenuItem();

            removeSelectedButton = new Button
            {
                Text = "❌ Remove Item",
                Dock = DockStyle.Fill,
                BackColor = System.Drawing.Color.FromArgb(244, 67, 54),
                ForeColor = System.Drawing.Color.White,
                Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            removeSelectedButton.FlatAppearance.BorderSize = 0;
            removeSelectedButton.Click += (s, e) => RemoveSelectedOrderItem();

            clearOrderButton = new Button
            {
                Text = "🗑️ Clear All",
                Dock = DockStyle.Fill,
                BackColor = System.Drawing.Color.FromArgb(158, 158, 158),
                ForeColor = System.Drawing.Color.White,
                Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            clearOrderButton.FlatAppearance.BorderSize = 0;
            clearOrderButton.Click += (s, e) => SendChatCommand("clear");

            var checkoutButton = new Button
            {
                Text = "💳 Checkout",
                Dock = DockStyle.Fill,
                BackColor = System.Drawing.Color.FromArgb(33, 150, 243),
                ForeColor = System.Drawing.Color.White,
                Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            checkoutButton.FlatAppearance.BorderSize = 0;
            checkoutButton.Click += (s, e) => SendChatCommand("checkout");

            actionPanel.Controls.Add(addSelectedButton, 0, 0);
            actionPanel.Controls.Add(removeSelectedButton, 0, 1);
            actionPanel.Controls.Add(clearOrderButton, 0, 2);
            actionPanel.Controls.Add(checkoutButton, 0, 3);

            rightLayout.Controls.Add(menuSection, 0, 0);
            rightLayout.Controls.Add(orderSection, 0, 1);
            rightLayout.Controls.Add(actionPanel, 0, 2);

            rightPanel.Controls.Add(rightLayout);

            // Add all panels to main layout
            mainLayout.Controls.Add(sidebar, 0, 0);
            mainLayout.Controls.Add(chatPanel, 1, 0);
            mainLayout.Controls.Add(rightPanel, 2, 0);

            this.Controls.Add(mainLayout);
            this.FormClosing += (s, e) => DisconnectFromServer();
        }

        private async void ConnectToServer()
        {
            if (_isConnected)
            {
                MessageBox.Show("Already connected to server!");
                return;
            }

            try
            {
                connectButton.Enabled = false;
                connectButton.Text = "Connecting...";

                _tcpClient = new TcpClient();
                await _tcpClient.ConnectAsync(SERVER_IP, SERVER_PORT);
                _networkStream = _tcpClient.GetStream();
                _streamReader = new StreamReader(_networkStream, Encoding.UTF8);
                _streamWriter = new StreamWriter(_networkStream, Encoding.UTF8) { AutoFlush = true };

                _isConnected = true;
                connectButton.Text = "Connected";
                connectButton.BackColor = System.Drawing.Color.DarkGreen;
                connectButton.Enabled = false;
                disconnectButton.Enabled = true;

                AppendMessage("System", "Connected to server!");

                _cancellationTokenSource = new CancellationTokenSource();
                _ = ReceiveMessagesAsync(_cancellationTokenSource.Token);

                // Request menu automatically after connecting
                SendChatCommand("menu");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to connect: {ex.Message}");
                connectButton.Enabled = true;
                connectButton.Text = "Connect";
                connectButton.BackColor = System.Drawing.Color.SeaGreen;
            }
        }

        private void DisconnectFromServer()
        {
            if (_isConnected)
            {
                _cancellationTokenSource?.Cancel();
                _streamReader?.Dispose();
                _streamWriter?.Dispose();
                _networkStream?.Dispose();
                _tcpClient?.Dispose();
                _isConnected = false;

                connectButton.Enabled = true;
                connectButton.Text = "Connect";
                connectButton.BackColor = System.Drawing.Color.SeaGreen;
                disconnectButton.Enabled = false;

                AppendMessage("System", "Disconnected from server.");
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
            if (string.IsNullOrEmpty(message))
                return;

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
                _streamWriter.WriteLine(json);
            }
            catch (Exception ex)
            {
                AppendMessage("Error", $"Failed to send message: {ex.Message}");
            }
        }

        private void SendChatCommand(string cmd)
        {
            inputBox.Text = cmd;
            SendMessage();
        }

        private async Task ReceiveMessagesAsync(CancellationToken cancellationToken)
        {
            try
            {
                while (!cancellationToken.IsCancellationRequested && _isConnected)
                {
                    string json = await _streamReader.ReadLineAsync();

                    if (string.IsNullOrEmpty(json))
                    {
                        _isConnected = false;
                        AppendMessage("System", "Connection closed by server.");
                        break;
                    }

                    var response = JsonSerializer.Deserialize<ChatResponse>(json);
                    AppendMessage("Bot", response.Message);

                    // Populate menu if provided
                    if (response.MenuItems != null && response.MenuItems.Any())
                    {
                        PopulateMenu(response.MenuItems);
                    }

                    // Populate order list view if provided
                    if (response.CurrentOrder != null)
                    {
                        PopulateOrder(response.CurrentOrder);
                    }
                }
            }
            catch (Exception ex)
            {
                AppendMessage("Error", $"Connection error: {ex.Message}");
                _isConnected = false;
            }
        }

        private void PopulateMenu(System.Collections.Generic.List<MenuItem> menu)
        {
            if (InvokeRequired)
            {
                this.Invoke(new Action(() => PopulateMenu(menu)));
                return;
            }

            menuListView.Items.Clear();
            foreach (var item in menu)
            {
                var lvi = new ListViewItem(item.Id.ToString());
                lvi.SubItems.Add(item.Name);
                lvi.SubItems.Add(item.Price.ToString("C"));
                lvi.SubItems.Add(item.Description);
                lvi.Tag = item;
                menuListView.Items.Add(lvi);
            }
            if (menuListView.Items.Count > 0) menuListView.AutoResizeColumns(ColumnHeaderAutoResizeStyle.ColumnContent);
        }

        private void PopulateOrder(Order order)
        {
            if (InvokeRequired)
            {
                this.Invoke(new Action(() => PopulateOrder(order)));
                return;
            }

            orderListView.Items.Clear();
            foreach (var it in order.Items)
            {
                var lvi = new ListViewItem(it.ItemName);
                lvi.SubItems.Add(it.Quantity.ToString());
                lvi.SubItems.Add(it.UnitPrice.ToString("C"));
                lvi.SubItems.Add((it.Quantity * it.UnitPrice).ToString("C"));
                lvi.Tag = it;
                orderListView.Items.Add(lvi);
            }

            // Add a footer item showing total
            var totalItem = new ListViewItem("---");
            totalItem.SubItems.Add(string.Empty);
            totalItem.SubItems.Add("Total:");
            totalItem.SubItems.Add(order.TotalPrice.ToString("C"));
            totalItem.Font = new System.Drawing.Font(orderListView.Font, System.Drawing.FontStyle.Bold);
            orderListView.Items.Add(totalItem);

            orderListView.AutoResizeColumns(ColumnHeaderAutoResizeStyle.ColumnContent);
        }

        private void AddSelectedMenuItem()
        {
            if (!_isConnected)
            {
                MessageBox.Show("Please connect to the server first!");
                return;
            }

            if (menuListView.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select a menu item to add.");
                return;
            }

            var selected = menuListView.SelectedItems[0];
            var menuItem = selected.Tag as MenuItem;
            if (menuItem == null) return;

            // Default add quantity = 1
            SendChatCommand($"add {menuItem.Id} 1");
        }

        private void RemoveSelectedOrderItem()
        {
            if (!_isConnected)
            {
                MessageBox.Show("Please connect to the server first!");
                return;
            }

            if (orderListView.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select an order item to remove.");
                return;
            }

            var selected = orderListView.SelectedItems[0];
            var orderItem = selected.Tag as OrderItem;
            if (orderItem == null)
            {
                MessageBox.Show("Cannot remove this item (maybe it's the total row).");
                return;
            }

            // Use the server remove command by menu id
            SendChatCommand($"remove {orderItem.MenuItemId}");
        }

        private void AppendMessage(string sender, string message)
        {
            if (InvokeRequired)
            {
                this.Invoke(new Action(() => AppendMessage(sender, message)));
                return;
            }

            string timestamp = DateTime.Now.ToString("HH:mm:ss");
            string formattedMessage = $"[{timestamp}] {sender}: {message}{Environment.NewLine}";
            chatBox.AppendText(formattedMessage);
        }
    }
}
