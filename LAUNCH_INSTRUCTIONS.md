# Launch Instructions

This project now includes multiple ways to start both the API and Web applications simultaneously.

## Option 1: VS Code (Recommended)

1. Open the project in VS Code
2. Press `F5` or go to Run and Debug (Ctrl+Shift+D)
3. Select "API + Web" from the dropdown
4. Click the play button or press F5

This will:
- Build the entire solution
- Start the API on http://localhost:5283
- Start the Admin Portal on http://localhost:5081
- Open both applications in your browser

## Option 2: Command Line Scripts

### On macOS/Linux:
```bash
./start-applications.sh
```

### On Windows:
```powershell
.\start-applications.ps1
```

## Option 3: Manual Commands

If you prefer to run manually, open two terminal windows:

**Terminal 1 (API):**
```bash
cd GHARpe.Api
dotnet run
```

**Terminal 2 (Admin Portal):**
```bash
cd GHARpe.AdminPortal
dotnet run
```

## URLs

- **API**: http://localhost:5283
- **Admin Portal**: http://localhost:5081

## Stopping Applications

- **VS Code**: Click the stop button in the debug toolbar
- **Scripts**: Press Ctrl+C in the terminal
- **Manual**: Press Ctrl+C in each terminal window

## Troubleshooting

If you encounter issues:

1. **Port conflicts**: The scripts automatically detect and resolve port conflicts by stopping processes using ports 5283 or 5081
2. Run `dotnet clean` and `dotnet build` to ensure a clean build
3. Check that all dependencies are restored with `dotnet restore`
4. Ensure you have .NET 9.0 SDK installed
5. **Favicon 404**: A favicon.ico file has been added to prevent 404 errors

## Development Notes

- The API runs on port 5283 (HTTP) and 7093 (HTTPS)
- The Admin Portal runs on port 5081 (HTTP) and 7118 (HTTPS)
- Both applications are configured for Development environment
- The launch configurations include automatic browser opening for the Admin Portal
- Projects are built for .NET 9.0