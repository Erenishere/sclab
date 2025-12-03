# ☕ Coffee Shop ChatBot Solution

A C# application featuring a chatbot for ordering coffee from a coffee shop using Windows Forms client and TCP-based server communication.

## Project Structure

```
CoffeeShopSolution/
├── CoffeeShopCommon/          # Shared models and data structures
│   └── Models.cs              # Data models for orders, menu items, and chat
├── CoffeeShopServer/          # Console-based server application
│   ├── Program.cs             # TCP server and client handling
│   └── CoffeeChatBot.cs       # ChatBot business logic
├── CoffeeShopClient/          # Windows Forms client application
│   ├── Form1.cs               # Main UI with chat interface
│   ├── Form1.Designer.cs      # Designer file
│   └── Program.cs             # WinForms entry point
└── CoffeeShopSolution.sln     # Solution file
```

## Features

### ChatBot Capabilities
- **Menu Display**: View available coffee options with prices
- **Order Management**: Add items to order, remove items, view order summary
- **Natural Language Processing**: Understands common commands
- **Order Tracking**: Maintains order information with ID and total price
- **Special Notes**: Supports custom requests for each item

### Available Commands
- `menu` - Display all available coffee options
- `add [number] [quantity]` - Add items to order (e.g., "add 3 2" for 2 Cappuccinos)
- `view order` - See current order summary
- `remove [number]` - Remove an item from order
- `checkout` - Complete and submit the order
- `clear` - Clear current order
- `help` - Show available commands

### Menu Items
1. **Espresso** - $2.50 - Strong single shot of espresso
2. **Americano** - $3.00 - Espresso with hot water
3. **Cappuccino** - $3.50 - Espresso with steamed milk and foam
4. **Latte** - $3.75 - Espresso with lots of steamed milk
5. **Mocha** - $4.00 - Espresso with steamed milk and chocolate
6. **Macchiato** - $3.25 - Espresso marked with small amount of milk
7. **Iced Coffee** - $3.50 - Chilled coffee served over ice
8. **Cold Brew** - $3.75 - Smooth cold brew concentrate

## Requirements

- .NET 9.0 SDK or later
- Windows OS (for Windows Forms client)

## Building the Solution

1. Navigate to the solution directory:
```bash
cd CoffeeShopSolution
```

2. Build the solution:
```bash
dotnet build
```

## Running the Application

### Step 1: Start the Server

Open a terminal and run:
```bash
cd CoffeeShopServer
dotnet run
```

You should see:
```
☕ Coffee Shop ChatBot Server Started on port 5000
Waiting for client connections...
```

### Step 2: Start the Client

Open another terminal and run:
```bash
cd CoffeeShopClient
dotnet run
```

### Step 3: Use the Client

1. Click the **Connect** button to establish connection with the server
2. Once connected, you'll see "Connected to server!" and a welcome message
3. Type your commands in the text box at the bottom
4. Press Ctrl+Enter or click **Send** to send messages
5. The chatbot will respond with order information

## Example Conversation

```
System: Connected to server!
Bot: Welcome to Coffee Shop ChatBot! 😊
     Type 'help' for available commands or 'menu' to see our coffee options.

You: menu
Bot: Here's our menu:
     1. Espresso - $2.50 (Strong single shot of espresso)
     2. Americano - $3.00 (Espresso with hot water)
     ...

You: add 3 2
Bot: Added 2 Cappuccino(s) to your order. Total: $7.00

You: add 5 1
Bot: Added 1 Mocha(s) to your order. Total: $11.00

You: view order
Bot: Your current order:
     - 2x Cappuccino @ $3.50 = $7.00
     - 1x Mocha @ $4.00 = $4.00
     
     Total: $11.00

You: checkout
Bot: ✓ Order confirmed!
     Order ID: 54321
     Total: $11.00
     Your order is being prepared. Thank you for your purchase!
```

## Technical Details

### Communication Protocol
- **Protocol**: TCP/IP
- **Port**: 5000
- **Data Format**: JSON
- **Server IP**: 127.0.0.1 (localhost)

### Message Structure

#### Client Request
```json
{
  "UserId": "client",
  "Message": "add 3 2"
}
```

#### Server Response
```json
{
  "Message": "Added 2 Cappuccino(s) to your order. Total: $7.00",
  "CurrentOrder": {
    "OrderId": 54321,
    "OrderDate": "2025-12-03T10:30:00",
    "Items": [...],
    "TotalPrice": 7.00,
    "Status": "Pending",
    "CustomerName": null
  },
  "MenuItems": null,
  "IsError": false
}
```

### Architecture

**Server (CoffeeShopServer)**
- Implements TCP server using `TcpListener`
- Handles multiple client connections asynchronously
- Uses `CoffeeChatBot` class for order processing logic
- Session-based order management per user

**Client (CoffeeShopClient)**
- Windows Forms UI with chat interface
- TCP client connection to server
- Asynchronous message receiving with `StreamReader`
- Message serialization/deserialization using `System.Text.Json`

**Common (CoffeeShopCommon)**
- Shared data models: `MenuItem`, `OrderItem`, `Order`, `ChatMessage`, `ChatRequest`, `ChatResponse`

## Project Classes

### CoffeeShopCommon
- `MenuItem` - Represents a coffee product
- `OrderItem` - Single item in an order with quantity
- `Order` - Complete customer order with items and total
- `ChatMessage` - Single chat message with timestamp
- `ChatRequest` - Client request to server
- `ChatResponse` - Server response with order and menu info

### CoffeeShopServer
- `Program` - TCP server main logic with client connection handling
- `CoffeeChatBot` - NLP and order processing engine

### CoffeeShopClient
- `Form1` - Windows Forms UI with chat display and input

## Future Enhancements

- User authentication and customer profiles
- Order history and tracking
- Database integration for persistent storage
- Payment processing integration
- Mobile client support
- Advanced NLP with sentiment analysis
- Admin panel for managing menu items
- Order status notifications
- Rating and review system

## Troubleshooting

### Connection Failed
- Ensure the server is running first on port 5000
- Check firewall settings
- Verify localhost is accessible

### JSON Parsing Error
- Ensure both client and server are using compatible versions
- Check network connection stability

### No Response from Bot
- Verify the server terminal shows incoming messages
- Check that input format is correct
- Ensure Ctrl+Enter or Send button is used to submit

## License

This project is provided as-is for educational purposes.

---

**Developed with ❤️ using C# and .NET 9.0**
