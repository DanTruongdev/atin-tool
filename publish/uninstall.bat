@echo off
echo ================================================
echo        ATIN TOOL UNINSTALL SCRIPT
echo ================================================
echo.

set "INSTALL_DIR=C:\Program Files\ATIN_TOOLS"

echo Removing ATIN TOOL installation...
echo.

REM Check if installation directory exists
if not exist "%INSTALL_DIR%" (
    echo ATIN TOOL installation directory not found.
    echo Nothing to uninstall.
    pause
    exit /b 0
)

REM Remove installation directory
echo Removing files from: %INSTALL_DIR%
rmdir /s /q "%INSTALL_DIR%" 2>nul
if errorlevel 1 (
    echo ERROR: Cannot remove installation directory.
    echo Please run as Administrator or remove manually:
    echo Directory: %INSTALL_DIR%
    pause
    exit /b 1
)

echo Files removed successfully!
echo.

REM Remove from PATH
echo Removing from system PATH...

REM Get current PATH
for /f "tokens=2*" %%i in ('reg query "HKLM\SYSTEM\CurrentControlSet\Control\Session Manager\Environment" /v PATH 2^>nul') do set "SYSTEM_PATH=%%j"

REM Check if ATIN_TOOLS is in system PATH
echo %SYSTEM_PATH% | findstr /I /C:"%INSTALL_DIR%" >nul
if not errorlevel 1 (
    REM Remove from system PATH
    call set "NEW_PATH=%%SYSTEM_PATH:;%INSTALL_DIR%=%%"
    call set "NEW_PATH=%%NEW_PATH:%INSTALL_DIR%;=%%"
    call set "NEW_PATH=%%NEW_PATH:%INSTALL_DIR%=%%"
    
    reg add "HKLM\SYSTEM\CurrentControlSet\Control\Session Manager\Environment" /v PATH /t REG_EXPAND_SZ /d "%NEW_PATH%" /f >nul 2>&1
    if errorlevel 1 (
        echo WARNING: Cannot remove from system PATH (requires Administrator).
        echo Please remove manually or run as Administrator.
    ) else (
        echo Removed from system PATH successfully!
    )
) else (
    echo Not found in system PATH.
)

REM Check user PATH
for /f "tokens=2*" %%i in ('reg query "HKCU\Environment" /v PATH 2^>nul') do set "USER_PATH=%%j"

echo %USER_PATH% | findstr /I /C:"%INSTALL_DIR%" >nul
if not errorlevel 1 (
    REM Remove from user PATH
    call set "NEW_USER_PATH=%%USER_PATH:;%INSTALL_DIR%=%%"
    call set "NEW_USER_PATH=%%NEW_USER_PATH:%INSTALL_DIR%;=%%"
    call set "NEW_USER_PATH=%%NEW_USER_PATH:%INSTALL_DIR%=%%"
    
    reg add "HKCU\Environment" /v PATH /t REG_EXPAND_SZ /d "%NEW_USER_PATH%" /f >nul
    if errorlevel 1 (
        echo WARNING: Cannot remove from user PATH.
    ) else (
        echo Removed from user PATH successfully!
    )
) else (
    echo Not found in user PATH.
)

echo.
echo ================================================
echo        UNINSTALL COMPLETED!
echo ================================================
echo.
echo ATIN TOOL has been removed from your system.
echo.
echo NOTE: You may need to restart your command prompt
echo       for PATH changes to take effect.
echo.
pause