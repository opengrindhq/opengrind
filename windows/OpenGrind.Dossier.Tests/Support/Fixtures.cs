using OpenGrind.Core;
using OpenGrind.Runner;
using ValueType = OpenGrind.Core.ValueType;

namespace OpenGrind.Dossier.Tests;

/// Two small but complete dossiers: a function problem (closest pair sum) and a design
/// problem (a tally counter). Expected values are computed by C# twins of the Python
/// references, so the fixture itself can't contain a wrong answer.
internal static class Fixtures
{
    // MARK: - Closest pair sum

    public const string OptimalPython = """
        def closest_pair_sum(nums, target):
            nums = sorted(nums)
            i, j = 0, len(nums) - 1
            best = abs(nums[0] + nums[1] - target)
            while i < j:
                s = nums[i] + nums[j]
                best = min(best, abs(s - target))
                if s < target:
                    i += 1
                elif s > target:
                    j -= 1
                else:
                    return 0
            return best
        """;

    public const string BrutePython = """
        def closest_pair_sum(nums, target):
            best = None
            for i in range(len(nums)):
                for j in range(i + 1, len(nums)):
                    d = abs(nums[i] + nums[j] - target)
                    best = d if best is None else min(best, d)
            return best
        """;

    public const string AdjacentPython = """
        def closest_pair_sum(nums, target):
            nums = sorted(nums)
            return min(abs(a + b - target) for a, b in zip(nums, nums[1:]))
        """;

    public const string HalfPython = """
        def closest_pair_sum(nums, target):
            near = sorted(nums, key=lambda x: abs(2 * x - target))
            return abs(near[0] + near[1] - target)
        """;

    /// C# twin of `OptimalPython`.
    public static long ClosestPairSum(List<long> nums, long target)
    {
        var sorted = nums.Order().ToList();
        int i = 0, j = sorted.Count - 1;
        var best = long.MaxValue;
        while (i < j)
        {
            var sum = sorted[i] + sorted[j];
            best = Math.Min(best, Math.Abs(sum - target));
            if (sum < target) i++;
            else if (sum > target) j--;
            else return 0;
        }
        return best;
    }

    /// C# twin of `AdjacentPython`, the wrong idea of only pairing neighbours after sorting.
    public static long AdjacentOnly(List<long> nums, long target)
    {
        var sorted = nums.Order().ToList();
        return sorted.Zip(sorted.Skip(1)).Select(p => Math.Abs(p.First + p.Second - target)).DefaultIfEmpty(0).Min();
    }

    /// C# twin of `HalfPython`, the wrong idea of taking the two values nearest target/2.
    public static long NearestToHalf(List<long> nums, long target)
    {
        var near = nums.Select((value, offset) => (Value: value, Offset: offset))
            .OrderBy(p => Math.Abs(2 * p.Value - target)).ThenBy(p => p.Offset).ToList();
        return Math.Abs(near[0].Value + near[1].Value - target);
    }

    public static (List<long> Nums, long Target) Arguments(List<JSONValue> args) =>
        (args[0].ArrayValue!.Select(v => v.IntValue!.Value).ToList(), args[1].IntValue!.Value);

    public static readonly List<TestCase> ClosestPairTests = MakeClosestPairTests();

    private static List<TestCase> MakeClosestPairTests()
    {
        (string Id, long[] Nums, long Target, TestCase.CategoryType Category, bool Visible, string? Note)[] rows =
        [
            ("example-1", [2, 7, 11, 15], 20, TestCase.CategoryType.Basic, true, null),
            ("example-2", [-1, 4, 6], 3, TestCase.CategoryType.Basic, true, null),
            ("two-equal", [5, 5], 10, TestCase.CategoryType.Edge, false, "smallest input, exact hit"),
            ("two-far", [1, 2], 100, TestCase.CategoryType.Edge, false, "smallest input, far from target"),
            ("all-negative", [-5, -3, -1], -9, TestCase.CategoryType.Edge, false, null),
            ("all-equal", [4, 4, 4, 4], 7, TestCase.CategoryType.Edge, false, null),
            ("extremes", [1_000_000_000, -1_000_000_000], 0, TestCase.CategoryType.Edge, false, "values at the limits"),
            ("adjacent-trap", [1, 3, 8, 9], 10, TestCase.CategoryType.Edge, false, "breaks pairing neighbours only"),
            ("half-trap", [1, 5, 9], 10, TestCase.CategoryType.Edge, false, "breaks nearest-to-half"),
            ("exact-hit", [1, 2, 3, 4, 5], 8, TestCase.CategoryType.Basic, false, null),
            ("mixed-1", [10, 22, 28, 29, 30, 40], 54, TestCase.CategoryType.Basic, false, null),
            ("mixed-2", [-10, -4, 0, 3, 9, 12], 1, TestCase.CategoryType.Basic, false, null),
            ("mixed-3", [7, 1, 5, 3], 100, TestCase.CategoryType.Basic, false, null),
            ("zeros", [0, 0, 0], 1, TestCase.CategoryType.Edge, false, null),
            ("unsorted", [9, -2, 14, 3, 6, -7], 5, TestCase.CategoryType.Basic, false, null),
            ("duplicates", [2, 2, 3, 3], 5, TestCase.CategoryType.Edge, false, null),
            ("below-all", [3, 4, 5], 0, TestCase.CategoryType.Edge, false, null),
        ];
        return rows.Select(r => new TestCase(
            r.Id, [new JSONValue.Array(r.Nums.Select(n => (JSONValue)n).ToList()), r.Target], ClosestPairSum(r.Nums.ToList(), r.Target),
            r.Category, r.Visible, r.Note)).ToList();
    }

    public static readonly ProblemDossier ClosestPair = new(
        id: "closest-pair-sum",
        title: "Closest Pair Sum",
        difficulty: Difficulty.Medium,
        topics: ["arrays", "sorting"],
        statement: "You are given an array of integers `nums` and an integer `target`. Choose two elements at different "
            + "positions and add them. Return the smallest possible absolute difference between that sum and `target`.",
        examples:
        [
            new Example("nums = [2, 7, 11, 15], target = 20", "2", "7 + 15 = 22 and 7 + 11 = 18 are both 2 away."),
            new Example("nums = [-1, 4, 6], target = 3", "0", null),
        ],
        constraints: ["2 <= nums.length <= 10^5", "-10^9 <= nums[i], target <= 10^9"],
        signature: new Signature.Function(new FunctionSignature(
            "closest_pair_sum",
            [new Param("nums", new ValueType.List(new ValueType.Int())), new Param("target", new ValueType.Int())],
            new ValueType.Long())),
        compare: new CompareMode.Exact(),
        clarifications:
        [
            new Clarification("Can I use the same element twice?", "No, two different positions.", volunteer: true),
            new Clarification("Can values be negative?", "Yes."),
            new Clarification("Are there always at least two elements?", "Yes."),
            new Clarification("Can there be duplicates?", "Yes."),
            new Clarification("Do I return the pair?", "No, just the smallest difference."),
            new Clarification("Can the sum overflow?", "Sums fit in 64 bits."),
        ],
        solutionLadder:
        [
            new SolutionStep(
                "brute_force", "Try every pair", "Check every pair of positions and keep the best difference.",
                "O(n^2)", "O(1)", optimal: false, keyInsight: "Every pair is a candidate.",
                referencePython: BrutePython, commonBugs: ["Pairing an element with itself."]),
            new SolutionStep(
                "sort_two_pointers", "Sort, then walk inward from both ends",
                "Sort, put one index at each end, and move the one that brings the sum toward the target.",
                "O(n log n)", "O(1)", optimal: true,
                keyInsight: "In sorted order, a sum that is too small can only grow by moving the left index.",
                referencePython: OptimalPython, commonBugs: ["Stopping one step early.", "Not returning early on an exact hit."]),
        ],
        wrongApproaches:
        [
            new WrongApproach(
                "adjacent_after_sort", "Sort and only look at neighbours.",
                "The best pair can be far apart in sorted order.",
                "Try 1, 3, 8, 9 with target 10.", "Does the best pair have to be next to each other?"),
            new WrongApproach(
                "nearest_to_half", "Take the two values closest to half the target.",
                "Two values far from half can balance each other.",
                "Try 1, 5, 9 with target 10.", "Could two numbers far from half still add up exactly?"),
        ],
        hints:
        [
            new Hint(1, "What would sorting the numbers let you say about sums?", "stuck on brute force for 5 minutes"),
            new Hint(2, "Look at the smallest and the largest together. What if their sum is too small?", "sorted but stuck"),
            new Hint(3, "If the sum is too small, nothing paired with the smallest value can do better than the largest.", "close, missing why"),
        ],
        tests: ClosestPairTests,
        followUps:
        [
            new FollowUp("What if the array were already sorted?", "Then it's linear time and constant space."),
            new FollowUp("What about three numbers?", "Fix one and run the same scan on the rest: quadratic."),
        ],
        timePlan: TimePlan.Standard45,
        rubric: RubricDimension.Dimensions(SessionFormat.Coding).Select(d => new RubricItem(d, "Clear and correct.", "Vague or wrong.")).ToList(),
        neverReveal: ["two pointers", "sort the array first"],
        vocabulary: ["nums", "target", "closest pair sum", "sort", "pointer"],
        interviewerNotes: "Most candidates start with all pairs. Push for the sorted scan.",
        provenance: "test fixture");

    public static readonly DossierDraft ClosestPairDraft = new(
        ClosestPair,
        largeTests: [],
        wrongApproachChecks:
        [
            new WrongApproachCheck("adjacent_after_sort", "adjacent-trap", AdjacentPython),
            new WrongApproachCheck("nearest_to_half", "half-trap", HalfPython),
        ]);

    /// The fake runner's view of every Python program above.
    public static List<(string, FakeCodeRunner.Program)> ClosestPairPrograms() =>
    [
        (OptimalPython, new FakeCodeRunner.Program.Function(a => { var (n, t) = Arguments(a); return ClosestPairSum(n, t); })),
        (BrutePython, new FakeCodeRunner.Program.Function(a => { var (n, t) = Arguments(a); return ClosestPairSum(n, t); })),
        (AdjacentPython, new FakeCodeRunner.Program.Function(a => { var (n, t) = Arguments(a); return AdjacentOnly(n, t); })),
        (HalfPython, new FakeCodeRunner.Program.Function(a => { var (n, t) = Arguments(a); return NearestToHalf(n, t); })),
    ];

    // MARK: - Tally (design)

    public const string TallyPython = """
        class Tally:
            def __init__(self):
                self.counts = {}
            def add(self, x):
                self.counts[x] = self.counts.get(x, 0) + 1
            def count(self, x):
                return self.counts.get(x, 0)
        """;

    public static readonly ProblemDossier Tally = new(
        id: "tally",
        title: "Tally",
        difficulty: Difficulty.Easy,
        topics: ["design", "hashing"],
        statement: "Implement a class `Tally` that records numbers with `add(x)` and reports with `count(x)` how many times `x` was added.",
        examples:
        [
            new Example("add(5), add(5), count(5)", "2"),
            new Example("count(1)", "0"),
        ],
        constraints: ["-10^9 <= x <= 10^9", "At most 10^5 calls."],
        signature: new Signature.Design(new DesignSignature(
            "Tally",
            [],
            [
                new DesignSignature.Method("add", [new Param("x", new ValueType.Int())], new ValueType.Void()),
                new DesignSignature.Method("count", [new Param("x", new ValueType.Int())], new ValueType.Int()),
            ])),
        compare: new CompareMode.Exact(),
        clarifications: Enumerable.Range(1, 6).Select(i => new Clarification($"Question {i}?", $"Answer {i}.")).ToList(),
        solutionLadder:
        [
            new SolutionStep("scan_list", "Keep a list", "Append and count by scanning.", "O(n) per count",
                             "O(n)", optimal: false, keyInsight: "Store everything."),
            new SolutionStep("hash_map", "Count in a map", "Keep a count per value.", "O(1)",
                             "O(distinct)", optimal: true, keyInsight: "Only counts matter.", referencePython: TallyPython),
        ],
        wrongApproaches: [],
        hints:
        [
            new Hint(1, "What do you actually need to remember?", "storing everything"),
            new Hint(2, "Could you keep one number per distinct value?", "still scanning"),
            new Hint(3, "Map each value to how many times you've seen it.", "running out of time"),
        ],
        tests:
        [
            new TestCase("example-1", [JSONValue.Parse("""["Tally","add","add","count"]"""), JSONValue.Parse("[[],[5],[5],[5]]")],
                         JSONValue.Parse("[null,null,null,2]"), visible: true),
            new TestCase("example-2", [JSONValue.Parse("""["Tally","count"]"""), JSONValue.Parse("[[],[1]]")], JSONValue.Parse("[null,0]"), visible: true),
        ],
        followUps: [new FollowUp("What if values arrive from many threads?", "Lock or shard the map.")],
        timePlan: TimePlan.Standard45,
        rubric: RubricDimension.Dimensions(SessionFormat.Coding).Select(d => new RubricItem(d, "Good.", "Bad.")).ToList(),
        neverReveal: ["hash map of counts"],
        vocabulary: ["tally", "add", "count"],
        interviewerNotes: "Short warm-up problem.",
        provenance: "test fixture");

    // MARK: - Model output

    /// What Claude returns for the tally problem under the draft schema: every property
    /// present, nulls for absent optionals, keys alphabetical (the schema is serialised
    /// with sorted keys), and one enum in the wrong case, which structured outputs allow.
    public const string GeneratedTallyJSON = """""{"dossier":{"clarifications":[{"answer":"Yes.","question":"Can x be negative?","volunteer":false},{"answer":"Zero.","question":"What does count return for a value never added?","volunteer":true}],"compare":{"mode":"exact"},"constraints":["-10^9 <= x <= 10^9"],"difficulty":"Easy","figures":[],"examples":[{"explanation":null,"input":"add(5), add(5), count(5)","output":"2"},{"explanation":"Nothing was added.","input":"count(1)","output":"0"}],"followUps":[{"goodAnswer":"Lock or shard the map.","question":"What about many threads?"}],"hints":[{"level":1,"text":"What do you need to remember?","when":"storing everything"}],"id":"tally","interviewerNotes":"Warm-up.","neverReveal":["hash map of counts"],"provenance":"generated","rubric":[{"dimension":"coding","strong":"Clean.","weak":"Messy."}],"schemaVersion":1,"signature":{"design":{"className":"Tally","constructor":[],"methods":[{"name":"add","params":[{"name":"x","type":"int"}],"returns":"void"},{"name":"count","params":[{"name":"x","type":"int"}],"returns":"int"}]},"kind":"design"},"solutionLadder":[{"commonBugs":[],"id":"hash_map","idea":"Count per value.","keyInsight":"Only counts matter.","name":"Count in a map","optimal":true,"referencePython":"class Tally:\n    pass","spaceComplexity":"O(k)","timeComplexity":"O(1)"},{"commonBugs":["Off by one."],"id":"scan","idea":"Scan a list.","keyInsight":"Store all.","name":"Keep a list","optimal":false,"referencePython":null,"spaceComplexity":"O(n)","timeComplexity":"O(n)"}],"statement":"Implement `Tally`.","teaching":{"intuition":"Store every value, then count on demand.","prerequisites":["hash maps"]},"tests":[{"args":[["Tally","add","add","count"],[[],[5],[5],[5]]],"category":"basic","expected":[null,null,null,2],"id":"example-1","note":null,"visible":true},{"args":[["Tally","count"],[[],[1]]],"category":"edge","expected":[null,0],"id":"example-2","note":"never added","visible":true}],"timePlan":{"approach":9,"clarify":4,"coding":18,"followUps":4,"intro":2,"testing":6,"wrapUp":2},"title":"Tally","topics":["design"],"vocabulary":["tally"],"wrongApproaches":[]},"largeTests":[{"generatorPython":"def generate():\n    return [['Tally'], [[]]]","id":"many-adds","note":"10^4 adds"}],"wrongApproachChecks":[]}""""";
}

internal static class FixturesExtensions
{
    extension(LocalCodeRunner.ConfigurationType)
    {
        /// The runner for a test that expects code to pass: limits far above what the code needs, so a busy PC never turns a correct
        /// run into a timeout (the runner project's tests do the same). A test about a limit makes a runner with the app's own.
        public static LocalCodeRunner.ConfigurationType ForTests(
            TimeSpan? perTestTimeout = null, TimeSpan? totalTimeout = null, bool sandbox = true, string? workDirectory = null, string? cacheDirectory = null) =>
            new()
            {
                PerTestTimeout = perTestTimeout ?? TimeSpan.FromSeconds(120),
                TotalTimeout = totalTimeout ?? TimeSpan.FromSeconds(600),
                CompileTimeout = TimeSpan.FromSeconds(600),
                Sandbox = sandbox,
                WorkDirectory = workDirectory ?? TestCaches.Runs,
                CacheDirectory = cacheDirectory ?? TestCaches.CppRuntime,
            };
    }
}

/// The runner's caches (the C++ runtime, the Java recorder) for this test process alone, removed when it ends. A folder shared by
/// every test run on the machine was shared by two runs at once: one run's Java recorder, built from other harness files, cleared the
/// other's out from under it ("No class named Solution", 28 Nov).
internal static class TestCaches
{
    public static readonly string Directory = Make();

    private static string Make()
    {
        var path = Path.Combine(Path.GetTempPath(), $"opengrind-test-caches-{Guid.NewGuid().ToString().ToUpperInvariant()}");
        System.IO.Directory.CreateDirectory(path);
        AppDomain.CurrentDomain.ProcessExit += (_, _) =>
        {
            try { System.IO.Directory.Delete(path, recursive: true); } catch { }
        };
        return path;
    }

    /// Where one run's work folders go: this process's own.
    public static readonly string Runs = Path.Combine(Directory, "runs");
    public static readonly string CppRuntime = Path.Combine(Directory, "cpp-runtime");
}
