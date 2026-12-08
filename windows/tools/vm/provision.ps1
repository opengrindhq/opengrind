# Build tools for the OpenGrind build VM. create.sh runs this over SSH; it is safe to run again.
$ErrorActionPreference = "Stop"
$ProgressPreference = "SilentlyContinue"

New-Item -ItemType Directory -Force C:\og, C:\og\.vm | Out-Null

Write-Output "Defender: skip the build folders"
Add-MpPreference -ExclusionPath C:\og, C:\dotnet, "C:\Users\dev\.nuget", "C:\Users\dev\AppData\Local\Temp"
Add-MpPreference -ExclusionProcess dotnet.exe, MSBuild.exe, VBCSCompiler.exe

Write-Output ".NET 10 SDK (win-arm64) into C:\dotnet"
if (-not (Test-Path C:\dotnet-install.ps1)) {
  Invoke-WebRequest -UseBasicParsing https://dot.net/v1/dotnet-install.ps1 -OutFile C:\dotnet-install.ps1
}
& C:\dotnet-install.ps1 -Channel 10.0 -Architecture arm64 -InstallDir C:\dotnet -NoPath

$machine = [Environment]::GetEnvironmentVariable("Path", "Machine")
if ($machine -notlike "*C:\dotnet*") {
  [Environment]::SetEnvironmentVariable("Path", "C:\dotnet;$machine", "Machine")
}
[Environment]::SetEnvironmentVariable("DOTNET_ROOT", "C:\dotnet", "Machine")
[Environment]::SetEnvironmentVariable("DOTNET_CLI_TELEMETRY_OPTOUT", "1", "Machine")
[Environment]::SetEnvironmentVariable("DOTNET_NOLOGO", "1", "Machine")
[Environment]::SetEnvironmentVariable("DOTNET_SKIP_FIRST_TIME_EXPERIENCE", "1", "Machine")

& C:\dotnet\dotnet.exe --info | Select-Object -First 12
Set-Content C:\og\.vm\provisioned.txt (Get-Date -Format s)
