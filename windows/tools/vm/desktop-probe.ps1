# Whether something changes the security of the Windows desktop every program shares, and whether Edge still starts after it.
# Run it on the VM's desktop, never over SSH (an SSH session has a window station of its own):
#
#   OG_LANE=desk windows/tools/vm/win.sh push windows shared formats
#   OG_LANE=desk windows/tools/vm/win.sh run-ui 'C:\Windows\System32\WindowsPowerShell\v1.0\powershell.exe' \
#       -NoProfile -ExecutionPolicy Bypass -File 'C:\og-desk\windows\tools\vm\desktop-probe.ps1' -Steps dump,edge
#   OG_LANE=desk windows/tools/vm/win.sh pull 'C:\og-desk\probe\probe.txt' probe.txt
#
# Steps, run in the order given, each writing to <Out>\probe.txt:
#   dump      the process window station's and desktop's names, flags and security (owner, DACL, label) as SDDL, one ACE a line
#   edge      starts Edge (not elevated) on a page with a fresh profile, waits, and says whether its browser and GPU processes lived
#             (-Headless: no window, and a picture of the page instead of a running browser)
#   grant100  what OpenGrind 1.0.0's code runner did at every launch: grants its AppContainer the window station and desktop, from a
#             process that isn't elevated, as the app runs
#   runner    the runner's sandboxed-run tests on this desktop (RunnerBehaviourTests): node, java, python and clang in the AppContainer
# A fresh session (win.sh stop, then start) is the baseline: the window station and desktop are made anew at each sign-in. One run
# that shows the fault and the fix: -Steps dump,runner,dump,edge,dump,grant100,dump,edge,runner,dump,edge
param(
    [string[]]$Steps = @('dump', 'edge'),
    [string]$Out = 'C:\og-desk\probe',
    [string]$Repo = 'C:\og-desk',
    [int]$EdgeSeconds = 25,
    # Edge with no window (--headless=new, a picture of the page): nothing shows on the desktop while another lane takes pictures.
    [switch]$Headless
)
$ErrorActionPreference = 'Stop'
$probe = $PSCommandPath
# powershell.exe -File passes "dump,edge" as one string.
$Steps = @($Steps | ForEach-Object { $_ -split ',' } | Where-Object { $_ })
New-Item -ItemType Directory -Force $Out | Out-Null
$report = Join-Path $Out 'probe.txt'

function Say([string]$text) {
    Add-Content -Path $report -Value $text
}

Add-Type -TypeDefinition @'
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

public static class OgDesk
{
    [DllImport("user32.dll", SetLastError = true)] static extern IntPtr GetProcessWindowStation();
    [DllImport("user32.dll", SetLastError = true)] static extern IntPtr GetThreadDesktop(uint id);
    [DllImport("kernel32.dll")] static extern uint GetCurrentThreadId();
    [DllImport("user32.dll", SetLastError = true)] static extern bool GetUserObjectInformationW(IntPtr h, int index, byte[] info, uint length, out uint needed);
    [DllImport("advapi32.dll", SetLastError = true)] static extern uint GetSecurityInfo(IntPtr h, int type, uint info, IntPtr owner, IntPtr group, out IntPtr dacl, IntPtr sacl, out IntPtr sd);
    [DllImport("advapi32.dll", SetLastError = true)] static extern uint SetSecurityInfo(IntPtr h, int type, uint info, IntPtr owner, IntPtr group, IntPtr dacl, IntPtr sacl);
    [DllImport("advapi32.dll", SetLastError = true)] static extern bool ConvertSecurityDescriptorToStringSecurityDescriptorW(IntPtr sd, uint revision, uint info, out IntPtr text, out uint length);
    [DllImport("advapi32.dll", SetLastError = true)] static extern bool ConvertSidToStringSidW(IntPtr sid, out IntPtr text);
    [DllImport("advapi32.dll", SetLastError = true)] static extern uint SetEntriesInAclW(uint count, ref EXPLICIT_ACCESS_W entries, IntPtr oldAcl, out IntPtr newAcl);
    [DllImport("userenv.dll", CharSet = CharSet.Unicode)] static extern int CreateAppContainerProfile(string name, string display, string description, IntPtr capabilities, uint count, out IntPtr sid);
    [DllImport("userenv.dll", CharSet = CharSet.Unicode)] static extern int DeriveAppContainerSidFromAppContainerName(string name, out IntPtr sid);
    [DllImport("kernel32.dll")] static extern IntPtr LocalFree(IntPtr h);

    [StructLayout(LayoutKind.Sequential)]
    struct TRUSTEE_W { public IntPtr pMultipleTrustee; public int MultipleTrusteeOperation; public int TrusteeForm; public int TrusteeType; public IntPtr ptstrName; }
    [StructLayout(LayoutKind.Sequential)]
    struct EXPLICIT_ACCESS_W { public uint grfAccessPermissions; public int grfAccessMode; public uint grfInheritance; public TRUSTEE_W Trustee; }

    const int SE_WINDOW_OBJECT = 7;
    const uint OWNER = 0x1, GROUP = 0x2, DACL = 0x4, LABEL = 0x10;
    const uint GENERIC_READ = 0x80000000, GENERIC_WRITE = 0x40000000, GENERIC_EXECUTE = 0x20000000;

    public static IntPtr Station() { return GetProcessWindowStation(); }
    public static IntPtr Desktop() { return GetThreadDesktop(GetCurrentThreadId()); }

    public static string Name(IntPtr h)
    {
        var buffer = new byte[1024];
        uint needed;
        if (!GetUserObjectInformationW(h, 2, buffer, (uint)buffer.Length, out needed)) return "(name: error " + Marshal.GetLastWin32Error() + ")";
        return Encoding.Unicode.GetString(buffer, 0, (int)needed).TrimEnd('\0');
    }

    public static string Flags(IntPtr h)
    {
        var buffer = new byte[12];
        uint needed;
        if (!GetUserObjectInformationW(h, 1, buffer, 12, out needed)) return "(flags: error " + Marshal.GetLastWin32Error() + ")";
        return "0x" + BitConverter.ToUInt32(buffer, 8).ToString("X");
    }

    /// The object's security as SDDL: owner, group, DACL and label when they can be read, else the DACL alone.
    public static string Sddl(IntPtr h)
    {
        IntPtr dacl, sd;
        uint info = OWNER | GROUP | DACL | LABEL;
        uint result = GetSecurityInfo(h, SE_WINDOW_OBJECT, info, IntPtr.Zero, IntPtr.Zero, out dacl, IntPtr.Zero, out sd);
        if (result != 0)
        {
            info = DACL;
            result = GetSecurityInfo(h, SE_WINDOW_OBJECT, info, IntPtr.Zero, IntPtr.Zero, out dacl, IntPtr.Zero, out sd);
            if (result != 0) return "(GetSecurityInfo error " + result + ")";
        }
        try
        {
            IntPtr text;
            uint length;
            if (!ConvertSecurityDescriptorToStringSecurityDescriptorW(sd, 1, info, out text, out length)) return "(SDDL error " + Marshal.GetLastWin32Error() + ")";
            try { return Marshal.PtrToStringUni(text); } finally { LocalFree(text); }
        }
        finally { LocalFree(sd); }
    }

    public static string ContainerSid(string name)
    {
        IntPtr sid;
        if (DeriveAppContainerSidFromAppContainerName(name, out sid) != 0) return "";
        IntPtr text;
        if (!ConvertSidToStringSidW(sid, out text)) return "";
        try { return Marshal.PtrToStringUni(text); } finally { LocalFree(text); }
    }

    /// OpenGrind 1.0.0's Sandbox.CreateContainer and GrantDesktop, call for call.
    public static string Grant100()
    {
        IntPtr sid;
        int made = CreateAppContainerProfile("OpenGrind.CodeRunner", "OpenGrind code runner",
            "Runs the code you write in OpenGrind, with no network and no writes outside its run folder.", IntPtr.Zero, 0, out sid);
        if (made != 0)
        {
            if (made != unchecked((int)0x800700B7)) return "CreateAppContainerProfile: 0x" + made.ToString("X8");
            if (DeriveAppContainerSidFromAppContainerName("OpenGrind.CodeRunner", out sid) != 0) return "DeriveAppContainerSidFromAppContainerName failed";
        }
        bool station = AddAce(Station(), sid, GENERIC_READ | GENERIC_EXECUTE);
        bool desktop = AddAce(Desktop(), sid, GENERIC_READ | GENERIC_EXECUTE | GENERIC_WRITE);
        return "window station granted: " + station + ", desktop granted: " + desktop;
    }

    static bool AddAce(IntPtr handle, IntPtr trustee, uint access)
    {
        if (handle == IntPtr.Zero) return false;
        IntPtr dacl, sd;
        if (GetSecurityInfo(handle, SE_WINDOW_OBJECT, DACL, IntPtr.Zero, IntPtr.Zero, out dacl, IntPtr.Zero, out sd) != 0) return false;
        try
        {
            var entry = new EXPLICIT_ACCESS_W
            {
                grfAccessPermissions = access,
                grfAccessMode = 1,
                grfInheritance = 0,
                Trustee = new TRUSTEE_W { TrusteeForm = 0, TrusteeType = 5, ptstrName = trustee },
            };
            IntPtr updated;
            if (SetEntriesInAclW(1, ref entry, dacl, out updated) != 0) return false;
            try { return SetSecurityInfo(handle, SE_WINDOW_OBJECT, DACL, IntPtr.Zero, IntPtr.Zero, updated, IntPtr.Zero) == 0; }
            finally { LocalFree(updated); }
        }
        finally { LocalFree(sd); }
    }
}
'@

function Dump-Desktop {
    $container = [OgDesk]::ContainerSid('OpenGrind.CodeRunner')
    foreach ($object in @(@{ Kind = 'window station'; Handle = [OgDesk]::Station() }, @{ Kind = 'desktop'; Handle = [OgDesk]::Desktop() })) {
        $sddl = [OgDesk]::Sddl($object.Handle)
        Say ("{0} {1} (flags {2}), OpenGrind's container {3}:" -f $object.Kind, [OgDesk]::Name($object.Handle), [OgDesk]::Flags($object.Handle),
            $(if ($container -and $sddl.Contains($container)) { 'granted' } else { 'not in it' }))
        Say "  $sddl"
        foreach ($ace in [regex]::Matches($sddl, '\([^)]*\)')) { Say "    $($ace.Value)" }
    }
    if ($container) { Say "  (OpenGrind's container is $container)" }
}

function Find-Edge {
    foreach ($path in @("${env:ProgramFiles(x86)}\Microsoft\Edge\Application\msedge.exe", "$env:ProgramFiles\Microsoft\Edge\Application\msedge.exe")) {
        if (Test-Path $path) { return $path }
    }
    throw 'Edge is not installed'
}

# Edge as the person starts it: not elevated, in this session, through a scheduled task of the signed-in user.
function Test-Edge([string]$label) {
    $edge = Find-Edge
    $userData = Join-Path $Out "edge-$label"
    if (Test-Path $userData) { Remove-Item -Recurse -Force $userData }
    New-Item -ItemType Directory -Force $userData | Out-Null
    $page = Join-Path $Out 'page.html'
    Set-Content -Path $page -Value '<!doctype html><title>og probe</title><h1>og probe</h1><canvas id=c width=300 height=150></canvas><script>c.getContext("2d").fillRect(10,10,100,100)</script>'
    $shot = Join-Path $Out "shot-$label.png"
    $url = "file:///$($page -replace '\\', '/')"
    $arguments = "--user-data-dir=`"$userData`" --no-first-run --no-default-browser-check --disable-sync --enable-logging --v=0"
    $extra = if ($Headless) { " --headless=new --window-size=800,600 --screenshot=`"$shot`" `"$url`"" } else { " --new-window `"$url`"" }
    $arguments += $extra
    $task = 'og-probe-edge'
    $action = New-ScheduledTaskAction -Execute $edge -Argument $arguments
    $principal = New-ScheduledTaskPrincipal -UserId $env:USERNAME -LogonType Interactive -RunLevel Limited
    Register-ScheduledTask -TaskName $task -Action $action -Principal $principal -Force | Out-Null
    Start-ScheduledTask -TaskName $task
    $seen = @{}
    $watch = [Diagnostics.Stopwatch]::StartNew()
    while ($watch.Elapsed.TotalSeconds -lt $EdgeSeconds) {
        foreach ($p in Get-CimInstance Win32_Process -Filter "Name='msedge.exe'") {
            if ($p.CommandLine -and $p.CommandLine.Contains($userData)) {
                $type = if ($p.CommandLine -match '--type=([\w-]+)') { $Matches[1] } else { 'browser' }
                $seen["$type $($p.ProcessId)"] = $true
            }
        }
        Start-Sleep -Milliseconds 250
    }
    $alive = @(Get-CimInstance Win32_Process -Filter "Name='msedge.exe'" | Where-Object { $_.CommandLine -and $_.CommandLine.Contains($userData) })
    $browser = @($alive | Where-Object { $_.CommandLine -notmatch '--type=' }).Count
    $gpuNow = @($alive | Where-Object { $_.CommandLine -match '--type=gpu-process' }).Count
    $gpuStarted = @($seen.Keys | Where-Object { $_ -like 'gpu-process *' }).Count
    $log = Join-Path $userData 'chrome_debug.log'
    $gpuExits = 0
    $lines = @()
    if (Test-Path $log) {
        $lines = @(Get-Content $log | Where-Object { $_ -match 'GPU process|gpu_process|exit_code|isn''t usable|Sandbox|sandbox' })
        $gpuExits = @($lines | Where-Object { $_ -match 'GPU process exited unexpectedly|GPU process crashed|isn''t usable' }).Count
    }
    # A headless Edge ends once it has its picture; a windowed one keeps running.
    $lived = if ($Headless) { Test-Path $shot } else { $browser -gt 0 }
    $verdict = if ($lived -and $gpuExits -eq 0 -and $gpuStarted -le 1) { 'works' } else { 'BROKEN' }
    Say ("edge ({0}{1}): {2}. After {3} s: browser running {4}, page picture {5}, GPU processes started {6}, running {7}, GPU exits in the log {8}." -f
        $label, $(if ($Headless) { ', headless' } else { '' }), $verdict, $EdgeSeconds, $browser, $(if (Test-Path $shot) { 'made' } else { 'none' }),
        $gpuStarted, $gpuNow, $gpuExits)
    foreach ($line in ($lines | Select-Object -First 15)) { Say "    $line" }
    $alive | ForEach-Object { Stop-Process -Id $_.ProcessId -Force -ErrorAction SilentlyContinue }
    Unregister-ScheduledTask -TaskName $task -Confirm:$false -ErrorAction SilentlyContinue
    Start-Sleep -Seconds 2
}

# A step as the person runs the app: not elevated, in this session, through a scheduled task of the signed-in user. Its lines land in
# the same report.
function Invoke-AsPerson([string]$step) {
    $task = 'og-probe-person'
    $powershell = Join-Path $env:SystemRoot 'System32\WindowsPowerShell\v1.0\powershell.exe'
    $arguments = "-NoProfile -ExecutionPolicy Bypass -File `"$probe`" -Steps $step -Out `"$Out`" -Repo `"$Repo`""
    $action = New-ScheduledTaskAction -Execute $powershell -Argument $arguments
    $principal = New-ScheduledTaskPrincipal -UserId $env:USERNAME -LogonType Interactive -RunLevel Limited
    Register-ScheduledTask -TaskName $task -Action $action -Principal $principal -Force | Out-Null
    Start-ScheduledTask -TaskName $task
    # 267011: not run yet; 267009: running.
    $deadline = (Get-Date).AddSeconds(120)
    do {
        Start-Sleep -Milliseconds 500
        $result = (Get-ScheduledTaskInfo -TaskName $task).LastTaskResult
    } while (($result -eq 267011 -or $result -eq 267009) -and (Get-Date) -lt $deadline)
    Unregister-ScheduledTask -TaskName $task -Confirm:$false -ErrorAction SilentlyContinue
    Say ("{0}, not elevated: task result {1}" -f $step, $result)
}

function Run-RunnerTests {
    $log = Join-Path $Out 'runner-tests.txt'
    Push-Location (Join-Path $Repo 'windows')
    try {
        # Through cmd: Windows PowerShell turns a native program's stderr into errors, which 'Stop' would end the probe on.
        cmd /c "dotnet test --project OpenGrind.Runner.Tests\OpenGrind.Runner.Tests.csproj --filter-class *RunnerBehaviourTests > `"$log`" 2>&1"
        $code = $LASTEXITCODE
    }
    finally { Pop-Location }
    Say ("runner tests on this desktop: exit code {0}; last lines:" -f $code)
    Get-Content $log -Tail 12 | ForEach-Object { Say "    $_" }
}

Say ("--- {0} as {1}, steps {2}" -f (Get-Date -Format s), [Security.Principal.WindowsIdentity]::GetCurrent().Name, ($Steps -join ','))
$edgeRuns = 0
foreach ($step in $Steps) {
    try {
        switch ($step) {
            'dump' { Dump-Desktop }
            'edge' { $edgeRuns += 1; Test-Edge ('{0}-{1}' -f (Get-Date -Format HHmmss), $edgeRuns) }
            'grant100' { Invoke-AsPerson 'grant100-here' }
            'grant100-here' { Say ("grant100: " + [OgDesk]::Grant100()) }
            'runner' { Run-RunnerTests }
            default { Say "unknown step $step" }
        }
    }
    catch { Say "$step failed: $_" }
}
Say '--- done'
