using System.Reflection;

namespace OpenGrind.Data;

/// The version this app tells the servers, and the one it shows. The Workers accept only `<platform>/X.Y.Z`, so a build whose version
/// is anything else (an untagged build's commit hash, an empty or missing value) says `0.1.0` rather than being refused.
public static class ClientVersion
{
    /// What an untagged build, or one with no version, says it is.
    public const string Fallback = "0.1.0";

    /// `raw` as it is when it is three whole numbers with dots between; otherwise `Fallback`.
    public static string Clean(string? raw)
    {
        if (raw is null) return Fallback;
        var parts = raw.Split('.');
        var valid = parts.Length == 3 && parts.All(p => p.Length > 0 && p.Length <= 9 && p.All(char.IsAsciiDigit));
        return valid ? raw : Fallback;
    }

    /// This app's version, from the entry assembly's informational version (the package version on Windows).
    public static string Current
    {
        get
        {
            var version = Assembly.GetEntryAssembly()?.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion;
            return Clean(version?.Split('+')[0]);
        }
    }

    /// The platform slug sent in `OpenGrind-Client` (`linux` on Linux, `windows` on Windows).
    public static string Platform => OperatingSystem.IsLinux() ? "linux" : "windows";

    /// The value of the `OpenGrind-Client` header.
    public static string Header => $"{Platform}/{Current}";

    /// The commit a development build was made from: what follows `+` in the informational version, as the SDK writes it.
    public static string? Commit
    {
        get
        {
            var version = Assembly.GetEntryAssembly()?.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion;
            var plus = version?.IndexOf('+') ?? -1;
            return plus >= 0 && plus + 1 < version!.Length ? version[(plus + 1)..] : null;
        }
    }
}
