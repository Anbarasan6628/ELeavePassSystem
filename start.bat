@echo off
title E-Leave Pass System - Launcher
color 0A

echo ============================================================
echo   E-Leave Gate Pass System - Telangana University
echo   Starting Application...
echo ============================================================
echo.

:: ── Check DB exists (quick reminder) ────────────────────────
IF NOT EXIST "ELeavePass\ELeavePass.API\eleave.db" (
    echo [WARNING] Database not found. Have you run setup.bat yet?
    echo           Please run setup.bat first, then re-run start.bat.
    echo.
    pause
    exit /b 1
)

:: ── Start Backend ────────────────────────────────────────────
echo [1/2] Starting .NET API...
start "ELeavePass API" cmd /k "cd ELeavePass\ELeavePass.API && dotnet run --launch-profile https"

:: Wait for API to initialize
timeout /t 5 /nobreak >nul

:: ── Start Frontend ───────────────────────────────────────────
echo [2/2] Starting Angular UI...
start "ELeavePass UI" cmd /k "cd eleavepass-ui && ng serve --open"

:: ── Info ─────────────────────────────────────────────────────
echo.
echo ============================================================
echo   Backend  : https://localhost:44347  (or https://44347)
echo   Frontend : https://localhost:4200  (opens automatically)
echo.
echo   Login    : admin@telangana.edu
echo   Password : Admin@123
echo ============================================================
echo.
echo Both servers are starting in separate windows.
echo Close those windows to stop the servers.
echo.
pause
