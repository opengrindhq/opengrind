using System.Text.Json;

namespace OpenGrind.Session;

/// The Google client the Windows app signs in with, read from `formats/server.json` (`googleDesktopClientId`, and
/// `googleDesktopClientSecret` if Google asks for one). The Mac signs in with its iOS-type client and never reads these.
///
/// Google's loopback redirect, the only way back to a packaged Windows app, works for Desktop-type clients and not for the iOS-type one (Google refuses
/// it; measured 30 Nov). So the id here is a second client in the same Google project, and until the maintainer makes it both keys say null and a packaged app
/// offers no Google button. The "secret" of a Desktop-type client is not confidential (Google says an installed app can't keep one) but the token address
/// asks for it, so it travels with the id. For a build that shouldn't carry it in the file, `OPENGRIND_GOOGLE_DESKTOP_CLIENT_SECRET` supplies it.
public sealed record GoogleDesktopClient(string ID, string? Secret)
{
    /// This build's Desktop client, or null while there is none. `OPENGRIND_GOOGLE_DESKTOP_CLIENT_ID` and `…_SECRET` replace the file's, for development.
    public static GoogleDesktopClient? Current => Choose(
        ServerFile.BundledData(), Environment.GetEnvironmentVariable("OPENGRIND_GOOGLE_DESKTOP_CLIENT_ID"), Environment.GetEnvironmentVariable("OPENGRIND_GOOGLE_DESKTOP_CLIENT_SECRET"));

    internal static GoogleDesktopClient? Choose(byte[]? serverJSON, string? environmentID, string? environmentSecret)
    {
        var id = Clean(environmentID) ?? Property(serverJSON, "googleDesktopClientId");
        if (id is null) return null;
        return new GoogleDesktopClient(id, Clean(environmentSecret) ?? Property(serverJSON, "googleDesktopClientSecret"));
    }

    private static string? Clean(string? value) => value?.Trim(' ', '\t') is { Length: > 0 } text ? text : null;

    private static string? Property(byte[]? data, string name)
    {
        if (data is null) return null;
        try
        {
            using var document = JsonDocument.Parse(data);
            return document.RootElement.ValueKind == JsonValueKind.Object && document.RootElement.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String
                ? Clean(value.GetString())
                : null;
        }
        catch (JsonException) { return null; }
    }
}
