# Start-Packaged <aumid> [arguments]: starts a packaged app the way the Start menu does, with launch arguments, and returns the process id.
# (Start-Process on shell:AppsFolder\<aumid> can't pass arguments to a packaged app; the activation manager can, and says which process it started.)
# Dot-sourced by package-test.ps1 and startup-bench.ps1; it only defines things.
if (-not ('Og.Launch' -as [type])) {
    Add-Type -TypeDefinition @"
using System;
using System.Runtime.InteropServices;
namespace Og {
  [ComImport, Guid("2e941141-7f97-4756-ba1d-9decde894a3d"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
  public interface IApplicationActivationManager {
    int ActivateApplication([In] string appUserModelId, [In] string arguments, [In] int options, [Out] out uint processId);
    int ActivateForFile([In] string appUserModelId, [In] IntPtr items, [In] string verb, [Out] out uint processId);
    int ActivateForProtocol([In] string appUserModelId, [In] IntPtr items, [Out] out uint processId);
  }
  [ComImport, Guid("45BA127D-10A8-46EA-8AB7-56EA9078943C")] public class ApplicationActivationManager { }
  public static class Launch {
    public static uint Run(string aumid, string args) {
      var manager = (IApplicationActivationManager)new ApplicationActivationManager();
      uint pid; int hr = manager.ActivateApplication(aumid, args, 0, out pid);
      if (hr != 0) throw new COMException("ActivateApplication failed", hr);
      return pid;
    }
  }
}
"@
}
function Start-Packaged([string]$Aumid, [string]$Arguments = '') { [int][Og.Launch]::Run($Aumid, $Arguments) }
