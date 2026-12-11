using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Threading;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Crypto.Signers;

namespace OpenGrind.App;

public sealed record LinuxUpdateArtifact(string Url, long Size, string Sha256);

public sealed record LinuxUpdateArch(LinuxUpdateArtifact AppImage, LinuxUpdateArtifact Tarball, LinuxUpdateArtifact? Deb = null);

public sealed record LinuxUpdatePayload(
    string Version,
    string Published,
    string? Notes,
    LinuxUpdateArch? X64,
    LinuxUpdateArch? Arm64);

/// Verifies `linux-update.json` release manifests (`formats/linux-update.schema.json`) using Ed25519.
public static partial class LinuxUpdateManifest
{
    public const string SignaturePrefix = "opengrind-linux-update-v1\n";

    [GeneratedRegex(@"^\d+\.\d+\.\d+$", RegexOptions.CultureInvariant)]
    private static partial Regex SemverPattern();

    private sealed record Envelope(string? Payload, string? Key, string? Sig);

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
    };

    public static bool TryParseVersion(string? version, out (int Major, int Minor, int Patch) parsed)
    {
        parsed = default;
        if (string.IsNullOrEmpty(version) || !SemverPattern().IsMatch(version)) return false;
        var parts = version.Split('.');
        if (!int.TryParse(parts[0], out var maj) || !int.TryParse(parts[1], out var min) || !int.TryParse(parts[2], out var pat))
            return false;
        parsed = (maj, min, pat);
        return true;
    }

    public static bool IsUpgrade(string candidate, string current) =>
        TryParseVersion(candidate, out var cand) && TryParseVersion(current, out var curr) && cand.CompareTo(curr) > 0;

    public static LinuxUpdatePayload Verify(byte[] data, IReadOnlyDictionary<string, string> trustedKeys)
    {
        Envelope? envelope;
        try { envelope = JsonSerializer.Deserialize<Envelope>(data, JsonOptions); }
        catch (Exception e) { throw new InvalidDataException($"The update manifest couldn't be read: {e.Message}", e); }

        if (envelope is null || string.IsNullOrEmpty(envelope.Payload) || string.IsNullOrEmpty(envelope.Key) || string.IsNullOrEmpty(envelope.Sig))
            throw new InvalidDataException("The update manifest is missing required envelope fields.");

        if (!trustedKeys.TryGetValue(envelope.Key, out var trustedBase64))
            throw new InvalidDataException($"The update manifest was signed with an untrusted key ({envelope.Key}).");

        Ed25519PublicKeyParameters publicKey;
        try
        {
            var raw = Convert.FromBase64String(trustedBase64);
            if (raw.Length != Ed25519PublicKeyParameters.KeySize) throw new FormatException();
            publicKey = new Ed25519PublicKeyParameters(raw, 0);
        }
        catch (Exception e)
        {
            throw new InvalidDataException($"The trusted key '{envelope.Key}' is malformed.", e);
        }

        byte[] sigBytes;
        try { sigBytes = Convert.FromBase64String(envelope.Sig); }
        catch (Exception e) { throw new InvalidDataException("The update manifest signature isn't valid base64.", e); }
        if (sigBytes.Length != 64)
            throw new InvalidDataException("The update manifest signature has the wrong length.");

        var signedBytes = Encoding.UTF8.GetBytes(SignaturePrefix + envelope.Payload);
        var signer = new Ed25519Signer();
        signer.Init(false, publicKey);
        signer.BlockUpdate(signedBytes, 0, signedBytes.Length);
        if (!signer.VerifySignature(sigBytes))
            throw new InvalidDataException("The update manifest signature is invalid.");

        LinuxUpdatePayload? payload;
        try { payload = JsonSerializer.Deserialize<LinuxUpdatePayload>(envelope.Payload, JsonOptions); }
        catch (Exception e) { throw new InvalidDataException($"The update payload isn't valid JSON: {e.Message}", e); }

        if (payload is null || !TryParseVersion(payload.Version, out _) || string.IsNullOrWhiteSpace(payload.Published))
            throw new InvalidDataException("The update payload is missing a valid semver version or published timestamp.");
        if (payload.X64 is null && payload.Arm64 is null)
            throw new InvalidDataException("The update payload contains no architecture entries.");

        if (payload.X64 is not null) ValidateArch(payload.X64);
        if (payload.Arm64 is not null) ValidateArch(payload.Arm64);
        return payload;
    }

    public static LinuxUpdateArch? ArchFor(LinuxUpdatePayload payload, Architecture architecture) => architecture switch
    {
        Architecture.X64 => payload.X64,
        Architecture.Arm64 => payload.Arm64,
        _ => null,
    };

    private static void ValidateArch(LinuxUpdateArch arch)
    {
        if (arch.AppImage is null || arch.Tarball is null)
            throw new InvalidDataException("Each architecture entry must include both appimage and tarball artifacts.");
        ValidateArtifact(arch.AppImage);
        ValidateArtifact(arch.Tarball);
        if (arch.Deb is not null) ValidateArtifact(arch.Deb);
    }

    private static void ValidateArtifact(LinuxUpdateArtifact artifact)
    {
        if (!Uri.TryCreate(artifact.Url, UriKind.Absolute, out var uri) || uri.Scheme != Uri.UriSchemeHttps || string.IsNullOrEmpty(uri.Host))
            throw new InvalidDataException($"Artifact URL must be https: {artifact.Url}");
        if (artifact.Size <= 0)
            throw new InvalidDataException($"Artifact size must be positive: {artifact.Size}");
        if (artifact.Sha256 is null || artifact.Sha256.Length != 64 || !artifact.Sha256.All(c => c is >= '0' and <= '9' or >= 'a' and <= 'f'))
            throw new InvalidDataException("Artifact sha256 must be 64 lowercase hex characters.");
    }
}

/// The Linux half of the updater: identifies packaged AppImage/tarball installs versus unpackaged dev builds,
/// verifies Ed25519-signed `linux-update.json` manifests against bundled `linuxReleaseKeys`, enforces monotonic
/// version upgrades, performs atomic SHA-256-verified AppImage self-replacement, and falls back to `xdg-open`.
public static class PackageUpdates
{
    public enum UpdateOutcome { ReplacedAppImage, OpenedDownload, RejectedDowngrade, AlreadyRunning, Failed }

    private const int MaxManifestBytes = 256 * 1024;
    private static readonly HttpClient Http = new() { Timeout = TimeSpan.FromMinutes(10) };
    private static int installInFlight;

    /// What this program was installed from, or null when running unpackaged from a build tree.
    public static PackageFacts? Facts() =>
        FactsFromEnvironment(
            Environment.GetEnvironmentVariable("APPIMAGE"),
            Environment.GetEnvironmentVariable("OPENGRIND_PACKAGED"),
            AppContext.BaseDirectory);

    internal static PackageFacts? FactsFromEnvironment(string? appImage, string? packagedFlag, string? baseDir = null)
    {
        if (!string.IsNullOrWhiteSpace(appImage) || string.Equals(packagedFlag, "1", StringComparison.Ordinal))
            return new PackageFacts(FromStore: false);
        if (!string.IsNullOrEmpty(baseDir) &&
            (baseDir.StartsWith("/opt/opengrind", StringComparison.Ordinal) || baseDir.StartsWith("/usr/", StringComparison.Ordinal)))
            return new PackageFacts(FromStore: false);
        return null;
    }

    /// Linux has no Microsoft Store; opens the download page when invoked.
    public static Task OpenStoreUpdates() => OpenUrl(new Uri("https://opengrind.dev"));

    /// Fetches and verifies the signed Linux update manifest, refuses non-upgrades, atomically replaces a writable
    /// AppImage (preserving permissions and resolving symlinks) and relaunches it, or opens the download URL in the browser.
    public static async Task Install(Uri address)
    {
        if (Interlocked.CompareExchange(ref installInFlight, 1, 0) != 0)
        {
            Log.Notice("updater: install already in progress");
            return;
        }
        try
        {
            var keys = ReadReleaseKeys();
            var outcome = await InstallAsync(
                address,
                keys,
                RuntimeInformation.OSArchitecture,
                StartUp.AppVersion,
                Environment.GetEnvironmentVariable("APPIMAGE"),
                DownloadBytesAsync,
                DownloadStreamAsync,
                url => OpenUrl(url),
                RelaunchAppImage);
            Log.Notice($"updater: install finished ({outcome})");
        }
        finally
        {
            Volatile.Write(ref installInFlight, 0);
        }
    }

    internal static IReadOnlyDictionary<string, string> ReadReleaseKeys(Stream? stream = null)
    {
        try
        {
            using var owned = stream is null
                ? typeof(AppModel).Assembly.GetManifestResourceStream("formats/server.json")
                : null;
            var source = stream ?? owned;
            if (source is null) return new Dictionary<string, string>();
            using var doc = JsonDocument.Parse(source);
            if (!doc.RootElement.TryGetProperty("linuxReleaseKeys", out var map) || map.ValueKind != JsonValueKind.Object)
                return new Dictionary<string, string>();
            var result = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (var prop in map.EnumerateObject())
            {
                if (prop.Value.ValueKind == JsonValueKind.String && prop.Value.GetString() is { Length: > 0 } val)
                    result[prop.Name] = val;
            }
            return result;
        }
        catch (Exception e)
        {
            Log.Error($"updater: couldn't read linuxReleaseKeys: {e.Message}");
            return new Dictionary<string, string>();
        }
    }

    internal static async Task<UpdateOutcome> InstallAsync(
        Uri manifestAddress,
        IReadOnlyDictionary<string, string> trustedKeys,
        Architecture architecture,
        string currentVersion,
        string? appImagePath,
        Func<Uri, CancellationToken, Task<byte[]>> fetchManifest,
        Func<Uri, CancellationToken, Task<Stream>> fetchArtifactStream,
        Func<Uri, Task> openDownload,
        Action<string> relaunch,
        CancellationToken ct = default,
        string? baseDir = null)
    {
        if (manifestAddress.Scheme != Uri.UriSchemeHttps || string.IsNullOrEmpty(manifestAddress.Host))
        {
            Log.Error($"updater: refusing non-HTTPS manifest address: {manifestAddress}");
            return UpdateOutcome.Failed;
        }

        LinuxUpdatePayload payload;
        try
        {
            var manifestBytes = await fetchManifest(manifestAddress, ct).ConfigureAwait(false);
            payload = LinuxUpdateManifest.Verify(manifestBytes, trustedKeys);
        }
        catch (Exception e)
        {
            Log.Error($"updater: manifest verification failed: {e.Message}");
            return UpdateOutcome.Failed;
        }

        if (!LinuxUpdateManifest.IsUpgrade(payload.Version, currentVersion))
        {
            Log.Notice($"updater: refusing non-upgrade manifest {payload.Version} against current {currentVersion}");
            return UpdateOutcome.RejectedDowngrade;
        }

        var arch = LinuxUpdateManifest.ArchFor(payload, architecture);
        if (arch is null)
        {
            Log.Error($"updater: manifest {payload.Version} has no build for {architecture}");
            return UpdateOutcome.Failed;
        }

        var isAppImageInstall = !string.IsNullOrWhiteSpace(appImagePath);
        if (isAppImageInstall)
        {
            var targetPath = ResolveAppImageTarget(appImagePath!);
            if (targetPath is not null && File.Exists(targetPath) && Path.GetDirectoryName(targetPath) is { Length: > 0 } dir)
            {
                var partPath = Path.Combine(dir, $".{Path.GetFileName(targetPath)}.{Guid.NewGuid():N}.part");
                FileStream? partStream = null;
                var writable = false;
                try
                {
                    partStream = new FileStream(partPath, FileMode.CreateNew, FileAccess.Write, FileShare.None, 81920, useAsync: true);
                    writable = true;
                }
                catch (UnauthorizedAccessException) { }
                catch (IOException) { }

                if (writable && partStream is not null)
                {
                    try
                    {
                        await using (partStream)
                        {
                            await DownloadVerifiedAsync(new Uri(arch.AppImage.Url), arch.AppImage.Size, arch.AppImage.Sha256, partStream, fetchArtifactStream, ct)
                                .ConfigureAwait(false);
                        }
                        if (OperatingSystem.IsLinux())
                        {
                            var mode = File.GetUnixFileMode(targetPath) | UnixFileMode.UserExecute;
                            File.SetUnixFileMode(partPath, mode);
                        }
                        File.Move(partPath, targetPath, overwrite: true);
                        relaunch(targetPath);
                        return UpdateOutcome.ReplacedAppImage;
                    }
                    catch (Exception e)
                    {
                        Log.Error($"updater: AppImage download/verify failed: {e.Message}");
                        TryDelete(partPath);
                        return UpdateOutcome.Failed;
                    }
                }
            }
        }

        var installDir = baseDir ?? AppContext.BaseDirectory;
        var isDebInstall = !isAppImageInstall && installDir.StartsWith("/opt/opengrind", StringComparison.Ordinal);
        var fallbackUrl = isAppImageInstall
            ? arch.AppImage.Url
            : (isDebInstall && arch.Deb is not null ? arch.Deb.Url : arch.Tarball.Url);
        try
        {
            await openDownload(new Uri(fallbackUrl)).ConfigureAwait(false);
            return UpdateOutcome.OpenedDownload;
        }
        catch (Exception e)
        {
            Log.Error($"updater: couldn't open download URL: {e.Message}");
            return UpdateOutcome.Failed;
        }
    }

    private static string? ResolveAppImageTarget(string rawPath)
    {
        try
        {
            var full = Path.GetFullPath(rawPath);
            var resolved = File.ResolveLinkTarget(full, returnFinalTarget: true);
            return resolved is not null ? Path.GetFullPath(resolved.FullName) : full;
        }
        catch
        {
            return null;
        }
    }

    private static async Task DownloadVerifiedAsync(
        Uri url,
        long expectedSize,
        string expectedSha256,
        Stream destination,
        Func<Uri, CancellationToken, Task<Stream>> fetchStream,
        CancellationToken ct)
    {
        await using var source = await fetchStream(url, ct).ConfigureAwait(false);
        using var hasher = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        var buffer = new byte[64 * 1024];
        long total = 0;
        while (true)
        {
            var read = await source.ReadAsync(buffer, ct).ConfigureAwait(false);
            if (read == 0) break;
            total += read;
            if (total > expectedSize)
                throw new InvalidDataException($"Downloaded artifact exceeds expected size ({expectedSize} bytes).");
            hasher.AppendData(buffer, 0, read);
            await destination.WriteAsync(buffer.AsMemory(0, read), ct).ConfigureAwait(false);
        }
        if (total != expectedSize)
            throw new InvalidDataException($"Downloaded artifact size {total} doesn't match expected {expectedSize} bytes.");
        var actualHash = Convert.ToHexStringLower(hasher.GetHashAndReset());
        if (!string.Equals(actualHash, expectedSha256, StringComparison.Ordinal))
            throw new InvalidDataException($"Downloaded artifact SHA-256 mismatch (expected {expectedSha256}, got {actualHash}).");
    }

    private static async Task<byte[]> DownloadBytesAsync(Uri url, CancellationToken ct)
    {
        using var response = await Http.GetAsync(url, HttpCompletionOption.ResponseHeadersRead, ct).ConfigureAwait(false);
        response.EnsureSuccessStatusCode();
        if (response.Content.Headers.ContentLength is > MaxManifestBytes)
            throw new InvalidDataException("Update manifest exceeds maximum allowed size.");
        await using var stream = await response.Content.ReadAsStreamAsync(ct).ConfigureAwait(false);
        using var ms = new MemoryStream();
        var buffer = new byte[16 * 1024];
        while (true)
        {
            var read = await stream.ReadAsync(buffer, ct).ConfigureAwait(false);
            if (read == 0) break;
            if (ms.Length + read > MaxManifestBytes)
                throw new InvalidDataException("Update manifest exceeds maximum allowed size.");
            ms.Write(buffer, 0, read);
        }
        return ms.ToArray();
    }

    private static async Task<Stream> DownloadStreamAsync(Uri url, CancellationToken ct)
    {
        var response = await Http.GetAsync(url, HttpCompletionOption.ResponseHeadersRead, ct).ConfigureAwait(false);
        try
        {
            response.EnsureSuccessStatusCode();
            var inner = await response.Content.ReadAsStreamAsync(ct).ConfigureAwait(false);
            return new OwnedResponseStream(response, inner);
        }
        catch
        {
            response.Dispose();
            throw;
        }
    }

    private sealed class OwnedResponseStream(HttpResponseMessage response, Stream inner) : Stream
    {
        public override bool CanRead => inner.CanRead;
        public override bool CanSeek => false;
        public override bool CanWrite => false;
        public override long Length => inner.Length;
        public override long Position { get => inner.Position; set => throw new NotSupportedException(); }
        public override void Flush() => inner.Flush();
        public override int Read(byte[] buffer, int offset, int count) => inner.Read(buffer, offset, count);
        public override ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default) => inner.ReadAsync(buffer, cancellationToken);
        public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken) => inner.ReadAsync(buffer, offset, count, cancellationToken);
        public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();
        public override void SetLength(long value) => throw new NotSupportedException();
        public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();
        protected override void Dispose(bool disposing)
        {
            if (disposing) { inner.Dispose(); response.Dispose(); }
            base.Dispose(disposing);
        }
        public override async ValueTask DisposeAsync()
        {
            await inner.DisposeAsync().ConfigureAwait(false);
            response.Dispose();
            await base.DisposeAsync().ConfigureAwait(false);
        }
    }

    private static void RelaunchAppImage(string appImagePath)
    {
        try
        {
            var psi = new ProcessStartInfo(appImagePath)
            {
                UseShellExecute = false,
                CreateNoWindow = true,
            };
            using var proc = Process.Start(psi);
            if (proc is null)
            {
                Log.Error("updater: relaunch process did not start; keeping current instance running");
                return;
            }
            if (Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
                Dispatcher.UIThread.Post(() => desktop.Shutdown());
        }
        catch (Exception e)
        {
            Log.Error($"updater: couldn't relaunch updated AppImage: {e.Message}");
        }
    }

    private static void TryDelete(string path)
    {
        try { if (File.Exists(path)) File.Delete(path); } catch { }
    }

    /// Opens an http/https URI in the user's browser via `xdg-open` without invoking a shell.
    public static Task OpenUrl(Uri address)
    {
        TryOpenUrl(address);
        return Task.CompletedTask;
    }

    /// Launches an http/https/mailto URI via `xdg-open` and returns true if the process started.
    public static bool TryOpenUrl(Uri address)
    {
        if (address.Scheme is not ("https" or "http" or "mailto")) return false;
        try
        {
            var psi = new ProcessStartInfo("xdg-open")
            {
                UseShellExecute = false,
                CreateNoWindow = true,
            };
            psi.ArgumentList.Add(address.AbsoluteUri);
            using var proc = Process.Start(psi);
            return proc is not null;
        }
        catch (Exception e)
        {
            Log.Error($"updater: couldn't open URL: {e.Message}");
            return false;
        }
    }
}
