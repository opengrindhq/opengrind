using System.Text.Json;
using OpenGrind.Core;

namespace OpenGrind.Session.Tests;

/// Session store.
public class SessionStoreTests
{
    internal static SessionRecord Record(
        ProblemDossier? problem = null, DateTimeOffset? startedAt = null, Guid? id = null) =>
        new(id ?? Guid.Parse("3FA2C1D4-0000-4000-8000-000000000001"), startedAt ?? DateTimeOffset.FromUnixTimeSeconds(1_800_000_000),
            new SessionProblem(problem ?? Fixtures.Dossier()), false, CodeLanguage.Python, 45, Strictness.Standard, IOMode.Text, "Sam", null,
            new OpenGrindSettings(), null);

    internal static SessionOutcome Outcome(Report.HireSignal? overall = Report.HireSignal.Hire, double elapsed = 1200) =>
        new(DateTimeOffset.FromUnixTimeSeconds(1_800_001_200), EndReason.UserEnded, elapsed, Phase.Coding, overall, null,
            new TestTally(Fixtures.PassingRun), CostSummary.Empty, LatencySummary.Empty);

    /// A walkthrough's step picture is the last board that held anything during the step: a clear at the step's end leaves it be, and an
    /// empty file stays for a step whose board was clear all through.
    [Fact]
    public void AStepKeepsTheLastBoardThatHeldAnythingEvenWhenTheTeacherClearsItAtTheEnd()
    {
        using var temp = new TemporaryDirectory();
        var directory = new SessionDirectory(temp.Url);
        static BoardSnapshot Picture(byte[] bytes, int elements) => new(bytes, 1, 1, elements);
        byte[]? Kept(int step) => File.ReadAllBytes(Path.Combine(directory.StageBoardsDirectory, $"step-{step}.png"));
        directory.WriteStepBoard(Picture([1], 3), 3);
        directory.WriteStepBoard(Picture([2, 2], 5), 3);
        directory.WriteStepBoard(Picture([], 0), 3); // the clear before step 4 opens, still in step 3
        Assert.Equal(new byte[] { 2, 2 }, Kept(3)); // the hand trace stays: the last board that held anything
        directory.WriteStepBoard(Picture([], 0), 4); // step 4 opens on the cleared board
        Assert.Empty(Kept(4)!); // a step whose board was clear all through reads as clear
        directory.WriteStepBoard(Picture([7], 2), 4);
        Assert.Equal(new byte[] { 7 }, Kept(4)); // what is drawn later in the step replaces it
        directory.WriteStepBoard(Picture([8], 2), 3);
        Assert.Equal(new byte[] { 8 }, Kept(3)); // a later picture of a step replaces the earlier
    }

    [Fact]
    public void DirectoryNamesSayWhenAndWhat()
    {
        var date = DateTimeOffset.FromUnixTimeSeconds(1_800_000_000); // 2027-01-15 08:00 UTC
        Assert.Equal("2027-01-15-0800-trapping-rain-water-3fa2c1",
            SessionStore.DirectoryName(date, "trapping-rain-water", "3fa2c1", TimeZoneInfo.Utc));
        var kolkata = TestEnvironment.Zone("Asia/Kolkata");
        Assert.Equal("2027-01-15-1330-coin-change-abcdef", SessionStore.DirectoryName(date, "coin-change", "abcdef", kolkata));
    }

    [Fact]
    public void CreateWritesTheConfig()
    {
        using var temp = new TemporaryDirectory();
        var store = new SessionStore(Path.Combine(temp.Url, "sessions"));
        var record = Record();
        var directory = store.Create(record);
        Assert.EndsWith("-pair-gap-3fa2c1", directory.Id);
        Assert.Equal("sessions", Path.GetFileName(Path.GetDirectoryName(directory.Url)));
        Assert.True(File.Exists(directory.ConfigURL));
        var saved = SessionJSON.Read<SessionRecord>(directory.ConfigURL);
        Assert.Equivalent(record, saved, strict: true);
        Assert.Equal(SessionRecord.CurrentFormat, saved.Format);
        var text = File.ReadAllText(directory.ConfigURL);
        Assert.Contains("\"startedAt\" : \"2027-01-15T08:00:00Z\"", text); // ISO 8601 dates
        Assert.DoesNotContain("sk-ant", text); // no secrets in the config
    }

    [Fact]
    public void ACollidingNameGetsALongerSuffix()
    {
        using var temp = new TemporaryDirectory();
        var store = new SessionStore(temp.Url);
        var first = store.Create(Record(id: Guid.Parse("3FA2C1D4-0000-4000-8000-000000000001")));
        var second = store.Create(Record(id: Guid.Parse("3FA2C1D4-0000-4000-8000-000000000002")));
        Assert.NotEqual(first.Id, second.Id);
        Assert.EndsWith("-3fa2c1d400", second.Id);
    }

    [Fact]
    public void SavesAndLoadsEverything()
    {
        using var temp = new TemporaryDirectory();
        var store = new SessionStore(temp.Url);
        var directory = store.Create(Record());
        List<TranscriptEntry> transcript =
        [
            new(Speaker.Interviewer, "Hi, I'm Sam.", 0, end: 2),
            new(Speaker.Candidate, "Can the list be empty?", 5, end: 6),
        ];
        directory.WriteTranscript(transcript);
        directory.WriteCode(
        [
            new CodeSnapshot(61.7, "def f():\n    pass\n"),
            new CodeSnapshot(61.9, "def f():\n    return 1\n"),
            new CodeSnapshot(754.2, "def f():\n    return 2\n"),
        ], CodeLanguage.Python);
        directory.WriteNotebook(Notebook.Blank);
        directory.WriteReport(Fixtures.Report);
        directory.WriteOutcome(Outcome());

        var files = Directory.GetFiles(directory.CodeDirectory).Select(Path.GetFileName).Order(StringComparer.Ordinal).ToList();
        Assert.Equal(["0061-1.py", "0061.py", "0754.py"], files);

        var saved = store.Load(directory.Id);
        Assert.Equivalent(transcript, saved.Transcript, strict: true);
        Assert.Equal(["def f():\n    pass\n", "def f():\n    return 1\n", "def f():\n    return 2\n"], saved.CodeSnapshots.Select(s => s.Code));
        Assert.Equal([61.0, 61, 754], saved.CodeSnapshots.Select(s => s.At));
        Assert.Equivalent(Notebook.Blank, saved.Notebook, strict: true);
        Assert.Equivalent(Fixtures.Report, saved.Report, strict: true);
        Assert.Equivalent(Outcome(), saved.Entry.Outcome, strict: true);
        Assert.True(saved.Entry.IsComplete);
    }

    [Fact]
    public void HistoryIsNewestFirstAndSkipsJunk()
    {
        using var temp = new TemporaryDirectory();
        var store = new SessionStore(temp.Url);
        Assert.Empty(store.History()); // no directory yet
        var older = store.Create(Record(
            problem: Fixtures.Dossier(id: "coin-change", title: "Coin Change"), startedAt: DateTimeOffset.FromUnixTimeSeconds(1_700_000_000),
            id: Guid.NewGuid()));
        older.WriteOutcome(Outcome(overall: Report.HireSignal.LeanNoHire, elapsed: 2700));
        var newer = store.Create(Record(startedAt: DateTimeOffset.FromUnixTimeSeconds(1_800_000_000), id: Guid.NewGuid()));
        Directory.CreateDirectory(Path.Combine(temp.Url, "not-a-session"));
        File.WriteAllText(Path.Combine(temp.Url, "stray.txt"), "x");

        var history = store.History();
        Assert.Equal([newer.Id, older.Id], history.Select(e => e.Id));
        Assert.False(history[0].IsComplete); // no outcome: interrupted
        Assert.Null(history[0].Duration);
        Assert.Equal(Report.HireSignal.LeanNoHire, history[1].Overall);
        Assert.Equal(2700, history[1].Duration);
        Assert.Equal("Coin Change", history[1].Problem.Title);
        Assert.Equal(["coin-change"], store.PracticedProblemIDs()); // only finished sessions count
    }

    [Fact]
    public void TheRunFieldRoundTrips()
    {
        using var temp = new TemporaryDirectory();
        var store = new SessionStore(temp.Url);
        var record = Record();
        record.Run = new AssessmentRunMark(Guid.Parse("0A0B0C0D-0000-4000-8000-000000000001"), 2, 60);
        var directory = store.Create(record);
        var text = File.ReadAllText(directory.ConfigURL);
        Assert.Contains("\"run\" : {", text);
        Assert.Contains("\"part\" : 2", text);
        var saved = SessionJSON.Read<SessionRecord>(directory.ConfigURL);
        Assert.Equal(record.Run, saved.Run);
    }

    [Fact]
    public void AnOlderRecordWithoutTheRunReadsAsBefore()
    {
        using var temp = new TemporaryDirectory();
        var store = new SessionStore(temp.Url);
        var directory = store.Create(Record());
        var text = File.ReadAllText(directory.ConfigURL);
        Assert.DoesNotContain("\"run\"", text); // no run, no key
        var saved = SessionJSON.Read<SessionRecord>(directory.ConfigURL);
        Assert.Null(saved.Run);
        Assert.Equivalent(Record(), saved, strict: true);
    }

    [Fact]
    public void DeletesAndRefusesPathsOutsideTheRoot()
    {
        using var temp = new TemporaryDirectory();
        var store = new SessionStore(Path.Combine(temp.Url, "sessions"));
        var directory = store.Create(Record());
        Assert.Equal("../sessions", Assert.Throws<SessionStoreError.NotFound>(() => store.Load("../sessions")).Id);
        Assert.Equal("nope", Assert.Throws<SessionStoreError.NotFound>(() => store.Delete("nope")).Id);
        store.Delete(directory.Id);
        Assert.False(Directory.Exists(directory.Url));
        Assert.Empty(store.History());
    }

    [Fact]
    public void EventsAreReadBackSkippingBadLines()
    {
        using var temp = new TemporaryDirectory();
        var store = new SessionStore(temp.Url);
        var directory = store.Create(Record());
        var lines = new[]
        {
            JsonSerializer.Serialize(new SessionEvent(0, 10, new SessionEvent.KindType.Paused()), CoreJson.Default.SessionEvent),
            JsonSerializer.Serialize(new SessionEvent(1, 11, new SessionEvent.KindType.Resumed()), CoreJson.Default.SessionEvent),
        };
        File.WriteAllText(directory.EventsURL, string.Join("\n", lines) + "\n" + "{\"t\": 2, \"kind\": {\"fromTheFuture\": {}}}\n{\"t\": 3");
        var events = store.Load(directory.Id).Events();
        Assert.Equal<SessionEvent.KindType>([new SessionEvent.KindType.Paused(), new SessionEvent.KindType.Resumed()], events.Select(e => e.Kind));
    }
}

/// Summaries.
public class SummaryTests
{
    private static TurnLatency Latency(string trigger, double ended, double firstAudio, double? sent = null, double? token = null) =>
        new(trigger)
        {
            SpeechEndedAt = ended,
            RequestSentAt = sent,
            FirstTokenAt = token,
            FirstAudioAt = firstAudio,
        };

    [Fact]
    public void LatencyCountsRepliesOnly()
    {
        List<TurnLatency> turns =
        [
            Latency("intro", 0, 3),
            Latency("candidateTurn", 10, 10.8, sent: 10.3, token: 10.6),
            Latency("candidateTurn", 20, 21.0, sent: 20.4, token: 20.8),
            Latency("typed", 30, 30.9, sent: 30.1, token: 30.5),
            Latency("nudge", 40, 45),
        ];
        var summary = new LatencySummary(turns, connectionRoundTrip: 0.3);
        Assert.Equal(3, summary.MeasuredTurns);
        Assert.True(Math.Abs((summary.MedianTotal ?? 0) - 0.9) < 1e-9);
        Assert.True(Math.Abs((summary.P90Total ?? 0) - 1.0) < 1e-9);
        Assert.True(Math.Abs((summary.WorstTotal ?? 0) - 1.0) < 1e-9);
        Assert.True(Math.Abs((summary.MedianTimeToFirstToken ?? 0) - 0.4) < 1e-9);
        Assert.Equal(["request sent", "first token", "first audio"], summary.Stages.Select(s => s.Name));
        Assert.Equal(0.3, summary.ConnectionRoundTrip);
        Assert.Null(LatencySummary.Empty.MedianTotal);
        Assert.Empty(LatencySummary.Empty.Stages);
    }

    [Fact]
    public void PercentilesUseNearestRank()
    {
        List<double> values = [1, 2, 3, 4, 5, 6, 7, 8, 9, 10];
        Assert.Equal(5, LatencySummary.Percentile(values, 0.5));
        Assert.Equal(9, LatencySummary.Percentile(values, 0.9));
        Assert.Equal(4, LatencySummary.Percentile([4], 0.9));
        Assert.Null(LatencySummary.Percentile([], 0.5));
    }

    [Fact]
    public void CostIsPerPurposeInAFixedOrder()
    {
        var ledger = new UsageLedger();
        ledger.Record(new Usage(inputTokens: 1_000_000), "claude-opus-5-5", ChatRequest.PurposeType.Report);
        ledger.Record(new Usage(outputTokens: 1_000_000), "claude-haiku-5-5", ChatRequest.PurposeType.Talker);
        ledger.Record(new Usage(inputTokens: 500), "qwen3-4b", ChatRequest.PurposeType.Thinker);
        var cost = new CostSummary(ledger);
        Assert.Equal([ChatRequest.PurposeType.Talker, ChatRequest.PurposeType.Thinker, ChatRequest.PurposeType.Report], cost.Lines.Select(l => l.Purpose));
        Assert.True(Math.Abs(cost.TotalUSD - 4.5) < 1e-9, "$4 of Opus input plus $0.50 of Haiku output");
        Assert.Equal(["qwen3-4b"], cost.UnpricedModels);
        Assert.Equal(1, cost.Lines[0].Calls);
        Assert.Equal(0, CostSummary.Empty.TotalUSD);
    }

    [Fact]
    public void ACallCanBeAddedToASavedSummary()
    {
        // A report written later from History: only the saved summary is left, not the ledger.
        var ledger = new UsageLedger();
        ledger.Record(new Usage(outputTokens: 1_000_000), "claude-haiku-5-5", ChatRequest.PurposeType.Talker);
        ledger.Record(new Usage(inputTokens: 1_000), "claude-sonnet-5-5", ChatRequest.PurposeType.Thinker);
        var cost = new CostSummary(ledger);

        cost.Record(new Usage(inputTokens: 1_000_000), "claude-opus-5-5", ChatRequest.PurposeType.Report);
        ledger.Record(new Usage(inputTokens: 1_000_000), "claude-opus-5-5", ChatRequest.PurposeType.Report);
        var expected = new CostSummary(ledger);
        Assert.Equivalent(expected.Lines, cost.Lines, strict: true); // the same as if the ledger had seen the call
        Assert.True(Math.Abs(cost.TotalUSD - expected.TotalUSD) < 1e-12);
        Assert.Equal([ChatRequest.PurposeType.Talker, ChatRequest.PurposeType.Thinker, ChatRequest.PurposeType.Report], cost.Lines.Select(l => l.Purpose));

        cost.Record(new Usage(inputTokens: 500), "qwen3-4b", ChatRequest.PurposeType.Report);
        var report = cost.Lines[2];
        Assert.Equal(2, report.Calls);
        Assert.Equal(["claude-opus-5-5", "qwen3-4b"], report.Models);
        Assert.Equal(1_000_500, report.Usage.InputTokens);
        Assert.Equal(["qwen3-4b"], cost.UnpricedModels);
        Assert.True(Math.Abs(cost.TotalUSD - new CostSummary(ledger).TotalUSD) < 1e-12, "unpriced calls add nothing");
    }
}
