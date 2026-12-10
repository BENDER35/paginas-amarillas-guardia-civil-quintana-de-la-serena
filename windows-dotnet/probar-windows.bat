@echo off
REM Pruebas automaticas de la version .NET (Windows y tambien Linux/macOS con dotnet).
setlocal
cd /d "%~dp0"
dotnet run --project BuscadorGuardiaCivilQui\BuscadorGuardiaCivilQui.csproj -c Release -- --pruebas --datos "%~dp0..\datos\contactos.csv"
exit /b %errorlevel%
