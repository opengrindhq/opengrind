using System.Text.RegularExpressions;
using Microsoft.Win32;
using Microsoft.Windows.AppLifecycle;
using OpenGrind.Core;

namespace OpenGrind.App;

/// How a link reaches the app on Windows. The package declares the `opengrind` scheme and opengrind.dev's pages (`Package.appxmanifest`), so
/// Windows starts the app, or hands the running one (`SingleWindow`), an activation that carries the address. A build with no package (the VM's,
/// a developer's) has no manifest: it registers the scheme for this Windows user when it starts, pointing at itself, and the address then comes
/// as a command-line argument. The Mac's twin is its URL type and the app delegate's `application(_:open:)`.
public static partial class IncomingLink
{
    /// The address an activation carries, if it is one the app reads (`AppLink`).
    public static string? From(AppActivationArguments? activation)
    {
        try
        {
            return activation?.Data switch
            {
                Windows.ApplicationModel.Activation.IProtocolActivatedEventArgs protocol => Ours(protocol.Uri.OriginalString),
                Windows.ApplicationModel.Activation.ILaunchActivatedEventArgs launch => FromCommandLine(launch.Arguments),
                _ => null,
            };
        }
        catch (Exception e)
        {
            Log.Error($"Link activation: {e.Message}");
            return null;
        }
    }

    /// The first address in a command line that the app reads.
    public static string? FromCommandLine(string? line)
    {
        if (string.IsNullOrEmpty(line)) return null;
        foreach (Match match in Address().Matches(line))
        {
            if (Ours(match.Groups[1].Value) is { } address) return address;
        }
        return null;
    }

    /// The first argument that is an address the app reads.
    public static string? FromArguments(IEnumerable<string> arguments) => arguments.Select(Ours).FirstOrDefault(a => a is not null);

    private static string? Ours(string address) => AppLink.Parse(address) is not null ? address : null;

    [GeneratedRegex(@"""?((?:opengrind:|https?://)[^""\s]+)""?", RegexOptions.IgnoreCase)]
    private static partial Regex Address();

    /// A build with no package: makes `opengrind:` addresses start this program, for this Windows user only (`HKCU`), with this launch's data
    /// root, so a link opens the copy that is running. An installed release never comes here; its manifest declares the scheme.
    public static void RegisterForDevelopment(LaunchOptions options)
    {
        if (options.IsTour || !AppModel.IsDevelopmentBuild() || Environment.ProcessPath is not { } exe) return;
        try
        {
            using var key = Registry.CurrentUser.CreateSubKey($@"Software\Classes\{AppLink.Scheme}");
            key.SetValue("", "URL:OpenGrind");
            key.SetValue("URL Protocol", "");
            using var command = key.CreateSubKey(@"shell\open\command");
            var root = options.DataRootGiven ? $" \"--data-root={options.DataRoot}\"" : "";
            command.SetValue("", $"\"{exe}\"{root} \"%1\"");
        }
        catch (Exception e) { Log.Error($"Link scheme: {e.Message}"); }
    }
}
