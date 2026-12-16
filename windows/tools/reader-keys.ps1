# Starts the shared-tour file given, holding each stop, and in each hold presses the solution reader's keys with real keyboard input: ↓ with
# no click first (does the page scroll?), → (does the step move by one?), then a click in the page, ↓ again and Esc (does the reader close?).
# Writes reader-keys.txt beside the pictures.
param([string]$exe, [string]$tour, [string]$shots)
Add-Type -AssemblyName UIAutomationClient, UIAutomationTypes, System.Drawing
Add-Type @"
using System; using System.Runtime.InteropServices;
public static class Input {
  [DllImport("user32.dll")] public static extern bool SetCursorPos(int x, int y);
  [DllImport("user32.dll")] public static extern void mouse_event(uint f, uint x, uint y, uint d, UIntPtr e);
  [DllImport("user32.dll")] public static extern void keybd_event(byte vk, byte scan, uint flags, UIntPtr extra);
  public static void Click(int x, int y) { SetCursorPos(x, y); System.Threading.Thread.Sleep(80); mouse_event(2,0,0,0,UIntPtr.Zero); System.Threading.Thread.Sleep(90); mouse_event(4,0,0,0,UIntPtr.Zero); }
  public static void Key(byte vk) { uint ext = vk == 0x1B ? 0u : 1u; keybd_event(vk, 0, ext, UIntPtr.Zero); System.Threading.Thread.Sleep(40); keybd_event(vk, 0, ext | 2u, UIntPtr.Zero); System.Threading.Thread.Sleep(90); }
}
"@
$log = Join-Path $shots 'reader-keys.txt'
New-Item -ItemType Directory -Force $shots | Out-Null
$env:OG_TOUR_HOLD = '30'
$p = Start-Process -FilePath $exe -ArgumentList "--tour=$tour --snapshots=$shots" -PassThru -WorkingDirectory (Split-Path $exe)
$root = [Windows.Automation.AutomationElement]::RootElement
$button = New-Object Windows.Automation.PropertyCondition([Windows.Automation.AutomationElement]::ControlTypeProperty, [Windows.Automation.ControlType]::Button)

function Picture($r) {
  $bmp = New-Object System.Drawing.Bitmap ([int]$r.Width), ([int]$r.Height)
  $g = [System.Drawing.Graphics]::FromImage($bmp)
  $g.CopyFromScreen([int]$r.Left, [int]$r.Top, 0, 0, $bmp.Size)
  $ms = New-Object System.IO.MemoryStream
  $bmp.Save($ms, [System.Drawing.Imaging.ImageFormat]::Bmp)
  $g.Dispose(); $bmp.Dispose()
  [BitConverter]::ToString([Security.Cryptography.MD5]::Create().ComputeHash($ms.ToArray()))
}
function Back($win, $wr) {
  foreach ($b in $win.FindAll([Windows.Automation.TreeScope]::Descendants, $button)) {
    $r = $b.Current.BoundingRectangle
    if ($b.Current.Name.StartsWith('Back') -and -not $b.Current.IsOffscreen -and ($r.Top - $wr.Top) -lt 70 -and ($r.Left - $wr.Left) -lt 40) { return $b }
  }
  $null
}
function Selected($win) {
  @($win.FindAll([Windows.Automation.TreeScope]::Descendants, $button) | Where-Object { $_.Current.ItemStatus -eq 'Selected' } | ForEach-Object { $_.Current.Name }) -join ' | '
}

while (-not $p.HasExited) {
  Start-Sleep -Milliseconds 700
  try {
    $win = $root.FindFirst([Windows.Automation.TreeScope]::Children, (New-Object Windows.Automation.PropertyCondition([Windows.Automation.AutomationElement]::ProcessIdProperty, $p.Id)))
    if (-not $win) { continue }
    $wr = $win.Current.BoundingRectangle
    $back = Back $win $wr
    if (-not $back) { continue }
    $name = $back.Current.Name
    Start-Sleep -Milliseconds 2500
    # The page: right of the 264 px rail, under the top row, above the foot.
    $page = [pscustomobject]@{ Left = $wr.Left + 300; Top = $wr.Top + 120; Width = $wr.Width - 340; Height = $wr.Height - 220 }
    Add-Content $log "$(Get-Date -Format HH:mm:ss) reader open ('$name'), step: $(Selected $win)"
    $a = Picture $page
    1..8 | ForEach-Object { [Input]::Key(0x28) }
    Start-Sleep -Milliseconds 700
    $b = Picture $page
    Add-Content $log "  down x8, no click: $(if ($a -ne $b) { 'SCROLLED' } else { 'did not scroll' })"
    [Input]::Key(0x27)
    Start-Sleep -Milliseconds 1800
    Add-Content $log "  right x1: step now $(Selected $win)"
    $c = Picture $page
    1..8 | ForEach-Object { [Input]::Key(0x28) }
    Start-Sleep -Milliseconds 700
    $d = Picture $page
    # A coding question's hints fit the window, so there is nothing to scroll: the system design stop is the one that shows this.
    Add-Content $log "  down x8 on the new step, no click: $(if ($c -ne $d) { 'SCROLLED' } else { 'did not scroll' })"
    [Input]::Key(0x25)
    Start-Sleep -Milliseconds 1800
    $step = Selected $win
    Add-Content $log "  left x1: step now $step"
    [Input]::Click([int]($page.Left + $page.Width / 2), [int]($page.Top + 60))
    Start-Sleep -Milliseconds 500
    [Input]::Key(0x1B)
    Start-Sleep -Milliseconds 1500
    # By the reader's own list of steps: the Back found may be the one of the room under it.
    Add-Content $log "  click in page, then Esc: reader $(if (-not $step) { 'NOT OPEN before Esc' } elseif ((Selected $win) -eq $step) { 'STILL OPEN' } else { 'closed' })"
    # One check a stop: the room under the reader has a Back of its own. The stop's picture says its hold is over.
    $pictures = @(Get-ChildItem $shots -Filter *.png).Count
    while (-not $p.HasExited -and @(Get-ChildItem $shots -Filter *.png).Count -eq $pictures) { Start-Sleep -Milliseconds 300 }
  } catch { Add-Content $log "error: $_" }
}
Add-Content $log "exit $($p.ExitCode)"
