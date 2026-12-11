using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Org.BouncyCastle.Crypto.Generators;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Crypto.Signers;
using Org.BouncyCastle.Security;
using Xunit;

namespace OpenGrind.App.Tests;

public sealed class LinuxUpdaterTests : IDisposable
{
    private readonly string tempDir;

    public LinuxUpdaterTests()
    {
        tempDir = Path.Combine(Path.GetTempPath(), $"og-updater-{Guid.NewGuid():N}");
        Directory.CreateDirectory(tempDir);
    }

    public void Dispose()
    {
        try { if (Directory.Exists(tempDir)) Directory.Delete(tempDir, recursive: true); } catch { }
    }

    private static (Ed25519PrivateKeyParameters Priv, string PubBase64) GenerateKeyPair()
    {
        var gen = new Ed25519KeyPairGenerator();
        gen.Init(new Ed25519KeyGenerationParameters(new SecureRandom()));
        var pair = gen.GenerateKeyPair();
        var priv = (Ed25519PrivateKeyParameters)pair.Private;
        var pub = (Ed25519PublicKeyParameters)pair.Public;
        return (priv, Convert.ToBase64String(pub.GetEncoded()));
    }

    private static byte[] SignManifest(string payloadJson, string keyId, Ed25519PrivateKeyParameters priv)
    {
        var msg = Encoding.UTF8.GetBytes(LinuxUpdateManifest.SignaturePrefix + payloadJson);
        var signer = new Ed25519Signer();
        signer.Init(true, priv);
        signer.BlockUpdate(msg, 0, msg.Length);
        var sig = Convert.ToBase64String(signer.GenerateSignature());
        var envelope = JsonSerializer.Serialize(new { payload = payloadJson, key = keyId, sig });
        return Encoding.UTF8.GetBytes(envelope);
    }

    private static string SamplePayload(byte[] appImageBytes, string? shaOverride = null, long? sizeOverride = null)
    {
        var hash = shaOverride ?? Convert.ToHexStringLower(SHA256.HashData(appImageBytes));
        var size = sizeOverride ?? appImageBytes.Length;
        return JsonSerializer.Serialize(new
        {
            version = "1.0.2",
            published = "2026-12-10T00:00:00Z",
            notes = "Linux updater test release",
            x64 = new
            {
                appimage = new { url = "https://example.invalid/OpenGrind-1.0.2-x86_64.AppImage", size, sha256 = hash },
                tarball = new { url = "https://example.invalid/OpenGrind-1.0.2-linux-x64.tar.gz", size = 1024, sha256 = new string('b', 64) },
            },
            arm64 = new
            {
                appimage = new { url = "https://example.invalid/OpenGrind-1.0.2-aarch64.AppImage", size, sha256 = hash },
                tarball = new { url = "https://example.invalid/OpenGrind-1.0.2-linux-arm64.tar.gz", size = 2048, sha256 = new string('d', 64) },
            },
        });
    }

    [Fact]
    public void LinuxUpdateManifest_VerifiesRepoExampleVector()
    {
        var repoRoot = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../.."));
        var manifestPath = Path.Combine(repoRoot, "formats/examples/linux-update.json");
        var keyPath = Path.Combine(repoRoot, "formats/examples/linux-update-key.txt");
        Assert.True(File.Exists(manifestPath), $"Missing {manifestPath}");
        var keys = new Dictionary<string, string> { ["example"] = File.ReadAllText(keyPath).Trim() };

        var payload = LinuxUpdateManifest.Verify(File.ReadAllBytes(manifestPath), keys);
        Assert.Equal("1.0.1", payload.Version);
        Assert.NotNull(LinuxUpdateManifest.ArchFor(payload, Architecture.X64));
        Assert.NotNull(LinuxUpdateManifest.ArchFor(payload, Architecture.Arm64));
    }

    [Fact]
    public void LinuxUpdateManifest_RejectsTamperedPayloadAndUnknownKey()
    {
        var (priv, pub) = GenerateKeyPair();
        var keys = new Dictionary<string, string> { ["rel-1"] = pub };
        var payload = SamplePayload("hello"u8.ToArray());
        var validBytes = SignManifest(payload, "rel-1", priv);

        var ok = LinuxUpdateManifest.Verify(validBytes, keys);
        Assert.Equal("1.0.2", ok.Version);

        // Tamper with payload without re-signing.
        var tamperedJson = Encoding.UTF8.GetString(validBytes).Replace("1.0.2", "9.9.9", StringComparison.Ordinal);
        Assert.Throws<InvalidDataException>(() => LinuxUpdateManifest.Verify(Encoding.UTF8.GetBytes(tamperedJson), keys));

        // Unknown key id.
        Assert.Throws<InvalidDataException>(() => LinuxUpdateManifest.Verify(validBytes, new Dictionary<string, string> { ["other"] = pub }));
    }

    [Fact]
    public async Task PackageUpdates_ReplacesWritableAppImageAtomicallyAndSetsExecutableBit()
    {
        var ct = TestContext.Current.CancellationToken;
        var (priv, pub) = GenerateKeyPair();
        var keys = new Dictionary<string, string> { ["rel-1"] = pub };
        var oldBytes = "#!/bin/sh\necho old\n"u8.ToArray();
        var newBytes = "#!/bin/sh\necho new-1.0.2\n"u8.ToArray();
        var appImagePath = Path.Combine(tempDir, "OpenGrind.AppImage");
        await File.WriteAllBytesAsync(appImagePath, oldBytes, ct);

        var manifestBytes = SignManifest(SamplePayload(newBytes), "rel-1", priv);
        string? relaunched = null;
        Uri? opened = null;

        var outcome = await PackageUpdates.InstallAsync(
            new Uri("https://example.invalid/linux-update.json"),
            keys,
            Architecture.X64,
            appImagePath,
            (_, _) => Task.FromResult(manifestBytes),
            (_, _) => Task.FromResult<Stream>(new MemoryStream(newBytes)),
            uri => { opened = uri; return Task.CompletedTask; },
            path => relaunched = path,
            ct);

        Assert.Equal(PackageUpdates.UpdateOutcome.ReplacedAppImage, outcome);
        Assert.Equal(appImagePath, relaunched);
        Assert.Null(opened);
        Assert.Equal(newBytes, await File.ReadAllBytesAsync(appImagePath, ct));
        if (OperatingSystem.IsLinux())
        {
            var mode = File.GetUnixFileMode(appImagePath);
            Assert.True(mode.HasFlag(UnixFileMode.UserExecute));
        }
        Assert.Empty(Directory.GetFiles(tempDir, "*.part"));
    }

    [Fact]
    public async Task PackageUpdates_RejectsSha256AndSizeMismatchLeavingOriginalIntact()
    {
        var ct = TestContext.Current.CancellationToken;
        var (priv, pub) = GenerateKeyPair();
        var keys = new Dictionary<string, string> { ["rel-1"] = pub };
        var oldBytes = "original-appimage"u8.ToArray();
        var downloadedBytes = "corrupted-appimage"u8.ToArray();
        var appImagePath = Path.Combine(tempDir, "OpenGrind.AppImage");
        await File.WriteAllBytesAsync(appImagePath, oldBytes, ct);

        // Wrong SHA-256 (correct size).
        var badHashManifest = SignManifest(SamplePayload(downloadedBytes, shaOverride: new string('0', 64)), "rel-1", priv);
        var hashOutcome = await PackageUpdates.InstallAsync(
            new Uri("https://example.invalid/linux-update.json"),
            keys,
            Architecture.X64,
            appImagePath,
            (_, _) => Task.FromResult(badHashManifest),
            (_, _) => Task.FromResult<Stream>(new MemoryStream(downloadedBytes)),
            _ => Task.CompletedTask,
            _ => Assert.Fail("must not relaunch on hash mismatch"),
            ct);

        Assert.Equal(PackageUpdates.UpdateOutcome.Failed, hashOutcome);
        Assert.Equal(oldBytes, await File.ReadAllBytesAsync(appImagePath, ct));
        Assert.Empty(Directory.GetFiles(tempDir, "*.part"));

        // Wrong byte size.
        var badSizeManifest = SignManifest(SamplePayload(downloadedBytes, sizeOverride: downloadedBytes.Length - 2), "rel-1", priv);
        var sizeOutcome = await PackageUpdates.InstallAsync(
            new Uri("https://example.invalid/linux-update.json"),
            keys,
            Architecture.Arm64,
            appImagePath,
            (_, _) => Task.FromResult(badSizeManifest),
            (_, _) => Task.FromResult<Stream>(new MemoryStream(downloadedBytes)),
            _ => Task.CompletedTask,
            _ => Assert.Fail("must not relaunch on size mismatch"),
            ct);

        Assert.Equal(PackageUpdates.UpdateOutcome.Failed, sizeOutcome);
        Assert.Equal(oldBytes, await File.ReadAllBytesAsync(appImagePath, ct));
        Assert.Empty(Directory.GetFiles(tempDir, "*.part"));
    }

    [Fact]
    public async Task PackageUpdates_OpensTarballUrlWhenNotRunningFromAppImage()
    {
        var ct = TestContext.Current.CancellationToken;
        var (priv, pub) = GenerateKeyPair();
        var keys = new Dictionary<string, string> { ["rel-1"] = pub };
        var manifestBytes = SignManifest(SamplePayload("bin"u8.ToArray()), "rel-1", priv);
        Uri? opened = null;

        var outcome = await PackageUpdates.InstallAsync(
            new Uri("https://example.invalid/linux-update.json"),
            keys,
            Architecture.Arm64,
            appImagePath: null,
            (_, _) => Task.FromResult(manifestBytes),
            (_, _) => throw new InvalidOperationException("should not download AppImage for tarball install"),
            uri => { opened = uri; return Task.CompletedTask; },
            _ => Assert.Fail("should not relaunch for tarball install"),
            ct);

        Assert.Equal(PackageUpdates.UpdateOutcome.OpenedDownload, outcome);
        Assert.Equal("https://example.invalid/OpenGrind-1.0.2-linux-arm64.tar.gz", opened?.AbsoluteUri);
    }

    [Fact]
    public void PackageUpdates_ReadsEmbeddedServerReleaseKeysAndRejectsDevBuilds()
    {
        var keys = PackageUpdates.ReadReleaseKeys();
        Assert.NotNull(keys);
        Assert.Null(PackageUpdates.FactsFromEnvironment(null, null));
        Assert.NotNull(PackageUpdates.FactsFromEnvironment("/tmp/OpenGrind.AppImage", null));
        Assert.NotNull(PackageUpdates.FactsFromEnvironment(null, "1"));
        Assert.Null(AppModel.HeldUpdateAddress(tempDir));
    }
}
