using OpenGrind.Core;

namespace OpenGrind.Session.Tests;

/// Random pick.
public class RandomPickTests
{
    /// The same rolls every run.
    internal sealed class Seeded(ulong state)
    {
        private ulong state = state;

        public ulong Next()
        {
            unchecked { state = state * 6364136223846793005UL + 1442695040888963407UL; }
            return state;
        }

        /// A roll in `0..<total`, as `Int.random(in:using:)` makes one: the high word of the 128-bit product.
        public int Roll(int total) => (int)(((UInt128)Next() * (ulong)total) >> 64);
    }

    internal static readonly List<(string Id, QuestionStatus Status)> Candidates =
    [
        ("new", QuestionStatus.None), ("tried", QuestionStatus.Attempted), ("helped", QuestionStatus.SolvedWithHelp), ("done", QuestionStatus.Solved),
    ];

    internal static Dictionary<string, int> Counts(SessionKind kind, string? last = null, int rolls = 6000)
    {
        var generator = new Seeded(42);
        var counts = new Dictionary<string, int>();
        for (var i = 0; i < rolls; i++)
        {
            if (RandomPick.Choose(Candidates, kind, last, generator.Roll) is { } id) counts[id] = counts.GetValueOrDefault(id) + 1;
        }
        return counts;
    }

    [Fact]
    public void LearnLeansToQuestionsNotStarted()
    {
        var counts = Counts(SessionKind.Learn);
        Assert.True(counts.GetValueOrDefault("new") > counts.GetValueOrDefault("tried"));
        Assert.True(counts.GetValueOrDefault("tried") > counts.GetValueOrDefault("done"));
        Assert.True(counts.GetValueOrDefault("done") > 0, "a solved question can still come up");
    }

    [Fact]
    public void PracticeLeansToUnsolvedAttempts()
    {
        var counts = Counts(SessionKind.Practice);
        Assert.True(counts.GetValueOrDefault("tried") > counts.GetValueOrDefault("helped"));
        Assert.True(counts.GetValueOrDefault("helped") > counts.GetValueOrDefault("new"));
        Assert.True(counts.GetValueOrDefault("new") > counts.GetValueOrDefault("done"));
    }

    [Fact]
    public void InterviewLeansToUnsolved()
    {
        var counts = Counts(SessionKind.Interview);
        Assert.True(counts.GetValueOrDefault("new") > counts.GetValueOrDefault("helped"));
        Assert.True(counts.GetValueOrDefault("helped") > counts.GetValueOrDefault("done"));
    }

    [Fact]
    public void SkipsTheLastQuestionWhileThereIsAnother()
    {
        Assert.False(Counts(SessionKind.Practice, last: "tried").ContainsKey("tried"));
        var generator = new Seeded(1);
        Assert.Equal("only", RandomPick.Choose([("only", QuestionStatus.Solved)], SessionKind.Learn, "only", generator.Roll));
    }

    [Fact]
    public void NothingToPickFromIsNil()
    {
        Assert.Null(RandomPick.Choose([], SessionKind.Interview, null));
    }
}
