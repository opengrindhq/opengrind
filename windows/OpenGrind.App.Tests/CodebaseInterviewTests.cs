using System.Diagnostics;
using OpenGrind.Core;
using OpenGrind.LLM;
using OpenGrind.Session;

namespace OpenGrind.App.Tests;

/// A Codebase Interview in the room: the work log reaches the interviewer, and what is said reaches the work log.
/// Twin of mac/Tests/OpenGrindAppTests/CodebaseInterviewTests.swift; its second test, Finish through the room's `PracticeModel`, is checked in
/// the VM's tour, as the room can't be compiled here.
public class CodebaseInterviewRoomTests
{
    private static ProblemDossier Dossier(CodebaseQuestion question)
    {
        var notes = JSONValue.Parse("""
            {"schema":1,"orientation":"Show them the files.","minutes":{"inherited-project":{"intro":5,"fix":25,"build":25,"wrap-up":5}},
             "probes":{"fix":[{"ask":"Which test shows it?","listen":"The far one."}]},"watch":[],"wrapUp":"Ask what they would change."}
            """);
        var held = new CodebaseHeldBack(
            bugs: [new CodebaseHeldBack.Bug("D1", null, "A carry is lost.", ["fix-example"], ["carry"], "fix")], explain: [],
            reference: new CodebaseHeldBack.ReferenceType([], []), chapter: null, dossier: notes, wrong: null);
        return question.InterviewDossier(CodebaseFormat.InheritedProject, held, CodeLanguage.Python)!;
    }

    private sealed class Seen
    {
        private readonly Lock gate = new();
        private readonly List<string> items = [];
        public void Add(string text) { lock (gate) items.Add(text); }
        public List<string> All { get { lock (gate) return [.. items]; } }
    }

    private static ChatModels Models(Seen talkerSaw)
    {
        var talker = new ScriptedChatModel(
            new ScriptedChatModel.Script.Handler((request, _) =>
            {
                var all = string.Join("\n", request.Messages.SelectMany(m => m.Content.OfType<ContentBlock.Text>().Select(t => t.Value)));
                talkerSaw.Add(all);
                return Task.FromResult(new ScriptedChatModel.Response("Before you run that, walk me through it.", usage: new Usage(inputTokens: 10, outputTokens: 10)));
            }),
            ScriptedChatModel.Pacing.Instant, providerName: "fake-talker");
        var thinker = new ScriptedChatModel(
            new ScriptedChatModel.Script.Handler((_, _) => Task.FromResult(new ScriptedChatModel.Response("{}", usage: new Usage(inputTokens: 1, outputTokens: 1)))),
            ScriptedChatModel.Pacing.Instant, providerName: "fake-thinker");
        return new ChatModels(talker, thinker, thinker);
    }

    /// Waits for the thing itself: failing as hung only after a long limit, which a healthy run on a busy machine never comes near.
    private static async Task Eventually(string what, Func<bool> condition)
    {
        var watch = Stopwatch.StartNew();
        while (watch.Elapsed < TimeSpan.FromSeconds(240))
        {
            if (condition()) return;
            await Task.Delay(1);
        }
        throw new TimeoutException($"Timed out waiting for {what}");
    }

    [Fact]
    public async Task TheWorkLogReachesTheInterviewerAndWhatIsSaidReachesTheWorkLog()
    {
        var question = Codebase.Question();
        var saw = new Seen();
        var setup = new InterviewSetup(Dossier(question), CodeLanguage.Python, durationMinutes: 60, mode: IOMode.Text, kind: SessionKind.Interview);
        var interview = new InterviewSession(setup, new OpenGrindSettings(),
            new SessionServices(new SessionServices.ModelsSource.Provided(Models(saw)), runner: null, store: null, baseEngineSettings: DemoInterview.EngineSettings));
        await interview.Prepare();
        await interview.Start();
        var assistant = CodebaseDemoAssistant.Make(CodebaseFormat.InheritedProject, ScriptedChatModel.Pacing.Instant);
        var session = new CodebaseSession(question, CodebaseFormat.InheritedProject, CodeLanguage.Python, new FailingHiddenRunner(), new ManualClock(), assistant);
        var link = new CodebaseInterviewLink(interview, session);
        session.Open("pkg/a.py");
        await session.Ask("What does a.py do?");
        if (session.Chat.Last().Reply.CodeBlocks.FirstOrDefault() is { } block) session.Paste(block, "pkg/a.py", block);
        link.Draft = "I'll start with the failing test.";
        link.Send();
        // The interviewer's reply reaches the log after the talker has seen the page, so each thing asserted below is waited for.
        await Eventually("the candidate's line in the work log, the interviewer's page and the interviewer's reply in the work log", () =>
            session.Log.Lines.Any(l => l.Action is CodebaseAction.Say { Who: CodebaseAction.Speaker.Candidate } say && say.Text.Contains("failing test", StringComparison.Ordinal))
            && saw.All.Any(text => text.Contains("failing test", StringComparison.Ordinal))
            && session.Log.Lines.Any(l => l.Action is CodebaseAction.Say { Who: CodebaseAction.Speaker.Interviewer }));
        var seen = string.Join("\n", saw.All);
        Assert.Contains("[opened pkg/a.py]", seen);
        Assert.Contains("asked the assistant", seen);
        await link.End();
        Assert.True(link.Ended);
    }
}

/// The Codebase call's rules (2 Dec): the clock's plan, the step line, the words for who is doing what, where the column is, and the assistant's
/// sight line in an Interview. Twin of the Mac's `CodebaseCallTests`.
public class CodebaseCallTests
{
    private static readonly List<CodebaseCallPlan.Step> Steps =
    [
        new("Intro", 5), new("Explain", 10), new("Fix", 20), new("Wrap-up", 5),
    ];

    [Fact]
    public void TheStepsAreTheDossiersMinutesForTheFormat()
    {
        List<CodebasePhase> phases =
        [
            new("explain", "Explain the code", CodebasePhaseKind.Explain, "Say what it does."),
            new("fix", "Fix the answers", CodebasePhaseKind.Fix, "Two answers are wrong."),
        ];
        var steps = CodebaseCallPlan.StepsOf(phases, new() { ["intro"] = 5, ["explain"] = 10, ["fix"] = 20, ["wrap-up"] = 5 });
        Assert.Equal(["Intro", "Explain", "Fix", "Wrap-up"], steps.Select(s => s.Title));
        Assert.Equal([5.0, 10, 20, 5], steps.Select(s => s.Minutes));
        // A minute the dossier leaves out takes the engine's own default, and the intro and wrap-up keep its floors.
        var thin = CodebaseCallPlan.StepsOf(phases, new() { ["intro"] = 1, ["wrap-up"] = 1 });
        Assert.Equal([2.0, 10, 10, 3], thin.Select(s => s.Minutes));
        Assert.Equal("Speed up", CodebaseCallPlan.TitleOf(CodebasePhaseKind.SpeedUp));
    }

    [Fact]
    public void TheStepFollowsTheEngineAndTheOpenPhases()
    {
        Assert.Equal(0, CodebaseCallPlan.StepOf(Phase.NotStarted, 1, 2));
        Assert.Equal(0, CodebaseCallPlan.StepOf(Phase.Intro, 1, 2));
        Assert.Equal(2, CodebaseCallPlan.StepOf(Phase.Clarify, 2, 2));
        Assert.Equal(1, CodebaseCallPlan.StepOf(Phase.Coding, 1, 2));
        Assert.Equal(2, CodebaseCallPlan.StepOf(Phase.Coding, 2, 2));
        Assert.Equal(3, CodebaseCallPlan.StepOf(Phase.FollowUps, 1, 2));
        Assert.Equal(3, CodebaseCallPlan.StepOf(Phase.Ended, 2, 2));
    }

    [Fact]
    public void AStepIsNotedOnceWhenFirstSeen()
    {
        Assert.Equal([0.0], CodebaseCallPlan.Noting([], 0, 0));
        Assert.Equal([0.0], CodebaseCallPlan.Noting([0], 0, 30));
        Assert.Equal([0.0, 400, 400], CodebaseCallPlan.Noting([0], 2, 400));
    }

    [Fact]
    public void TheBarFillsAsTimePassesAndTheLineSaysWhereTheRoundIs()
    {
        var plan = new CodebaseCallPlan(Steps, [0, 300], 540);
        Assert.Equal(1, plan.Current);
        Assert.Equal("Explain · 4 of 10 min", plan.StepLine);
        Assert.Equal("Explain · 4/10", plan.ShortStepLine);
        Assert.False(plan.IsOver);
        Assert.Equal([new(5, 1, 0), new(10, 0.4, 0), new(20, 0, 0), new CodebaseCallPlan.Segment(5, 0, 0)], plan.Segments);
    }

    [Fact]
    public void AStepPastItsPlanGetsAPaleEndAndSaysSo()
    {
        // Ten minutes and 59 seconds of a ten-minute step is still on plan.
        var onPlan = new CodebaseCallPlan(Steps, [0, 300], 959);
        Assert.Equal("Explain · 10 of 10 min", onPlan.StepLine);
        Assert.Equal(new CodebaseCallPlan.Segment(10, 1, 0), onPlan.Segments[1]);
        var late = new CodebaseCallPlan(Steps, [0, 300], 1080);
        Assert.True(late.IsOver);
        Assert.Equal("Explain · 3 min past its 10", late.StepLine);
        Assert.Equal("Explain · +3", late.ShortStepLine);
        Assert.Equal(1, late.Segments[1].Filled);
        Assert.True(Math.Abs(late.Segments[1].Over - 180.0 / 780.0) < 1e-9);
        // A step that ran over keeps its pale end once the round has moved on.
        var after = new CodebaseCallPlan(Steps, [0, 300, 1080], 1200);
        Assert.Equal("Fix · 2 of 20 min", after.StepLine);
        Assert.True(Math.Abs(after.Segments[1].Over - 180.0 / 780.0) < 1e-9);
        Assert.Equal(0.1, after.Segments[2].Filled);
    }

    [Fact]
    public void TheCallSaysWhoIsDoingWhat()
    {
        Assert.Equal("listening", CodebaseCallWords.State(InterviewerState.Listening, candidateSpeaking: false, muted: false, ended: false));
        Assert.Equal("hears you", CodebaseCallWords.State(InterviewerState.Listening, candidateSpeaking: true, muted: false, ended: false));
        Assert.Equal("can't hear you", CodebaseCallWords.State(InterviewerState.Idle, candidateSpeaking: false, muted: true, ended: false));
        Assert.Equal("speaking", CodebaseCallWords.State(InterviewerState.Speaking, candidateSpeaking: false, muted: true, ended: false));
        Assert.Equal("thinking", CodebaseCallWords.State(InterviewerState.Thinking, candidateSpeaking: false, muted: false, ended: false));
        Assert.Equal("ended", CodebaseCallWords.State(InterviewerState.Speaking, candidateSpeaking: false, muted: false, ended: true));
        Assert.Equal("Sam is listening", CodebaseCallWords.DockLine("Sam", InterviewerState.Listening, candidateSpeaking: false, muted: false));
        Assert.Equal("Sam hears you", CodebaseCallWords.DockLine("Sam", InterviewerState.Speaking, candidateSpeaking: true, muted: false));
        Assert.Equal("Muted", CodebaseCallWords.DockLine("Sam", InterviewerState.Speaking, candidateSpeaking: false, muted: true));
        Assert.Equal("You're muted. Ava can't hear you.", CodebaseCallWords.MutedLine("Ava"));
    }

    [Fact]
    public void TheColumnMovesBetweenTheCallAndTheAssistantAndTheCallNeverGoes()
    {
        // A, the call open, is the default; opening the assistant folds the call to its bar (C).
        Assert.Equal(CodebaseColumnState.Assistant, CodebaseColumnState.Call.OpeningAssistant);
        Assert.Equal(CodebaseColumnState.Both, CodebaseColumnState.Assistant.OpeningCall);
        Assert.Equal(CodebaseColumnState.Assistant, CodebaseColumnState.Both.FoldingCall);
        Assert.Equal(CodebaseColumnState.Call, CodebaseColumnState.Both.FoldingAssistant);
        Assert.Equal(CodebaseColumnState.Call, CodebaseColumnState.Assistant.FoldingAssistant);
        Assert.Equal(CodebaseColumnState.Both, CodebaseColumnState.Both.OpeningAssistant);
        Assert.Equal(CodebaseColumnState.Call, CodebaseColumnState.Call.OpeningCall);
        Assert.Equal(CodebaseColumnState.Both, CodebaseColumnState.Assistant.OnTranscriptKey);
        Assert.Equal(CodebaseColumnState.Call, CodebaseColumnState.Both.OnTranscriptKey);
        Assert.True(CodebaseColumnState.Assistant.CallIsBar);
        Assert.True(CodebaseColumnState.Call.AssistantFolded);
        Assert.Equal(0.25, CodebaseColumnState.CallShare(0.1));
        Assert.Equal(0.66, CodebaseColumnState.CallShare(0.9));
        Assert.Equal(0.5, CodebaseColumnState.CallShare(0.5));
    }

    [Fact]
    public void TheAssistantSaysTheInterviewerSeesWhatIsAskedOfIt()
    {
        Assert.Equal("It sees the code and what you attach, not runs or test results unless you attach them.", CodebaseAssistantPanel.SightLine(null));
        Assert.Equal("Sees the code and what you attach, not runs or test results unless you attach them. Sam sees what you ask here.", CodebaseAssistantPanel.SightLine("Sam"));
    }
}

/// A Codebase report's skill rows: an Interview's on 5, a review's on 4, each with its change since the last one on this question, its line
/// over the earlier ones, and the work log moments with their pins' numbers.
public class CodebaseReportRowsTests
{
    private static readonly List<CodebaseWorkLogLine> Log =
        [new CodebaseWorkLogLine(1, 20_000, new CodebaseAction.Open("Zone.java")), new CodebaseWorkLogLine(2, 90_000, new CodebaseAction.Run("fix", 1, 3))];

    private static CodebaseReport MakeReport(CodebaseReportKind kind, int?[] scores)
    {
        var attempt = new CodebaseAttempt(
            question: "q", format: CodebaseFormat.InheritedProject, language: CodeLanguage.Java, project: new BuildProject(CodeLanguage.Java, [], "Main.java"),
            phasesOpened: [], phasesPassed: [], answers: [], chat: [], log: Log, lastRun: null, submission: null, seconds: 120);
        var dimensions = Enum.GetValues<CodebaseDimension>().Zip(scores)
            .Select(p => new CodebaseReport.DimensionType(p.First, p.Second, "Sample summary.", [new CodebaseReport.Moment(1, "Sample moment.")])).ToList();
        var interview = kind == CodebaseReportKind.Interview;
        return new CodebaseReport(
            kind, CodebaseFormat.InheritedProject, [], new CodebaseMeasures(attempt, [], [], [], [], []), new CodebaseStrip(Log, 120), "Sample headline.",
            dimensions, [], [], 0, interview ? Report.HireSignal.LeanHire : null, interview ? 5 : null);
    }

    [Fact]
    public void AnInterviewsRowsAreOnFiveWithChangeLineAndMoments()
    {
        var report = MakeReport(CodebaseReportKind.Interview, [4, 5, 2, 2, 4, null]);
        List<SessionTimeline.Pin> pins = [new(SessionTimeline.PinID(CodebaseDimension.ReadingTheCode, 0), 3, 0.3, "x")];
        var earlier = new EarlierScores(DateTimeOffset.Now, new Dictionary<string, int> { ["readingTheCode"] = 3, ["problemSolving"] = 5 }, Report.HireSignal.LeanNoHire);
        List<EarlierScores> history =
            [new(DateTimeOffset.Now, new Dictionary<string, int> { ["readingTheCode"] = 2 }), new(DateTimeOffset.Now, new Dictionary<string, int> { ["readingTheCode"] = 3 })];
        var rows = CodebaseAttemptReview.SkillRows(report, true, Log, pins, earlier, history);
        Assert.Equal(5, report.MaxScore);
        Assert.Equal(Enum.GetValues<CodebaseDimension>().Select(d => RawEnum.Of(d)).ToList(), rows.Select(r => r.Id).ToList());
        Assert.True(rows[0].Score == 4 && rows[0].Change == 1);
        Assert.Equal([2, 3, 4], rows[0].Trend);
        Assert.Equal(0, rows[1].Change);
        Assert.Equal([5], rows[1].Trend); // one point draws no line
        Assert.Null(rows[2].Change); // no earlier score for it
        Assert.True(rows[5].Score is null && rows[5].Trend.Count == 0);
        Assert.Equal(3, rows[0].Moments[0].Number);
        Assert.Equal("0:20  Opened Zone.java", rows[0].Moments[0].Caption);
        Assert.Null(rows[1].Moments[0].Number);
    }

    [Fact]
    public void AReviewStaysOnFourWithNoVerdict()
    {
        var review = MakeReport(CodebaseReportKind.Review, [3, 4, 2, 1, 3]);
        Assert.True(review.MaxScore == 4 && review.Overall is null);
        var rows = CodebaseAttemptReview.SkillRows(review, true, Log, [], null, []);
        Assert.Equal(5, rows.Count); // a review has no communication to judge
        Assert.True(rows.All(r => r.Change is null));
    }
}
