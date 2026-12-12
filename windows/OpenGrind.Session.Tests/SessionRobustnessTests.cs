using System.Text.Json;
using OpenGrind.Core;
using OpenGrind.LLM;

namespace OpenGrind.Session.Tests;

/// The session with what its models and ports might do: supplied ears and mouth, a talker whose
/// prompt cache has to be kept warm, and a report model whose answer is half right or wrong.
public class SessionRobustnessTests
{
    internal const string Intro = InterviewSessionTests.Intro;
    internal const string Answer = InterviewSessionTests.Answer;

    internal static ScriptedChatModel Scripted(List<ScriptedChatModel.Response> report) => new(
        new ScriptedChatModel.Script.ByPurpose(new()
        {
            [ChatRequest.PurposeType.Talker] = [new(Intro), new(Answer)],
            [ChatRequest.PurposeType.Thinker] = [new(Fixtures.NotebookJSON())],
            [ChatRequest.PurposeType.Report] = report,
        }),
        exhaustion: ScriptedChatModel.Exhaustion.RepeatLast);

    private static List<string> Notices(List<SessionEvent> events) =>
        events.Select(e => e.Kind is SessionEvent.KindType.Notice n ? n.Value.Message : null).OfType<string>().ToList();

    // MARK: - Supplied speech ports

    [Fact]
    public async Task SuppliedEarsAndMouthRunAVoiceInterview()
    {
        using var temp = new TemporaryDirectory();
        var clock = new ManualClock();
        var ears = new FakeSpeechInput();
        var mouth = new RecordingSpeechOutput();
        var made = new List<IOMode>();
        var madeGate = new Lock();
        var scripted = Scripted([new(Fixtures.ReportJSON)]);
        var services = new SessionServices(
            new SessionServices.ModelsSource.Provided(new ChatModels(scripted, scripted, scripted)),
            speechPorts: (mode, _) =>
            {
                lock (madeGate) made.Add(mode);
                return Task.FromResult(new SpeechPorts(ears, mouth, OutputRoute.Headphones));
            },
            runner: new FakeCodeRunner(), store: new SessionStore(temp.Url), clock: clock);
        var session = new InterviewSession(
            new InterviewSetup(Fixtures.Dossier(), CodeLanguage.Python, mode: IOMode.Voice), new OpenGrindSettings(), services);
        List<IOMode> Made() { lock (madeGate) return [.. made]; }

        await session.Prepare();
        var state = session.State;
        Assert.IsType<SessionStatus.Ready>(state.Status); // no speech stack and no microphone permission needed
        foreach (var kind in new[] { PreparationProgress.StepKind.SpeechModels, PreparationProgress.StepKind.Voice, PreparationProgress.StepKind.Phrases,
                                     PreparationProgress.StepKind.Microphone })
        {
            Assert.Equal(new PreparationProgress.StepState.Skipped("The ears and mouth are supplied with the session."), state.Preparation[kind]);
        }
        Assert.Empty(Made()); // the ports are made at start, not while preparing

        await session.Start();
        Assert.Equal([IOMode.Voice], Made());
        await FixtureWaiting.Eventually("the intro was spoken through the supplied mouth", () => mouth.Spoken.Contains(Intro));
        await FixtureWaiting.Eventually("the ears were started", () => ears.CallLog.Contains("start"));

        // One spoken turn, through the session's mute gate into the engine.
        var t = clock.Now;
        ears.Send(new SpeechInputEvent.SpeechStarted(t));
        ears.Send(new SpeechInputEvent.Partial("can the list be empty", t + 0.5));
        ears.Send(new SpeechInputEvent.Paused(t + 1));
        ears.Send(new SpeechInputEvent.TurnScore(0.95, t + 1));
        ears.Send(new SpeechInputEvent.Transcript("Can the list be empty?", t, t + 1));
        for (var i = 0; i < 12; i++)
        {
            clock.Advance(0.25);
            await FixtureWaiting.Settle(5); // waits: drives the session's clock a step at a time
        }
        await FixtureWaiting.Eventually("the answer was spoken", () => mouth.Spoken.Contains(Answer));
        Assert.True(session.LatestSnapshot?.Transcript.Any(e => e.Speaker == Speaker.Candidate && e.Text == "Can the list be empty?") == true);

        var commits = ears.CallLog.Count(c => c == "commit");
        await session.SetMicrophoneMuted(true);
        Assert.True(session.State.IsMicrophoneMuted, "supplied ears sit behind the same mute gate");
        Assert.False(session.State.IsTalkingWhileMuted);
        ears.Send(new SpeechInputEvent.SpeechStarted(clock.Now));
        await FixtureWaiting.Eventually("talking while muted says so", () => session.State.IsTalkingWhileMuted);
        await session.SetMicrophoneMuted(false);
        Assert.False(session.State.IsTalkingWhileMuted, "unmuting takes it down");
        Assert.Equal(commits + 1, ears.CallLog.Count(c => c == "commit")); // unmuting discards what was heard while muted

        var result = await session.End();
        Assert.Equivalent(Fixtures.Checked(Fixtures.Report, result.Directory), result.Report, strict: true);
        await FixtureWaiting.Eventually("the engine stopped the ears", () => ears.CallLog.Contains("stop"));
        Assert.True(result.Directory is { } directory && File.Exists(directory.TranscriptURL));
    }

    [Fact]
    public async Task AVoiceInterviewNeedsEarsFromTheSuppliedPorts()
    {
        var scripted = Scripted([]);
        var session = new InterviewSession(
            new InterviewSetup(Fixtures.Dossier(), mode: IOMode.Voice), new OpenGrindSettings(),
            new SessionServices(
                new SessionServices.ModelsSource.Provided(new ChatModels(scripted, scripted, scripted)),
                speechPorts: (_, _) => Task.FromResult(new SpeechPorts(null, new RecordingSpeechOutput()))));
        await Assert.ThrowsAnyAsync<SessionError>(() => session.Start());
        var blocked = Assert.IsType<SessionStatus.Blocked>(session.State.Status);
        var failed = Assert.IsType<SessionBlocker.SetupFailed>(blocked.Blocker);
        Assert.Equal("A voice interview needs ears, and the supplied speech ports have none.", failed.Message);
    }

    // MARK: - Keeping the talker's cache warm

    [Fact]
    public async Task TheTalkersCacheIsReprimedInALongSilenceAndNotAfterTheEnd()
    {
        using var temp = new TemporaryDirectory();
        var clock = new ManualClock();
        var cache = new FakeCacheClient(new Usage(inputTokens: 30, cacheReadTokens: 5000));
        var scripted = Scripted([new(Fixtures.ReportJSON)]);
        var models = new ChatModels(scripted, scripted, scripted, talkerCache: cache);
        // A short idle limit keeps the test clear of the engine's own silence nudges (30 s and up).
        var session = new InterviewSession(
            new InterviewSetup(Fixtures.Dossier(), mode: IOMode.Text), new OpenGrindSettings(),
            new SessionServices(
                new SessionServices.ModelsSource.Provided(models), runner: new FakeCodeRunner(), store: new SessionStore(temp.Url), clock: clock,
                talkerCacheIdleLimit: 5));

        await session.Prepare();
        Assert.Equal(1, cache.WarmUps);
        Assert.Single(cache.Primes); // preparation primes once
        Assert.Equal(new PreparationProgress.StepState.Done("already warm (5000 tokens)"), session.State.Preparation[PreparationProgress.StepKind.PromptCache]);

        await session.Start();
        await InterviewSessionTests.WaitForTranscript(session, 1, Speaker.Interviewer);
        clock.AdvanceTo(4.9);
        await FixtureWaiting.Settle(); // quiet: no priming within five seconds of the intro
        Assert.Single(cache.Primes); // the intro's own request is under five seconds old
        clock.AdvanceTo(5);
        await FixtureWaiting.Eventually("re-primed after the idle limit", () => cache.Primes.Count == 2);
        var intro = scripted.Requests.Last(r => r.Purpose == ChatRequest.PurposeType.Talker);
        Assert.Equivalent(intro, cache.Primes[^1], strict: true); // the talker's last request, byte for byte
        await FixtureWaiting.Eventually("counted", async () =>
            (await session.CostSummary()).Lines.FirstOrDefault(l => l.Purpose == ChatRequest.PurposeType.Warmup)?.Calls == 2);

        var result = await session.End();
        var primesAtEnd = cache.Primes.Count;
        clock.Advance(600);
        await FixtureWaiting.Settle(); // quiet: no priming once the interview is over
        Assert.Equal(primesAtEnd, cache.Primes.Count); // no priming once the interview is over

        var warmup = result.Outcome.Cost.Lines.First(l => l.Purpose == ChatRequest.PurposeType.Warmup);
        Assert.Equal(primesAtEnd, warmup.Calls);
        var logged = new SessionStore(temp.Url).Load(result.Directory!.Id).Events()
            .Where(e => e.Kind is SessionEvent.KindType.ModelCall { Purpose: ChatRequest.PurposeType.Warmup }).ToList();
        Assert.Equal(primesAtEnd, logged.Count); // every priming is in the log, the first one too
    }

    // MARK: - The report

    [Fact]
    public async Task AReportReadLenientlyIsKeptAndItsRepairsAreLogged()
    {
        // Hire signal "strong" lost a whole report in the trapping-rain-water simulation.
        using var temp = new TemporaryDirectory();
        var json = Fixtures.ReportJSON.Replace("\"signal\":\"hire\"", "\"signal\":\"strong\"");
        Assert.NotEqual(Fixtures.ReportJSON, json);
        var scripted = Scripted([new(json)]);
        var session = InterviewSessionTests.Session(
            new InterviewSetup(Fixtures.Dossier(), mode: IOMode.Text), new ChatModels(scripted, scripted, scripted), temp.Url);
        await session.Start();
        await InterviewSessionTests.WaitForTranscript(session, 1, Speaker.Interviewer);

        var result = await session.End();
        var report = result.Report!;
        Assert.Equal(Report.HireSignal.StrongHire, report.Dimensions[0].Signal);
        Assert.Equal(["dimensions[0].signal: \"strong\" read as strongHire"], report.DecodingRepairs.Select(r => r.Description));
        Assert.Null(result.Outcome.ReportError);

        var saved = new SessionStore(temp.Url).Load(result.Directory!.Id);
        Assert.Equivalent(report, saved.Report, strict: true); // report.json keeps the repairs
        Assert.Contains("The report model's answer needed 1 repair: dimensions[0].signal: \"strong\" read as strongHire", Notices(saved.Events()));
    }

    [Fact]
    public async Task AnUnreadableReportSavesAnErrorAPersonCanRead()
    {
        using var temp = new TemporaryDirectory();
        var scripted = Scripted([new("I'm sorry, I can't write a report for this interview.")]);
        var session = InterviewSessionTests.Session(
            new InterviewSetup(Fixtures.Dossier(), mode: IOMode.Text), new ChatModels(scripted, scripted, scripted), temp.Url);
        await session.Start();
        await InterviewSessionTests.WaitForTranscript(session, 1, Speaker.Interviewer);

        var result = await session.End();
        Assert.Null(result.Report);
        // It once read "The operation couldn't be completed. (OpenGrindCore.StructuredReplyError error 0.)".
        Assert.Equal("The report model's answer had no JSON object in it.", result.Outcome.ReportError);
        var saved = new SessionStore(temp.Url).Load(result.Directory!.Id);
        Assert.Equal(result.Outcome.ReportError, saved.Entry.Outcome?.ReportError);
    }

    /// A report cut off at the token limit says so, and its call (billed in full) is still in
    /// the cost summary and the log. Before, parsing threw before the call was recorded, and the
    /// error blamed whatever field the truncated text lacked.
    [Fact]
    public async Task ACutOffReportSaysSoAndItsCallIsStillCounted()
    {
        using var temp = new TemporaryDirectory();
        var cut = Fixtures.ReportJSON[..(Fixtures.ReportJSON.Length * 2 / 3)];
        var usage = new Usage(inputTokens: 18_000, outputTokens: 64_000);
        var scripted = Scripted([new(cut, ChatCompletion.StopReasonType.MaxTokens, usage)]);
        var session = InterviewSessionTests.Session(
            new InterviewSetup(Fixtures.Dossier(), mode: IOMode.Text), new ChatModels(scripted, scripted, scripted), temp.Url);
        await session.Start();
        await InterviewSessionTests.WaitForTranscript(session, 1, Speaker.Interviewer);

        var result = await session.End();
        Assert.Null(result.Report);
        Assert.Equal("The report model's answer was cut off after 64000 output tokens, before it "
            + "was complete. A lower effort for that model in Settings leaves more room for the answer.", result.Outcome.ReportError);
        var line = result.Outcome.Cost.Lines.First(l => l.Purpose == ChatRequest.PurposeType.Report);
        Assert.True(line.Calls == 1 && line.Usage == usage);
        var saved = new SessionStore(temp.Url).Load(result.Directory!.Id);
        var reportCalls = saved.Events()
            .Select(e => e.Kind is SessionEvent.KindType.ModelCall { Purpose: ChatRequest.PurposeType.Report } call ? call.StopReason : (ChatCompletion.StopReasonType?)null)
            .OfType<ChatCompletion.StopReasonType>().ToList();
        Assert.Equal([ChatCompletion.StopReasonType.MaxTokens], reportCalls);
        Assert.Equivalent(result.Outcome.Cost, saved.Entry.Outcome?.Cost, strict: true);

        // A retry that is cut off again is counted too, and the saved outcome says so.
        await Assert.ThrowsAnyAsync<SessionError>(() => session.RetryReport());
        var afterRetry = new SessionStore(temp.Url).History().First().Outcome!;
        Assert.Equal(2, afterRetry.Cost.Lines.First(l => l.Purpose == ChatRequest.PurposeType.Report).Calls);
        Assert.Equal(result.Outcome.ReportError, afterRetry.ReportError);
    }

    [Fact]
    public void ErrorTextIsTheErrorsOwnWordsExceptWhereThoseSayNothing()
    {
        Assert.Equal("Claude is overloaded right now (HTTP 529 overloaded_error: Overloaded). Try again in a minute.",
            ErrorText.Describe(new ChatModelError.Http(529, "overloaded_error", "Overloaded")));
        Assert.Equal("The report model's answer didn't match the schema: overall: missing",
            ErrorText.Describe(new StructuredReplyError.Undecodable("Report", "overall: missing")));
        Assert.Equal("The scripted report model ran out of replies.",
            ErrorText.Describe(new ScriptedChatModel.ScriptError.Exhausted(ChatRequest.PurposeType.Report)));
        Assert.Equal("Cancelled.", ErrorText.Describe(new OperationCanceledException()));
        // Swift's DecodingError.typeMismatch at editor.fontSize: a JsonException carries its path.
        var decoding = new JsonException("Expected Int.", "$.editor.fontSize", null, null);
        Assert.Equal("editor.fontSize: Expected Int.", ErrorText.Describe(decoding));
    }
}
