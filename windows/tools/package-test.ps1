<#
Installs a test-signed package built by package.ps1, starts it from its Start entry, checks it ran, and removes it. Run on the
Windows machine that will hold the test build (the build VM), from an administrator's session: trusting the test certificate needs one.

  package-test.ps1 -Package ...\OpenGrind_0.1.0_arm64.msix -Certificate ...\OpenGrind-test.cer
  package-test.ps1 ... -Keep          leave it installed, for looking at
  package-test.ps1 ... -Tour shared\tour.json -Snapshots out\dir -WaitForExit 900
                                      start it with the shared tour and wait up to that many seconds for it to end by itself
  package-test.ps1 ... -Tour ... -TourCatalog C:\og\mac\build\tour-catalog
                                      the built catalog the online assessment's stops read their hidden tests from
  package-test.ps1 ... -OrbCheck      start it on a new data folder of its own, and check Sam's orb draws with Direct3D

Exit code 0: it installed, its window came up, it made its catalog with no error in its log (not checked for a tour), and it uninstalled with nothing left behind. The data it made while it ran lives under the
package's own folder and goes with it.
#>
param(
    [Parameter(Mandatory)][string]$Package,
    [Parameter(Mandatory)][string]$Certificate,
    [string]$Tour = '',
    [string]$Snapshots = '',
    [string]$TourCatalog = '',
    [int]$Seconds = 120,
    [int]$WaitForExit = 0,
    [switch]$OrbCheck,
    [switch]$Keep
)
$ErrorActionPreference = 'Stop'
# Run from a scheduled task in the desktop session (win.sh run-ui), nothing is shown: the log is the result, named in the first line.
$log = Join-Path $env:TEMP 'og-package-test.log'
Start-Transcript -Path $log -Force | Out-Null
$orbRoot = Join-Path $env:TEMP 'og-orb-check'
if ($OrbCheck) {
    Remove-Item $orbRoot -Recurse -Force -ErrorAction SilentlyContinue
    # The first screen has no orb and would cover the one Home shows while the question library is made, so it is marked as answered.
    New-Item -ItemType Directory -Path $orbRoot -Force | Out-Null
    Set-Content (Join-Path $orbRoot 'defaults.json') '{ "onboardingDone": true }'
}
$Arguments = if ($OrbCheck) { "--data-root=$orbRoot" } elseif ($Tour) { "--tour=$Tour --snapshots=$Snapshots" } else { '' }
$Package = (Resolve-Path $Package).Path
$Certificate = (Resolve-Path $Certificate).Path
# The package's own name, read from its manifest: the Store's identity (OpenGrind.OpenGrind) or whatever a build put there.
Add-Type -AssemblyName System.IO.Compression.FileSystem
$zip = [IO.Compression.ZipFile]::OpenRead($Package)
try { $name = ([xml](New-Object IO.StreamReader(($zip.Entries | Where-Object FullName -eq 'AppxManifest.xml').Open())).ReadToEnd()).Package.Identity.Name }
finally { $zip.Dispose() }

# The test certificate is trusted for this machine's people (it can sign a package for them, nothing else) and removed again at the end.
$cert = Import-Certificate -FilePath $Certificate -CertStoreLocation 'Cert:\LocalMachine\TrustedPeople'
try {
    # A copy under the name used before the Store's identity goes too.
    $manifest = @(Get-AppxPackage $name -ErrorAction SilentlyContinue) + @(Get-AppxPackage OpenGrind -ErrorAction SilentlyContinue) | Where-Object { $_ }
    if ($manifest) { Write-Host "removing the OpenGrind that is installed"; $manifest | Remove-AppxPackage }
    Write-Host "== install $Package"
    Add-AppxPackage -Path $Package
    $installed = Get-AppxPackage $name
    if (-not $installed) { throw 'the package is not listed after Add-AppxPackage' }
    Write-Host ("installed {0} {1} {2}, signed by {3}, at {4}" -f $installed.Name, $installed.Version, $installed.Architecture, $installed.SignatureKind, $installed.InstallLocation)
    $deps = $installed.Dependencies | ForEach-Object { $_.Name }
    Write-Host "depends on: $($deps -join ', ')"

    # Start it the way the Start menu does: through the package, by its application id.
    $aumid = "$($installed.PackageFamilyName)!App"
    Write-Host "== start $aumid $Arguments"
    . (Join-Path $PSScriptRoot 'activate.ps1')
    # A packaged app started through the activation manager doesn't inherit this process's environment: it gets the person's.
    # So the tour's built catalog (OPENGRIND_TOUR_CATALOG, the online assessment's hidden tests) is set for the person while it starts.
    if ($Tour -and $TourCatalog) {
        [Environment]::SetEnvironmentVariable('OPENGRIND_TOUR_CATALOG', $TourCatalog, 'User')
        $env:OPENGRIND_TOUR_CATALOG = $TourCatalog
        Write-Host "OPENGRIND_TOUR_CATALOG=$TourCatalog"
    }
    $watch = [Diagnostics.Stopwatch]::StartNew()
    $processId = Start-Packaged $aumid $Arguments
    $process = $null
    while ($watch.Elapsed.TotalSeconds -lt $Seconds) {
        $process = Get-Process -Id $processId -ErrorAction SilentlyContinue | Where-Object { $_.MainWindowHandle -ne 0 }
        if ($process) { break }
        Start-Sleep -Milliseconds 250
    }
    if (-not $process) { throw "no OpenGrind window after $Seconds seconds" }
    Write-Host ("window up after {0:N1} s: pid {1}, {2} MB, path {3}" -f $watch.Elapsed.TotalSeconds, $process.Id, [int]($process.WorkingSet64 / 1MB), $process.Path)
    if ($WaitForExit -gt 0) {
        if (-not $process.WaitForExit($WaitForExit * 1000)) { Write-Host "still running after $WaitForExit s; stopping it" } else { Write-Host "ended by itself with exit code $($process.ExitCode)" }
    } else {
        Start-Sleep -Seconds 5
        if ($process.HasExited) { throw "OpenGrind exited with code $($process.ExitCode) within 5 seconds" }
        Write-Host 'still running after 5 s'
    }
    if ($OrbCheck) {
        # Home shows Sam's orb while a new data folder's question library is made: the installed package must draw it with Direct3D, not fall back to the flat sphere.
        Start-Sleep -Seconds 6
        $log = Get-Content (Join-Path $orbRoot 'log.txt') -ErrorAction SilentlyContinue | Where-Object { $_ -match 'orb' }
        $log | ForEach-Object { Write-Host "log: $_" }
        if (-not ($log | Where-Object { $_ -match 'The orb draws with' })) { throw 'the orb never set up Direct3D in the installed package' }
        if ($log | Where-Object { $_ -match "couldn't|flat" }) { throw 'the orb fell back to the flat sphere in the installed package' }
        Write-Host 'the orb draws with Direct3D'
    }
    # Where the installed app keeps its files (DataHome): the package's real LocalState folder, which the code runner's sandboxed programs can reach.
    # Windows redirects a new folder under %LocalAppData% into LocalCache, where they can't: nothing may have gone there.
    $home_ = Join-Path $env:LOCALAPPDATA "Packages\$($installed.PackageFamilyName)"
    $state = Join-Path $home_ 'LocalState'
    Write-Host "data folder: $state"
    Get-ChildItem $state -ErrorAction SilentlyContinue | ForEach-Object { Write-Host ("  {0}{1}" -f $_.Name, $(if ($_.PSIsContainer) { '\' } else { " ($($_.Length) bytes)" })) }
    Get-ChildItem (Join-Path $state 'runtimes') -ErrorAction SilentlyContinue | ForEach-Object { Write-Host ("  runtimes\{0}: {1}" -f $_.Name, ((Get-ChildItem $_.FullName -Directory | ForEach-Object Name) -join ', ')) }
    # The catalog the app builds from the shards it ships with: without it every page is empty. Its first build takes a few seconds.
    # The orb check runs on a data folder of its own, so the catalog and the log are looked for there. A tour runs on a new data
    # folder the app makes itself, and its stops show any empty page.
    if (-not $Tour) {
        $dataRoot = if ($OrbCheck) { $orbRoot } else { $state }
        $catalog = Join-Path $dataRoot 'catalog.db'
        for ($i = 0; $i -lt 60 -and -not (Test-Path $catalog); $i++) { Start-Sleep -Milliseconds 500 }
        $errors = Get-Content (Join-Path $dataRoot 'log.txt') -ErrorAction SilentlyContinue | Where-Object { $_ -match ' error: ' }
        $errors | ForEach-Object { Write-Host "log: $_" }
        if (-not (Test-Path $catalog)) { throw 'the installed app made no catalog.db, so it has no questions' }
        if ($errors) { throw 'the installed app logged errors' }
        Write-Host 'catalog.db made, no errors in the log'
    }
    $redirected = Join-Path $home_ 'LocalCache\Local\OpenGrind'
    if (Test-Path $redirected) { throw "the app wrote into the redirected folder $redirected" }
    if ($Keep) { return }
    if (-not $process.HasExited) { Stop-Process -Id $process.Id -Force }
    Start-Sleep -Seconds 1
}
finally {
    if ($Tour -and $TourCatalog) { [Environment]::SetEnvironmentVariable('OPENGRIND_TOUR_CATALOG', $null, 'User') }
    if (-not $Keep) {
        Get-AppxPackage $name -ErrorAction SilentlyContinue | Remove-AppxPackage
        Remove-Item "Cert:\LocalMachine\TrustedPeople\$($cert.Thumbprint)" -ErrorAction SilentlyContinue
    }
}
if (-not $Keep) {
    if (Get-AppxPackage $name -ErrorAction SilentlyContinue) { throw 'still installed after Remove-AppxPackage' }
    $left = Get-ChildItem "$env:LOCALAPPDATA\Packages" -Filter 'OpenGrind_*' -ErrorAction SilentlyContinue
    if ($left) { throw "the package's data folder is still there: $($left.FullName)" }
    Write-Host 'uninstalled, nothing left behind'
}
Stop-Transcript | Out-Null
