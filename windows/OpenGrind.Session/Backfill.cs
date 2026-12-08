using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using OpenGrind.Core;

namespace OpenGrind.Session;

/// A type saved to disk that a later build may extend: reading it fills the keys an older
/// file lacks from `backfill`, at any depth, so a field added later never strands old files.
///
/// Strict decoding throws for a required field a file doesn't have, and
/// the readers skip what doesn't decode. Two fields added to the provider settings without this
/// made every earlier session vanish from History, because `config.json` embeds the settings.
/// So a non-optional field added to one of these types needs a value in `backfill` (automatic
/// where `backfill` is the encoded default value), or it must be optional.
internal interface IBackfilled<TSelf> where TSelf : IBackfilled<TSelf>
{
    /// JSON for the keys an older file may lack, with the values to read in their place.
    /// Objects are filled recursively; list items are not, so a field added to a list item's
    /// type must be optional.
    static abstract JSONValue Backfill { get; }
    /// Rewrites JSON in an older format before the backfill (`SettingsMigration`). The file as
    /// it is by default.
    static virtual JSONValue Upgrade(JSONValue json) => json;
}

internal static class Backfill
{
    /// `stored` with every key it lacks filled in from `defaults`, recursively through objects.
    /// A key present in `stored` keeps its value, an explicit `null` included.
    public static JSONValue Overlay(JSONValue stored, JSONValue defaults)
    {
        if (stored is not JSONValue.Object storedObject || defaults is not JSONValue.Object defaultObject) return stored;
        var result = new Dictionary<string, JSONValue>(defaultObject.Value);
        foreach (var (key, value) in storedObject.Value)
        {
            result[key] = result.TryGetValue(key, out var fallback) ? Overlay(value, fallback) : value;
        }
        return new JSONValue.Object(result);
    }

    /// Decodes `T` from a file's JSON after filling in what it lacks from `T.backfill`. Keys
    /// the type doesn't know are ignored; a value of the wrong type is still an error.
    public static T Decode<T>(JSONValue json, JsonTypeInfo<T>? type = null) where T : IBackfilled<T>
    {
        type ??= (JsonTypeInfo<T>)SessionJson.Default.GetTypeInfo(typeof(T))!;
        var filled = Overlay(T.Upgrade(json), T.Backfill);
        return JSONValue.Decode(type, JsonSerializer.SerializeToUtf8Bytes(filled, CoreJson.Default.JSONValue));
    }

    public static T Decode<T>(byte[] data, JsonTypeInfo<T>? type = null) where T : IBackfilled<T> => Decode(JSONValue.Parse(data), type);

    /// The JSON `value` encodes to, for a backfill made of a type's default value. These are
    /// plain values with nothing that can fail to encode (no dates, no non-finite numbers).
    public static JSONValue Json<T>(T value, JsonTypeInfo<T> type) => JSONValue.Parse(JsonSerializer.SerializeToUtf8Bytes(value, type));
}

// MARK: - The saved types

public sealed partial record OpenGrindSettings : IBackfilled<OpenGrindSettings>
{
    /// Every setting has a default, so a key added in any release is covered by the encoded
    /// defaults with no further work.
    private static readonly Lazy<JSONValue> backfill = new(() => global::OpenGrind.Session.Backfill.Json(new OpenGrindSettings(), SessionJson.Default.OpenGrindSettings));

    static JSONValue IBackfilled<OpenGrindSettings>.Backfill => backfill.Value;

    static JSONValue IBackfilled<OpenGrindSettings>.Upgrade(JSONValue json) => SettingsMigration.Upgrade(json);

    /// The settings' backfill, for the types that embed them.
    internal static JSONValue BackfillJSON => backfill.Value;
}

public sealed partial record SessionRecord : IBackfilled<SessionRecord>
{
    /// The settings in force, which gain keys with almost every release, and the fields that have a natural default. The rest (the
    /// problem, the session id, the date) are what the record is; a file without them is damaged, not old.
    private static readonly Lazy<JSONValue> backfill = new(() => new JSONValue.Object(new Dictionary<string, JSONValue>
    {
        ["format"] = new JSONValue.Int(CurrentFormat),
        ["kind"] = new JSONValue.String("interview"),
        ["isRandom"] = new JSONValue.Bool(false),
        ["settings"] = OpenGrindSettings.BackfillJSON,
    }));

    static JSONValue IBackfilled<SessionRecord>.Backfill => backfill.Value;

    /// The settings it was recorded with may be in an older format.
    static JSONValue IBackfilled<SessionRecord>.Upgrade(JSONValue json)
    {
        if (json is not JSONValue.Object o || !o.Value.TryGetValue("settings", out var settings)) return json;
        var record = new Dictionary<string, JSONValue>(o.Value) { ["settings"] = SettingsMigration.Upgrade(settings) };
        return new JSONValue.Object(record);
    }
}

public sealed partial record SessionOutcome : IBackfilled<SessionOutcome>
{
    /// The summaries' empty values: a key added to either is filled from them.
    private static readonly Lazy<JSONValue> backfill = new(() => new JSONValue.Object(new Dictionary<string, JSONValue>
    {
        ["cost"] = global::OpenGrind.Session.Backfill.Json(CostSummary.Empty, SessionJson.Default.CostSummary),
        ["latency"] = global::OpenGrind.Session.Backfill.Json(LatencySummary.Empty, SessionJson.Default.LatencySummary),
    }));

    static JSONValue IBackfilled<SessionOutcome>.Backfill => backfill.Value;
}

public sealed partial record PracticeOutcome : IBackfilled<PracticeOutcome>
{
    /// The fields with a natural "didn't happen" value. The time, the target and the code are what the attempt is; a file without them
    /// is damaged, not old.
    private static readonly Lazy<JSONValue> backfill = new(() => new JSONValue.Object(new Dictionary<string, JSONValue>
    {
        ["timerUsed"] = new JSONValue.Bool(false),
        ["runs"] = new JSONValue.Int(0),
        ["submits"] = new JSONValue.Int(0),
        ["hintsRevealed"] = new JSONValue.Array([]),
        ["solutionShown"] = new JSONValue.Bool(false),
    }));

    static JSONValue IBackfilled<PracticeOutcome>.Backfill => backfill.Value;
}
