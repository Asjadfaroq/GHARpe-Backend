# Advanced Deployment Script for GHARpe
# This script provides enhanced deployment options with rollback capabilities

param(
    [string]$Configuration = "Release",
    [string]$ApiPublishPath = "C:\inetpub\wwwroot\CanDev\GHARpe\Api",
    [string]$WebPublishPath = "C:\inetpub\wwwroot\CanDev\GHARpe\AdminPanel",
    [switch]$Backup,
    [switch]$Rollback,
    [switch]$CleanOnly,
    [switch]$ApiOnly,
    [switch]$WebOnly,
    [string]$BackupPath = "C:\inetpub\wwwroot\CanDev\GHARpe\Backups"
)

# Global variables
$script:BackupTimestamp = Get-Date -Format "yyyyMMdd_HHmmss"
$script:ApiBackupPath = Join-Path $BackupPath "Api_$BackupTimestamp"
$script:WebBackupPath = Join-Path $BackupPath "Web_$BackupTimestamp"

Write-Host "=== Advanced GHARpe Deployment Script ===" -ForegroundColor Green
Write-Host "Configuration: $Configuration" -ForegroundColor Yellow
Write-Host "API Publish Path: $ApiPublishPath" -ForegroundColor Yellow
Write-Host "Web Publish Path: $WebPublishPath" -ForegroundColor Yellow
Write-Host "Backup Enabled: $Backup" -ForegroundColor Yellow
Write-Host "Rollback Mode: $Rollback" -ForegroundColor Yellow
Write-Host ""

# Function to create directory if it doesn't exist
function Ensure-Directory {
    param([string]$Path)
    if (!(Test-Path $Path)) {
        Write-Host "Creating directory: $Path" -ForegroundColor Cyan
        New-Item -ItemType Directory -Path $Path -Force | Out-Null
    }
}

# Function to backup directory
function Backup-Directory {
    param(
        [string]$SourcePath,
        [string]$BackupPath,
        [string]$ComponentName
    )
    
    if (!(Test-Path $SourcePath)) {
        Write-Host "No existing $ComponentName to backup" -ForegroundColor Yellow
        return
    }
    
    Write-Host "Backing up $ComponentName from $SourcePath to $BackupPath..." -ForegroundColor Cyan
    Ensure-Directory $BackupPath
    
    try {
        Copy-Item -Path $SourcePath\* -Destination $BackupPath -Recurse -Force
        Write-Host "$ComponentName backed up successfully!" -ForegroundColor Green
    } catch {
        $errorMessage = $_.Exception.Message
        Write-Host "Failed to backup $ComponentName: $errorMessage" -ForegroundColor Red
        throw
    }
}

# Function to rollback directory
function Rollback-Directory {
    param(
        [string]$SourcePath,
        [string]$BackupPath,
        [string]$ComponentName
    )
    
    if (!(Test-Path $BackupPath)) {
        Write-Host "No backup found for $ComponentName at $BackupPath" -ForegroundColor Yellow
        return
    }
    
    Write-Host "Rolling back $ComponentName from $BackupPath to $SourcePath..." -ForegroundColor Cyan
    
    try {
        # Remove current deployment
        if (Test-Path $SourcePath) {
            Remove-Item -Path $SourcePath\* -Recurse -Force
        }
        
        # Restore from backup
        Copy-Item -Path $BackupPath\* -Destination $SourcePath -Recurse -Force
        Write-Host "$ComponentName rolled back successfully!" -ForegroundColor Green
    } catch {
        $errorMessage = $_.Exception.Message
        Write-Host "Failed to rollback $ComponentName: $errorMessage" -ForegroundColor Red
        throw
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
        throw "Publish failed for $ProjectName"
    }
}

# Function to update web.config
function Update-WebConfig {
    param(
        [string]$PublishPath,
        [string]$DllName,
        [string]$ComponentName
    )
    
    $webConfigPath = Join-Path $PublishPath "web.config"
    
    if (Test-Path $webConfigPath) {
        Write-Host "Updating web.config for $ComponentName..." -ForegroundColor Cyan
        
        $webConfig = Get-Content $webConfigPath -Raw
        $webConfig = $webConfig -replace '<aspNetCore.*?>', "<aspNetCore processPath=`"dotnet`" arguments=`".\$DllName`" stdoutLogEnabled=`"false`" stdoutLogFile=`".\logs\stdout`" hostingModel=`"inprocess`" />"
        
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

# Function to test deployment
function Test-Deployment {
    param(
        [string]$Url,
        [string]$ComponentName
    )
    
    Write-Host "Testing $ComponentName at $Url..." -ForegroundColor Cyan
    
    try {
        $response = Invoke-WebRequest -Uri $Url -Method GET -TimeoutSec 30 -UseBasicParsing
        if ($response.StatusCode -eq 200) {
            Write-Host "$ComponentName is responding successfully!" -ForegroundColor Green
        } else {
            Write-Host "$ComponentName returned status code: $($response.StatusCode)" -ForegroundColor Yellow
        }
    } catch {
        Write-Host "$ComponentName test failed: $($_.Exception.Message)" -ForegroundColor Yellow
    }
}

# Main deployment process
try {
    Write-Host "Starting deployment process..." -ForegroundColor Green
    
    # Get the current directory (should be the solution root)
    $solutionRoot = Get-Location
    Write-Host "Solution root: $solutionRoot" -ForegroundColor Cyan
    
    # Handle rollback mode
    if ($Rollback) {
        Write-Host "=== Rollback Mode ===" -ForegroundColor Yellow
        
        if ($ApiOnly -or !$WebOnly) {
            Rollback-Directory -SourcePath $ApiPublishPath -BackupPath $script:ApiBackupPath -ComponentName "API"
        }
        
        if ($WebOnly -or !$ApiOnly) {
            Rollback-Directory -SourcePath $WebPublishPath -BackupPath $script:WebBackupPath -ComponentName "Web"
        }
        
        Write-Host "Rollback completed!" -ForegroundColor Green
        return
    }
    
    # Handle clean only mode
    if ($CleanOnly) {
        Write-Host "=== Clean Only Mode ===" -ForegroundColor Yellow
        
        if ($ApiOnly -or !$WebOnly) {
            Clean-Directory -Path $ApiPublishPath
            Write-Host "API directory cleaned!" -ForegroundColor Green
        }
        
        if ($WebOnly -or !$ApiOnly) {
            Clean-Directory -Path $WebPublishPath
            Write-Host "Web directory cleaned!" -ForegroundColor Green
        }
        
        return
    }
    
    # Backup existing deployments if requested
    if ($Backup) {
        Write-Host "=== Backup Mode ===" -ForegroundColor Yellow
        Ensure-Directory $BackupPath
        
        if ($ApiOnly -or !$WebOnly) {
            Backup-Directory -SourcePath $ApiPublishPath -BackupPath $script:ApiBackupPath -ComponentName "API"
        }
        
        if ($WebOnly -or !$ApiOnly) {
            Backup-Directory -SourcePath $WebPublishPath -BackupPath $script:WebBackupPath -ComponentName "Web"
        }
    }
    
    # Publish API project
    if ($ApiOnly -or !$WebOnly) {
        $apiProjectPath = Join-Path $solutionRoot "GHARpe.Api\GHARpe.Api.csproj"
        Publish-Project -ProjectPath $apiProjectPath -PublishPath $ApiPublishPath -ProjectName "API"
        Update-WebConfig -PublishPath $ApiPublishPath -DllName "GHARpe.Api.dll" -ComponentName "API"
        Create-LogsDirectory -PublishPath $ApiPublishPath
    }
    
    # Publish Admin Portal project
    if ($WebOnly -or !$ApiOnly) {
        $webProjectPath = Join-Path $solutionRoot "GHARpe.AdminPortal\GHARpe.AdminPortal.csproj"
        Publish-Project -ProjectPath $webProjectPath -PublishPath $WebPublishPath -ProjectName "Admin Portal"
        Update-WebConfig -PublishPath $WebPublishPath -DllName "GHARpe.AdminPortal.dll" -ComponentName "Admin Portal"
        Create-LogsDirectory -PublishPath $WebPublishPath
    }
    
    Write-Host ""
    Write-Host "=== Deployment Summary ===" -ForegroundColor Green
    Write-Host "API deployed to: $ApiPublishPath" -ForegroundColor Yellow
    Write-Host "Admin Portal deployed to: $WebPublishPath" -ForegroundColor Yellow
    Write-Host ""
    Write-Host "API URL: http://gharpe.api.canadiansoftware.agency/" -ForegroundColor Cyan
    Write-Host "Admin Portal URL: http://gharpe.canadiansoftware.agency/" -ForegroundColor Cyan
    Write-Host ""
    
    # Test deployments if not in rollback or clean mode
    if (!$Rollback -and !$CleanOnly) {
        Write-Host "=== Testing Deployments ===" -ForegroundColor Green
        
        if ($ApiOnly -or !$WebOnly) {
            Test-Deployment -Url "http://gharpe.api.local/" -ComponentName "API"
        }
        
        if ($WebOnly -or !$ApiOnly) {
            Test-Deployment -Url "http://gharpe.local/" -ComponentName "Web"
        }
    }
    
    Write-Host ""
    Write-Host "Deployment completed successfully!" -ForegroundColor Green
    
} catch {
    Write-Host "Deployment failed with error: $($_.Exception.Message)" -ForegroundColor Red
    
    # If backup was created, offer rollback
    if ($Backup -and (Test-Path $script:ApiBackupPath -or Test-Path $script:WebBackupPath)) {
        Write-Host ""
        Write-Host "Backup was created. To rollback, run:" -ForegroundColor Yellow
        Write-Host "powershell -ExecutionPolicy Bypass -File deploy-advanced.ps1 -Rollback" -ForegroundColor Cyan
    }
    
    exit 1
}