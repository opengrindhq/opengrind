using System.Globalization;
using System.Numerics;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace OpenGrind.Core;

/// A JSON value that keeps integers and floating-point numbers apart, so test arguments like `[1, 2, 3]` round-trip as integers
/// for typed languages.
///
/// Decoding follows Swift's `JSONDecoder` on every path: `true` and `false` are `Bool`, never numbers; a number whose exact value
/// is a whole number that fits a `long` is `Int` (`3.0` and `1e2` included), any other number `Double`; a number too big for a
/// double is an error. Equality is by value, as Swift's `Hashable` is: a list by its items in order, an object by its keys.
[JsonConverter(typeof(Coding))]
public abstract record JSONValue
{
    private JSONValue() { }

    public sealed record Null() : JSONValue;
    public sealed record Bool(bool Value) : JSONValue;
    public sealed record Int(long Value) : JSONValue;
    public sealed record Double(double Value) : JSONValue;
    public sealed record String(string Value) : JSONValue;

    public sealed record Array(List<JSONValue> Value) : JSONValue
    {
        public bool Equals(Array? other) => other is not null && Value.SequenceEqual(other.Value);

        public override int GetHashCode()
        {
            var hash = new HashCode();
            foreach (var item in Value) hash.Add(item);
            return hash.ToHashCode();
        }
    }

    public sealed record Object(Dictionary<string, JSONValue> Value) : JSONValue
    {
        public bool Equals(Object? other) =>
            other is not null && Value.Count == other.Value.Count
            && Value.All(pair => other.Value.TryGetValue(pair.Key, out var value) && pair.Value.Equals(value));

        public override int GetHashCode()
        {
            // Order-free, as a dictionary is.
            var hash = Value.Count;
            foreach (var (key, value) in Value) hash ^= HashCode.Combine(key, value);
            return hash;
        }
    }

    /// `.null`.
    public static readonly JSONValue NullValue = new Null();

    // Swift's literals (`"x"`, `1`, `true`, `[...]`, `[:]`, `2.5`) as conversions.
    public static implicit operator JSONValue(string value) => new String(value);
    public static implicit operator JSONValue(long value) => new Int(value);
    public static implicit operator JSONValue(int value) => new Int(value);
    public static implicit operator JSONValue(bool value) => new Bool(value);
    public static implicit operator JSONValue(double value) => new Double(value);
    public static implicit operator JSONValue(List<JSONValue> value) => new Array(value);
    public static implicit operator JSONValue(Dictionary<string, JSONValue> value) => new Object(value);

    /// Parses JSON text. Numbers without a fraction or exponent become `Int`.
    public static JSONValue Parse(string text) => Parse(Encoding.UTF8.GetBytes(text));

    /// Parses JSON bytes, with the result and the error for bad input exactly as decoding a `JSONValue` gives them.
    public static JSONValue Parse(byte[] data) => Decode(CoreJson.Default.JSONValue, data);

    /// Decodes `type`; every `JSONValue` inside it is read as `Parse` reads it. Errors are `JsonException`s.
    /// (Swift's version shares one `JSONSerialization` pass for speed: a Foundation trick the reader here doesn't need.)
    public static T Decode<T>(JsonTypeInfo<T> type, byte[] data)
    {
        // Swift's decoder skips a byte-order mark.
        ReadOnlySpan<byte> span = data;
        if (span.StartsWith((ReadOnlySpan<byte>)[0xEF, 0xBB, 0xBF])) span = span[3..];
        return JsonSerializer.Deserialize(span, type) ?? throw new JsonException("null is not a value of this type");
    }

    /// `decode(_:from:using:)`: the same with the caller's settings.
    public static T Decode<T>(byte[] data, JsonSerializerOptions options) => Decode((JsonTypeInfo<T>)options.GetTypeInfo(typeof(T)), data);

    /// Compact, key-sorted JSON text, as Swift's `JSONEncoder` writes it with sorted keys and slashes unescaped. Stable, so it
    /// is safe inside cached prompt prefixes.
    public string CompactText
    {
        get
        {
            var sb = new StringBuilder();
            Write(sb, this);
            return sb.ToString();
        }
    }

    /// Any value as compact, key-sorted JSON text, the way Swift's `JSONEncoder` with `.sortedKeys` and `.withoutEscapingSlashes`
    /// writes it: encoded, read back as a `JSONValue`, and written by `CompactText`.
    internal static string SortedCompactText<T>(T value, JsonTypeInfo<T> type) =>
        Parse(JsonSerializer.SerializeToUtf8Bytes(value, type)).CompactText;

    public JSONValue? this[string key] => this is Object o && o.Value.TryGetValue(key, out var value) ? value : null;

    public string? StringValue => this is String s ? s.Value : null;
    public List<JSONValue>? ArrayValue => this is Array a ? a.Value : null;
    public Dictionary<string, JSONValue>? ObjectValue => this is Object o ? o.Value : null;

    public long? IntValue => this switch
    {
        Int i => i.Value,
        Double d when Math.Round(d.Value, MidpointRounding.AwayFromZero) == d.Value && d.Value >= long.MinValue && d.Value < 9.2233720368547758E18 => (long)d.Value,
        _ => null,
    };

    public double? DoubleValue => this switch
    {
        Int i => i.Value,
        Double d => d.Value,
        _ => null,
    };

    public bool? BoolValue => this is Bool b ? b.Value : null;

    // MARK: Writing

    private static void Write(StringBuilder sb, JSONValue value)
    {
        switch (value)
        {
            case Null: sb.Append("null"); break;
            case Bool b: sb.Append(b.Value ? "true" : "false"); break;
            case Int i: sb.Append(i.Value.ToString(CultureInfo.InvariantCulture)); break;
            case Double d: sb.Append(SwiftDouble.Json(d.Value)); break;
            case String s: WriteString(sb, s.Value); break;
            case Array a:
                sb.Append('[');
                for (var k = 0; k < a.Value.Count; k++)
                {
                    if (k > 0) sb.Append(',');
                    Write(sb, a.Value[k]);
                }
                sb.Append(']');
                break;
            case Object o:
                sb.Append('{');
                var first = true;
                foreach (var key in o.Value.Keys.Order(StringComparer.Ordinal))
                {
                    if (!first) sb.Append(',');
                    first = false;
                    WriteString(sb, key);
                    sb.Append(':');
                    Write(sb, o.Value[key]);
                }
                sb.Append('}');
                break;
        }
    }

    /// A string as Swift's `JSONEncoder` writes it: only the quote, the backslash and control characters are escaped.
    internal static void WriteString(StringBuilder sb, string text)
    {
        sb.Append('"');
        foreach (var c in text)
        {
            switch (c)
            {
                case '"': sb.Append("\\\""); break;
                case '\\': sb.Append("\\\\"); break;
                case '\n': sb.Append("\\n"); break;
                case '\r': sb.Append("\\r"); break;
                case '\t': sb.Append("\\t"); break;
                case '\b': sb.Append("\\b"); break;
                case '\f': sb.Append("\\f"); break;
                default:
                    if (c < 0x20) sb.Append("\\u00").Append(((int)c).ToString("x2", CultureInfo.InvariantCulture));
                    else sb.Append(c);
                    break;
            }
        }
        sb.Append('"');
    }

    // MARK: Reading

    /// Swift's `JSONDecoder` refuses documents nested deeper than this.
    internal const int MaxDepth = 512;

    /// Doubles below this are exact integers or not integers at all.
    private const double ExactDoubleLimit = 9007199254740992.0;

    /// Reads and writes a `JSONValue`. Reading walks the value with a stack of its own rather than recursing, so a value nested
    /// as deep as Swift allows reads on any thread.
    public sealed class Coding : JsonConverter<JSONValue>
    {
        public override bool HandleNull => true;

        public override JSONValue Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            var open = new Stack<(List<JSONValue>? Items, Dictionary<string, JSONValue>? Fields, string? Key)>();
            string? pendingKey = null;
            while (true)
            {
                JSONValue? finished = null;
                switch (reader.TokenType)
                {
                    case JsonTokenType.StartArray:
                        if (open.Count >= MaxDepth) throw new JsonException($"The JSON is nested deeper than {MaxDepth} levels.");
                        open.Push((new List<JSONValue>(), null, pendingKey));
                        pendingKey = null;
                        break;
                    case JsonTokenType.StartObject:
                        if (open.Count >= MaxDepth) throw new JsonException($"The JSON is nested deeper than {MaxDepth} levels.");
                        open.Push((null, new Dictionary<string, JSONValue>(), pendingKey));
                        pendingKey = null;
                        break;
                    case JsonTokenType.PropertyName:
                        pendingKey = reader.GetString();
                        break;
                    case JsonTokenType.EndArray:
                    case JsonTokenType.EndObject:
                        var done = open.Pop();
                        pendingKey = done.Key;
                        finished = done.Items is not null ? new Array(done.Items) : new Object(done.Fields!);
                        break;
                    case JsonTokenType.Null: finished = NullValue; break;
                    case JsonTokenType.True: finished = new Bool(true); break;
                    case JsonTokenType.False: finished = new Bool(false); break;
                    case JsonTokenType.String: finished = new String(ReadString(ref reader)); break;
                    case JsonTokenType.Number: finished = Number(ref reader); break;
                    default: throw new JsonException($"Unsupported JSON value ({reader.TokenType}).");
                }
                if (finished is not null)
                {
                    if (open.Count == 0) return finished;
                    var top = open.Peek();
                    if (top.Items is not null) top.Items.Add(finished);
                    // A key given twice keeps its first value, as Swift's decoder does.
                    else top.Fields!.TryAdd(pendingKey!, finished);
                    pendingKey = null;
                }
                if (!reader.Read()) throw new JsonException("The JSON ended inside a value.");
            }
        }

        private static string ReadString(ref Utf8JsonReader reader)
        {
            try
            {
                return reader.GetString()!;
            }
            catch (InvalidOperationException error)
            {
                // A lone surrogate escape (`"\ud800"`): Swift refuses it too.
                throw new JsonException("The string isn't valid Unicode.", error);
            }
        }

        public override void Write(Utf8JsonWriter writer, JSONValue value, JsonSerializerOptions options)
        {
            switch (value)
            {
                case Null: writer.WriteNullValue(); break;
                case Bool b: writer.WriteBooleanValue(b.Value); break;
                case Int i: writer.WriteNumberValue(i.Value); break;
                case Double d: writer.WriteNumberValue(d.Value); break;
                case String s: writer.WriteStringValue(s.Value); break;
                case Array a:
                    writer.WriteStartArray();
                    foreach (var item in a.Value) Write(writer, item, options);
                    writer.WriteEndArray();
                    break;
                case Object o:
                    writer.WriteStartObject();
                    foreach (var (key, item) in o.Value)
                    {
                        writer.WritePropertyName(key);
                        Write(writer, item, options);
                    }
                    writer.WriteEndObject();
                    break;
            }
        }
    }

    /// For a `JSONValue?` property: JSON `null` is no value, as Swift's `decodeIfPresent` reads it, where a `JSONValue` property
    /// (and an item of a list) reads it as `Null`. Put `[JsonConverter(typeof(JSONValue.OptionalCoding))]` on each one.
    public sealed class OptionalCoding : JsonConverter<JSONValue?>
    {
        private static readonly Coding Inner = new();

        public override JSONValue? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
            reader.TokenType == JsonTokenType.Null ? null : Inner.Read(ref reader, typeToConvert, options);

        public override void Write(Utf8JsonWriter writer, JSONValue? value, JsonSerializerOptions options)
        {
            if (value is null) writer.WriteNullValue();
            else Inner.Write(writer, value, options);
        }
    }

    /// A number as Swift's decoder reads it: a whole number that fits a `long` exactly is `Int`, any other `Double`, and one
    /// too big for a double an error.
    private static JSONValue Number(ref Utf8JsonReader reader)
    {
        var text = reader.HasValueSequence
            ? Encoding.UTF8.GetString(reader.ValueSequence)
            : Encoding.UTF8.GetString(reader.ValueSpan);
        var plain = text.IndexOfAny(['.', 'e', 'E']) < 0;
        if (plain && long.TryParse(text, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var whole)) return new Int(whole);
        var d = double.Parse(text, NumberStyles.Float, CultureInfo.InvariantCulture);
        if (double.IsInfinity(d)) throw new JsonException($"The number {text} is too big for a double.");
        if (plain) return new Double(d);
        if (Math.Abs(d) < ExactDoubleLimit) return d == Math.Floor(d) ? new Int((long)d) : new Double(d);
        // Past 2^53 every double is whole and has lost the last places. Swift reads the text's whole part exactly when its
        // digits, without leading and trailing zeros, fit an unsigned 64-bit number and the whole part fits a `long`
        // (`21675038554036212.28` is 21675038554036212); otherwise the double (`818151339499978848.689`). The recorded
        // fixture holds four thousand such numbers.
        return WholePart(text) is { } exact ? new Int(exact) : new Double(d);
    }

    /// The whole part of the number the text writes, cut toward zero, when it fits a `long`.
    private static long? WholePart(string text)
    {
        var e = text.IndexOfAny(['e', 'E']);
        var mantissa = e >= 0 ? text[..e] : text;
        var exponent = e >= 0 ? int.Parse(text[(e + 1)..], NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture) : 0;
        var negative = mantissa.StartsWith('-');
        if (negative) mantissa = mantissa[1..];
        var point = mantissa.IndexOf('.');
        if (point >= 0)
        {
            exponent -= mantissa.Length - point - 1;
            mantissa = mantissa.Remove(point, 1);
        }
        var value = BigInteger.Parse(mantissa, CultureInfo.InvariantCulture);
        var digits = value;
        while (!digits.IsZero && (digits % 10).IsZero) digits /= 10;
        if (digits > ulong.MaxValue) return null;
        if (exponent < 0)
        {
            if (-exponent > 400) return 0;
            value /= BigInteger.Pow(10, -exponent);
        }
        else if (exponent > 0)
        {
            if (exponent > 40) return null;
            value *= BigInteger.Pow(10, exponent);
        }
        if (negative) value = -value;
        return value >= long.MinValue && value <= long.MaxValue ? (long)value : null;
    }
}
