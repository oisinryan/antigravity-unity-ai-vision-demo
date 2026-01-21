# Unity Command Line Installation Script for Windows
# Usage: .\install-unity.ps1 -InstallerPath "path\to\UnitySetup64.exe" -InstallPath "C:\Program Files\Unity"

param(
    [Parameter(Mandatory=$false)]
    [string]$InstallerPath = "",
    
    [Parameter(Mandatory=$false)]
    [string]$InstallPath = "C:\Program Files\Unity",
    
    [Parameter(Mandatory=$false)]
    [string]$UnityVersion = "",
    
    [Parameter(Mandatory=$false)]
    [string]$Changeset = ""
)

Write-Host "Unity Command Line Installation Script" -ForegroundColor Cyan
Write-Host "======================================" -ForegroundColor Cyan
Write-Host ""

# Function to download Unity installer
function Download-UnityInstaller {
    param(
        [string]$Version,
        [string]$ChangesetId,
        [string]$OutputPath
    )
    
    if ([string]::IsNullOrEmpty($ChangesetId)) {
        Write-Host "Error: Changeset ID is required for automated download." -ForegroundColor Red
        Write-Host "Please visit https://unity.com/download/confirmation to get the installer URL." -ForegroundColor Yellow
        return $false
    }
    
    $downloadUrl = "http://download.unity3d.com/download_unity/$ChangesetId/Windows64EditorInstaller/UnitySetup64.exe"
    Write-Host "Downloading Unity installer from: $downloadUrl" -ForegroundColor Yellow
    
    try {
        $ProgressPreference = 'SilentlyContinue'
        Invoke-WebRequest -Uri $downloadUrl -OutFile $OutputPath -UseBasicParsing
        Write-Host "Download completed: $OutputPath" -ForegroundColor Green
        return $true
    }
    catch {
        Write-Host "Error downloading installer: $_" -ForegroundColor Red
        return $false
    }
}

# Check if installer path is provided or needs to be downloaded
if ([string]::IsNullOrEmpty($InstallerPath)) {
    if ([string]::IsNullOrEmpty($Changeset)) {
        Write-Host "No installer path or changeset provided." -ForegroundColor Yellow
        Write-Host ""
        Write-Host "Please provide one of the following:" -ForegroundColor Yellow
        Write-Host "  1. Path to existing installer: -InstallerPath 'path\to\UnitySetup64.exe'" -ForegroundColor White
        Write-Host "  2. Changeset ID for download: -Changeset 'xxxxx' (from Unity download page)" -ForegroundColor White
        Write-Host ""
        Write-Host "To get the changeset ID:" -ForegroundColor Cyan
        Write-Host "  1. Visit https://unity.com/download/confirmation" -ForegroundColor White
        Write-Host "  2. Download the Unity installer" -ForegroundColor White
        Write-Host "  3. The URL will contain the changeset ID" -ForegroundColor White
        exit 1
    }
    
    $InstallerPath = Join-Path $env:TEMP "UnitySetup64.exe"
    if (-not (Download-UnityInstaller -Version $UnityVersion -ChangesetId $Changeset -OutputPath $InstallerPath)) {
        exit 1
    }
}

# Verify installer exists
if (-not (Test-Path $InstallerPath)) {
    Write-Host "Error: Installer not found at: $InstallerPath" -ForegroundColor Red
    exit 1
}

Write-Host "Installer: $InstallerPath" -ForegroundColor Green
Write-Host "Install Path: $InstallPath" -ForegroundColor Green
Write-Host ""

# Create installation directory if it doesn't exist
$parentDir = Split-Path -Parent $InstallPath
if (-not (Test-Path $parentDir)) {
    Write-Host "Creating directory: $parentDir" -ForegroundColor Yellow
    New-Item -ItemType Directory -Path $parentDir -Force | Out-Null
}

# Install Unity Editor
Write-Host "Installing Unity Editor..." -ForegroundColor Cyan
Write-Host "This may take several minutes. Please wait..." -ForegroundColor Yellow
Write-Host ""

# Note: /D must be the last argument and should NOT be in quotes, even if path has spaces
# PowerShell requires special handling for paths with spaces
$installArgs = "/S", "/D=$InstallPath"

try {
    $process = Start-Process -FilePath $InstallerPath -ArgumentList $installArgs -Wait -PassThru -NoNewWindow
    
    if ($process.ExitCode -eq 0) {
        Write-Host ""
        Write-Host "Unity Editor installed successfully!" -ForegroundColor Green
        Write-Host "Installation location: $InstallPath" -ForegroundColor Green
        Write-Host "Unity executable: $InstallPath\Editor\Unity.exe" -ForegroundColor Green
    }
    else {
        Write-Host ""
        Write-Host "Installation completed with exit code: $($process.ExitCode)" -ForegroundColor Yellow
        Write-Host "Please check if Unity was installed correctly." -ForegroundColor Yellow
    }
}
catch {
    Write-Host ""
    Write-Host "Error during installation: $_" -ForegroundColor Red
    exit 1
}

Write-Host ""
Write-Host "Installation script completed." -ForegroundColor Cyan
Write-Host ""
Write-Host "To install additional components (Android, iOS, etc.), use:" -ForegroundColor Yellow
Write-Host "  ComponentInstaller.exe /S /D=$InstallPath" -ForegroundColor White
