# Coffee Shop ChatBot - Startup Script for PowerShell

Write-Host "`n======================================" -ForegroundColor Cyan
Write-Host " Coffee Shop ChatBot Launcher" -ForegroundColor Cyan
Write-Host "======================================`n" -ForegroundColor Cyan

# Check if dotnet is installed
try {
    $dotnetVersion = dotnet --version
    Write-Host "✓ .NET SDK found: $dotnetVersion" -ForegroundColor Green
} catch {
    Write-Host "✗ ERROR: .NET SDK not found!" -ForegroundColor Red
    Write-Host "Please install .NET 9.0 SDK from https://dotnet.microsoft.com/download" -ForegroundColor Yellow
    exit 1
}

$solutionDir = Split-Path -Parent $MyInvocation.MyCommand.Path

Write-Host "`nStarting Coffee Shop ChatBot...`n"
Write-Host "Solution Directory: $solutionDir`n"

# Start Server
Write-Host "[1/2] Starting Server on port 5000..." -ForegroundColor Yellow
$serverPath = Join-Path $solutionDir "CoffeeShopServer"
Start-Process powershell -ArgumentList "-NoExit", "-Command", "cd '$serverPath'; Write-Host 'Starting server...' -ForegroundColor Cyan; dotnet run"

# Wait for server to initialize
Start-Sleep -Seconds 3

# Start Client
Write-Host "[2/2] Starting Windows Forms Client..." -ForegroundColor Yellow
$clientPath = Join-Path $solutionDir "CoffeeShopClient"
Start-Process powershell -ArgumentList "-NoExit", "-Command", "cd '$clientPath'; Write-Host 'Starting client...' -ForegroundColor Cyan; dotnet run"

Write-Host "`n✓ Both applications are starting..." -ForegroundColor Green
Write-Host "  - Server console will appear in a new PowerShell window" -ForegroundColor Cyan
Write-Host "  - Client UI will appear as a Windows Forms window" -ForegroundColor Cyan
Write-Host "`nClose the console windows to stop the applications.`n" -ForegroundColor Yellow
