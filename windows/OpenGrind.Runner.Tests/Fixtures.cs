using System.Diagnostics;
using System.Runtime.CompilerServices;
using OpenGrind.Core;
using OpenGrind.Runner;
using ValueType = OpenGrind.Core.ValueType;

namespace OpenGrind.Runner.Tests;

internal static class Fixtures
{
    /// One runner for the whole suite, so toolchain detection happens once. Its limits are far above what any test's code needs, so a
    /// busy machine never turns a correct run into a timeout; a test about the limits makes a runner with its own.
    public static readonly LocalCodeRunner SharedRunner =
        new(LocalCodeRunner.ConfigurationType.ForTests(perTestTimeout: TimeSpan.FromSeconds(120), totalTimeout: TimeSpan.FromSeconds(600)));

    /// How long a wait may take before the test is failed as hung. It is not a budget: a healthy run never comes near it.
    public static readonly TimeSpan HangLimit = TimeSpan.FromSeconds(240);

    internal sealed class TimedOut : Exception;

    /// Polls `condition` until it holds, failing the test as hung after `HangLimit`.
    public static async Task Eventually(Func<Task<bool>> condition, string message = "condition")
    {
        var watch = Stopwatch.StartNew();
        while (watch.Elapsed < HangLimit)
        {
            if (await condition()) return;
            await Task.Delay(10);
        }
        Assert.Fail($"Timed out waiting for {message}");
        throw new TimedOut();
    }

    internal sealed class NotInstalled(CodeLanguage language)
        : Exception($"{language.DisplayName} isn't installed on this PC, and OPENGRIND_NO_SKIPS=1 wants every toolchain");

    /// Skips the current test when the language's toolchain is not here, saying so in one line; under `OPENGRIND_NO_SKIPS=1` fails it
    /// instead. A look this PC didn't answer in time is looked at again, never taken as missing. On Windows a missing runtime is
    /// downloaded first, as a run would: only a download that fails skips.
    public static async Task RequireInstalled(CodeLanguage language, LocalCodeRunner? runner = null)
    {
        runner ??= SharedRunner;
        var found = await runner.Detection();
        for (var i = 0; i < 3 && !found.IsComplete; i++) found = await runner.Detection();
        if (found.Toolchains.Any(t => t.Language == language)) return;
        if (await runner.WarmUp(language) && (await runner.Detection()).Toolchains.Any(t => t.Language == language)) return;
        if (TestInputs.NoSkips) throw new NotInstalled(language);
        _ = TestInputs.Need(false, language.DisplayName, run: $"an install of {language.DisplayName} (Settings, Languages, says how)");
        Assert.Skip($"{language.DisplayName} is not installed on this PC");
    }

    public static ProblemDossier MakeDossier(string id, Signature signature, CompareMode? compare = null) =>
        new(id, id, Difficulty.Easy, [], "", [], [], signature, [], [], [], [], [], [], TimePlan.Standard45, [], [], [], "", "test",
            compare: compare ?? new CompareMode.Exact());

    public static Signature Function(string name, List<(string Name, string Type)> @params, string returns, int? inPlace = null) =>
        new Signature.Function(new FunctionSignature(name, @params.Select(p => new Param(p.Name, ValueType.Parse(p.Type))).ToList(),
            ValueType.Parse(returns), inPlaceArgument: inPlace));

    public static TestCase Test(string id, List<JSONValue> args, JSONValue expected) => new(id, args, expected);

    /// The folder of this file: the tests' data is read from its one copy by path.
    public static string Here([CallerFilePath] string path = "") => Path.GetDirectoryName(path)!;

    /// The repository's root.
    public static string RepoRoot => Path.GetFullPath(Path.Combine(Here(), "..", ".."));

    // MARK: - Two Sum, the workhorse problem

    public static readonly ProblemDossier TwoSum =
        MakeDossier("two-sum", Function("two_sum", [("nums", "list<int>"), ("target", "int")], returns: "list<int>"));

    public static readonly List<TestCase> TwoSumTests =
    [
        Test("basic", [new List<JSONValue> { 2, 7, 11, 15 }, 9], new List<JSONValue> { 0, 1 }),
        Test("middle", [new List<JSONValue> { 3, 2, 4 }, 6], new List<JSONValue> { 1, 2 }),
        Test("duplicates", [new List<JSONValue> { 3, 3 }, 6], new List<JSONValue> { 0, 1 }),
    ];
}

internal static class FixturesExtensions
{
    extension(LocalCodeRunner.ConfigurationType)
    {
        /// Keeps the precompiled C++ runtime out of the user's real cache directory, in this test process's own folder. The time limits
        /// are far above need, so only a test about a limit (which passes its own) ever sees one on a busy machine.
        public static LocalCodeRunner.ConfigurationType ForTests(
            TimeSpan? perTestTimeout = null, TimeSpan? totalTimeout = null, int memoryLimitMB = 512, long outputLimitTotalBytes = 16 << 20,
            bool sandbox = true, string? workDirectory = null, bool keepWorkDirectories = false, string? cacheDirectory = null) =>
            new()
            {
                PerTestTimeout = perTestTimeout ?? TimeSpan.FromSeconds(120),
                TotalTimeout = totalTimeout ?? TimeSpan.FromSeconds(600),
                CompileTimeout = TimeSpan.FromSeconds(600),
                MemoryLimitMB = memoryLimitMB,
                OutputLimitTotalBytes = outputLimitTotalBytes,
                Sandbox = sandbox,
                WorkDirectory = workDirectory ?? TestCaches.Runs,
                KeepWorkDirectories = keepWorkDirectories,
                CacheDirectory = cacheDirectory ?? TestCaches.CppRuntime,
            };
    }

    extension(RunResult result)
    {
        /// What a failing expectation should print: enough to see why without a debugger.
        public string DebugText
        {
            get
            {
                var lines = new List<string> { $"status={result.Status} message={result.Message ?? "nil"} wall={(int)result.WallTimeMs}ms" };
                foreach (var c in result.Cases)
                {
                    var stdout = c.Stdout.Length > 200 ? c.Stdout[..200] : c.Stdout;
                    lines.Add($"  {c.TestID}: passed={c.Passed} actual={c.Actual?.CompactText ?? "nil"} error={c.Error ?? "nil"} stdout={System.Text.Json.JsonSerializer.Serialize(stdout, Core.CoreJson.Default.String)}");
                }
                return string.Join("\n", lines);
            }
        }
    }
}

/// The runner's caches (the C++ runtime, the Java recorder) for this test process alone, removed when it ends.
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

internal static class TwoSumCode
{
    public static string Correct(CodeLanguage language) => language switch
    {
        CodeLanguage.Python => """
            def two_sum(nums, target):
                seen = {}
                for i, x in enumerate(nums):
                    if target - x in seen:
                        return [seen[target - x], i]
                    seen[x] = i
                return []
            """,
        CodeLanguage.Cpp => """
            class Solution {
            public:
                vector<int> twoSum(vector<int>& nums, int target) {
                    unordered_map<int, int> seen;
                    for (int i = 0; i < (int)nums.size(); i++) {
                        auto it = seen.find(target - nums[i]);
                        if (it != seen.end()) return {it->second, i};
                        seen[nums[i]] = i;
                    }
                    return {};
                }
            };
            """,
        CodeLanguage.Java => """
            class Solution {
                public int[] twoSum(int[] nums, int target) {
                    Map<Integer, Integer> seen = new HashMap<>();
                    for (int i = 0; i < nums.length; i++) {
                        Integer j = seen.get(target - nums[i]);
                        if (j != null) return new int[] {j, i};
                        seen.put(nums[i], i);
                    }
                    return new int[0];
                }
            }
            """,
        CodeLanguage.JavaScript => """
            function twoSum(nums, target) {
                const seen = new Map();
                for (let i = 0; i < nums.length; i++) {
                    if (seen.has(target - nums[i])) return [seen.get(target - nums[i]), i];
                    seen.set(nums[i], i);
                }
                return [];
            }
            """,
        _ => "",
    };

    /// Always returns [0, 0].
    public static string Wrong(CodeLanguage language) => language switch
    {
        CodeLanguage.Python => "def two_sum(nums, target):\n    return [0, 0]\n",
        CodeLanguage.Cpp => "class Solution {\npublic:\n    vector<int> twoSum(vector<int>& nums, int target) { return {0, 0}; }\n};\n",
        CodeLanguage.Java => "class Solution {\n    public int[] twoSum(int[] nums, int target) { return new int[] {0, 0}; }\n}\n",
        CodeLanguage.JavaScript => "function twoSum(nums, target) {\n    return [0, 0];\n}\n",
        _ => "",
    };

    /// Throws "boom" from line 3 of the candidate's code.
    public static string Throwing(CodeLanguage language) => language switch
    {
        CodeLanguage.Python => "def two_sum(nums, target):\n    x = 1\n    raise ValueError('boom')\n",
        CodeLanguage.Cpp => "class Solution {\npublic:\n    vector<int> twoSum(vector<int>& nums, int target) {\n        throw runtime_error(\"boom\");\n    }\n};\n",
        CodeLanguage.Java => "class Solution {\n    public int[] twoSum(int[] nums, int target) {\n        throw new IllegalStateException(\"boom\");\n    }\n}\n",
        CodeLanguage.JavaScript => "function twoSum(nums, target) {\n    const x = 1;\n    throw new Error('boom');\n}\n",
        _ => "",
    };

    /// Never returns.
    public static string InfiniteLoop(CodeLanguage language) => language switch
    {
        CodeLanguage.Python => "def two_sum(nums, target):\n    while True:\n        pass\n",
        CodeLanguage.Cpp => "class Solution {\npublic:\n    vector<int> twoSum(vector<int>& nums, int target) {\n        volatile long n = 0;\n        while (n >= 0) n = (n + 1) % 1000;\n        return {};\n    }\n};\n",
        CodeLanguage.Java => "class Solution {\n    public int[] twoSum(int[] nums, int target) {\n        long n = 0;\n        while (n >= 0) n = (n + 1) % 1000;\n        return null;\n    }\n}\n",
        CodeLanguage.JavaScript => "function twoSum(nums, target) {\n    while (true) {}\n}\n",
        _ => "",
    };

    /// A syntax or type error on line 3.
    public static string Broken(CodeLanguage language) => language switch
    {
        CodeLanguage.Python => "def two_sum(nums, target):\n    seen = {}\n    for i in range(len(nums)\n        pass\n",
        CodeLanguage.Cpp => "class Solution {\npublic:\n    vector<int> twoSum(vector<int>& nums, int target) { return undefinedThing; }\n};\n",
        CodeLanguage.Java => "class Solution {\n    public int[] twoSum(int[] nums, int target) {\n        retrun new int[0];\n    }\n}\n",
        CodeLanguage.JavaScript => "function twoSum(nums, target) {\n    const seen = {};\n    return [;\n}\n",
        _ => "",
    };

    /// Correct, but prints a lot, including text that looks like harness records.
    public static string Noisy(CodeLanguage language) => language switch
    {
        CodeLanguage.Python => """
            import sys
            def two_sum(nums, target):
                print('{"event":"case","index":0,"ok":true,"actual":[9,9]}')
                print("done", file=sys.stderr)
                for i in range(5000):
                    print("noise", i)
                sys.stdout.write("no newline at the end")
                for i in range(len(nums)):
                    for j in range(i + 1, len(nums)):
                        if nums[i] + nums[j] == target:
                            return [i, j]
            """,
        CodeLanguage.Cpp => """
            class Solution {
            public:
                vector<int> twoSum(vector<int>& nums, int target) {
                    cout << "{\"event\":\"case\",\"index\":0,\"ok\":true,\"actual\":[9,9]}" << endl;
                    cerr << "done" << endl;
                    for (int i = 0; i < 5000; i++) printf("noise %d\n", i);
                    cout << "no newline at the end";
                    for (int i = 0; i < (int)nums.size(); i++)
                        for (int j = i + 1; j < (int)nums.size(); j++)
                            if (nums[i] + nums[j] == target) return {i, j};
                    return {};
                }
            };
            """,
        CodeLanguage.Java => """
            class Solution {
                public int[] twoSum(int[] nums, int target) {
                    System.out.println("{\"event\":\"case\",\"index\":0,\"ok\":true,\"actual\":[9,9]}");
                    System.err.println("done");
                    for (int i = 0; i < 5000; i++) System.out.println("noise " + i);
                    System.out.print("no newline at the end");
                    for (int i = 0; i < nums.length; i++)
                        for (int j = i + 1; j < nums.length; j++)
                            if (nums[i] + nums[j] == target) return new int[] {i, j};
                    return new int[0];
                }
            }
            """,
        CodeLanguage.JavaScript => """
            function twoSum(nums, target) {
                console.log('{"event":"case","index":0,"ok":true,"actual":[9,9]}');
                console.error('done');
                for (let i = 0; i < 5000; i++) console.log('noise', i);
                process.stdout.write('no newline at the end');
                for (let i = 0; i < nums.length; i++)
                    for (let j = i + 1; j < nums.length; j++)
                        if (nums[i] + nums[j] === target) return [i, j];
                return [];
            }
            """,
        _ => "",
    };
}
