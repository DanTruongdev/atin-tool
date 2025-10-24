@echo off
REM ATIN TOOL - Command Line Wrapper
REM This script allows you to run 'atin <number>' from anywhere

REM Get the directory where this batch file is located
set SCRIPT_DIR=%~dp0

REM Change to the AtinTool directory and run the application
cd /d "%SCRIPT_DIR%"
dotnet run -- %*

REM Return to original directory
cd /d %CD%