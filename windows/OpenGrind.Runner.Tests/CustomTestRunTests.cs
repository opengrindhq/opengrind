using OpenGrind.Core;
using OpenGrind.Runner;

namespace OpenGrind.Runner.Tests;

/// A custom test through the real runner: the person's Python and the reference's on the same input, judged by the question's
/// own comparison.
public class CustomTestRunTests
{
    private static JSONValue L(params JSONValue[] items) => new List<JSONValue>(items);

    private static ProblemDossier Dossier()
    {
        var dossier = Fixtures.MakeDossier("items", Fixtures.Function("items", [("nums", "list<int>")], returns: "list<int>"), compare: new CompareMode.UnorderedList());
        dossier.SolutionLadder = [new SolutionStep("sort", "Sort", "", "O(n log n)", "O(n)", optimal: true, keyInsight: "",
            referencePython: "def items(nums):\n    return sorted(nums)\n")];
        return dossier;
    }

    [Fact]
    public async Task ACustomTestIsJudgedAgainstTheReferenceWithTheQuestionsComparison()
    {
        await Fixtures.RequireInstalled(CodeLanguage.Python);
        var results = await CustomTestRun.Run("def items(nums):\n    return nums[::-1]\n", CodeLanguage.Python, Dossier(),
            [("custom-1", [L(3, 1, 2)]), ("custom-2", [L()])], Fixtures.SharedRunner, new ReferenceAnswers());
        Assert.Equal([L(1, 2, 3), L()], results.Select(r => r.Result.Expected)); // the reference's answers
        Assert.Equal([true, true], results.Select(r => r.Result.Passed)); // order aside, as the question compares
    }

    [Fact]
    public async Task AReferenceThatFailsGivesNoExpectedAnswer()
    {
        await Fixtures.RequireInstalled(CodeLanguage.Python);
        var dossier = Dossier();
        dossier.SolutionLadder[0].ReferencePython = "def items(nums):\n    return [nums[0]]\n";
        var results = await CustomTestRun.Run("def items(nums):\n    return nums\n", CodeLanguage.Python, dossier, [("custom-1", [L()])],
            Fixtures.SharedRunner, new ReferenceAnswers());
        Assert.True(results[0].NoExpected?.StartsWith("the reference solution failed on this input", StringComparison.Ordinal) == true, results[0].NoExpected);
        Assert.Equal(L(), results[0].Result.Actual);
    }
}
