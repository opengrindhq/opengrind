using OpenGrind.Core;
using OpenGrind.Runner;

namespace OpenGrind.Dossier.Tests;

/// The editor's language can change mid-interview, so every bundled problem has to run in
/// every language, not only the one its reference solution is written in (Python). Each
/// problem's tests are run here against a correct solution in C++, Java and JavaScript,
/// written against the starter code's signature, and against the dossier's own Python.
/// A language whose toolchain isn't installed is skipped, as in the runner's own tests.
public class BundledLanguagesTests
{
    internal static readonly LocalCodeRunner Runner = new(LocalCodeRunner.ConfigurationType.ForTests());

    /// The hand-made questions have hand-written solutions in every language (`Solutions` below). The generated
    /// ones are verified in all four languages by CI (jobs/verify), so here they run in Python only: their reference
    /// solution is in the dossier, and running it through the app's own runner and comparison is what catches a
    /// question the app judges differently from CI.
    internal static List<ProblemDossier> WithSolutionsHere()
    {
        var library = BuiltCatalog.Library();
        return library.List().Problems.Where(p => Solutions.ContainsKey(p.Id)).Select(p => library.Load(p.Id)).ToList();
    }

    /// The questions whose Python reference runs here: the hand-made ones, and a fixed sample of the generated ones (every 80th by id,
    /// about 50). All of them, some 3,900 processes, took 41 minutes of a loaded run (28 Nov); jobs/verify runs every one in every
    /// language, and `jobs/local/local.sh check` runs it.
    /// The sample is chosen without the hidden tests; only the questions in it are read whole.
    internal static List<ProblemDossier> PythonHere()
    {
        var all = BuiltCatalog.EachDossier(false, d => (d.Id, Sql: d.Sql is not null))
            .Where(d => !d.Sql).Select(d => d.Id).Order(StringComparer.Ordinal).ToList();
        var library = BuiltCatalog.Library();
        return all.Where((id, offset) => Solutions.ContainsKey(id) || offset % 80 == 0).Select(id => library.Load(id)).ToList();
    }

    /// every bundled problem has a solution here for every language
    [Fact]
    public void EveryProblemIsCovered()
    {
        BuiltCatalog.Need();
        var handMade = WithSolutionsHere();
        Assert.True(handMade.Count == Solutions.Count, "every hand-made question is in the catalog");
        foreach (var dossier in handMade)
        {
            foreach (var language in new[] { CodeLanguage.Cpp, CodeLanguage.Java, CodeLanguage.JavaScript })
                Assert.True(Solutions[dossier.Id].ContainsKey(language), $"{dossier.Id} in {language.DisplayName}");
        }
    }

    public static TheoryData<CodeLanguage> Languages => new(CodeLanguage.Programming);

    /// every bundled problem's tests pass in
    [Theory, MemberData(nameof(Languages))]
    public async Task TestsPass(CodeLanguage language)
    {
        BuiltCatalog.Need();
        TestInputs.Require((await Runner.AvailableLanguages()).Contains(language), language.DisplayName, $"an install of {language.DisplayName}");
        // A SQL question has no Python reference: its queries run in SQLDossierTests.
        foreach (var dossier in language == CodeLanguage.Python ? PythonHere() : WithSolutionsHere())
        {
            var code = language == CodeLanguage.Python
                ? dossier.SolutionLadder.FirstOrDefault(s => s.Optimal)?.ReferencePython
                : Solutions.GetValueOrDefault(dossier.Id)?.GetValueOrDefault(language);
            var solution = Assert.IsType<string>(code);
            var result = await Runner.Run(solution, language, dossier, dossier.Tests);
            Assert.Equal(language, result.Language);
            Assert.True(result.Status == RunResult.StatusType.Passed, $"{dossier.Id} in {language.DisplayName}: {result.Summary} {result.Message}");
            Assert.True(result.Cases.Count == dossier.Tests.Count, $"{dossier.Id}: every test ran");
        }
    }

    // MARK: - Solutions, against each language's starter code

    internal static readonly Dictionary<string, Dictionary<CodeLanguage, string>> Solutions = new()
    {
        ["best-time-to-buy-and-sell-stock"] = new()
        {
            [CodeLanguage.Cpp] = """
                class Solution {
                public:
                    int maxProfit(vector<int>& prices) {
                        int best = 0, low = INT_MAX;
                        for (int p : prices) { low = min(low, p); best = max(best, p - low); }
                        return best;
                    }
                };
                """,
            [CodeLanguage.Java] = """
                class Solution {
                    public int maxProfit(int[] prices) {
                        int best = 0, low = Integer.MAX_VALUE;
                        for (int p : prices) { low = Math.min(low, p); best = Math.max(best, p - low); }
                        return best;
                    }
                }
                """,
            [CodeLanguage.JavaScript] = """
                function maxProfit(prices) {
                    let best = 0, low = Infinity;
                    for (const p of prices) { low = Math.min(low, p); best = Math.max(best, p - low); }
                    return best;
                }
                """,
        },
        ["coin-change"] = new()
        {
            [CodeLanguage.Cpp] = """
                class Solution {
                public:
                    int coinChange(vector<int>& coins, int amount) {
                        vector<int> best(amount + 1, INT_MAX);
                        best[0] = 0;
                        for (int a = 1; a <= amount; a++)
                            for (int c : coins)
                                if (c <= a && best[a - c] != INT_MAX) best[a] = min(best[a], best[a - c] + 1);
                        return best[amount] == INT_MAX ? -1 : best[amount];
                    }
                };
                """,
            [CodeLanguage.Java] = """
                class Solution {
                    public int coinChange(int[] coins, int amount) {
                        int[] best = new int[amount + 1];
                        java.util.Arrays.fill(best, Integer.MAX_VALUE);
                        best[0] = 0;
                        for (int a = 1; a <= amount; a++)
                            for (int c : coins)
                                if (c <= a && best[a - c] != Integer.MAX_VALUE) best[a] = Math.min(best[a], best[a - c] + 1);
                        return best[amount] == Integer.MAX_VALUE ? -1 : best[amount];
                    }
                }
                """,
            [CodeLanguage.JavaScript] = """
                function coinChange(coins, amount) {
                    const best = new Array(amount + 1).fill(Infinity);
                    best[0] = 0;
                    for (let a = 1; a <= amount; a++)
                        for (const c of coins)
                            if (c <= a) best[a] = Math.min(best[a], best[a - c] + 1);
                    return best[amount] === Infinity ? -1 : best[amount];
                }
                """,
        },
        ["coin-change-ii"] = new()
        {
            [CodeLanguage.Cpp] = """
                class Solution {
                public:
                    int change(int amount, vector<int>& coins) {
                        vector<unsigned long long> ways(amount + 1, 0);
                        ways[0] = 1;
                        for (int c : coins)
                            for (int a = c; a <= amount; a++) ways[a] += ways[a - c];
                        return (int)ways[amount];
                    }
                };
                """,
            [CodeLanguage.Java] = """
                class Solution {
                    public int change(int amount, int[] coins) {
                        long[] ways = new long[amount + 1];
                        ways[0] = 1;
                        for (int c : coins)
                            for (int a = c; a <= amount; a++) ways[a] += ways[a - c];
                        return (int) ways[amount];
                    }
                }
                """,
            [CodeLanguage.JavaScript] = """
                function change(amount, coins) {
                    const ways = new Array(amount + 1).fill(0);
                    ways[0] = 1;
                    for (const c of coins)
                        for (let a = c; a <= amount; a++) ways[a] += ways[a - c];
                    return ways[amount];
                }
                """,
        },
        ["kth-largest-element-in-a-stream"] = new()
        {
            [CodeLanguage.Cpp] = """
                class KthLargest {
                    int k;
                    std::priority_queue<int, vector<int>, std::greater<int>> heap;
                public:
                    KthLargest(int k, vector<int>& nums) : k(k) {
                        for (int x : nums) add(x);
                    }

                    int add(int val) {
                        heap.push(val);
                        if ((int)heap.size() > k) heap.pop();
                        return heap.top();
                    }
                };
                """,
            [CodeLanguage.Java] = """
                class KthLargest {
                    private final int k;
                    private final java.util.PriorityQueue<Integer> heap = new java.util.PriorityQueue<>();

                    public KthLargest(int k, int[] nums) {
                        this.k = k;
                        for (int x : nums) add(x);
                    }

                    public int add(int val) {
                        heap.add(val);
                        if (heap.size() > k) heap.poll();
                        return heap.peek();
                    }
                }
                """,
            [CodeLanguage.JavaScript] = """
                class KthLargest {
                    constructor(k, nums) {
                        this.k = k;
                        this.heap = new MinPriorityQueue();
                        for (const x of nums) this.add(x);
                    }

                    add(val) {
                        this.heap.enqueue(val);
                        if (this.heap.size() > this.k) this.heap.dequeue();
                        return this.heap.front();
                    }
                }
                """,
        },
        ["trapping-rain-water"] = new()
        {
            [CodeLanguage.Cpp] = """
                class Solution {
                public:
                    int trap(vector<int>& height) {
                        int l = 0, r = (int)height.size() - 1, leftMax = 0, rightMax = 0, water = 0;
                        while (l < r) {
                            if (height[l] < height[r]) { leftMax = max(leftMax, height[l]); water += leftMax - height[l]; l++; }
                            else { rightMax = max(rightMax, height[r]); water += rightMax - height[r]; r--; }
                        }
                        return water;
                    }
                };
                """,
            [CodeLanguage.Java] = """
                class Solution {
                    public int trap(int[] height) {
                        int l = 0, r = height.length - 1, leftMax = 0, rightMax = 0, water = 0;
                        while (l < r) {
                            if (height[l] < height[r]) { leftMax = Math.max(leftMax, height[l]); water += leftMax - height[l]; l++; }
                            else { rightMax = Math.max(rightMax, height[r]); water += rightMax - height[r]; r--; }
                        }
                        return water;
                    }
                }
                """,
            [CodeLanguage.JavaScript] = """
                function trap(height) {
                    let l = 0, r = height.length - 1, leftMax = 0, rightMax = 0, water = 0;
                    while (l < r) {
                        if (height[l] < height[r]) { leftMax = Math.max(leftMax, height[l]); water += leftMax - height[l]; l++; }
                        else { rightMax = Math.max(rightMax, height[r]); water += rightMax - height[r]; r--; }
                    }
                    return water;
                }
                """,
        },
        ["container-with-most-water"] = new()
        {
            [CodeLanguage.Cpp] = """
                class Solution {
                public:
                    int maxWater(vector<int>& heights) {
                        int l = 0, r = (int)heights.size() - 1, best = 0;
                        while (l < r) {
                            best = max(best, (r - l) * min(heights[l], heights[r]));
                            if (heights[l] <= heights[r]) l++; else r--;
                        }
                        return best;
                    }
                };
                """,
            [CodeLanguage.Java] = """
                class Solution {
                    public int maxWater(int[] heights) {
                        int l = 0, r = heights.length - 1, best = 0;
                        while (l < r) {
                            best = Math.max(best, (r - l) * Math.min(heights[l], heights[r]));
                            if (heights[l] <= heights[r]) l++; else r--;
                        }
                        return best;
                    }
                }
                """,
            [CodeLanguage.JavaScript] = """
                function maxWater(heights) {
                    let l = 0, r = heights.length - 1, best = 0;
                    while (l < r) {
                        best = Math.max(best, (r - l) * Math.min(heights[l], heights[r]));
                        if (heights[l] <= heights[r]) l++; else r--;
                    }
                    return best;
                }
                """,
        },
    };
}
