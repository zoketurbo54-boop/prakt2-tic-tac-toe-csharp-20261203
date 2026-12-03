@echo off
chcp 65001 >nul
cd /d "%~dp0"
dotnet run --project "%~dp0TicTacToe\TicTacToe.csproj" --configuration Release
pause
