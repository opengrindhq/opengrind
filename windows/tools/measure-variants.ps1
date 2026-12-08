<#
Size and start-up of published builds side by side. Each folder under -Root is one `dotnet publish` output (fdd, r2r, trim, ...); the
bundled shards are left out of the size, since every variant carries the same 24 MB of them. Run it in the desktop session (win.sh run-ui): the start-up
bench needs a window. The result is a text file.

  measure-variants.ps1 -Root C:\og-release\out -Out C:\og-release\out\measure.txt [-Runs 6]
#>
param(
    [Parameter(Mandatory)][string]$Root,
    [Parameter(Mandatory)][string]$Out,
    [int]$Runs = 6,
    [string[]]$Names = @()
)
$ErrorActionPreference = 'Stop'
Start-Transcript -Path "$Out.log" -Force | Out-Null
$lines = @()
$folders = Get-ChildItem $Root -Directory | Where-Object { Test-Path (Join-Path $_.FullName 'OpenGrind.exe') }
if ($Names.Count) { $folders = $folders | Where-Object { $Names -contains $_.Name } }
foreach ($folder in $folders) {
    $files = Get-ChildItem $folder.FullName -Recurse -File | Where-Object { $_.FullName -notmatch '\\Resources\\Shards\\' }
    $mb = ($files | Measure-Object Length -Sum).Sum / 1MB
    $lines += ('{0}: {1:N0} MB in {2} files (without the shards)' -f $folder.Name, $mb, $files.Count)
    $result = Join-Path $env:TEMP ("og-bench-$($folder.Name).txt")
    & (Join-Path $PSScriptRoot 'startup-bench.ps1') -Exe (Join-Path $folder.FullName 'OpenGrind.exe') -Runs $Runs -Out $result -Label $folder.Name
    $lines += (Get-Content $result | Select-Object -Last 2)
}
$lines | Set-Content $Out
Stop-Transcript | Out-Null
