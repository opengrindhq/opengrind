import AppKit
import Foundation
import OpenGrindCore
import OpenGrindSession
import Testing
@testable import OpenGrindApp

@MainActor
private enum Room {
    static let blueprint = BuildBlueprint(
        formats: [.classic, .machineCoding, .implementation],
        scenario: BuildScenario(opener: "Design a shelf.", brief: "A shelf holds books."),
        requirements: [
            BuildRequirement(id: "fill", stage: "fill", text: "Books go on the left.", ask: "Where do books go?", answer: "On the left."),
            BuildRequirement(id: "said", stage: "fill", text: "It is one shelf.", ask: "How many?", answer: "One.", volunteer: true),
            BuildRequirement(id: "empty", stage: "empty", text: "Taking the last book empties it.", ask: "What empties it?", answer: "The last book."),
        ],
        stages: [
            BuildStage(id: "fill", title: "Fill", goal: "Put books on."),
            BuildStage(id: "empty", title: "Empty", goal: "Take books off."),
            BuildStage(id: "tag", title: "Tag", goal: "Name books."),
        ],
        twists: [BuildTwist(id: "tag", say: "Now books have tags.", listenFor: ["A tag is its own thing."], stage: "tag")],
        design: BuildDesign(overview: "A shelf and its books."),
        methodStages: ["put": "fill", "take": "empty", "name_of": "tag"],
        methodNotes: ["put": "Adds a book."])

    static func dossier() -> ProblemDossier {
        var dossier = AppFixtures.dossier(id: "shelf-of-books", title: "Shelf")
        dossier.signature = .design(DesignSignature(className: "Shelf", constructor: [], methods: [
            .init(name: "put", params: [], returns: .int), .init(name: "take", params: [], returns: .int), .init(name: "name_of", params: [], returns: .string),
        ]))
        dossier.tests = [
            TestCase(id: "fill-a", args: [], expected: 1, visible: true, stage: "fill"),
            TestCase(id: "fill-b", args: [], expected: 1, visible: false, stage: "fill"),
            TestCase(id: "empty-a", args: [], expected: 1, visible: true, stage: "empty"),
            TestCase(id: "tag-a", args: [], expected: 1, visible: true, stage: "tag"),
        ]
        dossier.examples = [Example(input: "a", output: "b", stage: "fill"), Example(input: "c", output: "d", stage: "empty")]
        dossier.build = blueprint
        return dossier
    }

    static func model(
        _ format: BuildFormat, runner: any CodeRunner = RecordingRunner(), store: SessionStore? = nil, drafts: BuildDraftStore? = nil, testsMissing: Bool = false,
        language: CodeLanguage = .python
    ) -> PracticeModel {
        let model = PracticeModel(
            problem: dossier(), language: language, isRandom: false, settings: OpenGrindSettings(), runner: runner, store: store,
            clock: ManualClock(), appIsDark: false, buildFormat: format, buildDrafts: drafts, testsMissing: testsMissing)
        model.codeSource = { nil }
        model.projectSource = { nil }
        return model
    }

    static func runAndWait(_ model: PracticeModel) async {
        let before = model.runs
        model.run()
        try? await eventually("the run finished") { model.runs != before && !model.isRunningCode }
    }

    static func text(_ model: PracticeModel) -> String {
        model.build.map { $0.files.project.files[$0.files.entry] ?? "" } ?? ""
    }
}

@Suite("Editor bridge in a project")
struct EditorProjectBridgeTests {
    @Test func messagesCarryTheFile() {
        #expect(EditorMessage(body: ["type": "change", "code": "x", "version": NSNumber(value: 3), "path": "models/spot.py"])
            == .change(code: "x", version: 3, path: "models/spot.py"))
        #expect(EditorMessage(body: ["type": "run", "code": "x", "version": NSNumber(value: 4), "path": "a.py"]) == .run(code: "x", version: 4, path: "a.py"))
        #expect(EditorMessage(body: ["type": "cursor", "line": NSNumber(value: 2), "column": NSNumber(value: 1), "path": "a.py"])
            == .cursor(line: 2, column: 1, path: "a.py"))
    }

    @Test func aSingleDocumentsMessagesHaveNoFile() {
        #expect(EditorMessage(body: ["type": "change", "code": "x", "version": NSNumber(value: 3)]) == .change(code: "x", version: 3, path: nil))
    }

    @Test func theStartingProjectReachesThePage() throws {
        let tricky = "print(`a` + \"\\\\\")\n"
        var configuration = EditorConfiguration(code: "unused", language: .python, settings: EditorSettings(), appIsDark: false)
        #expect(!configuration.userScriptSource.contains("project"))
        configuration.project = .init(files: ["b.py": tricky, "a.py": "x"], active: "b.py")
        let source = configuration.userScriptSource
        let body = try #require(source.split(separator: " = ", maxSplits: 1).last).dropLast()
        let object = try #require(try JSONSerialization.jsonObject(with: Data(body.utf8)) as? [String: Any])
        let project = try #require(object["project"] as? [String: Any])
        #expect(project["active"] as? String == "b.py")
        let files = try #require(project["files"] as? [[String: String]])
        #expect(files.map { $0["path"] } == ["a.py", "b.py"], "sorted, so the same project gives the same page")
        #expect(files[1]["code"] == tricky)
    }
}

@Suite("Error locations")
struct BuildErrorLocationTests {
    let project = BuildProject(language: .python, files: ["solution.py": "", "models/spot.py": ""], entry: "solution.py")

    @Test func theEntryFileIsNamedByItsLineAlone() {
        #expect(BuildErrorLocation.find(in: "Line 12: NameError", project: project) == .init(path: "solution.py", line: 12))
        #expect(BuildErrorLocation.find(in: "ValueError: bad (line 7)", project: project) == .init(path: "solution.py", line: 7))
    }

    @Test func anotherFileIsNamedByItsPath() {
        #expect(BuildErrorLocation.find(in: "models/spot.py line 3: SyntaxError", project: project) == .init(path: "models/spot.py", line: 3))
        #expect(BuildErrorLocation.find(in: "KeyError (models/spot.py line 9)", project: project) == .init(path: "models/spot.py", line: 9))
        #expect(BuildErrorLocation.find(in: "Runtime error: boom (models/spot.py line 9)", project: project) == .init(path: "models/spot.py", line: 9))
    }

    @Test func aPathOutsideTheProjectIsNotOpened() {
        #expect(BuildErrorLocation.find(in: "/usr/lib/thing.py line 4: oops", project: project) == nil)
        #expect(BuildErrorLocation.find(in: "No line number here", project: project) == nil)
    }

    @Test func aRunsMessageComesBeforeItsTests() {
        let result = RunResult(status: .compileError, language: .python, cases: [], message: "models/spot.py line 2: bad", wallTimeMs: 1)
        #expect(BuildErrorLocation.find(in: result, project: project) == .init(path: "models/spot.py", line: 2))
        let failing = CaseResult(testID: "t", passed: false, visible: true, args: [], expected: 1, actual: nil, error: "boom (line 5)")
        let run = RunResult(status: .runtimeError, language: .python, cases: [failing], wallTimeMs: 1)
        #expect(BuildErrorLocation.find(in: run, project: project) == .init(path: "solution.py", line: 5))
    }
}

@Suite("Build room")
@MainActor
struct BuildRoomTests {
    @Test func theStarterShowsOnlyTheMethodsReached() throws {
        let implementation = Room.text(Room.model(.implementation))
        #expect(implementation.contains("def put"))
        #expect(!implementation.contains("def take"), "a later stage's method isn't on screen yet")
        let machine = Room.text(Room.model(.machineCoding))
        #expect(machine.contains("def put") && machine.contains("def take"))
        #expect(!machine.contains("def name_of"), "the twist's method comes with the live change")
        let classic = Room.text(Room.model(.classic))
        #expect(!classic.contains("def "), "classic's methods wait until someone wants to run")
        #expect(!classic.contains("Shelf"))
    }

    @Test func aStageOpensWhenItPassesAndTheFilesAreLeftAlone() async throws {
        let runner = RecordingRunner()
        let model = Room.model(.implementation, runner: runner)
        await Room.runAndWait(model)
        #expect(runner.calls[0].tests == ["fill-a", "fill-b"], "Run stays within what has been reached")
        let build = try #require(model.build)
        #expect(build.progress.stage == "empty")
        #expect(build.lastChange == .opened(next: "empty"))
        #expect(model.lastRun == nil, "stage 1 passing doesn't read as solved")
        #expect(!Room.text(model).contains("def take"), "a newly opened stage never touches the candidate's files")
        #expect(build.newMethodStubs(language: .python)?.contains("def take") == true, "the stage card has them, ready to copy")
        #expect(model.runSummary?.headline.contains("Empty is open") == true)
    }

    @Test func aFailingRunLeavesTheStageWhereItIs() async throws {
        let model = Room.model(.implementation, runner: RecordingRunner(passes: false))
        await Room.runAndWait(model)
        #expect(model.build?.progress.stage == "fill")
        #expect(model.build?.lastChange == BuildProgress.Change.none)
    }

    @Test func thePageNeverShowsStagesAhead() throws {
        let model = Room.model(.implementation)
        let page = try #require(model.build).statement(language: .python).markdown
        #expect(page.contains("Books go on the left"))
        #expect(!page.contains("Taking the last book"), "requirements of a stage not reached stay hidden")
        #expect(!page.contains("Name books"))
        #expect(model.build?.statement(language: .python).examples.map(\.input) == ["a"], "and its examples")
    }

    @Test func machineCodingPrintsTheWholeSpecThenTheLiveChange() async throws {
        let model = Room.model(.machineCoding)
        let build = try #require(model.build)
        let before = build.statement(language: .python).markdown
        #expect(before.contains("Books go on the left") && before.contains("Taking the last book"))
        #expect(!before.contains("Now books have tags"))
        await Room.runAndWait(model)
        #expect(build.progress.isLiveChangeOpen)
        #expect(build.statement(language: .python).markdown.contains("Now books have tags"))
    }

    @Test func aListDoesntStepOnFromTheRunThatOpensTheLiveChangeOrTheLastStage() async throws {
        let machine = Room.model(.machineCoding)
        let live = try #require(machine.build)
        await Room.runAndWait(machine)
        #expect(live.progress.countsAsSolved && live.progress.isLiveChangeOpen)
        #expect(!live.stepsOnWhenSolved, "the candidate hasn't seen the live change yet")
        await Room.runAndWait(machine)
        #expect(live.stepsOnWhenSolved, "a later run with it open can")

        let steps = Room.model(.implementation)
        let build = try #require(steps.build)
        await Room.runAndWait(steps)
        await Room.runAndWait(steps)
        #expect(build.progress.stage == "tag" && build.progress.countsAsSolved)
        #expect(!build.stepsOnWhenSolved, "the last stage was just opened")
        #expect(steps.runSummary?.headline.contains("Every stage passed") == false)
        await Room.runAndWait(steps)
        #expect(build.stepsOnWhenSolved)
        #expect(steps.runSummary?.headline.hasSuffix("tests passed. Every stage passed.") == true, "the last stage passing says so")
    }

    @Test func aListDoesntStepOnFromARunThatFailsOnTheLiveChange() async throws {
        let model = Room.model(.machineCoding)
        let build = try #require(model.build)
        await Room.runAndWait(model)
        #expect(build.progress.isLiveChangeOpen)
        let narrowed = build.problem.forBuildStage(through: build.progress.scope)
        model.applyBuildRun(RunResult(status: .compileError, language: .python, cases: [], wallTimeMs: 1), dossier: narrowed)
        #expect(build.progress.countsAsSolved, "the new method isn't added yet, and the verdict stands")
        #expect(!build.stepsOnWhenSolved, "and the room stays open")
        let cases = narrowed.tests.map { CaseResult(testID: $0.id, passed: $0.stage != "tag", visible: $0.visible, args: $0.args, expected: $0.expected, actual: 1) }
        model.applyBuildRun(RunResult(status: .failed, language: .python, cases: cases, wallTimeMs: 1), dossier: narrowed)
        #expect(!build.stepsOnWhenSolved, "the live change fails, so Finish stays the person's")
    }

    @Test func classicRunsWithoutAVerdictAndNothingCountsAsSolved() async throws {
        let store = SessionStore(paths: OpenGrindPaths(root: TemporaryDirectory("opengrind-room").url))
        let model = Room.model(.classic, store: store)
        #expect(model.panel.shown == .board, "classic is sketched first")
        #expect(model.hints.isEmpty)
        let build = try #require(model.build)
        await Room.runAndWait2(model)
        #expect(build.notice?.contains("Added the class") == true)
        #expect(model.runs == 0, "the first Run only adds the class the tests call")
        #expect(Room.text(model).contains("class Shelf"))
        await Room.runAndWait(model)
        #expect(model.runSummary?.tone == .neutral, "information, no verdict")
        #expect(model.runSummary?.headline.contains("Not part of the verdict") == true)
        #expect(model.outcome(finalCode: "x").lastRun == nil)
        #expect(model.outcome(finalCode: "x").finalTally == nil, "it reads as attempted")
    }

    @Test func classicRevealsOneThingAtATime() throws {
        let model = Room.model(.classic)
        let build = try #require(model.build)
        #expect(build.told.map(\.id) == ["said"], "volunteer: true is told at once")
        #expect(build.revealed == 0)
        #expect(build.reveals.map(\.id) == ["r-fill", "r-empty", "t-tag"])
        model.revealNext()
        #expect(build.revealed == 1)
        #expect(model.hasWork, "asking is work worth keeping")
    }

    @Test func aDraftIsSavedPerFormatAndLanguageAndResumes() async throws {
        let temp = TemporaryDirectory("opengrind-room")
        let drafts = BuildDraftStore(root: temp.url)
        let model = Room.model(.implementation, drafts: drafts)
        let build = try #require(model.build)
        #expect(model.createFile(name: "books", in: nil) == nil)
        model.handleEditorEvent(.fileChange(path: "books.py", code: "class Book: pass\n"))
        model.startTimer()
        (model.clock as? ManualClock)?.advance(by: 30)
        await Room.runAndWait(model)
        model.saveDraftNow()
        let reopened = Room.model(.implementation, drafts: drafts)
        let again = try #require(reopened.build)
        #expect(again.files.project.files["books.py"] == "class Book: pass\n")
        #expect(again.progress.stage == "empty", "the stage it had reached")
        #expect(again.files.activeFile == build.files.activeFile)
        #expect(reopened.timerElapsed == 30, "the time spent so far")
        #expect(!reopened.timer.isRunning, "stopped until someone starts it")
        #expect(Room.model(.machineCoding, drafts: drafts).build?.files.project.files["books.py"] == nil, "another format keeps its own")
        #expect(Room.model(.implementation, drafts: drafts, language: .java).build?.files.project.files.count == 1, "and another language")
    }

    @Test func startingOverClearsOnlyThisDraft() async throws {
        let temp = TemporaryDirectory("opengrind-room")
        let drafts = BuildDraftStore(root: temp.url)
        let other = Room.model(.machineCoding, drafts: drafts)
        _ = other.createFile(name: "keep", in: nil)
        other.saveDraftNow()
        let model = Room.model(.implementation, drafts: drafts)
        _ = model.createFile(name: "gone", in: nil)
        await Room.runAndWait(model)
        model.saveDraftNow()
        await model.startOverBuild()
        let build = try #require(model.build)
        #expect(build.files.project.files.count == 1)
        #expect(build.progress.stage == "fill")
        #expect(model.lastResult == nil)
        #expect(!drafts.exists(question: "shelf-of-books", format: .implementation, language: .python))
        #expect(drafts.exists(question: "shelf-of-books", format: .machineCoding, language: .python))
    }

    @Test func finishingSavesTheFormatAndTheProjectAndClearsTheDraft() async throws {
        let temp = TemporaryDirectory("opengrind-room")
        let drafts = BuildDraftStore(root: temp.url.appending(path: "drafts", directoryHint: .isDirectory))
        let store = SessionStore(paths: OpenGrindPaths(root: temp.url))
        let model = Room.model(.machineCoding, store: store, drafts: drafts)
        _ = model.createFile(name: "books", in: nil)
        model.saveDraftNow()
        await Room.runAndWait(model)
        let id = await model.finish()
        #expect(id != nil)
        let entry = try #require(store.history().first)
        #expect(entry.record.buildFormat == .machineCoding)
        #expect(entry.practice?.buildFormat == .machineCoding)
        #expect(entry.practice?.finalTally?.passedEveryTest == true, "every main stage passed in one run reads as solved")
        #expect(entry.practice?.stagesPassed == ["fill", "empty"])
        #expect(entry.practice?.liveChangeOpened == true)
        #expect(FileManager.default.fileExists(atPath: entry.directory.appending(path: "project/books.py").path))
        #expect(!drafts.exists(question: "shelf-of-books", format: .machineCoding, language: .python))
    }

    @Test func nothingToSaveWhenTheStarterIsUntouched() {
        #expect(!Room.model(.implementation).hasWork)
    }

    @Test func switchingLanguageAsksFirstOnlyWhenAFileIsTheCandidatesOwn() async throws {
        let temp = TemporaryDirectory("opengrind-room")
        let model = Room.model(.implementation, drafts: BuildDraftStore(root: temp.url))
        let build = try #require(model.build)
        _ = model.createFile(name: "books", in: nil)
        model.requestLanguage(.java)
        try await eventually { model.drafts.pending != nil }
        #expect(model.drafts.pending == .java, "a file of your own: it asks")
        model.confirmLanguageSwitch()
        try await eventually { model.drafts.language == .java }
        #expect(model.language == .java)
        #expect(build.files.entry == "Shelf.java", "the entry is named after the class")
        #expect(build.files.project.files["books.py"] == nil, "no translating")
        #expect(build.files.project.files["Shelf.java"]?.contains("put") == true)
        #expect(!(build.files.project.files["Shelf.java"]?.contains("take") ?? true), "the starter is narrowed to the stage reached")
        // The switch is over only when the menu can be used again: a request before that is dropped, as the disabled menu drops it.
        try await eventually("the Java switch finished") { model.canSwitchLanguage }
        model.requestLanguage(.python)
        try await eventually { model.drafts.language == .python }
        #expect(build.files.project.files["books.py"] != nil, "coming back opens that language's own draft")
    }

    @Test func missingHiddenTestsOpenStagesButTheAttemptCantCount() async throws {
        let model = Room.model(.machineCoding, testsMissing: true)
        await Room.runAndWait(model)
        let build = try #require(model.build)
        #expect(build.progress.isLiveChangeOpen)
        #expect(!build.progress.countsAsSolved)
        #expect(model.outcome(finalCode: "x").lastRun == nil)
    }

    @Test func theDefaultFormatIsTheFirstOfImplementationMachineCodingClassic() throws {
        let temp = TemporaryDirectory("opengrind-room")
        let app = RoomFixtures.app(root: temp.url, questionsOnDisk: false)
        #expect(app.buildFormat(forQuestion: "q", offered: [.classic, .machineCoding, .implementation]) == .implementation)
        #expect(app.buildFormat(forQuestion: "q", offered: [.classic, .machineCoding]) == .machineCoding)
        #expect(app.buildFormat(forQuestion: "q", offered: [.classic]) == .classic)
        app.buildFormatChoice["q"] = .classic
        #expect(app.buildFormat(forQuestion: "q", offered: [.classic, .implementation]) == .classic, "what was picked")
        #expect(app.buildFormat(forQuestion: "q", offered: [.implementation]) == .implementation, "a format it doesn't offer is never used")
    }
}

extension Room {
    /// A Run that doesn't reach the runner: classic adding its class.
    static func runAndWait2(_ model: PracticeModel) async {
        model.run()
        try? await eventually("the run finished") { !model.isRunningCode }
    }
}

/// Back in a Build room keeps the project as a draft, as quitting does, and never finishes the attempt.
@MainActor
@Suite("Leaving a Build room")
struct BuildRoomLeavingTests {
    @Test func backAfterWorkAsksThenKeepsTheDraftAndSavesNothingToHistory() async throws {
        let temp = TemporaryDirectory("opengrind-room")
        let app = RoomFixtures.app(root: temp.url, questionsOnDisk: false)
        let drafts = BuildDraftStore(root: temp.url.appending(path: "drafts", directoryHint: .isDirectory))
        let model = Room.model(.implementation, store: app.store, drafts: drafts)
        app.go(.history)
        let before = app.place
        app.showPractice(model)
        let entry = try #require(model.build?.files.entry)
        model.handleEditorEvent(.fileChange(path: entry, code: "class Shelf:\n    pass\n"))
        app.backFromRoom()
        try await eventually { app.roomLeave != nil }
        #expect(app.roomLeave == .build)
        #expect(app.roomLeave?.message.contains("kept as a draft") == true)
        app.confirmRoomLeave()
        try await eventually { app.practice == nil && !app.isLeavingRoom }
        #expect(app.store.history().isEmpty, "nothing goes to History until Finish")
        #expect(drafts.exists(question: "shelf-of-books", format: .implementation, language: .python))
        #expect(app.place == before, "nothing pushed on the way out")
    }

    @Test func aDraftThatCantBeSavedKeepsTheRoomOpenWithItsReason() async throws {
        let temp = TemporaryDirectory("opengrind-room")
        let app = RoomFixtures.app(root: temp.url, questionsOnDisk: false)
        // A file where the drafts folder should be: the draft can't make its folder.
        let blocked = temp.url.appending(path: "drafts", directoryHint: .notDirectory)
        try Data().write(to: blocked)
        let drafts = BuildDraftStore(root: blocked)
        let model = Room.model(.implementation, store: app.store, drafts: drafts)
        app.showPractice(model)
        let entry = try #require(model.build?.files.entry)
        model.handleEditorEvent(.fileChange(path: entry, code: "class Shelf:\n    pass\n"))
        app.backFromRoom()
        try await eventually { app.roomLeave != nil }
        app.confirmRoomLeave()
        try await eventually { !app.isLeavingRoom }
        #expect(app.practice === model, "the edits aren't lost")
        #expect(model.saveProblem?.hasPrefix(PracticeModel.draftProblemPrefix) == true)

        try FileManager.default.removeItem(at: blocked)
        app.backFromRoom()
        try await eventually { app.roomLeave != nil }
        app.confirmRoomLeave()
        try await eventually { app.practice == nil && !app.isLeavingRoom }
        #expect(drafts.exists(question: "shelf-of-books", format: .implementation, language: .python))
        #expect(model.saveProblem == nil, "a good save clears the reason")
    }

    /// A background draft save that failed says so, but it isn't Finish failing: Finish with nothing to save still closes the room.
    @Test func finishLeavesThoughADraftCouldntBeSaved() async throws {
        let temp = TemporaryDirectory("opengrind-room")
        let app = RoomFixtures.app(root: temp.url, questionsOnDisk: false)
        let blocked = temp.url.appending(path: "drafts", directoryHint: .notDirectory)
        try Data().write(to: blocked)
        let model = Room.model(.implementation, store: app.store, drafts: BuildDraftStore(root: blocked))
        app.showPractice(model)
        model.noteDraftSave(problem: "The folder can't be written.")
        #expect(!model.hasWork)
        await app.finishPractice()
        #expect(app.practice == nil, "the room doesn't stay open, read-only, behind the draft's banner")
        #expect(app.store.history().isEmpty, "nothing was done, so nothing is saved")
    }

    @Test func aDraftBroughtBackAndLeftAsItWasLeavesAtOnceUnchanged() async throws {
        let temp = TemporaryDirectory("opengrind-room")
        let app = RoomFixtures.app(root: temp.url, questionsOnDisk: false)
        let drafts = BuildDraftStore(root: temp.url.appending(path: "drafts", directoryHint: .isDirectory))
        let first = Room.model(.implementation, drafts: drafts)
        _ = first.createFile(name: "books", in: nil)
        first.saveDraftNow()
        first.close()
        let entry = try #require(first.build?.files.entry)
        let saved = try #require(drafts.load(question: "shelf-of-books", format: .implementation, language: .python, entry: entry))

        let model = Room.model(.implementation, store: app.store, drafts: drafts)
        #expect(model.hasWork, "a draft is work worth keeping")
        app.showPractice(model)
        app.backFromRoom()
        try await eventually { app.practice == nil }
        #expect(app.roomLeave == nil, "nothing new this sitting: no question")
        let after = try #require(drafts.load(question: "shelf-of-books", format: .implementation, language: .python, entry: entry))
        #expect(after.files == saved.files)
        #expect(app.store.history().isEmpty)
    }

    /// What the quit question was asked, and what it answers.
    final class QuitQuestion: @unchecked Sendable {
        var asked: [String] = []
        let answer: Bool
        init(answer: Bool) { self.answer = answer }
    }

    private func unsavableRoom(_ temp: TemporaryDirectory) throws -> (AppModel, PracticeModel) {
        let app = RoomFixtures.app(root: temp.url, questionsOnDisk: false)
        let blocked = temp.url.appending(path: "drafts", directoryHint: .notDirectory)
        try Data().write(to: blocked)
        let model = Room.model(.implementation, store: app.store, drafts: BuildDraftStore(root: blocked))
        _ = model.createFile(name: "books", in: nil)
        app.showPractice(model)
        return (app, model)
    }

    @Test func quitWithAnUnsavableDraftAsksAndCancelKeepsTheRoom() async throws {
        let temp = TemporaryDirectory("opengrind-room")
        let (app, model) = try unsavableRoom(temp)
        let question = QuitQuestion(answer: false)
        app.confirmQuitWithoutDraft = { question.asked.append($0); return question.answer }
        #expect(app.needsCleanupBeforeQuit)
        #expect(await app.shouldQuit() == false, "Cancel keeps the app open")
        #expect(question.asked.count == 1, "asked once")
        #expect(question.asked.first?.contains("couldn't be saved") == true, "says why: \(question.asked)")
        #expect(app.practice === model, "the room and its edits stay")
        #expect(model.saveProblem?.hasPrefix(PracticeModel.draftProblemPrefix) == true)
    }

    @Test func quitAnywayQuitsWithAnUnsavableDraft() async throws {
        let temp = TemporaryDirectory("opengrind-room")
        let (app, _) = try unsavableRoom(temp)
        let question = QuitQuestion(answer: true)
        app.confirmQuitWithoutDraft = { question.asked.append($0); return question.answer }
        #expect(await app.shouldQuit())
        #expect(question.asked.count == 1)
    }

    @Test func aDraftThatSavesQuitsWithoutAsking() async throws {
        let temp = TemporaryDirectory("opengrind-room")
        let app = RoomFixtures.app(root: temp.url, questionsOnDisk: false)
        let drafts = BuildDraftStore(root: temp.url.appending(path: "drafts", directoryHint: .isDirectory))
        let model = Room.model(.implementation, store: app.store, drafts: drafts)
        _ = model.createFile(name: "books", in: nil)
        app.showPractice(model)
        let question = QuitQuestion(answer: false)
        app.confirmQuitWithoutDraft = { question.asked.append($0); return question.answer }
        #expect(app.needsCleanupBeforeQuit)
        #expect(await app.shouldQuit())
        #expect(question.asked.isEmpty, "a saved draft needs no question")
        #expect(drafts.exists(question: "shelf-of-books", format: .implementation, language: .python))
    }

    @Test func aCaptureCopyNeverAsksBeforeQuitting() async throws {
        let temp = TemporaryDirectory("opengrind-room")
        let shots = temp.url.appending(path: "shots", directoryHint: .isDirectory)
        let options = LaunchOptions.parse(["/x/OpenGrind", "--demo", "--data-root=\(temp.url.path)", "--snapshots=\(shots.path)"])
        let app = TestApp.make(options: options)
        app.catalogSession = OfflineURLProtocol.session
        app.stopWatchingNetwork()
        let blocked = temp.url.appending(path: "drafts", directoryHint: .notDirectory)
        try Data().write(to: blocked)
        let model = Room.model(.implementation, store: app.store, drafts: BuildDraftStore(root: blocked))
        _ = model.createFile(name: "books", in: nil)
        app.showPractice(model)
        let question = QuitQuestion(answer: false)
        app.confirmQuitWithoutDraft = { question.asked.append($0); return question.answer }
        #expect(await app.shouldQuit(), "a copy that closes itself never waits on a question")
        #expect(question.asked.isEmpty)
    }

    @Test func theQuitQuestionReadsAsOneSentence() async throws {
        let temp = TemporaryDirectory("opengrind-room")
        let (app, _) = try unsavableRoom(temp)
        let question = QuitQuestion(answer: false)
        app.confirmQuitWithoutDraft = { question.asked.append($0); return question.answer }
        _ = await app.shouldQuit()
        let text = AppModel.quitWithoutDraftText(try #require(question.asked.first))
        #expect(!text.contains(".."), "one full stop after the reason: \(text)")
        #expect(!text.contains("\u{2019}"), "the app's own apostrophe throughout: \(text)")
        #expect(text.contains(". If you quit now"), "\(text)")
        // A system file error ends with its own stop and a curly apostrophe.
        let system = AppModel.quitWithoutDraftText("Your draft couldn't be saved: You don\u{2019}t have permission to save the file in the folder \u{201C}drafts\u{201D}.")
        #expect(system == "Your draft couldn't be saved: You don't have permission to save the file in the folder \u{201C}drafts\u{201D}. If you quit now, what you changed since it was last saved is lost.")
        #expect(AppModel.quitWithoutDraftText(PracticeModel.draftProblemPrefix).hasPrefix("Your draft couldn't be saved. If you quit"))
    }

    /// A window far off every screen, so showing it again in a test is never seen.
    private final class OffscreenWindow: NSWindow {
        override func constrainFrameRect(_ frameRect: NSRect, to screen: NSScreen?) -> NSRect { frameRect }
    }

    @Test func aQuitQuestionAfterTheWindowClosedOpensTheWindowAgainFirst() async throws {
        let temp = TemporaryDirectory("opengrind-room")
        let (app, model) = try unsavableRoom(temp)
        // Closing the window quits the app, so the question comes after the window has gone.
        let window = OffscreenWindow(contentRect: NSRect(x: -20_000, y: -20_000, width: 400, height: 300), styleMask: [.titled],
                                     backing: .buffered, defer: false)
        window.isReleasedWhenClosed = false
        app.libraryWindow = window
        #expect(!window.isVisible)
        var reopened = 0
        app.reopenWindow = { reopened += 1; window.orderBack(nil) }
        defer { window.orderOut(nil) }
        let asked = await app.windowForQuestion()
        #expect(reopened == 1, "the window is opened again")
        #expect(asked === window && window.isVisible, "the question goes on a window that can be seen")
        #expect(app.practice === model, "with the room still in it")
        #expect(await app.windowForQuestion() === window)
        #expect(reopened == 1, "a window already up isn't opened again")
    }

    @Test func aQuitQuestionNeverGoesOnAWindowThatCantBeSeen() async throws {
        let temp = TemporaryDirectory("opengrind-room")
        let (app, _) = try unsavableRoom(temp)
        let window = OffscreenWindow(contentRect: NSRect(x: -20_000, y: -20_000, width: 400, height: 300), styleMask: [.titled],
                                     backing: .buffered, defer: false)
        window.isReleasedWhenClosed = false
        app.libraryWindow = window
        app.reopenWindow = nil
        #expect(await app.windowForQuestion() == nil, "a closed window gets no sheet; the question is asked on its own")
    }

    @Test func aDraftLeftAsItWasLeavesAtOnceThoughTheFolderCantBeWritten() async throws {
        let temp = TemporaryDirectory("opengrind-room")
        let app = RoomFixtures.app(root: temp.url, questionsOnDisk: false)
        let folder = temp.url.appending(path: "drafts", directoryHint: .isDirectory)
        let drafts = BuildDraftStore(root: folder)
        let first = Room.model(.implementation, drafts: drafts)
        _ = first.createFile(name: "books", in: nil)
        #expect(first.saveDraftNow())
        first.close()
        let entry = try #require(first.build?.files.entry)
        let saved = try #require(drafts.load(question: "shelf-of-books", format: .implementation, language: .python, entry: entry))

        // Every folder under drafts read-only: any save fails.
        let manager = FileManager.default
        let folders = [folder] + (manager.enumerator(at: folder, includingPropertiesForKeys: nil)?.compactMap { $0 as? URL }
            .filter { (try? $0.resourceValues(forKeys: [.isDirectoryKey]).isDirectory) == true } ?? [])
        func setFolders(_ mode: Int) { for url in folders.reversed() { try? manager.setAttributes([.posixPermissions: mode], ofItemAtPath: url.path) } }
        setFolders(0o555)
        defer { setFolders(0o755) }

        let model = Room.model(.implementation, store: app.store, drafts: drafts)
        app.showPractice(model)
        app.backFromRoom()
        try await eventually { app.practice == nil && !app.isLeavingRoom }
        #expect(app.roomLeave == nil, "nothing new this sitting: no question, and nothing holds the room")
        let after = try #require(drafts.load(question: "shelf-of-books", format: .implementation, language: .python, entry: entry))
        #expect(after.files == saved.files, "the draft on disk is untouched")
    }

    @Test func aDrawingOnlyIsKeptWithTheDraftAndComesBack() async throws {
        let temp = TemporaryDirectory("opengrind-room")
        let app = RoomFixtures.app(root: temp.url, questionsOnDisk: false)
        let drafts = BuildDraftStore(root: temp.url.appending(path: "drafts", directoryHint: .isDirectory))
        let model = Room.model(.classic, store: app.store, drafts: drafts)
        let scene = #"{"type":"excalidraw","elements":[{"id":"a"}]}"#
        model.boardSource = { scene }
        app.showPractice(model)
        model.board.handle(.change(scene: scene, elementCount: 1))
        app.backFromRoom()
        try await eventually { app.roomLeave != nil }
        #expect(app.roomLeave == .build)
        app.confirmRoomLeave()
        try await eventually { app.practice == nil && !app.isLeavingRoom }
        #expect(drafts.exists(question: "shelf-of-books", format: .classic, language: .python), "Continue appears")
        #expect(drafts.board(question: "shelf-of-books", format: .classic, language: .python) == scene, "the drawing is kept")
        #expect(app.store.history().isEmpty)

        let again = Room.model(.classic, store: app.store, drafts: drafts)
        #expect(again.board.latestScene == scene, "Continue opens the board as it was left")
        #expect(!again.board.hasDrawn)
        app.showPractice(again)
        app.backFromRoom()
        try await eventually { app.practice == nil }
        #expect(app.roomLeave == nil, "a board brought back and left alone is nothing new")
        #expect(drafts.board(question: "shelf-of-books", format: .classic, language: .python) == scene)
    }

    @Test func aHintOrTheTimerAloneIsKeptWithTheDraft() async throws {
        let temp = TemporaryDirectory("opengrind-room")
        let app = RoomFixtures.app(root: temp.url, questionsOnDisk: false)
        let drafts = BuildDraftStore(root: temp.url.appending(path: "drafts", directoryHint: .isDirectory))
        var dossier = Room.dossier()
        dossier.hints = [Hint(level: 1, text: "Think of the shelf as a list.", when: "stuck")]
        dossier.build?.chapter = BuildChapter([.implementation: [BuildChapter.Part(part: "stages", title: "Stage by stage", html: "<p>s</p>")]])
        func room() -> PracticeModel {
            let model = PracticeModel(
                problem: dossier, language: .python, isRandom: false, settings: OpenGrindSettings(), runner: RecordingRunner(), store: app.store,
                clock: ManualClock(), appIsDark: false, buildFormat: .implementation, buildDrafts: drafts)
            model.codeSource = { nil }
            model.projectSource = { nil }
            return model
        }
        let model = room()
        app.showPractice(model)
        model.revealNextHint()
        model.openSolution()
        app.backFromRoom()
        try await eventually { app.roomLeave != nil }
        app.confirmRoomLeave()
        try await eventually { app.practice == nil && !app.isLeavingRoom }
        #expect(drafts.exists(question: "shelf-of-books", format: .implementation, language: .python))
        let again = room()
        #expect(again.hintsShown.count == 1, "the hint seen stays seen")
        #expect(again.solutionStage == .shown && again.outcome(finalCode: "").solutionShown, "and so does the solution")
        #expect(!again.hasWorkThisSitting)
        again.close()
        drafts.clear(question: "shelf-of-books", format: .implementation, language: .python)

        let timed = room()
        app.showPractice(timed)
        timed.startTimer()
        (timed.clock as? ManualClock)?.advance(by: 45)
        app.backFromRoom()
        try await eventually { app.roomLeave != nil }
        app.confirmRoomLeave()
        try await eventually { app.practice == nil && !app.isLeavingRoom }
        #expect(drafts.exists(question: "shelf-of-books", format: .implementation, language: .python), "the time spent is kept")
        #expect(room().timerElapsed == 45)
    }

    @Test func anUntouchedRoomLeavesNoDraft() async throws {
        let temp = TemporaryDirectory("opengrind-room")
        let app = RoomFixtures.app(root: temp.url, questionsOnDisk: false)
        let drafts = BuildDraftStore(root: temp.url.appending(path: "drafts", directoryHint: .isDirectory))
        app.showPractice(Room.model(.implementation, store: app.store, drafts: drafts))
        app.backFromRoom()
        try await eventually { app.practice == nil }
        #expect(app.roomLeave == nil)
        #expect(!drafts.exists(question: "shelf-of-books", format: .implementation, language: .python), "Continue doesn't appear for nothing")
    }
}
