@echo off
title E-Leave Pass System - Setup
color 0A

echo ============================================================
echo   E-Leave Gate Pass System - Telangana University
echo   One-Time Setup Script
echo ============================================================
echo.

:: ── Check .NET ──────────────────────────────────────────────
echo [1/5] Checking .NET SDK...
dotnet --version >nul 2>&1
IF %ERRORLEVEL% NEQ 0 (
    echo [ERROR] .NET SDK not found.
    echo         Download from: https://dotnet.microsoft.com/download
    pause
    exit /b 1
)
FOR /F "tokens=*" %%i IN ('dotnet --version') DO echo       Found .NET %%i

:: ── Check Node ──────────────────────────────────────────────
echo.
echo [2/5] Checking Node.js...
node --version >nul 2>&1
IF %ERRORLEVEL% NEQ 0 (
    echo [ERROR] Node.js not found.
    echo         Download from: https://nodejs.org
    pause
    exit /b 1
)
FOR /F "tokens=*" %%i IN ('node --version') DO echo       Found Node %%i

:: ── Check Angular CLI ───────────────────────────────────────
echo.
echo [3/5] Checking Angular CLI...
ng version >nul 2>&1
IF %ERRORLEVEL% NEQ 0 (
    echo       Angular CLI not found. Installing globally...
    npm install -g @angular/cli
    IF %ERRORLEVEL% NEQ 0 (
        echo [ERROR] Failed to install Angular CLI.
        pause
        exit /b 1
    )
)
echo       Angular CLI ready.

:: ── Restore .NET packages ───────────────────────────────────
echo.
echo [4/6] Restoring .NET packages...
cd ELeavePass
dotnet restore
IF %ERRORLEVEL% NEQ 0 (
    echo [ERROR] dotnet restore failed.
    cd ..
    pause
    exit /b 1
)
echo       .NET packages restored.

:: ── Run EF Migrations ───────────────────────────────────────
echo.
echo [5/6] Applying database migrations...
dotnet ef database update --project ELeavePass.Infrastructure --startup-project ELeavePass.API
IF %ERRORLEVEL% NEQ 0 (
    echo [ERROR] Database migration failed.
    echo         Make sure dotnet-ef tool is installed:
    echo         dotnet tool install --global dotnet-ef
    cd ..
    pause
    exit /b 1
)
echo       Database ready with seed data.
cd ..

:: ── Install Angular dependencies ────────────────────────────
echo.
echo [6/6] Installing Angular dependencies...
cd ELeavePassUI
npm install
IF %ERRORLEVEL% NEQ 0 (
    echo       Retrying with --force...
    npm install --force
)
cd ..
echo       Angular dependencies installed.

:: ── Done ────────────────────────────────────────────────────
echo.
echo ============================================================
echo   Setup complete! Run start.bat to launch the application.
echo ============================================================
echo.
pause
