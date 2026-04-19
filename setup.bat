@echo off
title E-Leave Pass System - Setup
color 0A

echo ============================================================
echo   E-Leave Gate Pass System - Telangana University
echo   One-Time Setup Script
echo ============================================================
echo.

:: ── Check .NET ──────────────────────────────────────────────
echo [1/6] Checking .NET SDK...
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
echo [2/6] Checking Node.js...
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
echo [3/6] Checking Angular CLI...
where ng >nul 2>&1
IF %ERRORLEVEL% NEQ 0 (
    echo       Angular CLI not found. Installing globally...
    npm install -g @angular/cli
    IF %ERRORLEVEL% NEQ 0 (
        echo [ERROR] Failed to install Angular CLI.
        pause
        exit /b 1
    )
    echo       Angular CLI installed successfully.
) ELSE (
    echo       Angular CLI already installed.
)

:: ── Check dotnet-ef tool ─────────────────────────────────────
echo.
echo [4/6] Checking dotnet-ef tool...
dotnet ef --version >nul 2>&1
IF %ERRORLEVEL% NEQ 0 (
    echo       dotnet-ef not found. Installing...
    dotnet tool install --global dotnet-ef
    IF %ERRORLEVEL% NEQ 0 (
        echo       Updating existing dotnet-ef...
        dotnet tool update --global dotnet-ef
    )
)
echo       dotnet-ef ready.

:: ── Restore .NET packages and run migrations ─────────────────
echo.
echo [5/6] Restoring .NET packages and applying migrations...

IF NOT EXIST "ELeavePass" (
    echo [ERROR] ELeavePass folder not found. Make sure you are running
    echo         this bat file from the repo root folder.
    pause
    exit /b 1
)

cd ELeavePass
dotnet restore
IF %ERRORLEVEL% NEQ 0 (
    echo [ERROR] dotnet restore failed.
    cd ..
    pause
    exit /b 1
)
echo       .NET packages restored.

dotnet ef database update --project ELeavePass.Infrastructure --startup-project ELeavePass.API
IF %ERRORLEVEL% NEQ 0 (
    echo [ERROR] Database migration failed.
    cd ..
    pause
    exit /b 1
)
echo       Database ready with seed data.
cd ..

:: ── Install Angular dependencies ────────────────────────────
echo.
echo [6/6] Installing Angular dependencies...

IF NOT EXIST "eleavepass-ui" (
    echo [ERROR] eleavepass-ui folder not found. Make sure you are running
    echo         this bat file from the repo root folder.
    pause
    exit /b 1
)

cd eleavepass-ui

echo       Trying npm install...
npm install --legacy-peer-deps
IF %ERRORLEVEL% NEQ 0 (
    echo       Retrying with --force...
    npm install --force
    IF %ERRORLEVEL% NEQ 0 (
        echo [ERROR] npm install failed. Try manually:
        echo         cd eleavepass-ui
        echo         npm install --force
        cd ..
        pause
        exit /b 1
    )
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
