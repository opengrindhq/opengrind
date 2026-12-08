using System.Text.Json;
using System.Text.Json.Serialization;

namespace OpenGrind.Core;

/// One question's facts, as `formats/board.schema.json` facts gives them, for the session sheet. jobs/build works
/// them out once per question; the sheet reads them and nothing else about the question. Kept as the JSON came, so a field the
/// sheet does not read travels unchanged.
[JsonConverter(typeof(Coding))]
public sealed record SheetFacts
{
    public JSONValue Json { get; set; }

    public SheetFacts(JSONValue json)
    {
        Json = json;
    }

    /// What the question has (facts.has): the second input of the rights, with the room.
    [JsonIgnore]
    public BoardHas Has
    {
        get
        {
            var has = Json["has"];
            return new BoardHas(
                tests: has?["tests"]?.BoolValue ?? false, estimates: has?["estimates"]?.BoolValue ?? false,
                figures: has?["figures"]?.BoolValue ?? false, stages: has?["stages"]?.BoolValue ?? false);
        }
    }

    /// Reads and writes the JSON as it is, as Swift's `init(from:)` and `encode(to:)` do.
    public sealed class Coding : JsonConverter<SheetFacts>
    {
        public override bool HandleNull => true;

        public override SheetFacts Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
            new(JsonSerializer.Deserialize(ref reader, CoreJson.Default.JSONValue) ?? JSONValue.NullValue);

        public override void Write(Utf8JsonWriter writer, SheetFacts value, JsonSerializerOptions options) =>
            JsonSerializer.Serialize(writer, value.Json, CoreJson.Default.JSONValue);
    }
}
