# Project Structure & Architecture

## Directory Layout

```
CoffeeShopSolution/
│
├── CoffeeShopSolution.sln              # Main solution file
├── README.md                           # Comprehensive documentation
├── QUICKSTART.md                       # Quick start guide
├── config.json                         # Configuration file
│
├── CoffeeShopCommon/                   # Shared Library (Class Library)
│   ├── CoffeeShopCommon.csproj        # Project file
│   ├── Models.cs                       # Data models
│   ├── bin/                           # Compiled output
│   └── obj/                           # Object files
│
├── CoffeeShopServer/                   # Server Application (Console)
│   ├── CoffeeShopServer.csproj        # Project file with Common reference
│   ├── Program.cs                      # TCP Server entry point (main logic)
│   ├── CoffeeChatBot.cs               # ChatBot intelligence & order processing
│   ├── bin/                           # Compiled output
│   └── obj/                           # Object files
│
└── CoffeeShopClient/                   # Client Application (Windows Forms)
    ├── CoffeeShopClient.csproj        # Project file with Common reference
    ├── Program.cs                      # WinForms entry point
    ├── Form1.cs                        # Main form logic (chat interface)
    ├── Form1.Designer.cs              # Designer-generated code
    ├── Form1.resx                     # Form resources
    ├── bin/                           # Compiled output
    └── obj/                           # Object files
```

## Layer Architecture

```
┌─────────────────────────────────────────┐
│     CoffeeShopClient (Windows Forms)    │
│  - UI Layer (TextBox, Buttons)          │
│  - TCP Client Communication             │
│  - Message Rendering                    │
└────────────────┬────────────────────────┘
                 │
         TCP/IP Connection (Port 5000)
                 │
         ┌───────▼────────────────────────┐
         │  CoffeeShopServer (Console)    │
         │  - TCP Server (Listen)         │
         │  - Client Session Manager      │
         │  - Message Routing             │
         └────────────┬────────────────────┘
                      │
         ┌────────────▼──────────────────┐
         │  CoffeeChatBot Engine         │
         │  - Natural Language Processing│
         │  - Order Logic                │
         │  - Menu Management            │
         │  - User Session State         │
         └────────────┬──────────────────┘
                      │
         ┌────────────▼──────────────────┐
         │ CoffeeShopCommon (Shared)     │
         │ - Data Models                 │
         │ - Request/Response DTOs       │
         │ - Order Objects               │
         └───────────────────────────────┘
```

## Data Models (CoffeeShopCommon)

### MenuItem
```csharp
public class MenuItem
{
    public int Id { get; set; }                  // Unique identifier (1-8)
    public string Name { get; set; }             // Coffee name
    public decimal Price { get; set; }           // Price in dollars
    public string Description { get; set; }     // Item description
}
```

### OrderItem
```csharp
public class OrderItem
{
    public int MenuItemId { get; set; }          // Reference to MenuItem
    public string ItemName { get; set; }         // Name for display
    public int Quantity { get; set; }            // How many ordered
    public decimal UnitPrice { get; set; }       // Price per unit
    public string Notes { get; set; }            // Special requests
}
```

### Order
```csharp
public class Order
{
    public int OrderId { get; set; }             // Unique order number
    public DateTime OrderDate { get; set; }      // When order created
    public List<OrderItem> Items { get; set; }   // Items in order
    public decimal TotalPrice { get; set; }      // Sum of all items
    public string Status { get; set; }           // Pending/Preparing/Ready/Completed
    public string CustomerName { get; set; }     // Optional customer name
}
```

### Communication DTOs
```csharp
public class ChatRequest
{
    public string UserId { get; set; }           // Unique user session
    public string Message { get; set; }          // User input
}

public class ChatResponse
{
    public string Message { get; set; }          // Bot reply
    public Order CurrentOrder { get; set; }      // Current user's order
    public List<MenuItem> MenuItems { get; set; }// Menu if requested
    public bool IsError { get; set; }            // Error flag
}
```

## Flow Diagram

### User Places an Order

```
┌─ User ──────────────────────────────────────────────────┐
│                                                          │
│  1. Clicks "Connect" button                             │
│     ↓                                                    │
│  2. Client connects to server (TCP)                    │
│     ↓                                                    │
│  3. Types "menu"                                        │
│     ↓                                                    │
│  4. Client sends ChatRequest:                          │
│     {"UserId": "abc123", "Message": "menu"}             │
│     ↓                                                    │
└─────┼──────────────────────────────────────────────────┘
      │ (TCP/IP Port 5000)
      ↓
┌─ Server ─────────────────────────────────────────────┐
│                                                       │
│  5. Receives ChatRequest                             │
│     ↓                                                 │
│  6. Routes to CoffeeChatBot.ProcessMessage()         │
│     ↓                                                 │
│  7. ChatBot parses command "menu"                    │
│     ↓                                                 │
│  8. ChatBot builds response with menu items          │
│     ↓                                                 │
│  9. Server creates ChatResponse with:               │
│     - Message: "Here's our menu: ..."               │
│     - MenuItems: List of all coffees                │
│     ↓                                                 │
│ 10. Server serializes to JSON and sends to client   │
│                                                       │
└─────┬──────────────────────────────────────────────┘
      │ (JSON response)
      ↓
┌─ Client ────────────────────────────────┐
│                                          │
│ 11. Receives ChatResponse JSON           │
│     ↓                                    │
│ 12. Deserializes ChatResponse            │
│     ↓                                    │
│ 13. Displays message in chatBox          │
│     ↓                                    │
│ 14. User sees menu and types "add 3 2"  │
│     ↓ (Loop continues)                  │
│ 15. Process repeats from step 4          │
│                                          │
└──────────────────────────────────────────┘
```

## Key Components

### CoffeeChatBot.cs
- **Method**: `ProcessMessage(userId, userMessage)` 
- **Returns**: ChatResponse with message and order data
- **Features**:
  - Menu management (8 coffee items)
  - Order tracking per user session
  - Command parsing (menu, add, remove, checkout, etc.)
  - Order calculations (totals, item removals)
  - Session state management

### Program.cs (Server)
- **Method**: `Main()` - Starts TCP listener on port 5000
- **Method**: `HandleClientAsync()` - Processes individual client connections
- **Features**:
  - Async TCP server
  - Multiple simultaneous clients
  - JSON serialization/deserialization
  - Session management per connected client

### Form1.cs (Client)
- **Method**: `ConnectToServer()` - Establishes TCP connection
- **Method**: `SendMessage()` - Sends user input to server
- **Method**: `ReceiveMessagesAsync()` - Listens for server responses
- **Features**:
  - Windows Forms UI
  - Chat display (TextBox)
  - Message input (TextBox)
  - Connection management
  - Async message receiving

## Dependencies

### CoffeeShopCommon
- No external dependencies
- .NET 9.0 Standard Library only

### CoffeeShopServer
- References: CoffeeShopCommon
- Uses: System.Net.Sockets, System.Text.Json

### CoffeeShopClient
- References: CoffeeShopCommon
- Uses: System.Windows.Forms, System.Net.Sockets, System.Text.Json
- Platform: Windows-specific (winforms)

## Build & Deployment

### Building
```bash
dotnet build                    # Builds all projects
dotnet build --configuration Release  # Release build
```

### Running
```bash
# Terminal 1
cd CoffeeShopServer && dotnet run

# Terminal 2
cd CoffeeShopClient && dotnet run
```

### Publishing
```bash
dotnet publish -c Release -r win-x64    # Windows 64-bit standalone
```

## Performance Characteristics

- **Concurrency**: Server handles multiple clients simultaneously with async/await
- **Memory**: Session-based in-memory storage (no database)
- **Communication**: JSON over TCP (efficient for small messages)
- **Response Time**: < 100ms per message typically
- **Scalability**: Limited by available memory and network bandwidth

## Security Considerations

Current implementation features:
- ✅ Local network only (127.0.0.1)
- ✅ Async I/O (safe message handling)
- ❌ No authentication
- ❌ No encryption
- ❌ No input validation (potential for injection)
- ❌ No rate limiting

**Production Recommendations**:
- Add user authentication
- Implement HTTPS/TLS encryption
- Add input validation and sanitization
- Implement rate limiting
- Add database persistence
- Add error logging and monitoring

---

**Architecture Version**: 1.0  
**Last Updated**: December 3, 2025  
**Platform**: .NET 9.0 / Windows
