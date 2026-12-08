using System.Runtime.CompilerServices;
using System.Text.Json;

namespace OpenGrind.Core.Tests;

/// Test support: the client's verbs as a session that records nothing gets them.
internal static class ClientInfoTestExtensions
{
    extension(ClientInfo)
    {
        /// The client's verbs as a session that records nothing gets them: `CueRights` gives try only with the record flag.
        internal static List<string> UnrecordedVerbs => ClientInfo.Current.Verbs.Where(verb => verb != "try").ToList();
    }
}

/// The cue reader and the rights beside it, past what the conformance set checks: the args each
/// verb gets, and what each drawing policy holds.
public class CueReaderTests
{
    /// The repo's `formats` folder, beside the Mac's tests and these.
    private static string Formats([CallerFilePath] string file = "") =>
        Path.Combine(Path.GetDirectoryName(Path.GetDirectoryName(Path.GetDirectoryName(file)))!, "formats");

    private static JSONValue Object(string name) => JSONValue.Parse(File.ReadAllBytes(Path.Combine(Formats(), name)));

    internal static BoardHas Everything => new(tests: true, estimates: true, figures: true, stages: true);

    private static CueNow Lesson(List<string>? said = null) => new(BoardRoom.Lesson, Everything, ClientInfo.Current.Verbs, said: said);

    private static JSONValue Json(string text) => JSONValue.Parse(text);

    private static List<Drop.CodeType> Codes(CueRead read) => read.Drops.Select(d => d.Code).ToList();

    /// A note whose words are all in its sentence is dropped with echo and a hint the model can act on (tag.checks echo); one that
    /// adds a word is kept, and with no sentence nothing is checked.
    [Fact]
    public void ANoteThatOnlyEchoesItsSentenceIsDropped()
    {
        var now = Lesson() with { Room = BoardRoom.Debrief };
        now.Sentence = "So we hash the link, then we store it.";
        var echo = CueReader.Read(@"BOARD note ""Hash, then STORE!""", now);
        Assert.Null(echo.Tag);
        Assert.Equal([Drop.CodeType.Echo], Codes(echo));
        Assert.True(echo.Drops.FirstOrDefault()?.Hint.Contains("what the sentence doesn't") == true);
        Assert.Equal(1, CueReader.Read(@"BOARD note ""hash then store in one table""", now).Tag?.Cues.Count);
        Assert.Equal(1, CueReader.Read(@"BOARD note ""hash then store""", Lesson()).Tag?.Cues.Count);
        // R2 of round three: an interviewer's note may restate the scenario its sentence gives.
        var interview = now with { Room = BoardRoom.Interview };
        Assert.Equal(1, CueReader.Read(@"BOARD note ""Hash, then STORE!""", interview).Tag?.Cues.Count);
        // A line of a lesson's notes column may restate its sentence; a card there may not.
        var lesson = now with { Room = BoardRoom.Lesson };
        Assert.Equal(1, CueReader.Read(@"BOARD note ""Hash, then STORE!""", lesson).Tag?.Cues.Count);
        Assert.Equal([Drop.CodeType.Echo], Codes(CueReader.Read(@"BOARD note ""Hash, then STORE!"" named card", lesson)));
    }

    /// R7 and R5 of round three: a figure written with _ or in mixed case is read as its id; a placeholder in capitals is not, and
    /// the hint says it is one.
    [Fact]
    public void AFigureInAnotherSpellingIsReadAsItsIdAndAPlaceholderIsNamed()
    {
        var read = CueReader.Read("BOARD show yard_workers; point Yard_Workers:2", Lesson());
        Assert.Equal(["show yard-workers", "point yard-workers:2"], read.Tag?.Cues.Select(c => c.Text));
        Assert.Equal("yard-workers", read.Tag?.Cues.First().Args.GetValueOrDefault("figure")?.StringValue);
        var placeholder = CueReader.Read("BOARD show F", Lesson());
        Assert.Null(placeholder.Tag);
        Assert.True(placeholder.Drops.FirstOrDefault()?.Hint.Contains("F is a placeholder") == true);
    }

    /// C2 of round four: a note longer than the words token is too-long, with the limit and the length sent, in a lesson and an
    /// interview; before, it was bad-format with only its first 60 characters echoed. Every other bad-format says what failed.
    [Fact]
    public void ANoteTooLongSaysTheLimitAndTheLengthAndEveryBadFormatSaysWhatFailed()
    {
        var @long = new string('w', 83);
        foreach (var room in new[] { BoardRoom.Lesson, BoardRoom.Interview })
        {
            var now = new CueNow(room, Everything, ClientInfo.Current.Verbs, said: []);
            var read = CueReader.Read($"BOARD note \"{@long}\"", now);
            Assert.Null(read.Tag);
            Assert.Equal([Drop.CodeType.TooLong], Codes(read));
            Assert.Equal("words in double quotes are at most 60 characters as written, and these have 83", read.Drops.First().Hint);
        }
        Assert.Equal([Drop.CodeType.TooLong], Codes(CueReader.Read($"BOARD point \"{@long}\"", Lesson())));
        var noVerb = CueReader.Read("BOARD array a 3", Lesson());
        Assert.Equal("array is no verb: a cue starts with one of the verbs the session sheet lists", noVerb.Drops.First().Hint);
        var noForm = CueReader.Read("BOARD pointer f:4", Lesson());
        Assert.Equal([Drop.CodeType.BadFormat], Codes(noForm));
        Assert.Equal("pointer stops before its form is whole: next it takes WORDS (a few words in double quotes); "
            + "a pointer is written like pointer f:4 \"here\"", noForm.Drops.First().Hint);
        // A bare word holds signs and digits, and stays a word (reading.values).
        var wide = CueReader.Read("BOARD put s = 1+4 x1 n-1 3.5K / -3 2.5", Lesson());
        Assert.Empty(wide.Drops);
        Assert.True(CueReader.Value("1+4").K == CueValue.Kind.Word && CueReader.Value("-x").K == CueValue.Kind.Word
            && CueReader.Value("-3").K == CueValue.Kind.Number);
    }

    /// Every good tag of formats/cues.json that this client keeps gets args with exactly the keys formats/board.schema.json allows
    /// its verb, and every key it requires; the values of a put are typed values.
    [Fact]
    public void EveryKeptCueHasTheArgsTheSchemaGivesItsVerb()
    {
        var cues = Object("cues.json");
        var schema = Object("board.schema.json");
        var cue = schema["$defs"]!["cue"]!;
        // verb → (allowed keys, required keys, no keys at all)
        var shapes = new Dictionary<string, (HashSet<string> Allowed, HashSet<string> Required, bool None)>();
        foreach (var rule in cue["allOf"]?.ArrayValue ?? [])
        {
            var verbRule = rule["if"]?["properties"]?["verb"];
            var verbs = verbRule?["const"]?.StringValue is { } one
                ? [one]
                : (verbRule?["enum"]?.ArrayValue ?? []).Select(v => v.StringValue).OfType<string>().ToList();
            var args = rule["then"]?["properties"]?["args"];
            var shape = (
                (args?["properties"]?.ObjectValue?.Keys.ToList() ?? []).ToHashSet(),
                (args?["required"]?.ArrayValue ?? []).Select(v => v.StringValue).OfType<string>().ToHashSet(),
                args?["maxProperties"]?.IntValue == 0);
            foreach (var verb in verbs) shapes[verb] = shape;
        }
        var good = cues["good"]!.ArrayValue!.Select(v => v.StringValue!).ToList();
        var kept = 0;
        foreach (var tag in good)
        {
            var read = CueReader.Read(tag[1..^1], Lesson(said: CueReader.TypedNumbers(tag)));
            foreach (var c in read.Tag?.Cues ?? [])
            {
                kept += 1;
                Assert.True(shapes.TryGetValue(c.Verb, out var shape), $"{c.Verb} has a rule in the schema");
                var keys = c.Args.Keys.ToHashSet();
                Assert.True(keys.IsSubsetOf(shape.Allowed) && shape.Required.IsSubsetOf(keys), $"{c.Text}: {string.Join(",", keys.Order())}");
                if (shape.None) Assert.Empty(keys);
                if (c.Args.GetValueOrDefault("sets") is JSONValue.Array sets)
                {
                    foreach (var set in sets.Value)
                    {
                        foreach (var row in set["rows"]?.ArrayValue ?? [])
                        {
                            foreach (var value in row.ArrayValue ?? [])
                            {
                                Assert.True(new[] { "n", "s", "w" }.Contains(value["k"]?.StringValue ?? ""), c.Text);
                                Assert.NotNull(value["t"]?.StringValue);
                            }
                        }
                    }
                }
            }
        }
        Assert.True(kept > 0);
    }

    /// Args by place: the grammar's own words separate them, quotes go and escapes are filled, addresses stay as written.
    [Fact]
    public void ArgsAreReadByPlace()
    {
        static JSONValue Args(string inner)
        {
            var read = CueReader.Read(inner, Lesson(said: CueReader.TypedNumbers(inner)));
            Assert.True(read.Drops.Count == 0, $"{inner}: {string.Join(", ", read.Drops.Select(d => d.Hint))}");
            return new JSONValue.Object(read.Tag!.Cues.First().Args);
        }
        Assert.Equal(Json("""{"figure": "f", "upto": "g"}"""), Args("BOARD show f:g"));
        Assert.Equal(Json("""{"figure": "f", "part": "#3"}"""), Args("BOARD add f:#3"));
        Assert.Equal(Json("""{"figure": "f", "part": "3"}"""), Args("BOARD add f:3"));
        Assert.Equal(Json("""{"figure": "f", "group": "g"}"""), Args("BOARD add f:g"));
        Assert.Equal(Json("""{"scope": "in", "name": "a", "view": "row", "named": "b"}"""), Args("BOARD see in.a as row named b"));
        Assert.Equal(Json("""{"scope": null, "name": "a"}"""), Args("BOARD see a"));
        Assert.Equal(Json("""{"scope": "out"}"""), Args("BOARD see out"));
        Assert.Equal(Json("""
            {
              "sets": [
                {"name": "a", "rows": [[{"k": "n", "t": "1"}, {"k": "n", "t": "-2"}, {"k": "s", "t": "x, y"}]]},
                {"name": "b", "rows": [[{"k": "w", "t": "w"}], [{"k": "w", "t": "null"}]]}
              ],
              "view": "grid"
            }
            """), Args("""BOARD put a = 1 -2 "x, y", b = w / null as grid"""));
        Assert.Equal(Json("""{"where": "f:\"a b\"", "words": "here [x]", "named": "p"}"""), Args("""BOARD pointer f:"a b" "here \x5bx\x5d" named p"""));
        Assert.Equal(Json("""{"where": ["a", "b"], "tone": "good", "named": "h"}"""), Args("BOARD highlight a b as good named h"));
        Assert.Equal(Json("""{"where": ["a", "b"]}"""), Args("BOARD cross a b"));
        Assert.Equal(Json("""{"from": "a", "to": "g:b", "words": "w"}"""), Args(@"BOARD arrow a to g:b ""w"""));
        Assert.Equal(Json("""{"from": "a", "to": "b", "named": "k"}"""), Args("BOARD bracket a to b named k"));
        Assert.Equal(Json("""{"figure": "f", "mark": "k"}"""), Args("BOARD unmark f:k"));
        Assert.Equal(Json("{}"), Args("BOARD clear"));
        Assert.Equal(Json("""{"words": "w", "named": "n"}"""), Args("""BOARD note "w" named n"""));
        // A note's lines are joined by a line break; put takes part by part and named after its view (formats/cues.json).
        Assert.Equal(Json("""{"words": "one\ntwo", "named": "n"}"""), Args("""BOARD note "one" "two" named n"""));
        Assert.Equal(Json("""
            {"sets": [{"name": "a", "rows": [[{"k": "n", "t": "1"}, {"k": "n", "t": "2"}]]}], "view": "array", "parts": true, "named": "f"}
            """), Args("BOARD put a = 1 2 as array part by part named f"));
        Assert.Equal(Json("""
            {"sets": [{"name": "a", "rows": [[{"k": "n", "t": "1"}]]}, {"name": "b", "rows": [[{"k": "n", "t": "2"}]]}], "named": "f"}
            """), Args("BOARD put a = 1, b = 2 named f"));
        Assert.Equal(Json("""{"items": [{"name": "p", "words": "w"}, {"name": "q"}], "named": "r"}"""), Args("""BOARD picture p "w" q named r"""));
    }

    [Fact]
    public void ANoteOfEmptyLinesIsBadFormat()
    {
        var got = CueReader.Read(@"BOARD note ""\x0a"" ""\x0a""; note ""a"" ""\x0a""", Lesson());
        Assert.Equal([Drop.CodeType.BadFormat], Codes(got));
        Assert.Equal(1, got.Tag?.Cues.Count);
    }

    [Fact]
    public void CountsRunAcrossTheTagsOfAReply()
    {
        var now = Lesson();
        const int most = 8;
        for (var i = 0; i < most; i++)
        {
            var step = CueReader.Read("BOARD clear", now);
            Assert.True(step.Drops.Count == 0, $"cue {i}");
            now.Counts = step.Counts;
        }
        var read = CueReader.Read("BOARD clear; point a", now);
        Assert.Equal([Drop.CodeType.TooMany], Codes(read));
        Assert.Equal(["point"], read.Tag?.Cues.Select(c => c.Verb));   // a point counts toward points only
        Assert.Equal(new CueCounts(cues: most, points: 1), read.Counts);
    }

    /// The host's own check (the interview's leak check) drops a cue before it is counted, so it takes no place from a later one.
    [Fact]
    public void AWithheldCueCountsTowardNothing()
    {
        var now = Lesson();
        const int most = 8;
        now.Counts = new CueCounts(cues: most - 1);
        const string inner = """BOARD note "w"; clear""";
        // unwithheld, the second cue is one too many
        Assert.Equal([Drop.CodeType.TooMany], Codes(CueReader.Read(inner, now)));
        var read = CueReader.Read(inner, now, cue => cue.StartsWith("note", StringComparison.Ordinal) ? "withheld" : null);
        Assert.Equal([Drop.CodeType.NoRight], Codes(read));
        Assert.Equal("withheld", read.Drops.First().Hint);
        Assert.Equal(["clear"], read.Tag?.Cues.Select(c => c.Verb));
        Assert.Equal(new CueCounts(cues: most), read.Counts);
    }

    [Fact]
    public void AWholeTagDropIsOneDropWithNoCue()
    {
        var read = CueReader.Read("BOARD show f;", Lesson());
        Assert.Null(read.Tag);
        Assert.True(read.Drops.Count == 1 && read.Drops[0].Cue.Length == 0 && read.Drops[0].Code == Drop.CodeType.BadFormat);
        Assert.Equal(new CueCounts(), read.Counts);
    }

    // MARK: - Rights and the policy (R16)

    /// Only an off policy holds a verb: whether a turn asks for a drawing is the model's to judge by meaning, not a phrase
    /// list's. An interview's sheet names the moments; a lesson's says nothing.
    [Fact]
    public void OnlyAnOffPolicyHoldsAndAnInterviewsSheetNamesTheMoments()
    {
        var verbs = ClientInfo.Current.Verbs;
        Assert.Equal(verbs, CueRights.Held(BoardDrawingPolicy.Off, verbs));
        foreach (var policy in Enum.GetValues<BoardDrawingPolicy>().Where(p => p != BoardDrawingPolicy.Off))
            Assert.Empty(CueRights.Held(policy, verbs));
        Assert.Equal(SheetWhen.Asked, CueRights.When(BoardRoom.Interview));
        Assert.True(CueRights.When(BoardRoom.Lesson) == SheetWhen.Always && CueRights.When(BoardRoom.Debrief) == SheetWhen.Always);
        Assert.Empty(CueRights.Verbs(BoardRoom.Lesson, Everything, BoardDrawingPolicy.Off));
        var rights = CueReader.Rights(BoardRoom.Lesson, Everything);
        var allowed = verbs.Where(rights.Contains).ToList();
        var lesson = CueRights.Verbs(BoardRoom.Lesson, Everything, BoardDrawingPolicy.Teaching);
        // in the client's order, and try only with the record flag
        Assert.Equal(allowed.Where(v => v != "try").ToList(), lesson);
        Assert.Equal(allowed, CueRights.Verbs(BoardRoom.Lesson, Everything, BoardDrawingPolicy.Teaching, records: true));
    }

    [Fact]
    public void HasComesFromTheFacts()
    {
        var facts = Json("""{"has": {"tests": true, "estimates": false, "figures": true}}""");
        Assert.Equal(new BoardHas(tests: true, estimates: false, figures: true, stages: false), CueRights.Has(facts));
        Assert.Equal(new BoardHas(), CueRights.Has(new JSONValue.Object([])));
        Assert.True(CueRights.Room(SessionPurpose.Learn) == BoardRoom.Lesson && CueRights.Room(SessionPurpose.Interview) == BoardRoom.Interview);
    }
}
