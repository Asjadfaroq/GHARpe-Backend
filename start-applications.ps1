#!/usr/bin/env pwsh

# Start Applications Script for GHARpe
# This script builds and starts both the API and Web applications

Write-Host "=== GHARpe Application Startup Script ===" -ForegroundColor Green
Write-Host "Building solution..." -ForegroundColor Yellow

# Build the solution
dotnet build "GHARpe.sln"

if ($LASTEXITCODE -ne 0) {
    Write-Host "Build failed! Please check for errors." -ForegroundColor Red
    exit 1
}

Write-Host "Build successful!" -ForegroundColor Green
Write-Host "Starting applications..." -ForegroundColor Yellow

# Start API in background
Write-Host "Starting API..." -ForegroundColor Cyan
Start-Process -FilePath "dotnet" -ArgumentList "run", "--project", "GHARpe.Api" -WindowStyle Minimized

# Wait a moment for API to start
Start-Sleep -Seconds 3

# Start Web in background
Write-Host "Starting Admin Portal..." -ForegroundColor Cyan
Start-Process -FilePath "dotnet" -ArgumentList "run", "--project", "GHARpe.AdminPortal" -WindowStyle Minimized

Write-Host "Applications started!" -ForegroundColor Green
Write-Host "API should be available at: http://localhost:5283" -ForegroundColor Cyan
Write-Host "Admin Portal should be available at: http://localhost:5081" -ForegroundColor Cyan
Write-Host "Press any key to stop all applications..." -ForegroundColor Yellow

# Wait for user input to stop
$null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")

# Stop all dotnet processes
Write-Host "Stopping applications..." -ForegroundColor Yellow
Get-Process -Name "dotnet" -ErrorAction SilentlyContinue | Stop-Process -Force

Write-Host "Applications stopped." -ForegroundColor Green 