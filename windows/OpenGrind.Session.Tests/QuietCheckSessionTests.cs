using System.Text.Json;
using OpenGrind.Core;
using OpenGrind.LLM;

namespace OpenGrind.Session.Tests;

/// The final quiet check as the session makes it at the end of an interview.
public class QuietCheckSessionTests
{
    internal const string Heard = "def has_pair_with_gap(nums, k):\n    return False\n";
    internal const string OnScreen = "def has_pair_with_gap(nums, k):\n    seen = set(nums)\n    return k in seen\n";

    internal static async Task<InterviewSession> Started(string root, FakeCodeRunner runner)
    {
        var (models, _) = InterviewSessionTests.ScriptedModels();
        var setup = new InterviewSetup(Fixtures.Dossier(), CodeLanguage.Python, 45, mode: IOMode.Text);
        var session = InterviewSessionTests.Session(setup, models, root, runner);
        await session.Start();
        await InterviewSessionTests.WaitForTranscript(session, 1, Speaker.Interviewer);
        await FixtureWaiting.Eventually("the problem is revealed", () => session.LatestSnapshot?.ProblemRevealed == true);
        await session.CodeChanged(Heard);
        session.SetCodeSource(() => Task.FromResult<string?>(OnScreen));
        return session;
    }

    [Fact]
    public async Task TheSavedReportInputHasTheFinalCheckOfTheScreenCode()
    {
        using var temp = new TemporaryDirectory();
        var runner = new FakeCodeRunner();
        var session = await Started(temp.Url, runner);
        var result = await session.End(generateReport: false);
        Assert.Equal([OnScreen], runner.RunCodes); // the code on screen, which the engine never heard
        var saved = new SessionStore(temp.Url).Load(result.Directory!.Id);
        var input = saved.ReportInput!;
        var final = input.QuietChecks![^1];
        Assert.True(final.IsFinal && final.FromTheirRun is null);
        Assert.Equal(input.Elapsed, final.At); // stamped at the end, not when it finished
        Assert.True(final.Brief.PassedEveryTest);
        var logged = saved.Events().Any(e => e.Kind is SessionEvent.KindType.QuietCheck { Check.IsFinal: true });
        Assert.True(logged);
    }

    [Fact]
    public async Task AQuitSkipsTheFinalCheck()
    {
        using var temp = new TemporaryDirectory();
        var runner = new FakeCodeRunner();
        var session = await Started(temp.Url, runner);
        var result = await session.End(generateReport: false, quitting: true);
        Assert.Empty(runner.RunCodes);
        var saved = new SessionStore(temp.Url).Load(result.Directory!.Id);
        Assert.NotNull(saved.ReportInput?.QuietChecks);
        Assert.Empty(saved.ReportInput!.QuietChecks!); // checks were on; none was made
    }

    /// History's "Write Report" resolves the citations in the saved session too: a quote the model
    /// wrote itself, with nothing cited, is dropped.
    [Fact]
    public async Task HistorysWriteReportDropsAnInventedQuote()
    {
        using var temp = new TemporaryDirectory();
        var session = await Started(temp.Url, new FakeCodeRunner());
        await session.Send("Can the list be empty?");
        await InterviewSessionTests.WaitForTranscript(session, 2, Speaker.Interviewer);
        var result = await session.End(generateReport: false);
        var id = result.Directory!.Id;
        var written = Fixtures.Report;
        written.Dimensions[0].Evidence.Add(new Report.EvidenceQuote(3, "I always test the empty list", "Made up."));
        var json = JsonSerializer.Serialize(written, CoreJson.Default.Report);
        var model = new ScriptedChatModel(new ScriptedChatModel.Script.Sequence(
            [new ScriptedChatModel.Response(json, usage: new Usage(inputTokens: 10, outputTokens: 10))]));
        var store = new SessionStore(temp.Url);
        var report = await store.WriteReport(id, new ReportGenerator(), model);
        Assert.Equal(["Can the list be empty?"], report.Dimensions[0].Evidence.Select(e => e.Quote));
        Assert.Equivalent(new Report.QuoteCheckType(2, 1, []), report.QuoteCheck, strict: true);
        var saved = store.Load(id);
        Assert.Equivalent(report.QuoteCheck, saved.Report?.QuoteCheck, strict: true);
        var notices = saved.Events().Select(e => e.Kind is SessionEvent.KindType.Notice n ? n.Value.Message : null).OfType<string>().ToList();
        Assert.Contains("The report's quotes: 1 of 2 cited nothing in the session, dropped", notices);
    }
}
