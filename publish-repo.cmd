@echo off
setlocal

set COMMIT_MESSAGE=%*
if "%COMMIT_MESSAGE%"=="" set COMMIT_MESSAGE=Initial commit

powershell -ExecutionPolicy Bypass -File "%~dp0publish-repo.ps1" -CommitMessage "%COMMIT_MESSAGE%"

endlocal