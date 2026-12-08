using Windows.ApplicationModel;
using Windows.Management.Deployment;
using Windows.System;

namespace OpenGrind.App;

/// The Windows half of the updater: what the package is, and the two ways an update is asked for. No restricted capability is needed for
/// either: the Store's page of updates is an address, and `RequestAddPackageByAppInstallerFileAsync` is the call that asks Windows to update the package
/// that is running, with Windows' own prompt in front of it.
public static class PackageUpdates
{
    /// What this program was installed from, or null when it has no package identity (a build that runs from where it was built).
    public static PackageFacts? Facts()
    {
        try { return new PackageFacts(Package.Current.SignatureKind == PackageSignatureKind.Store); }
        catch { return null; }
    }

    /// The Microsoft Store's page of downloads and updates.
    public static async Task OpenStoreUpdates()
    {
        try
        {
            if (!await Launcher.LaunchUriAsync(new Uri("ms-windows-store://downloadsandupdates"))) Log.Error("updater: the Microsoft Store didn't open");
        }
        catch (Exception e) { Log.Error($"updater: the Microsoft Store didn't open: {e.Message}"); }
    }

    /// Asks Windows to update this package from the App Installer file at `address`. Windows asks the person first and closes the app to swap it (the person
    /// pressed Update; a check that nobody asked for never gets here). If Windows can't do it, the file opens in the browser, where App Installer takes over.
    public static async Task Install(Uri address)
    {
        try
        {
            var result = await new PackageManager().RequestAddPackageByAppInstallerFileAsync(address, AddPackageByAppInstallerOptions.ForceTargetAppShutdown, null);
            if (result.ExtendedErrorCode is { } error && error.HResult != 0)
            {
                Log.Error($"updater: Windows couldn't update the package ({result.ErrorText.Trim()}, 0x{error.HResult:X8})");
                await Launcher.LaunchUriAsync(address);
            }
        }
        catch (Exception e)
        {
            Log.Error($"updater: updating through Windows failed: {e.Message}");
            try { await Launcher.LaunchUriAsync(address); } catch { }
        }
    }
}
