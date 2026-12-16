// theStoreRoundTrips is skipped: it needs the progress.json store, which isn't ported. The tests after the Swift ones (status words, copy,
// comparison) have no Swift twin: they test what C# needs where Swift's structs copy and compare themselves.
using OpenGrind.Core;
using OpenGrind.Dossier;

namespace OpenGrind.Session.Tests;

public class LocalProgressTests
{
    private static readonly DateTimeOffset Start = DateTimeOffset.FromUnixTimeSeconds(1_800_000_000);

    private static SessionRecord Record(SessionKind kind, DateTimeOffset date)
    {
        var record = new SessionRecord(
            Guid.NewGuid(), date, new SessionProblem("coin-change", "Coin Change", Difficulty.Medium), false, CodeLanguage.Python, 45,
            Strictness.Standard, IOMode.Text, "Sam", null, new OpenGrindSettings(), null);
        record.Kind = kind;
        return record;
    }

    private static RunResult Run(int passed, int total) =>
        new(passed == total ? RunResult.StatusType.Passed : RunResult.StatusType.Failed, CodeLanguage.Python,
            Enumerable.Range(0, total).Select(i => new CaseResult($"t{i}", i < passed, i == 0, [], 1, i < passed ? 1 : 2)).ToList(), wallTimeMs: 10);

    /// A finished practice attempt; `lastRun` null when nothing was run.
    internal static SessionHistoryEntry Practice(DateTimeOffset date, int? passed = null, int total = 3, int hints = 0, bool solutionShown = false)
    {
        var tally = passed is { } p ? new PracticeRunTally(Run(p, total), 60) : null;
        var outcome = new PracticeOutcome(
            date.AddSeconds(600), 600, true, 25, tally, null, tally is null ? 0 : 1, 0, "def coin_change(coins, amount): ...",
            Enumerable.Range(0, hints).Select(i => new PracticeHint(i + 1, "hint", 30)).ToList(), solutionShown, solutionShown ? 300 : null, null);
        return new SessionHistoryEntry(Guid.NewGuid().ToString().ToUpperInvariant(), Path.GetTempPath(), Record(SessionKind.Practice, date), practice: outcome);
    }

    /// An interview or a Learn session; `complete` false when it never finished saving. `lastPhase` `WrapUp` is a lesson that reached its end.
    internal static SessionHistoryEntry Session(
        SessionKind kind, DateTimeOffset date, int? passed = null, int total = 3, bool complete = true, Phase lastPhase = Phase.Coding)
    {
        var outcome = complete
            ? new SessionOutcome(date.AddSeconds(1800), EndReason.Completed, 1800, lastPhase, null, null,
                passed is { } p ? new TestTally(Run(p, total)) : null, CostSummary.Empty, LatencySummary.Empty)
            : null;
        return new SessionHistoryEntry(Guid.NewGuid().ToString().ToUpperInvariant(), Path.GetTempPath(), Record(kind, date), outcome: outcome);
    }

    private static QuestionStatus Status(List<SessionHistoryEntry> history, LocalProgress.Mark? mark = null) => QuestionStatus.From(history, mark);

    // MARK: - Status from History

    [Fact]
    public void NothingYetIsNotStarted()
    {
        Assert.Equal(QuestionStatus.None, Status([]));
        Assert.Equal(QuestionStatus.None, Status([Session(SessionKind.Interview, Start, passed: 3, complete: false)])); // an unfinished session doesn't count
    }

    [Fact]
    public void APracticeRunPassingEveryTestIsSolved()
    {
        Assert.Equal(QuestionStatus.Solved, Status([Practice(Start, passed: 3)]));
        Assert.Equal(QuestionStatus.Attempted, Status([Practice(Start, passed: 2)]));
        Assert.Equal(QuestionStatus.Attempted, Status([Practice(Start)])); // finished without a run
        Assert.Equal(QuestionStatus.Attempted, Status([Practice(Start, passed: 0, total: 0)])); // a run with no tests proves nothing
    }

    [Fact]
    public void OneSessionCountsAsTheWholeRuleSays()
    {
        List<SessionHistoryEntry> entries =
        [
            Practice(Start, passed: 3), Practice(Start, passed: 3, hints: 1), Practice(Start, passed: 1),
            Session(SessionKind.Interview, Start, passed: 3), Session(SessionKind.Interview, Start, passed: 2),
            Session(SessionKind.Interview, Start), Session(SessionKind.Learn, Start),
            Session(SessionKind.Learn, Start, lastPhase: Phase.WrapUp),
        ];
        foreach (var entry in entries) Assert.Equal(Status([entry]), QuestionStatus.Of(entry));
        Assert.Equal(QuestionStatus.SolvedWithHelp, QuestionStatus.Of(SessionKind.Learn, null, Phase.WrapUp));
        Assert.Equal(QuestionStatus.Attempted, QuestionStatus.Of(SessionKind.Learn, null, Phase.Approach));
        Assert.Equal(QuestionStatus.Attempted, QuestionStatus.Of(SessionKind.Interview, null, Phase.WrapUp));
    }

    /// A help session's runs are not an attempt: help ending on a pass beside a failing finish leaves the question attempted.
    [Fact]
    public void AHelpSessionsRunsNeverCount()
    {
        List<SessionHistoryEntry> history = [Session(SessionKind.Help, Start, passed: 3), Practice(Start.AddSeconds(60), passed: 1)];
        Assert.Equal(QuestionStatus.Attempted, Status(history));
        Assert.Equal(QuestionStatus.None, Status([Session(SessionKind.Help, Start, passed: 3)])); // help alone, with no practice, marks nothing
    }

    [Fact]
    public void AHintOrTheSolutionMakesItSolvedWithHelp()
    {
        Assert.Equal(QuestionStatus.SolvedWithHelp, Status([Practice(Start, passed: 3, hints: 1)]));
        Assert.Equal(QuestionStatus.SolvedWithHelp, Status([Practice(Start, passed: 3, solutionShown: true)]));
        Assert.Equal(QuestionStatus.Attempted, Status([Practice(Start, passed: 2, hints: 2)]));
        Assert.True(QuestionStatus.SolvedWithHelp.IsSolved && QuestionStatus.Solved.IsSolved);
        Assert.False(QuestionStatus.Attempted.IsSolved || QuestionStatus.None.IsSolved);
    }

    [Fact]
    public void AnOlderAttemptWhoseRunCheckedOnlyTheExamplesIsNotSolved()
    {
        // Before Run and Submit merged (31 Oct 2026), Run checked the examples only; Submit ran
        // every test. Passing the examples is an attempt; a passing Submit is a solve.
        SessionHistoryEntry ExamplesOnly(PracticeRunTally? submit = null)
        {
            var entry = Practice(Start, passed: 1, total: 1);
            entry.Practice!.RunEveryTest = null;
            entry.Practice.LastSubmit = submit;
            return entry;
        }
        Assert.Equal(QuestionStatus.Attempted, Status([ExamplesOnly()]));
        Assert.Equal(QuestionStatus.Solved, Status([ExamplesOnly(new PracticeRunTally(Run(3, 3), 500))]));
        Assert.Equal(QuestionStatus.Attempted, Status([ExamplesOnly(new PracticeRunTally(Run(2, 3), 500))]));
    }

    [Fact]
    public void AnInterviewWhoseLastRunPassedIsSolved()
    {
        Assert.Equal(QuestionStatus.Solved, Status([Session(SessionKind.Interview, Start, passed: 3)]));
        Assert.Equal(QuestionStatus.Attempted, Status([Session(SessionKind.Interview, Start, passed: 1)]));
        Assert.Equal(QuestionStatus.Attempted, Status([Session(SessionKind.Interview, Start)])); // no run
    }

    [Fact]
    public void ALessonLeftEarlyIsTried()
    {
        Assert.Equal(QuestionStatus.Attempted, Status([Session(SessionKind.Learn, Start, lastPhase: Phase.Intro)]));
        Assert.Equal(QuestionStatus.Attempted, Status([Session(SessionKind.Learn, Start, lastPhase: Phase.Approach)]));
        Assert.Equal(QuestionStatus.Attempted, Status([Session(SessionKind.Learn, Start, passed: 2)])); // their code failed a test
        Assert.Equal(QuestionStatus.None, Status([Session(SessionKind.Learn, Start, complete: false)]));
    }

    [Fact]
    public void ALessonThatReachedItsEndIsSolvedWithHelp() =>
        Assert.Equal(QuestionStatus.SolvedWithHelp, Status([Session(SessionKind.Learn, Start, lastPhase: Phase.WrapUp)]));

    [Fact]
    public void ALessonWhoseOwnCodePassedIsSolvedWithHelp()
    {
        Assert.Equal(QuestionStatus.SolvedWithHelp, Status([Session(SessionKind.Learn, Start, passed: 3, lastPhase: Phase.Coding)]));
        Assert.Equal(QuestionStatus.Attempted, Status([Session(SessionKind.Learn, Start, passed: 0, total: 0)])); // a run with no tests proves nothing
    }

    [Fact]
    public void TheBestSessionCounts()
    {
        List<SessionHistoryEntry> history =
        [
            Session(SessionKind.Interview, Start.AddSeconds(300), passed: 1),
            Practice(Start.AddSeconds(200), passed: 3),
            Session(SessionKind.Learn, Start.AddSeconds(100), lastPhase: Phase.WrapUp),
        ];
        Assert.Equal(QuestionStatus.Solved, Status(history)); // a later failed attempt doesn't undo a solve
        Assert.Equal(QuestionStatus.SolvedWithHelp, Status([history[0], history[2]]));
    }

    [Fact]
    public void ANewerManualMarkWinsAnOlderOneDoesnt()
    {
        List<SessionHistoryEntry> history = [Practice(Start, passed: 3)];
        var newer = new LocalProgress.Mark(QuestionStatus.Attempted, Start.AddSeconds(60));
        var older = new LocalProgress.Mark(QuestionStatus.Attempted, Start.AddSeconds(-60));
        Assert.Equal(QuestionStatus.Attempted, Status(history, newer)); // marked by hand after the session
        Assert.Equal(QuestionStatus.Solved, Status(history, older)); // the session after the mark wins
        Assert.Equal(QuestionStatus.Attempted, Status([], older)); // with no sessions, the mark is all there is
        Assert.Equal(QuestionStatus.Solved, Status([], new LocalProgress.Mark(QuestionStatus.Solved, Start)));
        // An unfinished session doesn't make a mark stale.
        List<SessionHistoryEntry> unfinished = [Session(SessionKind.Interview, Start.AddSeconds(120), complete: false)];
        Assert.Equal(QuestionStatus.Attempted, Status(unfinished, newer));
    }

    /// A lesson came back as Solved with help over the person's own mark after a failed practice: a session that does no
    /// better than the mark leaves it, and a session before the mark never counts against it.
    [Fact]
    public void AMarkStandsUntilALaterSessionDoesBetter()
    {
        var lesson = Session(SessionKind.Learn, Start, lastPhase: Phase.WrapUp);
        var mark = new LocalProgress.Mark(QuestionStatus.Attempted, Start.AddSeconds(60));
        var failed = Practice(Start.AddSeconds(120), passed: 1);
        Assert.Equal(QuestionStatus.Attempted, Status([lesson, failed], mark)); // a session after the mark that does no better keeps it
        var helped = Practice(Start.AddSeconds(120), passed: 3, hints: 1);
        Assert.Equal(QuestionStatus.SolvedWithHelp, Status([lesson, helped], new LocalProgress.Mark(QuestionStatus.SolvedWithHelp, Start.AddSeconds(60))));
        // a later session that does worse doesn't take a Solved mark down
        Assert.Equal(QuestionStatus.Solved, Status([lesson, helped], new LocalProgress.Mark(QuestionStatus.Solved, Start.AddSeconds(60))));
    }

    [Fact]
    public void ALaterSessionThatDoesBetterThanTheMarkWins()
    {
        var mark = new LocalProgress.Mark(QuestionStatus.Attempted, Start);
        Assert.Equal(QuestionStatus.Solved, Status([Practice(Start.AddSeconds(60), passed: 3)], mark));
        Assert.Equal(QuestionStatus.SolvedWithHelp, Status([Session(SessionKind.Learn, Start.AddSeconds(60), lastPhase: Phase.WrapUp)], mark));
    }

    // MARK: - The file

    [Fact]
    public void TheStoreRoundTrips() =>
        // progress.json's reader (`LocalProgressStore`, read once by the first-launch import) and the JSON forms of every part of it
        // aren't ported: a Windows install never had a progress.json.
        Assert.Skip("LocalProgressStore, the progress.json reader, isn't ported: no Windows install ever wrote progress.json");

    [Fact]
    public void AFreshStartPinsNothing()
    {
        var fresh = new LocalProgress();
        Assert.Empty(fresh.PinnedLists);
        // `fresh.draft == nil` is left out: Windows's LocalProgress doesn't keep the draft yet.
        Assert.True(fresh.Marks.Count == 0 && fresh.MyLists.Count == 0);
        var picked = new ShareDraft { Role = "Software Engineer", Level = "SDE II", Family = "software", Band = "mid" };
        picked.LeaveLadder();
        Assert.True(picked.Role.Length == 0 && picked.Level.Length == 0 && picked.Family is null && picked.Band is null,
            "one company's ladder doesn't reach another's post");
        var typed = new ShareDraft { Role = "Data Engineer" };
        typed.LeaveLadder();
        Assert.Equal("Data Engineer", typed.Role); // what you typed stays
        Assert.True(new ShareDraft().IsEmpty);
        var draft = new ShareDraft();
        draft.Rounds[0].Notes = "two coding rounds";
        Assert.False(draft.IsEmpty);
    }

    [Fact]
    public void TheStatusWordsAndRanksAreFixed()
    {
        Assert.Equal(["Not started", "Tried", "Solved with help", "Solved"], Enum.GetValues<QuestionStatus>().Select(s => s.Title).ToArray());
        Assert.Equal([0, 1, 2, 3], Enum.GetValues<QuestionStatus>().Select(s => (int)s).ToArray());
        Assert.Equal(["none", "attempted", "solvedWithHelp", "solved"], Enum.GetValues<QuestionStatus>().Select(s => s.RawValue).ToArray());
    }

    private static CatalogLists.List SampleList() =>
        new("mine-a", "Warm-ups", CatalogLists.Kind.Mine, "Easy first",
            [new CatalogLists.Group("Arrays", [new CatalogLists.Item("two-sum")], [new CatalogLists.Group("Hash maps", [new CatalogLists.Item("group-anagrams")])])]);

    [Fact]
    public void ACopyOfAListSharesNothingWithTheOriginal()
    {
        var list = SampleList();
        var copy = CatalogListsCopy.Clone(list);
        Assert.True(CatalogListsCopy.Same(list, copy));

        copy.Groups![0].Items![0].Id = "other";
        copy.Groups![0].Groups![0].Name = "Maps";
        copy.Name = "Renamed";

        Assert.Equal("two-sum", list.Groups![0].Items![0].Id);
        Assert.Equal("Hash maps", list.Groups![0].Groups![0].Name);
        Assert.Equal("Warm-ups", list.Name);
        Assert.False(CatalogListsCopy.Same(list, copy));
    }

    [Fact]
    public void ListsAreComparedByWhatTheyHold()
    {
        Assert.True(CatalogListsCopy.Same(SampleList(), SampleList()), "two separate lists with the same content are the same");

        void Differs(Action<CatalogLists.List> change)
        {
            var other = SampleList();
            change(other);
            Assert.False(CatalogListsCopy.Same(SampleList(), other));
        }
        Differs(l => l.Description = "");
        Differs(l => l.Groups![0].Items![0].TierValue = CatalogLists.Tier.Stretch);
        Differs(l => l.Items = []);
        Differs(l => l.Groups![0].Groups = null);
    }

    [Fact]
    public void TimeMovesOn()
    {
        var before = DateTimeOffset.UtcNow.AddSeconds(-1);
        Assert.True(before < DateTimeOffset.UtcNow);
    }
}
