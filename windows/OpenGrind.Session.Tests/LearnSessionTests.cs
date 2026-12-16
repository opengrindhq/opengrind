using System.Text;
using System.Text.Json;
using OpenGrind.Core;
using OpenGrind.LLM;

namespace OpenGrind.Session.Tests;

/// Learn mode in the session: the teacher's model in the
/// talker's place, a summary instead of a report, the LEARN kind in History, and nothing an
/// interview needs changing.
public class LearnSessionTests
{
    internal const string Intro = "Hi, I'm Sam. We'll learn this one together, no clock. Tell me what it's asking.";
    internal const string SummaryJSON = """
        {"headline":"You found it.","pattern":{"name":"Seen set","explanation":"Remember what you passed."},
         "keyInsight":"Look up the partner value.","howItWorks":"One pass with a set.","mistakes":[],
         "connections":[],"nextSteps":[{"kind":"practise","text":"Again tomorrow.","inDays":1}],"solutionCode":null}
        """;

    internal static ScriptedChatModel Scripted(List<ScriptedChatModel.Response>? summary = null) => new(
        new ScriptedChatModel.Script.ByPurpose(new()
        {
            [ChatRequest.PurposeType.Talker] = [new(Intro), new("Mm-hm. What would the slow way be?")],
            [ChatRequest.PurposeType.Thinker] = [new(Fixtures.NotebookJSON())],
            [ChatRequest.PurposeType.Report] = summary ?? [new(SummaryJSON)],
        }),
        exhaustion: ScriptedChatModel.Exhaustion.RepeatLast);

    internal static InterviewSession Session(
        ScriptedChatModel scripted, string root, OpenGrindSettings? settings = null, SessionKind kind = SessionKind.Learn,
        List<PriorProblem>? prior = null) => new(
        new InterviewSetup(
            Fixtures.Dossier(), CodeLanguage.Python, 45, Strictness.Demanding, IOMode.Text,
            kind: kind, priorProblems: prior ?? []),
        settings ?? new OpenGrindSettings(),
        new SessionServices(
            new SessionServices.ModelsSource.Provided(new ChatModels(scripted, scripted, scripted)),
            runner: new FakeCodeRunner(), store: new SessionStore(root)));

    // MARK: A DSA walkthrough's code step

    internal const string Solution = "def has_pair_with_gap(nums, k):\n    seen = set()  # SHOWN-SOLUTION\n    return False\n";
    internal const string Theirs = "def has_pair_with_gap(nums, k):\n    return True  # THEIRS\n";

    /// A DSA walkthrough whose best approach has code: the code step can show it.
    internal static InterviewSession Walkthrough(ScriptedChatModel scripted, string root)
    {
        var dossier = Fixtures.Dossier();
        dossier.SolutionLadder[1].ReferencePython = Solution;
        var setup = new InterviewSetup(dossier, CodeLanguage.Python, 45, mode: IOMode.Text, kind: SessionKind.Learn) { Teaching = TeachingStyle.Walkthrough };
        return new InterviewSession(setup, new OpenGrindSettings(), new SessionServices(
            new SessionServices.ModelsSource.Provided(new ChatModels(scripted, scripted, scripted)),
            runner: new FakeCodeRunner(), store: new SessionStore(root)));
    }

    [Fact]
    public async Task TheShownSolutionIsNotTheCodeTheLessonEndsWith()
    {
        using var temp = new TemporaryDirectory();
        var session = Walkthrough(Scripted(), temp.Url);
        await session.Start();
        await InterviewSessionTests.WaitForTranscript(session, 1, Speaker.Interviewer);
        await session.ShowSolution(CodeLanguage.Python);
        await FixtureWaiting.Eventually("shown", () => session.LatestSnapshot?.Lesson?.CodeShown == CodeLanguage.Python);
        // The editor holds the solution at the end: it is the teacher's, so it isn't read as theirs.
        session.SetCodeSource(() => Task.FromResult<string?>(Solution));
        var result = await session.End(generateReport: false);
        Assert.DoesNotContain("SHOWN-SOLUTION", result.FinalCode ?? "", StringComparison.Ordinal);
        var saved = new SessionStore(temp.Url).Load(result.Directory!.Id);
        Assert.DoesNotContain(saved.CodeSnapshots, s => s.Code.Contains("SHOWN-SOLUTION", StringComparison.Ordinal));   // no code file of it
    }

    [Fact]
    public async Task AfterYourTurnTheEditorsCodeIsTheirs()
    {
        using var temp = new TemporaryDirectory();
        var session = Walkthrough(Scripted(), temp.Url);
        await session.Start();
        await InterviewSessionTests.WaitForTranscript(session, 1, Speaker.Interviewer);
        await session.ShowSolution(CodeLanguage.Python);
        await session.YourTurn();
        await FixtureWaiting.Eventually("handed over", () => session.LatestSnapshot?.Lesson is { YourTurn: true, CodeShown: null });
        session.SetCodeSource(() => Task.FromResult<string?>(Theirs));
        var result = await session.End(generateReport: false);
        Assert.Equal(Theirs, result.FinalCode);
    }

    /// A Build walkthrough, and a Socratic Build lesson that goes by its steps, opens with every stage open: the spec on their screen and the starter have every stage's methods.
    [Fact]
    public void ABuildWalkthroughOpensWithEveryStageOnScreenAndInTheStarter()
    {
        var dossier = BuildFixtures.Dossier();
        dossier.BuildRound = new BuildRoundNotes(BuildFormat.Implementation);
        dossier.Teaching = new TeachingNotes("", lesson: [new("What does the shelf remember?", "Names the books.")]);
        dossier.Build!.Reference = new Dictionary<string, Dictionary<string, string>> { ["python"] = new() { ["solution.py"] = "class Shelf:\n    pass\n" } };
        var setup = new InterviewSetup(dossier, kind: SessionKind.Learn) { Teaching = TeachingStyle.Walkthrough };
        var walk = new ProblemPresentation(setup, revealIdentity: true);
        Assert.True(walk.StarterCode.Contains("def name_of") && walk.Statement.Contains("## Tag") && walk.Statement.Contains("Earlier: Fill"));
        setup.Teaching = TeachingStyle.Socratic;
        var steps = new ProblemPresentation(setup, revealIdentity: true);
        Assert.True(steps.StarterCode.Contains("def name_of") && steps.Statement.Contains("## Tag"), "a Socratic lesson on its steps too");
        setup.Problem.Teaching = null;
        var socratic = new ProblemPresentation(setup, revealIdentity: true);
        Assert.True(!socratic.StarterCode.Contains("def name_of") && socratic.Statement.Contains("## Fill") && !socratic.Statement.Contains("Tag"));
    }

    [Fact]
    public void TheStyleReachesTheEngineOnlyInALesson()
    {
        static InterviewConfig Config(SessionKind kind, TeachingStyle style)
        {
            var setup = new InterviewSetup(Fixtures.Dossier(), kind: kind) { Teaching = style };
            if (kind == SessionKind.Help) setup.Help = new HelpSeed("");
            return setup.EngineConfig;
        }
        Assert.Equal(TeachingStyle.Walkthrough, Config(SessionKind.Learn, TeachingStyle.Walkthrough).TeachingStyle);
        Assert.Equal(TeachingStyle.Socratic, Config(SessionKind.Learn, TeachingStyle.Socratic).TeachingStyle);
        Assert.True(Config(SessionKind.Help, TeachingStyle.Walkthrough).TeachingStyle is null && !Config(SessionKind.Help, TeachingStyle.Walkthrough).TeachesAlone,
            "help stays Socratic");
        Assert.Null(Config(SessionKind.Interview, TeachingStyle.Walkthrough).TeachingStyle);
        Assert.Equal(TeachingStyle.Socratic, new InterviewSetup(Fixtures.Dossier(), kind: SessionKind.Learn).EngineConfig.TeachingStyle);   // Socratic unless set
    }

    [Fact]
    public async Task ALearnSessionRunsTheTeacherAndEndsWithASummary()
    {
        using var temp = new TemporaryDirectory();
        var scripted = Scripted();
        var prior = new List<PriorProblem> { new("Two Sum", ["hashing"], ["practiced"]) };
        var session = Session(scripted, temp.Url, prior: prior);
        Assert.True(session.EngineConfig.Purpose == SessionPurpose.Learn && session.EngineConfig.Strictness == Strictness.Standard);
        Assert.Equal("claude-sonnet-5-5", session.EngineSettings.TalkerModel); // the teacher's model, not the interview's Haiku
        Assert.Equal(8, session.EngineSettings.OutputFilter.MaxSentences);
        await session.Start();
        await InterviewSessionTests.WaitForTranscript(session, 1, Speaker.Interviewer);
        var talker = scripted.Requests.First(r => r.Purpose == ChatRequest.PurposeType.Talker);
        Assert.Equal("claude-sonnet-5-5", talker.Model);
        Assert.True(talker.System[0].Text.Contains("This is a learning session") && talker.System[0].Text.Contains("- Two Sum (hashing): practiced"));

        var result = await session.End();
        Assert.True(result.Report is null && result.Summary?.PatternName == "Seen set");
        Assert.Null(result.Outcome.Overall); // no hire signal anywhere
        Assert.Equal("Seen set", result.Outcome.Pattern);
        var written = scripted.Requests.Last(r => r.Purpose == ChatRequest.PurposeType.Report);
        Assert.Contains("You write the summary a learner reads", written.System[0].Text);
        Assert.Equal(LearnSummary.Schema, written.JsonSchema);

        var directory = result.Directory!;
        Assert.True(File.Exists(directory.SummaryURL));
        Assert.False(File.Exists(directory.ReportURL));
        var saved = new SessionStore(temp.Url).Load(directory.Id);
        Assert.True(saved.Entry.Record.Kind == SessionKind.Learn && saved.Entry.IsLearn && saved.Entry.IsComplete);
        Assert.Equivalent(result.Summary, saved.Summary, strict: true);
        Assert.Null(saved.Report);
        Assert.True(saved.Entry.Outcome?.Pattern == "Seen set" && saved.Entry.Overall is null);
        Assert.Equal(SessionPurpose.Learn, saved.ReportInput?.Config.Purpose);
    }

    /// Help: the teacher's model joins the attempt from its seed, writes no summary at the end, and the session is
    /// saved like a lesson, as kind help, indexed with outcome helped.
    [Fact]
    public async Task AHelpSessionJoinsTheAttemptAndEndsWithNoSummary()
    {
        using var temp = new TemporaryDirectory();
        var scripted = Scripted();
        var setup = new InterviewSetup(Fixtures.Dossier(), CodeLanguage.Python, mode: IOMode.Text, kind: SessionKind.Help);
        setup.Help = new HelpSeed("def has_pair_with_gap(nums, k):\n    return False", hints: [new HelpSeed.HintShown(1, 30)], openSeconds: 300);
        var session = new InterviewSession(
            setup, new OpenGrindSettings(),
            new SessionServices(new SessionServices.ModelsSource.Provided(new ChatModels(scripted, scripted, scripted)),
                runner: new FakeCodeRunner(), store: new SessionStore(temp.Url)));
        Assert.True(session.EngineConfig.Purpose == SessionPurpose.Help && session.EngineConfig.Help?.OpenSeconds == 300);
        Assert.Equal("claude-sonnet-5-5", session.EngineSettings.TalkerModel); // the teacher's model
        await session.Start();
        await InterviewSessionTests.WaitForTranscript(session, 1, Speaker.Interviewer);
        var talker = scripted.Requests.First(r => r.Purpose == ChatRequest.PurposeType.Talker);
        Assert.Contains("# Joining their attempt", talker.System[0].Text);
        var result = await session.End();
        Assert.True(result.Summary is null && result.Report is null);
        Assert.DoesNotContain(scripted.Requests, r => r.Purpose == ChatRequest.PurposeType.Report); // no summary is written
        var directory = result.Directory!;
        Assert.False(File.Exists(directory.SummaryURL));
        var saved = new SessionStore(temp.Url).Load(directory.Id);
        Assert.True(saved.Entry.Record.Kind == SessionKind.Help && saved.Entry.IsHelp && saved.ReportInput?.Config.Help?.HintLevel == 1);
        Assert.Equal("helped", UserProgressStore.OutcomeWord(saved.Entry));
        Assert.Equal(QuestionStatus.Attempted, QuestionStatus.Of(SessionKind.Help, null, null));
        await Assert.ThrowsAnyAsync<SessionError>(() => session.RetrySummary());
    }

    /// `opengrind simulate --learn --teacher-model claude-haiku-5-5` and the setting do the same:
    /// whichever model the teacher's role names talks.
    [Fact]
    public async Task TheTeacherCanBeHaikuToo()
    {
        using var temp = new TemporaryDirectory();
        var scripted = Scripted();
        var settings = new OpenGrindSettings();
        settings.Models.Teacher = new RoleModel("claude-haiku-5-5", Effort.Low);
        var session = Session(scripted, temp.Url, settings);
        await session.Start();
        await InterviewSessionTests.WaitForTranscript(session, 1, Speaker.Interviewer);
        Assert.Equal("claude-haiku-5-5", scripted.Requests.FirstOrDefault(r => r.Purpose == ChatRequest.PurposeType.Talker)?.Model);
        _ = await session.End(generateReport: false);
    }

    [Fact]
    public async Task AnInterviewIsUnchanged()
    {
        using var temp = new TemporaryDirectory();
        var (models, scripted) = InterviewSessionTests.ScriptedModels();
        var session = new InterviewSession(
            new InterviewSetup(Fixtures.Dossier(), CodeLanguage.Python, mode: IOMode.Text), new OpenGrindSettings(),
            new SessionServices(new SessionServices.ModelsSource.Provided(models), runner: new FakeCodeRunner(), store: new SessionStore(temp.Url)));
        await session.Start();
        await InterviewSessionTests.WaitForTranscript(session, 1, Speaker.Interviewer);
        Assert.Equal("claude-haiku-5-5", scripted.Requests.FirstOrDefault(r => r.Purpose == ChatRequest.PurposeType.Talker)?.Model);
        var result = await session.End();
        Assert.True(result.Report is not null && result.Summary is null && result.Outcome.Pattern is null);
        await Assert.ThrowsAnyAsync<SessionError>(() => session.RetrySummary());
    }

    [Fact]
    public async Task ASkippedOrFailedSummaryCanBeWrittenAgain()
    {
        using var temp = new TemporaryDirectory();
        var scripted = Scripted([new("""{"headline":"nothing useful"}"""), new(SummaryJSON)]);
        var session = Session(scripted, temp.Url);
        await session.Start();
        await InterviewSessionTests.WaitForTranscript(session, 1, Speaker.Interviewer);
        var result = await session.End();
        Assert.True(result.Summary is null && result.Outcome.ReportError is not null, "no insight and no pattern isn't a summary");
        var summary = await session.RetrySummary();
        Assert.Equal("Look up the partner value.", summary.KeyInsight);
        await Assert.ThrowsAnyAsync<SessionError>(() => session.RetryReport());
        var after = Assert.IsType<SessionStatus.Finished>(session.State.Status).Result;
        Assert.True(after.Outcome.Pattern == "Seen set" && after.Outcome.ReportError is null);
    }

    [Fact]
    public async Task HistoryWritesAMissingSummary()
    {
        using var temp = new TemporaryDirectory();
        var session = Session(Scripted(), temp.Url);
        await session.Start();
        await InterviewSessionTests.WaitForTranscript(session, 1, Speaker.Interviewer);
        var result = await session.End(generateReport: false);
        var id = result.Directory!.Id;
        var store = new SessionStore(temp.Url);
        Assert.Null(store.Load(id).Summary);
        var writer = Scripted();
        var summary = await store.WriteSummary(id, new ReportGenerator(), writer);
        Assert.Equal("Seen set", summary.PatternName);
        var saved = store.Load(id);
        Assert.Equivalent(summary, saved.Summary, strict: true);
        Assert.Equal("Seen set", saved.Entry.Outcome?.Pattern);
        Assert.Equal(LearnSummary.Schema, writer.Requests[^1].JsonSchema);
        // What it would cost is estimated from the summary's own request.
        var input = saved.ReportInput!;
        var estimate = ReportCostEstimator.Estimate(input, new OpenGrindSettings())!;
        Assert.True(estimate.InputTokens > 1_000);
    }

    // MARK: Kinds, roles, history

    [Fact]
    public void TheKindsAreInPracticeLearnInterviewOrderAndOldFilesStillRead()
    {
        Assert.Equal([SessionKind.Practice, SessionKind.Learn, SessionKind.Interview], SessionKind.AllCases);
        Assert.Equal(SessionKind.Learn, JsonSerializer.Deserialize<SessionKind>("\"learn\"", SessionJson.Default.SessionKind));
        Assert.Equal(SessionKind.Interview, JsonSerializer.Deserialize<SessionKind>("\"tutoring\"", SessionJson.Default.SessionKind));
        Assert.True(SessionKind.Learn.Purpose == SessionPurpose.Learn && SessionKind.Practice.Purpose is null);
        Assert.True(SessionKind.Help.Purpose == SessionPurpose.Help && !SessionKind.AllCases.Contains(SessionKind.Help), "help is joined, never chosen");
    }

    [Fact]
    public void TheTeachersRoleDefaultsToSonnetAndOlderSettingsGetIt()
    {
        Assert.Equal(new RoleModel("claude-sonnet-5-5", Effort.Low, ModelProvider.Anthropic), new OpenGrindSettings().Models.Teacher);
        Assert.Equal("claude-sonnet-5-5", ModelCatalog.Recommendation(ModelRole.Teacher, ModelProvider.Anthropic).Choice.Model);
        Assert.Equal(ModelCatalog.Recommendation(ModelRole.Thinker, ModelProvider.Gemini).Choice.Model,
            ModelCatalog.Recommendation(ModelRole.Teacher, ModelProvider.Gemini).Choice.Model);
        Assert.All(ModelCatalog.Presets, p => Assert.True(p.Roles.ContainsKey(ModelRole.Teacher)));
        Assert.True(ModelRole.Voice(SessionPurpose.Learn) == ModelRole.Teacher && ModelRole.Voice(SessionPurpose.Interview) == ModelRole.Talker);
        Assert.Equal(ChatRequest.PurposeType.Talker, ModelRole.Teacher.Purpose);

        var json = JSONValue.Parse(SettingsStore.Encode(new OpenGrindSettings())).ObjectValue!;
        var models = json["models"].ObjectValue!;
        models.Remove("teacher");
        json["models"] = new JSONValue.Object(models);
        var old = SettingsStore.Decode(JsonSerializer.SerializeToUtf8Bytes<JSONValue>(new JSONValue.Object(json), CoreJson.Default.JSONValue));
        Assert.Equal("claude-sonnet-5-5", old.Models.Teacher.Model);
    }

    [Fact]
    public void AnInterviewNeverNeedsTheTeachersKey()
    {
        var settings = new OpenGrindSettings();
        settings.Models.SwitchProvider(ModelRole.Teacher, ModelProvider.Gemini);
        var keys = new APIKeyStore(new InMemorySecretBackend(new() { [APIKeyAccount.Anthropic] = "sk-ant-test" }), new Dictionary<string, string>());
        var models = new ChatModelFactory(settings, keys).MakeModels();
        Assert.Equal("anthropic-talker", models.Talker.ProviderName);
    }

    [Fact]
    public void PriorProblemsComeFromHistoryNewestFirstWithHowEachWasMet()
    {
        static SessionHistoryEntry Entry(string problem, SessionKind kind, double minutesAgo, bool complete = true)
        {
            var record = new SessionRecord(
                Guid.NewGuid(), DateTimeOffset.UtcNow.AddSeconds(-minutesAgo * 60),
                new SessionProblem(problem, char.ToUpperInvariant(problem[0]) + problem[1..], Difficulty.Easy), false,
                CodeLanguage.Python, 45, Strictness.Standard, IOMode.Text, "Sam", null, new OpenGrindSettings(), null);
            record.Kind = kind;
            var outcome = complete ? new SessionOutcome(
                DateTimeOffset.UtcNow, EndReason.Completed, 60, Phase.Coding, null, null, null, CostSummary.Empty, LatencySummary.Empty) : null;
            return new SessionHistoryEntry(Guid.NewGuid().ToString().ToUpperInvariant(), "/tmp", record, outcome);
        }
        Assert.Equal("Open summary", Entry("a", SessionKind.Learn, 1).OpenLabel); // a lesson has no report
        Assert.Equal("Open attempt", Entry("a", SessionKind.Practice, 1).OpenLabel);
        Assert.Equal("Open report", Entry("a", SessionKind.Interview, 1).OpenLabel);
        Assert.Equal("Last lesson", Entry("a", SessionKind.Learn, 1).LastLabel);
        Assert.Equal("Last attempt", Entry("a", SessionKind.Interview, 1).LastLabel);
        var history = new List<SessionHistoryEntry>
        {
            Entry("stock", SessionKind.Interview, 1), Entry("coins", SessionKind.Practice, 2), Entry("stock", SessionKind.Learn, 3),
            Entry("rain", SessionKind.Interview, 4, complete: false), Entry("now", SessionKind.Learn, 5),
            Entry("stock", SessionKind.Practice, 6),
        };
        var prior = SessionStore.PriorProblems(history, "now", topics: p => p == "stock" ? ["arrays"] : []);
        Assert.Equivalent(new List<PriorProblem>
        {
            new("Stock", ["arrays"], ["learned", "practiced", "interviewed"]),
            new("Coins", [], ["practiced"]),
        }, prior, strict: true);
    }

    /// The summary's steps: a lesson keeps the board as each stage ends; an interview doesn't.
    [Fact]
    public async Task ALessonKeepsTheBoardOfEachStageAndAnInterviewDoesNot()
    {
        foreach (var kind in new[] { SessionKind.Learn, SessionKind.Interview })
        {
            using var temp = new TemporaryDirectory();
            var session = Session(Scripted(), temp.Url, kind: kind);
            await session.Start();
            await InterviewSessionTests.WaitForTranscript(session, 1, Speaker.Interviewer);
            var folder = new SessionDirectory(session.State.Directory!);
            await session.BoardChanged(new BoardSnapshot([1], 1, 1, 1), "{}");
            await session.BoardChanged(new BoardSnapshot([2], 1, 1, 2), "{}");
            _ = await session.End(generateReport: false);
            if (kind == SessionKind.Learn)
            {
                Assert.Equal([new byte[] { 2 }], folder.ReadStageBoards().Values.ToList()); // the last picture of the stage, under one phase
            }
            else
            {
                Assert.True(folder.ReadStageBoards().Count == 0 && !Directory.Exists(folder.StageBoardsDirectory));
            }
        }
    }

    /// A picture settles once the board has been still for 2 s: drawn in the last seconds of a phase, it belongs to that phase.
    [Fact]
    public void APictureIsFiledUnderThePhaseItsLastStrokeWasIn()
    {
        List<(double At, Phase Phase)> starts = [(0, Phase.Intro), (40, Phase.Approach), (100, Phase.Coding)];
        Assert.Equal(Phase.Approach, InterviewSession.PhaseOfPictureSettledAt(101, starts)); // settled after Code began, drawn in Idea
        Assert.Equal(Phase.Coding, InterviewSession.PhaseOfPictureSettledAt(103, starts));
        Assert.Equal(Phase.Approach, InterviewSession.PhaseOfPictureSettledAt(50, starts));
        Assert.Equal(Phase.Intro, InterviewSession.PhaseOfPictureSettledAt(1, starts)); // before the first phase: the first
        Assert.Null(InterviewSession.PhaseOfPictureSettledAt(5, []));
    }
}
