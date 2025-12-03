# Quick Start Guide

## One-Minute Setup

### Prerequisites
- Windows OS
- .NET 9.0 SDK installed

### Running the Solution

**Terminal 1 - Start the Server:**
```powershell
cd C:\Users\DC\Desktop\ccn\CoffeeShopSolution\CoffeeShopServer
dotnet run
```

**Terminal 2 - Start the Client:**
```powershell
cd C:\Users\DC\Desktop\ccn\CoffeeShopSolution\CoffeeShopClient
dotnet run
```

## First Order

1. Click **Connect** button in the client window
2. Type: `menu`
3. Type: `add 1 1` (order 1 Espresso)
4. Type: `view order`
5. Type: `checkout`

## Common Commands Reference

| Command | Example | Result |
|---------|---------|--------|
| Show Menu | `menu` | Lists all coffee options |
| Add Item | `add 3 2` | Adds 2 Cappuccinos |
| View Order | `view order` | Shows current order items |
| Remove Item | `remove 3` | Removes Cappuccino from order |
| Checkout | `checkout` | Completes the order |
| Clear Order | `clear` | Removes all items |
| Get Help | `help` | Shows all commands |

## Project Files Location

```
C:\Users\DC\Desktop\ccn\CoffeeShopSolution\
├── CoffeeShopServer\        ← Run server from here
├── CoffeeShopClient\        ← Run client from here
├── CoffeeShopCommon\        ← Shared models (no need to run)
└── README.md                ← Full documentation
```

## Tips

- **Message Sending**: Press `Ctrl+Enter` to send quickly, or click **Send**
- **Multiple Orders**: Each client session gets a unique session ID
- **Order ID**: Each order gets a random ID (helpful for reference)
- **Special Requests**: You can add notes like "add 2 - extra hot"

## Troubleshooting Quick Fixes

| Issue | Solution |
|-------|----------|
| "Connection refused" | Start server first! |
| No response | Try typing "help" to verify connection |
| Closed connection | Server crashed - restart it |
| Wrong item number | Check "menu" for valid numbers 1-8 |

---

**Happy Ordering! ☕**
