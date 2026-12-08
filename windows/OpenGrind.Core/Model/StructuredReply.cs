using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace OpenGrind.Core;

/// One thing lenient decoding changed to make a model's structured reply fit its type.
///
/// Claude with structured output never produces these; a local model without constrained decoding does (evidence dimension
/// `"edgeCases"`, hire signal `"strong"`). The notebook, the report and the simulated candidate's move each keep the list in
/// `DecodingRepairs`, so it reaches the session log and the saved files with the value it describes.
public sealed record DecodingRepair
{
    [JsonConverter(typeof(RawEnum<KindType>))]
    public enum KindType
    {
        /// A near miss read as the closest valid value (`"Strong Hire"` → `strongHire`).
        Mapped,
        /// Missing or unreadable, replaced by the value that makes the engine do nothing.
        Defaulted,
        /// A list item that couldn't be read at all, left out.
        Dropped,
    }

    [JsonRequired] public KindType Kind { get; set; }
    /// Where in the reply, e.g. `dimensions[1].signal`.
    [JsonRequired] public string Path { get; set; } = "";
    /// What was there and what was done, e.g. `"strong" read as strongHire`.
    [JsonRequired] public string Detail { get; set; } = "";

    public DecodingRepair(KindType kind, string path, string detail)
    {
        Kind = kind; Path = path; Detail = detail;
    }

    [JsonConstructor] internal DecodingRepair() { }

    public string Description => $"{Path}: {Detail}";

    public override string ToString() => Description;
}

public static class StructuredReplyExtensions
{
    extension(List<DecodingRepair> repairs)
    {
        /// One line for a log: "3 repairs (1 dropped): dimensions[1].signal: …; …".
        public string Summary
        {
            get
            {
                var dropped = repairs.Count(r => r.Kind == DecodingRepair.KindType.Dropped);
                var head = $"{repairs.Count} repair{(repairs.Count == 1 ? "" : "s")}" + (dropped > 0 ? $" ({dropped} dropped)" : "");
                return head + ": " + string.Join("; ", repairs.Select(r => r.Description));
            }
        }
    }
}

/// Finding and decoding the JSON object in a model's reply.
public static class StructuredReply
{
    /// The first complete, parseable JSON object in `text`, as text.
    ///
    /// Models without constrained decoding wrap JSON in prose or code fences, and small ones put raw newlines and tabs inside
    /// strings (code in a `"code"` field), which JSON forbids. Objects are found by brace matching that respects strings and
    /// escapes; one that only parses once control characters inside its strings are escaped is returned escaped. The text is
    /// walked by characters, as Swift walks it.
    public static string? FirstJSONObject(string text)
    {
        var characters = Characters.Of(text);
        var searchFrom = 0;
        while (characters.IndexOf("{", searchFrom) is var start and >= 0)
        {
            if (MatchingBrace(characters, start) is { } end)
            {
                var candidate = string.Concat(characters.GetRange(start, end - start + 1));
                if (ParsesAsObject(candidate)) return candidate;
                var escaped = EscapingControlCharactersInStrings(candidate);
                if (escaped != candidate && ParsesAsObject(escaped)) return escaped;
            }
            searchFrom = start + 1;
        }
        return null;
    }

    private static bool ParsesAsObject(string text)
    {
        try
        {
            return JSONValue.Parse(text).ObjectValue is not null;
        }
        catch (JsonException)
        {
            return false;
        }
    }

    /// Decodes `T` from the first JSON object in `text`. Errors are `StructuredReplyError`s whose reason names the field, so a
    /// saved report error reads as something a person can act on rather than a decoder's dump.
    public static T Decode<T>(JsonTypeInfo<T> type, string text)
    {
        var name = typeof(T).Name;
        if (FirstJSONObject(text) is not { } @object) throw new StructuredReplyError.Undecodable(name, NoObjectReason);
        try
        {
            return JsonSerializer.Deserialize(@object, type) ?? throw new JsonException("null");
        }
        catch (SchemaMismatch mismatch)
        {
            throw new StructuredReplyError.Undecodable(name, mismatch.Description);
        }
        catch (JsonException error)
        {
            throw new StructuredReplyError.Undecodable(name, Describe(error));
        }
        catch (StructuredReplyError)
        {
            throw;
        }
        catch (Exception error)
        {
            throw new StructuredReplyError.Undecodable(name, error.Message);
        }
    }

    /// Decodes `T` from a completion, after reading its stop reason.
    ///
    /// A refusal is not decoded at all: the API says to discard a refusal's partial output. A reply cut off at the token limit
    /// that doesn't decode is reported as cut off, which is the cause; decoding the truncated text would instead blame whatever
    /// field it happens to lack. One that does decode is kept: a model without constrained decoding can close its JSON and run
    /// on until the limit.
    public static T Decode<T>(JsonTypeInfo<T> type, ChatCompletion completion)
    {
        var name = typeof(T).Name;
        if (completion.StopReason == ChatCompletion.StopReasonType.Refusal) throw new StructuredReplyError.Refused(name);
        try
        {
            return Decode(type, completion.Text);
        }
        catch (StructuredReplyError) when (completion.StopReason == ChatCompletion.StopReasonType.MaxTokens)
        {
            throw new StructuredReplyError.CutOff(name, completion.Usage.OutputTokens);
        }
    }

    internal const string NoObjectReason = "no JSON object in the reply";

    /// A decoding error as "path: what went wrong".
    internal static string Describe(JsonException error)
    {
        var path = LenientReader.PathOf(error.Path);
        var message = error.Message;
        var cut = message.IndexOf(" Path: ", StringComparison.Ordinal);
        if (cut >= 0) message = message[..cut];
        return path.Length == 0 ? message : $"{path}: {message}";
    }

    private static int? MatchingBrace(List<string> text, int start)
    {
        var depth = 0;
        var inString = false;
        var escaped = false;
        for (var i = start; i < text.Count; i++)
        {
            var c = text[i];
            if (inString)
            {
                if (escaped) escaped = false;
                else if (c == "\\") escaped = true;
                else if (c == "\"") inString = false;
            }
            else if (c == "\"") inString = true;
            else if (c == "{") depth += 1;
            else if (c == "}")
            {
                depth -= 1;
                if (depth == 0) return i;
            }
        }
        return null;
    }

    internal static string EscapingControlCharactersInStrings(string json)
    {
        var @out = new StringBuilder(json.Length);
        var inString = false;
        var escaped = false;
        foreach (var c in Characters.Of(json))
        {
            if (inString)
            {
                if (escaped)
                {
                    escaped = false;
                    @out.Append(c);
                    continue;
                }
                switch (c)
                {
                    case "\\": escaped = true; @out.Append(c); break;
                    case "\"": inString = false; @out.Append(c); break;
                    case "\n": @out.Append("\\n"); break;
                    case "\r": @out.Append("\\r"); break;
                    case "\t": @out.Append("\\t"); break;
                    default: @out.Append(c); break;
                }
            }
            else
            {
                if (c == "\"") inString = true;
                @out.Append(c);
            }
        }
        return @out.ToString();
    }
}

/// A model reply that should have been JSON of a known shape but wasn't. `Message` is the sentence a person reads;
/// `Description` the one a log keeps.
public abstract class StructuredReplyError : Exception
{
    private StructuredReplyError(string message) : base(message) { }

    public abstract string Description { get; }

    public sealed class Undecodable(string type, string reason) : StructuredReplyError(UndecodableMessage(type, reason))
    {
        public string Type { get; } = type;
        public string Reason { get; } = reason;
        public override string Description => $"The model's {Type} could not be decoded: {Reason}";
        public override bool Equals(object? obj) => obj is Undecodable o && o.Type == Type && o.Reason == Reason;
        public override int GetHashCode() => HashCode.Combine(Type, Reason);
    }

    /// The reply stopped at its output-token limit before its JSON was complete. `OutputTokens` is what the provider reported
    /// (0 when it reported nothing).
    public sealed class CutOff(string type, int outputTokens) : StructuredReplyError(CutOffMessage(type, outputTokens))
    {
        public string Type { get; } = type;
        public int OutputTokens { get; } = outputTokens;
        public override string Description => $"The model's {Type} was cut off at the token limit ({OutputTokens} output tokens)";
        public override bool Equals(object? obj) => obj is CutOff o && o.Type == Type && o.OutputTokens == OutputTokens;
        public override int GetHashCode() => HashCode.Combine(Type, OutputTokens);
    }

    /// The model declined (`stop_reason: refusal`); whatever streamed before is discarded unread.
    public sealed class Refused(string type) : StructuredReplyError(RefusedMessage(type))
    {
        public string Type { get; } = type;
        public override string Description => $"The model refused to write the {Type}";
        public override bool Equals(object? obj) => obj is Refused o && o.Type == Type;
        public override int GetHashCode() => Type.GetHashCode();
    }

    private static string UndecodableMessage(string type, string reason)
    {
        var who = Role(type);
        return reason == StructuredReply.NoObjectReason
            ? $"The {who} model's answer had no JSON object in it."
            : $"The {who} model's answer didn't match the schema: {reason}";
    }

    private static string CutOffMessage(string type, int outputTokens)
    {
        // Thinking counts toward the limit, so a lower effort leaves more of it for the answer.
        var when = outputTokens > 0 ? $"after {outputTokens} output tokens" : "at its output limit";
        return $"The {Role(type)} model's answer was cut off {when}, before it was complete. "
            + "A lower effort for that model in Settings leaves more room for the answer.";
    }

    private static string RefusedMessage(string type) =>
        $"The {Role(type)} model declined to answer (a refusal), so nothing it wrote was used. Trying again may work.";

    /// The model role that writes `type`, as a person would name it.
    internal static string Role(string type) => type switch
    {
        nameof(Notebook) => "thinker",
        nameof(Report) => "report",
        nameof(SimulatedCandidateReply) => "simulated candidate",
        _ => type,
    };
}

/// A reply that can't be read even leniently: the whole value is unusable. Its description ("summary: missing") becomes
/// `StructuredReplyError`'s reason.
internal sealed class SchemaMismatch(string path, string problem) : Exception(path.Length == 0 ? problem : $"{path}: {problem}")
{
    public string Path { get; } = path;
    public string Problem { get; } = problem;
    public string Description => Message;
}

// MARK: - Reading leniently

/// Collects the repairs made while reading one reply. A class so nested readers share it.
internal sealed class RepairLog
{
    public List<DecodingRepair> Repairs { get; } = [];

    public void Add(DecodingRepair.KindType kind, string path, string detail) => Repairs.Add(new DecodingRepair(kind, path, detail));
}

/// Reads one JSON object from a model's reply field by field, repairing what can be repaired and recording each repair.
///
/// The rules, which every type read this way follows:
/// - A field that is missing or of the wrong type takes a default, chosen so that the engine does nothing it wouldn't have done
///   without the field (no cut-in, no phase move, no hint). Optional fields that are missing are simply null.
/// - A list is read item by item; an item that can't be read is dropped, not the list.
/// - An enum value is matched exactly, then ignoring case and punctuation, then through the type's synonyms (`LenientEnum`).
///   Values that match nothing are not guessed at.
/// - Numbers may arrive as numeric strings; booleans as "true"/"yes"/1.
/// - Only a value missing the field the type can't do without throws (`SchemaMismatch`).
internal sealed class LenientReader
{
    public Dictionary<string, JSONValue> Fields { get; }
    public string Path { get; }
    public RepairLog Log { get; }

    /// A reader for the top level, which must be an object.
    public LenientReader(JSONValue root, RepairLog log)
        : this(root.ObjectValue ?? throw new SchemaMismatch("", "the reply isn't a JSON object"), "", log) { }

    private LenientReader(Dictionary<string, JSONValue> fields, string path, RepairLog log)
    {
        Fields = fields; Path = path; Log = log;
    }

    public string At(string key) => Path.Length == 0 ? key : $"{Path}.{key}";

    /// Whether `key` is present with a non-null value.
    public bool Has(string key) => Fields.TryGetValue(key, out var value) && value is not JSONValue.Null;

    private JSONValue? Value(string key) => Fields.TryGetValue(key, out var value) ? value : null;
    private JSONValue? NonNull(string key) => Value(key) is { } value and not JSONValue.Null ? value : null;

    // MARK: Strings

    /// A string the value can't do without.
    public string RequiredString(string key)
    {
        if (Value(key) is not { } value) throw new SchemaMismatch(At(key), "missing");
        return value.StringValue ?? throw new SchemaMismatch(At(key), $"not text ({Brief(value)})");
    }

    public string String(string key, string fallback = "")
    {
        if (Value(key) is not { } value)
        {
            Log.Add(DecodingRepair.KindType.Defaulted, At(key), "missing");
            return fallback;
        }
        if (value.StringValue is not { } text)
        {
            Log.Add(DecodingRepair.KindType.Defaulted, At(key), $"not text ({Brief(value)})");
            return fallback;
        }
        return text;
    }

    public string? OptionalString(string key)
    {
        if (NonNull(key) is not { } value) return null;
        if (value.StringValue is not { } text)
        {
            Log.Add(DecodingRepair.KindType.Defaulted, At(key), $"not text ({Brief(value)}), read as null");
            return null;
        }
        return text;
    }

    /// A list of strings; anything else in it is dropped.
    public List<string> Strings(string key) =>
        List(key, (item, path) => item.StringValue ?? throw new SchemaMismatch(path, $"not text ({Brief(item)})"));

    // MARK: Numbers and booleans

    public double? Double(string key)
    {
        if (NonNull(key) is not { } value) return null;
        if (value.DoubleValue is { } number) return number;
        if (value.StringValue is { } text && ParseDouble(TrimSpaces(text)) is { } parsed)
        {
            Log.Add(DecodingRepair.KindType.Mapped, At(key), $"\"{text}\" read as {SwiftDouble.Description(parsed)}");
            return parsed;
        }
        Log.Add(DecodingRepair.KindType.Defaulted, At(key), $"not a number ({Brief(value)})");
        return null;
    }

    public double Double(string key, double fallback)
    {
        if (!Has(key))
        {
            Log.Add(DecodingRepair.KindType.Defaulted, At(key), $"missing, read as {SwiftDouble.Description(fallback)}");
            return fallback;
        }
        return Double(key) ?? fallback;
    }

    /// A confidence from 0 to 1. A value over 1 and up to 100 is read as a percentage (`85` → 0.85): clamping it to 1 would turn
    /// a model's "85%" into certainty, and the engine interrupts the candidate on confidence. Anything else out of range counts
    /// as 0.
    public double Confidence(string key)
    {
        if (!Has(key))
        {
            Log.Add(DecodingRepair.KindType.Defaulted, At(key), "missing, read as 0");
            return 0;
        }
        if (Double(key) is not { } value) return 0;
        if (value is >= 0 and <= 1) return value;
        if (value > 1 && value <= 100)
        {
            Log.Add(DecodingRepair.KindType.Mapped, At(key),
                $"{SwiftDouble.Description(value)} read as a percentage, {SwiftDouble.Description(value / 100)}");
            return value / 100;
        }
        Log.Add(DecodingRepair.KindType.Defaulted, At(key), $"{SwiftDouble.Description(value)} is out of range, read as 0");
        return 0;
    }

    public int? Int(string key)
    {
        if (NonNull(key) is not { } value) return null;
        if (value.IntValue is { } number) return (int)Math.Clamp(number, int.MinValue, int.MaxValue);
        if (value.StringValue is { } text
            && int.TryParse(TrimSpaces(text), NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var parsed))
        {
            Log.Add(DecodingRepair.KindType.Mapped, At(key), $"\"{text}\" read as {parsed}");
            return parsed;
        }
        Log.Add(DecodingRepair.KindType.Defaulted, At(key), $"not a whole number ({Brief(value)})");
        return null;
    }

    public int Int(string key, int fallback)
    {
        if (!Has(key))
        {
            Log.Add(DecodingRepair.KindType.Defaulted, At(key), $"missing, read as {fallback}");
            return fallback;
        }
        return Int(key) ?? fallback;
    }

    public bool Bool(string key, bool fallback)
    {
        if (NonNull(key) is not { } value)
        {
            Log.Add(DecodingRepair.KindType.Defaulted, At(key), $"missing, read as {Text(fallback)}");
            return fallback;
        }
        if (value.BoolValue is { } flag) return flag;
        if (value.IntValue is { } number && (number == 0 || number == 1))
        {
            Log.Add(DecodingRepair.KindType.Mapped, At(key), $"{number} read as {Text(number == 1)}");
            return number == 1;
        }
        if (value.StringValue is { } text)
        {
            switch (TrimSpaces(text).ToLowerInvariant())
            {
                case "true" or "yes":
                    Log.Add(DecodingRepair.KindType.Mapped, At(key), $"\"{text}\" read as true");
                    return true;
                case "false" or "no":
                    Log.Add(DecodingRepair.KindType.Mapped, At(key), $"\"{text}\" read as false");
                    return false;
            }
        }
        Log.Add(DecodingRepair.KindType.Defaulted, At(key), $"not true or false ({Brief(value)}), read as {Text(fallback)}");
        return fallback;
    }

    private static string Text(bool value) => value ? "true" : "false";

    /// Swift's `trimmingCharacters(in: .whitespaces)`: spaces and tabs, not line breaks.
    private static string TrimSpaces(string text) => text.Trim(' ', '\t', ' ', ' ', ' ', ' ', ' ', ' ',
        ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', '　');

    /// Swift's `Double(text)`: a decimal number, or nil.
    private static double? ParseDouble(string text) =>
        text.Length > 0 && double.TryParse(text, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint | NumberStyles.AllowExponent,
            CultureInfo.InvariantCulture, out var value) ? value : null;

    // MARK: Enums

    public E RequiredEnumeration<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicFields)] E>(string key)
        where E : struct, Enum => RequiredEnumerationMatch<E>(key).Value;

    /// The case and whether the model wrote its raw value exactly, for a caller that has to choose between an exact entry and a
    /// mapped one.
    public (E Value, bool Exact) RequiredEnumerationMatch<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicFields)] E>(string key)
        where E : struct, Enum
    {
        if (NonNull(key) is not { } value) throw new SchemaMismatch(At(key), "missing");
        if (value.StringValue is not { } text) throw new SchemaMismatch(At(key), $"not text ({Brief(value)})");
        if (LenientEnum.LenientMatch<E>(text) is not { } match)
        {
            throw new SchemaMismatch(At(key), $"\"{text}\" isn't one of {string.Join(", ", RawEnum.AllCases<E>().Select(RawEnum.Of))}");
        }
        if (!match.Exact) Log.Add(DecodingRepair.KindType.Mapped, At(key), $"\"{text}\" read as {RawEnum.Of(match.Value)}");
        return match;
    }

    public E Enumeration<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicFields)] E>(string key, E fallback)
        where E : struct, Enum
    {
        if (!Has(key))
        {
            Log.Add(DecodingRepair.KindType.Defaulted, At(key), $"missing, read as {RawEnum.Of(fallback)}");
            return fallback;
        }
        try
        {
            return RequiredEnumeration<E>(key);
        }
        catch (SchemaMismatch mismatch)
        {
            Log.Add(DecodingRepair.KindType.Defaulted, mismatch.Path, $"{mismatch.Problem}; read as {RawEnum.Of(fallback)}");
            return fallback;
        }
    }

    /// A nullable enum: null or missing is null; an unreadable value is null too, recorded. `allowed` narrows the valid cases (a
    /// schema enum that is a subset of the C# type).
    public E? OptionalEnumeration<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicFields)] E>(string key, IReadOnlyList<E>? allowed = null)
        where E : struct, Enum
    {
        if (!Has(key)) return null;
        try
        {
            var value = RequiredEnumeration<E>(key);
            if (allowed is not null && !allowed.Contains(value))
            {
                Log.Add(DecodingRepair.KindType.Defaulted, At(key), $"{RawEnum.Of(value)} isn't allowed here, read as null");
                return null;
            }
            return value;
        }
        catch (SchemaMismatch mismatch)
        {
            Log.Add(DecodingRepair.KindType.Defaulted, mismatch.Path, $"{mismatch.Problem}; read as null");
            return null;
        }
    }

    // MARK: Objects and lists

    /// A nested object read with `read`; missing, not an object, or unreadable → `fallback`.
    public T Object<T>(string key, Func<T> fallback, Func<LenientReader, T> read)
    {
        if (NonNull(key) is not { } value)
        {
            Log.Add(DecodingRepair.KindType.Defaulted, At(key), "missing, left empty");
            return fallback();
        }
        if (value.ObjectValue is not { } nested)
        {
            Log.Add(DecodingRepair.KindType.Defaulted, At(key), $"not an object ({Brief(value)}), left empty");
            return fallback();
        }
        try
        {
            return read(new LenientReader(nested, At(key), Log));
        }
        catch (SchemaMismatch mismatch)
        {
            Log.Add(DecodingRepair.KindType.Defaulted, At(key), $"unreadable ({mismatch.Description}), left empty");
            return fallback();
        }
        catch (Exception)
        {
            Log.Add(DecodingRepair.KindType.Defaulted, At(key), "unreadable, left empty");
            return fallback();
        }
    }

    /// A list of objects, each read with `read`; items that fail are dropped and recorded.
    public List<T> Objects<T>(string key, Func<LenientReader, T> read) =>
        List(key, (item, path) =>
        {
            if (item.ObjectValue is not { } nested) throw new SchemaMismatch(path, $"not an object ({Brief(item)})");
            return read(new LenientReader(nested, path, Log));
        });

    private List<T> List<T>(string key, Func<JSONValue, string, T> read)
    {
        if (NonNull(key) is not { } value)
        {
            Log.Add(DecodingRepair.KindType.Defaulted, At(key), "missing, read as an empty list");
            return [];
        }
        if (value.ArrayValue is not { } items)
        {
            Log.Add(DecodingRepair.KindType.Defaulted, At(key), $"not a list ({Brief(value)}), read as empty");
            return [];
        }
        var result = new List<T>();
        for (var index = 0; index < items.Count; index++)
        {
            var path = $"{At(key)}[{index}]";
            try
            {
                result.Add(read(items[index], path));
            }
            catch (SchemaMismatch mismatch)
            {
                Log.Add(DecodingRepair.KindType.Dropped, path, mismatch.Path == path ? mismatch.Problem : mismatch.Description);
            }
            catch (Exception error)
            {
                Log.Add(DecodingRepair.KindType.Dropped, path, error.Message);
            }
        }
        return result;
    }

    // MARK: Helpers

    /// A short description of a value for a repair note.
    public static string Brief(JSONValue value) => value switch
    {
        JSONValue.Null => "null",
        JSONValue.Bool b => Text(b.Value),
        JSONValue.Int i => i.Value.ToString(CultureInfo.InvariantCulture),
        JSONValue.Double d => SwiftDouble.Description(d.Value),
        JSONValue.String s => $"\"{(Characters.Count(s.Value) > 40 ? Characters.Prefix(s.Value, 40) + "…" : s.Value)}\"",
        JSONValue.Array a => $"a list of {a.Value.Count}",
        _ => "an object",
    };

    /// A decoder's path as "a.b[2].c": Swift builds it from a coding path, C# from `JsonException.Path` (`$.a.b[2].c`).
    public static string PathOf(string? jsonPath)
    {
        if (string.IsNullOrEmpty(jsonPath)) return "";
        var path = jsonPath.StartsWith('$') ? jsonPath[1..] : jsonPath;
        return path.StartsWith('.') ? path[1..] : path;
    }

    // MARK: Saved repairs

    /// The key under which `decodingRepairs` is saved. Not in any schema: models never write it.
    public const string DecodingRepairsKey = "decodingRepairs";

    /// Saved repairs travel with the value; this reads them back (our own writes, so strictly).
    public List<DecodingRepair> SavedRepairs()
    {
        if (Value(DecodingRepairsKey) is not { } value) return [];
        try
        {
            var data = JsonSerializer.SerializeToUtf8Bytes(value, CoreJson.Default.JSONValue);
            return JsonSerializer.Deserialize(data, CoreJson.Default.ListDecodingRepair) ?? [];
        }
        catch (Exception)
        {
            return [];
        }
    }
}

// MARK: - Near-miss enum values

/// An enum a model writes as a string, with the near misses it may be read from. The synonyms of each are in `LenientEnums`.
internal static class LenientEnum
{
    /// The case `text` names: exactly, then ignoring case, spaces and punctuation, then by synonym. `Exact` is false when it took
    /// more than the raw value.
    public static (E Value, bool Exact)? LenientMatch<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicFields)] E>(string text)
        where E : struct, Enum
    {
        if (RawEnum.Parse<E>(text) is { } exact) return (exact, true);
        var key = LenientKey(text);
        foreach (var c in RawEnum.AllCases<E>())
        {
            if (LenientKey(RawEnum.Of(c)) == key) return (c, false);
        }
        if (LenientEnums.Synonyms<E>().TryGetValue(key, out var synonym)) return (synonym, false);
        return null;
    }

    /// Lowercase letters and digits only: "Strong Hire", "strong_hire" and "STRONG-HIRE" all become "stronghire".
    public static string LenientKey(string text)
    {
        var sb = new StringBuilder();
        foreach (var rune in text.ToLowerInvariant().EnumerateRunes())
        {
            // Swift's `CharacterSet.alphanumerics`: letters, marks and numbers.
            var category = Rune.GetUnicodeCategory(rune);
            if (category is >= UnicodeCategory.UppercaseLetter and <= UnicodeCategory.OtherNumber) sb.Append(rune.ToString());
        }
        return sb.ToString();
    }
}
