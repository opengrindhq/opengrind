using System.Diagnostics;
using OpenGrind.Core;
using OpenGrind.LLM;

namespace OpenGrind.Session.Tests;

/// How an interview ends when something is in the way: a quit while the report is written,
/// the engine ending the interview while the editor's last keystrokes are in flight, and a
/// report written later from History that comes back unreadable.
public class SessionEndingTests
{
    internal const string Intro = InterviewSessionTests.Intro;

    internal static (InterviewSession Session, ScriptedChatModel Scripted) Session(
        ScriptedChatModel.Response report, string root, double minutes = 45, IInterviewClock? clock = null)
    {
        var scripted = SessionRobustnessTests.Scripted([report]);
        var session = new InterviewSession(
            new InterviewSetup(Fixtures.Dossier(), CodeLanguage.Python, minutes, mode: IOMode.Text),
            new OpenGrindSettings(),
            new SessionServices(
                new SessionServices.ModelsSource.Provided(new ChatModels(scripted, scripted, scripted)),
                runner: new FakeCodeRunner(), store: new SessionStore(root), clock: clock ?? new SystemClock()));
        return (session, scripted);
    }

    private static List<string> Notices(List<SessionEvent> events) =>
        events.Select(e => e.Kind is SessionEvent.KindType.Notice n ? n.Value.Message : null).OfType<string>().ToList();

    // MARK: - Quitting while the report is written

    /// quit-during-report-loses-session (the session's half): the outcome used to be written
    /// only after the report call returned, so a quit during that minute left a session
    /// History called interrupted, and the app had to race a timer to write one itself.
    [Fact]
    public async Task AnOutcomeIsSavedBeforeTheReportAndAQuitAbandonsTheCall()
    {
        using var temp = new TemporaryDirectory();
        var slow = new ScriptedChatModel.Response(
            Fixtures.ReportJSON, pacing: new ScriptedChatModel.Pacing(TimeSpan.FromSeconds(3600), TimeSpan.Zero));
        var (session, scripted) = Session(slow, temp.Url);
        await session.Start();
        await InterviewSessionTests.WaitForTranscript(session, 1, Speaker.Interviewer);

        var ending = Task.Run(() => session.End());
        var store = new SessionStore(temp.Url);
        await FixtureWaiting.Eventually("the report call went out", () => scripted.Requests.Any(r => r.Purpose == ChatRequest.PurposeType.Report));
        await FixtureWaiting.Eventually("an outcome is on disk while the report is written", () => store.History().FirstOrDefault()?.Outcome is not null);
        var pending = store.History().First();
        Assert.True(pending.IsComplete, "History shows it finished, not interrupted");
        Assert.Equal(SessionOutcome.ReportPending, pending.Outcome?.ReportError);
        Assert.Equal(EndReason.UserEnded, pending.Outcome?.EndReason);
        Assert.IsType<SessionStatus.Finishing>(session.State.Status);

        var quit = Stopwatch.StartNew();
        var result = await session.End(generateReport: false);
        Assert.True(quit.Elapsed < TimeSpan.FromSeconds(60), "the report call is cancelled, not waited for its hour");
        Assert.Null(result.Report);
        Assert.Equal(SessionOutcome.ReportSkippedAtQuit, result.Outcome.ReportError);
        Assert.Same(result, await ending); // the first caller gets the same result

        var saved = store.Load(result.Directory!.Id);
        Assert.Equal(SessionOutcome.ReportSkippedAtQuit, saved.Entry.Outcome?.ReportError);
        Assert.NotNull(saved.ReportInput); // History can write the report later
        Assert.Null(saved.Report);
        Assert.Contains(SessionOutcome.ReportSkippedAtQuit, Notices(saved.Events()));
    }

    [Fact]
    public async Task AnOutcomeWrittenAfterAFinishedReportReplacesThePendingOne()
    {
        using var temp = new TemporaryDirectory();
        var (session, _) = Session(new ScriptedChatModel.Response(Fixtures.ReportJSON), temp.Url);
        await session.Start();
        await InterviewSessionTests.WaitForTranscript(session, 1, Speaker.Interviewer);
        var result = await session.End();
        Assert.Null(result.Outcome.ReportError);
        Assert.Same(result, await session.End(generateReport: false)); // a quit after the report changes nothing
        var outcome = new SessionStore(temp.Url).History().First().Outcome!;
        Assert.Null(outcome.ReportError);
        Assert.Equal(Report.HireSignal.Hire, outcome.Overall);
    }

    // MARK: - The code on screen

    /// final-code-when-engine-ends: on time up or the interviewer's close, the saved final
    /// code was whatever the engine last heard, up to 2 s behind the editor.
    [Fact]
    public async Task TheCodeOnScreenIsSavedWhenTheEngineEndsTheInterview()
    {
        using var temp = new TemporaryDirectory();
        var clock = new ManualClock();
        var (session, _) = Session(new ScriptedChatModel.Response(Fixtures.ReportJSON), temp.Url, minutes: 1, clock: clock);
        var heard = "def has_pair_with_gap(nums, k):\n    return False\n";
        var onScreen = "def has_pair_with_gap(nums, k):\n    seen = set(nums)\n    return k in seen\n";
        var reads = 0;
        session.SetCodeSource(() =>
        {
            Interlocked.Increment(ref reads);
            return Task.FromResult<string?>(onScreen);
        });
        await session.Start();
        await InterviewSessionTests.WaitForTranscript(session, 1, Speaker.Interviewer);
        await session.CodeChanged(heard);

        // Past the one-minute limit and the engine's grace, so the engine ends it.
        // Time passes on the session's clock until the engine ends it.
        await FixtureWaiting.Eventually("the session finished", () =>
        {
            if (session.State.Status is SessionStatus.Finished) return true;
            clock.Advance(5);
            return false;
        });
        await FixtureWaiting.Eventually("the engine ended the interview", () => session.State.Status is SessionStatus.Finished);
        var result = await session.End();
        Assert.Equal(EndReason.TimeUp, result.Outcome.EndReason);
        Assert.Equal(1, Volatile.Read(ref reads));
        Assert.Equal(onScreen, result.FinalCode);

        var saved = new SessionStore(temp.Url).Load(result.Directory!.Id);
        Assert.Equal(onScreen, saved.CodeSnapshots[^1].Code);
        Assert.Equal(onScreen, saved.ReportInput?.CodeTimeline[^1].Code); // the report sees it too
        Assert.Contains(saved.CodeSnapshots, s => s.Code == heard); // what the engine heard earlier is kept
        var logged = saved.Events().Select(e => e.Kind is SessionEvent.KindType.Code c ? c.Text : null).OfType<string>().ToList();
        Assert.Equal(onScreen, logged[^1]);
    }

    [Fact]
    public async Task ACodeSourceThatDoesntAnswerIsSkipped()
    {
        using var temp = new TemporaryDirectory();
        var (session, _) = Session(new ScriptedChatModel.Response(Fixtures.ReportJSON), temp.Url);
        var code = "def has_pair_with_gap(nums, k):\n    return True\n";
        session.SetCodeSource(async () =>
        {
            try { await Task.Delay(TimeSpan.FromSeconds(3600)); } catch (OperationCanceledException) { }
            return "never";
        }, TimeSpan.FromMilliseconds(100));
        await session.Start();
        await InterviewSessionTests.WaitForTranscript(session, 1, Speaker.Interviewer);
        await session.CodeChanged(code);
        var started = Stopwatch.StartNew();
        var result = await session.End();
        Assert.True(started.Elapsed < TimeSpan.FromSeconds(60), "the editor's 100 ms limit, not its hour");
        Assert.Equal(code, result.FinalCode);
    }

    [Fact]
    public void TheScreensCodeReplacesASnapshotTakenAtTheEnd()
    {
        var early = new CodeSnapshot(100, "a");
        var atEnd = new CodeSnapshot(300, "b");
        Assert.Equal([early, new CodeSnapshot(300, "c")], InterviewSession.Timeline([early, atEnd], "c", 300));
        Assert.Equal([early, new CodeSnapshot(300, "c")], InterviewSession.Timeline([early], "c", 300));
        Assert.Null(InterviewSession.Timeline([early, atEnd], "b", 300)); // already the last
        Assert.Null(InterviewSession.Timeline([early], "", 300)); // empty code is left out, as the engine does
        Assert.Equal([new CodeSnapshot(0, "c")], InterviewSession.Timeline([], "c", 0));
    }

    // MARK: - A report written later, from History

    /// write-report-from-history-uncounted: History's Write Report used `ReportGenerator.Generate`,
    /// which throws the completion away when it can't be read, so a billed report that came
    /// back cut off was never added to the saved cost.
    [Fact]
    public async Task AReportWrittenFromHistoryIsCountedEvenWhenItCantBeRead()
    {
        using var temp = new TemporaryDirectory();
        var (session, _) = Session(new ScriptedChatModel.Response(Fixtures.ReportJSON), temp.Url);
        await session.Start();
        await InterviewSessionTests.WaitForTranscript(session, 1, Speaker.Interviewer);
        var ended = await session.End(generateReport: false);
        var id = ended.Directory!.Id;
        var store = new SessionStore(temp.Url);
        var before = store.Load(id).Entry.Outcome!;
        Assert.DoesNotContain(before.Cost.Lines, l => l.Purpose == ChatRequest.PurposeType.Report);

        var generator = new OpenGrindSettings().ReportGenerator();
        var cut = Fixtures.ReportJSON[..(Fixtures.ReportJSON.Length / 2)];
        var usage = new Usage(inputTokens: 18_000, outputTokens: 64_000);
        var cutOff = new ScriptedChatModel(new ScriptedChatModel.Script.Sequence(
            [new ScriptedChatModel.Response(cut, ChatCompletion.StopReasonType.MaxTokens, usage)]));
        await Assert.ThrowsAnyAsync<StructuredReplyError>(() => store.WriteReport(id, generator, cutOff));
        var saved = store.Load(id);
        var outcome = saved.Entry.Outcome!;
        var line = outcome.Cost.Lines.First(l => l.Purpose == ChatRequest.PurposeType.Report);
        Assert.True(line.Calls == 1 && line.Usage == usage);
        Assert.True(outcome.Cost.TotalUSD > before.Cost.TotalUSD);
        Assert.True(outcome.ReportError?.Contains("cut off") == true);
        Assert.Null(saved.Report);

        // A second attempt that works is added to the same line.
        var good = new ScriptedChatModel(new ScriptedChatModel.Script.Sequence([new ScriptedChatModel.Response(Fixtures.ReportJSON, usage: usage)]));
        var report = await store.WriteReport(id, generator, good);
        Assert.Equivalent(Fixtures.Checked(Fixtures.Report, saved.Directory), report, strict: true);
        saved = store.Load(id);
        outcome = saved.Entry.Outcome!;
        Assert.Equal(2, outcome.Cost.Lines.First(l => l.Purpose == ChatRequest.PurposeType.Report).Calls);
        Assert.Null(outcome.ReportError);
        Assert.Equal(Report.HireSignal.Hire, outcome.Overall);
        Assert.Equivalent(Fixtures.Checked(Fixtures.Report, saved.Directory), saved.Report, strict: true);
        var calls = saved.Events()
            .Select(e => e.Kind is SessionEvent.KindType.ModelCall { Purpose: ChatRequest.PurposeType.Report } call ? call.StopReason : (ChatCompletion.StopReasonType?)null)
            .OfType<ChatCompletion.StopReasonType>().ToList();
        Assert.Equal([ChatCompletion.StopReasonType.MaxTokens, ChatCompletion.StopReasonType.EndTurn], calls);
    }

    [Fact]
    public async Task AFailedCallFromHistoryChangesNothing()
    {
        using var temp = new TemporaryDirectory();
        var (session, _) = Session(new ScriptedChatModel.Response(Fixtures.ReportJSON), temp.Url);
        await session.Start();
        await InterviewSessionTests.WaitForTranscript(session, 1, Speaker.Interviewer);
        var id = (await session.End(generateReport: false)).Directory!.Id;
        var store = new SessionStore(temp.Url);
        var before = store.Load(id).Entry.Outcome;
        // Swift's URLError(.notConnectedToInternet): the network's own error.
        var offline = new ScriptedChatModel(new ScriptedChatModel.Script.Sequence(
            [ScriptedChatModel.Response.Failure(new HttpRequestException("The Internet connection appears to be offline."))]));
        await Assert.ThrowsAsync<HttpRequestException>(() => store.WriteReport(id, new OpenGrindSettings().ReportGenerator(), offline));
        Assert.Equivalent(before, store.Load(id).Entry.Outcome, strict: true); // nothing is known to have been billed
    }
}
