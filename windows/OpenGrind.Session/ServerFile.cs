using System.Diagnostics;
using System.Text.Json;
using OpenGrind.Data;

namespace OpenGrind.Session;

/// The app's copy of `formats/server.json`: the files host, the fallback, the keys the app trusts. If the copy can't be read the
/// app opens offline and says so in the log. The copy is an embedded resource read from `formats/` itself
/// (OpenGrind.Session.csproj), where the Mac's is a bundled copy that `jobs/verify/formats.py` keeps equal.
public static class ServerFile
{
    public static byte[]? BundledData()
    {
        using var stream = typeof(ServerFile).Assembly.GetManifestResourceStream("formats/server.json");
        if (stream is null) return null;
        using var memory = new MemoryStream();
        stream.CopyTo(memory);
        return memory.ToArray();
    }

    /// An address that can't resolve: with no usable setting the app still opens, offline.
    internal static readonly Uri UnreachableBaseURL = new("https://server-setting-missing.invalid");

    /// `https://<host>`: where the files are served from, and where an app with no pointer yet looks.
    public static readonly Uri DefaultBaseURL = BaseURLFromServerJSON(BundledData());

    internal static Uri BaseURLFromServerJSON(byte[]? data)
    {
        if (data is not null && Property(data, "host") is { Length: > 0 } host && Uri.TryCreate("https://" + host, UriKind.Absolute, out var url)) return url;
        Trace.TraceError("server.json is missing or unreadable: starting offline");
        return UnreachableBaseURL;
    }

    /// The public client id of the Google sign-in (`googleClientId` in server.json), or null while there is none: the file may say null,
    /// leave it out, or the copy may be an older one. With none, the app offers no Google button anywhere.
    public static string? GoogleClientID => GoogleClientIDFromServerJSON(BundledData());

    internal static string? GoogleClientIDFromServerJSON(byte[]? data)
    {
        var id = data is null ? null : Property(data, "googleClientId")?.Trim(' ', '\t');
        return id is { Length: > 0 } ? id : null;
    }

    /// What the sync client trusts, or null when the copy is missing (the app then runs on the bundled data and never syncs).
    public static ServerConfig? Config() => BundledData() is { } data ? ServerConfig.Decode(data) : null;

    /// A string property of the file's top object, or null when the file isn't JSON, has no such key or holds another kind of value
    /// there (as the Swift's one-property `Decodable` reads it).
    private static string? Property(byte[] data, string name)
    {
        try
        {
            using var document = JsonDocument.Parse(data);
            return document.RootElement.ValueKind == JsonValueKind.Object && document.RootElement.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String
                ? value.GetString()
                : null;
        }
        catch (JsonException) { return null; }
    }
}
