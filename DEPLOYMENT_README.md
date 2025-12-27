# Deployment Scripts for GHARpe

This document describes the deployment scripts available for publishing the API and Web projects to IIS.

## Available Scripts

### 1. `deploy.ps1` - Basic Deployment Script
A simple PowerShell script that builds and publishes both projects to the specified IIS folders.

**Usage:**
```powershell
# Basic deployment (uses default paths)
powershell -ExecutionPolicy Bypass -File deploy.ps1

# With custom paths
powershell -ExecutionPolicy Bypass -File deploy.ps1 -ApiPublishPath "C:\custom\api\path" -WebPublishPath "C:\custom\web\path"
```

### 2. `deploy.bat` - Batch File Wrapper
A Windows batch file that provides a simple way to run the deployment script.

**Usage:**
```cmd
deploy.bat
```

### 3. `deploy-advanced.ps1` - Advanced Deployment Script
A comprehensive PowerShell script with additional features including backup, rollback, and testing capabilities.

**Usage:**
```powershell
# Basic deployment
powershell -ExecutionPolicy Bypass -File deploy-advanced.ps1

# With backup before deployment
powershell -ExecutionPolicy Bypass -File deploy-advanced.ps1 -Backup

# Deploy only API
powershell -ExecutionPolicy Bypass -File deploy-advanced.ps1 -ApiOnly

# Deploy only Web
powershell -ExecutionPolicy Bypass -File deploy-advanced.ps1 -WebOnly

# Rollback to previous backup
powershell -ExecutionPolicy Bypass -File deploy-advanced.ps1 -Rollback

# Clean deployment directories only
powershell -ExecutionPolicy Bypass -File deploy-advanced.ps1 -CleanOnly
```

## Deployment Paths

The scripts are configured to deploy to the following IIS folders:

- **API Project**: `C:\inetpub\wwwroot\CanDev\GHARpe\Api`
- **Web Project**: `C:\inetpub\wwwroot\CanDev\GHARpe\AdminPanel`

## IIS Website URLs

The applications are configured to run on the following URLs:

- **API**: http://gharpe.api.local/
- **Web**: http://gharpe.local/

## Advanced Script Features

### Backup and Rollback
The advanced script can create backups of existing deployments before deploying new versions:

```powershell
# Deploy with backup
powershell -ExecutionPolicy Bypass -File deploy-advanced.ps1 -Backup

# Rollback to previous backup
powershell -ExecutionPolicy Bypass -File deploy-advanced.ps1 -Rollback
```

Backups are stored in: `C:\inetpub\wwwroot\CanDev\GHARpe\Backups`

### Selective Deployment
Deploy only specific components:

```powershell
# Deploy only the API
powershell -ExecutionPolicy Bypass -File deploy-advanced.ps1 -ApiOnly

# Deploy only the Web application
powershell -ExecutionPolicy Bypass -File deploy-advanced.ps1 -WebOnly
```

### Testing
The advanced script includes automatic testing of deployed applications to verify they are responding correctly.

### Clean Mode
Clean deployment directories without deploying:

```powershell
powershell -ExecutionPolicy Bypass -File deploy-advanced.ps1 -CleanOnly
```

## Configuration Options

### Script Parameters

| Parameter | Type | Default | Description |
|-----------|------|---------|-------------|
| `Configuration` | string | "Release" | Build configuration (Debug/Release) |
| `ApiPublishPath` | string | `C:\inetpub\wwwroot\CanDev\GHARpe\Api` | API deployment path |
| `WebPublishPath` | string | `C:\inetpub\wwwroot\CanDev\GHARpe\AdminPanel` | Web deployment path |
| `Backup` | switch | false | Create backup before deployment |
| `Rollback` | switch | false | Rollback to previous backup |
| `CleanOnly` | switch | false | Clean directories only |
| `ApiOnly` | switch | false | Deploy only API |
| `WebOnly` | switch | false | Deploy only Web |
| `BackupPath` | string | `C:\inetpub\wwwroot\CanDev\GHARpe\Backups` | Backup storage path |

## Prerequisites

1. **.NET 9.0 SDK** - Required for building the projects
2. **PowerShell 7+** - Required for running the scripts
3. **IIS** - Configured with the appropriate websites
4. **Administrator Rights** - Required for writing to IIS directories

## Troubleshooting

### Common Issues

1. **Permission Denied**
   - Ensure you're running the script as Administrator
   - Check that IIS application pools have proper permissions

2. **Build Failures**
   - Ensure .NET 9.0 SDK is installed
   - Check that all project dependencies are available

3. **Deployment Failures**
   - Verify IIS directories exist and are writable
   - Check that IIS websites are properly configured

4. **Application Not Responding**
   - Check IIS application pool settings
   - Verify web.config files are properly configured
   - Check application logs in the `logs` directory

### Logs

Deployment logs are created in the following locations:
- API: `C:\inetpub\wwwroot\CanDev\GHARpe\Api\logs\`
- Web: `C:\inetpub\wwwroot\CanDev\GHARpe\AdminPanel\logs\`

## Security Considerations

1. **File Permissions**: Ensure only authorized users have access to deployment scripts
2. **Backup Security**: Backup directories should be secured appropriately
3. **IIS Security**: Follow IIS security best practices for production deployments

## Maintenance

### Regular Tasks

1. **Clean Old Backups**: Periodically clean old backup files to save disk space
2. **Update Dependencies**: Keep .NET SDK and PowerShell updated
3. **Monitor Logs**: Regularly check application logs for issues

### Backup Management

Backups are automatically timestamped. To clean old backups:

```powershell
# List all backups
Get-ChildItem "C:\inetpub\wwwroot\CanDev\GHARpe\Backups"

# Remove backups older than 30 days
Get-ChildItem "C:\inetpub\wwwroot\CanDev\GHARpe\Backups" | 
    Where-Object { $_.CreationTime -lt (Get-Date).AddDays(-30) } | 
    Remove-Item -Recurse -Force
``` 