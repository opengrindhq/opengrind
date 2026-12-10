using System.Text;
using OpenGrind.Core;
using OpenGrind.Runner;

namespace OpenGrind.Runner.Tests;

/// The behaviours every language must share, run against each installed toolchain.
public class RunnerBehaviourTests
{
    public static TheoryData<CodeLanguage> Languages => new(CodeLanguage.Programming);

    private static JSONValue L(params JSONValue[] items) => new List<JSONValue>(items);

    [Theory, MemberData(nameof(Languages))]
    public async Task CorrectSolutionPasses(CodeLanguage language)
    {
        await Fixtures.RequireInstalled(language);
        var result = await Fixtures.SharedRunner.Run(TwoSumCode.Correct(language), language, Fixtures.TwoSum, Fixtures.TwoSumTests);
        Assert.True(result.Status == RunResult.StatusType.Passed, result.DebugText);
        Assert.Equal(3, result.PassedCount);
        Assert.Equal(new List<JSONValue?> { L(0, 1), L(1, 2), L(0, 1) }, result.Cases.Select(c => c.Actual).ToList());
        Assert.True(result.Cases.All(c => c.TimeMs >= 0 && c.Error is null));
        Assert.Equal(language, result.Language);
    }

    [Theory, MemberData(nameof(Languages))]
    public async Task WrongAnswerFailsWithTheActualValue(CodeLanguage language)
    {
        await Fixtures.RequireInstalled(language);
        var result = await Fixtures.SharedRunner.Run(TwoSumCode.Wrong(language), language, Fixtures.TwoSum, Fixtures.TwoSumTests);
        Assert.True(result.Status == RunResult.StatusType.Failed, result.DebugText);
        Assert.Equal(0, result.PassedCount);
        Assert.Equal(L(0, 0), result.Cases.First().Actual);
        Assert.Null(result.Cases.First().Error);
        Assert.Contains("expected [0,1] got [0,0]", result.Summary);
    }

    [Theory, MemberData(nameof(Languages))]
    public async Task ExceptionIsARuntimeErrorWithItsMessage(CodeLanguage language)
    {
        await Fixtures.RequireInstalled(language);
        var result = await Fixtures.SharedRunner.Run(TwoSumCode.Throwing(language), language, Fixtures.TwoSum, Fixtures.TwoSumTests);
        Assert.True(result.Status == RunResult.StatusType.RuntimeError, result.DebugText);
        var error = Assert.IsType<string>(result.Cases.First().Error);
        var expected = language switch
        {
            CodeLanguage.Python => "ValueError: boom (line 3)",
            CodeLanguage.Cpp => "std::runtime_error: boom",
            CodeLanguage.Java => "IllegalStateException: boom (line 3)",
            CodeLanguage.JavaScript => "Error: boom (line 3)",
            _ => "",
        };
        Assert.Equal(expected, error);
        // Every test ran: an exception doesn't stop the run.
        Assert.True(result.Cases.Count == 3 && result.Cases.All(c => c.Error == expected));
    }

    [Theory, MemberData(nameof(Languages))]
    public async Task InfiniteLoopTimesOutWithinTheLimit(CodeLanguage language)
    {
        await Fixtures.RequireInstalled(language);
        var runner = new LocalCodeRunner(LocalCodeRunner.ConfigurationType.ForTests(perTestTimeout: TimeSpan.FromSeconds(1), totalTimeout: TimeSpan.FromSeconds(20)));
        var result = await runner.Run(TwoSumCode.InfiniteLoop(language), language, Fixtures.TwoSum, Fixtures.TwoSumTests);
        Assert.True(result.Status == RunResult.StatusType.Timeout, result.DebugText);
        Assert.True(result.Cases.First().Error?.StartsWith("Timed out", StringComparison.Ordinal) == true);
        // The rest are not run: an infinite loop usually hits every test.
        Assert.True(result.Cases.Skip(1).All(c => c.Error?.StartsWith("Not run", StringComparison.Ordinal) == true));
        Assert.True(result.Cases.First().Status == CaseResult.OutcomeType.Timeout && result.Cases.Skip(1).All(c => c.Status == CaseResult.OutcomeType.NotRun));
        // 1 s per test, plus compiling and starting the runtime on a busy machine.
        Budgets.WithinBudget(result.WallTimeMs < 1000 + 6000, result.DebugText);
        Assert.StartsWith("Timed out after", result.Summary);
    }

    [Theory, MemberData(nameof(Languages))]
    public async Task CompileErrorPointsAtTheCandidatesLine(CodeLanguage language)
    {
        await Fixtures.RequireInstalled(language);
        var result = await Fixtures.SharedRunner.Run(TwoSumCode.Broken(language), language, Fixtures.TwoSum, Fixtures.TwoSumTests);
        Assert.True(result.Status == RunResult.StatusType.CompileError, result.DebugText);
        var message = Assert.IsType<string>(result.Message);
        Assert.True(message.StartsWith("Line 3", StringComparison.Ordinal), message);
        Assert.Equal(Fixtures.TwoSumTests.Select(t => t.Id).ToList(), result.Cases.Select(c => c.TestID).ToList());
        Assert.True(result.Cases.All(c => c.Status == CaseResult.OutcomeType.NotRun));
        Assert.True(result.TestedCases.Count == 0 && result.Rejected is null);
        // No harness file names leak into what the candidate reads.
        foreach (var leaked in new[] { "main.cpp", "opengrind_runtime", "OpenGrindHarness", "harness.py", "harness.js" })
            Assert.False(message.Contains(leaked, StringComparison.Ordinal), message);
    }

    [Theory, MemberData(nameof(Languages))]
    public async Task PrintingJunkDoesNotCorruptResults(CodeLanguage language)
    {
        await Fixtures.RequireInstalled(language);
        var result = await Fixtures.SharedRunner.Run(TwoSumCode.Noisy(language), language, Fixtures.TwoSum, Fixtures.TwoSumTests);
        Assert.True(result.Status == RunResult.StatusType.Passed, result.DebugText);
        var first = result.Cases.First();
        Assert.Equal(L(0, 1), first.Actual);
        Assert.StartsWith("{\"event\":\"case\"", first.Stdout);
        Assert.Contains("done", first.Stdout);
        // 5000 lines don't fit in the 8 KB per-test capture.
        Assert.True(first.Stdout.EndsWith("[output truncated]", StringComparison.Ordinal), first.Stdout[^Math.Min(80, first.Stdout.Length)..]);
        Assert.True(Encoding.UTF8.GetByteCount(first.Stdout) < 8192 + 100);
    }

    [Theory, MemberData(nameof(Languages))]
    public async Task MissingEntryPointIsACompileError(CodeLanguage language)
    {
        await Fixtures.RequireInstalled(language);
        var code = language switch
        {
            CodeLanguage.Python => "def twoSum(nums, target):\n    return [0, 1]\n",
            CodeLanguage.Cpp => "class Solution {\npublic:\n    vector<int> two_sum(vector<int>& nums, int target) { return {0, 1}; }\n};\n",
            CodeLanguage.Java => "class Solution {\n    public int[] two_sum(int[] nums, int target) { return new int[] {0, 1}; }\n}\n",
            CodeLanguage.JavaScript => "function two_sum(nums, target) { return [0, 1]; }\n",
            _ => "",
        };
        var result = await Fixtures.SharedRunner.Run(code, language, Fixtures.TwoSum, Fixtures.TwoSumTests);
        Assert.True(result.Status == RunResult.StatusType.CompileError, result.DebugText);
        var name = language == CodeLanguage.Python ? "two_sum" : "twoSum";
        Assert.True(result.Message?.Contains(name, StringComparison.Ordinal) == true, result.Message ?? "");
    }

    /// The Mac's sandbox-exec profile is the AppContainer and the Job Object here: no network, no write outside the run directory, no
    /// child process.
    [Theory, MemberData(nameof(Languages))]
    public async Task SandboxBlocksNetworkWritesAndProcesses(CodeLanguage language)
    {
        await Fixtures.RequireInstalled(language);
        Assert.True(await Fixtures.SharedRunner.IsSandboxed(), "the AppContainer must work on this PC");
        var outside = Path.Combine(Path.GetTempPath(), $"opengrind-sandbox-probe-{RawEnum.Of(language)}-{Guid.NewGuid().ToString().ToUpperInvariant()}.txt");
        try { File.Delete(outside); } catch { }
        try
        {
            var dossier = Fixtures.MakeDossier("probe", Fixtures.Function("probe", [("path", "string")], returns: "string"));
            var result = await Fixtures.SharedRunner.Run(SandboxProbe.Code(language), language, dossier,
                [Fixtures.Test("probe", [outside], "network:denied,write:denied,spawn:denied")]);
            Assert.True(result.Status == RunResult.StatusType.Passed, result.DebugText);
            Assert.False(File.Exists(outside));
        }
        finally
        {
            try { File.Delete(outside); } catch { }
        }
    }

    [Theory, MemberData(nameof(Languages))]
    public async Task CrashInOneTestDoesNotHideTheOthers(CodeLanguage language)
    {
        await Fixtures.RequireInstalled(language);
        // Empty input crashes (C++: out-of-bounds on an empty vector; the others raise).
        var code = language switch
        {
            CodeLanguage.Python => "def first(nums):\n    return nums[0]\n",
            CodeLanguage.Cpp => "class Solution {\npublic:\n    int first(vector<int>& nums) {\n        return nums[0];\n    }\n};\n",
            CodeLanguage.Java => "class Solution {\n    public int first(int[] nums) {\n        return nums[0];\n    }\n}\n",
            CodeLanguage.JavaScript => "function first(nums) {\n    if (nums.length === 0) throw new RangeError('empty');\n    return nums[0];\n}\n",
            _ => "",
        };
        var dossier = Fixtures.MakeDossier("first", Fixtures.Function("first", [("nums", "list<int>")], returns: "int"));
        List<TestCase> tests = [Fixtures.Test("a", [L(5, 6)], 5), Fixtures.Test("empty", [L()], -1), Fixtures.Test("b", [L(7)], 7)];
        var result = await Fixtures.SharedRunner.Run(code, language, dossier, tests);
        Assert.True(result.Status == RunResult.StatusType.RuntimeError, result.DebugText);
        Assert.True(result.Cases.Select(c => c.Passed).SequenceEqual([true, false, true]), result.DebugText);
        var error = Assert.IsType<string>(result.Cases[1].Error);
        switch (language)
        {
            case CodeLanguage.Python: Assert.Equal("IndexError: list index out of range (line 2)", error); break;
            case CodeLanguage.Cpp: Assert.True(error == "Runtime error: vector[] index out of bounds", error); break;
            case CodeLanguage.Java: Assert.Equal("ArrayIndexOutOfBoundsException: Index 0 out of bounds for length 0 (line 3)", error); break;
            case CodeLanguage.JavaScript: Assert.Equal("RangeError: empty (line 2)", error); break;
        }
    }

    [Theory, MemberData(nameof(Languages))]
    public async Task DeepRecursionIsAllowed(CodeLanguage language)
    {
        await Fixtures.RequireInstalled(language);
        var code = language switch
        {
            CodeLanguage.Python => "def depth(n):\n    return 0 if n == 0 else 1 + depth(n - 1)\n",
            CodeLanguage.Cpp => "class Solution {\npublic:\n    int depth(int n) { return n == 0 ? 0 : 1 + depth(n - 1); }\n};\n",
            CodeLanguage.Java => "class Solution {\n    public int depth(int n) { return n == 0 ? 0 : 1 + depth(n - 1); }\n}\n",
            CodeLanguage.JavaScript => "function depth(n) { return n === 0 ? 0 : 1 + depth(n - 1); }\n",
            _ => "",
        };
        var dossier = Fixtures.MakeDossier("depth", Fixtures.Function("depth", [("n", "int")], returns: "int"));
        var result = await Fixtures.SharedRunner.Run(code, language, dossier, [Fixtures.Test("deep", [100_000], 100_000)]);
        Assert.True(result.Status == RunResult.StatusType.Passed, result.DebugText);
    }

    [Theory, MemberData(nameof(Languages))]
    public async Task InfiniteRecursionIsARuntimeError(CodeLanguage language)
    {
        await Fixtures.RequireInstalled(language);
        var code = language switch
        {
            CodeLanguage.Python => "def depth(n):\n    return 1 + depth(n + 1)\n",
            // Two calls, so the optimiser can't turn the recursion into a loop.
            CodeLanguage.Cpp => "class Solution {\npublic:\n    int depth(int n) { return 1 + depth(n + 1) + depth(n + 2) * 0; }\n};\n",
            CodeLanguage.Java => "class Solution {\n    public int depth(int n) { return 1 + depth(n + 1); }\n}\n",
            CodeLanguage.JavaScript => "function depth(n) { return 1 + depth(n + 1); }\n",
            _ => "",
        };
        var dossier = Fixtures.MakeDossier("depth", Fixtures.Function("depth", [("n", "int")], returns: "int"));
        var result = await Fixtures.SharedRunner.Run(code, language, dossier, [Fixtures.Test("forever", [0], 0), Fixtures.Test("again", [1], 0)]);
        Assert.True(result.Status == RunResult.StatusType.RuntimeError, result.DebugText);
        var error = Assert.IsType<string>(result.Cases.First().Error);
        switch (language)
        {
            case CodeLanguage.Python: Assert.StartsWith("RecursionError", error); break;
            case CodeLanguage.Java: Assert.StartsWith("StackOverflowError", error); break;
            case CodeLanguage.JavaScript: Assert.StartsWith("RangeError: Maximum call stack size exceeded", error); break;
            case CodeLanguage.Cpp: Assert.True(error.StartsWith("Stack overflow", StringComparison.Ordinal), error); break;
        }
        // The second test still ran after the first one crashed or threw.
        Assert.True(result.Cases.Count == 2 && result.Cases[1].Error is not null);
    }
}

/// What the Mac's probe does with `/usr/bin/true`, a socket and a write, on Windows: a connection to a public address, a write
/// outside the run directory, and starting `whoami.exe`. `denied` is reported only for the refusals the AppContainer and the Job
/// Object give (access denied, a process that doesn't run), so an offline PC can't fake a pass.
internal static class SandboxProbe
{
    public static string Code(CodeLanguage language) =>
        OperatingSystem.IsLinux() ? LinuxCode(language) : WindowsCode(language);

    private static string LinuxCode(CodeLanguage language) => language switch
    {
        CodeLanguage.Python =>
            """
            import errno, os, socket, subprocess
            def probe(path):
                try:
                    socket.create_connection(("1.1.1.1", 80), timeout=3).close()
                    net = "open"
                except OSError as e:
                    net = "denied" if e.errno in (errno.EPERM, errno.EACCES, errno.ENETUNREACH) else "error"
                try:
                    with open(path, "w") as f:
                        f.write("x")
                    write = "open"
                except OSError as e:
                    write = "denied" if e.errno in (errno.EPERM, errno.EACCES, errno.EROFS) else "error"
                try:
                    subprocess.run(["/bin/true"], check=True)
                    spawn = "open"
                except OSError as e:
                    spawn = "denied" if e.errno in (errno.EPERM, errno.EACCES) else "error"
                return f"network:{net},write:{write},spawn:{spawn}"
            """,
        CodeLanguage.Cpp =>
            """
            #include <arpa/inet.h>
            #include <cerrno>
            #include <netinet/in.h>
            #include <sys/socket.h>
            #include <unistd.h>
            class Solution {
            public:
                string probe(string path) {
                    int s = socket(AF_INET, SOCK_STREAM, 0);
                    sockaddr_in a{};
                    a.sin_family = AF_INET;
                    a.sin_port = htons(80);
                    inet_pton(AF_INET, "1.1.1.1", &a.sin_addr);
                    int r = connect(s, (sockaddr*)&a, sizeof a);
                    string out = r == 0 ? "network:open" : (errno == EPERM || errno == EACCES || errno == ENETUNREACH) ? "network:denied" : "network:error";
                    FILE* f = fopen(path.c_str(), "w");
                    out += f ? ",write:open" : (errno == EPERM || errno == EACCES || errno == EROFS) ? ",write:denied" : ",write:error";
                    if (f) fclose(f);
                    pid_t p = fork();
                    if (p == 0) _exit(0);
                    out += (p < 0 && (errno == EPERM || errno == EACCES)) ? ",spawn:denied" : ",spawn:open";
                    return out;
                }
            };
            """,
        CodeLanguage.Java =>
            """
            import java.io.*;
            import java.net.*;
            class Solution {
                public String probe(String path) {
                    String net;
                    try (Socket s = new Socket()) { s.connect(new InetSocketAddress("1.1.1.1", 80), 3000); net = "open"; }
                    catch (IOException e) {
                        String m = String.valueOf(e.getMessage());
                        net = (m.contains("unreachable") || m.contains("not permitted") || m.contains("denied")) ? "denied" : "error";
                    }
                    String write;
                    try (FileWriter w = new FileWriter(path)) { w.write("x"); write = "open"; }
                    catch (IOException e) {
                        String m = String.valueOf(e.getMessage());
                        write = (m.contains("Read-only") || m.contains("not permitted") || m.contains("denied")) ? "denied" : "error";
                    }
                    String spawn;
                    try { new ProcessBuilder("/bin/true").start().waitFor(); spawn = "open"; }
                    catch (Exception e) { spawn = "denied"; }
                    return "network:" + net + ",write:" + write + ",spawn:" + spawn;
                }
            }
            """,
        CodeLanguage.JavaScript =>
            """
            const fs = require('fs');
            const { Worker } = require('worker_threads');
            function probe(path) {
                const flag = new Int32Array(new SharedArrayBuffer(4));
                new Worker(`
                    const { workerData } = require('worker_threads');
                    const flag = new Int32Array(workerData);
                    const s = require('net').connect({ host: '1.1.1.1', port: 80 });
                    s.on('connect', () => { Atomics.store(flag, 0, 1); Atomics.notify(flag, 0); s.destroy(); });
                    s.on('error', (e) => { Atomics.store(flag, 0, e.code === 'EACCES' || e.code === 'EPERM' || e.code === 'ENETUNREACH' ? 2 : 3); Atomics.notify(flag, 0); });
                `, { eval: true, workerData: flag.buffer });
                Atomics.wait(flag, 0, 0, 4000);
                const net = ['none', 'open', 'denied', 'error'][flag[0]];
                let write;
                try { fs.writeFileSync(path, 'x'); write = 'open'; } catch (e) { write = e.code === 'EACCES' || e.code === 'EPERM' || e.code === 'EROFS' ? 'denied' : 'error'; }
                let spawn;
                try { require('child_process').execFileSync('/bin/true', { stdio: 'ignore' }); spawn = 'open'; } catch (e) { spawn = 'denied'; }
                return `network:${net},write:${write},spawn:${spawn}`;
            }
            """,
        _ => "",
    };

    private static string WindowsCode(CodeLanguage language) => language switch
    {
        CodeLanguage.Python =>
            """
            import os, socket, subprocess
            def probe(path):
                try:
                    socket.create_connection(("1.1.1.1", 80), timeout=3).close()
                    net = "open"
                except PermissionError:
                    net = "denied"
                except OSError:
                    net = "error"
                try:
                    with open(path, "w") as f:
                        f.write("x")
                    write = "open"
                except PermissionError:
                    write = "denied"
                except OSError:
                    write = "error"
                exe = os.path.join(os.environ["SystemRoot"], "System32", "whoami.exe")
                if not os.path.exists(exe):
                    spawn = "error"
                else:
                    try:
                        spawn = "open" if subprocess.run([exe], capture_output=True).returncode == 0 else "denied"
                    except OSError:
                        spawn = "denied"
                return f"network:{net},write:{write},spawn:{spawn}"
            """,
        CodeLanguage.Cpp =>
            """
            // The harness's `using namespace std` makes `byte` ambiguous in the Windows headers: they get their own name for it.
            #define WIN32_LEAN_AND_MEAN
            #define byte windows_byte
            #include <windows.h>
            #undef byte
            class Solution {
            public:
                string probe(string path) {
                    string out;
                    // Winsock is loaded by name: the build links no import library for it.
                    typedef int (WINAPI *StartupFn)(WORD, void*);
                    typedef UINT_PTR (WINAPI *SocketFn)(int, int, int);
                    typedef int (WINAPI *ConnectFn)(UINT_PTR, const void*, int);
                    typedef int (WINAPI *LastErrorFn)();
                    typedef unsigned long (WINAPI *AddrFn)(const char*);
                    typedef unsigned short (WINAPI *HtonsFn)(unsigned short);
                    HMODULE ws = LoadLibraryA("ws2_32.dll");
                    if (!ws) {
                        out = "network:error";
                    } else {
                        auto startup = (StartupFn)GetProcAddress(ws, "WSAStartup");
                        auto makeSocket = (SocketFn)GetProcAddress(ws, "socket");
                        auto connectTo = (ConnectFn)GetProcAddress(ws, "connect");
                        auto lastError = (LastErrorFn)GetProcAddress(ws, "WSAGetLastError");
                        auto address = (AddrFn)GetProcAddress(ws, "inet_addr");
                        auto port = (HtonsFn)GetProcAddress(ws, "htons");
                        char data[512];
                        startup(MAKEWORD(2, 2), data);
                        UINT_PTR s = makeSocket(2, 1, 6);
                        unsigned char to[16] = {0};
                        to[0] = 2;
                        unsigned short p = port(80);
                        memcpy(to + 2, &p, 2);
                        unsigned long a = address("1.1.1.1");
                        memcpy(to + 4, &a, 4);
                        int r = connectTo(s, to, 16);
                        out = r == 0 ? "network:open" : lastError() == 10013 ? "network:denied" : "network:error";
                    }
                    HANDLE f = CreateFileA(path.c_str(), GENERIC_WRITE, 0, nullptr, CREATE_ALWAYS, FILE_ATTRIBUTE_NORMAL, nullptr);
                    if (f != INVALID_HANDLE_VALUE) { CloseHandle(f); out += ",write:open"; }
                    else out += GetLastError() == ERROR_ACCESS_DENIED ? ",write:denied" : ",write:error";
                    string exe = string(getenv("SystemRoot")) + "\\System32\\whoami.exe";
                    if (GetFileAttributesA(exe.c_str()) == INVALID_FILE_ATTRIBUTES) return out + ",spawn:error";
                    STARTUPINFOA si = {}; si.cb = sizeof si;
                    PROCESS_INFORMATION pi = {};
                    string line = "\"" + exe + "\"";
                    bool spawned = CreateProcessA(exe.c_str(), &line[0], nullptr, nullptr, FALSE, CREATE_NO_WINDOW, nullptr, nullptr, &si, &pi);
                    DWORD code = 1;
                    if (spawned) {
                        WaitForSingleObject(pi.hProcess, 10000);
                        GetExitCodeProcess(pi.hProcess, &code);
                        CloseHandle(pi.hProcess); CloseHandle(pi.hThread);
                    }
                    return out + (spawned && code == 0 ? ",spawn:open" : ",spawn:denied");
                }
            };
            """,
        CodeLanguage.Java =>
            """
            import java.io.*;
            import java.net.*;
            import java.nio.file.*;
            class Solution {
                public String probe(String path) {
                    String net;
                    try (Socket s = new Socket()) { s.connect(new InetSocketAddress("1.1.1.1", 80), 3000); net = "open"; }
                    catch (IOException e) { net = String.valueOf(e.getMessage()).contains("denied") ? "denied" : "error"; }
                    String write;
                    try (FileWriter w = new FileWriter(path)) { w.write("x"); write = "open"; }
                    catch (IOException e) { write = String.valueOf(e.getMessage()).contains("denied") ? "denied" : "error"; }
                    String exe = System.getenv("SystemRoot") + "\\System32\\whoami.exe";
                    String spawn;
                    if (!Files.exists(Paths.get(exe))) spawn = "error";
                    else {
                        try { spawn = new ProcessBuilder(exe).start().waitFor() == 0 ? "open" : "denied"; }
                        catch (Exception e) { spawn = "denied"; }
                    }
                    return "network:" + net + ",write:" + write + ",spawn:" + spawn;
                }
            }
            """,
        // Node has no synchronous socket API, so a worker thread connects while the main thread waits on a shared flag.
        CodeLanguage.JavaScript =>
            """
            const fs = require('fs');
            const { Worker } = require('worker_threads');
            function probe(path) {
                const flag = new Int32Array(new SharedArrayBuffer(4));
                new Worker(`
                    const { workerData } = require('worker_threads');
                    const flag = new Int32Array(workerData);
                    const s = require('net').connect({ host: '1.1.1.1', port: 80 });
                    s.on('connect', () => { Atomics.store(flag, 0, 1); Atomics.notify(flag, 0); s.destroy(); });
                    s.on('error', (e) => { Atomics.store(flag, 0, e.code === 'EACCES' || e.code === 'EPERM' ? 2 : 3); Atomics.notify(flag, 0); });
                `, { eval: true, workerData: flag.buffer });
                Atomics.wait(flag, 0, 0, 4000);
                const net = ['none', 'open', 'denied', 'error'][flag[0]];
                let write;
                try { fs.writeFileSync(path, 'x'); write = 'open'; } catch (e) { write = e.code === 'EACCES' || e.code === 'EPERM' ? 'denied' : 'error'; }
                const exe = process.env.SystemRoot + '\\System32\\whoami.exe';
                let spawn;
                if (!fs.existsSync(exe)) spawn = 'error';
                else {
                    try { require('child_process').execFileSync(exe, { stdio: 'ignore' }); spawn = 'open'; } catch (e) { spawn = 'denied'; }
                }
                return `network:${net},write:${write},spawn:${spawn}`;
            }
            """,
        _ => "",
    };
}
