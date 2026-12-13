@echo off
rem Lanzador Windows para 📒 Páginas Amarillas de la Guardia Civil de Quintana de la Serena (delega en el .ps1 de esta carpeta)
setlocal
powershell -ExecutionPolicy Bypass -File "%~dp0paginas-amarillas-guardia-civil-quintana-de-la-serena.ps1" %*
exit /b %ERRORLEVEL%
