import AppKit
import Foundation
import OpenGrindCore
import OpenGrindLLM
import OpenGrindSession
import SwiftUI
import Testing
@testable import OpenGrindApp

/// The Codebase room's views over `CodebaseSession`: what the output may show, that the editor's events reach the
/// work log, and that only a With AI room has an assistant.
@MainActor
enum Codebase {
    static func question() -> CodebaseQuestion {
        var dossier = AppFixtures.dossier()
        // Only the class's name matters here: the runner is a stand-in.
        dossier.signature = .design(DesignSignature(className: "Sheet", constructor: [], methods: []))
        dossier.tests = [
            TestCase(id: "fix-example", args: [1], expected: "one", visible: true, stage: "fix"),
            TestCase(id: "fix-column-zz-narrow-edge", args: ["SECRET-INPUT"], expected: "SECRET-EXPECTED", visible: false, note: "SECRET-NOTE", stage: "fix"),
            TestCase(id: "build-example", args: [2], expected: "two", visible: true, stage: "build"),
            TestCase(id: "scale-example", args: [3], expected: "three", visible: true, stage: "scale"),
            TestCase(id: "scale-ladder-of-diamonds", args: [3], expected: "big", visible: false, stage: "scale", timeMs: .all(4000)),
            TestCase(id: "scale-empty-sheet-edge", args: ["SECRET-SCALE-INPUT"], expected: "x", visible: false, stage: "scale"),
        ]
        dossier.examples = [
            Example(input: "1", output: "\"one\"", stage: "fix"),
            Example(input: "2", output: "\"two\"", stage: "build"),
            Example(input: "3", output: "\"three\"", stage: "scale"),
        ]
        return CodebaseQuestion(
            id: "cb-fixture", title: "Fixture", summary: "", difficulty: .medium, track: "projects", topic: "engines", statement: "The brief.",
            formats: [.inheritedProject, .onYourOwn],
            phases: [
                CodebasePhase(id: "fix", title: "Fix the bugs", kind: .fix, brief: "Fix them."),
                CodebasePhase(id: "build", title: "Build it", kind: .build, brief: "Build it."),
                CodebasePhase(id: "scale", title: "Scale it", kind: .scale, brief: "Make it fast."),
            ],
            start: [.python: BuildProject(language: .python, files: ["solution.py": "import pkg\n", "pkg/a.py": "x = 1\n",
                                                                     "pkg/sheet.py": "class Sheet:\n    pass\n"], entry: "solution.py")],
            explain: [], methodPhases: [:], dossier: dossier, testsMissing: false)
    }

    static func model(_ format: CodebaseFormat, runner: any CodeRunner = FailingHiddenRunner(), store: SessionStore? = nil) throws -> PracticeModel {
        let assistant = format.withAI ? AppModel.demoAssistant(for: format, pacing: .instant) : nil
        let session = try CodebaseSession(question: question(), format: format, language: .python, runner: runner, clock: ManualClock(), assistant: assistant)
        let model = PracticeModel(
            problem: session.question.dossier, language: .python, isRandom: false, settings: OpenGrindSettings(), runner: runner, store: store,
            clock: ManualClock(), appIsDark: false, codebase: session)
        model.codeSource = { nil }
        model.projectSource = { nil }
        return model
    }

    static func wait(_ done: () -> Bool) async {
        try? await eventually { done() }
    }

    /// Runs until every phase is open (three runs with the stand-in runner), and returns each run.
    static func runToTheEnd(_ model: PracticeModel) async -> [CodebaseRun] {
        guard let session = model.codebase?.session else { return [] }
        var runs: [CodebaseRun] = []
        for _ in 0..<3 {
            let before = session.log.lines.count
            model.run()
            await wait { session.log.lines.count > before && !model.isRunningCode }
            if let run = session.lastRun { runs.append(run) }
        }
        return runs
    }
}

/// Passes the examples, fails every hidden test, and prints in each.
final class FailingHiddenRunner: CodeRunner {
    func availableLanguages() async -> [CodeLanguage] { [.python] }
    func run(code: String, language: CodeLanguage, dossier: ProblemDossier, tests: [TestCase]) async -> RunResult {
        let cases = tests.map { test in
            var result = CaseResult(testID: test.id, passed: test.visible, visible: test.visible, args: test.args, expected: test.expected,
                                    actual: test.visible ? test.expected : .string("SECRET-ACTUAL"))
            result.stdout = "printed by \(test.id) \(test.args)"
            if !test.visible { result.error = "SECRET-ERROR" }
            return result
        }
        return RunResult(status: cases.allSatisfy(\.passed) ? .passed : .failed, language: language, cases: cases, wallTimeMs: 3)
    }
}

@MainActor
struct CodebaseRoomTests {
    @Test func theOutputNeverShowsWhatAHiddenTestHeld() async throws {
        let model = try Codebase.model(.onYourOwn)
        let codebase = try #require(model.codebase)
        let runs = await Codebase.runToTheEnd(model)
        #expect(runs.count == 3 && codebase.session.progress.open.count == 3)
        let rows = runs.flatMap { CodebaseRoom.rows(of: $0, question: codebase.question, language: .python) }
        #expect(!rows.flatMap(\.tests).contains { $0.kind == .hidden }, "a run of the round has no hidden test to show")
        let large = try #require(rows.flatMap(\.tests).first { $0.kind == .large })
        #expect(large.name == "Large test 1" && !large.passed && large.example == nil && large.actual == nil && large.error == nil)
        let shown = "\(rows) \(runs.map(CodebaseRoom.printed(of:)))"
        for secret in ["SECRET-INPUT", "SECRET-EXPECTED", "SECRET-NOTE", "SECRET-ACTUAL", "SECRET-ERROR", "SECRET-SCALE", "fix-column-zz", "ladder-of-diamonds", "empty-sheet-edge"] {
            #expect(!shown.contains(secret), "\(secret) reached the output")
        }
        // The example's own values are the room's to show.
        #expect(rows.first?.tests.first { $0.id == "fix-example" }?.example?.output == "\"one\"")
        #expect(CodebaseRoom.printed(of: try #require(runs.first)).contains("fix-example"))
    }

    /// What the output view itself draws: no hidden test is counted or named before Finish, and a large test is its number and
    /// its time. The work log's run lines count only what each run judged.
    @Test func theOutputViewAndTheWorkLogCountNoHiddenTest() async throws {
        let model = try Codebase.model(.onYourOwn)
        let codebase = try #require(model.codebase)
        let runs = await Codebase.runToTheEnd(model)
        let output = CodebaseOutput(model: model, codebase: codebase)
        let text = runs.flatMap(output.drawnText).joined(separator: "\n")
        #expect(!text.contains("Hidden") && !text.contains("hidden test"), "\(text)")
        #expect(text.contains("Large test 1 · "), "\(text)")
        for secret in ["fix-column-zz", "ladder-of-diamonds", "empty-sheet-edge", "SECRET"] {
            #expect(!text.contains(secret), "\(secret) is on screen")
        }
        var counts: [Int] = []
        for line in codebase.session.log.lines { if case .run(_, _, let of) = line.action { counts.append(of) } }
        #expect(counts == [1, 2, 4], "examples, then the scale phase's large test; never a hidden one")
        let log = try codebase.session.log.jsonLines()
        #expect(!log.contains("column-zz") && !log.contains("empty-sheet"))
    }

    @Test func finishJudgesEveryTestAndHistoryShowsCountsPerPhase() async throws {
        let temp = TemporaryDirectory("opengrind-codebase-finish")
        let store = SessionStore(paths: OpenGrindPaths(root: temp.url))
        let model = try Codebase.model(.onYourOwn, store: store)
        let codebase = try #require(model.codebase)
        _ = await Codebase.runToTheEnd(model)
        #expect(codebase.session.verdict == nil)
        let id = try #require(await model.finish())
        let verdict = try #require(codebase.session.verdict)
        #expect(Set(verdict.dossier.tests.map(\.id)) == Set(codebase.question.dossier.tests.map(\.id)), "Finish judged every test")
        let saved = try #require(try store.load(id: id).directory.readCodebase())
        #expect(saved.phasesPassed == ["build"], "the verdict's phases: fix and scale each failed a held-back test")
        #expect(!codebase.session.isJudgedDone && model.solved == nil, "a Finish not all done shows no solve card")
        let lines = CodebaseVerdictSection.lines(saved)
        #expect(lines == [
            "Fix the bugs: not passed · examples 1 of 1 · hidden tests 0 of 1",
            "Build it: passed · examples 1 of 1",
            "Scale it: not passed · examples 1 of 1 · hidden tests 0 of 1 · large tests 0 of 1",
        ])
        for secret in ["column-zz", "ladder", "empty-sheet", "SECRET"] { #expect(!lines.joined().contains(secret)) }
        #expect(try store.load(id: id).entry.practice?.finalTally?.passedEveryTest == false)
    }

    @Test func theRoomOpensOnTheFileThatHoldsTheClass() throws {
        let model = try Codebase.model(.onYourOwn)
        #expect(model.codebase?.files.activeFile == "pkg/sheet.py")
    }

    @Test func openingFilesIsNotWorkAndARenameIsOneLine() throws {
        let model = try Codebase.model(.onYourOwn)
        let codebase = try #require(model.codebase)
        model.showFile("pkg/a.py")
        #expect(!model.hasWork, "reading isn't worth a History row")
        #expect(model.renameItem("pkg/a.py", to: "b.py") == nil)
        #expect(codebase.session.log.lines.last?.action == .rename(file: "pkg/a.py", to: "pkg/b.py"))
        #expect(model.hasWork)
    }

    @Test func anOpenedErrorLineIsMarkedUntilAnotherFileAnEditOrARun() throws {
        let model = try Codebase.model(.onYourOwn)
        model.openLocation(BuildErrorLocation(path: "pkg/a.py", line: 1))
        #expect(model.marksErrorLine)
        model.showFile("solution.py")
        #expect(!model.marksErrorLine, "another file")
        model.openLocation(BuildErrorLocation(path: "pkg/a.py", line: 1))
        model.handleEditorEvent(.fileChange(path: "pkg/a.py", code: "x = 2\n"))
        #expect(!model.marksErrorLine, "an edit")
    }

    @Test func revertingAFileAsksFirstAndIsAnEditInTheWorkLog() throws {
        let model = try Codebase.model(.onYourOwn)
        let codebase = try #require(model.codebase)
        model.handleEditorEvent(.fileChange(path: "pkg/a.py", code: "x = 2\n"))
        #expect(model.createFile(name: "b", in: "pkg") == nil)
        #expect(model.deleteItem("pkg/sheet.py") == nil)
        let changes = try #require(model.projectChanges)
        #expect(changes.files.map(\.path) == ["pkg/a.py", "pkg/b.py", "pkg/sheet.py"])
        #expect(changes.status(of: "pkg/sheet.py") == .removed && changes.touches(folder: "pkg"))
        model.handleEditorEvent(.fileRevert(path: "pkg/a.py"))
        #expect(model.finder.revertAsked == "pkg/a.py", "Revert asks first")
        let question = RevertQuestion(path: "pkg/a.py", status: .changed)
        #expect(question.title == "Revert a.py?" && question.action == "Revert")
        #expect(RevertQuestion(path: "pkg/b.py", status: .added).message.contains("your edits in it are lost"), "a new file's Revert deletes it and says so")
        model.revertFile("pkg/a.py")
        #expect(model.finder.revertAsked == nil)
        #expect(codebase.session.project.files["pkg/a.py"] == "x = 1\n" && codebase.files.project.files["pkg/a.py"] == "x = 1\n")
        #expect(codebase.session.log.lines.last?.action == .edit(file: "pkg/a.py", added: 1, removed: 1))
        model.revertFile("pkg/sheet.py")
        #expect(codebase.session.project.files["pkg/sheet.py"] == "class Sheet:\n    pass\n")
        #expect(codebase.files.activeFile == "pkg/sheet.py", "a file brought back shows")
        model.revertFile("pkg/b.py")
        #expect(model.projectChanges?.files.isEmpty == true)
        #expect(!model.canRevert("pkg/a.py"), "nothing left to revert")
    }

    @Test func runningWithoutTheHiddenTestsSaysSo() async throws {
        var question = Codebase.question()
        question.testsMissing = true
        question.dossier.tests.removeAll { !$0.visible }
        let session = try CodebaseSession(question: question, format: .onYourOwn, language: .python, runner: FailingHiddenRunner(), clock: ManualClock())
        let model = PracticeModel(
            problem: question.dossier, language: .python, isRandom: false, settings: OpenGrindSettings(), runner: FailingHiddenRunner(), store: nil,
            clock: ManualClock(), appIsDark: false, codebase: session)
        model.codeSource = { nil }
        model.projectSource = { nil }
        model.run()
        await Codebase.wait { session.lastRun != nil && !model.isRunningCode }
        let output = CodebaseOutput(model: model, codebase: try #require(model.codebase))
        #expect(output.drawnText(try #require(session.lastRun)).joined().contains("The hidden and large tests aren't downloaded yet"))
        #expect(await session.finish() == nil, "Finish can't judge without them")
    }

    @Test func theTestsViewShowsOnlyTheOpenPhasesExamples() throws {
        let model = try Codebase.model(.onYourOwn)
        let codebase = try #require(model.codebase)
        #expect(codebase.visibleExamples.map(\.output) == ["\"one\""])
        #expect(!CodebaseTaskContent.markdown(codebase).contains("Build it"))
    }

    @Test func opensEditsPastesAndCopiesReachTheWorkLog() async throws {
        let model = try Codebase.model(.inheritedProject)
        let codebase = try #require(model.codebase)
        model.showFile("pkg/a.py")
        model.handleEditorEvent(.fileChange(path: "pkg/a.py", code: "x = 2\n"))
        codebase.prompt = "What does a.py do?"
        model.askAssistant()
        await Codebase.wait { codebase.session.chat.last?.state == .done }
        let turn = try #require(codebase.session.chat.last)
        model.copyFromAssistant(turn: turn.id, block: 0)
        let block = turn.reply.codeBlocks[0]
        model.handleEditorEvent(.filePaste(path: "pkg/a.py", pasted: block, code: "x = 2\n" + block))
        let kinds = codebase.session.log.lines.map(\.action.kind)
        #expect(kinds == ["open", "edit", "prompt", "attach", "lookup", "reply", "copy", "paste"],
                "the open file goes with the prompt, and the demo assistant searches once before it answers")
        #expect(codebase.session.log.lines[3].action == .attach(prompt: 3, what: .file, target: "pkg/a.py", lines: 1))
        guard case .paste(_, _, let reply)? = codebase.session.log.lines.last?.action else { Issue.record("no paste"); return }
        #expect(reply == turn.replyLine)
        #expect(codebase.session.project.files["pkg/a.py"] == "x = 2\n" + block)
    }

    @Test func definitionsUsagesAndBackMoveTheRoom() throws {
        let model = try Codebase.model(.inheritedProject)
        let codebase = try #require(model.codebase)
        model.showFile("solution.py")
        model.handleEditorEvent(.cursor(line: 1, column: 8))
        model.handleEditorEvent(.fileDefinition(to: CodePlace(path: "pkg/sheet.py", line: 1, column: 6), length: 5,
                                                from: CodePlace(path: "solution.py", line: 1, column: 7)))
        #expect(codebase.files.activeFile == "pkg/sheet.py")
        #expect(codebase.session.log.lines.last?.action == .open(file: "pkg/sheet.py"))
        #expect(model.navigation.back == [CodePlace(path: "solution.py", line: 1, column: 7)])
        model.handleEditorEvent(.fileUsages(name: "Sheet", found: [.init(path: "solution.py", line: 1, column: 7, length: 5, text: "import Sheet")]))
        #expect(model.finder.showsSearch && model.finder.usagesOf == "Sheet")
        #expect(model.finder.results.usageSummary == "1 usage in 1 file")
        model.handleEditorEvent(.fileHistory(back: true))
        #expect(codebase.files.activeFile == "solution.py")
        #expect(model.navigation.canGoForward)
        model.handleEditorEvent(.fileHistory(back: false))
        #expect(codebase.files.activeFile == "pkg/sheet.py")
        model.showProjectSearch()
        #expect(model.finder.usagesOf == nil, "Search in files goes back to the search")
    }

    @Test func onlyAWithAIRoomHasAnAssistant() async throws {
        let alone = try Codebase.model(.onYourOwn)
        let codebase = try #require(alone.codebase)
        #expect(codebase.session.rights == nil)
        codebase.prompt = "Help"
        alone.askAssistant()
        try? await Task.sleep(for: .milliseconds(50))  // quiet: nothing more happens
        #expect(codebase.session.chat.isEmpty)
        // On your own never builds a model, and a With AI format won't start without one.
        #expect(try await AppModel.demoAssistant(for: .inheritedProject, pacing: .instant).strong != nil)
        #expect(throws: CodebaseSessionError.self) {
            try CodebaseSession(question: Codebase.question(), format: .inheritedProject, language: .python, runner: FailingHiddenRunner())
        }
        // Help needs a Learn round, which a Codebase question doesn't have yet.
        #expect(alone.helpDossier == nil)
    }

    @Test func anAppRunsHeadlineSaysHowItEnded() {
        #expect(CodebaseAppRun.headline(.failed, passed: 1, of: 3) == "2 of 3 tests failed")
        #expect(CodebaseAppRun.headline(.passed, passed: 3, of: 3) == "All 3 tests passed")
        #expect(CodebaseAppRun.headline(.compileError, passed: 0, of: 3) == "Didn't compile")
        #expect(CodebaseAppRun.headline(.timeout, passed: 1, of: 3) == "Timed out")
    }

    @Test func aTestsOutputDisclosureCountsItsLines() {
        #expect(CodebaseOutput.outputLabel("one") == "Output (1 line)")
        #expect(CodebaseOutput.outputLabel("one\ntwo\n[… 3 more lines not shown]") == "Output (2+ lines)")
        #expect(CodebaseOutput.outputLabel("one\ntwo") == "Output (2 lines)")
    }

    @Test func aReplySplitsIntoProseAndNumberedBlocks() {
        let segments = CodebaseReplySegments.split("Look:\n```python\na = 1\n```\nThen\n~~~\nb = 2\n~~~")
        #expect(segments == [.text("Look:"), .code("a = 1", index: 0), .text("Then"), .code("b = 2", index: 1)])
    }

    @Test func thePageSendsAPasteWithTheWholeFile() {
        let message = EditorMessage(body: ["type": "paste", "text": "b", "code": "ab", "version": 3, "path": "a.py"])
        #expect(message == .paste(text: "b", code: "ab", version: 3, path: "a.py"))
    }

    @Test func searchingAIAsksForTheWithAIQuestions() {
        #expect(CatalogRepository.asksForAI("ai"))
        #expect(CatalogRepository.asksForAI("with AI"))
        #expect(!CatalogRepository.asksForAI("chain"))
    }

    @Test func thePlansAssistedEstimateIsReadAndNothingStandsInForIt() throws {
        let estimates = try JSONDecoder().decode(PlanState.Estimates.self, from: Data(#"{"lesson": 4, "assisted": 2}"#.utf8))
        #expect(estimates.assisted == 2 && estimates.assistedInterview == nil)
        let none = try JSONDecoder().decode(PlanState.Estimates.self, from: Data(#"{"lesson": 4}"#.utf8))
        #expect(none.assisted == nil)
    }

    @Test func theTourListsADifficultyAsTheCatalogReadsIt() {
        // The tour's own listing once wrote every question as level 1, so the page said Easy for a medium question.
        // The Publisher's numbers (jobs/publish/model.py): easy 1, medium 2, hard 3.
        #expect([Difficulty.easy, .medium, .hard].map(CodebaseRoomTour.level) == [1, 2, 3])
    }

    // 27 Nov: two large tests failed on wrong answers, the room showed a time and a cross, and the person went after speed.
    @Test func aFailedTestSaysWhyAndEachHasACopyThatNamesItsOwnInputAndOutput() async throws {
        let model = try Codebase.model(.onYourOwn)
        let codebase = try #require(model.codebase)
        let runs = await Codebase.runToTheEnd(model)
        let rows = runs.flatMap { CodebaseRoom.rows(of: $0, question: codebase.question, language: .python) }
        let large = try #require(rows.flatMap(\.tests).first { $0.kind == .large })
        #expect(large.failure == .wrong, "it returned a wrong answer: not a speed problem")
        #expect(CodebaseOutput.largeLine(large) == "Large test 1 · wrong answer")
        var slow = large
        slow.failure = .slow; slow.timedOut = true; slow.limitMs = 4000
        #expect(CodebaseOutput.largeLine(slow) == "Large test 1 · too slow · over 4.0 s")
        // How long it took goes beside the cause, so a wrong answer near the limit says so.
        var timed = large
        timed.timeMs = 3900; timed.limitMs = 4000
        #expect(CodebaseOutput.largeLine(timed) == "Large test 1 · wrong answer · 3.9 s of 4.0 s")
        slow.timeMs = 4600
        #expect(CodebaseOutput.largeLine(slow) == "Large test 1 · too slow · 4.6 s, over 4.0 s")
        for (why, words) in [(CodebaseTestFailure.crashed, "crashed"), (.memory, "out of memory")] {
            var one = large
            one.failure = why
            #expect(CodebaseOutput.largeLine(one) == "Large test 1 · \(words)")
        }
        // A large test's Copy says how it ended and that its input is kept back; it never holds the input.
        #expect(large.copyText.hasPrefix("Test: Large test 1\nResult: wrong answer\nInput: a large file the room keeps back; it is not shown"))
        #expect(!large.copyText.contains("SECRET"))
        // A failed example's Copy has its own labelled input, expected and actual: pasting one test's input beside another's output was a bug.
        let example = try #require(rows.flatMap(\.tests).first { $0.id == "fix-example" })
        var failed = example
        failed.passed = false; failed.failure = .wrong; failed.actual = "\"nine\""; failed.actualValue = .string("nine")
        #expect(CodebaseRoom.copyText(failed) == "Test: fix-example\nResult: wrong answer\nInput: 1\nExpected: \"one\"\nActual: \"nine\"")
        // Its Ask attaches the same labelled lines, under the test's name; a large test's input stays held back there too.
        #expect(CodebaseRoom.failureNote(failed) == CodebaseFailureNote(test: "fix-example", message: "Result: wrong answer\nInput: 1\nExpected: \"one\"\nActual: \"nine\""))
        #expect(!CodebaseRoom.failureNote(large).message.contains("SECRET"))
        // Failing tests lead a phase's list; the passing ones follow.
        let row = CodebaseOutputRow(id: "p", title: "P", tests: [example, large, failed])
        #expect(CodebaseOutput.failing(row).map(\.id) == [large.id, failed.id])
        #expect(CodebaseOutput.passedExamples(row).map(\.id) == [example.id])
    }

    @Test func runSaysWhyItIsOffWhileOnlyAnExplainPhaseIsOpen() throws {
        var question = Codebase.question()
        question.phases.insert(CodebasePhase(id: "explain", title: "Explain", kind: .explain, brief: "Say what it does.\nThen more."), at: 0)
        question.explain = (1...3).map { CodebaseExplainQuestion(id: "q\($0)", phase: "explain", question: "Question \($0)?") }
        let progress = CodebaseProgress(question: question, format: .onYourOwn)
        #expect(progress.openTestPhases.isEmpty)
        #expect(progress.runLockedReason == "Submit your 3 answers to open step 2 and Run.", "worded from step numbers, never from a phase's title")
        #expect(progress.runLockedNote == "opens in step 2")
        #expect(CodebaseProgress(question: Codebase.question(), format: .onYourOwn).runLockedReason == nil, "with tests to run it says nothing")
        #expect(CodebaseTaskContent.firstLine("Say what it does.\nThen more.") == "Say what it does.")
    }

    // Continue is on the newest cut reply only, and off while a reply is on its way, including the moment before the session starts it.
    @Test func continueIsOnTheNewestCutReplyAndOffWhileOneComes() async throws {
        let model = try Codebase.model(.inheritedProject)
        let codebase = try #require(model.codebase)
        codebase.prompt = "ok " + CodebaseDemoAssistant.longAnswerPrompt
        model.askAssistant()
        await Codebase.wait { codebase.session.chat.last?.state == .done }
        let cut = try #require(codebase.session.chat.last)
        #expect(cut.cut == .limit && codebase.offersContinue(cut))
        codebase.isContinuing = true
        #expect(!codebase.offersContinue(cut), "set the moment Continue is pressed, so a second click finds it")
        codebase.isContinuing = false
        codebase.prompt = "and another thing"
        model.askAssistant()
        await Codebase.wait { codebase.session.chat.count == 2 && codebase.session.chat.last?.state == .done }
        #expect(!codebase.offersContinue(codebase.session.chat[0]), "an older reply has no Continue")
    }

    @Test func theQuestionsTabCountsDraftsAndTheBriefLeadsAgainWhenAPhaseOpens() throws {
        var question = Codebase.question()
        question.phases.insert(CodebasePhase(id: "explain", title: "Explain", kind: .explain, brief: "Say what a.py does, and sheet.py."), at: 0)
        question.explain = [CodebaseExplainQuestion(id: "what", phase: "explain", question: "What does it do?"),
                            CodebaseExplainQuestion(id: "why", phase: "explain", question: "Why?")]
        let session = try CodebaseSession(question: question, format: .onYourOwn, language: .python, runner: FailingHiddenRunner(), clock: ManualClock())
        let codebase = CodebaseRoom(session: session)
        #expect(codebase.taskTab == .brief, "it opens on the brief")
        #expect(codebase.answersDue && codebase.openQuestion == "what")
        #expect(CodebaseTaskContent.nextCard(codebase)?.title == "Next: 2 questions about a.py and sheet.py")
        codebase.chooseTab(.questions)
        codebase.setDraft("what", "It counts. sheet.py 1")
        #expect(codebase.answeredCount == 1 && codebase.questionCount == 2, "a draft counts as answered")
        #expect(CodebaseTaskContent.tabTitle(.questions, codebase) == "Questions 1/2")
        #expect(codebase.citations("what") == [CodebaseLines(path: "pkg/sheet.py", first: 1, last: 1)])
        codebase.selection = CodebaseLines(path: "pkg/a.py", first: 1, last: 1)
        #expect(codebase.canCite && codebase.openQuestionNumber == 1)
        // Submit saves each in order; the last opens Fix, whose brief leads.
        codebase.setDraft("why", "Because.")
        try codebase.submitAnswers()
        #expect(session.progress.current?.id == "fix")
        #expect(codebase.taskTab == .brief, "a new phase's brief leads")
        #expect(!codebase.answersDue && codebase.openQuestion == nil)
        #expect(CodebaseTaskContent.tabTitle(.questions, codebase) == "Your answers 2/2")
        #expect(CodebaseTaskContent.nextCard(codebase) == nil)
    }

    @Test func aLargeTestSaysItsTimeAgainstItsLimit() {
        let test = CodebaseOutputRow.Test(id: "scale-chain", passed: true, timeMs: 1400, limitMs: 4000, timedOut: false)
        #expect(CodebaseOutput.time(test) == "1.4 s of 4.0 s")
        var slow = test
        slow.timedOut = true
        slow.passed = false
        #expect(CodebaseOutput.time(slow) == "ran out of time (4.0 s)")
    }

    @Test func aReplyIsUnreadUntilTheFullPanelShowsIt() async throws {
        let model = try Codebase.model(.inheritedProject)
        let codebase = try #require(model.codebase)
        #expect(!codebase.hasUnread())
        codebase.prompt = "What does a.py do?"
        model.askAssistant()
        #expect(!codebase.hasUnread(), "a reply still being written isn't unread yet")
        await Codebase.wait { codebase.session.chat.last?.state == .done }
        #expect(codebase.hasUnread())
        // Nothing showed it, so the hidden column's tile and the strip keep saying so.
        try? await Task.sleep(for: .milliseconds(20))  // quiet: nothing more happens
        #expect(codebase.hasUnread())
        #expect(CodebaseSideState(model: model, codebase: codebase).news == "New reply")
        codebase.repliesSeen()
        #expect(!codebase.hasUnread())
        #expect(CodebaseSideState(model: model, codebase: codebase).news == nil)
        // An Interview's interviewer lines count the same way, and what was seen stays seen.
        #expect(codebase.hasUnread(said: 2))
        codebase.saidSeen(1)
        #expect(codebase.hasUnread(said: 2))
        codebase.saidSeen(2)
        codebase.saidSeen(1)
        #expect(!codebase.hasUnread(said: 2))
    }

    @Test func expectedAndGotPrintAlikeWithTheDifferenceMarked() {
        // A bug showed `expected [null, null, "2"]` against `got [null,null,"2"]`: two renderers.
        #expect(CodebaseRoom.render(.array([.null, .null, .string("2")])) == "[null, null, \"2\"]")
        let c = ValueComparison.compare(expected: .array([.null, .null, .string("2")]), got: .array([.null, .null, .string("#ERROR!")]))
        #expect(c.expected.map(\.text).joined() == "[null, null, \"2\"]")
        #expect(c.got.map(\.text).joined() == "[null, null, \"#ERROR!\"]")
        #expect(c.expected.filter(\.differs).map(\.text) == ["\"2\""])
        #expect(c.got.filter(\.differs).map(\.text) == ["\"#ERROR!\""])
        // A shorter list: the item it lacks is the difference.
        let short = ValueComparison.compare(expected: .array([.int(1), .int(2)]), got: .array([.int(1)]))
        #expect(short.expected.filter(\.differs).map(\.text) == ["2"])
        #expect(short.got.allSatisfy { !$0.differs })
        // Anything but two lists differs whole, or not at all.
        #expect(ValueComparison.compare(expected: .string("a"), got: .string("a")).got == [.init(text: "\"a\"")])
        #expect(ValueComparison.compare(expected: .int(3), got: .string("3")).got == [.init(text: "\"3\"", differs: true)])
    }

    @Test func seenCountsOnlyGrowAndAReplySplitsProseFromCode() {
        var seen = CodebaseSeen()
        #expect(!seen.hasUnread(replies: 0, said: 0))
        seen.mark(replies: 3)
        #expect(!seen.hasUnread(replies: 3, said: 0) && seen.hasUnread(replies: 4, said: 0))
        let segments = CodebaseReplySegments.split("```python\nprint(1)\n```\nHere is   a small\ncheck.")
        #expect(segments.first == .code("print(1)", index: 0))
        #expect(segments.last == .text("Here is   a small\ncheck."))
    }
}
