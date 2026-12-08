using System.Text.Json;
using System.Text.Json.Serialization;

namespace OpenGrind.Core;

/// The optional `board` key of a question's page (`formats/board.schema.json` boardData): the facts the
/// session sheet is rendered from, the question's figures converted to format 1, the values the estimate evaluator worked out and
/// the stored runs a lesson walks. The app never reads a figure or a trace; it passes these to the page as JSON.
[JsonConverter(typeof(Coding))]
public sealed record BoardData
{
    public JSONValue Facts { get; set; }
    public List<JSONValue> Figures { get; set; }
    /// `{"estimates": {id: number or text}, "estimateTexts": {id: text}}`, or empty: numbers for charts, texts for words.
    public JSONValue Values { get; set; }
    /// The stored runs (`formats/board.schema.json` run), as the page's `board.runs` holds them.
    public List<JSONValue> Runs { get; set; }

    public BoardData(JSONValue facts, List<JSONValue>? figures = null, JSONValue? values = null, List<JSONValue>? runs = null)
    {
        Facts = facts; Figures = figures ?? []; Values = values ?? EmptyObject; Runs = runs ?? [];
    }

    /// The format of the board data this build reads.
    public const int Format = 1;

    private static JSONValue EmptyObject => new JSONValue.Object([]);

    private static bool IsEmptyObject(JSONValue value) => value is JSONValue.Object o && o.Value.Count == 0;

    public sealed class Coding : JsonConverter<BoardData>
    {
        public override BoardData Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            using var document = JsonDocument.ParseValue(ref reader);
            var c = document.RootElement;
            if (c.ValueKind != JsonValueKind.Object) throw new JsonException("board data: expected an object");
            var format = SwiftEnum.Get<int>(c, "format", options);
            if (format > Format) throw new JsonException($"board data of format {format} is newer than this app");
            return new BoardData(
                facts: SwiftEnum.GetNullable<JSONValue>(c, "facts", options),
                figures: SwiftEnum.Optional<List<JSONValue>>(c, "figures", options),
                values: SwiftEnum.Optional<JSONValue>(c, "values", options),
                runs: SwiftEnum.Optional<List<JSONValue>>(c, "runs", options));
        }

        public override void Write(Utf8JsonWriter writer, BoardData value, JsonSerializerOptions options)
        {
            writer.WriteStartObject();
            SwiftEnum.Field(writer, "format", Format, options);
            SwiftEnum.Field(writer, "facts", value.Facts, options);
            if (value.Figures.Count > 0) SwiftEnum.Field(writer, "figures", value.Figures, options);
            if (!IsEmptyObject(value.Values)) SwiftEnum.Field(writer, "values", value.Values, options);
            if (value.Runs.Count > 0) SwiftEnum.Field(writer, "runs", value.Runs, options);
            writer.WriteEndObject();
        }
    }
}
