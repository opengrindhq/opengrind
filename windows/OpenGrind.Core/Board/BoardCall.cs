using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace OpenGrind.Core;

/// A call to the page's `window.opengrind.board.call` (`formats/board.schema.json` request). One entry point, beside
/// today's API: if nobody calls `open`, the page behaves as before.
[JsonConverter(typeof(Coding))]
public sealed record BoardRequest
{
    public abstract record OpType
    {
        private OpType() { }

        /// `runs` are the question's stored runs: sent in a lesson or a debrief, left out of an interview's open.
        public sealed record Open(BoardRoom Room, JSONValue Facts, List<JSONValue> Figures, JSONValue Values, List<JSONValue>? Runs = null) : OpType;
        /// `heading` is the title of the lesson step (or the stage) the tag is spoken in: a note with no named writes its lines under
        /// it in the notes column (`formats/figure.json` engine.column). Nil outside a lesson.
        public sealed record CueCase(int Seq, CueTag Tag, string? Heading = null) : OpType;
        public sealed record ReportCase : OpType;
        /// The teacher's reply numbered this was heard: sent once its line has played to its end, or was cut off, so the page fades
        /// what the line's last point left (`formats/cues.json` verbs.point), ages its marks and answers with its report. `aimed`
        /// holds the addresses of its cues dropped after their addresses were read, so a mark they reach is kept
        /// (`formats/figure.json` marks.ageing); left out when none.
        public sealed record Reply(int N, List<string>? Aimed = null) : OpType;
        public sealed record Close : OpType;
        /// A run the app recorded in the session (`formats/board.schema.json` run): the page holds it beside the stored ones and
        /// answers with `held`. A run with no walk is given one by the page.
        public sealed record Trace(JSONValue Run) : OpType;
        /// Lets go of every run of the learner's code the page holds and takes one on the board off; the page answers with its report.
        public sealed record Forget : OpType;
        /// What a try cue will run, as the reader kept it: the page answers with `args`.
        public sealed record Args(string Cue) : OpType;
        /// What `tag` would do after `tags`, the tags sent and not drawn yet, on a copy of the board (`formats/figure.json`
        /// engine.trial): the page answers `tried` and `through`, and draws nothing. `seqs` gives each of `tags` the seq it was
        /// sent as, or 0 when not sent yet, so the page never applies one twice. `figures` are the drawer's figures that have come
        /// and are not up yet: the page puts them up on the copy first.
        public sealed record Trial(List<CueTag> Tags, List<int> Seqs, CueTag Tag, List<DrawerFigure>? Figures = null) : OpType;
        /// The drawer's reply to a draw cue (`formats/figure.json` engine.drawer): put up, or with `trial` only tried. The page
        /// answers `drawn` and, put up, its report.
        public sealed record Figure(DrawerFigure Drawn) : OpType;
    }

    public const int Version = 1;

    /// Any text the host chooses; the response carries it back.
    public string Id { get; set; }
    public OpType Op { get; set; }
    /// Asks the page to post the response through the existing poster too, for a host that can't await a promise.
    public bool Post { get; set; }

    public BoardRequest(string id, OpType op, bool post = false)
    {
        Id = id; Op = op; Post = post;
    }

    /// The heading a lesson's note with no named goes under in the notes column (`formats/figure.json` engine.column): the title
    /// of the step being heard in a walkthrough, else the stage the room shows (a Socratic lesson has no steps); null when neither.
    public static string? NoteHeading(LessonProgress? lesson, string? stage)
    {
        if (lesson is { Current: { } i } && i >= 0 && i < lesson.Titles.Count) return lesson.Titles[i];
        return stage;
    }

    /// Opens a session on a question's board data.
    public static BoardRequest Open(string id, BoardRoom room, BoardData board, bool post = false) =>
        new(id, OpenOp(room, board), post);

    /// The `open` of a session in a room on a question's board data. An interview has no right to `run` or `step`, so it is sent
    /// no runs; a lesson and a debrief are sent the page's stored ones. Help opens the page as a lesson (`BoardRoom.pageRoom`).
    public static OpType OpenOp(BoardRoom room, BoardData board)
    {
        room = room.PageRoom;
        return new OpType.Open(room, board.Facts, board.Figures, board.Values, room == BoardRoom.Interview ? [] : board.Runs);
    }

    /// A run the app recorded, as the trace call brings it (`formats/board.schema.json` run): `args` by parameter name, as the
    /// question's tests store them, and no walk, which the page chooses (`formats/figure.json` steps.choose).
    public static JSONValue RecordedRun(string solution, string test, Dictionary<string, JSONValue> args, JSONValue expected, JSONValue trace) =>
        new JSONValue.Object(new Dictionary<string, JSONValue>
        {
            ["solution"] = new JSONValue.String(solution), ["test"] = new JSONValue.String(test), ["args"] = new JSONValue.Object(args),
            ["expected"] = expected, ["trace"] = trace,
        });

    /// Writes the request as the page reads it. A request is only ever sent.
    public sealed class Coding : JsonConverter<BoardRequest>
    {
        public override BoardRequest Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
            throw new NotSupportedException("a BoardRequest is only encoded");

        public override void Write(Utf8JsonWriter writer, BoardRequest value, JsonSerializerOptions options)
        {
            writer.WriteStartObject();
            writer.WriteNumber("v", Version);
            writer.WriteString("id", value.Id);
            if (value.Post) writer.WriteBoolean("post", true);
            switch (value.Op)
            {
                case OpType.Open open:
                    writer.WriteString("op", "open");
                    SwiftEnum.Field(writer, "room", open.Room, options);
                    SwiftEnum.Field(writer, "facts", open.Facts, options);
                    SwiftEnum.Field(writer, "figures", open.Figures, options);
                    SwiftEnum.Field(writer, "values", open.Values, options);
                    if (open.Runs is { Count: > 0 }) SwiftEnum.Field(writer, "runs", open.Runs, options);
                    break;
                case OpType.CueCase cue:
                    writer.WriteString("op", "cue");
                    writer.WriteNumber("seq", cue.Seq);
                    SwiftEnum.Field(writer, "tag", cue.Tag, options);
                    if (cue.Heading is not null) writer.WriteString("heading", cue.Heading);
                    break;
                case OpType.ReportCase:
                    writer.WriteString("op", "report");
                    break;
                case OpType.Reply reply:
                    writer.WriteString("op", "reply");
                    writer.WriteNumber("reply", reply.N);
                    if (reply.Aimed is { Count: > 0 }) SwiftEnum.Field(writer, "aimed", reply.Aimed, options);
                    break;
                case OpType.Close:
                    writer.WriteString("op", "close");
                    break;
                case OpType.Trace trace:
                    writer.WriteString("op", "trace");
                    SwiftEnum.Field(writer, "run", trace.Run, options);
                    break;
                case OpType.Forget:
                    writer.WriteString("op", "trace");
                    writer.WriteString("forget", "yours");
                    break;
                case OpType.Args args:
                    writer.WriteString("op", "args");
                    writer.WriteString("cue", args.Cue);
                    break;
                case OpType.Trial trial:
                    writer.WriteString("op", "trial");
                    SwiftEnum.Field(writer, "tags", trial.Tags, options);
                    if (trial.Seqs.Any(seq => seq > 0)) SwiftEnum.Field(writer, "seqs", trial.Seqs, options);
                    SwiftEnum.Field(writer, "tag", trial.Tag, options);
                    if (trial.Figures is { Count: > 0 }) SwiftEnum.Field(writer, "figures", trial.Figures, options);
                    break;
                case OpType.Figure figure:
                    writer.WriteString("op", "figure");
                    writer.WriteString("cue", figure.Drawn.Cue);
                    if (figure.Drawn.Named is { } named) writer.WriteString("named", named);
                    SwiftEnum.Field(writer, "figure", figure.Drawn.Figure, options);
                    if (figure.Drawn.Said.Count > 0) WriteSaid(writer, figure.Drawn.Said);
                    if (figure.Drawn.Trial) writer.WriteBoolean("trial", true);
                    break;
                default:
                    throw new InvalidOperationException();
            }
            writer.WriteEndObject();
        }
    }

    internal static void WriteSaid(Utf8JsonWriter writer, Dictionary<string, double> said)
    {
        writer.WriteStartObject("said");
        foreach (var (name, number) in said) writer.WriteNumber(name, number);
        writer.WriteEndObject();
    }
}

/// The drawer's reply to a draw cue as the host brings it (`formats/board.schema.json` drawerFigure): the cue's text as the reader
/// kept it, its named, the reply as it came (never trusted: the page checks it), the learner's numbers the app named, and whether
/// it is only tried.
[JsonConverter(typeof(Coding))]
public sealed record DrawerFigure
{
    public string Cue { get; set; }
    public string? Named { get; set; }
    public JSONValue Figure { get; set; }
    public Dictionary<string, double> Said { get; set; }
    public bool Trial { get; set; }

    public DrawerFigure(string cue, JSONValue figure, string? named = null, Dictionary<string, double>? said = null, bool trial = false)
    {
        Cue = cue; Named = named; Figure = figure; Said = said ?? []; Trial = trial;
    }

    /// Writes the figure as the page reads it. A figure is only ever sent.
    public sealed class Coding : JsonConverter<DrawerFigure>
    {
        public override DrawerFigure Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
            throw new NotSupportedException("a DrawerFigure is only encoded");

        public override void Write(Utf8JsonWriter writer, DrawerFigure value, JsonSerializerOptions options)
        {
            writer.WriteStartObject();
            writer.WriteString("cue", value.Cue);
            if (value.Named is { } named) writer.WriteString("named", named);
            SwiftEnum.Field(writer, "figure", value.Figure, options);
            if (value.Said.Count > 0) BoardRequest.WriteSaid(writer, value.Said);
            if (value.Trial) writer.WriteBoolean("trial", true);
            writer.WriteEndObject();
        }
    }
}

/// One call to the board page's engine and its answer, null when the page did not answer: how the session makes the trace and args
/// calls. The room passes its own chain of calls, so a call reaches the page in order with the cues.
public delegate Task<BoardResponse?> BoardPageCall(BoardRequest.OpType op);

/// The page's answer (`formats/board.schema.json` response). On ok false, `error` says why.
public sealed record BoardResponse
{
    [JsonRequired] public int V { get; set; }
    [JsonRequired] public string Id { get; set; } = null!;
    [JsonRequired] public bool Ok { get; set; }
    /// After open: `formats/client.json` as the page has it.
    public ClientInfo? Engine { get; set; }
    public int? Seq { get; set; }
    public List<BoardResult>? Results { get; set; }
    public BoardReport? Report { get; set; }
    public BoardCallError? Error { get; set; }
    /// The answer to `args`.
    public BoardArgs? Args { get; set; }
    /// The answer to a trace call with a run.
    public BoardHeld? Held { get; set; }
    /// The answer to reply: each mark or note that aged off (`formats/figure.json` engine.effects).
    public List<BoardEffect>? Effects { get; set; }
    /// The answer to trial: each tag's results, the tags first and the new tag last (`formats/figure.json` engine.trial).
    public List<List<BoardResult>>? Tried { get; set; }
    /// With tried: the last seq the page had applied when it tried.
    public int? Through { get; set; }
    /// The answer to figure: the draw cue's result for the drawer's figure (`formats/board.schema.json` response drawn).
    public BoardResult? Drawn { get; set; }
}

/// One thing a cue did to the board, typed (`formats/board.schema.json` effect, `formats/figure.json` engine.effects).
public sealed record BoardEffect
{
    [JsonRequired] public string Kind { get; set; }
    [JsonRequired] public string Figure { get; set; }
    public string? Id { get; set; }
    public string? Reason { get; set; }
    public int? Parts { get; set; }
    public int? Step { get; set; }
    /// On replaced: the cue that would have kept both figures.
    public BoardFix? Fix { get; set; }
    /// On fallback: what a mark with no room was drawn as instead, pointer, line or point (`formats/figure.json` marks.fallback).
    public string? Became { get; set; }

    public BoardEffect(string kind, string figure, string? id = null, string? reason = null, int? parts = null, int? step = null,
                       BoardFix? fix = null, string? became = null)
    {
        Kind = kind; Figure = figure; Id = id; Reason = reason; Parts = parts; Step = step; Fix = fix; Became = became;
    }
}

/// A cue that works where another was refused, or would have kept what it replaced (`formats/board.schema.json` fix): its text
/// as a tag holds it, cues joined by ";". `sure` only when exactly one reading fits and it keeps all the cue asked for.
public sealed record BoardFix
{
    [JsonRequired] public string Cue { get; set; }
    [JsonRequired] public bool Sure { get; set; }

    public BoardFix(string cue, bool sure)
    {
        Cue = cue; Sure = sure;
    }
}

/// What a try cue will run (`formats/board.schema.json` response args): the solution and test, whether the page already holds that
/// run, and for given values every argument by parameter name; or the cue's refusal, as a cue's result gives it.
[JsonConverter(typeof(Coding))]
public abstract record BoardArgs
{
    private BoardArgs() { }

    public sealed record Will(string Cue, string Solution, string Test, bool Held, Dictionary<string, JSONValue>? Args) : BoardArgs;
    public sealed record Refused(BoardResult Result) : BoardArgs;

    public sealed class Coding : JsonConverter<BoardArgs>
    {
        public override BoardArgs Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            using var document = JsonDocument.ParseValue(ref reader);
            var c = document.RootElement;
            if (c.ValueKind != JsonValueKind.Object) throw new JsonException("args: expected an object");
            if (SwiftEnum.Get<bool>(c, "ok", options))
            {
                return new Will(
                    SwiftEnum.Get<string>(c, "cue", options), SwiftEnum.Get<string>(c, "solution", options),
                    SwiftEnum.Get<string>(c, "test", options), SwiftEnum.Get<bool>(c, "held", options),
                    SwiftEnum.Optional<JSONValue>(c, "args", options)?.ObjectValue);
            }
            return new Refused(c.Deserialize((JsonTypeInfo<BoardResult>)options.GetTypeInfo(typeof(BoardResult)))!);
        }

        public override void Write(Utf8JsonWriter writer, BoardArgs value, JsonSerializerOptions options) =>
            throw new NotSupportedException("a BoardArgs is only decoded");
    }
}

/// The run the page holds after a trace call (`formats/board.schema.json` response held): as facts.runs lists one, with its walk;
/// or the refusal that kept it from holding the run.
[JsonConverter(typeof(Coding))]
public abstract record BoardHeld
{
    private BoardHeld() { }

    public sealed record Holds(HeldType Run) : BoardHeld;
    public sealed record Refused(string Code, string At, string Hint) : BoardHeld;

    public sealed record HeldType
    {
        [JsonRequired] public string Solution { get; set; }
        [JsonRequired] public string Test { get; set; }
        [JsonRequired] public WalkType Walk { get; set; }
        [JsonRequired] public int Steps { get; set; }
        [JsonRequired] public List<string> Shows { get; set; }

        public HeldType(string solution, string test, WalkType walk, int steps, List<string> shows)
        {
            Solution = solution; Test = test; Walk = walk; Steps = steps; Shows = shows;
        }
    }

    /// How the run is stepped (`formats/figure.json` steps.choose).
    public sealed record WalkType
    {
        [JsonRequired] public string Steps { get; set; }
        public int? Loop { get; set; }
        public string? Fn { get; set; }

        public WalkType(string steps, int? loop = null, string? fn = null)
        {
            Steps = steps; Loop = loop; Fn = fn;
        }
    }

    public sealed class Coding : JsonConverter<BoardHeld>
    {
        public override BoardHeld Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            using var document = JsonDocument.ParseValue(ref reader);
            var c = document.RootElement;
            if (c.ValueKind != JsonValueKind.Object) throw new JsonException("held: expected an object");
            if (SwiftEnum.OptionalValue<bool>(c, "ok", options) == false)
            {
                return new Refused(
                    SwiftEnum.Get<string>(c, "code", options), SwiftEnum.Get<string>(c, "at", options), SwiftEnum.Get<string>(c, "hint", options));
            }
            return new Holds(c.Deserialize((JsonTypeInfo<HeldType>)options.GetTypeInfo(typeof(HeldType)))!);
        }

        public override void Write(Utf8JsonWriter writer, BoardHeld value, JsonSerializerOptions options) =>
            throw new NotSupportedException("a BoardHeld is only decoded");
    }
}

public sealed record BoardCallError
{
    [JsonConverter(typeof(RawEnum<CodeType>))]
    public enum CodeType
    {
        [JsonStringEnumMemberName("bad-request")] BadRequest,
        [JsonStringEnumMemberName("not-open")] NotOpen,
        [JsonStringEnumMemberName("newer-format")] NewerFormat,
    }

    [JsonRequired] public CodeType Code { get; set; }
    [JsonRequired] public string Hint { get; set; } = null!;
}

/// What became of one cue. `code` is one of `formats/figure.json`'s refusal codes.
public sealed record BoardResult
{
    [JsonRequired] public string Cue { get; set; }
    [JsonRequired] public bool Ok { get; set; }
    public string? Did { get; set; }
    public string? Code { get; set; }
    public string? At { get; set; }
    public double? Have { get; set; }
    public double? Limit { get; set; }
    public string? Hint { get; set; }
    /// What a done cue did, typed; nil from a page older than effects.
    public List<BoardEffect>? Effects { get; set; }
    /// For a refused cue, a cue that works there, when a rule finds one.
    public BoardFix? Fix { get; set; }

    public BoardResult(string cue, bool ok, string? did = null, string? code = null, string? at = null, double? have = null, double? limit = null,
                       string? hint = null, List<BoardEffect>? effects = null, BoardFix? fix = null)
    {
        Cue = cue; Ok = ok; Did = did; Code = code; At = at; Have = have; Limit = limit; Hint = hint; Effects = effects; Fix = fix;
    }

    /// The reason the room hands to `drawingFailed`: "<code>: <hint>".
    [JsonIgnore] public string? Failure => Ok ? null : $"{Code ?? "refused"}: {Hint ?? ""}";
}
