namespace OpenGrind.App.Tests;

/// A DSA or SQL solution read a step at a time.
public class ApproachStepsTests
{
    /// Two Sum as the catalog publishes it: two approaches, the second the best and in four languages, three ideas that fail.
    private static ApproachSolution TwoSum() => new(
        [
            new ShownApproach("every-pair", "Check every pair", "Try each pair.", "O(n^2)", "O(1)", false, null,
                new() { ["python"] = "pass" }, ["Pairing a position with itself."]),
            new ShownApproach("one-pass-lookup", "One pass with a lookup table", "Walk once.", "O(n)", "O(n)", true, "One lookup per value.",
                new() { ["python"] = "pass", ["cpp"] = "", ["java"] = "", ["javascript"] = "" }, ["Recording the value before looking up its partner."]),
        ],
        "## Check every pair\n\nEvery pair.\n\n## One pass with a lookup table\n\nOne pass.",
        [new ApproachSolution.WrongIdea("Sort the values.", "The positions move.")]);

    [Fact]
    public void TwoSumReadsAsTheQuestionTheHintsEachApproachTheCodeAndTheMistakes()
    {
        var steps = ApproachSteps.Steps(TwoSum(), 3);
        Assert.Equal(["The question", "Hints", "Check every pair", "One pass with a lookup table", "The code", "Mistakes to avoid"], steps.Select(s => s.Title));
        Assert.Equal([0, 1, 2, 3, 4, 5], steps.Select(s => s.Number));
        Assert.Equal([null, "3 hints", "O(n²) time", "O(n) time · best", "4 languages", null], steps.Select(s => s.Detail));
    }

    [Fact]
    public void TheCardKeepsTheApproachesNamesBack()
    {
        var steps = ApproachSteps.Steps(TwoSum(), 3);
        Assert.Equal(["The question", "Hints", "First approach", "Better approach", "The code", "Mistakes to avoid"], steps.Select(s => s.CardTitle));
        Assert.Equal("Approach 2", ApproachSteps.CardName(1, 2, 3));
        Assert.Equal("The approach", ApproachSteps.CardName(0, 0, 1));
    }

    [Fact]
    public void NoHintsNoQuestionNoMistakesLeaveTheirStepsOut()
    {
        var solution = TwoSum();
        solution.WrongIdeas = [];
        solution.Approaches = [.. solution.Approaches.Select(a => a with { Optimal = false, CommonBugs = [] })];
        var steps = ApproachSteps.Steps(solution, 0, hasQuestion: false);
        Assert.Equal(["Check every pair", "One pass with a lookup table", "The code"], steps.Select(s => s.Title));
        Assert.Equal(1, steps[0].Number);
        Assert.Equal(1, ApproachSteps.Best(solution));
        Assert.Equal("O(n) time · best", steps[1].Detail);
    }
}
