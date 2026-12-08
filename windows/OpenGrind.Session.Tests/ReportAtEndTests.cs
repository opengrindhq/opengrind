using System.Text;
using OpenGrind.Core;
using OpenGrind.LLM;

namespace OpenGrind.Session.Tests;

/// `SetReportAtEnd(_:)`, which the app sets from Settings → Interview: without it the session
/// writes the report as before (the CLI, every other test); with it off, the interview's end,
/// however it comes, saves everything, publishes the estimate and spends nothing.
public class ReportAtEndTests
{
    internal static int ReportCalls(ScriptedChatModel model) => model.Requests.Count(r => r.Purpose == ChatRequest.PurposeType.Report);

    [Fact]
    public async Task OffEndsWithoutTheReportUntilAsked()
    {
        using var temp = new TemporaryDirectory();
        var (session, scripted) = SessionEndingTests.Session(new ScriptedChatModel.Response(Fixtures.ReportJSON), temp.Url);
        await session.SetReportAtEnd(false);
        await session.Start();
        await InterviewSessionTests.WaitForTranscript(session, 1, Speaker.Interviewer);
        var result = await session.End();
        Assert.Null(result.Report);
        Assert.True(result.Outcome.ReportError is null && result.Outcome.ReportFailure is null, "a skip, not a failure");
        Assert.Equal(0, ReportCalls(scripted));
        var estimate = session.State.ReportEstimate!;
        Assert.Equal(new OpenGrindSettings().Models.Report, estimate.Choice);
        Assert.True(estimate.InputTokens > 1_000);

        var report = await session.RetryReport();
        Assert.Equal(Fixtures.Report.Overall, report.Overall);
        Assert.Equal(1, ReportCalls(scripted));
    }

    [Fact]
    public async Task AnExplicitAnswerWins()
    {
        using var temp = new TemporaryDirectory();
        var (session, scripted) = SessionEndingTests.Session(new ScriptedChatModel.Response(Fixtures.ReportJSON), temp.Url);
        await session.SetReportAtEnd(false);
        await session.Start();
        await InterviewSessionTests.WaitForTranscript(session, 1, Speaker.Interviewer);
        var result = await session.End(generateReport: true);
        Assert.NotNull(result.Report);
        Assert.Equal(1, ReportCalls(scripted));
        Assert.NotNull(session.State.ReportEstimate); // published under every setting
    }

    /// Time up: the engine ends the interview itself, and the setting still holds.
    [Fact]
    public async Task TheEngineEndingTheInterviewFollowsIt()
    {
        using var temp = new TemporaryDirectory();
        var clock = new ManualClock();
        var (session, scripted) = SessionEndingTests.Session(new ScriptedChatModel.Response(Fixtures.ReportJSON), temp.Url, minutes: 1, clock: clock);
        await session.SetReportAtEnd(false);
        await session.Start();
        await InterviewSessionTests.WaitForTranscript(session, 1, Speaker.Interviewer);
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
        Assert.Null(result.Report);
        Assert.Equal(0, ReportCalls(scripted));
        var saved = new SessionStore(temp.Url).Load(result.Directory!.Id);
        Assert.True(saved.ReportInput is not null && saved.Report is null && saved.Entry.IsComplete);
    }

    [Fact]
    public async Task TheDefaultStillWritesIt()
    {
        using var temp = new TemporaryDirectory();
        var (session, scripted) = SessionEndingTests.Session(new ScriptedChatModel.Response(Fixtures.ReportJSON), temp.Url);
        await session.Start();
        await InterviewSessionTests.WaitForTranscript(session, 1, Speaker.Interviewer);
        var result = await session.End();
        Assert.NotNull(result.Report);
        Assert.Equal(1, ReportCalls(scripted));
    }

    [Fact]
    public void TheSettingDefaultsToAskAndIsRemembered()
    {
        Assert.Equal(ReportPolicy.Ask, new OpenGrindSettings().ReportAfterInterview);
        using var temp = new TemporaryDirectory();
        var store = SettingsStore.Of(temp.File("settings.json"));
        var settings = new OpenGrindSettings();
        settings.ReportAfterInterview = ReportPolicy.Never;
        store.Save(settings);
        Assert.Equal(ReportPolicy.Never, store.Load().ReportAfterInterview);
        // A file from before the setting reads as Ask.
        File.WriteAllBytes(store.FileURL, Encoding.UTF8.GetBytes("""{"version": 2, "showCaptions": false}"""));
        Assert.Equal(ReportPolicy.Ask, store.Load().ReportAfterInterview);
    }
}
