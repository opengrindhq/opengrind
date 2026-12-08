using OpenGrind.Core;
using Candidate = OpenGrind.Session.AssessmentRunPick.Candidate;
using Past = OpenGrind.Session.AssessmentRunPick.Past;

namespace OpenGrind.Session.Tests;

/// Online assessment's pick.
public class AssessmentRunPickTests
{
    internal static readonly DateTimeOffset Now = DateTimeOffset.FromUnixTimeSeconds(1_800_000_000);
    internal static DateTimeOffset DaysAgo(double days) => Now.AddDays(-days);

    internal static List<Candidate> Candidates() =>
    [
        new("easy", Difficulty.Easy, QuestionStatus.None),
        new("medium-a", Difficulty.Medium, QuestionStatus.None),
        new("medium-b", Difficulty.Medium, QuestionStatus.Solved),
        new("hard", Difficulty.Hard, QuestionStatus.None),
    ];

    internal static HashSet<string> Ids(List<Candidate> pool) => pool.Select(c => c.Id).ToHashSet();

    [Fact]
    public void MediumOnly()
    {
        Assert.Equal(["medium-a", "medium-b"], Ids(AssessmentRunPick.Pool(Candidates(), [], Now)));
    }

    [Fact]
    public void LanguageAndFrameworkFilters()
    {
        var candidates = Candidates();
        candidates[1].Fits = false;
        Assert.Equal(["medium-b"], Ids(AssessmentRunPick.Pool(candidates, [], Now)));
        candidates[2].Fits = false;
        Assert.Empty(AssessmentRunPick.Pool(candidates, [], Now)); // only the filters empty a pool
    }

    [Fact]
    public void SkipsTheRecentAndTheEarlierRunsQuestions()
    {
        var candidates = Candidates();
        candidates.Add(new Candidate("medium-c", Difficulty.Medium, QuestionStatus.Attempted));
        List<Past> past =
        [
            new("medium-a", DaysAgo(3), false),
            new("medium-b", DaysAgo(200), true),
            new("medium-c", DaysAgo(31), false),
        ];
        Assert.Equal(["medium-c"], Ids(AssessmentRunPick.Pool(candidates, past, Now)));
    }

    [Fact]
    public void FallsBackInOrder()
    {
        // Every Medium question is recent: the 30-day rule goes, the earlier run's question stays out.
        List<Past> recent = [new("medium-a", DaysAgo(2), false), new("medium-b", DaysAgo(2), true)];
        Assert.Equal(["medium-a"], Ids(AssessmentRunPick.Pool(Candidates(), recent, Now)));
        // Every one was in an earlier run too: the whole pool.
        var used = recent.Select(p => p with { InRun = true }).ToList();
        Assert.Equal(["medium-a", "medium-b"], Ids(AssessmentRunPick.Pool(Candidates(), used, Now)));
        // One Medium app task, done last week: still picked.
        List<Candidate> one = [new("clinic", Difficulty.Medium, QuestionStatus.Attempted)];
        var generator = new RandomPickTests.Seeded(7);
        Assert.Equal("clinic", AssessmentRunPick.Choose(one, [new Past("clinic", DaysAgo(7), true)], Now, null, generator.Roll));
    }

    [Fact]
    public void AListsIdsLimitTheRightPart()
    {
        Assert.Equal(["medium-b"], Ids(AssessmentRunPick.Pool(Candidates(), [], Now, ["medium-b", "hard"])));
        Assert.Empty(AssessmentRunPick.Pool(Candidates(), [], Now, ["easy"]));
    }

    [Fact]
    public void SeededAndRepeatable()
    {
        var many = Enumerable.Range(0, 20).Select(i => new Candidate($"q{i}", Difficulty.Medium, i % 2 == 0 ? QuestionStatus.None : QuestionStatus.Solved)).ToList();
        List<string> Picks(ulong seed)
        {
            var generator = new RandomPickTests.Seeded(seed);
            return Enumerable.Range(0, 10).Select(_ => AssessmentRunPick.Choose(many, [], Now, null, generator.Roll)).OfType<string>().ToList();
        }
        Assert.Equal(Picks(11), Picks(11));
        Assert.Equal(10, Picks(11).Count);
    }
}
