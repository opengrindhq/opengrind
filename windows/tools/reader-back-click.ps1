# Starts the shared-tour file given, holding each stop, and in each hold clicks the solution reader's Back (the top row's leftmost Back) with real mouse input, found through UI Automation. Writes back-clicks.txt beside the pictures.
param([string]$exe, [string]$tour, [string]$shots)
Add-Type -AssemblyName UIAutomationClient, UIAutomationTypes
Add-Type @"
using System; using System.Runtime.InteropServices;
public static class Mouse {
  [DllImport("user32.dll")] public static extern bool SetCursorPos(int x, int y);
  [DllImport("user32.dll")] public static extern void mouse_event(uint f, uint x, uint y, uint d, UIntPtr e);
  public static void Click(int x, int y) { SetCursorPos(x, y); System.Threading.Thread.Sleep(80); mouse_event(2,0,0,0,UIntPtr.Zero); System.Threading.Thread.Sleep(90); mouse_event(4,0,0,0,UIntPtr.Zero); }
}
"@
$log = Join-Path $shots 'back-clicks.txt'
New-Item -ItemType Directory -Force $shots | Out-Null
$env:OG_TOUR_HOLD = '8'
$p = Start-Process -FilePath $exe -ArgumentList "--tour=$tour --snapshots=$shots" -PassThru -WorkingDirectory (Split-Path $exe)
$root = [Windows.Automation.AutomationElement]::RootElement
$lastTime = [datetime]::MinValue
$lastRow = ''
while (-not $p.HasExited) {
  Start-Sleep -Milliseconds 700
  try {
    $win = $root.FindFirst([Windows.Automation.TreeScope]::Children, (New-Object Windows.Automation.PropertyCondition([Windows.Automation.AutomationElement]::ProcessIdProperty, $p.Id)))
    if (-not $win) { continue }
    $wr = $win.Current.BoundingRectangle
    $buttons = $win.FindAll([Windows.Automation.TreeScope]::Descendants, (New-Object Windows.Automation.PropertyCondition([Windows.Automation.AutomationElement]::ControlTypeProperty, [Windows.Automation.ControlType]::Button)))
    $pick = $null
    $row = @($buttons | Where-Object { ($_.Current.BoundingRectangle.Top - $wr.Top) -lt 70 -and -not $_.Current.IsOffscreen } | ForEach-Object { "'$($_.Current.Name)'@$([int]($_.Current.BoundingRectangle.Left - $wr.Left))" }) -join ' '
    if ($row -ne $lastRow) { Add-Content $log "row: $row"; $lastRow = $row }
    foreach ($b in $buttons) {
      $n = $b.Current.Name; $r = $b.Current.BoundingRectangle
      if ($n.StartsWith('Back') -and -not $b.Current.IsOffscreen -and ($r.Top - $wr.Top) -lt 70 -and ($r.Left - $wr.Left) -lt 40) { $pick = $b }
    }
    if (-not $pick -or ($pick.Current.BoundingRectangle.Left - $wr.Left) -gt 40 -or ((Get-Date) - $lastTime).TotalSeconds -lt 4) { continue }
    $n = $pick.Current.Name; $r = $pick.Current.BoundingRectangle
    Start-Sleep -Milliseconds 1500
    [Mouse]::Click([int]($r.Left + $r.Width / 2), [int]($r.Top + $r.Height / 2))
    Add-Content $log "$(Get-Date -Format HH:mm:ss) clicked '$n' at $([int]($r.Left + $r.Width / 2 - $wr.Left)),$([int]($r.Top + $r.Height / 2 - $wr.Top)) in the window"
    Start-Sleep -Milliseconds 1200
    $names = @($win.FindAll([Windows.Automation.TreeScope]::Descendants, (New-Object Windows.Automation.PropertyCondition([Windows.Automation.AutomationElement]::ControlTypeProperty, [Windows.Automation.ControlType]::Button))) | ForEach-Object { $_.Current.Name })
    Add-Content $log "  after: '$n' $(if ($names -contains $n) { 'STILL THERE' } else { 'gone' })"
    $lastTime = Get-Date
  } catch { Add-Content $log "error: $_" }
}
Add-Content $log "exit $($p.ExitCode)"
