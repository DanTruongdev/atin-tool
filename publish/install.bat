@echo off
echo ================================================
echo          ATIN TOOL SETUP SCRIPT
echo ================================================
echo.

REM Get current directory (where the script is located)
set "SCRIPT_DIR=%~dp0"
set "ATIN_EXE=%SCRIPT_DIR%atin.exe"

REM Check if atin.exe exists
if not exist "%ATIN_EXE%" (
    echo ERROR: atin.exe not found in current directory!
    echo Please make sure this script is in the same folder as atin.exe
    pause
    exit /b 1
)

echo Found atin.exe at: %ATIN_EXE%
echo.

REM Create ATIN_TOOLS directory in Program Files
set "INSTALL_DIR=C:\Program Files\ATIN_TOOLS"
echo Creating installation directory: %INSTALL_DIR%

if not exist "%INSTALL_DIR%" (
    mkdir "%INSTALL_DIR%" 2>nul
    if errorlevel 1 (
        echo ERROR: Cannot create directory. Please run as Administrator.
        pause
        exit /b 1
    )
)

REM Copy atin.exe to installation directory
echo Copying atin.exe to installation directory...
copy "%ATIN_EXE%" "%INSTALL_DIR%\" >nul
if errorlevel 1 (
    echo ERROR: Cannot copy file. Please run as Administrator.
    pause
    exit /b 1
)

REM Copy pdb file if exists
if exist "%SCRIPT_DIR%AtinTool.pdb" (
    copy "%SCRIPT_DIR%AtinTool.pdb" "%INSTALL_DIR%\" >nul
)

echo Files copied successfully!
echo.

REM Add to PATH environment variable
echo Adding %INSTALL_DIR% to system PATH...

REM Check if already in PATH
echo %PATH% | findstr /I /C:"%INSTALL_DIR%" >nul
if not errorlevel 1 (
    echo ATIN TOOLS is already in PATH.
    goto :test_installation
)

REM Add to system PATH (requires admin privileges)
setx PATH "%PATH%;%INSTALL_DIR%" /M >nul 2>&1
if errorlevel 1 (
    echo WARNING: Cannot add to system PATH (requires Administrator).
    echo Adding to user PATH instead...
    setx PATH "%PATH%;%INSTALL_DIR%" >nul
    if errorlevel 1 (
        echo ERROR: Cannot add to PATH. Please add manually:
        echo Path to add: %INSTALL_DIR%
        pause
        exit /b 1
    )
    echo Added to user PATH successfully!
) else (
    echo Added to system PATH successfully!
)

echo.

:test_installation
echo ================================================
echo          INSTALLATION COMPLETED!
echo ================================================
echo.
echo ATIN TOOL has been installed successfully!
echo.
echo Installation directory: %INSTALL_DIR%
echo.
echo You can now use ATIN TOOL from anywhere in command prompt:
echo.
echo   atin           - Run interactive mode
echo   atin 1         - Create TABLE SQL
echo   atin 2         - Generate DTOs  
echo   atin 3         - Generate Profile
echo   atin 4         - Generate Service
echo   atin 5         - Generate Controller
echo   atin --help    - Show help
echo.
echo NOTE: You may need to restart your command prompt or
echo       open a new one for PATH changes to take effect.
echo.
pause