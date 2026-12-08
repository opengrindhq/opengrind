import Foundation
import OpenGrindCore
import Testing
@testable import OpenGrindRunner

@Suite("Compiler and crash diagnostics")
struct DiagnosticsTests {
    @Test func clangErrorsInTheCandidatesFileKeepTheirLines() {
        let output = """
        In file included from main.cpp:2:
        solution.cpp:3:63: warning: unused variable 'x' [-Wunused-variable]
            3 |     int x;
              |         ^
        solution.cpp:4:12: error: use of undeclared identifier 'undefinedThing'
            4 |     return undefinedThing;
              |            ^~~~~~~~~~~~~~
        1 warning and 1 error generated.
        """
        #expect(CompileDiagnostics.clang(output, sourceFile: "solution.cpp") == """
            Line 4: error: use of undeclared identifier 'undefinedThing'
                4 |     return undefinedThing;
                  |            ^~~~~~~~~~~~~~
            """)
    }

    @Test func clangErrorsInGeneratedCodeLoseTheirLocation() {
        let output = """
        main.cpp:6:47: error: no member named 'twoSum' in 'Solution'
            6 |     return opengrind::invoke(solution, &Solution::twoSum, args, -1);
              |                                     ~~~~~~~~~~^
        1 error generated.
        """
        #expect(CompileDiagnostics.clang(output, sourceFile: "solution.cpp")
            == "error: no member named 'twoSum' in 'Solution' (the tests call this method; check its name)")
    }

    @Test func clangLinkerErrorsAreKept() {
        let output = """
        Undefined symbols for architecture arm64:
          "Solution::helper(int)", referenced from:
              opengrind_case(opengrind::Json const&) in main-1a2b3c.o
        ld: symbol(s) not found for architecture arm64
        clang++: error: linker command failed with exit code 1 (use -v to see invocation)
        """
        let cleaned = CompileDiagnostics.clang(output, sourceFile: "solution.cpp")
        #expect(cleaned.hasPrefix("Undefined symbols for architecture arm64:"))
        #expect(cleaned.contains("Solution::helper(int)"))
    }

    @Test func clangShowsAtMostThreeErrors() {
        let output = (1...5).map { "solution.cpp:\($0):1: error: problem \($0)" }.joined(separator: "\n")
        let cleaned = CompileDiagnostics.clang(output, sourceFile: "solution.cpp")
        #expect(cleaned == "Line 1: error: problem 1\nLine 2: error: problem 2\nLine 3: error: problem 3\n(2 more errors)")
    }

    @Test func javacErrorsKeepTheirContext() {
        let output = """
        Solution.java:3: error: cannot find symbol
                retrun new int[0];
                ^
          symbol:   class retrun
          location: class Solution
        Note: Solution.java uses unchecked or unsafe operations.
        1 error
        """
        #expect(CompileDiagnostics.javac(output, sourceFile: "Solution.java") == """
            Line 3: error: cannot find symbol
                    retrun new int[0];
                    ^
              symbol:   class retrun
              location: class Solution
            """)
    }

    @Test func javacErrorsInHarnessFilesKeepOnlyTheDetails() {
        let output = """
        OpenGrindHarness.java:120: error: cannot find symbol
                    ListNode node = new ListNode(toInt(values.get(i)));
                                    ^
          symbol:   constructor ListNode(int)
          location: class ListNode
        1 error
        """
        #expect(CompileDiagnostics.javac(output, sourceFile: "Solution.java") == """
            error: cannot find symbol
              symbol:   constructor ListNode(int)
              location: class ListNode
            """)
    }

    @Test func sanitizerReportsAreTranslated() {
        let overflow = CrashDiagnostics.explain(
            .signaled(SIGABRT), language: .cpp, captured: "", stderr: "",
            sanitizerLog: "solution.cpp:7:14: runtime error: signed integer overflow: 2147483647 + 1 cannot be represented in type 'int'\nSUMMARY: UndefinedBehaviorSanitizer: undefined-behavior solution.cpp:7:14",
            sourceFile: "solution.cpp")
        #expect(overflow.message == "Runtime error: signed integer overflow: 2147483647 + 1 cannot be represented in type 'int' (line 7)")

        let null = CrashDiagnostics.explain(
            .signaled(SIGABRT), language: .cpp, captured: "", stderr: "",
            sanitizerLog: "==1==ERROR: UndefinedBehaviorSanitizer: SEGV on unknown address 0x000000000008 (pc 0x1 bp 0x2 sp 0x3 T1)\n==1==Hint: address points to the zero page.",
            sourceFile: "solution.cpp")
        #expect(null.message == "Segmentation fault: a null pointer was dereferenced (address 0x000000000008)")

        let deep = CrashDiagnostics.explain(
            .signaled(SIGABRT), language: .cpp, captured: "", stderr: "",
            sanitizerLog: "==1==ERROR: UndefinedBehaviorSanitizer: stack-overflow on address 0x16f (pc 0x1 bp 0x2 sp 0x3 T1)",
            sourceFile: "solution.cpp")
        #expect(deep.message.hasPrefix("Stack overflow"))
    }

    @Test func hardeningAndUncaughtExceptionMessages() {
        let hardening = CrashDiagnostics.explain(
            .signaled(SIGABRT), language: .cpp,
            captured: "printed by the candidate\n/sdk/usr/include/c++/v1/__vector/vector.h:414: libc++ Hardening assertion __n < size() failed: vector[] index out of bounds\n",
            stderr: "", sourceFile: "solution.cpp")
        #expect(hardening.message == "Runtime error: vector[] index out of bounds")
        let uncaught = CrashDiagnostics.explain(
            .signaled(SIGABRT), language: .cpp, captured: "",
            stderr: "libc++abi: terminating due to uncaught exception of type std::length_error: vector\n", sourceFile: "solution.cpp")
        #expect(uncaught.message == "Runtime error: uncaught exception of type std::length_error: vector")
    }

    @Test func runtimeOutOfMemoryAndSignals() {
        let node = CrashDiagnostics.explain(
            .signaled(SIGABRT), language: .javascript, captured: "",
            stderr: "FATAL ERROR: Reached heap limit Allocation failed - JavaScript heap out of memory\n 1: 0x1 node::OOMErrorHandler", sourceFile: "solution.js")
        #expect(node.kind == .memory)
        let cpu = CrashDiagnostics.explain(.signaled(SIGXCPU), language: .python, captured: "", stderr: "", sourceFile: "solution.py")
        #expect(cpu.kind == .timeout)
        let segv = CrashDiagnostics.explain(.signaled(SIGSEGV), language: .python, captured: "", stderr: "", sourceFile: "solution.py")
        #expect(segv.kind == .crash && segv.message.hasPrefix("Segmentation fault"))
        let exit = CrashDiagnostics.explain(.exited(3), language: .java, captured: "", stderr: "bye\n", sourceFile: "Solution.java")
        #expect(exit.message == "The program exited with code 3 in the middle of this test: bye")
    }
}
