namespace OpenGrind.Core.Tests;

/// A system design session on the shared engine.
internal static partial class Fixtures
{
    public static ProblemDossier DesignDossier
    {
        get
        {
            var d = Dossier;
            d.Id = "hld-sample";
            d.Title = "Sample System";
            d.Examples = [];
            d.Constraints = [];
            d.Tests = [];
            d.TimePlan = new TimePlan(intro: 1, clarify: 4, approach: 5, coding: 10, testing: 15, followUps: 8, wrapUp: 2);
            d.Design = new DesignNotes(
                level: "expert", track: "High-level design", referenceDesign: "REFERENCE-DESIGN-TEXT", scale: ["About a million a day."],
                deepDives: [new FollowUp("What happens when the cache dies?", "It falls back.")]);
            return d;
        }
    }
}

public class SystemDesignPhaseTests
{
    private readonly PhaseGuards guards = new(new PhaseGuardSettings());

    private static PhaseFacts Facts(
        Phase phase, double at, double? phaseStartedAt = null, int words = 0, bool drawn = false,
        int turns = 0, bool stop = false, bool untimed = false) =>
        new(phase: phase, elapsed: at * 60, total: 45 * 60, phaseStartedAt: (phaseStartedAt ?? at) * 60,
            plan: Fixtures.DesignDossier.TimePlan, timeLimits: new TimeLimitSettings().Scaled(45), approachWords: words,
            testingTurns: turns, askedToStop: stop, untimed: untimed, designing: true, hasDrawn: drawn);

    private static bool Refused(PhaseVerdict v) => v is PhaseVerdict.Refuse;

    private static PhaseVerdict Accept => new PhaseVerdict.Accept();

    // Phases go by their design names, and coding ones stay as they are
    [Fact]
    public void Names()
    {
        Assert.Equal("High-level design", Phase.Coding.Name(SessionFormat.SystemDesign));
        Assert.Equal("Deep dive", Phase.Testing.Name(SessionFormat.SystemDesign));
        Assert.Equal("Trade-offs", Phase.FollowUps.Name(SessionFormat.SystemDesign));
        Assert.Equal("Coding", Phase.Coding.Name(SessionFormat.Coding));
    }

    // Design tags read as the engine's tags, in any spelling
    [Fact]
    public void Tags()
    {
        Assert.Equal(ControlTag.ToCoding, ControlTag.Loose("TO_DESIGN"));
        Assert.Equal(ControlTag.ToTesting, ControlTag.Loose("to deep dive"));
        Assert.Equal(ControlTag.ToFollowUps, ControlTag.Loose("TO-TRADEOFFS"));
        Assert.Equal("[TO_DEEP_DIVE]", ControlTag.ToTesting.LiteralFor(SessionFormat.SystemDesign));
        Assert.Equal("[TO_TESTING]", ControlTag.ToTesting.LiteralFor(SessionFormat.Coding));
    }

    // A reply starting with a design tag moves the phase and speaks the rest
    [Fact]
    public void Parsing()
    {
        var parser = new TalkerReplyParser();
        var output = parser.Feed("[TO_DEEP_DIVE] Alright. What happens on a miss? ").Concat(parser.Finish()).ToList();
        Assert.Contains(new TalkerReplyParser.Output.Tag(ControlTag.ToTesting), output);
        Assert.Contains(new TalkerReplyParser.Output.Sentence("Alright."), output);
    }

    // The first picture needs them to have said something
    [Fact]
    public void DesignStart()
    {
        Assert.True(Refused(guards.Verdict(ControlTag.ToCoding, Facts(Phase.Approach, at: 6, phaseStartedAt: 5))));
        Assert.Equal(Accept, guards.Verdict(ControlTag.ToCoding, Facts(Phase.Approach, at: 6, phaseStartedAt: 5, words: 20)));
        Assert.Equal(Accept, guards.Verdict(ControlTag.ToCoding, Facts(Phase.Approach, at: 6, phaseStartedAt: 5, drawn: true)));
    }

    // The deep dive needs a design, drawn or in words, and no code at all
    [Fact]
    public void DeepDive()
    {
        Assert.True(Refused(guards.Verdict(ControlTag.ToTesting, Facts(Phase.Coding, at: 12, phaseStartedAt: 10))));
        Assert.Equal(Accept, guards.Verdict(ControlTag.ToTesting, Facts(Phase.Coding, at: 12, phaseStartedAt: 10, drawn: true)));
        Assert.Equal(Accept, guards.Verdict(ControlTag.ToTesting, Facts(Phase.Coding, at: 12, phaseStartedAt: 10, words: 40)));
    }

    // Skipping the design is refused while there's time for it
    [Fact]
    public void Skipping()
    {
        Assert.True(Refused(guards.Verdict(ControlTag.ToFollowUps, Facts(Phase.Approach, at: 6, phaseStartedAt: 5))));
        Assert.True(Refused(guards.Verdict(ControlTag.ToWrapUp, Facts(Phase.Clarify, at: 2, phaseStartedAt: 1))));
        Assert.Equal(Accept, guards.Verdict(ControlTag.ToWrapUp, Facts(Phase.Clarify, at: 2, phaseStartedAt: 1, stop: true)));
    }

    // Trade-offs open after a real go at the deep dive, or by the clock
    [Fact]
    public void Tradeoffs()
    {
        Assert.True(Refused(guards.Verdict(ControlTag.ToFollowUps, Facts(Phase.Testing, at: 16, phaseStartedAt: 15, drawn: true, turns: 1))));
        Assert.True(Refused(guards.Verdict(ControlTag.ToFollowUps, Facts(Phase.Testing, at: 16, phaseStartedAt: 15, drawn: true, turns: PhaseGuards.DeepDiveTurns))));   // four quick turns are not yet a real go
        var half = 15 + Fixtures.DesignDossier.TimePlan.Minutes(Phase.Testing) / 2;
        Assert.Equal(Accept, guards.Verdict(ControlTag.ToFollowUps, Facts(Phase.Testing, at: half, phaseStartedAt: 15, drawn: true, turns: PhaseGuards.DeepDiveTurns)));
        Assert.Equal(Accept, guards.Verdict(ControlTag.ToFollowUps, Facts(Phase.Testing, at: 30, phaseStartedAt: 15, drawn: true, turns: 1)));
    }

    // A design interview's reply keeps its closing question past the cap
    [Fact]
    public async Task ADesignInterviewKeepsItsClosingQuestion()
    {
        Assert.True(await new Harness(dossier: Fixtures.DesignDossier).Read(e => e.Settings.OutputFilter.KeepsClosingQuestion));
        Assert.False(await new Harness().Read(e => e.Settings.OutputFilter.KeepsClosingQuestion));   // a coding interview's cap stays as it was
    }

    // Trade-offs keep the time until the last five minutes
    [Fact]
    public void TradeoffsKeepTheTime()
    {
        var opens = 45 * 60 - Math.Max(Fixtures.DesignDossier.TimePlan.Minutes(Phase.WrapUp) * 60, PhaseGuards.DesignClosesWithin);
        Assert.Equal(opens, guards.CloseOpensAt(Facts(Phase.FollowUps, at: 26, phaseStartedAt: 25, drawn: true)));
        Assert.True(Refused(guards.Verdict(ControlTag.ToWrapUp, Facts(Phase.FollowUps, at: 34, phaseStartedAt: 25, drawn: true))),
            "11 minutes left is no time to close");
        Assert.Equal(Accept, guards.Verdict(ControlTag.ToWrapUp, Facts(Phase.FollowUps, at: opens / 60, phaseStartedAt: 25, drawn: true)));
        Assert.Equal(Accept, guards.Verdict(ControlTag.ToWrapUp, Facts(Phase.FollowUps, at: 34, phaseStartedAt: 25, drawn: true, stop: true)));
        Assert.Equal(Accept, guards.Verdict(ControlTag.End, Facts(Phase.FollowUps, at: 41, phaseStartedAt: 25, drawn: true)));   // a goodbye with four minutes left
    }

    // Learn has no clock: the same moves, on the work alone
    [Fact]
    public void Learn()
    {
        Assert.True(Refused(guards.Verdict(ControlTag.ToTesting, Facts(Phase.Coding, at: 200, phaseStartedAt: 10, untimed: true))));
        Assert.Equal(Accept, guards.Verdict(ControlTag.ToTesting, Facts(Phase.Coding, at: 200, phaseStartedAt: 10, drawn: true, untimed: true)));
        Assert.True(Refused(guards.Verdict(ControlTag.End, Facts(Phase.Testing, at: 200, phaseStartedAt: 10, drawn: true, untimed: true))));
        Assert.Equal(Accept, guards.Verdict(ControlTag.End, Facts(Phase.FollowUps, at: 200, phaseStartedAt: 10, drawn: true, untimed: true)));
    }

    // The "Not yet" lines use the design's tags
    [Fact]
    public void Notes()
    {
        var note = guards.Note(Facts(Phase.Coding, at: 12, phaseStartedAt: 10));
        Assert.True(note?.Contains("[TO_DEEP_DIVE]", StringComparison.Ordinal) == true);
        Assert.Null(guards.Note(Facts(Phase.Coding, at: 12, phaseStartedAt: 10, drawn: true)));
    }

    // Directives talk about the board, not code
    [Fact]
    public void Directives()
    {
        var format = SessionFormat.SystemDesign;
        Directive[] all =
        [
            new Directive.Intro("Sam", 45), new Directive.TimeWarning("10 minutes"), new Directive.OverBudget(Phase.Coding), new Directive.OverBudget(Phase.Testing),
            new Directive.MoveRefused(ControlTag.ToTesting, Phase.Coding, "no design yet"), new Directive.WordlessMove(ControlTag.ToCoding, Phase.Coding, true),
        ];
        foreach (var directive in all)
        {
            var text = directive.TextFor(format).ToLowerInvariant();
            Assert.True(!text.Contains("[to_coding]", StringComparison.Ordinal) && !text.Contains("[to_testing]", StringComparison.Ordinal)
                && !text.Contains("code it", StringComparison.Ordinal) && !text.Contains("run the tests", StringComparison.Ordinal), text);
        }
        Assert.True(new Directive.OverBudget(Phase.Coding).Text.Contains("[TO_TESTING]", StringComparison.Ordinal), "coding keeps its own wording");
    }
}

public class SystemDesignPromptTests
{
    private readonly InterviewConfig interview = new(Fixtures.DesignDossier, durationMinutes: 45, mode: IOMode.Voice);
    private InterviewConfig Learn => interview with { Purpose = SessionPurpose.Learn };

    // Each role has its own prompt, with nothing left to fill
    [Fact]
    public void Prompts()
    {
        var talker = new TalkerPrompt(interview).SystemPrompt;
        Assert.Contains("system design interview", talker, StringComparison.Ordinal);
        Assert.Contains("Requirements 4 min", talker, StringComparison.Ordinal);
        Assert.Contains("[TO_DEEP_DIVE]", talker, StringComparison.Ordinal);
        Assert.DoesNotContain("{{", talker, StringComparison.Ordinal);
        var teacher = new TalkerPrompt(Learn).SystemPrompt;
        Assert.Contains("working through one system design question", teacher, StringComparison.Ordinal);
        Assert.DoesNotContain("{{", teacher, StringComparison.Ordinal);
        Assert.DoesNotContain("{{", new ThinkerSession(interview).SystemPrompt, StringComparison.Ordinal);
        Assert.DoesNotContain("{{", new ThinkerSession(Learn).SystemPrompt, StringComparison.Ordinal);
    }

    // The voices never see the reference design; the watcher and the report do
    [Fact]
    public void Reference()
    {
        var d = Fixtures.DesignDossier;
        Assert.DoesNotContain("REFERENCE-DESIGN-TEXT", DossierRenderer.Render(d, DossierRenderer.Audience.Talker), StringComparison.Ordinal);
        Assert.DoesNotContain("REFERENCE-DESIGN-TEXT", DossierRenderer.Render(d, DossierRenderer.Audience.Teacher), StringComparison.Ordinal);
        Assert.Contains("REFERENCE-DESIGN-TEXT", DossierRenderer.Render(d, DossierRenderer.Audience.Thinker), StringComparison.Ordinal);
        Assert.Contains("REFERENCE-DESIGN-TEXT", DossierRenderer.Render(d, DossierRenderer.Audience.Report), StringComparison.Ordinal);
    }

    // A design dossier has no signature to show, and says what to push on
    [Fact]
    public void Rendering()
    {
        var text = DossierRenderer.Render(Fixtures.DesignDossier, DossierRenderer.Audience.Talker);
        Assert.DoesNotContain("### Signature", text, StringComparison.Ordinal);
        Assert.Contains("### Scale", text, StringComparison.Ordinal);
        Assert.Contains("What happens when the cache dies?", text, StringComparison.Ordinal);
        Assert.StartsWith("## Sample System (expert; High-level design)", text, StringComparison.Ordinal);
    }

    // A system design interviewer doesn't draw; a system design mentor does
    [Fact]
    public void Drawing()
    {
        Assert.Equal(BoardDrawingPolicy.Off, interview.DrawingPolicy);
        Assert.Equal(BoardDrawingPolicy.DesignTeaching, Learn.DrawingPolicy);
    }

    // The live state talks about the board, and code stays out of it
    [Fact]
    public void TurnState()
    {
        var state = new TalkerTurnState(elapsed: 600, totalDuration: 2700, phase: Phase.Coding, phaseElapsed: 10, phaseBudget: 600, language: CodeLanguage.Python);
        state.Format = SessionFormat.SystemDesign;
        Assert.Contains("nothing is on the whiteboard", state.WorkSoFar, StringComparison.Ordinal);
        state.DrewAgo = 12;
        var text = state.Render();
        Assert.Contains("they have drawn on the whiteboard", text, StringComparison.Ordinal);
        Assert.Contains("Phase: high-level design", text, StringComparison.Ordinal);
        Assert.DoesNotContain("editor", text, StringComparison.Ordinal);
    }

    // The thinker's schema has no code review, and its evidence uses the design's dimensions
    [Fact]
    public void Schema()
    {
        var text = OpenGrind.Core.Notebook.Schema(SessionFormat.SystemDesign).CompactText;
        Assert.DoesNotContain("codeReview", text, StringComparison.Ordinal);
        Assert.Contains("deepDive", text, StringComparison.Ordinal);
        Assert.Contains("codeReview", OpenGrind.Core.Notebook.Schema().CompactText, StringComparison.Ordinal);
    }

    // A notebook with no code review still reads
    [Fact]
    public void Notebook()
    {
        var reply = """{"summary":"s","understanding":{"level":"understood","evidence":"e"},"approach":{"current":"none","description":"","correctness":"none","concerns":[]},"flags":{"misunderstanding":0,"wrongApproach":0,"stuck":0,"rambling":0,"offTrack":0},"cutIn":{"should":false,"reason":"none","confidence":0,"line":null},"hint":{"levelGiven":0,"due":false,"nextLevel":null,"wording":null},"playbook":[],"phaseAdvice":{"moveTo":null,"reason":""},"newClarifications":[],"evidence":[{"minute":3,"dimension":"deepDive","polarity":"positive","observation":"o","quote":null}]}""";
        var notebook = StructuredReply.Decode(CoreJson.Default.Notebook, reply);
        Assert.Equal(RubricDimension.DeepDive, notebook.Evidence.FirstOrDefault()?.Dimension);
        Assert.Equal(OpenGrind.Core.Notebook.CodeReviewType.StatusType.NotStarted, notebook.CodeReview.Status);
    }

    // The report's request uses the design template and has no code in it
    [Fact]
    public void Report()
    {
        var input = new ReportInput(
            interview, [new TranscriptEntry(Speaker.Candidate, "hello", 1, end: 2)], codeTimeline: [], testRuns: [], evidence: [],
            finalNotebook: null, phaseTimeline: [new PhaseMark(Phase.Coding, 600)], hintLevelGiven: 0, endReason: EndReason.Completed, elapsed: 900);
        var request = new ReportGenerator().Request(input);
        Assert.True(request.System.FirstOrDefault()?.Text.Contains("system design interview", StringComparison.Ordinal) == true);
        var session = ReportGenerator.RenderSession(input);
        Assert.True(!session.Contains("Code timeline", StringComparison.Ordinal) && !session.Contains("Test runs", StringComparison.Ordinal));
        Assert.Contains("High-level design 10:00", session, StringComparison.Ordinal);
    }

    // A coding interview's report keeps its own template
    [Fact]
    public void CodingReport()
    {
        var input = new ReportInput(
            new InterviewConfig(Fixtures.Dossier), [], codeTimeline: [], testRuns: [], evidence: [], finalNotebook: null,
            phaseTimeline: [], hintLevelGiven: 0, endReason: EndReason.Completed, elapsed: 60);
        var request = new ReportGenerator().Request(input);
        Assert.True(request.System.FirstOrDefault()?.Text.Contains("coding interview", StringComparison.Ordinal) == true);
        Assert.Contains("Code timeline", ReportGenerator.RenderSession(input), StringComparison.Ordinal);
    }
}

public class ReportScoreTests
{
    private static Report.OptimalSolutionType NoSolution => new("", "", "", "", "", "", "");

    // A score is read, kept in range, and comes from the signal when missing
    [Fact]
    public void Scores()
    {
        var reply = """{"overall":"hire","headline":"h","dimensions":[{"dimension":"coding","signal":"hire","score":5,"summary":"s","evidence":[]},{"dimension":"testing","signal":"leanNoHire","summary":"s","evidence":[]},{"dimension":"complexity","signal":"hire","score":9,"summary":"s","evidence":[]}]}""";
        var report = StructuredReply.Decode(CoreJson.Default.Report, reply);
        Assert.Equal([5, 2, 5], report.Dimensions.Select(d => d.Score).ToList());
    }

    // Strengths and focus areas keep their parts
    [Fact]
    public void Insights()
    {
        var reply = """{"overall":"hire","headline":"h","dimensions":[],"strengths":[{"title":"Traced it","detail":"d","dimension":"testing","minute":3}],"focusAreas":[{"title":"Ask early","detail":"d","dimension":"communication","minute":null,"nextTime":"Ask first."}]}""";
        var report = StructuredReply.Decode(CoreJson.Default.Report, reply);
        Assert.True(report.Strengths.FirstOrDefault()?.Dimension == RubricDimension.Testing && report.Strengths.FirstOrDefault()?.Minute == 3);
        Assert.Equal("Ask first.", report.FocusAreas.FirstOrDefault()?.NextTime);
        Assert.True(report.ToWorkOn.FirstOrDefault()?.Contains("Next time: Ask first.", StringComparison.Ordinal) == true);
    }

    // An older report's plain lines still show
    [Fact]
    public void Older()
    {
        var reply = """{"overall":"hire","headline":"h","dimensions":[],"wentWell":["Traced it"],"toWorkOn":["Ask early"]}""";
        var report = StructuredReply.Decode(CoreJson.Default.Report, reply);
        Assert.True(report.Strengths.Select(s => s.Title).SequenceEqual(["Traced it"]) && report.FocusAreas.Select(s => s.Title).SequenceEqual(["Ask early"]));
    }

    // A report round-trips through its file
    [Fact]
    public void RoundTrip()
    {
        var report = new Report(
            Report.HireSignal.Hire, "h",
            [new Report.DimensionAssessment(RubricDimension.Architecture, Report.HireSignal.Hire, "s", [], score: 4)],
            [new Report.Insight("t", "d", RubricDimension.Architecture, 2)],
            [new Report.Insight("f", nextTime: "n")], [], NoSolution);
        var back = System.Text.Json.JsonSerializer.Deserialize(
            System.Text.Json.JsonSerializer.SerializeToUtf8Bytes(report, CoreJson.Default.Report), CoreJson.Default.Report)!;
        Assert.Equivalent(report, back, strict: true);
    }

    // The rows keep a fixed order, whatever order the model wrote them in
    [Fact]
    public void Order()
    {
        var rows = new[] { RubricDimension.Communication, RubricDimension.Coding, RubricDimension.ProblemSolving }
            .Select(d => new Report.DimensionAssessment(d, Report.HireSignal.Hire, "", [], score: 3)).ToList();
        var report = new Report(Report.HireSignal.Hire, "", rows, [], [], [], NoSolution);
        Assert.Equal([RubricDimension.ProblemSolving, RubricDimension.Coding, RubricDimension.Communication],
            report.DimensionsInRubricOrder(SessionFormat.Coding).Select(d => d.Dimension).ToList());
    }

    // Nothing is called strongest or weakest when every score is the same
    [Fact]
    public void Standouts()
    {
        static Report Make(int[] scores)
        {
            var rows = RubricDimension.Dimensions(SessionFormat.Coding).Zip(scores)
                .Select(p => new Report.DimensionAssessment(p.First, Report.HireSignal.Hire, "", [], score: p.Second)).ToList();
            return new Report(Report.HireSignal.Hire, "", rows, [], [], [], NoSolution);
        }
        Assert.Null(Make([3, 3, 3]).Strongest(SessionFormat.Coding));
        Assert.Equal(RubricDimension.Coding, Make([3, 5, 1]).Strongest(SessionFormat.Coding)?.Dimension);
        Assert.Equal(RubricDimension.Testing, Make([3, 5, 1]).Weakest(SessionFormat.Coding)?.Dimension);
    }

    // The report's schema names the format's dimensions
    [Fact]
    public void Schema()
    {
        var design = Report.Schema(SessionFormat.SystemDesign).CompactText;
        Assert.True(design.Contains("deepDive", StringComparison.Ordinal) && !design.Contains("problemSolving", StringComparison.Ordinal));
        var coding = Report.Schema().CompactText;
        Assert.True(coding.Contains("problemSolving", StringComparison.Ordinal) && !coding.Contains("deepDive", StringComparison.Ordinal));
    }
}
