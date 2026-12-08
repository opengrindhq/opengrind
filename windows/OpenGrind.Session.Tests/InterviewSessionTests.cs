using OpenGrind.Core;
using OpenGrind.LLM;

namespace OpenGrind.Session.Tests;

/// Interview session.
public class InterviewSessionTests
{
    internal const string Intro = "Hi, I'm Sam, thanks for joining. The problem is on your screen now. Any questions before you start?";
    internal const string Answer = "No, the list always has at least one element.";

    /// One scripted model plays talker, thinker and report, each from its own queue.
    internal static (ChatModels Models, ScriptedChatModel Scripted) ScriptedModels(List<string>? talker = null)
    {
        var usage = new Usage(inputTokens: 1000, outputTokens: 100);
        var scripted = new ScriptedChatModel(
            new ScriptedChatModel.Script.ByPurpose(new()
            {
                [ChatRequest.PurposeType.Talker] = (talker ?? [Intro, Answer]).Select(t => new ScriptedChatModel.Response(t, usage: usage)).ToList(),
                [ChatRequest.PurposeType.Thinker] = [new ScriptedChatModel.Response(Fixtures.NotebookJSON(), usage: usage)],
                [ChatRequest.PurposeType.Report] = [new ScriptedChatModel.Response(Fixtures.ReportJSON, usage: usage)],
            }),
            exhaustion: ScriptedChatModel.Exhaustion.RepeatLast);
        return (new ChatModels(scripted, scripted, scripted), scripted);
    }

    internal static InterviewSession Session(InterviewSetup setup, ChatModels models, string root, FakeCodeRunner? runner = null) =>
        new(setup, new OpenGrindSettings(), new SessionServices(new SessionServices.ModelsSource.Provided(models), runner: runner ?? new FakeCodeRunner(), store: new SessionStore(root)));

    /// For the interviewer, also waits until the line has finished streaming: text mode shows a
    /// line a sentence at a time, and a message sent mid-line cuts it at the sentence reached
    /// (seen once under a loaded full run, where the intro lost its last sentence).
    internal static Task WaitForTranscript(InterviewSession session, int count, Speaker speaker) =>
        FixtureWaiting.Eventually($"{count} {speaker} lines", () =>
        {
            if (session.LatestSnapshot is not { } snapshot) return false;
            var lines = snapshot.Transcript.Where(e => e.Speaker == speaker && e.Text.Length > 0).ToList();
            return lines.Count >= count && (speaker != Speaker.Interviewer || snapshot.Interviewer != InterviewerState.Speaking);
        });

    [Fact]
    public async Task ATextInterviewIsSavedWithItsTranscriptLogAndReport()
    {
        using var temp = new TemporaryDirectory();
        var (models, scripted) = ScriptedModels();
        var runner = new FakeCodeRunner();
        var setup = new InterviewSetup(Fixtures.Dossier(), CodeLanguage.Python, 45, mode: IOMode.Text);
        var session = Session(setup, models, temp.Url, runner);
        using var states = new Collector<SessionState>(session.StateUpdates());

        await session.Prepare();
        Assert.IsType<SessionStatus.Ready>(session.State.Status);
        var preparation = session.State.Preparation;
        Assert.Equal([PreparationProgress.StepKind.ChatModels, PreparationProgress.StepKind.ModelCheck, PreparationProgress.StepKind.Connection,
            PreparationProgress.StepKind.PromptCache, PreparationProgress.StepKind.Runner], preparation.Steps.Select(s => s.Kind)); // text mode needs no audio
        Assert.True(preparation.IsFinished);
        Assert.Empty(preparation.Warnings);
        Assert.Equal(new PreparationProgress.StepState.Skipped("The talker has no connection to warm up."), preparation[PreparationProgress.StepKind.Connection]);
        Assert.Equal(new PreparationProgress.StepState.Done("Python 3"), preparation[PreparationProgress.StepKind.Runner]);

        await session.Start();
        using var snapshots = new Collector<EngineSnapshot>(session.SnapshotUpdates());
        await WaitForTranscript(session, 1, Speaker.Interviewer);
        await FixtureWaiting.Eventually("the problem is revealed", () => session.LatestSnapshot?.ProblemRevealed == true);

        await session.Send("Can the list be empty?");
        await WaitForTranscript(session, 2, Speaker.Interviewer);
        var code = "def has_pair_with_gap(nums, k):\n    seen = set()\n    return False\n";
        await session.CodeChanged(code);
        var run = await session.RunTests(code);
        Assert.Equal(RunResult.StatusType.Passed, run?.Status);
        Assert.Equal([code], runner.RunCodes);
        await FixtureWaiting.Eventually("the thinker answered", () => session.LatestSnapshot?.Notebook is not null);

        var result = await session.End();
        Assert.NotEmpty(snapshots.Elements);

        // The result.
        Assert.Equivalent(Fixtures.Checked(Fixtures.Report, result.Directory), result.Report, strict: true);
        Assert.Equal(["Can the list be empty?"], result.Report?.Dimensions[0].Evidence.Select(e => e.Quote).ToList()); // a quote that was said stays
        Assert.Equal(Report.HireSignal.Hire, result.Outcome.Overall);
        Assert.Equal(EndReason.UserEnded, result.Outcome.EndReason);
        Assert.Null(result.Outcome.ReportError);
        Assert.Equivalent(new TestTally(Fixtures.PassingRun), result.Outcome.LastRun, strict: true);
        Assert.Equal(code, result.FinalCode);
        Assert.Equivalent(new SessionProblem("pair-gap", "Pair With Gap", Difficulty.Easy), result.Problem, strict: true);
        Assert.Contains(result.Transcript, e => e.Speaker == Speaker.Candidate && e.Text == "Can the list be empty?");
        Assert.Contains(result.Transcript, e => e.Speaker == Speaker.Interviewer && e.Text == Answer);
        var purposes = result.Outcome.Cost.Lines.Select(l => l.Purpose).ToHashSet();
        Assert.True(purposes.IsSupersetOf([ChatRequest.PurposeType.Talker, ChatRequest.PurposeType.Thinker, ChatRequest.PurposeType.Report]));
        Assert.True(result.Outcome.Cost.UnpricedModels.Count > 0 || result.Outcome.Cost.TotalUSD > 0);
        Assert.True(result.Outcome.Latency.MeasuredTurns >= 1, "the typed question's reply was timed");
        var finished = Assert.IsType<SessionStatus.Finished>(session.State.Status);
        Assert.Same(result, finished.Result);
        Assert.Same(result, await session.End()); // end() is idempotent

        // The files.
        var directory = result.Directory ?? throw new InvalidOperationException("no directory");
        Assert.Equal(Path.GetFullPath(temp.Url), Path.GetFullPath(Path.GetDirectoryName(directory.Url)!));
        Assert.Contains("-pair-gap-", directory.Id);
        foreach (var url in new[] { directory.ConfigURL, directory.EventsURL, directory.TranscriptURL, directory.NotebookURL, directory.ReportInputURL,
                                    directory.ReportURL, directory.OutcomeURL })
        {
            Assert.True(File.Exists(url), Path.GetFileName(url));
        }
        var codeFiles = Directory.GetFiles(directory.CodeDirectory);
        Assert.True(codeFiles.Length >= 1);
        Assert.All(codeFiles, f => Assert.EndsWith(".py", f));

        var saved = new SessionStore(temp.Url).Load(directory.Id);
        Assert.Equivalent(Fixtures.Checked(Fixtures.Report, result.Directory), saved.Report, strict: true);
        Assert.Equivalent(result.Transcript, saved.Transcript, strict: true);
        Assert.Equal(code, saved.CodeSnapshots[^1].Code);
        Assert.NotNull(saved.Notebook);
        Assert.Equal("Pair With Gap", saved.ReportInput?.Config.Dossier.Title);
        Assert.Equal(IOMode.Text, saved.Entry.Record.Mode);
        Assert.Null(saved.Entry.Record.VoiceUsed);
        Assert.Equivalent(result.Outcome, saved.Entry.Outcome, strict: true);

        var events = saved.Events();
        Assert.IsType<SessionEvent.KindType.Started>(events[0].Kind);
        Assert.Contains(events, e => e.Kind is SessionEvent.KindType.Ended);
        Assert.Contains(events, e => e.Kind is SessionEvent.KindType.TestRun);
        Assert.Contains(events, e => e.Kind is SessionEvent.KindType.ModelCall { Purpose: ChatRequest.PurposeType.Report }); // the report call is in the log too

        var history = new SessionStore(temp.Url).History();
        Assert.Single(history);
        Assert.Equal(Report.HireSignal.Hire, history[0].Overall);
        Assert.Equal("Pair With Gap", history[0].Problem.Title);

        // What was sent to the models.
        var reportRequest = scripted.Requests.First(r => r.Purpose == ChatRequest.PurposeType.Report);
        Assert.Contains("Can the list be empty?", reportRequest.Messages[0].Text);
        Assert.Contains(scripted.Requests, r => r.Purpose == ChatRequest.PurposeType.Thinker);

        // The state stream keeps only the newest unread state, so short-lived statuses may be
        // skipped; long-lived ones and the last one are always seen.
        Assert.Contains(states.Elements.Select(s => s.Status), s => s is SessionStatus.Running);
        await FixtureWaiting.Eventually("the final state arrives", () => states.Elements.LastOrDefault()?.Status is SessionStatus.Finished f && ReferenceEquals(f.Result, result));
    }

    [Fact]
    public async Task ARandomInterviewHidesTheProblemUntilTheReport()
    {
        using var temp = new TemporaryDirectory();
        var (models, scripted) = ScriptedModels();
        var problem = Fixtures.Dossier("trapping-rain-water", "Trapping Rain Water", Difficulty.Hard);
        var session = Session(new InterviewSetup(problem, mode: IOMode.Text, isRandom: true), models, temp.Url);

        var hidden = session.Problem;
        Assert.True(hidden.IsIdentityHidden);
        Assert.Equal("Mystery problem", hidden.Title);
        Assert.Equal(Difficulty.Hard, hidden.Difficulty); // the difficulty is part of the random filter, so it shows
        Assert.Equal(problem.Statement, hidden.Statement);
        Assert.Contains("def has_pair_with_gap", hidden.StarterCode);

        await session.Start();
        await WaitForTranscript(session, 1, Speaker.Interviewer);
        var talkerRequest = scripted.Requests.First(r => r.Purpose == ChatRequest.PurposeType.Talker);
        var systemPrompt = string.Concat(talkerRequest.System.Select(b => b.Text));
        Assert.DoesNotContain("Trapping Rain Water", systemPrompt); // the interviewer can't name it
        Assert.Contains(InterviewSetup.HiddenTitle, systemPrompt);
        Assert.True(session.Problem.IsIdentityHidden, "still hidden while running");

        var result = await session.End();
        var revealed = session.Problem;
        Assert.False(revealed.IsIdentityHidden);
        Assert.Equal("Trapping Rain Water", revealed.Title);
        Assert.Equal("Trapping Rain Water", result.Problem.Title);
        var reportRequest = scripted.Requests.First(r => r.Purpose == ChatRequest.PurposeType.Report);
        Assert.Contains("Trapping Rain Water", string.Concat(reportRequest.System.Select(b => b.Text))); // the report names it
        var saved = new SessionStore(temp.Url).Load(result.Directory!.Id);
        Assert.True(saved.Entry.Record.IsRandom);
        Assert.Equal("Trapping Rain Water", saved.ReportInput?.Config.Dossier.Title);
    }

    [Fact]
    public async Task AMissingKeyBlocksPreparationWithAMessage()
    {
        using var temp = new TemporaryDirectory();
        var keys = new APIKeyStore(new InMemorySecretBackend(), new Dictionary<string, string>());
        var session = new InterviewSession(
            new InterviewSetup(Fixtures.Dossier(), mode: IOMode.Text), new OpenGrindSettings(),
            new SessionServices(new SessionServices.ModelsSource.Factory(keys), runner: new FakeCodeRunner(), store: new SessionStore(temp.Url)));
        await session.Prepare();
        var state = session.State;
        var blocked = Assert.IsType<SessionStatus.Blocked>(state.Status);
        var blocker = blocked.Blocker;
        Assert.Equal(new SessionBlocker.MissingAPIKey(APIKeyAccount.Anthropic), blocker);
        Assert.False(blocker.TextModeWouldHelp);
        Assert.Contains("ANTHROPIC_API_KEY", blocker.CommandLineMessage);
        Assert.Equal(new PreparationProgress.StepState.Failed(blocker.Message), state.Preparation[PreparationProgress.StepKind.ChatModels]);
        Assert.Equal(new PreparationProgress.StepState.Skipped("Checked once Claude is set up."), state.Preparation[PreparationProgress.StepKind.Runner]);
        // The steps after a blocked one say when they'll be checked, by what blocked.
        Assert.Equal("Checked once Claude is set up.", InterviewSession.SkippedReason(new SessionBlocker.ApiKeyRejected("401")));
        Assert.Equal("Checked once the key is added.", InterviewSession.SkippedReason(new SessionBlocker.MissingAPIKey(APIKeyAccount.Gemini)));
        Assert.Equal("Checked once the model settings are fixed.", InterviewSession.SkippedReason(new SessionBlocker.ModelConfiguration("no model name")));
        Assert.Equal("Not checked.", InterviewSession.SkippedReason(new SessionBlocker.SetupFailed("prompts missing")));

        var notReady = await Assert.ThrowsAsync<SessionError.NotReady>(() => session.Start());
        Assert.Equal(new SessionError.NotReady(new SessionBlocker.MissingAPIKey(APIKeyAccount.Anthropic)), notReady);
        Assert.Empty(new SessionStore(temp.Url).History()); // nothing saved for an interview that never started
        await Assert.ThrowsAsync<SessionError.NotStarted>(() => session.End());
    }

    [Fact]
    public async Task ASpokenModeWithoutSpeechOffersTextMode()
    {
        var (models, _) = ScriptedModels();
        var session = new InterviewSession(
            new InterviewSetup(Fixtures.Dossier(), mode: IOMode.TextInVoiceOut), new OpenGrindSettings(),
            new SessionServices(new SessionServices.ModelsSource.Provided(models), runner: new FakeCodeRunner()));
        await session.Prepare();
        var state = session.State;
        Assert.Equal(new SessionStatus.Blocked(new SessionBlocker.SpeechUnavailable()), state.Status);
        Assert.True(new SessionBlocker.SpeechUnavailable().TextModeWouldHelp);
        Assert.Equal([PreparationProgress.StepKind.ChatModels, PreparationProgress.StepKind.ModelCheck, PreparationProgress.StepKind.Connection,
            PreparationProgress.StepKind.PromptCache, PreparationProgress.StepKind.Voice, PreparationProgress.StepKind.Phrases,
            PreparationProgress.StepKind.Runner], state.Preparation.Steps.Select(s => s.Kind));
    }

    [Fact]
    public async Task AMissingToolchainIsOnlyAWarning()
    {
        var (models, _) = ScriptedModels();
        var session = new InterviewSession(
            new InterviewSetup(Fixtures.Dossier(), CodeLanguage.Java, mode: IOMode.Text), new OpenGrindSettings(),
            new SessionServices(new SessionServices.ModelsSource.Provided(models), runner: new FakeCodeRunner(languages: [CodeLanguage.Python])));
        await session.Prepare();
        var state = session.State;
        Assert.IsType<SessionStatus.Ready>(state.Status);
        Assert.Equal(["Preparing the code runner: Java isn't installed on this PC, so running code won't work."], state.Preparation.Warnings);
    }

    [Fact]
    public async Task RunningUntouchedCodeRunsTheStarter()
    {
        var (models, _) = ScriptedModels();
        var runner = new FakeCodeRunner();
        var session = new InterviewSession(
            new InterviewSetup(Fixtures.Dossier(), mode: IOMode.Text), new OpenGrindSettings(),
            new SessionServices(new SessionServices.ModelsSource.Provided(models), runner: runner));
        Assert.Null(await session.RunTests()); // nothing runs before the interview starts
        await session.Start();
        _ = await session.RunTests();
        Assert.Equal([session.Problem.StarterCode], runner.RunCodes);
        var result = await session.End(generateReport: false);
        Assert.Null(result.Report);
        Assert.Null(result.Outcome.ReportError);
        Assert.Null(result.Directory); // no store, nothing saved
    }

    [Fact]
    public async Task AFailedReportCanBeRetried()
    {
        using var temp = new TemporaryDirectory();
        var usage = new Usage(inputTokens: 10, outputTokens: 10);
        var scripted = new ScriptedChatModel(
            new ScriptedChatModel.Script.ByPurpose(new()
            {
                [ChatRequest.PurposeType.Talker] = [new ScriptedChatModel.Response(Intro, usage: usage)],
                [ChatRequest.PurposeType.Thinker] = [new ScriptedChatModel.Response(Fixtures.NotebookJSON())],
                [ChatRequest.PurposeType.Report] =
                [
                    ScriptedChatModel.Response.Failure(new ChatModelError.Http(529, "overloaded_error", "Overloaded")),
                    new ScriptedChatModel.Response(Fixtures.ReportJSON, usage: usage),
                ],
            }),
            exhaustion: ScriptedChatModel.Exhaustion.RepeatLast);
        var models = new ChatModels(scripted, scripted, scripted);
        var session = Session(new InterviewSetup(Fixtures.Dossier(), mode: IOMode.Text), models, temp.Url);
        await session.Start();
        await WaitForTranscript(session, 1, Speaker.Interviewer);

        var failed = await session.End();
        Assert.Null(failed.Report);
        Assert.True(failed.Outcome.ReportError?.Contains("529") == true || failed.Outcome.ReportError?.Contains("Overloaded") == true);
        var directory = failed.Directory!;
        Assert.False(File.Exists(directory.ReportURL));
        Assert.Null(new SessionStore(temp.Url).History()[0].Overall);

        var report = await session.RetryReport();
        Assert.Equivalent(Fixtures.Checked(Fixtures.Report, directory), report, strict: true);
        var result = Assert.IsType<SessionStatus.Finished>(session.State.Status).Result;
        Assert.Same(report, result.Report);
        Assert.Equal(Report.HireSignal.Hire, result.Outcome.Overall);
        Assert.Null(result.Outcome.ReportError);
        Assert.True(File.Exists(directory.ReportURL));
        Assert.Equal(Report.HireSignal.Hire, new SessionStore(temp.Url).History()[0].Overall);
        var reportCalls = new SessionStore(temp.Url).Load(directory.Id).Events()
            .Where(e => e.Kind is SessionEvent.KindType.ModelCall { Purpose: ChatRequest.PurposeType.Report }).ToList();
        Assert.Single(reportCalls); // the successful retry is logged after the session log closed
    }

    [Fact]
    public async Task CancellingBeforeStartReleasesTheSession()
    {
        var (models, _) = ScriptedModels();
        var session = new InterviewSession(
            new InterviewSetup(Fixtures.Dossier(), mode: IOMode.Text), new OpenGrindSettings(),
            new SessionServices(new SessionServices.ModelsSource.Provided(models)));
        await session.Prepare();
        await session.Cancel();
        Assert.IsType<SessionStatus.Cancelled>(session.State.Status);
        var notReady = await Assert.ThrowsAsync<SessionError.NotReady>(() => session.Start());
        Assert.Null(notReady.Blocker);
    }

    [Fact]
    public async Task MutingIsANoOpWithoutAMicrophone()
    {
        var (models, _) = ScriptedModels();
        var session = new InterviewSession(
            new InterviewSetup(Fixtures.Dossier(), mode: IOMode.Text), new OpenGrindSettings(),
            new SessionServices(new SessionServices.ModelsSource.Provided(models)));
        await session.Start();
        await session.SetMicrophoneMuted(true);
        Assert.False(session.State.IsMicrophoneMuted);
        await session.End(generateReport: false);
    }
}
