import Foundation
import Synchronization
import Testing
@testable import OpenGrindCore

/// The person's own tests: Example 1 to start from, reading and checking what was typed in the examples' notation, the cache key, and
/// a run that keeps them apart from the question's own tests.
@Suite struct CustomTestTests {
    static var design: ProblemDossier {
        var d = Fixtures.dossier
        d.signature = .design(DesignSignature(className: "LRUCache", constructor: [Param(name: "capacity", type: .int)], methods: [
            .init(name: "put", params: [Param(name: "key", type: .int), Param(name: "value", type: .int)], returns: .void),
            .init(name: "get", params: [Param(name: "key", type: .int)], returns: .int),
        ]))
        d.tests = [TestCase(id: "ex1", args: [["LRUCache", "put", "get"], [[2], [1, 1], [1]]], expected: [nil, nil, 1], visible: true)]
        return d
    }

    @Test func prefillWritesExampleOneAsTheExamplesShowIt() {
        #expect(CustomTests.fields(for: Fixtures.dossier).map(\.name) == ["nums", "k"])
        #expect(CustomTests.prefill(for: Fixtures.dossier) == ["[1,5,3]", "2"])
        #expect(CustomTests.prefill(for: Self.design) == [#"["LRUCache","put","get"]"#, "[[2],[1,1],[1]]"])
        var hidden = Fixtures.dossier
        hidden.tests = hidden.tests.filter { !$0.visible }
        #expect(CustomTests.prefill(for: hidden) == ["", ""], "a hidden test is never shown")
    }

    @Test func parseReadsTheExamplesNotation() {
        let parsed = CustomTests.parse(["[5, -2, 8, 1]", "k = 3"], for: Fixtures.dossier)
        #expect(parsed.args == [[5, -2, 8, 1], 3])
        #expect(parsed.errors == [nil, nil])
        #expect(CustomTests.parse(CustomTests.prefill(for: Fixtures.dossier), for: Fixtures.dossier).args == Fixtures.dossier.tests[0].args)
    }

    @Test func parseFlagsAWrongTypeOnItsField() {
        let wrongItem = CustomTests.parse(["[1, \"a\"]", "6"], for: Fixtures.dossier)
        #expect(wrongItem.args == nil)
        #expect(wrongItem.errors == ["Item 2: expected a whole number, like 5.", nil])
        #expect(CustomTests.parse(["[1, 2]", "6.5"], for: Fixtures.dossier).errors == [nil, "Expected a whole number, like 5."])
        #expect(CustomTests.parse(["3", "1"], for: Fixtures.dossier).errors == ["Expected a list in square brackets, like [1, 2, 3].", nil])
        #expect(CustomTests.parse(["[1]", "9999999999"], for: Fixtures.dossier).errors == [nil, "Too big for an int."])
    }

    @Test func parseFlagsUnreadableEmptyAndMiscountedFields() {
        let parsed = CustomTests.parse(["[1, 2", "  "], for: Fixtures.dossier)
        #expect(parsed.errors == ["Can't read this. Write it as the examples do, like [1, 2, 3].", "Enter a value."])
        #expect(CustomTests.parse(["[1]"], for: Fixtures.dossier).errors.allSatisfy { $0 != nil }, "a test with another field count reads nowhere")
    }

    @Test func parseChecksAClassQuestionsCalls() {
        let ops = #"["LRUCache", "put", "get"]"#
        #expect(CustomTests.parse([ops, "[[2], [1, 1], [1]]"], for: Self.design).isValid)
        #expect(CustomTests.parse([ops, "[[2], [1, 1]]"], for: Self.design).errors
            == [nil, "There are 3 calls and 2 lists of arguments: give one list per call."])
        #expect(CustomTests.parse([ops, "[[2], [1], [1]]"], for: Self.design).errors == [nil, "Item 2: put takes 2 arguments, not 1."])
        #expect(CustomTests.parse([ops, "[[2], [1, \"x\"], [1]]"], for: Self.design).errors
            == [nil, "Item 2, argument 2: expected a whole number, like 5."])
        #expect(CustomTests.parse([#"["LRUCache", "pop"]"#, "[[2], []]"], for: Self.design).errors
            == [#"Item 2: "pop" isn't a method of LRUCache."#, nil])
        #expect(CustomTests.parse([#"["put"]"#, "[[1, 1]]"], for: Self.design).errors[0] == #"Start with "LRUCache", which makes the object."#)
    }

    @Test func aNodeGivenByPositionReadsBare() {
        var d = Fixtures.dossier
        d.signature = .function(FunctionSignature(name: "f", params: [Param(name: "root", type: .treeNode), Param(name: "p", type: .treeNode)],
                                                  returns: .treeNode))
        d.tests = [TestCase(id: "ex1", args: [[3, 5, 1], "root[1]"], expected: "root[1]", visible: true)]
        #expect(CustomTests.prefill(for: d) == ["[3,5,1]", "root[1]"])
        #expect(CustomTests.parse(["[3, 5, null, 1]", "root[2]"], for: d).args == [[3, 5, nil, 1], "root[2]"])
    }

    @Test func cacheKeyNamesTheQuestionTheLanguageAndTheInput() {
        let key = CustomTests.cacheKey(question: "q", language: .python, args: [[1, 2], 3])
        #expect(key == CustomTests.cacheKey(question: "q", language: .python, args: [[1, 2], 3]))
        #expect(key != CustomTests.cacheKey(question: "q", language: .java, args: [[1, 2], 3]))
        #expect(key != CustomTests.cacheKey(question: "q", language: .python, args: [[1, 2], 4]))
        #expect(key != CustomTests.cacheKey(question: "r", language: .python, args: [[1, 2], 3]))
    }

    @Test func theReferenceRunsInThePersonsLanguageWhenItCan() {
        var d = Fixtures.dossier
        d.solutionLadder[1].referenceCode = ["python": "py", "java": "java"]
        #expect(CustomTests.reference(for: d, preferred: .java, available: [.python, .java])?.language == .java)
        #expect(CustomTests.reference(for: d, preferred: .java, available: [.python])?.code == "py")
        #expect(CustomTests.reference(for: d, preferred: .cpp, available: [.cpp, .java])?.language == .java)
        #expect(CustomTests.reference(for: d, preferred: .cpp, available: [.cpp]) == nil)
    }

    @Test func idsAreCustomAndFree() {
        let tests = [CustomTest(id: "custom-1", fields: []), CustomTest(id: "custom-3", fields: [])]
        #expect(CustomTests.nextID(after: tests) == "custom-4")
        #expect(CustomTests.isCustom(CustomTests.nextID(after: tests)))
        #expect(!CustomTests.isCustom("ex1"))
    }

    @Test func runKeepsCustomTestsOutOfTheRealRunAndKeepsTheReferencesAnswer() async {
        let runner = ScriptedRunner()
        let answers = ReferenceAnswers()
        let tests: [(id: String, args: [JSONValue])] = [("custom-1", [[1, 5, 3], 2]), ("custom-2", [[4, 9], 1])]
        let results = await CustomTestRun.run(code: "mine", language: .python, dossier: Fixtures.dossier, tests: tests,
                                              runner: runner, answers: answers)
        #expect(results.map(\.id) == ["custom-1", "custom-2"])
        #expect(results.map(\.result.passed) == [true, false])
        #expect(results.map(\.result.expected) == [true, false], "the reference's answers")
        #expect(runner.calls.allSatisfy { $0.tests.allSatisfy(CustomTests.isCustom) }, "never mixed with the question's own tests")
        #expect(runner.calls.count == 2)
        _ = await CustomTestRun.run(code: "mine", language: .python, dossier: Fixtures.dossier, tests: tests, runner: runner, answers: answers)
        #expect(runner.calls.count == 3, "the reference's answers are kept: only the person's code runs again")
    }

    @Test func noExpectedAnswerWhenTheReferenceFails() async {
        let runner = ScriptedRunner(referenceFails: true)
        let results = await CustomTestRun.run(code: "mine", language: .python, dossier: Fixtures.dossier, tests: [("custom-1", [[1], 0])],
                                              runner: runner, answers: ReferenceAnswers())
        #expect(results[0].noExpected == "the reference solution failed on this input (ValueError: no)")
        #expect(!results[0].isJudged && !results[0].result.passed)
        #expect(results[0].result.actual == false, "what the person's code got is still shown")
    }
}

/// The reference answers whether any two values differ by k; the person's code answers true always. Remembers each call's tests.
private final class ScriptedRunner: CodeRunner {
    let referenceFails: Bool
    private let log = Mutex<[(code: String, tests: [String])]>([])
    init(referenceFails: Bool = false) { self.referenceFails = referenceFails }
    var calls: [(code: String, tests: [String])] { log.withLock { $0 } }

    func availableLanguages() async -> [CodeLanguage] { [.python] }

    func run(code: String, language: CodeLanguage, dossier: ProblemDossier, tests: [TestCase]) async -> RunResult {
        log.withLock { $0.append((code, tests.map(\.id))) }
        let mine = code == "mine"
        let cases = tests.map { test -> CaseResult in
            let nums = test.args[0].arrayValue?.compactMap(\.intValue) ?? []
            let k = test.args[1].intValue ?? 0
            let truth = nums.enumerated().contains { i, a in nums.dropFirst(i + 1).contains { abs(a - $0) == k } }
            if !mine, referenceFails {
                return CaseResult(testID: test.id, passed: false, visible: true, args: test.args, expected: test.expected, actual: nil,
                                  error: "Traceback\nValueError: no", outcome: .error)
            }
            let actual: JSONValue = mine ? (referenceFails ? false : true) : .bool(truth)
            return CaseResult(testID: test.id, passed: actual == test.expected, visible: true, args: test.args, expected: test.expected,
                              actual: actual, outcome: actual == test.expected ? .passed : .wrong)
        }
        return RunResult(status: .failed, language: language, cases: cases, wallTimeMs: 1)
    }
}
