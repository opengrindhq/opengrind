using System.Text.Json;
using System.Text.Json.Serialization;

namespace OpenGrind.Core;

/// A `[BOARD …]` tag after the cue reader (`formats/board.schema.json` cueTag): its text as written, for history,
/// and the cues it kept, in written order. A tag with no cue left is none.
public sealed record CueTag
{
    /// "[" + inner + "]", as the reply held it.
    [JsonRequired] public string Text { get; set; }
    [JsonRequired] public List<Cue> Cues { get; set; }

    public CueTag(string text, List<Cue> cues)
    {
        Text = text; Cues = cues;
    }
}

/// One cue: its verb, its text trimmed, and its args. Addresses stay raw strings; only the page reads them.
public sealed record Cue
{
    [JsonRequired] public string Verb { get; set; }
    [JsonRequired] public string Text { get; set; }
    /// By verb, as `formats/board.schema.json` cue says. An empty object for a verb this client only reads.
    [JsonRequired] public Dictionary<string, JSONValue> Args { get; set; }

    public Cue(string verb, string text, Dictionary<string, JSONValue>? args = null)
    {
        Verb = verb; Text = text; Args = args ?? [];
    }
}

/// One value of a put: a number keeps its source text, a quoted text loses its quotes and has its \x escapes filled, a bare word
/// is as written.
public sealed record CueValue
{
    [JsonConverter(typeof(RawEnum<Kind>))]
    public enum Kind
    {
        [JsonStringEnumMemberName("n")] Number,
        [JsonStringEnumMemberName("s")] Text,
        [JsonStringEnumMemberName("w")] Word,
    }

    [JsonRequired] public Kind K { get; set; }
    [JsonRequired] public string T { get; set; }

    public CueValue(Kind k, string t)
    {
        K = k; T = t;
    }

    [JsonIgnore]
    public JSONValue Json => new JSONValue.Object(new Dictionary<string, JSONValue>
    {
        ["k"] = new JSONValue.String(RawEnum.Of(K)),
        ["t"] = new JSONValue.String(T),
    });
}

/// A cue the reader dropped, or the whole tag (an empty `cue`). Logged; in a lesson the model is told on its next turn.
public sealed record Drop
{
    /// `formats/cues.json` tag.checks.order.
    [JsonConverter(typeof(RawEnum<CodeType>))]
    public enum CodeType
    {
        [JsonStringEnumMemberName("bad-format")] BadFormat,
        [JsonStringEnumMemberName("newer-format")] NewerFormat,
        [JsonStringEnumMemberName("no-right")] NoRight,
        /// A put the page would refuse for its body, as far as how the question's inputs are drawn tells (tag.checks bad-body).
        [JsonStringEnumMemberName("bad-body")] BadBody,
        [JsonStringEnumMemberName("typed-number")] TypedNumber,
        [JsonStringEnumMemberName("too-long")] TooLong,
        /// A note whose words are all in its sentence (tag.checks echo): the reader's own code, never a figure's refusal.
        [JsonStringEnumMemberName("echo")] Echo,
        /// Not a check of the reader: the host drops a cue on a figure that is not on the board (reading.shown).
        [JsonStringEnumMemberName("not-shown")] NotShown,
        /// Not a check of the reader: the host drops a point the laser just made (reading.again).
        [JsonStringEnumMemberName("again")] Again,
        [JsonStringEnumMemberName("too-many")] TooMany,
        /// Not a check of the reader: the host holds a try until its recording reaches the page (reading.notRun).
        [JsonStringEnumMemberName("not-run")] NotRun,
    }

    [JsonRequired] public string Cue { get; set; }
    [JsonRequired] public CodeType Code { get; set; }
    [JsonRequired] public string Hint { get; set; }

    public Drop(string cue, CodeType code, string hint)
    {
        Cue = cue; Code = code; Hint = hint;
    }

    /// Whether the cue was read to its addresses and dropped after: the codes that judge a well-formed cue the room may make by
    /// its words, its count or the board's state (`formats/figure.json` marks.ageing).
    [JsonIgnore]
    public bool AimedAfterReading => Code switch
    {
        CodeType.TypedNumber or CodeType.TooLong or CodeType.Echo or CodeType.NotShown or CodeType.Again or CodeType.TooMany
            or CodeType.NotRun => true,
        CodeType.BadFormat or CodeType.NewerFormat or CodeType.NoRight or CodeType.BadBody => false,
        _ => throw new ArgumentOutOfRangeException(),
    };
}

/// How many cues, points and plain steps a reply has kept so far. The counts run across every tag of one reply.
[JsonConverter(typeof(Coding))]
public sealed record CueCounts
{
    public int Cues { get; set; }
    public int Points { get; set; }
    /// Steps with no number, back or end kept so far (`formats/cues.json` tag.checks too-many): one step a reply. Left out of
    /// the JSON when 0, as `formats/board.schema.json` counts says.
    public int Steps { get; set; }

    public CueCounts(int cues = 0, int points = 0, int steps = 0)
    {
        Cues = cues; Points = points; Steps = steps;
    }

    public sealed class Coding : JsonConverter<CueCounts>
    {
        public override CueCounts Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            using var document = JsonDocument.ParseValue(ref reader);
            var c = document.RootElement;
            if (c.ValueKind != JsonValueKind.Object) throw new JsonException("counts: expected an object");
            return new CueCounts(
                SwiftEnum.Get<int>(c, "cues", options), SwiftEnum.Get<int>(c, "points", options),
                SwiftEnum.OptionalValue<int>(c, "steps", options) ?? 0);
        }

        public override void Write(Utf8JsonWriter writer, CueCounts value, JsonSerializerOptions options)
        {
            writer.WriteStartObject();
            writer.WriteNumber("cues", value.Cues);
            writer.WriteNumber("points", value.Points);
            if (value.Steps > 0) writer.WriteNumber("steps", value.Steps);
            writer.WriteEndObject();
        }
    }
}

/// What the reader knows when it reads a tag (`formats/board.schema.json` now).
public sealed record CueNow
{
    [JsonRequired] public BoardRoom Room { get; set; }
    [JsonRequired] public BoardHas Has { get; set; }
    /// The client's verbs: `ClientInfo.Verbs`.
    [JsonRequired] public List<string> Can { get; set; }
    /// The verbs the session's policy holds now.
    [JsonRequired] public List<string> Held { get; set; }
    /// Texts whose values a cue's words may hold, in any form `formats/cues.json` reading.forms reads.
    [JsonRequired] public List<string> Said { get; set; }
    /// The sentence the tag sits in, for the echo check; null, the check is not made.
    public string? Sentence { get; set; }
    [JsonRequired] public CueCounts Counts { get; set; } = null!;
    /// How each input of the question is drawn (`formats/board.schema.json` now.inputs); null, the bad-body check is not made.
    public Dictionary<string, string>? Inputs { get; set; }
    /// The learner's last turn (`formats/board.schema.json` now.turn); null, a try with values is dropped with typed-number.
    public string? Turn { get; set; }

    public CueNow(BoardRoom room, BoardHas has, List<string> can, List<string>? held = null, List<string>? said = null,
                  string? sentence = null, CueCounts? counts = null, Dictionary<string, string>? inputs = null, string? turn = null)
    {
        Room = room; Has = has; Can = can; Held = held ?? []; Said = said ?? []; Sentence = sentence; Counts = counts ?? new CueCounts();
        Inputs = inputs; Turn = turn;
    }
}

/// The reader's answer for one tag. `Counts` is the reply's counts after it.
public sealed record CueRead
{
    public CueTag? Tag { get; set; }
    [JsonRequired] public List<Drop> Drops { get; set; } = null!;
    [JsonRequired] public CueCounts Counts { get; set; } = null!;

    public CueRead(CueTag? tag, List<Drop> drops, CueCounts counts)
    {
        Tag = tag; Drops = drops; Counts = counts;
    }

    [JsonConstructor] internal CueRead() { }
}
