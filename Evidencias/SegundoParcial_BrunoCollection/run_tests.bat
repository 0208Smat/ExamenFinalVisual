@echo off
echo ========================================================
echo   Orquestador de Pruebas SegundoParcial (Bruno CLI)
echo ========================================================
echo.
call npm install
echo.
echo Ejecutando pruebas sobre https://localhost:54628 ...
call npm run test
echo.
pause
