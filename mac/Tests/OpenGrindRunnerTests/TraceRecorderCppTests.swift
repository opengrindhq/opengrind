import Foundation
import OpenGrindCore
import Testing
@testable import OpenGrindRunner

/// The C++ recorder: the learner's C++ recorded under lldb, on small code written for these tests, under the
/// runner's sandbox. Cancelled on a Mac without the C++ toolchain; a Mac whose lldb can't start programs fails canRecord.
@Suite("Trace recorder, C++", .serialized)
struct TraceRecorderCppTests {
    let recorder = TraceRecorder(runner: sharedRunner, limits: .forTests)
    let dossier = makeDossier("total", function("total", [("nums", "list<int>")], returns: "int"))
    let nums: [JSONValue] = [.array([.int(1), .int(2), .int(3)])]

    static func solution(_ body: String) -> String {
        "class Solution {\npublic:\n    int total(vector<int>& nums) {\n" + body + "    }\n};\n"
    }

    static let correct = solution("        int s = 0;\n        for (int x : nums) {\n            s += x;\n        }\n        return s;\n")
    /// An off-by-one: the loop stops one short, so [1, 2, 3] gives 3, not 6.
    static let offByOne = solution(
        "        int s = 0;\n        for (int i = 0; i < (int)nums.size() - 1; i++) {\n            s += nums[i];\n        }\n        return s;\n")
    /// Reads one past the end: libc++'s hardening stops it at the last pass, on line 6.
    static let crashes = solution(
        "        int s = 0;\n        for (int i = 0; i <= (int)nums.size(); i++) {\n            s += nums[i];\n        }\n        return s;\n")
    /// The same slip through at(), which throws: the harness catches it, and the trace stands on line 6.
    static let raises = solution(
        "        int s = 0;\n        for (int i = 0; i <= (int)nums.size(); i++) {\n            s += nums.at(i);\n        }\n        return s;\n")

    func request(_ code: String, solution: String = "yours", stops: Bool = false) -> RunRecordRequest {
        RunRecordRequest(code: code, language: .cpp, solution: solution, test: "example-2", args: nums, stops: stops)
    }

    func frames(_ trace: JSONValue) -> [JSONValue] { trace["frames"]?.arrayValue ?? [] }

    @Test func canRecordWithTheDeveloperToolsDebugger() async throws {
        try await requireInstalled(.cpp)
        #expect(await recorder.canRecord(.cpp))
    }

    @Test func aCorrectSolutionIsRecordedWithItsAnswer() async throws {
        try await requireInstalled(.cpp)
        let outcomes = await recorder.record([request(Self.correct)], dossier: dossier)
        guard case .recorded(let trace, let actual)? = outcomes.first else { Issue.record("\(outcomes)"); return }
        #expect(actual == .int(6))
        #expect(trace["result"] == .int(6))
        #expect(trace["solution"] == .string("yours") && trace["test"] == .string("example-2"))
        #expect(trace["entry"] == .string("total") && trace["language"] == .string("cpp"))
        let all = frames(trace)
        #expect(all.first?["enter"]?["text"] == .string("total([1, 2, 3])"))
        #expect(all.filter { $0["loop"] != nil }.map { $0["loop"] } == [.int(0), .int(1), .int(2)])
        #expect(all.last?["exit"] == .int(6))
        #expect(all.allSatisfy { $0["error"] == nil })
    }

    @Test func anOffByOneIsRecordedWithTheWrongAnswerItGave() async throws {
        try await requireInstalled(.cpp)
        let outcomes = await recorder.record([request(Self.offByOne)], dossier: dossier)
        guard case .recorded(let trace, let actual)? = outcomes.first else { Issue.record("\(outcomes)"); return }
        #expect(actual == .int(3))
        #expect(trace["result"] == .int(3))
        #expect(frames(trace).filter { $0["loop"] != nil }.count == 2)   // two passes, not three
        // The vector the test passed is one list, written once.
        #expect(frames(trace).first?["new"]?["o1"]?["items"] == [1, 2, 3])
    }

    @Test func aCrashKeepsItsTraceUpToTheLineThatCrashedWhenAsked() async throws {
        try await requireInstalled(.cpp)
        let outcomes = await recorder.record([request(Self.crashes, stops: true)], dossier: dossier)
        guard case .recorded(let trace, let actual)? = outcomes.first else { Issue.record("\(outcomes)"); return }
        #expect(actual == nil)
        #expect(trace["result"] == nil)
        let last = try #require(frames(trace).last)
        #expect(last["error"] == .string("Runtime error: vector[] index out of bounds"))
        #expect(last["line"] == .int(6))
        #expect(frames(trace).dropLast().allSatisfy { $0["error"] == nil })
    }

    @Test func aThrownExceptionStandsOnTheLineThatThrew() async throws {
        try await requireInstalled(.cpp)
        let outcomes = await recorder.record([request(Self.raises, stops: true)], dossier: dossier)
        guard case .recorded(let trace, nil)? = outcomes.first else { Issue.record("\(outcomes)"); return }
        let last = try #require(frames(trace).last)
        #expect(last["line"] == .int(6))
        #expect(last["error"]?.stringValue?.hasPrefix("std::out_of_range: ") == true, "\(last)")
    }

    @Test func mapsSetsPairsAndTextsAreWrittenAsPythonWritesThem() async throws {
        try await requireInstalled(.cpp)
        let code = Self.solution("""
                    unordered_map<int, int> seen;
                    set<int> kept;
                    vector<pair<int, int>> pairs;
                    string word = "ab";
                    for (int x : nums) {
                        seen[x] = x * 2;
                        kept.insert(x);
                        pairs.push_back({x, -x});
                    }
                    return (int)(seen.size() + kept.size() + pairs.size() + word.size());

            """)
        let outcomes = await recorder.record([request(code)], dossier: dossier)
        guard case .recorded(let trace, let actual)? = outcomes.first else { Issue.record("\(outcomes)"); return }
        #expect(actual == .int(11))
        let all = frames(trace)
        let made = all.compactMap { $0["new"]?.objectValue }.flatMap { $0.values }
        #expect(Set(made.compactMap { $0["kind"]?.stringValue }) == ["list", "map", "set"])
        #expect(all.contains { $0["set"]?["word"] == .string("ab") })
        // A map's key holds its value, a set's member is true, and a pair is a list of its two values.
        let writes = all.compactMap { $0["set"]?.objectValue }.flatMap { $0 }
        #expect(writes.contains { $0.key.hasSuffix("[3]") && $0.value == .int(6) })
        #expect(writes.contains { $0.key.hasSuffix("[3]") && $0.value == .bool(true) })
        #expect(made.contains { $0["items"] == [3, -3] })
    }

    @Test func aCrashWithoutStopsIsRefused() async throws {
        try await requireInstalled(.cpp)
        let outcomes = await recorder.record([request(Self.crashes)], dossier: dossier)
        guard case .refused(let code, _)? = outcomes.first else { Issue.record("\(outcomes)"); return }
        #expect(code == "error")
    }

    @Test func everyRequestOfACallIsAnsweredInOrderInOneProcess() async throws {
        try await requireInstalled(.cpp)
        let started = ContinuousClock.now
        let outcomes = await recorder.record(
            [request(Self.offByOne), request(Self.crashes), request(Self.correct, solution: "running-sum")], dossier: dossier)
        let elapsed = ContinuousClock.now - started
        #expect(outcomes.count == 3)
        guard case .recorded(_, let first) = outcomes[0], case .refused("error", _) = outcomes[1],
              case .recorded(let third, let last) = outcomes[2] else { Issue.record("\(outcomes)"); return }
        #expect(first == .int(3) && last == .int(6))
        #expect(third["solution"] == .string("running-sum"))
        withinBudget(elapsed < .seconds(6), "\(elapsed)")
    }

    @Test func aLoopThatNeverEndsIsRefusedAsTooLongOrTooSlow() async throws {
        try await requireInstalled(.cpp)
        let code = Self.solution("        int i = 0;\n        while (i < 5) {\n            i *= 1;\n        }\n        return i;\n")
        let outcomes = await recorder.record([request(code, stops: true)], dossier: dossier)
        guard case .refused(let reason, _)? = outcomes.first else { Issue.record("\(outcomes)"); return }
        #expect(reason == "too-long" || reason == "too-slow", "\(reason)")
    }

    @Test func codeThatDoesNotCompileIsRefused() async throws {
        try await requireInstalled(.cpp)
        let outcomes = await recorder.record([request(Self.solution("        return missing;\n"))], dossier: dossier)
        guard case .refused("error", let why)? = outcomes.first else { Issue.record("\(outcomes)"); return }
        #expect(why.contains("does not compile"), "\(why)")
    }

    @Test func aClassThatRunsNoLineOfItsOwnIsRefused() async throws {
        try await requireInstalled(.cpp)
        let design = makeDossier("counter", .design(DesignSignature(className: "Counter", constructor: [], methods: [])))
        let request = RunRecordRequest(code: "class Counter {};\n", language: .cpp, solution: "yours", test: "example-1",
                                       args: [["Counter"], [[]]], stops: false)
        let outcomes = await recorder.record([request], dossier: design)
        guard case .refused("error", let why)? = outcomes.first else { Issue.record("\(outcomes)"); return }
        #expect(why == "Counter ran no line of its own")
    }

    @Test func lldbIsNotStartedWhereDebuggingCouldAskForAPassword() {
        let disabled = "Developer mode is currently disabled.\n", enabled = "Developer mode is currently enabled.\n"
        let member = (succeeded: true, output: "yes ada is a member of _developer\n")
        let notMember = (succeeded: false, output: "no ada is NOT a member of _developer\n")
        let noRecord = (succeeded: false, output: "Unable to find the user record\n")
        // This Mac's case: developer mode reads disabled, but the user is in _developer, so nothing asks.
        #expect(!CppRecorderSupport.debuggingMayAsk(devToolsStatus: disabled, memberCheck: member))
        #expect(!CppRecorderSupport.debuggingMayAsk(devToolsStatus: enabled, memberCheck: notMember))
        #expect(CppRecorderSupport.debuggingMayAsk(devToolsStatus: disabled, memberCheck: notMember))
        #expect(CppRecorderSupport.debuggingMayAsk(devToolsStatus: disabled, memberCheck: noRecord))
        // A command that couldn't be read counts as asking.
        #expect(CppRecorderSupport.debuggingMayAsk(devToolsStatus: nil, memberCheck: nil))
        #expect(CppRecorderSupport.debuggingMayAsk(devToolsStatus: nil, memberCheck: notMember))
        #expect(!CppRecorderSupport.debuggingMayAsk(devToolsStatus: nil, memberCheck: member))
    }

    @Test func theDebugBuildKeepsTheRunnersChecks() {
        let flags = TraceRecorder.cppFlags(sysroot: "/sdk")
        #expect(flags.contains("-O0") && flags.contains("-g") && !flags.contains("-O2"))
        #expect(flags.contains("-D_LIBCPP_HARDENING_MODE=_LIBCPP_HARDENING_MODE_EXTENSIVE") && flags.contains("-fsanitize=undefined"))
    }

    // MARK: - A class question

    /// Tally, written for these tests: the test makes it, adds 2 and 5, and asks the total. Its destructor, run as the test ends, is no call of the test's.
    static let tally = "class Tally {\n    vector<int> seen;\n    int count;\n\npublic:\n    Tally() {\n        count = 0;\n    }\n\n    ~Tally() {\n        seen.clear();\n    }\n\n    void add(int x) {\n        seen.push_back(x);\n        count += 1;\n    }\n\n    int total() {\n        int s = 0;\n        for (int x : seen) {\n            s += x;\n        }\n        return s;\n    }\n};\n"

    @Test func aClassRunIsRecordedCallByCall() async throws {
        try await requireInstalled(.cpp)
        let outcomes = await recorder.record([Tally.request(Self.tally, .cpp)], dossier: Tally.dossier)
        guard case .recorded(let trace, let actual)? = outcomes.first else { Issue.record("\(outcomes)"); return }
        #expect(actual == Tally.answer)
        #expect(trace["result"] == Tally.answer)
        #expect(trace["entry"] == .string("Tally"))
        #expect(bottomCalls(trace).map { $0.enter["text"] } == Tally.texts)
        #expect(bottomCalls(trace).map(\.exit).last == .int(7))
    }

    @Test func theObjectComesFirstAndKeepsItsId() async throws {
        try await requireInstalled(.cpp)
        let outcomes = await recorder.record([Tally.request(Self.tally, .cpp)], dossier: Tally.dossier)
        guard case .recorded(let trace, _)? = outcomes.first else { Issue.record("\(outcomes)"); return }
        let firsts = bottomCalls(trace).compactMap { $0.enter["args"]?.arrayValue?.first?.arrayValue }
        #expect(firsts.count == Tally.texts.count)
        #expect(Set(firsts.map { $0.first }) == [.string("this")], "\(firsts)")
        #expect(Set(firsts.map { $0.last }).count == 1, "\(firsts)")
    }

    @Test func nothingAfterTheLastCallIsRecorded() async throws {
        try await requireInstalled(.cpp)
        let outcomes = await recorder.record([Tally.request(Self.tally, .cpp)], dossier: Tally.dossier)
        guard case .recorded(let trace, _)? = outcomes.first else { Issue.record("\(outcomes)"); return }
        let called = Set((trace["frames"]?.arrayValue ?? []).compactMap { $0["enter"]?["fn"]?.stringValue })
        #expect(called == ["Tally", "add", "total"], "\(called)")   // the constructor by the language's own name
        #expect(trace["frames"]?.arrayValue?.last?["exit"] == .int(7))
    }

    @Test func aConstructorOnOneLineIsOneCall() async throws {
        try await requireInstalled(.cpp)
        let code = Self.tally.replacingOccurrences(of: "    Tally() {\n        count = 0;\n    }\n", with: "    Tally() { count = 0; }\n")
        #expect(code != Self.tally)
        let outcomes = await recorder.record([Tally.request(code, .cpp)], dossier: Tally.dossier)
        guard case .recorded(let trace, let actual)? = outcomes.first else { Issue.record("\(outcomes)"); return }
        #expect(actual == Tally.answer)
        #expect(bottomCalls(trace).map { $0.enter["text"] } == Tally.texts)
    }

    @Test func anEmptyConstructorHasNoFrameAndWhatItMadeIsNewAtTheFirstCall() async throws {
        try await requireInstalled(.cpp)
        let code = Self.tally.replacingOccurrences(of: "    Tally() {\n        count = 0;\n    }\n", with: "    Tally() {}\n")
        #expect(code != Self.tally)
        let outcomes = await recorder.record([Tally.request(code, .cpp)], dossier: Tally.dossier)
        guard case .recorded(let trace, let actual)? = outcomes.first else { Issue.record("\(outcomes)"); return }
        #expect(actual == Tally.answer)
        #expect(bottomCalls(trace).map { $0.enter["text"] } == Array(Tally.texts.dropFirst()))
        let this = try #require(trace["frames"]?.arrayValue?.first?["enter"]?["args"]?.arrayValue?.first?.arrayValue?.last?["$"]?.stringValue)
        #expect(trace["frames"]?.arrayValue?.first?["new"]?[this] != nil)
    }

    @Test func catalogMedianIsRecorded() async throws {
        try await requireInstalled(.cpp)
        let example = try Median.example("cpp")
        let request = RunRecordRequest(code: example.code, language: .cpp, solution: "two-heaps", test: "example-1", args: example.args, stops: false)
        let outcomes = await recorder.record([request], dossier: Median.dossier)
        Median.check(outcomes.first, language: "cpp", calls: example.calls, expected: example.expected)
    }
}
