# ☕ Minimal Coffee Shop ChatBot

Simple TCP client-server application for ordering coffee.

## Quick Start

### 1. Run the Server

```bash
# Compile and run
csc MinimalServer.cs
MinimalServer.exe
```

Or use .NET CLI:
```bash
dotnet new console -n CoffeeServer
# Copy MinimalServer.cs content to Program.cs
dotnet run
```

### 2. Run the Client

```bash
# Compile and run
csc /target:winexe /r:System.Windows.Forms.dll MinimalClient.cs
MinimalClient.exe
```

Or use .NET CLI:
```bash
dotnet new winforms -n CoffeeClient
# Copy MinimalClient.cs content to Form1.cs
dotnet run
```

### 3. Use the Application

1. Click **Connect** button in the client
2. Type `menu` to see coffee options
3. Type `add 3` to add Cappuccino to order
4. Type `view order` to see your order
5. Type `checkout` to complete order

## Available Commands

- `menu` - View coffee menu
- `add [number]` - Add item to order (e.g., `add 3`)
- `view order` - See current order
- `checkout` - Complete order
- `clear` - Clear order
- `help` - Show help

## Features

✅ Async TCP communication  
✅ JSON message format  
✅ Multiple client support  
✅ Simple chatbot logic  
✅ Order management  
✅ Clean error handling  

## Requirements

- .NET 5.0 or later
- Windows OS (for WinForms client)
