using static OpenGrind.Core.Tests.EngineGuardTests;
namespace OpenGrind.Core.Tests;

/// Running a solution on the board, the host's part: a scene's members count as on the board, a run's own
/// figures count the moment its cue is read, the run line gives the teacher's words their numbers and rides after the report text,
/// and a reply holds one plain step. The session is given the verbs a later engine adds, which this build's client.json lacks.
/// The engine is the one of CueTimingTests.cs, on a conformance sheet's facts with a run written for the test.
public class CueRunHostTests
{
    internal static readonly List<JSONValue> Runs =
    [
        JSONValue.Parse("""{"solution": "walk", "test": "ex", "steps": 3, "by": "loop", "shows": ["xs", "total"]}"""),
    ];

    internal static BoardReport.Figure Scene(List<string>? members) =>
        new(id: "walk", form: "scene", title: "walk", made: "code", members: members);

    private static async Task<CueHarness> Lesson(List<JSONValue>? runs = null)
    {
        var (@base, _) = CueTimingTests.WorkedLines(BoardRoom.Lesson, needs: has => has.Tests, count: 1);
        Assert.True(@base is JSONValue.Object);
        var obj = new Dictionary<string, JSONValue>(@base.ObjectValue!);
        var figures = new List<JSONValue>(obj.TryGetValue("figures", out var existing) ? existing.ArrayValue ?? [] : [])
        {
            JSONValue.Parse("""{"id": "f", "parts": ["a", "b"], "groups": []}"""),
        };
        obj["figures"] = new JSONValue.Array(figures);
        obj["runs"] = new JSONValue.Array(runs ?? Runs);
        var h = new CueHarness(new JSONValue.Object(obj), SessionPurpose.Learn, mode: IOMode.Text);
        var client = ClientInfo.Current with { Verbs = [.. ClientInfo.Current.Verbs, "run", "step"] };
        await h.Engine.Actor.Run(() => h.Engine.UseBoardClient(client));
        await h.StartThroughIntro();
        return h;
    }

    /// Appendix A item 6 of the plan. A scene on the board holds figures an address may name before its colon, and the page
    /// performs such a cue. The host used to count only the report's figure ids, so a cue on a member waited for a figure that
    /// was never to be shown, and was dropped not-shown when the reply ended. With the members in the report it goes.
    [Fact]
    public async Task ACueOnASceneMemberGoesWhenTheReportListsIt()
    {
        var h = await Lesson();
        await h.Engine.BoardReport(new BoardReport(through: 0, figures: [Scene(["xs", "total"])]));
        await h.Typed("Where?", "Look at [BOARD point xs:0] the first one, and [BOARD point total:all] the total.");
        Assert.Equal(["point xs:0", "point total:all"], await h.Cues());
        Assert.Empty(await h.Read(e => e.DrawingProblems));
    }

    /// The same cue against a report with no members, which is what the page sent before: dropped, as the fault was.
    [Fact]
    public async Task WithNoMembersInTheReportAMemberIsNotOnTheBoard()
    {
        var h = await Lesson();
        await h.Engine.BoardReport(new BoardReport(through: 0, figures: [Scene(null)]));
        await h.Typed("Where?", "Look at [BOARD point xs:0] the first one.");
        Assert.Empty(await h.Cues());
        await h.Typed("Okay.", "Go on.");
        Assert.True(h.State(2).Contains("not-shown: xs is not on the board"), h.State(2));
    }

    /// Members leave with their scene: a clear of the scene takes them off the board for the rest of the reply.
    [Fact]
    public async Task ClearingASceneTakesItsMembersOff()
    {
        var h = await Lesson();
        await h.Engine.BoardReport(new BoardReport(through: 0, figures: [Scene(["xs"])]));
        await h.Typed("Next.", "[BOARD clear walk] Gone. Look at [BOARD point xs:0] it.");
        Assert.Equal(["clear walk"], await h.Cues());
    }

    /// A run cue puts up its scene and the figures facts.runs lists it showing, so a cue of the same reply may address one
    /// before the page has reported; a run the facts do not list puts up nothing the host can name, and the cue on it is told.
    [Fact]
    public async Task ARunPutsUpItsFiguresForTheRestOfTheReply()
    {
        var h = await Lesson();
        await h.Engine.BoardReport(new BoardReport(through: 0, figures: []));
        await h.Typed("Show me.", "[BOARD run walk on ex] Here it runs. Look at [BOARD point xs:0] this list.");
        Assert.Equal(["run walk on ex", "point xs:0"], await h.Cues());
        // The host still holds the first run's figures, so another point at them goes; a run the facts don't list names none.
        await h.Typed("And?", "[BOARD run other on ex] Here it runs. Look at [BOARD point total:all] this one.");
        Assert.Equal(["run walk on ex", "point xs:0", "run other on ex", "point total:all"], await h.Cues());
    }

    [Fact]
    public async Task ARunTheFactsDoNotListNamesNoFigure()
    {
        var h = await Lesson();
        await h.Engine.BoardReport(new BoardReport(through: 0, figures: []));
        await h.Typed("Show me.", "[BOARD run other on ex] Here it runs. Look at [BOARD point xs:0] this list.");
        Assert.True((await h.Cues()).SequenceEqual(["run other on ex"]), "the page will refuse the run; the point is told");
        await h.Typed("Okay.", "Go on.");
        Assert.True(h.State(2).Contains("not-shown: xs is not on the board"), h.State(2));
    }

    /// One plain step a reply: the second, in the same tag or another of the reply, is dropped and told; the next reply may step
    /// again, and a numbered step never counts.
    [Fact]
    public async Task AReplyHoldsOnePlainStep()
    {
        var h = await Lesson();
        await h.Typed("Go.", "[BOARD step] One. [BOARD step] Two. [BOARD step 1] Back to the first.");
        Assert.Equal(["step", "step 1"], await h.Cues());
        await h.Typed("Again.", "[BOARD step] Next one.");
        Assert.True((await h.Cues()).SequenceEqual(["step", "step 1", "step"]), "the count is a reply's");
        await h.Typed("Okay.", "Go on.");
        var told = h.GuardNotes();
        Assert.True(told.Count == 1 && told[0].Contains("too-many", StringComparison.Ordinal) && told[0].Contains("one step a reply", StringComparison.Ordinal), string.Join("|", told));
        Assert.True(h.State(2).Contains("too-many: one step a reply"), $"told on the turn after the reply: {h.State(2)}");
    }

    /// The run line is given: a number the page's last run line holds, now or next, may stand in a callout's words; one it does
    /// not hold is refused as any other.
    [Fact]
    public async Task TheRunLineGivesTheTeachersWordsTheirNumbers()
    {
        var h = await Lesson();
        var run = new BoardReport.RunType(solution: "walk", test: "ex", step: 1, last: 3,
            text: "Run walk on ex: step 1 of 3, a pass of a loop each. Now: i 0. This step: i 0. Next: i 1, total 49.");
        await h.Engine.BoardReport(new BoardReport(through: 1, figures: [new BoardReport.Figure(id: "f", form: "row", title: "f", made: "menu")], run: run));
        await h.Typed("What next?", "[BOARD callout f:a \"adds 49 here\"] That adds it. [BOARD callout f:b \"adds 58 here\"] And this.");
        Assert.Equal(["callout f:a \"adds 49 here\""], await h.Cues());
        Assert.Contains(h.GuardNotes(), n => n.Contains("typed-number", StringComparison.Ordinal) && n.Contains("58", StringComparison.Ordinal));
    }

    /// The run line goes to the model after the report's text, on a line of its own, whenever it gets the report, and not again
    /// while the report is as it was; a step that changes only the run line is a changed report.
    [Fact]
    public async Task TheRunLineFollowsTheReportText()
    {
        var h = await Lesson();
        static BoardReport.RunType Run(int step) =>
            new(solution: "walk", test: "ex", step: step, last: 3, text: $"Run walk on ex: step {step} of 3.");
        await h.Engine.BoardReport(new BoardReport(through: 1, text: "On the board, oldest first:", run: Run(1)));
        await h.Typed("One.", "Okay.");
        Assert.True(h.State(1).Contains("On the board, oldest first:\nRun walk on ex: step 1 of 3."), h.State(1));
        await h.Typed("Two.", "Okay.");
        Assert.True(h.State(2).Contains(InterviewEngine.ReportUnchanged) && !h.State(2).Contains("Run walk on ex"), h.State(2));
        await h.Engine.BoardReport(new BoardReport(through: 1, text: "On the board, oldest first:", run: Run(2)));
        await h.Typed("Three.", "Okay.");
        Assert.True(h.State(3).Contains("Run walk on ex: step 2 of 3.") && !h.State(3).Contains("step 1 of 3"), h.State(3));
    }

    /// A run line longer than report.runMost, from a page that did not cut it, is cut to it and ends in an ellipsis.
    [Fact]
    public void ALongRunLineIsHeldToItsSize()
    {
        var @long = new string('x', 500);
        var cut = InterviewEngine.Clamped(@long, InterviewEngine.RunMost);
        Assert.True(InterviewEngine.RunMost == 320 && CueScalars.Count(cut) == 320 && cut.EndsWith("x…", StringComparison.Ordinal));
        Assert.Equal("short", InterviewEngine.Clamped("short", 320));
    }
}
