using System.Text.Json;

namespace OpenGrind.Core.Tests;

/// Running a solution on the board, the app's side that needs no page: the reader's run and step, the one step a
/// reply, the typed-number rule with the run line given, the session sheet's runs line, the report's run and members, the stored
/// runs at open. The host's part, which needs an engine, is in RunHostTests.cs. Nothing here names a question: the facts
/// come from the conformance sheets and the runs are written for the test.
public class RunOnBoardTests
{
    /// This client's verbs for a session that records nothing: run and step, and no try.
    internal static List<string> WithRun => ClientInfo.UnrecordedVerbs;

    internal static CueNow Lesson(List<string>? said = null, CueCounts? counts = null) =>
        new(BoardRoom.Lesson, CueReaderTests.Everything, WithRun, said: said, counts: counts);

    // MARK: - The reader

    [Fact]
    public void RunAndStepAreReadAsTheFormatSaysAndKeepEmptyArgs()
    {
        foreach (var cue in new[] { "run s", "run s on t", "run monotonic-stack on example-1", "step", "step 3", "step back", "step end" })
        {
            var read = CueReader.Read($"BOARD {cue}", Lesson());
            Assert.True(read.Drops.Count == 0 && read.Tag?.Cues.Select(c => c.Text).SequenceEqual([cue]) == true, $"{cue}: {string.Join("|", read.Drops)}");
            Assert.True(read.Tag?.Cues.First().Args.Count == 0, $"{cue} has no args (board.schema.json cue)");
        }
        // The forms the format does not give.
        foreach (var cue in new[] { "run", "run s on", "run s t", "step forward", "step 3 4", "step -1", "step back 2" })
        {
            var read = CueReader.Read($"BOARD {cue}", Lesson());
            Assert.True(read.Tag is null && read.Drops.Select(d => d.Code).SequenceEqual([Drop.CodeType.BadFormat]), cue);
        }
    }

    /// A client without the verbs (client 1) reads them as newer-format, so the sheet never offers them.
    [Fact]
    public void AClientWithoutRunAndStepDropsThemAsNewer()
    {
        var now = new CueNow(BoardRoom.Lesson, CueReaderTests.Everything, ClientInfo.Current.Verbs.Where(v => v != "run" && v != "step").ToList());
        Assert.Equal([Drop.CodeType.NewerFormat, Drop.CodeType.NewerFormat], CueReader.Read("BOARD run s; step", now).Drops.Select(d => d.Code).ToList());
    }

    /// An interview has no right to either, whatever the client performs. A debrief, which no room opens yet, keeps the rights the
    /// format gives it, and with no tests there is nothing to run in either.
    [Fact]
    public void AnInterviewHasNoRunAndNoStep()
    {
        var now = new CueNow(BoardRoom.Interview, CueReaderTests.Everything, WithRun);
        var read = CueReader.Read("BOARD run s; step", now);
        Assert.True(read.Tag is null && read.Drops.Select(d => d.Code).SequenceEqual([Drop.CodeType.NoRight, Drop.CodeType.NoRight]));
        var debrief = new CueNow(BoardRoom.Debrief, CueReaderTests.Everything, WithRun);
        Assert.Empty(CueReader.Read("BOARD run s; step", debrief).Drops);
        var noTests = new CueNow(BoardRoom.Lesson, new BoardHas(), WithRun);
        Assert.Equal([Drop.CodeType.NoRight, Drop.CodeType.NoRight], CueReader.Read("BOARD run s; step", noTests).Drops.Select(d => d.Code).ToList());
        Assert.True(CueReader.Rights(BoardRoom.Lesson, CueReaderTests.Everything).IsSupersetOf(["run", "step"]));
        Assert.True(!CueReader.Rights(BoardRoom.Interview, CueReaderTests.Everything).Overlaps(["run", "step"]));
    }

    /// tag.checks too-many: a second step with no number, back or end in a reply is dropped, in one tag and across tags; the first
    /// is kept, a numbered, back or end step is never counted, and a dropped step counts toward nothing.
    [Fact]
    public void ASecondPlainStepInAReplyIsDroppedAndTold()
    {
        var one = CueReader.Read("BOARD step; step", Lesson());
        Assert.True(one.Tag?.Cues.Select(c => c.Text).SequenceEqual(["step"]) == true);
        Assert.True(one.Drops.Select(d => d.Code).SequenceEqual([Drop.CodeType.TooMany]) && one.Drops.Select(d => d.Cue).SequenceEqual(["step"]));
        Assert.True(one.Drops[0].Hint.Contains("one step a reply", StringComparison.Ordinal), one.Drops[0].Hint);
        Assert.True(one.Counts == new CueCounts(cues: 1, points: 0, steps: 1), "the dropped step counted toward nothing");

        // Across the tags of one reply: pass the counts on, as the host does.
        var again = CueReader.Read("BOARD step", Lesson(counts: one.Counts));
        Assert.True(again.Tag is null && again.Drops.Select(d => d.Code).SequenceEqual([Drop.CodeType.TooMany]));
        Assert.Equal(one.Counts, again.Counts);

        // Numbered, back and end steps are not the one-a-reply step.
        var others = CueReader.Read("BOARD step 4; step back; step end; step; step 2", Lesson());
        Assert.Empty(others.Drops);
        Assert.True(others.Tag?.Cues.Select(c => c.Text).SequenceEqual(["step 4", "step back", "step end", "step", "step 2"]) == true);
        Assert.Equal(new CueCounts(cues: 5, points: 0, steps: 1), others.Counts);
        Assert.Equal([Drop.CodeType.TooMany], CueReader.Read("BOARD step", Lesson(counts: others.Counts)).Drops.Select(d => d.Code).ToList());
        Assert.Empty(CueReader.Read("BOARD step 1; step end", Lesson(counts: others.Counts)).Drops);
    }

    /// A step comes after a run in the same reply, and a plain step first then a run is fine: only plain steps are counted.
    [Fact]
    public void ARunAndOneStepShareAReply()
    {
        var read = CueReader.Read("BOARD run s on t; step; step back", Lesson());
        Assert.True(read.Drops.Count == 0 && read.Tag?.Cues.Count == 3);
        Assert.Equal(1, read.Counts.Steps);
    }

    /// The count of steps is left out of the JSON when 0 (board.schema.json counts) and read as 0 when missing.
    [Fact]
    public void StepsAreLeftOutOfTheCountsWhenZero()
    {
        var zero = JsonSerializer.SerializeToUtf8Bytes(new CueCounts(cues: 2, points: 1), CoreJson.Default.CueCounts);
        Assert.Equal(JSONValue.Parse("""{"cues": 2, "points": 1}"""), JSONValue.Parse(zero));
        var some = JsonSerializer.SerializeToUtf8Bytes(new CueCounts(cues: 2, points: 1, steps: 1), CoreJson.Default.CueCounts);
        Assert.Equal(JSONValue.Parse("""{"cues": 2, "points": 1, "steps": 1}"""), JSONValue.Parse(some));
        Assert.Equal(0, JsonSerializer.Deserialize("""{"cues": 1, "points": 0}""", CoreJson.Default.CueCounts)!.Steps);
        Assert.Equal(1, JsonSerializer.Deserialize("""{"cues": 1, "points": 0, "steps": 1}""", CoreJson.Default.CueCounts)!.Steps);
    }

    /// tag.checks typed-number: a number in a callout's words that only the run line holds is given when the host passes the line
    /// in `said`, now and next alike; a number it does not hold is still refused.
    [Fact]
    public void TheRunLineGivesNumbersToTheWords()
    {
        var line = "Run s on t: step 2 of 5, a pass of a loop each. Now: stack [1], i 1. This step: i 1, t 52. Next: i 2, t 49.";
        var cue = "BOARD callout f:a \"waits 49 now\"";
        Assert.Equal([Drop.CodeType.TypedNumber], CueReader.Read(cue, Lesson()).Drops.Select(d => d.Code).ToList());
        Assert.True(CueReader.Read(cue, Lesson(said: [line])).Drops.Count == 0, "the next step's value");
        Assert.True(CueReader.Read("BOARD callout f:a \"waits 52 now\"", Lesson(said: [line])).Drops.Count == 0, "this step's value");
        Assert.Equal([Drop.CodeType.TypedNumber], CueReader.Read("BOARD callout f:a \"waits 50 now\"", Lesson(said: [line])).Drops.Select(d => d.Code).ToList());
    }

    /// reading.notRun: the code exists, reads from and writes to its string, and counts as a cue read to its address.
    [Fact]
    public void NotRunIsADropCode()
    {
        var drop = new Drop("try a = 3 3", Drop.CodeType.NotRun, "no Python here");
        Assert.Equal(Drop.CodeType.NotRun, RawEnum.Parse<Drop.CodeType>("not-run"));
        Assert.True(drop.AimedAfterReading);
        var bytes = JsonSerializer.SerializeToUtf8Bytes(drop, CoreJson.Default.Drop);
        var back = JsonSerializer.Deserialize(bytes, CoreJson.Default.Drop);
        Assert.Equal(drop, back);
        Assert.Contains("\"not-run\"", System.Text.Encoding.UTF8.GetString(bytes), StringComparison.Ordinal);
    }

    // MARK: - The report

    /// The report as the page's schema gives it: the run, and a scene's members.
    [Fact]
    public void TheReportReadsTheRunAndTheMembers()
    {
        var json = """
        {"through": 3, "focus": "monotonic-stack", "text": "On the board, oldest first:",
         "figures": [{"id": "monotonic-stack", "form": "scene", "title": "monotonic-stack", "made": "code",
                      "members": ["temperatures", "stack", "answer", "variables"], "groups": [], "marks": []},
                     {"id": "f", "form": "row", "title": "f", "made": "menu", "groups": [], "marks": []}],
         "run": {"solution": "monotonic-stack", "test": "example-1", "step": 2, "last": 5, "text": "Run monotonic-stack on example-1: step 2 of 5."}}
        """;
        var report = JsonSerializer.Deserialize(json, CoreJson.Default.BoardReport)!;
        Assert.True(report.Figures[0].Members!.SequenceEqual(["temperatures", "stack", "answer", "variables"]) && report.Figures[1].Members is null);
        Assert.Equal(new BoardReport.RunType(solution: "monotonic-stack", test: "example-1", step: 2, last: 5,
            text: "Run monotonic-stack on example-1: step 2 of 5."), report.Run);
        // A page that reports no run or members still reads.
        var plain = JsonSerializer.Deserialize("""{"through": 0, "text": "", "figures": []}""", CoreJson.Default.BoardReport)!;
        Assert.Null(plain.Run);
    }

    /// A step changes the report only in the run line, and the model must hear it: `told` follows it.
    [Fact]
    public void AStepChangesWhatTheModelWasTold()
    {
        var a = new BoardReport(through: 4, text: "board", run: new BoardReport.RunType(solution: "s", test: "t", step: 1, last: 3, text: "step 1"));
        var b = a with { Run = a.Run! with { Text = "step 2" } };
        Assert.NotEqual(b.Told, a.Told);
        Assert.Equal("4\nboard", new BoardReport(through: 4, text: "board").Told);
    }

    // MARK: - The stored runs at open

    [Fact]
    public void TheRunsGoToAPageInALessonAndNotInAnInterview()
    {
        var run = JSONValue.Parse("""
            {"solution": "s", "test": "t", "args": {"a": 1}, "expected": 2, "walk": {"steps": "loop", "loop": 0},
             "trace": {"format": 1, "solution": "s", "test": "t", "frames": []}}
            """);
        var board = new BoardData(JSONValue.Parse("""{"has": {"tests": true}}"""), runs: [run]);
        JSONValue Body(BoardRoom room) =>
            JSONValue.Parse(JsonSerializer.SerializeToUtf8Bytes(new BoardRequest("o", BoardRequest.OpenOp(room, board)), CoreJson.Default.BoardRequest));
        Assert.Equal(1, Body(BoardRoom.Lesson)["runs"]?.ArrayValue?.Count);
        Assert.NotNull(Body(BoardRoom.Debrief)["runs"]);
        Assert.Null(Body(BoardRoom.Interview)["runs"]);  // an interview holds no run
        var none = JSONValue.Parse(JsonSerializer.SerializeToUtf8Bytes(
            new BoardRequest("o", BoardRequest.OpenOp(BoardRoom.Lesson, new BoardData(JSONValue.Parse("{}")))), CoreJson.Default.BoardRequest));
        Assert.Null(none["runs"]);  // left out when the page has none
    }

    /// The page's `board.runs` is read whole and written back whole, so a session saved with it plays the same; a board with
    /// none saves the bytes it did.
    [Fact]
    public void BoardDataKeepsItsRuns()
    {
        var json = """{"format": 1, "facts": {}, "runs": [{"solution": "s", "test": "t", "extra": [1, 2]}]}""";
        var data = JsonSerializer.Deserialize(json, CoreJson.Default.BoardData)!;
        Assert.Single(data.Runs);
        var back = JsonSerializer.Deserialize(JsonSerializer.SerializeToUtf8Bytes(data, CoreJson.Default.BoardData), CoreJson.Default.BoardData)!;
        Assert.Equal(JSONValue.SortedCompactText(data, CoreJson.Default.BoardData), JSONValue.SortedCompactText(back, CoreJson.Default.BoardData));
        Assert.Equal(data.Runs, back.Runs);
        var plain = JsonSerializer.SerializeToUtf8Bytes(new BoardData(JSONValue.Parse("{}")), CoreJson.Default.BoardData);
        Assert.DoesNotContain("runs", System.Text.Encoding.UTF8.GetString(plain), StringComparison.Ordinal);
        Assert.Empty(JsonSerializer.Deserialize("""{"format": 1, "facts": {}}""", CoreJson.Default.BoardData)!.Runs);
    }

    // MARK: - The session sheet

    /// A question's facts from the conformance sheets that has tests, and what it names, as the base of the sheet tests.
    internal static JSONValue BaseFacts()
    {
        foreach (var file in CueConformanceTests.Files("sheets"))
        {
            var facts = CueConformanceTests.Json(file)["facts"]!;
            if (CueRights.Has(facts).Tests && (facts["tests"]?.ArrayValue ?? []).Count >= 2
                && (facts["params"]?.ArrayValue ?? []).Any(p => p["passed"]?.BoolValue == true))
                return With(facts, null);  // the sheets' facts hold their recorded runs; each test gives its own
        }
        Assert.Fail("no conformance sheet has tests");
        throw new InvalidOperationException();
    }

    internal static JSONValue With(JSONValue facts, List<JSONValue>? runs)
    {
        if (facts is not JSONValue.Object) return facts;
        var obj = new Dictionary<string, JSONValue>(facts.ObjectValue!);
        if (runs is null) obj.Remove("runs"); else obj["runs"] = new JSONValue.Array(runs);
        return new JSONValue.Object(obj);
    }

    internal static readonly List<JSONValue> Runs =
    [
        JSONValue.Parse("""{"solution": "monotonic-stack", "test": "example-1", "steps": 5, "by": "loop", "shows": ["temperatures", "stack", "answer", "variables"]}"""),
        JSONValue.Parse("""{"solution": "scan-ahead", "test": "example-1", "steps": 7, "by": "call", "fn": "depth", "shows": ["a", "b"]}"""),
        JSONValue.Parse("""{"solution": "next-day-only", "test": "next-day-trap", "steps": 3, "by": "loop", "shows": ["x"], "wrong": true}"""),
    ];

    internal static string Text(JSONValue facts, BoardRoom room = BoardRoom.Lesson, List<string>? verbs = null) =>
        new SessionSheet(new SheetFacts(facts), room, verbs ?? WithRun).Text;

    /// sheet.json session.runs, run, runWrong, byLoop and byCall, build.names and build.facts: the runs line names every run the
    /// facts list, a wrong idea says so, and run's worked line names the first run.
    [Fact]
    public void TheRunsLineAndTheWorkedLinesComeFromTheFacts()
    {
        var text = Text(With(BaseFacts(), Runs));
        var line = "- Runs, for run and step, each with its steps, what one step is and the figures it shows: "
            + "monotonic-stack on example-1, 5 steps, a pass of a loop each (temperatures, stack, answer, variables); "
            + "scan-ahead on example-1, 7 steps, a call of depth each (a, b); "
            + "next-day-only on next-day-trap, 3 steps, a pass of a loop each (x), a wrong idea.\n";
        Assert.True(text.Contains(line, StringComparison.Ordinal), text);
        Assert.True(text.Contains("\n[BOARD run monotonic-stack on example-1]\n[BOARD step]\n", StringComparison.Ordinal), text);
        Assert.True(!text.Contains("Solutions, for run", StringComparison.Ordinal) && !text.Contains("Wrong ideas, each a solution", StringComparison.Ordinal));
        var verbs = text.Split('\n').FirstOrDefault(l => l.StartsWith("Verbs that work here", StringComparison.Ordinal));
        Assert.NotNull(verbs);
        Assert.True(verbs.Contains("see, put, run, step, ", StringComparison.Ordinal), verbs);
        Assert.True(text.Contains("\n- Tests the statement shows, for run: example-1", StringComparison.Ordinal),
            "the tests line follows the runs line, naming only run: a session that records nothing has no try");
    }

    /// build.runs: every run is named while the line holds them (runsBudget), each solution's first run first.
    [Fact]
    public void EveryRunIsNamedWithinTheBudget()
    {
        var many = Enumerable.Range(0, 6).Select(i => JSONValue.Parse($$"""{"solution": "s{{i}}", "test": "t", "steps": 3, "by": "loop", "shows": ["a"]}""")).ToList();
        var text = Text(With(BaseFacts(), many));
        Assert.True(text.Contains("s3 on t, 3 steps", StringComparison.Ordinal) && text.Contains("s5 on t, 3 steps", StringComparison.Ordinal));
        Assert.True(text.Contains("[BOARD run s0 on t]", StringComparison.Ordinal));
    }

    /// build.verbs: with no run in the facts (none, or an empty list) run and step are left out of the verbs, the names and the
    /// worked lines, though the caller passes them and the question has tests; nothing else changes, and the solutions and
    /// wrong-ideas lines are gone with the verb they went with.
    [Fact]
    public void FactsWithNoRunsLeaveOutRunAndStep()
    {
        var @base = BaseFacts();
        var plain = Text(@base, verbs: WithRun.Where(v => v != "run" && v != "step").ToList());
        foreach (var facts in new[] { @base, With(@base, null), With(@base, []) })
        {
            var text = Text(facts);
            var verbs = text.Split('\n').FirstOrDefault(l => l.StartsWith("Verbs that work here", StringComparison.Ordinal));
            Assert.NotNull(verbs);
            Assert.True(!verbs.Contains("run", StringComparison.Ordinal) && !verbs.Contains("step", StringComparison.Ordinal), verbs);
            Assert.True(!text.Contains("[BOARD run ", StringComparison.Ordinal) && !text.Contains("[BOARD step]", StringComparison.Ordinal)
                && !text.Contains("Runs, for run", StringComparison.Ordinal));
            Assert.True(!text.Contains("Solutions, for run", StringComparison.Ordinal) && !text.Contains("Wrong ideas, each", StringComparison.Ordinal));
            Assert.True(text == plain, "the same sheet as a client with neither verb");
        }
    }

    /// An interview has no right to run and step, so its sheet names none though the facts list runs.
    [Fact]
    public void AnInterviewSheetNeverNamesARun()
    {
        var text = Text(With(BaseFacts(), Runs), room: BoardRoom.Interview);
        Assert.True(!text.Contains("Runs, for run", StringComparison.Ordinal) && !text.Contains("[BOARD run ", StringComparison.Ordinal)
            && !text.Contains("[BOARD step]", StringComparison.Ordinal), text);
    }

    /// Every worked line of a sheet that lists runs is kept whole by the reader of a client that performs them.
    [Fact]
    public void TheWorkedRunAndStepAreReadWhole()
    {
        var facts = With(BaseFacts(), Runs);
        var sheet = new SessionSheet(new SheetFacts(facts), BoardRoom.Lesson, WithRun);
        Assert.True(sheet.WorkedLines["run"] == "run monotonic-stack on example-1" && sheet.WorkedLines["step"] == "step");
        foreach (var verb in new[] { "run", "step" })
        {
            var read = CueReader.Read($"BOARD {sheet.WorkedLines[verb]}", Lesson());
            Assert.True(read.Drops.Count == 0 && read.Tag?.Cues.Count == 1, verb);
        }
    }
}
