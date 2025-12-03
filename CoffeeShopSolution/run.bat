@echo off
REM Coffee Shop ChatBot - Startup Script for Windows

echo.
echo ======================================
echo  Coffee Shop ChatBot Launcher
echo  ======================================
echo.

setlocal enabledelayedexpansion

REM Check if dotnet is installed
dotnet --version >nul 2>&1
if errorlevel 1 (
    echo ERROR: .NET SDK not found!
    echo Please install .NET 9.0 SDK from https://dotnet.microsoft.com/download
    pause
    exit /b 1
)

REM Get the solution directory
set SOLUTION_DIR=%~dp0

echo Starting Coffee Shop ChatBot...
echo.
echo Solution Directory: %SOLUTION_DIR%
echo.

REM Start Server in a new window
echo [1/2] Starting Server on port 5000...
start "Coffee Shop Server" cmd /k "cd /d "%SOLUTION_DIR%CoffeeShopServer" && dotnet run"

REM Wait for server to start
timeout /t 3 /nobreak

REM Start Client in a new window
echo [2/2] Starting Windows Forms Client...
start "Coffee Shop Client" cmd /k "cd /d "%SOLUTION_DIR%CoffeeShopClient" && dotnet run"

echo.
echo Both applications are starting...
echo - Server should appear in "Coffee Shop Server" window
echo - Client UI should appear as a separate Windows Form
echo.
echo Close these console windows to stop the applications.
echo.
pause
