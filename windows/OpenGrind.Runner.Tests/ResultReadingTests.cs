using System.Text;
using OpenGrind.Core;
using OpenGrind.Runner;
using ValueType = OpenGrind.Core.ValueType;

namespace OpenGrind.Runner.Tests;

/// Whatever the candidate's code returns or prints, a test's result must reach the runner: a result line it couldn't read used to
/// vanish, and the run said "The runner failed".
public class ResultReadingTests
{
    public static TheoryData<CodeLanguage> Languages => new(CodeLanguage.Programming);

    private static JSONValue L(params JSONValue[] items) => new List<JSONValue>(items);

    private static HarnessRecord? Read(string line) => ResultsLog.Record(Encoding.UTF8.GetBytes(line));

    private static HarnessRecord? Read(byte[] bytes) => ResultsLog.Record(bytes);

    [Fact]
    public void BytesThatAreNotUTF8BecomeReplacementCharacters()
    {
        // C++ output cut inside "→" (E2 86 92) at the capture limit, then a stray byte.
        byte[] line =
        [
            .. Encoding.UTF8.GetBytes("{\"event\":\"case\",\"index\":1,\"ok\":true,\"actual\":[0,1],\"stdout\":\"ab"), 0xE2, 0x86,
            .. Encoding.UTF8.GetBytes("\",\"truncated\":true}"),
        ];
        var record = Assert.IsType<HarnessRecord>(Read(line));
        Assert.True(record.Index == 1 && record.Ok == true);
        Assert.Equal("ab�", record.Stdout);
        byte[] stray = [.. Encoding.UTF8.GetBytes("{\"event\":\"case\",\"index\":0,\"ok\":true,\"actual\":\""), 0xC8, .. Encoding.UTF8.GetBytes("\"}")];
        Assert.Equal<JSONValue?>("�", Read(stray)?.Actual);
    }

    [Fact]
    public void LoneSurrogateEscapesBecomeReplacementCharacters()
    {
        // A reversed "a😀" from JavaScript or Java: the pair's halves in the wrong order.
        var record = Assert.IsType<HarnessRecord>(Read("""{"event":"case","index":2,"ok":true,"actual":"\ude00\ud83da"}"""));
        Assert.Equal<JSONValue?>("��a", record.Actual);
        // A real pair and an escaped backslash before "ud800" are left alone.
        Assert.Equal<JSONValue?>("😀 \\ud800", Read("""{"event":"case","index":0,"ok":true,"actual":"😀 \\ud800"}""")?.Actual);
        Assert.Equal("\"\\\\�\"", ResultsLog.ReplacingLoneSurrogateEscapes("\"\\\\\\ud800\""));
    }

    [Fact]
    public async Task ADeeplyNestedReturnedValueIsReadOnATaskSizedStack()
    {
        // A parser returning 300 levels of nesting: the line is decoded where the runner decodes it.
        const int depth = 300;
        var value = new string('[', depth) + "1" + new string(']', depth);
        var line = Encoding.UTF8.GetBytes("{\"event\":\"case\",\"index\":4,\"ok\":true,\"actual\":" + value + ",\"stdout\":\"\"}");
        var done = new TaskCompletionSource<HarnessRecord?>();
        var thread = new Thread(() =>
        {
            try { done.SetResult(ResultsLog.Record(line)); } catch (Exception error) { done.SetException(error); }
        }, maxStackSize: 512 << 10);
        thread.Start();
        var record = await done.Task;
        JSONValue expected = 1;
        for (var i = 0; i < depth; i++) expected = L(expected);
        var read = Assert.IsType<HarnessRecord>(record);
        Assert.True(read.Ok == true && read.Actual == expected);
    }

    /// The reason text is the decoder's own and differs from the Mac's; what is stable is that the test, not the run, fails, with
    /// the runner's own words in front.
    [Fact]
    public void AReturnedValueThatCantBeReadFailsOnlyItsTest()
    {
        // Past Double's range: the decoder can't hold it.
        var huge = Assert.IsType<HarnessRecord>(Read("{\"event\":\"case\",\"index\":3,\"ok\":true,\"actual\":2" + new string('0', 320) + ",\"stdout\":\"\"}"));
        Assert.True(huge.Event == HarnessRecord.EventType.Case && huge.Index == 3 && huge.Ok == false && huge.Kind == "exception");
        Assert.True(huge.Error?.StartsWith("The runner couldn't read the returned value", StringComparison.Ordinal) == true, huge.Error ?? "null");
        // Nested past the decoder's limit (512 levels): the index survives, because the header is read apart from the value.
        var deep = new string('[', 600) + new string(']', 600);
        var nested = Assert.IsType<HarnessRecord>(Read("{\"event\":\"case\",\"index\":4,\"ok\":true,\"actual\":" + deep + "}"));
        Assert.True(nested.Index == 4 && nested.Ok == false);
        Assert.True(nested.Error?.Contains("nested", StringComparison.Ordinal) == true, nested.Error ?? "null");
        // Not a case record: nothing to attribute it to.
        Assert.Null(Read("not json"));
    }

    // MARK: - End to end

    private static readonly ProblemDossier ReverseText = Fixtures.MakeDossier("reverse-text", Fixtures.Function("reverse_text", [("s", "string")], returns: "string"));

    /// Reverses UTF-16 units (Java, JavaScript) or bytes (C++); Python reverses characters.
    private static string NaiveReverse(CodeLanguage language) => language switch
    {
        CodeLanguage.Python => "def reverse_text(s):\n    return s[::-1]\n",
        CodeLanguage.Cpp => "class Solution {\npublic:\n    string reverseText(string s) { reverse(s.begin(), s.end()); return s; }\n};\n",
        CodeLanguage.Java =>
            """
            class Solution {
                public String reverseText(String s) {
                    StringBuilder out = new StringBuilder();
                    for (int i = s.length() - 1; i >= 0; i--) out.append(s.charAt(i));
                    return out.toString();
                }
            }
            """,
        CodeLanguage.JavaScript => "function reverseText(s) {\n    return s.split('').reverse().join('');\n}\n",
        _ => "",
    };

    [Theory, MemberData(nameof(Languages))]
    public async Task ABrokenStringIsAWrongAnswerNotARunnerFailure(CodeLanguage language)
    {
        await Fixtures.RequireInstalled(language);
        List<TestCase> tests = [Fixtures.Test("ascii", ["abc"], "cba"), Fixtures.Test("emoji", ["a😀"], "😀a")];
        var result = await Fixtures.SharedRunner.Run(NaiveReverse(language), language, ReverseText, tests);
        Assert.True(result.Cases.Count == 2, result.DebugText);
        Assert.True(result.Cases.First().Passed, result.DebugText);
        Assert.True(result.Cases.All(c => c.Error is null), result.DebugText);
        if (language == CodeLanguage.Python)
        {
            Assert.True(result.Status == RunResult.StatusType.Passed, result.DebugText);
        }
        else
        {
            Assert.True(result.Status == RunResult.StatusType.Failed, result.DebugText);
            Assert.True(result.Cases.Last().Actual?.StringValue?.Contains('�') == true, result.DebugText);
        }
    }

    [Theory, MemberData(nameof(Languages))]
    public async Task OutputCutInsideACharacterKeepsTheResult(CodeLanguage language)
    {
        await Fixtures.RequireInstalled(language);
        // "a" then 4-byte (2-unit) characters, so the 8192 cap lands inside one in C++, Java and JavaScript.
        var code = language switch
        {
            CodeLanguage.Python => "def reverse_text(s):\n    print('a' + '🔥' * 9000)\n    return s[::-1]\n",
            CodeLanguage.Cpp => "class Solution {\npublic:\n    string reverseText(string s) {\n        cout << 'a';\n        for (int i = 0; i < 5000; i++) cout << \"🔥\";\n        reverse(s.begin(), s.end());\n        return s;\n    }\n};\n",
            CodeLanguage.Java => "class Solution {\n    public String reverseText(String s) {\n        System.out.print(\"a\" + \"🔥\".repeat(5000));\n        return new StringBuilder(s).reverse().toString();\n    }\n}\n",
            CodeLanguage.JavaScript => "function reverseText(s) {\n    console.log('a' + '🔥'.repeat(5000));\n    return s.split('').reverse().join('');\n}\n",
            _ => "",
        };
        var result = await Fixtures.SharedRunner.Run(code, language, ReverseText, [Fixtures.Test("t", ["abc"], "cba"), Fixtures.Test("u", ["xy"], "yx")]);
        Assert.True(result.Status == RunResult.StatusType.Passed, result.DebugText);
        var stdout = result.Cases.First().Stdout;
        var tail = stdout[^Math.Min(40, stdout.Length)..];
        Assert.True(stdout.StartsWith("a🔥🔥", StringComparison.Ordinal) && stdout.EndsWith("[output truncated]", StringComparison.Ordinal), tail);
        // Capped by characters (Python) or kept off a pair's halves (JavaScript), the cut is clean;
        // byte caps (C++, Java) leave one replacement character.
        if (language is CodeLanguage.Python or CodeLanguage.JavaScript) Assert.False(stdout.Contains('�'), tail);
    }

    [Fact]
    public async Task AnInternalErrorSaysWhatItWas()
    {
        await Fixtures.RequireInstalled(CodeLanguage.Python);
        var result = await Fixtures.SharedRunner.Run(TwoSumCode.Correct(CodeLanguage.Python), CodeLanguage.Python, Fixtures.TwoSum,
            [Fixtures.Test("one-argument", [L(2, 7)], L(0, 1))]);
        Assert.True(result.Status == RunResult.StatusType.InternalError, result.DebugText);
        Assert.True(result.Message == "test has 1 arguments but the signature has 2", result.DebugText);
    }

    // MARK: - Python specifics

    /// Climbing stairs with the "modulo 10^9 + 7" forgotten: a wrong answer that grows huge.
    private static readonly ProblemDossier ClimbStairs =
        Fixtures.MakeDossier("climb-stairs", Fixtures.Function("count_ways", [("n", "int")], returns: "int"));

    [Fact]
    public async Task PythonIntegersOfAnySizeAreWrongAnswers()
    {
        await Fixtures.RequireInstalled(CodeLanguage.Python);
        var code = "def count_ways(n):\n    a, b = 1, 1\n    for _ in range(n):\n        a, b = b, a + b\n    return a\n";
        List<TestCase> tests =
        [
            Fixtures.Test("small", [10], 89),
            Fixtures.Test("209-digits", [1000], 107_579_939),  // fits a double
            Fixtures.Test("1463-digits", [7000], 663_811_256),  // past a double: the decoder couldn't read it
            Fixtures.Test("6270-digits", [30000], 992_473_682),  // past Python's 4300-digit str() limit
        ];
        var result = await Fixtures.SharedRunner.Run(code, CodeLanguage.Python, ClimbStairs, tests);
        Assert.True(result.Status == RunResult.StatusType.Failed, result.DebugText);
        Assert.True(result.Cases.Count == 4, result.DebugText);
        Assert.True(result.Cases.Select(c => c.Passed).SequenceEqual([true, false, false, false]), result.DebugText);
        Assert.True(result.Cases.All(c => c.Error is null), result.DebugText);
        Assert.True(result.Cases[1].Actual?.DoubleValue is > 1e208);
        Assert.Equal<JSONValue?>("<an integer with 1463 digits>", result.Cases[2].Actual);
        Assert.True(result.Cases[3].Actual?.StringValue?.EndsWith(" digits>", StringComparison.Ordinal) == true);
    }

    [Fact]
    public async Task PythonPrintingALoneSurrogateKeepsTheRun()
    {
        await Fixtures.RequireInstalled(CodeLanguage.Python);
        var code = "def count_ways(n):\n    print('\\ud800', chr(0xDC00))\n    return n\n";
        var result = await Fixtures.SharedRunner.Run(code, CodeLanguage.Python, ClimbStairs, [Fixtures.Test("a", [1], 1), Fixtures.Test("b", [2], 2)]);
        Assert.True(result.Status == RunResult.StatusType.Passed, result.DebugText);
        Assert.Equal("� �\n", result.Cases.First().Stdout);
    }

    [Fact]
    public async Task PythonStdoutBufferIsCapturedLikePrint()
    {
        await Fixtures.RequireInstalled(CodeLanguage.Python);
        var code = """
            import sys
            out = sys.stdout.buffer
            def count_ways(n):
                out.write(b"debug \xe2\x86")
                sys.stdout.buffer.write(b"\x92 " + sys.stdout.encoding.encode() + b"\n")
                sys.stdout.buffer.flush()
                return n
            """;
        var result = await Fixtures.SharedRunner.Run(code, CodeLanguage.Python, ClimbStairs, [Fixtures.Test("a", [1], 1), Fixtures.Test("b", [2], 2)]);
        Assert.True(result.Status == RunResult.StatusType.Passed, result.DebugText);
        // The character split across two writes comes out whole.
        Assert.True(result.Cases.Select(c => c.Stdout).SequenceEqual(["debug → utf-8\n", "debug → utf-8\n"]), result.DebugText);
    }

    // MARK: - Java specifics

    [Fact]
    public async Task JavaNestedListNodeLeavesTheHarnessItsOwn()
    {
        await Fixtures.RequireInstalled(CodeLanguage.Java);
        var code = """
            class LRUCache {
                class ListNode {
                    int key, val;
                    ListNode prev, next;
                    ListNode(int key, int val) { this.key = key; this.val = val; }
                }
                private final int capacity;
                private final Map<Integer, ListNode> nodes = new HashMap<>();
                private final ListNode head = new ListNode(0, 0), tail = new ListNode(0, 0);
                public LRUCache(int capacity) { this.capacity = capacity; head.next = tail; tail.prev = head; }
                private void unlink(ListNode n) { n.prev.next = n.next; n.next.prev = n.prev; }
                private void front(ListNode n) { n.next = head.next; n.prev = head; head.next.prev = n; head.next = n; }
                public int get(int key) {
                    ListNode n = nodes.get(key);
                    if (n == null) return -1;
                    unlink(n); front(n);
                    return n.val;
                }
                public void put(int key, int value) {
                    ListNode n = nodes.get(key);
                    if (n != null) { n.val = value; unlink(n); front(n); return; }
                    if (nodes.size() == capacity) { ListNode last = tail.prev; unlink(last); nodes.remove(last.key); }
                    n = new ListNode(key, value); nodes.put(key, n); front(n);
                }
            }
            """;
        var signature = new Signature.Design(new DesignSignature(
            "LRUCache", [new Param("capacity", new ValueType.Int())],
            [
                new DesignSignature.Method("get", [new Param("key", new ValueType.Int())], new ValueType.Int()),
                new DesignSignature.Method("put", [new Param("key", new ValueType.Int()), new Param("value", new ValueType.Int())], new ValueType.Void()),
            ]));
        JSONValue ops = L("LRUCache", "put", "put", "get", "put", "get", "put", "get", "get", "get");
        JSONValue args = L(L(2), L(1, 1), L(2, 2), L(1), L(3, 3), L(2), L(4, 4), L(1), L(3), L(4));
        JSONValue expected = L(JSONValue.NullValue, JSONValue.NullValue, JSONValue.NullValue, 1, JSONValue.NullValue, -1, JSONValue.NullValue, -1, 3, 4);
        var result = await Fixtures.SharedRunner.Run(code, CodeLanguage.Java, Fixtures.MakeDossier("lru", signature), [Fixtures.Test("example", [ops, args], expected)]);
        Assert.True(result.Status == RunResult.StatusType.Passed, result.DebugText);
    }
}
