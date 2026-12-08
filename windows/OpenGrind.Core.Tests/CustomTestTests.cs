namespace OpenGrind.Core.Tests;

/// The person's own tests: Example 1 to start from, reading and checking what was typed in the examples' notation, the cache key, and
/// a run that keeps them apart from the question's own tests.
public class CustomTestTests
{
    static JSONValue L(params JSONValue[] items) => new JSONValue.Array(items.ToList());
    static readonly JSONValue Nil = new JSONValue.Null();
    static readonly ValueType Int = new ValueType.Int();

    static ProblemDossier Design
    {
        get
        {
            var d = Fixtures.Dossier;
            d.Signature = new Signature.Design(new DesignSignature("LRUCache", [new Param("capacity", Int)],
            [
                new DesignSignature.Method("put", [new Param("key", Int), new Param("value", Int)], new ValueType.Void()),
                new DesignSignature.Method("get", [new Param("key", Int)], Int),
            ]));
            d.Tests = [new TestCase("ex1", [L("LRUCache", "put", "get"), L(L(2), L(1, 1), L(1))], L(Nil, Nil, 1), visible: true)];
            return d;
        }
    }

    [Fact]
    public void PrefillWritesExampleOneAsTheExamplesShowIt()
    {
        Assert.Equal(["nums", "k"], CustomTests.Fields(Fixtures.Dossier).Select(f => f.Name));
        Assert.Equal(["[1,5,3]", "2"], CustomTests.Prefill(Fixtures.Dossier));
        Assert.Equal(["[\"LRUCache\",\"put\",\"get\"]", "[[2],[1,1],[1]]"], CustomTests.Prefill(Design));
        var hidden = Fixtures.Dossier;
        hidden.Tests = [.. hidden.Tests.Where(t => !t.Visible)];
        Assert.Equal(["", ""], CustomTests.Prefill(hidden)); // a hidden test is never shown
    }

    [Fact]
    public void ParseReadsTheExamplesNotation()
    {
        var parsed = CustomTests.Parse(["[5, -2, 8, 1]", "k = 3"], Fixtures.Dossier);
        Assert.Equal([L(5, -2, 8, 1), 3], parsed.Args!);
        Assert.Equal([null, null], parsed.Errors);
        Assert.Equal(Fixtures.Dossier.Tests[0].Args, CustomTests.Parse(CustomTests.Prefill(Fixtures.Dossier), Fixtures.Dossier).Args!);
    }

    [Fact]
    public void ParseFlagsAWrongTypeOnItsField()
    {
        var wrongItem = CustomTests.Parse(["[1, \"a\"]", "6"], Fixtures.Dossier);
        Assert.Null(wrongItem.Args);
        Assert.Equal(["Item 2: expected a whole number, like 5.", null], wrongItem.Errors);
        Assert.Equal([null, "Expected a whole number, like 5."], CustomTests.Parse(["[1, 2]", "6.5"], Fixtures.Dossier).Errors);
        Assert.Equal(["Expected a list in square brackets, like [1, 2, 3].", null], CustomTests.Parse(["3", "1"], Fixtures.Dossier).Errors);
        Assert.Equal([null, "Too big for an int."], CustomTests.Parse(["[1]", "9999999999"], Fixtures.Dossier).Errors);
    }

    [Fact]
    public void ParseFlagsUnreadableEmptyAndMiscountedFields()
    {
        var parsed = CustomTests.Parse(["[1, 2", "  "], Fixtures.Dossier);
        Assert.Equal(["Can't read this. Write it as the examples do, like [1, 2, 3].", "Enter a value."], parsed.Errors);
        Assert.All(CustomTests.Parse(["[1]"], Fixtures.Dossier).Errors, e => Assert.NotNull(e)); // a test with another field count reads nowhere
    }

    [Fact]
    public void ParseChecksAClassQuestionsCalls()
    {
        var ops = "[\"LRUCache\", \"put\", \"get\"]";
        Assert.True(CustomTests.Parse([ops, "[[2], [1, 1], [1]]"], Design).IsValid);
        Assert.Equal([null, "There are 3 calls and 2 lists of arguments: give one list per call."], CustomTests.Parse([ops, "[[2], [1, 1]]"], Design).Errors);
        Assert.Equal([null, "Item 2: put takes 2 arguments, not 1."], CustomTests.Parse([ops, "[[2], [1], [1]]"], Design).Errors);
        Assert.Equal([null, "Item 2, argument 2: expected a whole number, like 5."], CustomTests.Parse([ops, "[[2], [1, \"x\"], [1]]"], Design).Errors);
        Assert.Equal(["Item 2: \"pop\" isn't a method of LRUCache.", null], CustomTests.Parse(["[\"LRUCache\", \"pop\"]", "[[2], []]"], Design).Errors);
        Assert.Equal("Start with \"LRUCache\", which makes the object.", CustomTests.Parse(["[\"put\"]", "[[1, 1]]"], Design).Errors[0]);
    }

    [Fact]
    public void ANodeGivenByPositionReadsBare()
    {
        var d = Fixtures.Dossier;
        d.Signature = new Signature.Function(new FunctionSignature("f", [new Param("root", new ValueType.TreeNode()), new Param("p", new ValueType.TreeNode())],
            new ValueType.TreeNode()));
        d.Tests = [new TestCase("ex1", [L(3, 5, 1), "root[1]"], "root[1]", visible: true)];
        Assert.Equal(["[3,5,1]", "root[1]"], CustomTests.Prefill(d));
        Assert.Equal([L(3, 5, Nil, 1), "root[2]"], CustomTests.Parse(["[3, 5, null, 1]", "root[2]"], d).Args!);
    }

    [Fact]
    public void CacheKeyNamesTheQuestionTheLanguageAndTheInput()
    {
        var key = CustomTests.CacheKey("q", CodeLanguage.Python, [L(1, 2), 3]);
        Assert.Equal(key, CustomTests.CacheKey("q", CodeLanguage.Python, [L(1, 2), 3]));
        Assert.NotEqual(key, CustomTests.CacheKey("q", CodeLanguage.Java, [L(1, 2), 3]));
        Assert.NotEqual(key, CustomTests.CacheKey("q", CodeLanguage.Python, [L(1, 2), 4]));
        Assert.NotEqual(key, CustomTests.CacheKey("r", CodeLanguage.Python, [L(1, 2), 3]));
    }

    [Fact]
    public void TheReferenceRunsInThePersonsLanguageWhenItCan()
    {
        var d = Fixtures.Dossier;
        d.SolutionLadder[1].ReferenceCode = new() { ["python"] = "py", ["java"] = "java" };
        Assert.Equal(CodeLanguage.Java, CustomTests.Reference(d, CodeLanguage.Java, [CodeLanguage.Python, CodeLanguage.Java])?.Language);
        Assert.Equal("py", CustomTests.Reference(d, CodeLanguage.Java, [CodeLanguage.Python])?.Code);
        Assert.Equal(CodeLanguage.Java, CustomTests.Reference(d, CodeLanguage.Cpp, [CodeLanguage.Cpp, CodeLanguage.Java])?.Language);
        Assert.Null(CustomTests.Reference(d, CodeLanguage.Cpp, [CodeLanguage.Cpp]));
    }

    [Fact]
    public void IdsAreCustomAndFree()
    {
        List<CustomTest> tests = [new("custom-1", []), new("custom-3", [])];
        Assert.Equal("custom-4", CustomTests.NextID(tests));
        Assert.True(CustomTests.IsCustom(CustomTests.NextID(tests)));
        Assert.False(CustomTests.IsCustom("ex1"));
    }

    [Fact]
    public async Task RunKeepsCustomTestsOutOfTheRealRunAndKeepsTheReferencesAnswer()
    {
        var runner = new ScriptedRunner();
        var answers = new ReferenceAnswers();
        List<(string, List<JSONValue>)> tests = [("custom-1", [L(1, 5, 3), 2]), ("custom-2", [L(4, 9), 1])];
        var results = await CustomTestRun.Run("mine", CodeLanguage.Python, Fixtures.Dossier, tests, runner, answers);
        Assert.Equal(["custom-1", "custom-2"], results.Select(r => r.Id));
        Assert.Equal([true, false], results.Select(r => r.Result.Passed));
        Assert.Equal([(JSONValue)true, false], results.Select(r => r.Result.Expected)); // the reference's answers
        Assert.All(runner.Calls, call => Assert.All(call.Tests, id => Assert.True(CustomTests.IsCustom(id)))); // never mixed with the question's own tests
        Assert.Equal(2, runner.Calls.Count);
        await CustomTestRun.Run("mine", CodeLanguage.Python, Fixtures.Dossier, tests, runner, answers);
        Assert.Equal(3, runner.Calls.Count); // the reference's answers are kept: only the person's code runs again
    }

    [Fact]
    public async Task NoExpectedAnswerWhenTheReferenceFails()
    {
        var runner = new ScriptedRunner(referenceFails: true);
        var results = await CustomTestRun.Run("mine", CodeLanguage.Python, Fixtures.Dossier, [("custom-1", [L(1), 0])], runner, new ReferenceAnswers());
        Assert.Equal("the reference solution failed on this input (ValueError: no)", results[0].NoExpected);
        Assert.True(!results[0].IsJudged && !results[0].Result.Passed);
        Assert.Equal((JSONValue)false, results[0].Result.Actual); // what the person's code got is still shown
    }

    /// The reference answers whether any two values differ by k; the person's code answers true always. Remembers each call's tests.
    private sealed class ScriptedRunner(bool referenceFails = false) : ICodeRunner
    {
        private readonly Lock gate = new();
        private readonly List<(string Code, List<string> Tests)> log = [];
        public List<(string Code, List<string> Tests)> Calls { get { lock (gate) return [.. log]; } }

        public Task<List<CodeLanguage>> AvailableLanguages() => Task.FromResult<List<CodeLanguage>>([CodeLanguage.Python]);

        public Task<RunResult> Run(string code, CodeLanguage language, ProblemDossier dossier, List<TestCase> tests)
        {
            lock (gate) log.Add((code, [.. tests.Select(t => t.Id)]));
            var mine = code == "mine";
            var cases = tests.Select(test =>
            {
                var nums = test.Args[0].ArrayValue?.Select(v => v.IntValue ?? 0).ToList() ?? [];
                var k = test.Args[1].IntValue ?? 0;
                var truth = nums.Select((a, i) => nums.Skip(i + 1).Any(b => Math.Abs(a - b) == k)).Any(x => x);
                if (!mine && referenceFails)
                    return new CaseResult(test.Id, passed: false, visible: true, args: test.Args, expected: test.Expected, actual: null,
                        error: "Traceback\nValueError: no", outcome: CaseResult.OutcomeType.Error);
                JSONValue actual = mine ? !referenceFails : truth;
                return new CaseResult(test.Id, passed: actual == test.Expected, visible: true, args: test.Args, expected: test.Expected,
                    actual: actual, outcome: actual == test.Expected ? CaseResult.OutcomeType.Passed : CaseResult.OutcomeType.Wrong);
            }).ToList();
            return Task.FromResult(new RunResult(RunResult.StatusType.Failed, language, cases, wallTimeMs: 1));
        }
    }
}
