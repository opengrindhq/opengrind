using OpenGrind.Core;
using OpenGrind.Session;

namespace OpenGrind.App.Tests;

/// What the Accepted card says: only facts the app keeps, the first solve told from a faster one, and a list's count in its words.
public class SolveMomentTests
{
    private static PracticeRunTally Run(int passed, int total, double at)
    {
        var cases = Enumerable.Range(0, total).Select(i => new CaseResult($"t{i}", i < passed, true, [], new JSONValue.Null(), new JSONValue.Null())).ToList();
        return new PracticeRunTally(new RunResult(passed == total ? RunResult.StatusType.Passed : RunResult.StatusType.Failed, CodeLanguage.Python, cases, wallTimeMs: 30), at);
    }

    private static PracticeOutcome Practice(double minutes, List<PracticeRunTally> runs, int hints = 0) => new(
        DateTimeOffset.UtcNow, timeTaken: minutes * 60, timerUsed: false, targetMinutes: 30, lastRun: runs.LastOrDefault(), lastSubmit: null, runs: runs.Count,
        submits: 0, finalCode: "", hintsRevealed: [.. Enumerable.Range(0, hints).Select(i => new PracticeHint(i + 1, "hint", 30))], solutionShown: false,
        solutionShownAt: null, continuedFrom: null) { RunLog = runs };

    private static SessionHistoryEntry Entry(string id, PracticeOutcome? practice, string question = "two-sum", SessionKind kind = SessionKind.Practice)
    {
        var record = new SessionRecord(
            Guid.NewGuid(), DateTimeOffset.UtcNow, new SessionProblem(question, question, Difficulty.Easy), isRandom: false, CodeLanguage.Python,
            durationMinutes: 30, Strictness.Standard, IOMode.Text, "Sam", candidateName: null, new OpenGrindSettings(), voiceUsed: null) { Kind = kind };
        return new SessionHistoryEntry(id, $"/tmp/{id}", record, null, practice);
    }

    [Fact]
    public void OrdinalsReadAsSpoken()
    {
        Assert.Equal(["1st", "2nd", "3rd", "4th", "11th", "12th", "13th", "21st", "22nd", "23rd", "101st", "111th"],
            new[] { 1, 2, 3, 4, 11, 12, 13, 21, 22, 23, 101, 111 }.Select(SolveMoment.Ordinal));
    }

    [Fact]
    public void AFirstSolveSaysSo()
    {
        var facts = SolveMoment.Facts(3, 14 * 60, 0, false, false, []);
        Assert.Equal("Solved on your 3rd run · 14 min", facts.Title);
        Assert.Equal(["No hints", "Without the solution", "First time solving this"], facts.Facts.Select(f => f.Text));
        Assert.True(facts.Facts[^1].Stands);
    }

    [Fact]
    public void AFasterRepeatSaysBothTimes()
    {
        var past = new List<PastSolve> { new(DateTimeOffset.FromUnixTimeSeconds(100), 20 * 60), new(DateTimeOffset.FromUnixTimeSeconds(200), 14 * 60) };
        var facts = SolveMoment.Facts(1, 6 * 60, 0, false, false, past);
        // The newest earlier solve is the one compared.
        Assert.Equal(new SolveFacts.Fact(SolveFacts.Mark.Faster, "Faster than your last solve (14 min → 6 min)"), facts.Facts[^1]);
    }

    [Fact]
    public void NoComparisonWhenItIsntTrueOrIsntKnown()
    {
        var slower = SolveMoment.Facts(1, 20 * 60, 0, false, false, [new(DateTimeOffset.UtcNow, 14 * 60)]);
        Assert.Equal(["No hints", "Without the solution"], slower.Facts.Select(f => f.Text));
        // 14 min → 14 min says nothing.
        Assert.Null(SolveMoment.Comparison(14 * 60 + 10, [new(DateTimeOffset.UtcNow, 14 * 60 + 20)], "First"));
        // A solve whose time isn't kept is not the first, and not compared.
        Assert.Null(SolveMoment.Comparison(60, [new(DateTimeOffset.UtcNow, null)], "First"));
    }

    [Fact]
    public void TheDeltaIsSignedAgainstTheLastSolveOnly()
    {
        var day = DateTimeOffset.FromUnixTimeSeconds(1_000_000);
        List<PastSolve> past = [new(day, 10 * 60), new(day.AddDays(1), 20 * 60)];
        Assert.Equal(-420.0, SolveMoment.Delta(13 * 60, past)); // quicker than the last solve, not the first
        Assert.Equal(180.0, SolveMoment.Delta(23 * 60, past));
        Assert.Null(SolveMoment.Delta(60, [])); // no earlier solve
        Assert.Null(SolveMoment.Delta(60, [.. past, new(day.AddDays(2), null)])); // the last solve's time isn't known
    }

    [Fact]
    public void TheHelpUsedIsSaid()
    {
        var facts = SolveMoment.Facts(2, 9 * 60, 1, true, true, [new(DateTimeOffset.UtcNow, null)]);
        Assert.Equal(["1 hint", "Solution opened", "With Sam's help"], facts.Facts.Select(f => f.Text));
        Assert.All(facts.Facts, f => Assert.Equal(SolveFacts.Mark.Helped, f.Mark));
        Assert.Equal("2 hints", SolveMoment.Facts(1, 60, 2, false, false, []).Facts[0].Text);
    }

    [Fact]
    public void PastSolvesAreThisQuestionsEarlierSolvesOnly()
    {
        var solved = Practice(30, [Run(1, 3, 300), Run(3, 3, 840)]);
        var history = new List<SessionHistoryEntry>
        {
            Entry("now", solved),
            Entry("old", solved),
            Entry("tried", Practice(10, [Run(1, 3, 300)])),
            Entry("help", null, kind: SessionKind.Help),
            Entry("other", solved, question: "lru-cache"),
        };
        // The first passing run's time, not the attempt's.
        Assert.Equal([840.0], SolveMoment.PastSolves(history, "two-sum", "now", null).Select(p => p.Seconds));
        // A hand mark is a solve with no time.
        var marked = SolveMoment.PastSolves([], "two-sum", null, new LocalProgress.Mark(QuestionStatus.Solved, DateTimeOffset.UtcNow));
        Assert.True(marked.Count == 1 && marked[0].Seconds is null);
        Assert.Empty(SolveMoment.PastSolves([], "two-sum", null, new LocalProgress.Mark(QuestionStatus.Attempted, DateTimeOffset.UtcNow)));
    }

    [Fact]
    public void AnAttemptWithoutItsRunsUsesItsTime()
    {
        var outcome = Practice(12, [Run(3, 3, 400)]);
        outcome.RunLog = null;
        Assert.Equal(720, SolveMoment.SolveSeconds(outcome));
    }

    [Fact]
    public void ABuildAttemptsTimeIsntCompared()
    {
        // A stage run passes only its stage's tests, so the log can't say when the last stage passed.
        var outcome = Practice(52, [Run(16, 16, 300), Run(40, 40, 3000)]);
        outcome.BuildFormat = BuildFormat.Implementation;
        Assert.Null(SolveMoment.SolveSeconds(outcome));
        Assert.Null(SolveMoment.Comparison(60, [new(DateTimeOffset.UtcNow, SolveMoment.SolveSeconds(outcome))], "First"));
    }

    [Fact]
    public void HelpCountsOnlyWhenItCameBeforeTheSolve()
    {
        Assert.True(SolveMoment.HelpedBefore(600, 120));
        // Help kept from before a resume.
        Assert.True(SolveMoment.HelpedBefore(600, 0));
        // Help joined after the solve.
        Assert.False(SolveMoment.HelpedBefore(600, 700));
        Assert.False(SolveMoment.HelpedBefore(600, null));
    }

    [Fact]
    public void TheCardPlaysOnceAndAStageLinePlaysPerStage()
    {
        Assert.True(SolveMoment.Animates(true, false, 0, 1));
        // Solved on run 1, failed on run 2, passed on run 3: the card shows again, still.
        Assert.False(SolveMoment.Animates(true, true, 1, 3));
        Assert.True(SolveMoment.Animates(false, false, 1, 2));
        Assert.False(SolveMoment.Animates(false, false, 2, 2));
        // The last Build stage's card plays after the stage lines did.
        Assert.True(SolveMoment.Animates(true, false, 2, 3));
    }

    [Fact]
    public void AListsCountIsInItsOwnWords()
    {
        var coding = new WorkTally { Kinds = [new KindTally(WorkKind.Coding) { Done = 12, Total = 75 }] };
        Assert.Equal(new SolveListProgress("Blind 75", 12, 75, "solved"), SolveMoment.ListProgress("Blind 75", coding));
        Assert.Equal("12 of 75 solved", SolveMoment.ListProgress("Blind 75", coding)?.Line);
        var mixed = new WorkTally { Kinds = [new KindTally(WorkKind.Coding) { Done = 12, Total = 75 }, new KindTally(WorkKind.Behavioural) { Done = 1, Total = 5 }] };
        // A story or a card is done, never solved.
        Assert.Equal("13 of 80 done", SolveMoment.ListProgress("Loop", mixed)?.Line);
        Assert.Null(SolveMoment.ListProgress("Empty", new WorkTally()));
    }

    [Fact]
    public void AProjectSaysItsTasksAndLeavesOutWhatItDoesntKeep()
    {
        var own = SolveMoment.ProjectFacts(3, 72 * 60, 9, false, []);
        Assert.Equal("All 3 tasks done in 1 h 12 min · 9 runs", own.Title);
        Assert.Equal(["No help asked", "First time through this project"], own.Facts.Select(f => f.Text));
        var withAI = SolveMoment.ProjectFacts(1, 600, 0, null, [new(DateTimeOffset.UtcNow, null)]);
        Assert.Equal("Task done in 10 min", withAI.Title);
        // With AI has its assistant by design, and the earlier time isn't known.
        Assert.Empty(withAI.Facts);
    }

    [Fact]
    public void TheTopicLineShowsAtMostTwo()
    {
        Assert.Equal("Hashing · Arrays", SolveMoment.TopicLine(["Hashing", "Arrays", "Sorting"]));
        Assert.Null(SolveMoment.TopicLine([]));
    }

    // Rooms without Run

    [Fact]
    public void ASetCountsEachCardOnceByItsLatestMark()
    {
        var count = CardSetCount.Of(["a", "b", "b", "c"], new Dictionary<string, CardMark> { ["a"] = CardMark.Knew, ["b"] = CardMark.Partly, ["z"] = CardMark.Knew });
        Assert.Equal(new CardSetCount(1, 3), count);
        Assert.True(count.Line == "1 of 3 known in this set" && !count.IsComplete);
        Assert.False(CardSetCount.Of([], new Dictionary<string, CardMark>()).IsComplete);
    }

    [Fact]
    public void APassTellsASecondLookFromKnowingItFirstTime()
    {
        var pass = new CardPass();
        pass.Note(CardMark.Not, "a");
        pass.Note(CardMark.Knew, "a");
        pass.Note(CardMark.Knew, "b");
        pass.Note(CardMark.Partly, "c");
        var marks = new Dictionary<string, CardMark> { ["a"] = CardMark.Knew, ["b"] = CardMark.Knew, ["c"] = CardMark.Partly, ["d"] = CardMark.Knew };
        // c isn't known yet; d wasn't marked in this pass.
        Assert.Equal(1, pass.SecondLooks(["a", "b", "c", "d"], marks));
        Assert.Equal(1, pass.FirstTime(["a", "b", "c", "d"]));
    }

    [Fact]
    public void ASetEndsOnItsCardOnlyWhenEveryCardIsKnown()
    {
        var pass = new CardPass();
        pass.Note(CardMark.Knew, "a");
        var partly = SolveMoment.CardSetEndOf(["a", "b"], new Dictionary<string, CardMark> { ["a"] = CardMark.Knew, ["b"] = CardMark.Not }, pass, "Networks", null);
        Assert.Equal(new CardSetEnd.Partly(new CardSetCount(1, 2)), partly);
        var done = SolveMoment.CardSetEndOf(["a", "b"], new Dictionary<string, CardMark> { ["a"] = CardMark.Knew, ["b"] = CardMark.Knew }, pass, "Networks", "Databases");
        var card = Assert.IsType<CardSetEnd.Done>(done).Card;
        Assert.True(card.Name == "Networks" && card.Count == new CardSetCount(2, 2) && card.SecondLooks == 0 && card.FirstTime == 1 && card.Next == "Databases");
        // A count of 0 isn't said.
        Assert.Equal(["1 knew it first time"], card.Facts);
    }

    [Fact]
    public void AStorysPartsAreCountedInWordsAndNamedAsOnTheForm()
    {
        Assert.Equal(4, SolveMoment.Words("  One two\nthree\tfour  "));
        Assert.Equal(0, SolveMoment.Words(" \n "));
        var written = SolveMoment.StoryWrittenOf("q", "", "a b", "", "c", 4, 2);
        Assert.Equal(["What was happening", "What came of it"], written.Parts.Select(p => p.Name));
        Assert.Equal("Your story is saved for this question.", written.Saved);
        Assert.True(written.StoriesLine == "4 stories written" && written.UsesLine == "Used on 2 questions");
    }

    [Fact]
    public void AStorysPlaceIsInTheListItCameFrom()
    {
        var deck = new QuestionDeck(["a", "b", "c"], "b", "Behavioural core");
        Assert.Equal(new StoryPlace(2, 3, "Behavioural core", "c"), SolveMoment.StoryPlaceOf(deck, "b"));
        // The list's last question has no Next prompt.
        Assert.Null(SolveMoment.StoryPlaceOf(deck, "c")?.Next);
        Assert.Equal("Question 2 of 3 in Behavioural core", SolveMoment.StoryPlaceOf(deck, "b")?.Line);
        // Opened on its own, there is no list.
        Assert.Null(SolveMoment.StoryPlaceOf(new QuestionDeck([], "a"), "a"));
    }

    [Fact]
    public void AFinishedDesignPracticeSaysItsTimeAndTheSolution()
    {
        var clean = SolveMoment.DesignFacts(new DesignFinish(24 * 60 + 10, false));
        Assert.Equal("24 min on the board", clean.Title);
        Assert.Equal([new SolveFacts.Fact(SolveFacts.Mark.Clean, "Without the solution")], clean.Facts);
        Assert.Equal([new SolveFacts.Fact(SolveFacts.Mark.Helped, "Solution opened")], SolveMoment.DesignFacts(new DesignFinish(40, true)).Facts);
    }
}
