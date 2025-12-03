using CoffeeShopCommon;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CoffeeShopServer
{
    public class CoffeeChatBot
    {
        private List<MenuItem> _menu;
        private Dictionary<string, Order> _userOrders;

        public CoffeeChatBot()
        {
            InitializeMenu();
            _userOrders = new Dictionary<string, Order>();
        }

        private void InitializeMenu()
        {
            _menu = new List<MenuItem>
            {
                new MenuItem { Id = 1, Name = "Espresso", Price = 2.50m, Description = "Strong single shot of espresso" },
                new MenuItem { Id = 2, Name = "Americano", Price = 3.00m, Description = "Espresso with hot water" },
                new MenuItem { Id = 3, Name = "Cappuccino", Price = 3.50m, Description = "Espresso with steamed milk and foam" },
                new MenuItem { Id = 4, Name = "Latte", Price = 3.75m, Description = "Espresso with lots of steamed milk" },
                new MenuItem { Id = 5, Name = "Mocha", Price = 4.00m, Description = "Espresso with steamed milk and chocolate" },
                new MenuItem { Id = 6, Name = "Macchiato", Price = 3.25m, Description = "Espresso marked with small amount of milk" },
                new MenuItem { Id = 7, Name = "Iced Coffee", Price = 3.50m, Description = "Chilled coffee served over ice" },
                new MenuItem { Id = 8, Name = "Cold Brew", Price = 3.75m, Description = "Smooth cold brew concentrate" }
            };
        }

        public ChatResponse ProcessMessage(string userId, string userMessage)
        {
            var response = new ChatResponse();
            userMessage = userMessage.ToLower().Trim();

            // Initialize user order if not exists
            if (!_userOrders.ContainsKey(userId))
            {
                _userOrders[userId] = new Order { OrderId = new Random().Next(10000), OrderDate = DateTime.Now };
            }

            var currentOrder = _userOrders[userId];

            // Handle menu request
            if (userMessage.Contains("menu") || userMessage.Contains("show menu") || userMessage.Contains("what do you have"))
            {
                response.Message = "☕ COFFEE MENU\n";
                response.Message += "═══════════════════════════════════════════════════════════════════\n";
                response.Message += String.Format("{0,-4} {1,-15} {2,-10} {3}\n", "ID", "NAME", "PRICE", "DESCRIPTION");
                response.Message += "───────────────────────────────────────────────────────────────────\n";
                
                foreach (var item in _menu)
                {
                    response.Message += String.Format("{0,-4} {1,-15} ${2,-9:F2} {3}\n", 
                        item.Id, 
                        item.Name, 
                        item.Price, 
                        item.Description);
                }
                
                response.Message += "═══════════════════════════════════════════════════════════════════\n";
                response.Message += "\n💡 To order: Type 'add [ID] [quantity]' (e.g., 'add 3 2' for 2 Cappuccinos)";
                response.MenuItems = _menu;
            }

            // Handle adding items to order
            else if (userMessage.Contains("add"))
            {
                response = ProcessAddItem(userMessage, currentOrder);
            }

            // Handle viewing current order
            else if (userMessage.Contains("order") && (userMessage.Contains("view") || userMessage.Contains("show") || userMessage.Contains("what")))
            {
                response = GetOrderSummary(currentOrder);
            }

            // Handle removing items
            else if (userMessage.Contains("remove") || userMessage.Contains("delete"))
            {
                response = ProcessRemoveItem(userMessage, currentOrder);
            }

            // Handle checkout
            else if (userMessage.Contains("checkout") || userMessage.Contains("confirm") || userMessage.Contains("pay"))
            {
                response = ProcessCheckout(currentOrder, userId);
            }

            // Handle clearing order
            else if (userMessage.Contains("clear") || userMessage.Contains("cancel"))
            {
                _userOrders[userId] = new Order { OrderId = new Random().Next(10000), OrderDate = DateTime.Now };
                response.Message = "Your order has been cleared. What would you like to order?";
            }

            // Handle greetings
            else if (userMessage.Contains("hello") || userMessage.Contains("hi") || userMessage.Contains("hey"))
            {
                response.Message = "Hello! Welcome to our coffee shop! 😊 Type 'menu' to see what we have, or say 'add [number] [quantity]' to order. How can I help you?";
            }

            // Handle help
            else if (userMessage.Contains("help") || userMessage.Contains("?"))
            {
                response.Message = "📋 AVAILABLE COMMANDS\n";
                response.Message += "═══════════════════════════════════════════════════════════\n";
                response.Message += "☕ menu                    - View coffee menu\n";
                response.Message += "➕ add [ID] [qty]          - Add item (e.g., 'add 3 2')\n";
                response.Message += "👁️  view order              - See your current order\n";
                response.Message += "❌ remove [ID]             - Remove item from order\n";
                response.Message += "💳 checkout                - Complete your order\n";
                response.Message += "🗑️  clear                   - Clear your order\n";
                response.Message += "❓ help                    - Show this help\n";
                response.Message += "═══════════════════════════════════════════════════════════";
            }

            else
            {
                response.Message = "I'm sorry, I didn't understand that. Type 'help' for available commands.";
            }

            response.CurrentOrder = currentOrder;
            response.IsError = false;

            return response;
        }

        private ChatResponse ProcessAddItem(string userMessage, Order order)
        {
            var response = new ChatResponse();
            var parts = userMessage.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length < 2)
            {
                response.Message = "Please specify the item number. Example: 'add 3 2' for 2 Cappuccinos";
                response.IsError = true;
                return response;
            }

            if (!int.TryParse(parts[1], out int itemId) || itemId < 1 || itemId > _menu.Count)
            {
                response.Message = $"Invalid item number. Please choose between 1 and {_menu.Count}";
                response.IsError = true;
                return response;
            }

            int quantity = 1;
            if (parts.Length > 2 && int.TryParse(parts[2], out int q) && q > 0)
            {
                quantity = q;
            }

            var menuItem = _menu.FirstOrDefault(m => m.Id == itemId);
            if (menuItem == null)
            {
                response.Message = "Item not found!";
                response.IsError = true;
                return response;
            }

            // Check if item already in order
            var existingItem = order.Items.FirstOrDefault(i => i.MenuItemId == itemId);
            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
            }
            else
            {
                order.Items.Add(new OrderItem
                {
                    MenuItemId = itemId,
                    ItemName = menuItem.Name,
                    Quantity = quantity,
                    UnitPrice = menuItem.Price
                });
            }

            order.TotalPrice = order.Items.Sum(i => i.Quantity * i.UnitPrice);

            response.Message = $"Added {quantity} {menuItem.Name}(s) to your order. Total: ${order.TotalPrice:F2}";
            response.CurrentOrder = order;

            return response;
        }

        private ChatResponse ProcessRemoveItem(string userMessage, Order order)
        {
            var response = new ChatResponse();
            var parts = userMessage.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length < 2 || !int.TryParse(parts[1], out int itemId))
            {
                response.Message = "Please specify which item to remove. Example: 'remove 3'";
                response.IsError = true;
                return response;
            }

            var itemToRemove = order.Items.FirstOrDefault(i => i.MenuItemId == itemId);
            if (itemToRemove == null)
            {
                response.Message = "Item not found in your order!";
                response.IsError = true;
                return response;
            }

            order.Items.Remove(itemToRemove);
            order.TotalPrice = order.Items.Sum(i => i.Quantity * i.UnitPrice);

            response.Message = $"Removed {itemToRemove.ItemName} from your order. Total: ${order.TotalPrice:F2}";
            response.CurrentOrder = order;

            return response;
        }

        private ChatResponse GetOrderSummary(Order order)
        {
            var response = new ChatResponse();

            if (order.Items.Count == 0)
            {
                response.Message = "🛒 Your order is empty. Type 'menu' to see our options!";
            }
            else
            {
                response.Message = "🛒 YOUR CURRENT ORDER\n";
                response.Message += "═══════════════════════════════════════════════════════════\n";
                response.Message += String.Format("{0,-20} {1,-6} {2,-10} {3}\n", "ITEM", "QTY", "UNIT", "SUBTOTAL");
                response.Message += "───────────────────────────────────────────────────────────\n";
                
                foreach (var item in order.Items)
                {
                    response.Message += String.Format("{0,-20} {1,-6} ${2,-9:F2} ${3:F2}\n", 
                        item.ItemName, 
                        item.Quantity, 
                        item.UnitPrice, 
                        item.Quantity * item.UnitPrice);
                }
                
                response.Message += "═══════════════════════════════════════════════════════════\n";
                response.Message += String.Format("{0,-20} {1,-6} {2,-10} ${3:F2}\n", "", "", "TOTAL:", order.TotalPrice);
                response.Message += "\n💳 Type 'checkout' to complete your order";
            }

            response.CurrentOrder = order;
            return response;
        }

        private ChatResponse ProcessCheckout(Order order, string userId)
        {
            var response = new ChatResponse();

            if (order.Items.Count == 0)
            {
                response.Message = "Your order is empty! Add some items before checking out.";
                response.IsError = true;
            }
            else
            {
                order.Status = "Pending";
                response.Message = $"✓ Order confirmed!\n" +
                                 $"Order ID: {order.OrderId}\n" +
                                 $"Total: ${order.TotalPrice:F2}\n" +
                                 $"Your order is being prepared. Thank you for your purchase!";
                response.CurrentOrder = order;

                // Create new order for future purchases
                _userOrders[userId] = new Order { OrderId = new Random().Next(10000), OrderDate = DateTime.Now };
            }

            return response;
        }
    }
}
