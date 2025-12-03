using CoffeeShopCommon;
using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace CoffeeShopServer
{
    class Program
    {
        private static CoffeeChatBot _chatBot;
        private static TcpListener _tcpListener;
        private const int PORT = 5000;

        static async Task Main(string[] args)
        {
            _chatBot = new CoffeeChatBot();
            _tcpListener = new TcpListener(IPAddress.Loopback, PORT);
            _tcpListener.Start();

            Console.WriteLine($"☕ Coffee Shop ChatBot Server Started on port {PORT}");
            Console.WriteLine("Waiting for client connections...\n");

            try
            {
                while (true)
                {
                    TcpClient client = await _tcpListener.AcceptTcpClientAsync();
                    Console.WriteLine($"Client connected: {client.Client.RemoteEndPoint}");
                    _ = HandleClientAsync(client);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Server error: {ex.Message}");
            }
        }

        private static async Task HandleClientAsync(TcpClient client)
        {
            try
            {
                using (client)
                using (NetworkStream stream = client.GetStream())
                using (StreamReader reader = new StreamReader(stream, Encoding.UTF8))
                using (StreamWriter writer = new StreamWriter(stream, Encoding.UTF8) { AutoFlush = true })
                {
                    string userId = Guid.NewGuid().ToString().Substring(0, 8);
                    Console.WriteLine($"[{userId}] Client session started");

                    // Send welcome message
                    var welcomeResponse = new ChatResponse
                    {
                        Message = "Welcome to Coffee Shop ChatBot! 😊\nType 'help' for available commands or 'menu' to see our coffee options.",
                        IsError = false
                    };
                    await writer.WriteLineAsync(JsonSerializer.Serialize(welcomeResponse));

                    while (true)
                    {
                        string jsonMessage = await reader.ReadLineAsync();

                        if (string.IsNullOrEmpty(jsonMessage))
                        {
                            break;
                        }

                        try
                        {
                            var request = JsonSerializer.Deserialize<ChatRequest>(jsonMessage);
                            Console.WriteLine($"[{userId}] User: {request.Message}");

                            var response = _chatBot.ProcessMessage(userId, request.Message);
                            Console.WriteLine($"[{userId}] Bot: {response.Message.Substring(0, Math.Min(50, response.Message.Length))}...");

                            await writer.WriteLineAsync(JsonSerializer.Serialize(response));
                        }
                        catch (JsonException ex)
                        {
                            Console.WriteLine($"[{userId}] JSON parsing error: {ex.Message}");
                            var errorResponse = new ChatResponse
                            {
                                Message = "Error processing your message. Please try again.",
                                IsError = true
                            };
                            await writer.WriteLineAsync(JsonSerializer.Serialize(errorResponse));
                        }
                    }

                    Console.WriteLine($"[{userId}] Client disconnected");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Client handling error: {ex.Message}");
            }
        }
    }
}
