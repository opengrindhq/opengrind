using System.Text.Json;
using System.Text.Json.Serialization.Metadata;

namespace OpenGrind.Core;

/// Reads and writes an enum with payloads in the shape Swift's synthesized `Codable` gives it: `{"case":{"label":value}}`, with
/// `_0`, `_1` for unlabelled payloads and `{}` for a case with none. A nil optional payload is left out, as Swift leaves it out.
/// The `Coding` converter of each such type uses these.
internal static class SwiftEnum
{
    /// The one key of the outer object and its payload object. Swift refuses an object with more or fewer keys than one.
    public static (string Case, JsonElement Payload) ReadCase(ref Utf8JsonReader reader, string type)
    {
        using var document = JsonDocument.ParseValue(ref reader);
        var root = document.RootElement;
        if (root.ValueKind != JsonValueKind.Object) throw new JsonException($"{type}: expected an object");
        var members = root.EnumerateObject().ToList();
        if (members.Count != 1) throw new JsonException($"{type}: invalid number of keys found, expected one");
        var payload = members[0].Value;
        if (payload.ValueKind != JsonValueKind.Object) throw new JsonException($"{type}.{members[0].Name}: expected an object");
        return (members[0].Name, payload.Clone());
    }

    public static JsonException UnknownCase(string type, string name) => new($"{type}: unknown case {name}");

    private static JsonTypeInfo<T> Info<T>(JsonSerializerOptions options) => (JsonTypeInfo<T>)options.GetTypeInfo(typeof(T));

    /// A payload Swift requires.
    public static T Get<T>(JsonElement payload, string key, JsonSerializerOptions options)
    {
        if (!payload.TryGetProperty(key, out var value)) throw new JsonException($"missing key {key}");
        if (value.ValueKind == JsonValueKind.Null) throw new JsonException($"{key} is null");
        return value.Deserialize(Info<T>(options))!;
    }

    /// A required payload whose type reads a JSON null itself (`JSONValue` reads it as `.null`).
    public static T GetNullable<T>(JsonElement payload, string key, JsonSerializerOptions options)
    {
        if (!payload.TryGetProperty(key, out var value)) throw new JsonException($"missing key {key}");
        return value.Deserialize(Info<T>(options)) ?? throw new JsonException($"{key} is null");
    }

    /// An optional payload of a reference type: missing or null is null.
    public static T? Optional<T>(JsonElement payload, string key, JsonSerializerOptions options) where T : class =>
        payload.TryGetProperty(key, out var value) && value.ValueKind != JsonValueKind.Null ? value.Deserialize(Info<T>(options)) : null;

    /// An optional payload of a value type: missing or null is null.
    public static T? OptionalValue<T>(JsonElement payload, string key, JsonSerializerOptions options) where T : struct =>
        payload.TryGetProperty(key, out var value) && value.ValueKind != JsonValueKind.Null ? value.Deserialize(Info<T>(options)) : null;

    /// Starts `{"case":{` ; end it with `End`.
    public static void Begin(Utf8JsonWriter writer, string name)
    {
        writer.WriteStartObject();
        writer.WritePropertyName(name);
        writer.WriteStartObject();
    }

    public static void End(Utf8JsonWriter writer)
    {
        writer.WriteEndObject();
        writer.WriteEndObject();
    }

    /// `{"case":{}}`.
    public static void Bare(Utf8JsonWriter writer, string name)
    {
        Begin(writer, name);
        End(writer);
    }

    /// A whole value, through its registered type.
    public static void Write<T>(Utf8JsonWriter writer, T value, JsonSerializerOptions options) =>
        JsonSerializer.Serialize(writer, value, Info<T>(options));

    public static void Field<T>(Utf8JsonWriter writer, string key, T value, JsonSerializerOptions options)
    {
        if (value is null) return;
        writer.WritePropertyName(key);
        JsonSerializer.Serialize(writer, value, Info<T>(options));
    }
}
