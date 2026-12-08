<#
Builds the Windows release: the MSIX package for x64 and Arm64, the bundle of both for the Store, and the files that go with a
download. Runs on Windows (the build VM through windows/tools/package.sh, or a PC); nothing is signed with a real certificate, uploaded or submitted.

  package.ps1                         both architectures; signed with a test certificate this script makes (a download can't be installed
                                      without one; the Store re-signs, so the upload needs none)
  package.ps1 -Platforms ARM64        one architecture
  package.ps1 -ReadyToRun             trimmed ReadyToRun in place of Native AOT, the default
  package.ps1 -Pfx my.pfx -PfxPassword secret
                                      sign with a certificate you hold (SignPath, or the one a code-signing service issued). Its subject must be
                                      the manifest's Publisher.
  package.ps1 -IdentityName X -Publisher "CN=..." -PublisherDisplayName Y
                                      the values Partner Center shows for the reserved name, put into the manifest for this build only
  package.ps1 -GoogleSecretFile <file>
                                      the Google Desktop client's secret, put into formats\server.json for this build only and the file
                                      deleted; without it, the variable OPENGRIND_GOOGLE_DESKTOP_CLIENT_SECRET. Without either, the package has no
                                      Google sign-in. The repository's server.json never holds it.
  package.ps1 -BaseUrl <where this release's files will be> -FeedUrl <where OpenGrind.appinstaller will be>
                                      the addresses in the App Installer file. FeedUrl is the one the signed pointer names (apps.windows.update): it is
                                      the same for every release, so it must always reach the newest file ("releases/latest/download/..." on GitHub).

Output, in windows\build\package\<version>\:
  OpenGrind_<v>_x64.msix, OpenGrind_<v>_arm64.msix    one package per architecture
  OpenGrind_<v>.msixbundle                            both in one file, what the Store and App Installer take
  OpenGrind_<v>.msixupload                            the bundle in the zip Partner Center's upload asks for
  OpenGrind.appinstaller                              the App Installer file for a download, pointing at -BaseUrl
  OpenGrind-test.cer                                  (test build only) the public half of the test certificate, to trust it
The test certificate's private key is made in the current user's certificate store and in a .pfx under windows\build\package\.test-cert\, which
.gitignore keeps out of the repository. It is for installing a test build on a machine of your own, nowhere else.
#>
param(
    [string[]]$Platforms = @('x64', 'ARM64'),
    [string]$Configuration = 'Release',
    [switch]$ReadyToRun,
    [string]$Pfx = '',
    [string]$PfxPassword = '',
    [string]$IdentityName = '',
    [string]$Publisher = '',
    [string]$PublisherDisplayName = '',
    [string]$GoogleSecretFile = '',
    [string]$BaseUrl = 'https://example.invalid/releases/download/v0.1.0',
    [string]$FeedUrl = 'https://example.invalid/releases/latest/download/OpenGrind.appinstaller'
)
$ErrorActionPreference = 'Stop'
$here = Split-Path -Parent $MyInvocation.MyCommand.Path
$win = Resolve-Path (Join-Path $here '..')
$app = Join-Path $win 'OpenGrind.App'
$manifestPath = Join-Path $app 'Package.appxmanifest'
$projectPath = Join-Path $app 'OpenGrind.App.csproj'
$serverPath = Resolve-Path (Join-Path $win '..\formats\server.json')

function Invoke-Native([string]$exe, [string[]]$arguments) {
    & $exe @arguments
    if ($LASTEXITCODE -ne 0) { throw "$exe failed with exit code $LASTEXITCODE" }
}

$version = ([xml](Get-Content $projectPath)).Project.PropertyGroup.Version | Where-Object { $_ } | Select-Object -First 1
$out = Join-Path $win "build\package\$version"
New-Item -ItemType Directory -Force $out | Out-Null

# Windows PowerShell's Set-Content -Encoding UTF8 starts the file with a byte-order mark, and the app's JSON reader refuses server.json
# that starts with one: the installed app then opens with no catalog. Every file this script changes is written back without one.
function Write-Text([string]$Path, [string]$Text) { [IO.File]::WriteAllText($Path, $Text, (New-Object Text.UTF8Encoding $false)) }

# The identity values go into the manifest, and the Google secret into server.json, for this build only; both files are put back after.
$original = Get-Content $manifestPath -Raw
$originalServer = Get-Content $serverPath -Raw
try {
    $secret = if ($GoogleSecretFile) { (Get-Content $GoogleSecretFile -Raw).Trim() } else { "$env:OPENGRIND_GOOGLE_DESKTOP_CLIENT_SECRET".Trim() }
    if ($secret) {
        $withSecret = $originalServer -replace '("googleDesktopClientSecret":\s*)null', "`${1}`"$secret`""
        if ($withSecret -eq $originalServer) { throw 'formats\server.json has no "googleDesktopClientSecret": null to fill' }
        Write-Text $serverPath $withSecret
        Write-Host '== Google sign-in: the secret is in this build'
    } else {
        Write-Warning 'no Google Desktop client secret: this package has no Google sign-in'
    }
    $text = $original
    if ($IdentityName) { $text = $text -replace '(<Identity Name=")[^"]*(")', "`${1}$IdentityName`$2" }
    if ($Publisher) { $text = $text -replace '(Publisher=")[^"]*(")', "`${1}$Publisher`$2" }
    if ($PublisherDisplayName) { $text = $text -replace '(<PublisherDisplayName>)[^<]*(</PublisherDisplayName>)', "`${1}$PublisherDisplayName`$2" }
    if ($text -ne $original) { Write-Text $manifestPath $text }
    $manifest = [xml]$text
    $subject = $manifest.Package.Identity.Publisher
    $identity = $manifest.Package.Identity.Name

    # The certificate: the one given, or a test one with the manifest's Publisher as its subject (a package is signed by exactly that name).
    $testBuild = -not $Pfx
    if ($testBuild) {
        $certDir = Join-Path $win 'build\package\.test-cert'
        New-Item -ItemType Directory -Force $certDir | Out-Null
        $Pfx = Join-Path $certDir 'test.pfx'
        $PfxPassword = 'test-only-' + [guid]::NewGuid().ToString('N')
        $cert = New-SelfSignedCertificate -Type Custom -Subject $subject -KeyUsage DigitalSignature -FriendlyName 'OpenGrind test package' `
            -CertStoreLocation 'Cert:\CurrentUser\My' -KeyExportPolicy Exportable `
            -TextExtension @('2.5.29.37={text}1.3.6.1.5.5.7.3.3', '2.5.29.19={text}') -NotAfter (Get-Date).AddMonths(6)
        Export-PfxCertificate -Cert $cert -FilePath $Pfx -Password (ConvertTo-SecureString $PfxPassword -AsPlainText -Force) | Out-Null
        Export-Certificate -Cert $cert -FilePath (Join-Path $out 'OpenGrind-test.cer') | Out-Null
        Remove-Item "Cert:\CurrentUser\My\$($cert.Thumbprint)"
    }

    $packages = @()
    foreach ($platform in $Platforms) {
        $dir = Join-Path $win "build\package\.layout\$platform"
        if (Test-Path $dir) { Remove-Item $dir -Recurse -Force }
        Write-Host "== $platform"
        Invoke-Native dotnet @('publish', $projectPath, '-c', $Configuration, "-p:Platform=$platform", '-p:Packaged=true', "-p:Aot=$(if ($ReadyToRun) { 'false' } else { 'true' })",
            "-p:AppxPackageDir=$dir\", '-p:AppxPackageSigningEnabled=true', "-p:PackageCertificateKeyFile=$Pfx", "-p:PackageCertificatePassword=$PfxPassword",
            '-nologo', '-v', 'q')
        $msix = Get-ChildItem $dir -Recurse -Filter *.msix | Select-Object -First 1
        if (-not $msix) { throw "no .msix came out of the $platform build" }
        $name = "OpenGrind_${version}_$($platform.ToLower()).msix"
        Copy-Item $msix.FullName (Join-Path $out $name) -Force
        $packages += $name

        # ONNX Runtime's package carries static import libraries (onnxruntime*.lib, 21 MB) for C++ builds; nothing loads them. MSBuild kept putting them in the
        # layout however they were removed from its lists, so they come out of the finished package: unpack, delete, pack, sign again.
        $makeappx = Get-ChildItem (Join-Path $env:USERPROFILE '.nuget\packages\microsoft.windows.sdk.buildtools') -Recurse -Filter makeappx.exe |
            Where-Object { $_.FullName -match '\\x64\\' } | Sort-Object FullName | Select-Object -Last 1
        $msixPath = Join-Path $out $name
        $unpacked = Join-Path $win "build\package\.unpacked\$platform"
        if (Test-Path $unpacked) { Remove-Item $unpacked -Recurse -Force }
        Invoke-Native $makeappx.FullName @('unpack', '/p', $msixPath, '/d', $unpacked, '/l', '/o') | Out-Null
        $libs = Get-ChildItem $unpacked -Recurse -Filter *.lib
        if ($libs) {
            $libs | Remove-Item -Force
            Invoke-Native $makeappx.FullName @('pack', '/d', $unpacked, '/p', $msixPath, '/l', '/o') | Out-Null
            Invoke-Native (Join-Path $makeappx.DirectoryName 'signtool.exe') @('sign', '/fd', 'SHA256', '/f', $Pfx, '/p', $PfxPassword, $msixPath) | Out-Null
            Write-Host ("dropped {0} import libraries ({1:N0} MB) from {2}" -f $libs.Count, (($libs | Measure-Object Length -Sum).Sum / 1MB), $name)
        }
        Remove-Item $unpacked -Recurse -Force

        # What is in it: the size, the biggest files, and the native libraries the app's packages bring (onnxruntime.dll has to travel
        # in the package, or Windows' own, an older one, is loaded and ONNX Runtime's managed code refuses it).
        Add-Type -AssemblyName System.IO.Compression.FileSystem
        $zip = [IO.Compression.ZipFile]::OpenRead((Join-Path $out $name))
        try {
            $entries = $zip.Entries | Where-Object { $_.Name }
            Write-Host ('{0}: {1:N1} MB, {2} files; biggest:' -f $name, ((Get-Item (Join-Path $out $name)).Length / 1MB), $entries.Count)
            $entries | Sort-Object Length -Descending | Select-Object -First 6 | ForEach-Object { Write-Host ('  {0,8:N1} MB  {1}' -f ($_.Length / 1MB), $_.FullName) }
            $uses = (Get-ChildItem $win -Recurse -Filter *.csproj | Where-Object { $_.FullName -notmatch '\\(obj|bin|build)\\' } | ForEach-Object { Get-Content $_.FullName -Raw }) -join "`n"
            if ($uses -match 'Microsoft\.ML\.OnnxRuntime' -and -not ($entries | Where-Object { $_.Name -eq 'onnxruntime.dll' })) {
                throw "the app uses ONNX Runtime but $name has no onnxruntime.dll: speech would load Windows' own, an older one"
            }
        }
        finally { $zip.Dispose() }
    }

    # makeappx and signtool come with the build tools package the project restores.
    $tools = Get-ChildItem (Join-Path $env:USERPROFILE '.nuget\packages\microsoft.windows.sdk.buildtools') -Recurse -Filter makeappx.exe |
        Where-Object { $_.FullName -match '\\x64\\' } | Sort-Object FullName | Select-Object -Last 1
    $signtool = Join-Path $tools.DirectoryName 'signtool.exe'
    $bundle = "OpenGrind_$version.msixbundle"
    $staging = Join-Path $win 'build\package\.bundle'
    if (Test-Path $staging) { Remove-Item $staging -Recurse -Force }
    New-Item -ItemType Directory $staging | Out-Null
    $packages | ForEach-Object { Copy-Item (Join-Path $out $_) $staging }
    if ($packages.Count -gt 1) {
        Invoke-Native $tools.FullName @('bundle', '/d', $staging, '/p', (Join-Path $out $bundle), '/bv', "$version.0", '/o')
        Invoke-Native $signtool @('sign', '/fd', 'SHA256', '/f', $Pfx, '/p', $PfxPassword, (Join-Path $out $bundle))
        # Partner Center takes a .msixupload: a zip holding the bundle.
        $upload = Join-Path $out "OpenGrind_$version.msixupload"
        if (Test-Path $upload) { Remove-Item $upload }
        $zip = "$upload.zip"
        Compress-Archive -Path (Join-Path $out $bundle) -DestinationPath $zip -Force
        Move-Item $zip $upload -Force
    }

    # The App Installer file for a download: it lists where the package and the Visual C++ runtime come from, and asks Windows to look for a newer
    # one in the background. The package's own Name and Publisher are the ones in the manifest.
    $main = if ($packages.Count -gt 1) { $bundle } else { $packages[0] }
    $kind = if ($packages.Count -gt 1) { 'MainBundle' } else { 'MainPackage' }
    $architecture = if ($packages.Count -gt 1) { '' } else { " ProcessorArchitecture=`"$($Platforms[0].ToLower())`"" }
    $installer = @"
<?xml version="1.0" encoding="utf-8"?>
<AppInstaller xmlns="http://schemas.microsoft.com/appx/appinstaller/2018" Version="$version.0" Uri="$FeedUrl">
  <$kind Name="$identity" Publisher="$subject" Version="$version.0"$architecture Uri="$BaseUrl/$main" />
  <Dependencies>
    <Package Name="Microsoft.VCLibs.140.00.UWPDesktop" Publisher="CN=Microsoft Corporation, O=Microsoft Corporation, L=Redmond, S=Washington, C=US" Version="14.0.30035.0" ProcessorArchitecture="x64" Uri="https://aka.ms/Microsoft.VCLibs.x64.14.00.Desktop.appx" />
    <Package Name="Microsoft.VCLibs.140.00.UWPDesktop" Publisher="CN=Microsoft Corporation, O=Microsoft Corporation, L=Redmond, S=Washington, C=US" Version="14.0.30035.0" ProcessorArchitecture="arm64" Uri="https://aka.ms/Microsoft.VCLibs.arm64.14.00.Desktop.appx" />
  </Dependencies>
  <UpdateSettings>
    <OnLaunch HoursBetweenUpdateChecks="12" ShowPrompt="false" UpdateBlocksActivation="false" />
    <AutomaticBackgroundTask />
  </UpdateSettings>
</AppInstaller>
"@
    Set-Content (Join-Path $out 'OpenGrind.appinstaller') $installer -Encoding UTF8
    Write-Host "== done: $out"
    Get-ChildItem $out | ForEach-Object { '{0,12:N0}  {1}' -f $_.Length, $_.Name }
}
finally {
    if ((Get-Content $manifestPath -Raw) -ne $original) { Write-Text $manifestPath $original }
    if ((Get-Content $serverPath -Raw) -ne $originalServer) { Write-Text $serverPath $originalServer }
    if ($GoogleSecretFile -and (Test-Path $GoogleSecretFile)) { Remove-Item $GoogleSecretFile -Force }
}
