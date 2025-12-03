# How to Run Coffee Shop ChatBot

## Method 1: Batch Script (Recommended for Windows Users)

Simply double-click:
```
run.bat
```

This will automatically:
1. Check if .NET SDK is installed
2. Start the Server in one console window
3. Start the Client (Windows Forms) in another window
4. Display all status messages

**Advantages:**
- ✅ Single click to start everything
- ✅ Automatically opens both windows
- ✅ Easy to understand output

---

## Method 2: PowerShell Script

Open PowerShell and run:
```powershell
# First, allow script execution (one-time setup)
Set-ExecutionPolicy -ExecutionPolicy RemoteSigned -Scope CurrentUser

# Then run the launcher
.\run.ps1
```

**Advantages:**
- ✅ Colored output (easier to read)
- ✅ Better error messages
- ✅ Works with newer PowerShell versions

---

## Method 3: Manual Startup (Two Terminals)

### Terminal 1 - Start the Server:
```bash
cd C:\Users\DC\Desktop\ccn\CoffeeShopSolution\CoffeeShopServer
dotnet run
```

Expected output:
```
☕ Coffee Shop ChatBot Server Started on port 5000
Waiting for client connections...
```

### Terminal 2 - Start the Client:
```bash
cd C:\Users\DC\Desktop\ccn\CoffeeShopSolution\CoffeeShopClient
dotnet run
```

A Windows Forms window titled "☕ Coffee Shop OrderBot" should appear.

**Advantages:**
- ✅ Full control over each component
- ✅ Can see detailed output
- ✅ Can restart individual components

---

## Method 4: Build First, Then Run

If you haven't built the solution yet:

```bash
# Build all projects
cd C:\Users\DC\Desktop\ccn\CoffeeShopSolution
dotnet build

# Then use any method above to run
```

---

## Getting Started with the Client

Once the Windows Forms client launches:

1. **Click "Connect" Button**
   - Establishes connection to server
   - Should show "Connected" and disable the button

2. **Type a Command**
   - Try: `help` or `menu`

3. **Send Message**
   - Press `Ctrl+Enter` OR click "Send" button

4. **Place an Order**
   - Type: `menu`
   - Type: `add 1 2` (2 espressos)
   - Type: `view order`
   - Type: `checkout`

---

## Troubleshooting

### Issue: "Port 5000 already in use"
**Solution:** Kill existing process:
```bash
netstat -ano | findstr :5000
taskkill /PID <PID> /F
```

### Issue: ".NET SDK not found"
**Solution:** Install .NET 9.0:
- Download from: https://dotnet.microsoft.com/download
- Choose: .NET 9.0
- Run the installer and restart

### Issue: Client won't connect
**Solution:**
1. Verify server is running (check Terminal 1)
2. Check firewall isn't blocking port 5000
3. Restart both applications

### Issue: Script execution error in PowerShell
**Solution:** Run this once in PowerShell:
```powershell
Set-ExecutionPolicy -ExecutionPolicy RemoteSigned -Scope CurrentUser
```

### Issue: Can't find the solution folder
**Solution:** Navigate correctly:
```bash
cd C:\Users\DC\Desktop\ccn\CoffeeShopSolution
dir  # Should show these folders and files
```

---

## Project Files Summary

```
C:\Users\DC\Desktop\ccn\CoffeeShopSolution\
│
├── run.bat                 ← Double-click this
├── run.ps1                 ← Or run this in PowerShell
├── README.md               ← Full documentation
├── QUICKSTART.md          ← Quick reference
├── ARCHITECTURE.md        ← Technical details
├── config.json            ← Configuration
│
├── CoffeeShopServer/      ← Server (must start first)
│   └── CoffeeShopServer.csproj
│
├── CoffeeShopClient/      ← Client (Windows Forms)
│   └── CoffeeShopClient.csproj
│
└── CoffeeShopCommon/      ← Shared models
    └── CoffeeShopCommon.csproj
```

---

## Chat Commands Reference

| Command | Format | Example | Result |
|---------|--------|---------|--------|
| **Show Menu** | `menu` | `menu` | Lists 8 coffee options |
| **Add Item** | `add [ID] [QTY]` | `add 3 2` | Adds 2 Cappuccinos |
| **View Order** | `view order` | `view order` | Shows items & total |
| **Remove Item** | `remove [ID]` | `remove 3` | Removes item #3 |
| **Checkout** | `checkout` | `checkout` | Completes order |
| **Clear Order** | `clear` | `clear` | Removes all items |
| **Get Help** | `help` | `help` | Shows all commands |
| **Greetings** | `hello/hi/hey` | `hi` | Welcome message |

---

## Example Session

```
[10:30:45] System: Connected to server!
[10:30:45] Bot: Welcome to Coffee Shop ChatBot! 😊
            Type 'help' for available commands or 'menu' to see our coffee options.

[10:30:50] You: menu
[10:30:50] Bot: Here's our menu:
            1. Espresso - $2.50 (Strong single shot of espresso)
            2. Americano - $3.00 (Espresso with hot water)
            3. Cappuccino - $3.50 (Espresso with steamed milk and foam)
            4. Latte - $3.75 (Espresso with lots of steamed milk)
            5. Mocha - $4.00 (Espresso with steamed milk and chocolate)
            6. Macchiato - $3.25 (Espresso marked with small amount of milk)
            7. Iced Coffee - $3.50 (Chilled coffee served over ice)
            8. Cold Brew - $3.75 (Smooth cold brew concentrate)
            
            You can say 'add [number] [quantity]' to order.

[10:31:00] You: add 2 1
[10:31:00] Bot: Added 1 Americano(s) to your order. Total: $3.00
[10:31:00] Order: 📦 Current Order (ID: 54321):
            • 1x Americano = $3.00
            Total: $3.00

[10:31:05] You: add 5 2
[10:31:05] Bot: Added 2 Mocha(s) to your order. Total: $11.00
[10:31:05] Order: 📦 Current Order (ID: 54321):
            • 1x Americano = $3.00
            • 2x Mocha = $8.00
            Total: $11.00

[10:31:10] You: checkout
[10:31:10] Bot: ✓ Order confirmed!
            Order ID: 54321
            Total: $11.00
            Your order is being prepared. Thank you for your purchase!
```

---

## Performance Tips

- **Fast Connection**: First message takes ~100-200ms, subsequent ~50ms
- **Multiple Clients**: Server supports many simultaneous connections
- **Clear Order**: Use `clear` command before placing new order
- **Re-add Items**: Simply use `add` command again if already added

---

## Advanced: Running with Release Build

For better performance in production:

```bash
# Build in Release mode
dotnet build -c Release

# Run from Terminal 1
cd CoffeeShopServer\bin\Release\net9.0
CoffeeShopServer.exe

# Run from Terminal 2
cd CoffeeShopClient\bin\Release\net9.0-windows
CoffeeShopClient.exe
```

---

**Need more help? Check README.md or ARCHITECTURE.md**
