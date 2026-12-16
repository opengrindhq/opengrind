#!/bin/bash
# Type-checks the Windows app's C# on a Mac, without the VM: the app compiled with the XAML compiler left out (which runs on Windows only).
# What it can't see: the XAML pages' generated parts, so every `InitializeComponent` and every named XAML element in a `.xaml.cs` file
# is reported as missing. Those errors are expected and are filtered out; every other error is real and would fail the VM's build too.
#
#   windows/tools/typecheck-app.sh [file-prefix ...]     e.g. Report/ Support/ModelFailureViews.cs
#
# With prefixes, only errors in files under `windows/OpenGrind.App/<prefix>` are shown.
set -euo pipefail
HERE="$(cd "$(dirname "$0")" && pwd)"
APP="$(cd "$HERE/../OpenGrind.App" && pwd)"
WIN="$(cd "$HERE/.." && pwd)"
export DOTNET_ROOT="${DOTNET_ROOT:-$HOME/.dotnet}" PATH="$HOME/.dotnet:$PATH" DOTNET_CLI_TELEMETRY_OPTOUT=1
WORK="$(mktemp -d)"
trap 'rm -rf "$WORK"' EXIT
cat > "$WORK/Check.csproj" <<EOF
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>WinExe</OutputType>
    <TargetFramework>net10.0-windows10.0.19041.0</TargetFramework>
    <TargetPlatformMinVersion>10.0.17763.0</TargetPlatformMinVersion>
    <RootNamespace>OpenGrind.App</RootNamespace>
    <AssemblyName>OpenGrindTypeCheck</AssemblyName>
    <Platforms>ARM64</Platforms>
    <Platform>ARM64</Platform>
    <RuntimeIdentifier>win-arm64</RuntimeIdentifier>
    <UseWinUI>true</UseWinUI>
    <WindowsPackageType>None</WindowsPackageType>
    <WindowsAppSDKSelfContained>false</WindowsAppSDKSelfContained>
    <EnableWindowsTargeting>true</EnableWindowsTargeting>
    <EnableDefaultCompileItems>false</EnableDefaultCompileItems>
    <EnableDefaultPageItems>false</EnableDefaultPageItems>
    <EnableDefaultApplicationDefinition>false</EnableDefaultApplicationDefinition>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
    <!-- The same errors the VM build makes of warnings (windows/Directory.Build.props), so a nullable mismatch shows here and not after a push. -->
    <WarningsAsErrors>nullable;CS4014;CS8509;CS8524;CS8907</WarningsAsErrors>
    <AllowUnsafeBlocks>true</AllowUnsafeBlocks>
  </PropertyGroup>
  <ItemGroup>
    <PackageReference Include="Microsoft.WindowsAppSDK" Version="2.7.0" />
    <PackageReference Include="Microsoft.Windows.SDK.BuildTools" Version="10.0.28000.2957" />
    <PackageReference Include="Markdig" Version="0.41.3" />
    <PackageReference Include="TerraFX.Interop.Windows" Version="10.0.26100.6" />
  </ItemGroup>
  <ItemGroup>
    <ProjectReference Include="$WIN/OpenGrind.Data/OpenGrind.Data.csproj" />
    <ProjectReference Include="$WIN/OpenGrind.Dossier/OpenGrind.Dossier.csproj" />
    <ProjectReference Include="$WIN/OpenGrind.Session/OpenGrind.Session.csproj" />
    <ProjectReference Include="$WIN/OpenGrind.Speech/OpenGrind.Speech.csproj" />
    <Compile Include="$APP/**/*.cs" Exclude="$APP/obj/**;$APP/bin/**" />
  </ItemGroup>
</Project>
EOF
OUT="$WORK/out.txt"
(cd "$WORK" && dotnet build Check.csproj -p:WindowsAppSdkUndockedRegFreeWinRTInitialize=false 2>&1) | grep -E "error " | sort -u > "$OUT" || true
# The XAML compiler's part: names it would have made, and the entry point the generated App.g.cs would have.
grep -v -E "InitializeComponent|CS5001|\.xaml\.cs\(" "$OUT" | sed "s|$APP/||; s| \[[^]]*Check.csproj\]||" > "$WORK/real.txt" || true
TOTAL="$(wc -l < "$WORK/real.txt" | tr -d ' ')"
if [ "$#" -gt 0 ]; then
  : > "$WORK/shown.txt"
  for prefix in "$@"; do grep "^$prefix" "$WORK/real.txt" >> "$WORK/shown.txt" || true; done
  mv "$WORK/shown.txt" "$WORK/real.txt"
fi
cat "$WORK/real.txt"
COUNT="$(wc -l < "$WORK/real.txt" | tr -d ' ')"
echo "$COUNT error(s) outside the XAML pages' generated parts."
# The compiler binds method bodies only once every declaration is right, so a clean run is only meant when no error is listed at all.
if [ "$TOTAL" -gt 0 ]; then echo "$TOTAL error(s) in all. Fix those first: errors inside method bodies show up only after the declaration errors are gone, so a clean run needs none."; fi
