using System.Text.Json;
using System.Text.Json.Serialization;

namespace OpenGrind.Data;

/// What sync remembers between launches, in a file of its own: `catalog.db` is disposable and rebuilt at will, and none of this may
/// go with it. The highest seq ever accepted is the floor that stops an old signed pointer being replayed.
public sealed record SyncState
{
    /// The highest seq accepted.
    [JsonRequired] public int Floor { get; set; }
    public string? Etag { get; set; }
    /// The last accepted pointer, as served, so the app knows its `apiBase` and shard names with no network.
    public byte[]? Pointer { get; set; }
    /// Applies that failed one after another; three rebuild `catalog.db`.
    [JsonRequired] public int FailedApplies { get; set; }
    [JsonConverter(typeof(Iso8601Date))] public DateTimeOffset? CheckedAt { get; set; }
    [JsonConverter(typeof(Iso8601Date))] public DateTimeOffset? UpdatedAt { get; set; }

    public SyncState() { }

    public static SyncState Load(string file)
    {
        try { return JsonSerializer.Deserialize(File.ReadAllBytes(file), DataJson.Default.SyncState) ?? new SyncState(); }
        catch { return new SyncState(); }
    }

    public void Save(string file)
    {
        try
        {
            Directory.CreateDirectory(System.IO.Path.GetDirectoryName(file)!);
            AtomicFile.Write(file, JsonSerializer.SerializeToUtf8Bytes(this, DataJson.Default.SyncState));
        }
        catch { }
    }

    public bool Equals(SyncState? other) =>
        other is not null && Floor == other.Floor && Etag == other.Etag && FailedApplies == other.FailedApplies && CheckedAt == other.CheckedAt
        && UpdatedAt == other.UpdatedAt && (Pointer ?? []).AsSpan().SequenceEqual(other.Pointer ?? []) && (Pointer is null) == (other.Pointer is null);

    public override int GetHashCode() => HashCode.Combine(Floor, Etag, FailedApplies, CheckedAt, UpdatedAt);
}
