import Foundation
import OpenGrindCore
import Testing
@testable import OpenGrindApp

@Suite("Run detail")
struct RunDetailTests {
    @Test func textDiffersByCharacter() {
        let comparison = ValueComparison.compare(expected: .string("abcde"), got: .string("abXde"))
        #expect(comparison.expected.map(\.text).joined() == "\"abcde\"")
        #expect(comparison.expected.filter(\.differs).map(\.text) == ["c"])
        #expect(comparison.got.filter(\.differs).map(\.text) == ["X"])
        let longer = ValueComparison.characters("aa", "aaa")
        #expect(longer.expected == [.init(text: "aa")])
        #expect(longer.got.filter(\.differs).map(\.text) == ["a"])
    }

    private func table(_ columns: [String], _ rows: [[JSONValue]]) -> JSONValue {
        .object(["columns": .array(columns.map { .string($0) }), "rows": .array(rows.map { .array($0) })])
    }

    @Test func tablesInAnyOrderMatchAsABag() {
        let expected = table(["id", "name"], [[.int(1), .string("a")], [.int(2), .null]])
        let actual = table(["ID", "name"], [[.int(2), .null], [.double(1), .string("a")]])
        let comparison = TableDiff.compare(expected: expected, actual: actual, ordered: false)
        #expect(comparison?.expected.rows.map(\.mark) == [.same, .same])
        #expect(comparison?.actual?.rows.map(\.mark) == [.same, .same])
        #expect(comparison?.actual?.columnDiffers == [false, false])
        #expect(comparison?.expected.rows[1].cells[1] == ResultTable.Cell(text: "NULL", isNull: true, isNumber: false, differs: false))
        #expect(comparison?.expected.rows[0].cells[0].isNumber == true)
    }

    @Test func tablesMarkDifferingCellsAndExtraOrMissingRows() {
        let expected = table(["id", "total"], [[.int(1), .int(10)], [.int(2), .int(20)]])
        let actual = table(["id", "sum"], [[.int(1), .int(10)], [.int(2), .int(25)], [.int(3), .int(30)]])
        let comparison = TableDiff.compare(expected: expected, actual: actual, ordered: false)
        #expect(comparison?.actual?.columnDiffers == [false, true])
        #expect(comparison?.expected.rows.map(\.mark) == [.same, .differs])
        #expect(comparison?.actual?.rows.map(\.mark) == [.same, .differs, .extra])
        #expect(comparison?.actual?.rows[1].cells.map(\.differs) == [false, true])
        let fewer = TableDiff.compare(expected: expected, actual: table(["id", "total"], [[.int(2), .int(20)]]), ordered: false)
        #expect(fewer?.expected.rows.map(\.mark) == [.missing, .same])
    }

    @Test func orderedTablesPairByPosition() {
        let expected = table(["n"], [[.int(1)], [.int(2)]])
        let actual = table(["n"], [[.int(2)], [.int(1)]])
        #expect(TableDiff.compare(expected: expected, actual: actual, ordered: true)?.actual?.rows.map(\.mark) == [.differs, .differs])
        #expect(TableDiff.compare(expected: expected, actual: actual, ordered: false)?.actual?.rows.map(\.mark) == [.same, .same])
    }

    @Test func aFailedQueryShowsTheExpectedTableAlone() {
        let comparison = TableDiff.compare(expected: table(["n"], [[.int(1)]]), actual: nil, ordered: false)
        #expect(comparison?.actual == nil)
        #expect(comparison?.expected.rows.count == 1)
        #expect(TableDiff.compare(expected: .int(1), actual: nil, ordered: false) == nil)
    }

    @Test func errorLinesFindTheLinesTheRunnerNames() {
        let message = "Line 3: expected ':'\nRuntime error: boom (line 12)\nmodels/spot.cpp line 7: no member"
        let links = ErrorLines.links(in: message)
        #expect(links.map(\.line) == [3, 12, 7])
        #expect(links.map(\.path) == [nil, nil, "models/spot.cpp"])
        let ns = message as NSString
        #expect(links.map { ns.substring(with: NSRange(location: $0.start, length: $0.length)) } == ["Line 3", "line 12", "models/spot.cpp line 7"])
        #expect(ErrorLines.links(in: "deadline 4 passed").isEmpty, "only a whole word")
    }

    @Test func panelHeightStaysWithinTheRoom() {
        #expect(ResultsPanelLayout.clamp(220, available: 800) == 220)
        #expect(ResultsPanelLayout.clamp(900, available: 800) == 800 - ResultsPanelLayout.editorLeast)
        #expect(ResultsPanelLayout.clamp(10, available: 800) == ResultsPanelLayout.least)
    }

    @Test func panelHeightLeavesTheCodeItsShareAfterTheChrome() {
        // The handle and header come off first, then what the code keeps.
        #expect(ResultsPanelLayout.clamp(900, available: 800, chrome: 45) == 800 - 45 - ResultsPanelLayout.editorLeast)
        #expect(ResultsPanelLayout.clamp(220, available: 500, chrome: 45) == 220)
        // A small window: the default shrinks to fit, then the floor gives way before the code does.
        #expect(ResultsPanelLayout.clamp(ResultsPanelLayout.standard, available: 400, chrome: 45) == 400 - 45 - ResultsPanelLayout.editorLeast)
        #expect(ResultsPanelLayout.clamp(220, available: 260, chrome: 45) == 260 - 45 - ResultsPanelLayout.editorLeast)
        #expect(ResultsPanelLayout.clamp(220, available: 200, chrome: 45) == 0, "the code keeps its share")
        // The board stacked above the code: both panes keep their least heights and the divider.
        let boardAbove = ResultsPanelLayout.kept(boardAbove: true)
        #expect(boardAbove == 2 * ResultsPanelLayout.editorLeast + 8)
        #expect(ResultsPanelLayout.clamp(900, available: 800, chrome: 45, kept: boardAbove) == 800 - 45 - boardAbove)
    }

    @Test func inputsListOneArgumentPerLine() {
        let run = AppFixtures.run([("ex1", false, true)], status: .failed)
        let summary = RunSummary(run)
        #expect(summary.exampleInputs.count == 1)
        #expect(summary.failureInputLines == summary.exampleInputs.first)
        #expect(summary.failureInput == summary.exampleInputs.first?.joined(separator: ", "))
    }

    @Test func runSummaryNamesItsVerdict() {
        let failed = RunSummary(AppFixtures.run([("ex1", true, true), ("ex2", false, true), ("h1", true, false)], status: .failed))
        #expect(failed.verdict == "Wrong answer")
        #expect(failed.counts == "2 of 3 tests")
        let passed = RunSummary(AppFixtures.run([("ex1", true, true)], status: .passed))
        #expect(passed.verdict == "Accepted")
        #expect(passed.counts == "1 of 1 test")
        #expect(RunSummary(AppFixtures.run([], status: .runtimeError)).verdict == "Runtime error")
        #expect(RunSummary(AppFixtures.run([], status: .timeout)).verdict == "Time limit exceeded")
        #expect(RunSummary(AppFixtures.run([], status: .compileError)).counts == nil, "a run that reached no test has no count")
        let raised = CaseResult(testID: "ex1", passed: false, visible: true, args: [1], expected: 1, actual: nil, error: "boom", outcome: .error)
        #expect(RunSummary.verdict(failing: raised) == "Runtime error")
    }

    @Test func aRunSaysWhetherEveryTestPassedAndWhatRemains() {
        let all = RunSummary(AppFixtures.run([("ex1", true, true), ("ex2", true, true), ("h1", true, false)], status: .passed))
        #expect(all.allPassed && all.passedLine == "All 3 tests passed" && all.remainLine == nil && all.tabCount == "3/3")
        #expect(RunSummary(AppFixtures.run([("ex1", true, true)], status: .passed)).passedLine == "The test passed")
        let some = RunSummary(AppFixtures.run([("ex1", true, true), ("ex2", false, true), ("h1", true, false), ("h2", false, false)], status: .failed))
        #expect(!some.allPassed && some.passedLine == nil)
        #expect(some.passedOfTotal == "2 of 4 passed" && some.remainLine == "2 remain" && some.tabCount == "2/4")
        #expect(RunSummary.remainWords(1) == "1 remains" && RunSummary.remainWords(0) == nil)
        let broken = RunSummary(AppFixtures.run([], status: .compileError))
        #expect(!broken.allPassed && broken.passedOfTotal == nil && broken.tabCount == nil, "a run that reached no test has no count")
    }

    @Test func anInterviewCountsHiddenFailuresAndShowsNone() {
        #expect(ResultsTabs.hiddenChipTitle(failing: 3, table: false, shows: false) == "3 hidden tests")
        #expect(ResultsTabs.hiddenChipTitle(failing: 1, table: true, shows: false) == "1 hidden dataset")
        #expect(ResultsTabs.hiddenChipTitle(failing: 3, table: false, shows: true) == "Hidden test 1 of 3")
        #expect(ResultsTabs.hiddenChipTitle(failing: 1, table: false, shows: true) == "Hidden test")
        let kept = ResultsTabs.hiddenKept(failing: 2, table: false, interviewer: "Sam")
        #expect(kept.hasPrefix("2 hidden tests fail. In an interview, hidden tests are counted but never shown"))
        #expect(kept.hasSuffix("talk it through with Sam."))
        #expect(ResultsTabs.hiddenKept(failing: 1, table: true, interviewer: "Sam").hasPrefix("1 hidden dataset fails."))
        #expect(ResultsTabs.passedNote(hidden: 4, after: "Sam has seen this run.") == "Every test passed, the hidden ones too. Sam has seen this run.")
        #expect(ResultsTabs.passedNote(hidden: 0, after: nil) == "Every test passed.")
    }

    @Test func caseFieldsAreNamedAfterTheSignature() {
        let signature = Signature.function(FunctionSignature(name: "two_sum", params: [Param(name: "nums", type: .list(.int)), Param(name: "target", type: .int)], returns: .list(.int)))
        let fields = RunSummary.inputFields(of: [.array([.int(5), .int(-2)]), .int(9)], signature: signature)
        #expect(fields == [CaseField(name: "nums", value: "[5,-2]"), CaseField(name: "target", value: "9")])
        #expect(RunSummary.inputFields(of: [.int(1)], signature: signature) == [CaseField(name: nil, value: "1")], "a signature that doesn't line up names nothing")
        #expect(ResultsStrip.caseLine("Case 1", fields) == "On Case 1 · nums = [5,-2], target = 9")
    }

    @Test func afterARunTheFirstFailingCaseIsSelected() {
        let failed = RunSummary(AppFixtures.run([("ex1", true, true), ("ex2", false, true), ("h1", false, false)], status: .failed))
        #expect(ResultsTabs.selection(after: failed, custom: [], kept: .example(0)) == .example(1))
        let hiddenOnly = RunSummary(AppFixtures.run([("ex1", true, true), ("h1", false, false)], status: .failed))
        #expect(ResultsTabs.selection(after: hiddenOnly, custom: [("custom-1", true)], kept: nil) == .custom("custom-1"))
        #expect(ResultsTabs.selection(after: hiddenOnly, custom: [], kept: nil) == .hidden)
        let passed = RunSummary(AppFixtures.run([("ex1", true, true), ("ex2", true, true)], status: .passed))
        #expect(ResultsTabs.selection(after: passed, custom: [("custom-1", false)], kept: .custom("custom-1")) == .custom("custom-1"))
        #expect(ResultsTabs.selection(after: passed, custom: [], kept: .custom("gone")) == .example(0))
    }

    @Test func aTableNoteSaysHowRowsCompareAndWhatIsTinted() {
        let expected = table(["name"], [[.string("Ruth")], [.string("Lena")]])
        let actual = table(["name"], [[.string("Ines")], [.string("Ruth")], [.string("Lena")]])
        let comparison = try! #require(TableDiff.compare(expected: expected, actual: actual, ordered: false))
        #expect(ResultsTabs.tableNote(comparison, ordered: false) == "Rows can come in any order. The tinted row is only in your output.")
        #expect(ResultsTabs.tableNote(comparison, ordered: false, judge: "Your query returned 3 rows; expected 2.")
                == "Your query returned 3 rows; expected 2. Rows can come in any order. The tinted row is only in your output.")
        let same = try! #require(TableDiff.compare(expected: expected, actual: expected, ordered: true))
        #expect(ResultsTabs.tableNote(same, ordered: true) == "Rows must come in the order the question asks for.")
    }

    @Test @MainActor func anEditedExampleRunsAsATestOfItsOwnUntilRestored() throws {
        let model = PracticeFixtures.model(runner: RecordingRunner())
        let bench = try #require(model.customTests)
        #expect(bench.examples == [["[1,5,3]", "2"]])
        bench.setExampleField(0, field: 1, text: "4")
        #expect(bench.edited(example: 0)?.fields == ["[1,5,3]", "4"])
        #expect(bench.ownTests.isEmpty, "an edited example isn't one of the person's own")
        #expect(bench.runnable.map(\.id) == [CustomTestBench.exampleID(0)])
        let copy = bench.add(copying: bench.fields(ofExample: 0))
        #expect(bench.ownTests.map(\.id) == [copy] && bench.number(of: copy) == 1)
        bench.restoreExample(0)
        #expect(bench.edited(example: 0) == nil && bench.fields(ofExample: 0) == ["[1,5,3]", "2"])
    }
}
