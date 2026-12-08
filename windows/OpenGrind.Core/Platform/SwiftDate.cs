using System.Text.Json;
using System.Text.Json.Serialization;

namespace OpenGrind.Core;

/// A `Date` as Swift's default `JSONEncoder` writes it: seconds since 1 Jan 2001 UTC, as a number. Put
/// `[JsonConverter(typeof(SwiftDate))]` on each `DateTimeOffset` property whose Swift twin is a `Date` coded with the default
/// strategy, so files stay readable by both apps.
public sealed class SwiftDate : JsonConverter<DateTimeOffset>
{
    public static readonly DateTimeOffset ReferenceDate = new(2001, 1, 1, 0, 0, 0, TimeSpan.Zero);

    public static double Seconds(DateTimeOffset date) => (date - ReferenceDate).TotalSeconds;
    public static DateTimeOffset FromSeconds(double seconds) => ReferenceDate + TimeSpan.FromSeconds(seconds);

    public override DateTimeOffset Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        FromSeconds(reader.GetDouble());

    public override void Write(Utf8JsonWriter writer, DateTimeOffset value, JsonSerializerOptions options) =>
        writer.WriteNumberValue(Seconds(value));
}
