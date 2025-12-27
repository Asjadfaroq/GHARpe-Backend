# Deployment Script for GHARpe
# This script builds and publishes the API and Web projects to IIS folders

param(
    [string]$Configuration = "Release",
    [string]$ApiPublishPath = "C:\inetpub\wwwroot\CanDev\GHARpe\Api",
    [string]$WebPublishPath = "C:\inetpub\wwwroot\CanDev\GHARpe\AdminPanel"
)

Write-Host "=== GHARpe Deployment Script ===" -ForegroundColor Green
Write-Host "Configuration: $Configuration" -ForegroundColor Yellow
Write-Host "API Publish Path: $ApiPublishPath" -ForegroundColor Yellow
Write-Host "Web Publish Path: $WebPublishPath" -ForegroundColor Yellow
Write-Host ""

# Function to create directory if it doesn't exist
function Ensure-Directory {
    param([string]$Path)
    if (!(Test-Path $Path)) {
        Write-Host "Creating directory: $Path" -ForegroundColor Cyan
        New-Item -ItemType Directory -Path $Path -Force | Out-Null
    }
}

# Function to clean directory
function Clean-Directory {
    param([string]$Path)
    if (Test-Path $Path) {
        Write-Host "Cleaning directory: $Path" -ForegroundColor Cyan
        Get-ChildItem -Path $Path -Recurse | Remove-Item -Force -Recurse
    }
}

# Function to publish project
function Publish-Project {
    param(
        [string]$ProjectPath,
        [string]$PublishPath,
        [string]$ProjectName
    )
    
    Write-Host "=== Publishing $ProjectName ===" -ForegroundColor Green
    
    # Ensure publish directory exists
    Ensure-Directory $PublishPath
    
    # Clean the publish directory
    Clean-Directory $PublishPath
    
    # Build and publish the project
    Write-Host "Building and publishing $ProjectName to $PublishPath..." -ForegroundColor Cyan
    
    $publishArgs = @(
        "publish",
        $ProjectPath,
        "-c", $Configuration,
        "-o", $PublishPath,
        "--self-contained", "false",
        "--no-restore"
    )
    
    $result = & dotnet $publishArgs
    
    if ($LASTEXITCODE -eq 0) {
        Write-Host "$ProjectName published successfully!" -ForegroundColor Green
    } else {
        Write-Host "Failed to publish $ProjectName" -ForegroundColor Red
        Write-Host $result
        exit 1
    }
}

# Function to update web.config for API
function Update-ApiWebConfig {
    param([string]$PublishPath)
    
    $webConfigPath = Join-Path $PublishPath "web.config"
    
    if (Test-Path $webConfigPath) {
        Write-Host "Updating web.config for API..." -ForegroundColor Cyan
        
        $webConfig = Get-Content $webConfigPath -Raw
        $webConfig = $webConfig -replace '<aspNetCore.*?>', '<aspNetCore processPath="dotnet" arguments=".\GHARpe.Api.dll" stdoutLogEnabled="false" stdoutLogFile=".\logs\stdout" hostingModel="inprocess" />'
        
        Set-Content -Path $webConfigPath -Value $webConfig
        Write-Host "web.config updated successfully!" -ForegroundColor Green
    }
}

# Function to update web.config for Admin Portal
function Update-WebWebConfig {
    param([string]$PublishPath)
    
    $webConfigPath = Join-Path $PublishPath "web.config"
    
    if (Test-Path $webConfigPath) {
        Write-Host "Updating web.config for Admin Portal..." -ForegroundColor Cyan
        
        $webConfig = Get-Content $webConfigPath -Raw
        $webConfig = $webConfig -replace '<aspNetCore.*?>', '<aspNetCore processPath="dotnet" arguments=".\GHARpe.AdminPortal.dll" stdoutLogEnabled="false" stdoutLogFile=".\logs\stdout" hostingModel="inprocess" />'
        
        Set-Content -Path $webConfigPath -Value $webConfig
        Write-Host "web.config updated successfully!" -ForegroundColor Green
    }
}

# Function to create logs directory
function Create-LogsDirectory {
    param([string]$PublishPath)
    
    $logsPath = Join-Path $PublishPath "logs"
    Ensure-Directory $logsPath
}

# Main deployment process
try {
    Write-Host "Starting deployment process..." -ForegroundColor Green
    
    # Get the current directory (should be the solution root)
    $solutionRoot = Get-Location
    Write-Host "Solution root: $solutionRoot" -ForegroundColor Cyan
    
    # Publish API project
    $apiProjectPath = Join-Path $solutionRoot "GHARpe.Api\GHARpe.Api.csproj"
    Publish-Project -ProjectPath $apiProjectPath -PublishPath $ApiPublishPath -ProjectName "API"
    Update-ApiWebConfig -PublishPath $ApiPublishPath
    Create-LogsDirectory -PublishPath $ApiPublishPath
    
    # Publish Admin Portal project
    $webProjectPath = Join-Path $solutionRoot "GHARpe.AdminPortal\GHARpe.AdminPortal.csproj"
    Publish-Project -ProjectPath $webProjectPath -PublishPath $WebPublishPath -ProjectName "Admin Portal"
    Update-WebWebConfig -PublishPath $WebPublishPath
    Create-LogsDirectory -PublishPath $WebPublishPath
    
    Write-Host ""
    Write-Host "=== Deployment Summary ===" -ForegroundColor Green
    Write-Host "API deployed to: $ApiPublishPath" -ForegroundColor Yellow
    Write-Host "Admin Portal deployed to: $WebPublishPath" -ForegroundColor Yellow
    Write-Host ""
    Write-Host "API URL: http://gharpe.api.local/" -ForegroundColor Cyan
    Write-Host "Admin Portal URL: http://gharpe.local/" -ForegroundColor Cyan
    Write-Host ""
    Write-Host "Deployment completed successfully!" -ForegroundColor Green
    
} catch {
    Write-Host "Deployment failed with error: $($_.Exception.Message)" -ForegroundColor Red
    exit 1
}