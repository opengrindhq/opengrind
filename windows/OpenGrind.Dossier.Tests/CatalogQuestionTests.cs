using System.Text;
using OpenGrind.Core;
using CoreValueType = OpenGrind.Core.ValueType;

namespace OpenGrind.Dossier.Tests;

public class CatalogQuestionTests
{
    private static CatalogQuestion Question(string json) => CatalogQuestion.Decode(Encoding.UTF8.GetBytes(json));

    public static TheoryData<string> BundledIDs => new(
        "best-time-to-buy-and-sell-stock", "coin-change", "coin-change-ii", "container-with-most-water",
        "kth-largest-element-in-a-stream", "trapping-rain-water");

    /// The page has no hidden tests on Windows, so only the examples are counted (see `BuiltCatalog`).
    [Theory, MemberData(nameof(BundledIDs))]
    public void BundledConverts(string id)
    {
        var question = BuiltCatalog.CatalogQuestion(id);
        Assert.True(question.IsPlayable);
        var dossier = question.Dossier();
        Assert.Equal(id, dossier.Id);
        Assert.Equal(question.Title, dossier.Title);
        Assert.Equal(2, dossier.SchemaVersion);
        Assert.NotEmpty(dossier.Tests);
        Assert.Equal(question.Tests?.Examples.Count, dossier.Tests.Count(t => t.Visible));
        Assert.Equal(question.Tests?.Examples.Count, dossier.Examples.Count);
        Assert.NotEmpty(dossier.SolutionLadder);
        Assert.Contains(dossier.SolutionLadder, s => s.Optimal && s.ReferencePython is not null);
        Assert.NotEmpty(dossier.Constraints);
        Assert.DoesNotContain("## Constraints", dossier.Statement);
        Assert.NotNull(dossier.Teaching);
    }

    /// read without its hidden tests, a question keeps its examples and everything else
    [Fact]
    public void WithoutHiddenTests()
    {
        var json = System.Text.Encoding.UTF8.GetBytes(CatalogFixtures.QuestionJSON("add-up", "Add Up"));
        var whole = OpenGrind.Dossier.CatalogQuestion.Decode(json);
        var light = OpenGrind.Dossier.CatalogQuestion.Decode(json, hiddenTests: false);
        Assert.Empty(light.Tests!.Hidden);
        Assert.Equivalent(whole.Tests!.Examples, light.Tests.Examples, strict: true);
        Assert.Equivalent(whole with { Tests = whole.Tests with { Hidden = [] } }, light, strict: true);
        Assert.Equal(["example-1"], light.Dossier().Tests.Select(t => t.Id));
        // A string holding the key's name, brackets or an escaped quote is skipped as a string.
        var tricky = System.Text.Encoding.UTF8.GetBytes("""{"a": "tests \"hidden\" [ {", "tests": {"examples": [], "x": [1, {"y": "]"}], "hidden": [[1, 2], {"z": "}"}]}, "b": 1}""");
        var range = Assert.IsType<Range>(OpenGrind.Dossier.CatalogQuestion.ValueRange(["tests", "hidden"], tricky));
        Assert.Equal("""[[1, 2], {"z": "}"}]""", System.Text.Encoding.UTF8.GetString(tricky.AsSpan(range)));
        Assert.Equal("1", System.Text.Encoding.UTF8.GetString(tricky.AsSpan(OpenGrind.Dossier.CatalogQuestion.ValueRange(["b"], tricky)!.Value)));
        Assert.Null(OpenGrind.Dossier.CatalogQuestion.ValueRange(["tests", "none"], tricky));
        Assert.Equal("[1]"u8.ToArray(), OpenGrind.Dossier.CatalogQuestion.WithoutHiddenTests("[1]"u8.ToArray()));
    }

    [Fact]
    public void ArgumentOrder()
    {
        var fixture = Question(CatalogFixtures.QuestionJSON("add-up", "Add Up"));
        var dossier = fixture.Dossier();
        // The example's args are written b first; the signature says a, b.
        Assert.Equivalent(new List<List<JSONValue>> { new() { 2, 3 }, new() { -4, 1 } }, dossier.Tests.Select(t => t.Args).ToList(), strict: true);
        Assert.Equal([true, false], dossier.Tests.Select(t => t.Visible));
        Assert.Equal([TestCase.CategoryType.Basic, TestCase.CategoryType.Edge], dossier.Tests.Select(t => t.Category));

        var coinChange = BuiltCatalog.Load("coin-change");
        Assert.Equal<JSONValue>([new List<JSONValue> { 2, 5, 10 }, 27], coinChange.Tests[0].Args);
        if (coinChange.Signature is not Signature.Function { Value: var function }) { Assert.Fail("not a function"); return; }
        Assert.Equal(["coins", "amount"], function.Params.Select(p => p.Name));
        Assert.Equal<CoreValueType>([new CoreValueType.List(new CoreValueType.Int()), new CoreValueType.Int()], function.Params.Select(p => p.Type));
        Assert.Equal(new CoreValueType.Int(), function.Returns);
    }

    [Fact]
    public void MissingArgument()
    {
        var json = CatalogFixtures.QuestionJSON("add-up", "Add Up").Replace("""
            "args": {"a": -4, "b": 1}
            """, """
            "args": {"a": -4}
            """);
        var error = Assert.Throws<CatalogConversionError.MissingArgument>(() => Question(json).Dossier());
        Assert.Equal(("negative", "b"), (error.Test, error.Parameter));
    }

    [Fact]
    public void ClassTests()
    {
        var question = BuiltCatalog.CatalogQuestion("kth-largest-element-in-a-stream");
        var dossier = question.Dossier();
        if (dossier.Signature is not Signature.Design { Value: var design }) { Assert.Fail("not a class"); return; }
        Assert.Equal("KthLargest", design.ClassName);
        Assert.Equal(["k", "nums"], design.Constructor.Select(p => p.Name));
        Assert.Equal(["add"], design.Methods.Select(m => m.Name));

        var first = Assert.IsType<CatalogQuestion.Test>(question.Tests?.Examples.FirstOrDefault());
        Assert.Equal<JSONValue>([Expect(first.Args["calls"]), Expect(first.Args["inputs"])], dossier.Tests[0].Args);
        Assert.Equal<JSONValue>(new List<JSONValue> { "KthLargest", "add", "add", "add", "add" }, dossier.Tests[0].Args[0]);
        foreach (var test in dossier.Tests)
        {
            Assert.True(test.Args.Count == 2, test.Id);
            if (test.Args[0] is not JSONValue.Array { Value: var calls } || test.Args[1] is not JSONValue.Array { Value: var inputs })
            {
                Assert.Fail($"{test.Id}: calls and inputs aren't lists"); continue;
            }
            Assert.True(calls.Count == inputs.Count, test.Id);
        }
        // Rendered as the calls and inputs on two lines.
        Assert.Equal("""["KthLargest", "add", "add", "add", "add"]""" + "\n" + "[[3, [10, 4, 7]], [5], [12], [3], [8]]", dossier.Examples[0].Input);
        Assert.Equal("[null, 5, 7, 7, 8]", dossier.Examples[0].Output);
    }

    private static JSONValue Expect(JSONValue? value)
    {
        Assert.NotNull(value);
        return value;
    }

    [Fact]
    public void ExampleText()
    {
        var dossier = BuiltCatalog.Load("coin-change");
        Assert.Equal("coins = [2, 5, 10], amount = 27", dossier.Examples[0].Input);
        Assert.Equal("4", dossier.Examples[0].Output);
        Assert.False(string.IsNullOrEmpty(dossier.Examples[0].Explanation));

        Assert.Equal("""[1, 2.5, "x", null, true, []]""", CatalogQuestion.Render(new List<JSONValue> { 1, 2.5, "x", JSONValue.NullValue, true, new List<JSONValue>() }));
        Assert.Equal("3.0", CatalogQuestion.Render(3.0));
        Assert.Equal("""{"a": [2], "b": 1}""", CatalogQuestion.Render(new Dictionary<string, JSONValue> { ["b"] = 1, ["a"] = new List<JSONValue> { 2 } }));
    }

    [Fact]
    public void Constraints()
    {
        var dossier = BuiltCatalog.Load("coin-change");
        Assert.Equal(["1 <= coins.length <= 12", "1 <= coins[i] <= 2^31 - 1", "0 <= amount <= 10^4"], dossier.Constraints);
        Assert.DoesNotContain("Constraints", dossier.Statement);
        Assert.EndsWith("return `-1`.", dossier.Statement);

        var (body, bullets) = CatalogQuestion.Split("""
            Do the thing.

            ## Constraints

            - `1 <= n <= 10`
            * n is `odd` or `even`
            not a bullet

            ## Follow-up

            - Faster?
            """);
        Assert.Equal("Do the thing.", body);
        Assert.Equal(["1 <= n <= 10", "n is `odd` or `even`"], bullets);
        Assert.Equal("No constraints here.", CatalogQuestion.Split("  No constraints here.\n").Body);
        Assert.Empty(CatalogQuestion.Split("No constraints here.").Constraints);
    }

    public static TheoryData<string, CoreValueType> TypeCases => new()
    {
        { "int", new CoreValueType.Int() },
        { "list<int>", new CoreValueType.List(new CoreValueType.Int()) },
        { "grid<int>", new CoreValueType.List(new CoreValueType.List(new CoreValueType.Int())) },
        { "grid<char>", new CoreValueType.List(new CoreValueType.List(new CoreValueType.Char())) },
        { "tree<int>", new CoreValueType.TreeNode() },
        { "linked<int>", new CoreValueType.ListNode() },
        { "list<grid<int>>", new CoreValueType.List(new CoreValueType.List(new CoreValueType.List(new CoreValueType.Int()))) },
        { "list<tree<int>>", new CoreValueType.List(new CoreValueType.TreeNode()) },
        { " string ", new CoreValueType.String() },
    };

    [Theory, MemberData(nameof(TypeCases))]
    public void Types(string catalog, CoreValueType runner) => Assert.Equal(runner, CatalogQuestion.RunnerType(catalog));

    [Fact]
    public void BadType()
    {
        var error = Assert.Throws<CatalogConversionError.BadType>(() => CatalogQuestion.RunnerType("matrix<int>"));
        Assert.Equal("matrix<int>", error.Type);
    }

    [Fact]
    public void TreeSignature()
    {
        var json = CatalogFixtures.QuestionJSON("add-up", "Add Up")
            .Replace("""{"name": "a", "type": "int"}""", """{"name": "a", "type": "tree<int>", "mutated": true}""");
        if (Question(json).Dossier().Signature is not Signature.Function { Value: var function }) { Assert.Fail("not a function"); return; }
        Assert.Equal<CoreValueType>([new CoreValueType.TreeNode(), new CoreValueType.Int()], function.Params.Select(p => p.Type));
        Assert.Equal(0, function.InPlaceArgument);
    }

    [Fact]
    public void StubNotPlayable()
    {
        var stub = Question("""
            {"id": "rumoured", "title": "Rumoured", "summary": "Someone was asked it.", "difficulty": "medium",
             "topics": {"primary": "arrays"}, "status": "reported", "stub": true}
            """);
        Assert.False(stub.IsPlayable);
        Assert.Equal("rumoured", Assert.Throws<CatalogConversionError.NotPlayable>(() => stub.Dossier()).Id);

        // Full content but marked a stub is still not playable.
        var marked = Question(CatalogFixtures.QuestionJSON("add-up", "Add Up"));
        marked.Stub = true;
        Assert.Equal("add-up", Assert.Throws<CatalogConversionError.NotPlayable>(() => marked.Dossier()).Id);
    }

    [Fact]
    public void TeachingNotes()
    {
        var notes = CatalogQuestion.Teaching("""
            ## Pattern

            A table over amounts.

            ## Key insight

            Each amount only needs solving once.

            ## Prerequisites

            - Recursion
            - Arrays
            not a bullet

            ## Questions that lead there

            1. Does greedy work?

            ## Traps

            ## Unrelated

            Ignored.
            """);
        Assert.Equal("""
            Pattern: A table over amounts.

            Key insight: Each amount only needs solving once.

            Questions that lead there: 1. Does greedy work?
            """, notes.Intuition);
        Assert.Equal(["Recursion", "Arrays"], notes.Prerequisites);

        var dossier = BuiltCatalog.Load("coin-change");
        var teaching = Assert.IsType<OpenGrind.Core.TeachingNotes>(dossier.Teaching);
        Assert.StartsWith("Pattern: ", teaching.Intuition);
        Assert.Contains("Key insight: ", teaching.Intuition);

        // An empty learn.md leaves no notes.
        var blank = Question(CatalogFixtures.QuestionJSON("add-up", "Add Up"));
        blank.Learn = "  \n";
        Assert.Null(blank.Dossier().Teaching);
    }

    [Fact]
    public void SmallerPieces()
    {
        Assert.Equal("unbounded knapsack", CatalogQuestion.TopicWords("dynamic-programming/unbounded-knapsack"));
        Assert.Equal("graphs", CatalogQuestion.TopicWords("graphs"));
        var dossier = BuiltCatalog.Load("coin-change");
        var question = BuiltCatalog.CatalogQuestion("coin-change");
        Assert.Equal(question.Topics.All.Select(CatalogQuestion.TopicWords), dossier.Topics);
        Assert.Equal((question.Solutions?.WrongApproaches ?? []).Select(w => w.Say), dossier.WrongApproaches.Select(w => w.Counterexample));
        Assert.Equal(new CompareMode.Exact(), CatalogQuestion.CompareMode(null));
        Assert.Equal(new CompareMode.Float(0.01), CatalogQuestion.CompareMode(new() { Mode = "float", Tolerance = 0.01 }));
        Assert.Equal(new CompareMode.UnorderedList(), CatalogQuestion.CompareMode(new() { Mode = "unordered" }));
        Assert.Equal("generated:m 2026-10-29 reviewed by r",
            CatalogQuestion.ProvenanceLine(new() { By = "generated", Model = "m", At = "2026-10-29", Reviewer = "r" }));
    }
}

/// jobs/verify/runner.py's `pack`: a long answer in float mode stored compressed.
public class CompressedAnswerTests
{
    [Fact]
    public void APackedAnswerUnpacksToItsValue()
    {
        // runner.pack([None, 1.5, 2.0])
        JSONValue packed = new Dictionary<string, JSONValue> { ["deflate"] = "i84rzcnRMdQz1THSM4gFAA==", ["bytes"] = 14 };
        var plain = JSONValue.Parse("[null,1.5,2.0]");
        Assert.Equal(plain, CatalogQuestion.Unpacked(packed));
    }

    [Fact]
    public void OtherValuesAreLeftAlone()
    {
        JSONValue fingerprint = new Dictionary<string, JSONValue> { ["sha256"] = "abc", ["bytes"] = 3 };
        Assert.Equal(fingerprint, CatalogQuestion.Unpacked(fingerprint));
        Assert.Equal(new JSONValue.Int(4), CatalogQuestion.Unpacked(4));
    }

    [Fact]
    public void ADamagedBlobIsAnError() =>
        Assert.Throws<CatalogConversionError.BadExpected>(() =>
            CatalogQuestion.Unpacked(new Dictionary<string, JSONValue> { ["deflate"] = "not base64!", ["bytes"] = 1 }));
}
