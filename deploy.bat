@echo off
echo Starting GHARpe Deployment...
echo.

REM Check if PowerShell is available
powershell -Command "Write-Host 'PowerShell is available'" >nul 2>&1
if %errorlevel% neq 0 (
    echo Error: PowerShell is not available or not properly configured.
    pause
    exit /b 1
)

REM Run the deployment script
powershell -ExecutionPolicy Bypass -File "%~dp0deploy.ps1"

REM Check if deployment was successful
if %errorlevel% equ 0 (
    echo.
    echo Deployment completed successfully!
    echo.
    echo API URL: http://gharpe.api.local/
    echo Web URL: http://gharpe.local/
    echo.
) else (
    echo.
    echo Deployment failed with error code: %errorlevel%
    echo.
)

pause 