using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Crypto.Signers;

namespace OpenGrind.Data;

/// What the app is built to trust and where it looks: a copy of `formats/server.json`, without the parts only the sign-in needs.
public sealed record ServerConfig(string Host, string? Fallback, Dictionary<string, string> PointerKeys, string? RescueKey)
{
    public string Host { get; set; } = Host;
    public string? Fallback { get; set; } = Fallback;
    /// Public Ed25519 keys by id, in base64. The app trusts all of them, so one can be retired by an update.
    public Dictionary<string, string> PointerKeys { get; set; } = PointerKeys;
    /// The key that can lower a seq floor. Never used to publish.
    public string? RescueKey { get; set; } = RescueKey;

    // Optional keys take defaults: with RespectRequiredConstructorParameters a parameter without one is required, and Swift's
    // optional is not.
    internal sealed record File([property: JsonRequired] string Host, [property: JsonRequired] Dictionary<string, string> PointerKeys, string? Fallback = null, string? RescueKey = null);

    public static ServerConfig? Decode(byte[] data)
    {
        File? file;
        try { file = JsonSerializer.Deserialize(data, DataJson.Default.File); } catch { return null; }
        if (file is null || file.Host.Length == 0) return null;
        return new ServerConfig(file.Host, file.Fallback, file.PointerKeys, file.RescueKey);
    }

    public Uri? PointerURL(int schema, bool fallback = false)
    {
        if (fallback) return Fallback is { } f && Uri.TryCreate($"{f}/v{schema}/latest.json", UriKind.Absolute, out var u) ? u : null;
        return Uri.TryCreate($"https://{Host}/v{schema}/latest.json", UriKind.Absolute, out var url) ? url : null;
    }

    public bool Equals(ServerConfig? other) =>
        other is not null && Host == other.Host && Fallback == other.Fallback && RescueKey == other.RescueKey
        && PointerKeys.Count == other.PointerKeys.Count && PointerKeys.All(p => other.PointerKeys.TryGetValue(p.Key, out var v) && v == p.Value);

    public override int GetHashCode() => HashCode.Combine(Host, Fallback, RescueKey);
}

/// `payload.shards.<name>`.
public sealed record ShardEntry([property: JsonRequired] string H, [property: JsonRequired] int Bytes, string? Base = null)
{
    /// On `evidence-delta`: the hash of the full evidence shard it applies to.
    public string? Base { get; init; } = Base;
}

/// The signed pointer's payload (`formats/latest.schema.json`). Fields and shard names this build doesn't know are ignored.
public sealed record PointerPayload
{
    public sealed record App([property: JsonRequired] string Min, [property: JsonRequired] string Latest, string? Update = null, string? Notes = null);

    [JsonRequired] public int Schema { get; init; }
    [JsonRequired] public int Seq { get; init; }
    [JsonRequired] public string Data { get; init; } = "";
    [JsonRequired] public string Expires { get; init; } = "";
    public string? Commit { get; init; }
    [JsonRequired] public Dictionary<string, App> Apps { get; init; } = [];
    [JsonRequired] public string ApiBase { get; init; } = "";
    /// Where the paid plan's server answers. Left out until it exists.
    public string? PlanBase { get; init; }
    [JsonRequired] public string ShardBase { get; init; } = "";
    [JsonRequired] public Dictionary<string, ShardEntry> Shards { get; init; } = [];

    /// This app's entry (`mac` on the Mac).
    public App? Windows => Apps.GetValueOrDefault("windows");
    public App? Linux => Apps.GetValueOrDefault("linux");
    public App? CurrentApp => OperatingSystem.IsLinux() ? Linux : Windows;

    /// `planBase` as an address the app may use: https only. Anything else, or nothing, is no plan; it never makes the pointer
    /// unusable, since the catalog doesn't depend on it.
    public Uri? PlanURL =>
        PlanBase is { } b && b.StartsWith("https://", StringComparison.Ordinal) && Uri.TryCreate(b, UriKind.Absolute, out var url) && url.Host.Length > 0 ? url : null;

    public DateTimeOffset? ExpiresAt => UserTime.Date(Expires);

    public bool Equals(PointerPayload? other) =>
        other is not null && Schema == other.Schema && Seq == other.Seq && Data == other.Data && Expires == other.Expires && Commit == other.Commit
        && ApiBase == other.ApiBase && PlanBase == other.PlanBase && ShardBase == other.ShardBase
        && Apps.Count == other.Apps.Count && Apps.All(p => other.Apps.TryGetValue(p.Key, out var v) && v == p.Value)
        && Shards.Count == other.Shards.Count && Shards.All(p => other.Shards.TryGetValue(p.Key, out var v) && v == p.Value);

    public override int GetHashCode() => HashCode.Combine(Schema, Seq, Data);
}

/// A pointer whose signature has been checked.
public sealed record VerifiedPointer(PointerPayload Payload, byte[] Envelope, string Key, bool IsRescue)
{
    /// The envelope as served (`{payload, key, sig}`), kept to read again without the network.
    public byte[] Envelope { get; init; } = Envelope;

    public bool Equals(VerifiedPointer? other) =>
        other is not null && Payload == other.Payload && Key == other.Key && IsRescue == other.IsRescue && Envelope.AsSpan().SequenceEqual(other.Envelope);

    public override int GetHashCode() => HashCode.Combine(Payload, Key, IsRescue);
}

public abstract class PointerError(string message) : Exception(message)
{
    public sealed class Malformed() : PointerError("The update pointer couldn't be read.");
    public sealed class UnknownKey(string key) : PointerError("The update pointer was signed with a key this app doesn't trust.")
    {
        public string Key { get; } = key;
    }
    public sealed class BadSignature() : PointerError("The update pointer's signature is wrong.");
    public sealed class WrongSchema(int schema) : PointerError($"The update pointer is for another data format ({schema}).")
    {
        public int Schema { get; } = schema;
    }
}

/// Checks `{payload, key, sig}`: the signature is Ed25519 over `opengrind-latest-v1\n` and the payload string exactly as served.
public sealed record PointerVerifier(ServerConfig Config, int Schema)
{
    internal sealed record Envelope([property: JsonRequired] string Payload, [property: JsonRequired] string Key, [property: JsonRequired] string Sig);

    public VerifiedPointer Verify(byte[] data)
    {
        Envelope? envelope;
        try { envelope = JsonSerializer.Deserialize(data, DataJson.Default.Envelope); } catch { envelope = null; }
        if (envelope is null) throw new PointerError.Malformed();
        Ed25519PublicKeyParameters key;
        try
        {
            if (!Config.PointerKeys.TryGetValue(envelope.Key, out var trusted)) throw new FormatException();
            var raw = Convert.FromBase64String(trusted);
            if (raw.Length != Ed25519PublicKeyParameters.KeySize) throw new FormatException();
            key = new Ed25519PublicKeyParameters(raw, 0);
        }
        catch { throw new PointerError.UnknownKey(envelope.Key); }
        byte[] signature;
        try { signature = Convert.FromBase64String(envelope.Sig); } catch { throw new PointerError.BadSignature(); }
        var message = Encoding.UTF8.GetBytes("opengrind-latest-v1\n" + envelope.Payload);
        var signer = new Ed25519Signer();
        signer.Init(false, key);
        signer.BlockUpdate(message, 0, message.Length);
        if (!signer.VerifySignature(signature)) throw new PointerError.BadSignature();
        PointerPayload? payload;
        try { payload = JsonSerializer.Deserialize(Encoding.UTF8.GetBytes(envelope.Payload), DataJson.Default.PointerPayload); } catch { payload = null; }
        if (payload is null) throw new PointerError.Malformed();
        if (payload.Schema != Schema) throw new PointerError.WrongSchema(payload.Schema);
        // A hash goes into a file name and a URL: 32 lowercase hex characters, or the pointer is refused. So is a base that isn't https.
        static bool IsHash(string h) => h.Length == 32 && h.All(c => c is >= '0' and <= '9' or >= 'a' and <= 'f');
        if (!payload.Shards.Values.All(s => IsHash(s.H) && (s.Base is null || IsHash(s.Base)))
            || !payload.ShardBase.StartsWith("https://", StringComparison.Ordinal) || !payload.ApiBase.StartsWith("https://", StringComparison.Ordinal))
            throw new PointerError.Malformed();
        return new VerifiedPointer(payload, data, envelope.Key, envelope.Key == Config.RescueKey);
    }
}

/// The file's top-level function.
public static class Pointer
{
    /// The file hash: the first 32 hex characters of the SHA-256 of the bytes as served.
    public static string FileHash(byte[] data) => Convert.ToHexStringLower(SHA256.HashData(data).AsSpan(0, 16));
}
