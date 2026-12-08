using System.Diagnostics;
using OpenGrind.Core;
using OpenGrind.Runner;

namespace OpenGrind.Runner.Tests;

/// Compare modes, end to end.
public class CompareModeTests
{
    public static TheoryData<CodeLanguage> Languages => new(CodeLanguage.Programming);

    private static JSONValue L(params JSONValue[] items) => new List<JSONValue>(items);

    /// Returns the input's elements in reverse order.
    private const string ReversedPython = "def items(nums):\n    return nums[::-1]\n";
    private static readonly Signature ItemsSignature = Fixtures.Function("items", [("nums", "list<int>")], returns: "list<int>");

    [Fact]
    public async Task ExactModeCaresAboutOrder()
    {
        await Fixtures.RequireInstalled(CodeLanguage.Python);
        var result = await Fixtures.SharedRunner.Run(ReversedPython, CodeLanguage.Python, Fixtures.MakeDossier("items", ItemsSignature),
            [Fixtures.Test("t", [L(1, 2, 3)], L(1, 2, 3))]);
        Assert.True(result.Status == RunResult.StatusType.Failed, result.DebugText);
    }

    [Fact]
    public async Task UnorderedListIgnoresTopLevelOrder()
    {
        await Fixtures.RequireInstalled(CodeLanguage.Python);
        var dossier = Fixtures.MakeDossier("items", ItemsSignature, compare: new CompareMode.UnorderedList());
        var result = await Fixtures.SharedRunner.Run(ReversedPython, CodeLanguage.Python, dossier,
            [Fixtures.Test("same", [L(1, 2, 2, 3)], L(2, 3, 1, 2)), Fixtures.Test("different", [L(1, 2)], L(1, 1))]);
        Assert.True(result.Cases.Select(c => c.Passed).SequenceEqual([true, false]), result.DebugText);
        Assert.Equal(RunResult.StatusType.Failed, result.Status);
    }

    [Fact]
    public async Task UnorderedNestedIgnoresBothLevels()
    {
        await Fixtures.RequireInstalled(CodeLanguage.Python);
        var code = """
            def group_anagrams(words):
                groups = {}
                for w in words:
                    groups.setdefault("".join(sorted(w)), []).append(w)
                return list(groups.values())
            """;
        var dossier = Fixtures.MakeDossier("anagrams", Fixtures.Function("group_anagrams", [("words", "list<string>")], returns: "list<list<string>>"),
            compare: new CompareMode.UnorderedNested());
        var words = L("eat", "tea", "tan", "ate", "nat", "bat");
        var result = await Fixtures.SharedRunner.Run(code, CodeLanguage.Python, dossier,
        [
            Fixtures.Test("anagrams", [words], L(L("bat"), L("nat", "tan"), L("ate", "eat", "tea"))),
            Fixtures.Test("wrong", [words], L(L("bat", "tan"), L("nat"), L("ate", "eat", "tea"))),
        ]);
        Assert.True(result.Cases.Select(c => c.Passed).SequenceEqual([true, false]), result.DebugText);
    }

    [Fact]
    public async Task FloatModeUsesTheTolerance()
    {
        await Fixtures.RequireInstalled(CodeLanguage.Python);
        var code = "def third(x):\n    return round(x / 3, 4)\n";
        var signature = Fixtures.Function("third", [("x", "double")], returns: "double");
        var loose = await Fixtures.SharedRunner.Run(code, CodeLanguage.Python, Fixtures.MakeDossier("third", signature, compare: new CompareMode.Float(1e-3)),
            [Fixtures.Test("t", [1], 0.3333333333)]);
        Assert.True(loose.Status == RunResult.StatusType.Passed, loose.DebugText);
        var strict = await Fixtures.SharedRunner.Run(code, CodeLanguage.Python, Fixtures.MakeDossier("third", signature, compare: new CompareMode.Float(1e-6)),
            [Fixtures.Test("t", [1], 0.3333333333)]);
        Assert.True(strict.Status == RunResult.StatusType.Failed, strict.DebugText);
    }

    /// Any valid pair of indices is accepted; the checker sees plain JSON values.
    private const string PairChecker = """
        def check(args, expected, actual):
            nums, target = args
            if not isinstance(actual, list) or len(actual) != 2 or actual[0] == actual[1]:
                return False
            return nums[actual[0]] + nums[actual[1]] == target
        """;

    [Theory, MemberData(nameof(Languages))]
    public async Task CustomCheckerDecides(CodeLanguage language)
    {
        await Fixtures.RequireInstalled(language);
        await Fixtures.RequireInstalled(CodeLanguage.Python);
        // Returns [j, i] instead of [i, j]; exact comparison would fail every test.
        var code = TwoSumCode.Correct(language)
            .Replace("[seen[target - x], i]", "[i, seen[target - x]]")
            .Replace("{it->second, i}", "{i, it->second}")
            .Replace("new int[] {j, i}", "new int[] {i, j}")
            .Replace("[seen.get(target - nums[i]), i]", "[i, seen.get(target - nums[i])]");
        var dossier = Fixtures.MakeDossier("two-sum", Fixtures.TwoSum.Signature, compare: new CompareMode.Custom(PairChecker));
        var result = await Fixtures.SharedRunner.Run(code, language, dossier, Fixtures.TwoSumTests);
        Assert.True(result.Status == RunResult.StatusType.Passed, result.DebugText);
        Assert.Equal(L(1, 0), result.Cases.First().Actual);
    }

    [Fact]
    public async Task CheckerThatRaisesFailsThatCaseWithTheReason()
    {
        await Fixtures.RequireInstalled(CodeLanguage.Python);
        var checker = "def check(args, expected, actual):\n    if args[1] == 6:\n        raise KeyError('no')\n    return True\n";
        var dossier = Fixtures.MakeDossier("two-sum", Fixtures.TwoSum.Signature, compare: new CompareMode.Custom(checker));
        var result = await Fixtures.SharedRunner.Run(TwoSumCode.Correct(CodeLanguage.Python), CodeLanguage.Python, dossier, Fixtures.TwoSumTests);
        Assert.True(result.Cases.Select(c => c.Passed).SequenceEqual([true, false, false]), result.DebugText);
        Assert.Equal("the custom checker raised KeyError: 'no'", result.Cases[1].Error);
        Assert.Equal(RunResult.StatusType.Failed, result.Status);
    }

    [Fact]
    public async Task BrokenCheckerIsAnInternalError()
    {
        await Fixtures.RequireInstalled(CodeLanguage.Python);
        var dossier = Fixtures.MakeDossier("two-sum", Fixtures.TwoSum.Signature, compare: new CompareMode.Custom("def check(args, expected, actual:\n"));
        var result = await Fixtures.SharedRunner.Run(TwoSumCode.Correct(CodeLanguage.Python), CodeLanguage.Python, dossier, Fixtures.TwoSumTests);
        Assert.True(result.Cases.All(c => !c.Passed));
        Assert.True(result.Cases.First().Error?.Contains("failed to load", StringComparison.Ordinal) == true, result.DebugText);
    }
}

/// Comparator.
public class ComparatorTests
{
    private static JSONValue L(params JSONValue[] items) => new List<JSONValue>(items);

    private static JSONValue O(params (string Key, JSONValue Value)[] fields) => fields.ToDictionary(f => f.Key, f => f.Value);

    private static bool Matches(JSONValue expected, JSONValue actual, CompareMode mode) => Comparator.Matches(expected, actual, mode);

    private static readonly CompareMode Exact = new CompareMode.Exact();

    [Fact]
    public void IntegersAndDoublesCompareByValue()
    {
        Assert.True(Matches(2, 2.0, Exact));
        Assert.True(Matches(0.3, 0.30000000000000004, Exact));
        Assert.False(Matches(0.3, 0.31, Exact));
        Assert.False(Matches(2, 3, Exact));
        // The tolerance for doubles is relative, so it scales with the magnitude…
        Assert.True(Matches(1e12, new JSONValue.Double(1e12 * (1 + 1e-12)), Exact));
        Assert.False(Matches(1e12, new JSONValue.Double(1e12 * (1 + 1e-6)), Exact));
        // …and two integers are never "close enough".
        Assert.False(Matches(9_007_199_254_740_993, 9_007_199_254_740_992, Exact));
    }

    [Fact]
    public void ExactIsStrictAboutKindsAndShapes()
    {
        Assert.False(Matches(true, 1, Exact));
        Assert.False(Matches("1", 1, Exact));
        Assert.False(Matches(L(), JSONValue.NullValue, Exact));
        Assert.False(Matches(L(1, 2), L(1, 2, 3), Exact));
        Assert.True(Matches(L(L(1, 2), L(3)), L(L(1, 2.0), L(3)), Exact));
        Assert.True(Matches(O(("a", 1)), O(("a", 1.0)), Exact));
        Assert.False(Matches(O(("a", 1)), O(("b", 1)), Exact));
    }

    [Fact]
    public void FloatToleranceIsAbsolute()
    {
        Assert.True(Matches(L(1.0, 2.0), L(1.0004, 1.9996), new CompareMode.Float(1e-3)));
        Assert.False(Matches(L(1.0, 2.0), L(1.002, 2.0), new CompareMode.Float(1e-3)));
        Assert.True(Matches(1000, 1000.5, new CompareMode.Float(1)));
    }

    [Fact]
    public void UnorderedListIsAMultisetComparison()
    {
        var unordered = new CompareMode.UnorderedList();
        Assert.True(Matches(L(1, 2, 2), L(2, 1, 2), unordered));
        Assert.False(Matches(L(1, 2, 2), L(1, 1, 2), unordered));
        Assert.True(Matches(L(L(1, 2), L(3)), L(L(3), L(1, 2)), unordered));
        // Only the top level is unordered.
        Assert.False(Matches(L(L(1, 2), L(3)), L(L(3), L(2, 1)), unordered));
        // Integral doubles sort with their integer twins.
        Assert.True(Matches(L(3, 1, 2), L(1.0, 2.0, 3.0), unordered));
        Assert.False(Matches(L(1), 1, unordered));
    }

    [Fact]
    public void UnorderedNestedIgnoresInnerOrderToo()
    {
        var nested = new CompareMode.UnorderedNested();
        Assert.True(Matches(L(L(1, 2), L(3)), L(L(3), L(2, 1)), nested));
        Assert.False(Matches(L(L(1, 2), L(3)), L(L(3), L(2, 2)), nested));
        Assert.True(Matches(L(L("eat", "tea"), L("bat")), L(L("bat"), L("tea", "eat")), nested));
    }

    [Fact]
    public void LargeUnorderedListsAreFast()
    {
        const int n = 200_000;
        JSONValue expected = Enumerable.Range(0, n).Select(i => (JSONValue)i).ToList();
        JSONValue actual = Enumerable.Range(0, n).Reverse().Select(i => (JSONValue)i).ToList();
        var started = Stopwatch.GetTimestamp();
        Assert.True(Matches(expected, actual, new CompareMode.UnorderedList()));
        var elapsed = Stopwatch.GetElapsedTime(started);
        Budgets.WithinBudget(elapsed < TimeSpan.FromSeconds(2), $"{elapsed}");
    }
}
