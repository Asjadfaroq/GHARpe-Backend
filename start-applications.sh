#!/bin/bash

# Start Applications Script for GHARpe
# This script builds and starts both the API and Web applications

echo "=== GHARpe Application Startup Script ==="
echo "Building solution..."

# Build the solution
dotnet build "GHARpe.sln"

if [ $? -ne 0 ]; then
    echo "Build failed! Please check for errors."
    exit 1
fi

echo "Build successful!"
echo "Starting applications..."

# Start API in background
echo "Starting API..."
dotnet run --project GHARpe.Api > api.log 2>&1 &
API_PID=$!

# Wait a moment for API to start
sleep 3

# Start Web in background
echo "Starting Admin Portal..."
dotnet run --project GHARpe.AdminPortal > web.log 2>&1 &
WEB_PID=$!

echo "Applications started!"
echo "API should be available at: http://localhost:5283"
echo "Admin Portal should be available at: http://localhost:5081"
echo "Press Ctrl+C to stop all applications"

# Wait for interrupt signal
trap 'echo "Stopping applications..."; kill $API_PID $WEB_PID 2>/dev/null; echo "Applications stopped."; exit' INT

# Keep the script running
wait 