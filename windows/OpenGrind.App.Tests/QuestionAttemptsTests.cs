using OpenGrind.Core;
using OpenGrind.Session;

namespace OpenGrind.App.Tests;

/// What a question's page reads from History: only its own rows, newest first, and what each row says under its date.
public class QuestionAttemptsTests
{
    private static SessionHistoryEntry Entry(string id, string question, SessionKind kind, PracticeOutcome? practice = null)
    {
        var record = new SessionRecord(
            Guid.NewGuid(), DateTimeOffset.UtcNow, new SessionProblem(question, question, Difficulty.Easy), isRandom: false, CodeLanguage.Python,
            durationMinutes: 30, Strictness.Standard, IOMode.Text, "Sam", candidateName: null, new OpenGrindSettings(), voiceUsed: null) { Kind = kind };
        return new SessionHistoryEntry(id, $"/tmp/{id}", record, null, practice);
    }

    private static PracticeOutcome Practice(double minutes, int hints, bool solutionShown) => new(
        DateTimeOffset.UtcNow, timeTaken: minutes * 60, timerUsed: true, targetMinutes: 30, lastRun: null, lastSubmit: null, runs: 0, submits: 0,
        finalCode: "", hintsRevealed: [.. Enumerable.Range(0, hints).Select(i => new PracticeHint(i + 1, "hint", 30))], solutionShown: solutionShown,
        solutionShownAt: null, continuedFrom: null);

    [Fact]
    public void OnlyTheQuestionsOwnRowsInHistorysOrder()
    {
        var history = new List<SessionHistoryEntry>
        {
            Entry("c", "two-sum", SessionKind.Interview),
            Entry("b", "two-sum", SessionKind.Help),
            Entry("x", "valid-anagram", SessionKind.Practice),
            Entry("a", "two-sum", SessionKind.Learn),
        };
        // A help session has no row of its own.
        Assert.Equal(["c", "a"], QuestionAttempts.Rows(history, "two-sum").Select(e => e.Id));
        Assert.Empty(QuestionAttempts.Rows(history, "lru-cache"));
    }

    [Fact]
    public void APracticeSaysItsTimeItsHelpAndItsLanguage()
    {
        Assert.Equal("12 of 30 min · Python 3", QuestionAttempts.Details(Entry("a", "two-sum", SessionKind.Practice, Practice(12, 0, false))));
        Assert.Equal("20 of 30 min · 2 hints · solution shown · Python 3", QuestionAttempts.Details(Entry("b", "two-sum", SessionKind.Practice, Practice(20, 2, true))));
        Assert.Equal("5 of 30 min · 1 hint · Python 3", QuestionAttempts.Details(Entry("c", "two-sum", SessionKind.Practice, Practice(5, 1, false))));
    }

    [Fact]
    public void ASessionThatNeverFinishedSaysOnlyItsLanguage()
    {
        Assert.Equal("Python 3", QuestionAttempts.Details(Entry("a", "two-sum", SessionKind.Interview)));
    }
}
