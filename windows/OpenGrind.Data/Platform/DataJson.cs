using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace OpenGrind.Data;

/// Every type OpenGrind.Data reads or writes as JSON, for source generation (Native AOT). The settings are those of Swift's
/// synthesized `Codable`, as in the Core's `CoreJson` (docs/two-apps.md).
[JsonSourceGenerationOptions(
    PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase,
    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    RespectNullableAnnotations = true,
    RespectRequiredConstructorParameters = true,
    NumberHandling = JsonNumberHandling.Strict)]
[JsonSerializable(typeof(SyncState))]
[JsonSerializable(typeof(LaunchGuard.State))]
[JsonSerializable(typeof(TestsCache.Policy))]
[JsonSerializable(typeof(ServerConfig.File))]
[JsonSerializable(typeof(PointerVerifier.Envelope))]
[JsonSerializable(typeof(PointerPayload))]
[JsonSerializable(typeof(JsonElement))]
internal sealed partial class DataJson : JsonSerializerContext;

/// A `Date` coded with `.iso8601`: `2026-11-08T10:00:00Z`, whole seconds, UTC.
public sealed class Iso8601Date : JsonConverter<DateTimeOffset>
{
    public override DateTimeOffset Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var text = reader.GetString() ?? throw new JsonException("Expected date string to be ISO8601-formatted.");
        return DateTimeOffset.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal, out var date) && text.EndsWith('Z')
            ? date
            : throw new JsonException("Expected date string to be ISO8601-formatted.");
    }

    public override void Write(Utf8JsonWriter writer, DateTimeOffset value, JsonSerializerOptions options) =>
        writer.WriteStringValue(value.ToUniversalTime().ToString("yyyy-MM-dd'T'HH:mm:ss'Z'", CultureInfo.InvariantCulture));
}

/// `Data.write(to:options: .atomic)`: written beside the file, then moved over it.
internal static class AtomicFile
{
    public static void Write(string path, byte[] bytes)
    {
        var temporary = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
        File.WriteAllBytes(temporary, bytes);
        try { File.Move(temporary, path, overwrite: true); }
        catch
        {
            try { File.Delete(temporary); } catch { }
            throw;
        }
    }
}
