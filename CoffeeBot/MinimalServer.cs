using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace MinimalCoffeeServer
{
    // Simple models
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

    // Simple ChatBot
    public class CoffeeChatBot
    {
        private Dictionary<string, List<string>> _orders = new Dictionary<string, List<string>>();

        public string ProcessMessage(string userId, string message)
        {
            message = message.ToLower().Trim();

            if (message == "menu")
            {
                return "☕ Coffee Menu:\n" +
                       "1. Espresso - $2.50\n" +
                       "2. Americano - $3.00\n" +
                       "3. Cappuccino - $3.50\n" +
                       "4. Latte - $3.75\n" +
                       "5. Mocha - $4.00\n" +
                       "Type 'add [number]' to order (e.g., 'add 3')";
            }
            else if (message.StartsWith("add "))
            {
                if (!_orders.ContainsKey(userId))
                    _orders[userId] = new List<string>();

                string item = message.Replace("add ", "").Trim();
                _orders[userId].Add(item);
                return $"✓ Added item {item} to your order!\nTotal items: {_orders[userId].Count}\nType 'view order' to see your order.";
            }
            else if (message == "view order" || message == "order")
            {
                if (_orders.ContainsKey(userId) && _orders[userId].Count > 0)
                {
                    return "📋 Your Order:\n" + string.Join("\n", _orders[userId]) + 
                           "\n\nType 'checkout' to complete order.";
                }
                return "Your order is empty. Type 'menu' to see options.";
            }
            else if (message == "checkout")
            {
                if (_orders.ContainsKey(userId) && _orders[userId].Count > 0)
                {
                    int count = _orders[userId].Count;
                    _orders[userId].Clear();
                    return $"✓ Order confirmed! {count} item(s) ordered.\nThank you for your purchase! 😊";
                }
                return "Your order is empty.";
            }
            else if (message == "clear")
            {
                if (_orders.ContainsKey(userId))
                    _orders[userId].Clear();
                return "Order cleared.";
            }
            else if (message == "help")
            {
                return "Available commands:\n" +
                       "• menu - View coffee menu\n" +
                       "• add [number] - Add item to order\n" +
                       "• view order - See current order\n" +
                       "• checkout - Complete order\n" +
                       "• clear - Clear order\n" +
                       "• help - Show this help";
            }

            return "Type 'help' for available commands or 'menu' to see coffee options.";
        }
    }

    class Program
    {
        private static CoffeeChatBot _chatBot = new CoffeeChatBot();
        private const int PORT = 8888;

        static async Task Main(string[] args)
        {
            TcpListener server = new TcpListener(IPAddress.Loopback, PORT);
            server.Start();

            Console.WriteLine("╔════════════════════════════════════╗");
            Console.WriteLine("║  ☕ Coffee Shop Server Started    ║");
            Console.WriteLine($"║     Port: {PORT}                      ║");
            Console.WriteLine("╚════════════════════════════════════╝");
            Console.WriteLine("\nWaiting for clients...\n");

            try
            {
                while (true)
                {
                    TcpClient client = await server.AcceptTcpClientAsync();
                    Console.WriteLine($"✓ Client connected: {client.Client.RemoteEndPoint}");
                    _ = HandleClientAsync(client);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Server error: {ex.Message}");
            }
            finally
            {
                server.Stop();
            }
        }

        private static async Task HandleClientAsync(TcpClient client)
        {
            string clientId = Guid.NewGuid().ToString().Substring(0, 8);

            try
            {
                using (client)
                using (NetworkStream stream = client.GetStream())
                using (StreamReader reader = new StreamReader(stream, Encoding.UTF8))
                using (StreamWriter writer = new StreamWriter(stream, Encoding.UTF8) { AutoFlush = true })
                {
                    Console.WriteLine($"[{clientId}] Session started");

                    // Send welcome message
                    var welcome = new ChatResponse
                    {
                        Message = "Welcome to Coffee Shop ChatBot! ☕\nType 'help' for commands or 'menu' to see options.",
                        IsError = false
                    };
                    await writer.WriteLineAsync(JsonSerializer.Serialize(welcome));

                    while (true)
                    {
                        string jsonMessage = await reader.ReadLineAsync();

                        if (string.IsNullOrEmpty(jsonMessage))
                        {
                            Console.WriteLine($"[{clientId}] Disconnected");
                            break;
                        }

                        try
                        {
                            var request = JsonSerializer.Deserialize<ChatRequest>(jsonMessage);
                            Console.WriteLine($"[{clientId}] → {request.Message}");

                            string botReply = _chatBot.ProcessMessage(clientId, request.Message);
                            Console.WriteLine($"[{clientId}] ← {botReply.Substring(0, Math.Min(40, botReply.Length))}...");

                            var response = new ChatResponse
                            {
                                Message = botReply,
                                IsError = false
                            };

                            await writer.WriteLineAsync(JsonSerializer.Serialize(response));
                        }
                        catch (JsonException ex)
                        {
                            Console.WriteLine($"[{clientId}] JSON error: {ex.Message}");
                            var error = new ChatResponse
                            {
                                Message = "Error processing message.",
                                IsError = true
                            };
                            await writer.WriteLineAsync(JsonSerializer.Serialize(error));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[{clientId}] Error: {ex.Message}");
            }
        }
    }
}
