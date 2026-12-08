using OpenGrind.Core;
using OpenGrind.Runner;

namespace OpenGrind.Runner.Tests;

/// Compiler and crash diagnostics.
public class DiagnosticsTests
{
    /// A raw string written in this file, with the line endings the Mac's tests have.
    private static string Text(string text) => text.ReplaceLineEndings("\n");

    [Fact]
    public void ClangErrorsInTheCandidatesFileKeepTheirLines()
    {
        var output = Text("""
            In file included from main.cpp:2:
            solution.cpp:3:63: warning: unused variable 'x' [-Wunused-variable]
                3 |     int x;
                  |         ^
            solution.cpp:4:12: error: use of undeclared identifier 'undefinedThing'
                4 |     return undefinedThing;
                  |            ^~~~~~~~~~~~~~
            1 warning and 1 error generated.
            """);
        Assert.Equal(Text("""
            Line 4: error: use of undeclared identifier 'undefinedThing'
                4 |     return undefinedThing;
                  |            ^~~~~~~~~~~~~~
            """), CompileDiagnostics.Clang(output, sourceFile: "solution.cpp"));
    }

    [Fact]
    public void ClangErrorsInGeneratedCodeLoseTheirLocation()
    {
        var output = Text("""
            main.cpp:6:47: error: no member named 'twoSum' in 'Solution'
                6 |     return opengrind::invoke(solution, &Solution::twoSum, args, -1);
                  |                                     ~~~~~~~~~~^
            1 error generated.
            """);
        Assert.Equal("error: no member named 'twoSum' in 'Solution' (the tests call this method; check its name)",
            CompileDiagnostics.Clang(output, sourceFile: "solution.cpp"));
    }

    [Fact]
    public void ClangLinkerErrorsAreKept()
    {
        var output = Text("""
            Undefined symbols for architecture arm64:
              "Solution::helper(int)", referenced from:
                  opengrind_case(opengrind::Json const&) in main-1a2b3c.o
            ld: symbol(s) not found for architecture arm64
            clang++: error: linker command failed with exit code 1 (use -v to see invocation)
            """);
        var cleaned = CompileDiagnostics.Clang(output, sourceFile: "solution.cpp");
        Assert.StartsWith("Undefined symbols for architecture arm64:", cleaned);
        Assert.Contains("Solution::helper(int)", cleaned);
    }

    [Fact]
    public void ClangShowsAtMostThreeErrors()
    {
        var output = string.Join("\n", Enumerable.Range(1, 5).Select(i => $"solution.cpp:{i}:1: error: problem {i}"));
        var cleaned = CompileDiagnostics.Clang(output, sourceFile: "solution.cpp");
        Assert.Equal("Line 1: error: problem 1\nLine 2: error: problem 2\nLine 3: error: problem 3\n(2 more errors)", cleaned);
    }

    [Fact]
    public void JavacErrorsKeepTheirContext()
    {
        var output = Text("""
            Solution.java:3: error: cannot find symbol
                    retrun new int[0];
                    ^
              symbol:   class retrun
              location: class Solution
            Note: Solution.java uses unchecked or unsafe operations.
            1 error
            """);
        Assert.Equal(Text("""
            Line 3: error: cannot find symbol
                    retrun new int[0];
                    ^
              symbol:   class retrun
              location: class Solution
            """), CompileDiagnostics.Javac(output, sourceFile: "Solution.java"));
    }

    [Fact]
    public void JavacErrorsInHarnessFilesKeepOnlyTheDetails()
    {
        var output = Text("""
            OpenGrindHarness.java:120: error: cannot find symbol
                        ListNode node = new ListNode(toInt(values.get(i)));
                                        ^
              symbol:   constructor ListNode(int)
              location: class ListNode
            1 error
            """);
        Assert.Equal(Text("""
            error: cannot find symbol
              symbol:   constructor ListNode(int)
              location: class ListNode
            """), CompileDiagnostics.Javac(output, sourceFile: "Solution.java"));
    }

    [Fact]
    public void SanitizerReportsAreTranslated()
    {
        var overflow = CrashDiagnostics.Explain(
            new ChildProcess.Exit.Signaled(Signals.SIGABRT), CodeLanguage.Cpp, captured: "", stderr: "",
            sanitizerLog: "solution.cpp:7:14: runtime error: signed integer overflow: 2147483647 + 1 cannot be represented in type 'int'\nSUMMARY: UndefinedBehaviorSanitizer: undefined-behavior solution.cpp:7:14",
            sourceFile: "solution.cpp");
        Assert.Equal("Runtime error: signed integer overflow: 2147483647 + 1 cannot be represented in type 'int' (line 7)", overflow.Message);

        var @null = CrashDiagnostics.Explain(
            new ChildProcess.Exit.Signaled(Signals.SIGABRT), CodeLanguage.Cpp, captured: "", stderr: "",
            sanitizerLog: "==1==ERROR: UndefinedBehaviorSanitizer: SEGV on unknown address 0x000000000008 (pc 0x1 bp 0x2 sp 0x3 T1)\n==1==Hint: address points to the zero page.",
            sourceFile: "solution.cpp");
        Assert.Equal("Segmentation fault: a null pointer was dereferenced (address 0x000000000008)", @null.Message);

        var deep = CrashDiagnostics.Explain(
            new ChildProcess.Exit.Signaled(Signals.SIGABRT), CodeLanguage.Cpp, captured: "", stderr: "",
            sanitizerLog: "==1==ERROR: UndefinedBehaviorSanitizer: stack-overflow on address 0x16f (pc 0x1 bp 0x2 sp 0x3 T1)",
            sourceFile: "solution.cpp");
        Assert.StartsWith("Stack overflow", deep.Message);
    }

    [Fact]
    public void HardeningAndUncaughtExceptionMessages()
    {
        var hardening = CrashDiagnostics.Explain(
            new ChildProcess.Exit.Signaled(Signals.SIGABRT), CodeLanguage.Cpp,
            captured: "printed by the candidate\n/sdk/usr/include/c++/v1/__vector/vector.h:414: libc++ Hardening assertion __n < size() failed: vector[] index out of bounds\n",
            stderr: "", sourceFile: "solution.cpp");
        Assert.Equal("Runtime error: vector[] index out of bounds", hardening.Message);
        var uncaught = CrashDiagnostics.Explain(
            new ChildProcess.Exit.Signaled(Signals.SIGABRT), CodeLanguage.Cpp, captured: "",
            stderr: "libc++abi: terminating due to uncaught exception of type std::length_error: vector\n", sourceFile: "solution.cpp");
        Assert.Equal("Runtime error: uncaught exception of type std::length_error: vector", uncaught.Message);
    }

    [Fact]
    public void RuntimeOutOfMemoryAndSignals()
    {
        var node = CrashDiagnostics.Explain(
            new ChildProcess.Exit.Signaled(Signals.SIGABRT), CodeLanguage.JavaScript, captured: "",
            stderr: "FATAL ERROR: Reached heap limit Allocation failed - JavaScript heap out of memory\n 1: 0x1 node::OOMErrorHandler", sourceFile: "solution.js");
        Assert.Equal(CrashDiagnostics.Kind.Memory, node.Kind);
        var cpu = CrashDiagnostics.Explain(new ChildProcess.Exit.Signaled(Signals.SIGXCPU), CodeLanguage.Python, captured: "", stderr: "", sourceFile: "solution.py");
        Assert.Equal(CrashDiagnostics.Kind.Timeout, cpu.Kind);
        var segv = CrashDiagnostics.Explain(new ChildProcess.Exit.Signaled(Signals.SIGSEGV), CodeLanguage.Python, captured: "", stderr: "", sourceFile: "solution.py");
        Assert.True(segv.Kind == CrashDiagnostics.Kind.Crash && segv.Message.StartsWith("Segmentation fault", StringComparison.Ordinal));
        var exit = CrashDiagnostics.Explain(new ChildProcess.Exit.Exited(3), CodeLanguage.Java, captured: "", stderr: "bye\n", sourceFile: "Solution.java");
        Assert.Equal("The program exited with code 3 in the middle of this test: bye", exit.Message);
    }
}
