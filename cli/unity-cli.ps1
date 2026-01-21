<#
.SYNOPSIS
    Unity CLI Tools - Command-line interface for Unity project operations

.DESCRIPTION
    Provides commands to setup scenes, build, run tests, and manage the Unity project
    from the command line without opening the Unity Editor GUI.

.PARAMETER Command
    The command to execute:
    - setup-demo      : Create the AI Vision demo scene
    - setup-smiley    : Create the smiley face tracking scene
    - setup-html5     : Create the HTML5 face tracking scene
    - build           : Build the project for Windows
    - test            : Run EditMode tests
    - refresh         : Refresh asset database
    - info            : Print project info
    - start-tracker   : Start the HTML5 face tracker server
    - help            : Show this help

.EXAMPLE
    .\unity-cli.ps1 setup-demo
    Creates the AI Vision demo scene

.EXAMPLE
    .\unity-cli.ps1 start-tracker
    Starts the HTML5 face tracker WebSocket server
#>

param(
    [Parameter(Position = 0)]
    [ValidateSet("setup-demo", "setup-smiley", "setup-html5", "build", "test", "refresh", "info", "start-tracker", "help")]
    [string]$Command = "help"
)

# Configuration
# Project root is the parent of the 'cli' folder (where this script lives)
$ProjectPath = Split-Path -Parent $PSScriptRoot
$UnityPaths = @(
    "C:\Program Files\Unity\Hub\Editor\6000.3.4f1\Editor\Unity.exe",
    "C:\Program Files\Unity\Hub\Editor\6000.0.0f1\Editor\Unity.exe",
    "C:\Program Files\Unity\Hub\Editor\2023.2.0f1\Editor\Unity.exe",
    "C:\Program Files\Unity\Hub\Editor\2022.3.0f1\Editor\Unity.exe"
)

# Find Unity executable
function Find-Unity {
    foreach ($path in $UnityPaths) {
        if (Test-Path $path) {
            return $path
        }
    }
    
    # Try to find any Unity installation
    $hubPath = "C:\Program Files\Unity\Hub\Editor"
    if (Test-Path $hubPath) {
        $versions = Get-ChildItem $hubPath -Directory | Sort-Object Name -Descending
        foreach ($ver in $versions) {
            $exePath = Join-Path $ver.FullName "Editor\Unity.exe"
            if (Test-Path $exePath) {
                return $exePath
            }
        }
    }
    
    return $null
}

function Write-Header {
    param([string]$Title)
    Write-Host ""
    Write-Host "============================================" -ForegroundColor Cyan
    Write-Host "  $Title" -ForegroundColor Cyan
    Write-Host "============================================" -ForegroundColor Cyan
    Write-Host ""
}

function Write-Success {
    param([string]$Message)
    Write-Host "[OK] $Message" -ForegroundColor Green
}

function Write-Error {
    param([string]$Message)
    Write-Host "[ERROR] $Message" -ForegroundColor Red
}

function Write-Info {
    param([string]$Message)
    Write-Host "[INFO] $Message" -ForegroundColor Yellow
}

function Invoke-UnityCommand {
    param(
        [string]$Method,
        [string]$Description
    )
    
    $unity = Find-Unity
    if (-not $unity) {
        Write-Error "Unity not found. Please install Unity Hub and Unity Editor."
        Write-Info "Expected locations:"
        foreach ($path in $UnityPaths) {
            Write-Host "  - $path" -ForegroundColor Gray
        }
        return $false
    }
    
    Write-Info "Using Unity: $unity"
    Write-Info "Project: $ProjectPath"
    Write-Info "Method: $Method"
    Write-Host ""
    
    $logFile = Join-Path $ProjectPath "Logs\cli-output.log"
    
    $args = @(
        "-batchmode",
        "-quit",
        "-projectPath", "`"$ProjectPath`"",
        "-executeMethod", $Method,
        "-logFile", "`"$logFile`""
    )
    
    Write-Info "Running Unity in batch mode..."
    Write-Info "Log file: $logFile"
    Write-Host ""
    
    $process = Start-Process -FilePath $unity -ArgumentList $args -Wait -PassThru -NoNewWindow
    
    if ($process.ExitCode -eq 0) {
        Write-Success "$Description completed successfully!"
        return $true
    } else {
        Write-Error "$Description failed with exit code $($process.ExitCode)"
        Write-Info "Check log file for details: $logFile"
        
        # Show last few lines of log
        if (Test-Path $logFile) {
            Write-Host ""
            Write-Host "Last 20 lines of log:" -ForegroundColor Yellow
            Get-Content $logFile -Tail 20 | ForEach-Object { Write-Host "  $_" -ForegroundColor Gray }
        }
        
        return $false
    }
}

function Start-FaceTracker {
    $trackerPath = Join-Path $ProjectPath "html5-face-tracker"
    
    if (-not (Test-Path $trackerPath)) {
        Write-Error "HTML5 face tracker not found at: $trackerPath"
        return
    }
    
    # Check if Node.js is installed
    $node = Get-Command node -ErrorAction SilentlyContinue
    if (-not $node) {
        Write-Error "Node.js not found. Please install Node.js from https://nodejs.org"
        return
    }
    
    Write-Info "Node.js version: $(node --version)"
    
    # Install dependencies if needed
    $nodeModules = Join-Path $trackerPath "node_modules"
    if (-not (Test-Path $nodeModules)) {
        Write-Info "Installing dependencies..."
        Push-Location $trackerPath
        npm install
        Pop-Location
    }
    
    Write-Header "Starting Face Tracker Server"
    Write-Info "HTTP Server: http://localhost:3000"
    Write-Info "WebSocket: ws://localhost:8081"
    Write-Host ""
    Write-Info "Press Ctrl+C to stop"
    Write-Host ""
    
    Push-Location $trackerPath
    node server.js
    Pop-Location
}

function Show-Help {
    Write-Header "Unity CLI Tools"
    
    Write-Host "USAGE:" -ForegroundColor White
    Write-Host "  .\unity-cli.ps1 <command>" -ForegroundColor Gray
    Write-Host ""
    
    Write-Host "COMMANDS:" -ForegroundColor White
    Write-Host "  setup-demo     " -NoNewline -ForegroundColor Cyan
    Write-Host "Create the AI Vision demo scene"
    
    Write-Host "  setup-smiley   " -NoNewline -ForegroundColor Cyan
    Write-Host "Create the smiley face tracking scene"
    
    Write-Host "  setup-html5    " -NoNewline -ForegroundColor Cyan
    Write-Host "Create the HTML5 face tracking scene"
    
    Write-Host "  build          " -NoNewline -ForegroundColor Cyan
    Write-Host "Build the project for Windows"
    
    Write-Host "  test           " -NoNewline -ForegroundColor Cyan
    Write-Host "Run EditMode tests"
    
    Write-Host "  refresh        " -NoNewline -ForegroundColor Cyan
    Write-Host "Refresh Unity asset database"
    
    Write-Host "  info           " -NoNewline -ForegroundColor Cyan
    Write-Host "Print project information"
    
    Write-Host "  start-tracker  " -NoNewline -ForegroundColor Cyan
    Write-Host "Start the HTML5 face tracker server"
    
    Write-Host "  help           " -NoNewline -ForegroundColor Cyan
    Write-Host "Show this help message"
    
    Write-Host ""
    Write-Host "EXAMPLES:" -ForegroundColor White
    Write-Host "  .\unity-cli.ps1 setup-demo" -ForegroundColor Gray
    Write-Host "  .\unity-cli.ps1 start-tracker" -ForegroundColor Gray
    Write-Host ""
    
    Write-Host "WORKFLOW:" -ForegroundColor White
    Write-Host "  1. Run 'setup-html5' to create the scene" -ForegroundColor Gray
    Write-Host "  2. Run 'start-tracker' to start the face tracking server" -ForegroundColor Gray
    Write-Host "  3. Open http://localhost:3000 in your browser" -ForegroundColor Gray
    Write-Host "  4. Open Unity and press Play" -ForegroundColor Gray
    Write-Host ""
}

# Main execution
switch ($Command) {
    "setup-demo" {
        Write-Header "Setting up AI Vision Demo Scene"
        Invoke-UnityCommand -Method "UnityCliTools.SetupDemoScene" -Description "Demo scene setup"
    }
    
    "setup-smiley" {
        Write-Header "Setting up Smiley Face Scene"
        Invoke-UnityCommand -Method "UnityCliTools.SetupSmileyFaceScene" -Description "Smiley face scene setup"
    }
    
    "setup-html5" {
        Write-Header "Setting up HTML5 Face Tracking Scene"
        Invoke-UnityCommand -Method "UnityCliTools.SetupHtml5FaceTrackingScene" -Description "HTML5 face tracking scene setup"
    }
    
    "build" {
        Write-Header "Building Project"
        Invoke-UnityCommand -Method "UnityCliTools.BuildWindows" -Description "Windows build"
    }
    
    "test" {
        Write-Header "Running Tests"
        $unity = Find-Unity
        if ($unity) {
            $logFile = Join-Path $ProjectPath "Logs\test-output.log"
            $args = @(
                "-runTests",
                "-batchmode",
                "-projectPath", "`"$ProjectPath`"",
                "-testPlatform", "EditMode",
                "-logFile", "`"$logFile`""
            )
            Write-Info "Running EditMode tests..."
            Start-Process -FilePath $unity -ArgumentList $args -Wait -NoNewWindow
            Write-Success "Tests completed. Check log: $logFile"
        }
    }
    
    "refresh" {
        Write-Header "Refreshing Assets"
        Invoke-UnityCommand -Method "UnityCliTools.RefreshAssets" -Description "Asset refresh"
    }
    
    "info" {
        Write-Header "Project Information"
        Invoke-UnityCommand -Method "UnityCliTools.PrintProjectInfo" -Description "Project info"
    }
    
    "start-tracker" {
        Start-FaceTracker
    }
    
    "help" {
        Show-Help
    }
    
    default {
        Show-Help
    }
}
