@echo off
cd /d "%~dp0C48_MVCProjectG02"
echo Open http://localhost:5118/Plan after the server starts.
dotnet run --launch-profile SQLite
pause
