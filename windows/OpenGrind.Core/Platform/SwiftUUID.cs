using System.Text.Json;
using System.Text.Json.Serialization;

namespace OpenGrind.Core;

/// A `UUID` as Swift writes it: upper-case hex with dashes. Put `[JsonConverter(typeof(SwiftUUID))]` on each `Guid` property.
public sealed class SwiftUUID : JsonConverter<Guid>
{
    public override Guid Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        Guid.TryParseExact(reader.GetString(), "D", out var id) ? id : throw new JsonException("not a UUID");

    public override void Write(Utf8JsonWriter writer, Guid value, JsonSerializerOptions options) =>
        writer.WriteStringValue(Text(value));

    /// `uuid.uuidString`.
    public static string Text(Guid id) => id.ToString("D").ToUpperInvariant();
}
