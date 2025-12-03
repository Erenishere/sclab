using System;
using System.Collections.Generic;

namespace CoffeeShopCommon
{
    // Represents a coffee menu item
    public class MenuItem
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string Description { get; set; }
    }

    // Represents a single item in an order
    public class OrderItem
    {
        public int MenuItemId { get; set; }
        public string ItemName { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public string Notes { get; set; } // Special requests like "extra hot" or "no sugar"
    }

    // Represents a complete order
    public class Order
    {
        public int OrderId { get; set; }
        public DateTime OrderDate { get; set; }
        public List<OrderItem> Items { get; set; } = new List<OrderItem>();
        public decimal TotalPrice { get; set; }
        public string Status { get; set; } // Pending, Preparing, Ready, Completed
        public string CustomerName { get; set; }
    }

    // Represents a chat message between client and chatbot
    public class ChatMessage
    {
        public string Sender { get; set; } // "User" or "Bot"
        public string Message { get; set; }
        public DateTime Timestamp { get; set; }
    }

    // Request/Response for communication
    public class ChatRequest
    {
        public string UserId { get; set; }
        public string Message { get; set; }
    }

    public class ChatResponse
    {
        public string Message { get; set; }
        public Order CurrentOrder { get; set; }
        public List<MenuItem> MenuItems { get; set; }
        public bool IsError { get; set; }
    }
}
