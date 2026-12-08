<#
Measures how long OpenGrind takes to get to its first picture: the time from the process being created to the window's first frame,
and to the first screen with the catalog open (OpenGrind.App/Platform/StartupTimer.cs writes both). The first launch builds the catalog from the bundled
shards on an empty data folder, so it is slower than every launch after it; both are reported. Run it in the desktop session (win.sh run-ui): a
window has to come up. The result is a text file, named by -Out.

  startup-bench.ps1 -Exe C:\path\OpenGrind.exe -Out result.txt                 an unpackaged build
  startup-bench.ps1 -Aumid OpenGrind_mbnahh0kt0d8y!App -Out result.txt         an installed package
  -Runs N                                                                       launches after the first, default 6
#>
param(
    [string]$Exe = '',
    [string]$Aumid = '',
    [int]$Runs = 6,
    [Parameter(Mandatory)][string]$Out,
    [string]$Label = ''
)
$ErrorActionPreference = 'Stop'
if (-not $Exe -and -not $Aumid) { throw 'give -Exe or -Aumid' }
. (Join-Path $PSScriptRoot 'activate.ps1')
$data = Join-Path $env:TEMP ('og-bench-' + [guid]::NewGuid().ToString('N'))
$file = Join-Path $env:TEMP 'og-bench-marks.txt'
$rows = @()
try {
    for ($i = 0; $i -le $Runs; $i++) {
        Remove-Item $file -ErrorAction SilentlyContinue
        $arguments = "--data-root=$data --startup-bench=$file"
        $clock = [Diagnostics.Stopwatch]::StartNew()
        if ($Aumid) { $process = Get-Process -Id (Start-Packaged $Aumid $arguments) }
        else { $process = Start-Process $Exe -ArgumentList $arguments -PassThru }
        if (-not $process.WaitForExit(120000)) { $process.Kill(); throw "run $i did not finish in 120 s" }
        if (-not (Test-Path $file)) { throw "run $i ended (exit code $($process.ExitCode)) without writing its marks" }
        $marks = @{}
        (Get-Content $file -Raw).Trim().Split(' ') | ForEach-Object { $k, $v = $_.Split('='); $marks[$k] = [double]$v }
        $rows += [pscustomobject]@{ Run = $i; App = $marks['app']; Window = $marks['window']; Frame = $marks['frame']; Screen = $marks['screen']; Wall = [int]$clock.ElapsedMilliseconds }
        Start-Sleep -Seconds 1
    }
}
finally {
    Remove-Item $data -Recurse -Force -ErrorAction SilentlyContinue
}
function Median($values) { $s = @($values | Sort-Object); $n = $s.Count; if ($n % 2) { $s[($n - 1) / 2] } else { ($s[$n / 2 - 1] + $s[$n / 2]) / 2 } }
$later = @($rows | Where-Object { $_.Run -gt 0 })
$text = @()
$text += "startup, ms since the process was created. $Label"
$text += ($rows | Format-Table -AutoSize | Out-String).TrimEnd()
$text += ('first launch (empty data folder): window {0:N0}, first frame {1:N0}, first screen {2:N0}' -f $rows[0].Window, $rows[0].Frame, $rows[0].Screen)
$text += ('later launches, median of {0}: app {1:N0}, window {2:N0}, first frame {3:N0}, first screen {4:N0}' -f $later.Count, (Median $later.App), (Median $later.Window), (Median $later.Frame), (Median $later.Screen))
$text | Set-Content $Out
