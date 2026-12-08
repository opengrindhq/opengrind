using System.Text;
using OpenGrind.Core;

namespace OpenGrind.Session.Tests;

/// Practice attempts on disk.
public class PracticeStoreTests
{
    internal static PracticeOutcome Outcome(bool submit = true, int hints = 1, bool solution = false)
    {
        var run = new RunResult(RunResult.StatusType.Failed, CodeLanguage.Python,
        [
            new CaseResult("ex1", passed: true, visible: true, args: [1], expected: 1, actual: 1),
            new CaseResult("h1", passed: false, visible: false, args: [2], expected: 2, actual: 3),
            new CaseResult("h2", passed: true, visible: false, args: [3], expected: 3, actual: 3),
        ], wallTimeMs: 12);
        return new PracticeOutcome(
            DateTimeOffset.FromUnixTimeSeconds(1_800_001_000), 1_234, true, 28,
            new PracticeRunTally(run, 300), submit ? new PracticeRunTally(run, 900) : null,
            2, submit ? 1 : 0, "def f():\n    return 1\n",
            Enumerable.Range(0, hints).Select(i => new PracticeHint(i + 1, $"Hint {i + 1}", 60.0 * (i + 1))).ToList(),
            solution, solution ? 1_000 : null, null);
    }

    internal static SessionRecord Record(DateTimeOffset? startedAt = null) =>
        SessionRecord.Practice(
            startedAt ?? DateTimeOffset.FromUnixTimeSeconds(1_800_000_000), Fixtures.Dossier(), false, CodeLanguage.Python, 28,
            null, new OpenGrindSettings(), sessionID: Guid.Parse("3FA2C1D4-0000-4000-8000-0000000000AA"));

    [Fact]
    public void ASavedAttemptIsInHistoryAsPractice()
    {
        using var temp = new TemporaryDirectory();
        var store = new SessionStore(temp.Url);
        var directory = store.SavePractice(Record(), Outcome(solution: true));
        Assert.True(File.Exists(directory.PracticeURL));
        Assert.False(File.Exists(directory.OutcomeURL)); // no interview outcome for practice

        var history = store.History();
        var entry = Assert.Single(history);
        Assert.True(entry.IsPractice);
        Assert.True(entry.IsComplete); // a saved attempt is finished, not interrupted
        Assert.Equal(1_234, entry.Duration);
        Assert.Null(entry.Overall);
        Assert.Equivalent(Outcome(solution: true), entry.Practice, strict: true);
        Assert.Equal(28, entry.Record.DurationMinutes);

        var loaded = store.Load(entry.Id);
        Assert.True(loaded.Entry.Practice?.SolutionShown);
        Assert.Equal(["Hint 1"], loaded.Entry.Practice!.HintsRevealed.Select(h => h.Text));
        Assert.Null(loaded.Report);
    }

    /// The decision recorded on `PracticedProblemIDs`: practice counts as practised.
    [Fact]
    public void PracticeCountsForThePractisedFilter()
    {
        using var temp = new TemporaryDirectory();
        var store = new SessionStore(temp.Url);
        store.SavePractice(Record(), Outcome(submit: false, hints: 0));
        Assert.Equal([Fixtures.Dossier().Id], store.PracticedProblemIDs());
    }

    [Fact]
    public void ARecordFromBeforePracticeReadsAsAnInterview()
    {
        var record = SessionJSON.Decode<SessionRecord>(Encoding.UTF8.GetBytes(OlderFilesTests.PreSamplingConfig));
        Assert.Equal(SessionKind.Interview, record.Kind);
    }

    [Fact]
    public void AnUnknownKindReadsAsAnInterviewInsteadOfLosingTheSettings()
    {
        var json = (JSONValue.Object)JSONValue.Parse(SettingsStore.Encode(new OpenGrindSettings()));
        var root = new Dictionary<string, JSONValue>(json.Value);
        var interview = new Dictionary<string, JSONValue>(((JSONValue.Object)root["interview"]).Value) { ["kind"] = "pairProgramming" };
        root["interview"] = new JSONValue.Object(interview);
        var settings = SettingsStore.Decode(SettingsTests.Bytes(new JSONValue.Object(root)));
        Assert.Equal(SessionKind.Interview, settings.Interview.Kind);
        var practice = new OpenGrindSettings();
        practice.Interview.Kind = SessionKind.Practice;
        Assert.Equal(SessionKind.Practice, SettingsStore.Decode(SettingsStore.Encode(practice)).Interview.Kind);
    }

    [Fact]
    public void TallyKeepsExamplesAndHiddenApart()
    {
        var tally = Outcome().LastSubmit!;
        Assert.True(tally.ExamplesPassed == 1 && tally.ExamplesTotal == 1);
        Assert.True(tally.HiddenPassed == 1 && tally.HiddenTotal == 2);
        Assert.True(tally.Passed == 2 && tally.Total == 3);
        Assert.False(tally.PassedEveryTest);
    }

    /// Before 31 Oct 2026 Run checked the examples and Submit ran everything; files from then have no `runEveryTest`. History's
    /// verdict is the last Submit, else an examples-only Run.
    [Fact]
    public void OlderAttemptsReadByTheirSubmit()
    {
        var older = Outcome(submit: true);
        older.RunEveryTest = null;
        Assert.True(older.FinalTally == older.LastSubmit && older.ExamplesOnlyTally is null);
        var runOnly = Outcome(submit: false);
        runOnly.RunEveryTest = null;
        Assert.True(runOnly.FinalTally is null && runOnly.ExamplesOnlyTally == runOnly.LastRun);
        var @new = Outcome(submit: false);
        Assert.True(@new.RunEveryTest);
        Assert.True(@new.FinalTally == @new.LastRun && @new.ExamplesOnlyTally is null);
        // An older file decodes without the flag.
        var json = (JSONValue.Object)JSONValue.Parse(SessionJSON.Encode(runOnly, SessionJson.Default.PracticeOutcome));
        var without = new Dictionary<string, JSONValue>(json.Value);
        without.Remove("runEveryTest");
        var decoded = SessionJSON.Decode<PracticeOutcome>(SettingsTests.Bytes(new JSONValue.Object(without)));
        Assert.True(decoded.RunEveryTest is null && decoded.ExamplesOnlyTally is not null);
    }

    [Fact]
    public void TargetComesFromTheSolvingPhasesOfThePlan()
    {
        var dossier = Fixtures.Dossier();
        dossier.TimePlan = TimePlan.Standard45; // approach 9 + coding 18 + testing 6
        Assert.Equal(33, PracticeTarget.Minutes(dossier));
        // A 90-minute plan is scaled to the 45-minute reference it should have been.
        dossier.TimePlan = new TimePlan(intro: 4, clarify: 8, approach: 18, coding: 36, testing: 12, followUps: 8, wrapUp: 4);
        Assert.Equal(33, PracticeTarget.Minutes(dossier));
        // Kept within 10…60.
        dossier.TimePlan = new TimePlan(intro: 20, clarify: 20, approach: 1, coding: 1, testing: 1, followUps: 1, wrapUp: 1);
        Assert.Equal(10, PracticeTarget.Minutes(dossier));
        // No plan: the difficulty.
        dossier.TimePlan = new TimePlan(intro: 0, clarify: 0, approach: 0, coding: 0, testing: 0, followUps: 0, wrapUp: 0);
        dossier.Difficulty = Difficulty.Hard;
        Assert.Equal(40, PracticeTarget.Minutes(dossier));
    }

    [Fact]
    public void APracticeFileNeedsOnlyWhatTheAttemptIs()
    {
        var outcome = Outcome(solution: true);
        outcome.ContinuedFrom = "2026-10-30-1200-x-abcdef";
        outcome.FinalLanguage = CodeLanguage.Java;
        outcome.LanguageSwitches = [new LanguageSwitch(60, CodeLanguage.Python, CodeLanguage.Java)];
        SavedFileKeysTests.Check(JSONValue.Parse(SessionJSON.Encode(outcome, SessionJson.Default.PracticeOutcome)),
        [
            "endedAt", "timeTaken", "targetMinutes", "finalCode",
            "hintsRevealed[0].level", "hintsRevealed[0].text", "hintsRevealed[0].at",
            "lastRun.status", "lastRun.examplesPassed", "lastRun.examplesTotal", "lastRun.hiddenPassed",
            "lastRun.hiddenTotal", "lastRun.at",
            "lastSubmit.status", "lastSubmit.examplesPassed", "lastSubmit.examplesTotal", "lastSubmit.hiddenPassed",
            "lastSubmit.hiddenTotal", "lastSubmit.at",
            "languageSwitches[0].at", "languageSwitches[0].from", "languageSwitches[0].to",
        ], data => SessionJSON.Decode<PracticeOutcome>(data));
    }
}
