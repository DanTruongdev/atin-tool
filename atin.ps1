# ATIN TOOL - PowerShell Wrapper
# This script allows you to run 'atin <number>' from anywhere

param(
    [Parameter(ValueFromRemainingArguments=$true)]
    [string[]]$Arguments
)

# Get the directory where this script is located
$ScriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$AtinToolDir = Join-Path $ScriptDir "AtinTool"

# Change to the AtinTool directory and run the application
Push-Location $AtinToolDir
try {
    if ($Arguments) {
        dotnet run -- $Arguments
    } else {
        dotnet run
    }
} finally {
    Pop-Location
}