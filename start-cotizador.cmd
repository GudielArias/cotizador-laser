@echo off
setlocal

powershell -ExecutionPolicy Bypass -File "%~dp0start-cotizador.ps1" %*

endlocal