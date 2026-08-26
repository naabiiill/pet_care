@echo off
echo ===================================================
echo   Starting Pet Care Management System Backend
echo ===================================================

echo [1/3] Starting MySQL Server (XAMPP)...
start "" /B "C:\xampp\mysql\bin\mysqld.exe" --defaults-file="C:\xampp\mysql\bin\my.ini" --standalone

timeout /t 2 /nobreak >nul

echo [2/3] Starting ASP.NET Core API on port 5000...
cd /d "%~dp0PetCareAPI"
start "PetCare API Server" dotnet run --launch-profile http

timeout /t 3 /nobreak >nul

echo [3/3] Opening Pet Care Application in Browser...
start "" "%~dp0login.html"

echo.
echo ===================================================
echo   Pet Care System is running!
echo   API: http://localhost:5000
echo   Default Login: admin / admin123
echo ===================================================
pause
