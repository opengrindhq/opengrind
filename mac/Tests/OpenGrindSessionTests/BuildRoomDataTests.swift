import Foundation
import OpenGrindCore
import OpenGrindData
import Testing
@testable import OpenGrindSession

/// A blueprint of two main stages and one twist stage, in our own words.
enum BuildFixtures {
    static let blueprint = BuildBlueprint(
        formats: [.classic, .machineCoding, .implementation],
        scenario: BuildScenario(opener: "Design a shelf.", brief: "A shelf holds books."),
        requirements: [
            BuildRequirement(id: "fill", stage: "fill", text: "Books go on the left.", ask: "Where do books go?", answer: "On the left."),
            BuildRequirement(id: "empty", stage: "empty", text: "Taking the last book empties it.", ask: "What empties it?", answer: "The last book."),
            BuildRequirement(id: "tag", stage: "tag", text: "A tag names a book.", ask: "How are tags used?", answer: "They name a book."),
        ],
        stages: [
            BuildStage(id: "fill", title: "Fill", goal: "Put books on."),
            BuildStage(id: "empty", title: "Empty", goal: "Take books off."),
            BuildStage(id: "tag", title: "Tag", goal: "Name books."),
        ],
        twists: [BuildTwist(id: "tag", say: "Now books have tags.", listenFor: ["A tag is its own thing."], stage: "tag")],
        design: BuildDesign(overview: "A shelf and its books."),
        methodStages: ["put": "fill", "take": "empty", "name_of": "tag"])

    static func dossier() -> ProblemDossier {
        var dossier = ProblemDossier(
            id: "shelf-of-books", title: "Shelf", difficulty: .easy, topics: [], statement: "A shelf.", examples: [], constraints: [],
            signature: .design(DesignSignature(className: "Shelf", constructor: [], methods: [
                .init(name: "put", params: [], returns: .int), .init(name: "take", params: [], returns: .int), .init(name: "name_of", params: [], returns: .string),
            ])),
            clarifications: [], solutionLadder: [], wrongApproaches: [], hints: [],
            tests: [
                TestCase(id: "fill-a", args: [], expected: 1, visible: true, stage: "fill"),
                TestCase(id: "fill-b", args: [], expected: 1, visible: false, stage: "fill"),
                TestCase(id: "empty-a", args: [], expected: 1, visible: true, stage: "empty"),
                TestCase(id: "tag-a", args: [], expected: 1, visible: true, stage: "tag"),
            ],
            followUps: [], timePlan: .standard45, rubric: [], neverReveal: [], vocabulary: [], interviewerNotes: "", provenance: "test fixture")
        dossier.build = blueprint
        return dossier
    }

    static func result(_ dossier: ProblemDossier, failing: Set<String> = [], status: RunResult.Status? = nil) -> RunResult {
        let cases = dossier.tests.map {
            CaseResult(testID: $0.id, passed: !failing.contains($0.id), visible: $0.visible, args: $0.args, expected: $0.expected, actual: 1)
        }
        return RunResult(status: status ?? (failing.isEmpty ? .passed : .failed), language: .python, cases: cases, wallTimeMs: 1)
    }

    static func project(_ extra: [String: String] = [:]) -> BuildProject {
        BuildProject(language: .python, files: ["solution.py": "class Shelf:\n    pass\n"].merging(extra) { a, _ in a }, entry: "solution.py")
    }
}

@Suite("Build stage rules")
struct BuildProgressTests {
    let dossier = BuildFixtures.dossier()

    private func run(_ progress: inout BuildProgress, failing: Set<String> = []) -> BuildProgress.Change {
        let narrowed = dossier.forBuildStage(through: progress.scope)
        return progress.record(BuildFixtures.result(narrowed, failing: failing), dossier: narrowed, at: 10)
    }

    @Test func implementationOpensTheNextStageWhenEveryTestSoFarPasses() {
        var progress = BuildProgress(blueprint: BuildFixtures.blueprint, format: .implementation)
        #expect(progress.scope == "fill")
        #expect(run(&progress, failing: ["fill-b"]) == .none, "a failing hidden test keeps it shut")
        #expect(progress.stage == "fill")
        #expect(run(&progress) == .opened(next: "empty"))
        #expect(progress.reached.map(\.id) == ["fill", "empty"])
        #expect(progress.passed == ["fill"])
        #expect(!progress.countsAsSolved, "one stage passed doesn't solve it")
        #expect(run(&progress) == .opened(next: "tag"), "twist stages open once every main stage passes")
        #expect(progress.countsAsSolved)
    }

    @Test func aRunStaysInsideItsStageAndCarriesTheEarlierOnes() {
        var progress = BuildProgress(blueprint: BuildFixtures.blueprint, format: .implementation)
        #expect(dossier.forBuildStage(through: progress.scope).tests.map(\.id) == ["fill-a", "fill-b"])
        _ = run(&progress)
        #expect(dossier.forBuildStage(through: progress.scope).tests.map(\.id) == ["fill-a", "fill-b", "empty-a"], "an earlier stage breaking must show")
    }

    @Test func aNarrowRunNeverReachesTheVerdict() {
        var progress = BuildProgress(blueprint: BuildFixtures.blueprint, format: .implementation)
        _ = run(&progress)
        #expect(progress.latestFullRun == nil, "passing stage 1 of a question with more must not read as solved")
    }

    @Test func aTwistThatFailsNeitherLowersNorRaisesTheVerdict() {
        var progress = BuildProgress(blueprint: BuildFixtures.blueprint, format: .implementation, stage: "tag")
        #expect(progress.isFullRun)
        _ = run(&progress, failing: ["tag-a"])
        #expect(progress.latestFullRun?.total == 3, "only the main stages' tests count")
        #expect(progress.latestFullRun?.passedEveryTest == true)
        #expect(progress.countsAsSolved)
        _ = run(&progress, failing: ["empty-a"])
        #expect(!progress.countsAsSolved, "a main test failing in the latest full run does")
    }

    @Test func aLiveChangeThatIsntBuiltYetOrThatThrowsNeverLowersTheVerdict() {
        var progress = BuildProgress(blueprint: BuildFixtures.blueprint, format: .machineCoding)
        #expect(run(&progress) == .liveChangeOpened(stage: "tag"))
        #expect(progress.countsAsSolved)
        // The new method isn't in the candidate's files yet, so the whole project fails to build and nothing runs.
        let narrowed = dossier.forBuildStage(through: progress.scope)
        let unbuilt = RunResult(status: .compileError, language: .python, cases: [], wallTimeMs: 1)
        _ = progress.record(unbuilt, dossier: narrowed, at: 20)
        #expect(progress.latestFullRun?.at == 10, "the earlier verdict stays")
        #expect(progress.countsAsSolved)
        // A twist test that throws: the main tests all ran and passed.
        _ = progress.record(BuildFixtures.result(narrowed, failing: ["tag-a"], status: .runtimeError), dossier: narrowed, at: 30)
        #expect(progress.latestFullRun?.status == .passed)
        #expect(progress.countsAsSolved)
        // A main test failing still lowers it, and a project that no longer builds before any twist is a real record.
        _ = progress.record(BuildFixtures.result(narrowed, failing: ["empty-a"]), dossier: narrowed, at: 40)
        #expect(!progress.countsAsSolved)
    }

    @Test func aTwistThatStopsTheRunCantReachTheMainTests() {
        // The order a page gives: every stage's examples, then the hidden tests.
        var page = dossier
        page.tests = dossier.tests.filter(\.visible) + dossier.tests.filter { !$0.visible }
        let narrowed = page.forBuildStage(through: "tag")
        #expect(narrowed.tests.map(\.id) == ["fill-a", "empty-a", "fill-b", "tag-a"], "every main test runs before a twist")
        var progress = BuildProgress(blueprint: BuildFixtures.blueprint, format: .machineCoding)
        #expect(run(&progress) == .liveChangeOpened(stage: "tag"))
        _ = progress.record(BuildFixtures.result(narrowed, failing: ["tag-a"], status: .timeout), dossier: narrowed, at: 20)
        #expect(progress.latestFullRun?.status == .passed, "an infinite loop in the twist doesn't touch the verdict")
        #expect(progress.countsAsSolved)
    }

    @Test func aProjectThatDoesntBuildWithNoTwistInScopeIsARealRecord() {
        var progress = BuildProgress(blueprint: BuildFixtures.blueprint, format: .machineCoding)
        let unbuilt = RunResult(status: .compileError, language: .python, cases: [], wallTimeMs: 1)
        _ = progress.record(unbuilt, dossier: dossier.forBuildStage(through: progress.scope), at: 5)
        #expect(progress.latestFullRun?.status == .compileError)
        #expect(!progress.countsAsSolved)
    }

    @Test func skippingOpensTheNextStageAndTheAttemptCanNoLongerCount() {
        var progress = BuildProgress(blueprint: BuildFixtures.blueprint, format: .implementation)
        progress.skip()
        #expect(progress.stage == "empty")
        #expect(progress.skipped == ["fill"])
        // A stage skipped on purpose doesn't hold the next one shut.
        #expect(run(&progress, failing: ["fill-a", "fill-b"]) == .opened(next: "tag"))
        #expect(!progress.countsAsSolved)
        #expect(progress.tallyForHistory == nil, "the attempt then reads as attempted")
    }

    @Test func missingHiddenTestsOpenAStageButCantSolveIt() {
        var progress = BuildProgress(blueprint: BuildFixtures.blueprint, format: .machineCoding, testsMissing: true)
        _ = run(&progress)
        #expect(progress.latestFullRun?.passedEveryTest == true)
        #expect(!progress.countsAsSolved)
        #expect(progress.tallyForHistory == nil)
    }

    @Test func machineCodingOpensTheLiveChangeAfterEveryMainTestPasses() {
        var progress = BuildProgress(blueprint: BuildFixtures.blueprint, format: .machineCoding)
        #expect(progress.scope == nil, "the whole spec, from the start")
        #expect(run(&progress, failing: ["empty-a"]) == .none)
        #expect(run(&progress) == .liveChangeOpened(stage: "tag"))
        #expect(progress.scope == "tag")
        #expect(progress.reached.map(\.id) == ["fill", "empty", "tag"])
        #expect(progress.countsAsSolved)
    }

    @Test func classicNeverJudgesAndNeverSolves() {
        var progress = BuildProgress(blueprint: BuildFixtures.blueprint, format: .classic)
        #expect(run(&progress) == .none)
        #expect(progress.latestFullRun == nil)
        #expect(progress.tallyForHistory == nil)
        #expect(!progress.countsAsSolved)
        #expect(progress.reached.isEmpty, "classic shows no stages")
    }

    @Test func aRunStoppedEarlySaysNothingAboutTheTestsItDidntReach() {
        var progress = BuildProgress(blueprint: BuildFixtures.blueprint, format: .implementation)
        let narrowed = dossier.forBuildStage(through: "fill")
        var cut = BuildFixtures.result(narrowed)
        cut.cases.removeLast()
        cut.status = .timeout
        #expect(progress.record(cut, dossier: narrowed, at: 1) == .none)
        #expect(progress.passed.isEmpty)
    }

    @Test func aStageWhoseOwnTestsAllPassedIsCreditedWhenALaterStageTimesOut() {
        // Machine coding, whole spec in scope: the first stage passes, the second loops and the rest never run.
        var progress = BuildProgress(blueprint: BuildFixtures.blueprint, format: .machineCoding)
        var twoEmpty = dossier
        twoEmpty.tests.insert(TestCase(id: "empty-b", args: [], expected: 1, visible: false, stage: "empty"), at: 3)
        let narrowed = twoEmpty.forBuildStage(through: progress.scope)
        #expect(narrowed.tests.map(\.id) == ["fill-a", "fill-b", "empty-a", "empty-b"])
        #expect(progress.passed.isEmpty)
        var run = BuildFixtures.result(narrowed, status: .timeout)
        run.cases[2].passed = false
        run.cases[2].outcome = .timeout
        run.cases[3] = CaseResult(notRun: narrowed.tests[3])
        #expect(progress.record(run, dossier: narrowed, at: 1) == .none, "the gate stays shut")
        #expect(progress.passed == ["fill"], "fill's own tests all ran and passed")
    }

    @Test func aResumedDraftKeepsItsPlace() {
        let progress = BuildProgress(blueprint: BuildFixtures.blueprint, format: .implementation, stage: "tag", skipped: ["empty", "gone"])
        #expect(progress.stage == "tag")
        #expect(progress.skipped == ["empty"])
        #expect(progress.passed == ["fill"])
        let unknown = BuildProgress(blueprint: BuildFixtures.blueprint, format: .implementation, stage: "nope")
        #expect(unknown.stage == "fill", "a stage the catalog no longer has starts over")
    }
}

@Suite("Build draft store")
struct BuildDraftStoreTests {
    private func files(_ extra: [String: String] = [:]) -> BuildFiles {
        var files = BuildFiles(project: BuildFixtures.project(extra))
        for path in extra.keys.sorted() { files.open(path) }
        return files
    }

    private func saved(_ store: BuildDraftStore, _ files: BuildFiles, format: BuildFormat = .implementation, stage: String? = "fees") throws {
        try store.save(files, question: "shelf-of-books", format: format, stage: stage, skippedStages: ["fill"], elapsed: 42)
    }

    private func load(_ store: BuildDraftStore, format: BuildFormat = .implementation, language: CodeLanguage = .python) -> (files: BuildFiles, state: BuildDraftState)? {
        store.load(question: "shelf-of-books", format: format, language: language, entry: "solution.py")
    }

    private func dir(_ temp: TemporaryDirectory) -> URL { temp.url.appending(path: "shelf-of-books/implementation/python") }

    @Test func aDraftComesBackAsItWasLeft() throws {
        let temp = TemporaryDirectory("opengrind-draft")
        let store = BuildDraftStore(root: temp.url)
        var original = files(["models/book.py": "class Book: pass\n", "util.py": "x = 1\n"])
        original.open("util.py")
        try saved(store, original)
        let draft = try #require(load(store))
        #expect(draft.files.project == original.project)
        #expect(draft.files.activeFile == "util.py")
        #expect(draft.files.openFiles == original.openFiles)
        #expect(draft.state.stage == "fees")
        #expect(draft.state.skippedStages == ["fill"])
        #expect(draft.state.elapsed == 42)
        #expect(store.exists(question: "shelf-of-books", format: .implementation, language: .python))
    }

    @Test func eachFormatAndLanguageHasItsOwnAndStartingOverClearsOne() throws {
        let temp = TemporaryDirectory("opengrind-draft")
        let store = BuildDraftStore(root: temp.url)
        try saved(store, files(["a.py": "a\n"]))
        try saved(store, files(["b.py": "b\n"]), format: .machineCoding)
        #expect(load(store, language: .java) == nil, "a draft in one language never fills another")
        store.clear(question: "shelf-of-books", format: .implementation, language: .python)
        #expect(load(store) == nil)
        #expect(load(store, format: .machineCoding)?.files.project.files["b.py"] == "b\n")
    }

    @Test func aDraftWithARefusedPathIsIgnoredWhole() throws {
        for hostile in ["../../escape.py", "/etc/passwd.py", "a//b.py", "spec.json", "json.py", ".hidden.py"] {
            let temp = TemporaryDirectory("opengrind-draft")
            let store = BuildDraftStore(root: temp.url)
            try saved(store, files())
            var state = try JSONSerialization.jsonObject(with: Data(contentsOf: dir(temp).appending(path: "state.json"))) as! [String: Any]
            state["files"] = ["solution.py", hostile]
            try JSONSerialization.data(withJSONObject: state).write(to: dir(temp).appending(path: "state.json"))
            #expect(load(store) == nil, "\(hostile)")
        }
    }

    @Test func aSymbolicLinkIsNeverFollowed() throws {
        let temp = TemporaryDirectory("opengrind-draft")
        let store = BuildDraftStore(root: temp.url)
        try saved(store, files(["a.py": "a\n"]))
        let secret = temp.url.appending(path: "secret.txt")
        try "secret".write(to: secret, atomically: true, encoding: .utf8)
        let link = dir(temp).appending(path: "files/a.py")
        try FileManager.default.removeItem(at: link)
        try FileManager.default.createSymbolicLink(at: link, withDestinationURL: secret)
        #expect(load(store) == nil)
    }

    @Test func aFolderThatIsALinkIsNotFollowedEither() throws {
        let temp = TemporaryDirectory("opengrind-draft")
        let store = BuildDraftStore(root: temp.url)
        try saved(store, files(["pkg/a.py": "a\n"]))
        let outside = temp.url.appending(path: "outside", directoryHint: .isDirectory)
        try FileManager.default.createDirectory(at: outside, withIntermediateDirectories: true)
        try "a\n".write(to: outside.appending(path: "a.py"), atomically: true, encoding: .utf8)
        let folder = dir(temp).appending(path: "files/pkg")
        try FileManager.default.removeItem(at: folder)
        try FileManager.default.createSymbolicLink(at: folder, withDestinationURL: outside)
        #expect(load(store) == nil)
    }

    @Test func aFileItListsBeingGoneMakesTheDraftUnreadable() throws {
        let temp = TemporaryDirectory("opengrind-draft")
        let store = BuildDraftStore(root: temp.url)
        try saved(store, files(["a.py": "a\n"]))
        try FileManager.default.removeItem(at: dir(temp).appending(path: "files/a.py"))
        #expect(load(store) == nil)
    }

    @Test func aCrashBetweenWritingFilesAndTheStateLeavesTheOldDraftLoadable() throws {
        let temp = TemporaryDirectory("opengrind-draft")
        let store = BuildDraftStore(root: temp.url)
        try saved(store, files(["a.py": "a\n"]))
        // What a crash after the new files and before state.json leaves.
        try "new\n".write(to: dir(temp).appending(path: "files/b.py"), atomically: true, encoding: .utf8)
        let draft = try #require(load(store))
        #expect(draft.files.project.files["b.py"] == nil, "loading reads only what the state lists")
        // And the next save tidies it away.
        try saved(store, files(["a.py": "a\n"]))
        #expect(!FileManager.default.fileExists(atPath: dir(temp).appending(path: "files/b.py").path))
    }

    @Test func aRenamedOrDeletedFileLeavesNothingBehind() throws {
        let temp = TemporaryDirectory("opengrind-draft")
        let store = BuildDraftStore(root: temp.url)
        var current = files(["pkg/a.py": "a\n"])
        try saved(store, current)
        _ = try current.rename("pkg/a.py", to: "b.py")
        try saved(store, current)
        #expect(!FileManager.default.fileExists(atPath: dir(temp).appending(path: "files/pkg/a.py").path))
        #expect(load(store)?.files.project.files["pkg/b.py"] == "a\n")
        try current.delete("pkg/b.py")
        try saved(store, current)
        #expect(!FileManager.default.fileExists(atPath: dir(temp).appending(path: "files/pkg").path), "an emptied folder goes too")
    }

    @Test func renamingOnlyTheCapitalsOfAFileOrAFolderKeepsTheDraft() throws {
        let temp = TemporaryDirectory("opengrind-draft")
        let store = BuildDraftStore(root: temp.url)
        var current = files(["spot.py": "s\n", "models/pet.py": "p\n"])
        try saved(store, current)
        _ = try current.rename("spot.py", to: "Spot")
        try saved(store, current)
        var draft = try #require(load(store), "a volume that ignores case must not lose the draft")
        #expect(draft.files.project.files["Spot.py"] == "s\n")
        _ = try current.rename("models", to: "Models")
        try saved(store, current)
        draft = try #require(load(store))
        #expect(draft.files.project.files["Models/pet.py"] == "p\n")
        let names = try FileManager.default.contentsOfDirectory(atPath: dir(temp).appending(path: "files").path)
        #expect(names.sorted() == ["Models", "Spot.py", "solution.py"], "the names on disk are the names listed")
    }

    @Test func aFolderHasOneSpellingInAProject() {
        #expect(BuildFixtures.project(["Models/a.py": "", "models/b.py": ""]).problem()?.contains("other capitals") == true, "a volume that ignores case would make them one folder")
        #expect(BuildFixtures.project(["models/a.py": "", "models/b.py": ""]).problem() == nil)
    }

    @Test func aLinkInAFolderAboveTheDraftIsReplacedNotWrittenThrough() throws {
        let temp = TemporaryDirectory("opengrind-draft")
        let store = BuildDraftStore(root: temp.url)
        try saved(store, files())
        let outside = temp.url.appending(path: "outside", directoryHint: .isDirectory)
        try FileManager.default.createDirectory(at: outside, withIntermediateDirectories: true)
        try FileManager.default.createSymbolicLink(at: dir(temp).appending(path: "files/models"), withDestinationURL: outside)
        try saved(store, files(["models/spot.py": "s\n"]))
        #expect(!FileManager.default.fileExists(atPath: outside.appending(path: "spot.py").path), "nothing lands outside the draft")
        #expect(load(store)?.files.project.files["models/spot.py"] == "s\n")
    }

    @Test func aSaveThatWasOvertakenDoesNothing() throws {
        let temp = TemporaryDirectory("opengrind-draft")
        let store = BuildDraftStore(root: temp.url)
        let older = store.nextGeneration()
        let newer = store.nextGeneration()
        try store.save(files(["a.py": "new\n"]), question: "shelf-of-books", format: .implementation, stage: nil, skippedStages: [], elapsed: 0, generation: newer)
        try store.save(files(["a.py": "old\n"]), question: "shelf-of-books", format: .implementation, stage: nil, skippedStages: [], elapsed: 0, generation: older)
        #expect(load(store)?.files.project.files["a.py"] == "new\n")
    }

    @Test func aQuestionIDThatIsntASlugGoesNowhere() throws {
        let temp = TemporaryDirectory("opengrind-draft")
        let store = BuildDraftStore(root: temp.url)
        for id in ["../up", "a/b", "A", "", "a--b"] {
            #expect(throws: BuildDraftError.badKey) {
                try store.save(files(), question: id, format: .classic, stage: nil, skippedStages: [], elapsed: 0)
            }
            #expect(store.load(question: id, format: .classic, language: .python, entry: "solution.py") == nil)
        }
        #expect(!store.exists(question: "../up", format: .classic, language: .python))
    }
}

@Suite("Build files")
struct BuildFilesTests {
    @Test func newFilesGetTheLanguagesExtensionAndAFirstLine() throws {
        var files = BuildFiles(project: BuildFixtures.project())
        #expect(try files.createFile(name: "models") == "models.py")
        #expect(files.activeFile == "models.py")
        #expect(files.openFiles == ["solution.py", "models.py"])
        #expect(files.project.files["models.py"]?.isEmpty == false)
        var java = BuildFiles(project: BuildProject(language: .java, files: ["Shelf.java": "class Shelf {}"], entry: "Shelf.java"))
        #expect(try java.createFile(name: "Book") == "Book.java")
        #expect(java.project.files["Book.java"] == "class Book {\n\n}\n", "a Java file is named after its class, with no package line")
    }

    @Test func thePathRulesSpeakWhereTheNameWasTyped() {
        var files = BuildFiles(project: BuildFixtures.project())
        for bad in ["json", "../up", "my file", "harness", ""] {
            #expect(throws: BuildFileProblem.self) { try files.createFile(name: bad) }
        }
        #expect(files.project.files.count == 1, "nothing refused was made")
        var java = BuildFiles(project: BuildProject(language: .java, files: ["Shelf.java": ""], entry: "Shelf.java"))
        #expect(throws: BuildFileProblem.self) { try java.createFolder(name: "models") }
    }

    @Test func foldersHoldFilesAndEmptyOnesAreKept() throws {
        var files = BuildFiles(project: BuildFixtures.project())
        try files.createFolder(name: "models")
        #expect(files.tree.first?.isFolder == true)
        #expect(files.tree.first?.name == "models")
        try files.createFile(name: "book", in: "models")
        #expect(files.project.files["models/book.py"] != nil)
        #expect(files.folders.isEmpty, "a folder with a file in it is just a path")
        #expect(files.tree.first?.children.map(\.name) == ["book.py"])
    }

    @Test func renamingKeepsTheTabAndTheWorkAndNeverTouchesTheEntry() throws {
        var files = BuildFiles(project: BuildFixtures.project(["a.py": "text\n"]))
        files.open("a.py")
        let moves = try files.rename("a.py", to: "b")
        #expect(moves.count == 1 && moves[0].to == "b.py")
        #expect(files.project.files["b.py"] == "text\n")
        #expect(files.activeFile == "b.py")
        #expect(files.openFiles.contains("b.py"))
        #expect(throws: BuildFileProblem.self) { try files.rename("solution.py", to: "main") }
        #expect(throws: BuildFileProblem.self) { try files.delete("solution.py") }
    }

    @Test func aRenameOntoAnotherFileIsRefused() {
        var files = BuildFiles(project: BuildFixtures.project(["a.py": "1", "b.py": "2"]))
        #expect(throws: BuildFileProblem("b.py already exists.")) { try files.rename("a.py", to: "b") }
    }

    @Test func aDeletedFileComesBackAsItStartedAndShows() throws {
        var files = BuildFiles(project: BuildFixtures.project(["pkg/a.py": "1\n"]))
        try files.delete("pkg/a.py")
        try files.restore("pkg/a.py", text: "1\n")
        #expect(files.project.files["pkg/a.py"] == "1\n")
        #expect(files.activeFile == "pkg/a.py" && files.openFiles.contains("pkg/a.py"))
        #expect(throws: BuildFileProblem("pkg/a.py already exists.")) { try files.restore("pkg/a.py", text: "") }
    }

    @Test func aFileComesBackOnlyWhereTheProjectsRulesAllow() {
        var files = BuildFiles(project: BuildFixtures.project(["pkg/b.py": "b\n"]))
        #expect(throws: BuildFileProblem.self) { try files.restore("Pkg/a.py", text: "a\n") }
        #expect(files.project.files["Pkg/a.py"] == nil, "nothing changed")
    }

    @Test func aCopyOfTheFilesChangesAloneSoTheStarterStaysAsItStarted() {
        let starter = BuildFiles(project: BuildFixtures.project(["a.py": "a\n"]))
        var files = starter
        files.setText("A\n", for: "a.py")
        #expect(starter.project.files["a.py"] == "a\n")
        #expect(files.project.files["a.py"] == "A\n")
    }

    @Test func revertPutsTextBackBringsAFileBackOrDeletesANewOne() {
        let start = ["main.py": "m\n", "a.py": "a\n", "gone.py": "g\n", "tests/t.py": "t\n"]
        let now = ["main.py": "m\n", "a.py": "A\n", "new.py": "n\n", "tests/t.py": "T\n"]
        func plan(_ path: String) -> ProjectRevert? {
            ProjectRevert.plan(path: path, start: start, now: now, entry: "main.py", readOnly: ["tests/t.py"])
        }
        #expect(plan("a.py") == .setText("a\n"))
        #expect(plan("gone.py") == .restore("g\n"))
        #expect(plan("new.py") == .delete)
        #expect(plan("main.py") == nil, "nothing changed")
        #expect(plan("tests/t.py") == nil, "a read-only test isn't the person's to revert")
        #expect(ProjectRevert.plan(path: "main.py", start: [:], now: ["main.py": "x"], entry: "main.py") == nil, "the entry file never goes")
    }

    @Test func aFolderMovesAndGoesWithEverythingInIt() throws {
        var files = BuildFiles(project: BuildFixtures.project(["pkg/a.py": "1", "pkg/sub/b.py": "2"]))
        files.open("pkg/sub/b.py")
        let moves = try files.rename("pkg", to: "lib")
        #expect(Set(moves.map(\.to)) == ["lib/a.py", "lib/sub/b.py"])
        #expect(files.activeFile == "lib/sub/b.py")
        let gone = try files.delete("lib")
        #expect(Set(gone) == ["lib/a.py", "lib/sub/b.py"])
        #expect(files.activeFile == "solution.py", "the editor always shows a file")
        #expect(files.tree.map(\.path) == ["solution.py"])
    }

    @Test func theEntryFileComesFirstAmongTheFiles() {
        let files = BuildFiles(project: BuildFixtures.project(["a.py": "", "z.py": ""]))
        #expect(files.tree.map(\.path) == ["solution.py", "a.py", "z.py"])
    }

    @Test func theLastTabStays() {
        var files = BuildFiles(project: BuildFixtures.project(["a.py": ""]))
        files.open("a.py")
        files.close("a.py")
        #expect(files.activeFile == "solution.py")
        files.close("solution.py")
        #expect(files.openFiles == ["solution.py"])
    }
}

@Suite("Build questions in the catalog and History")
struct BuildCatalogAndHistoryTests {
    @Test func aConvertedQuestionIsItsOwnDomainAndUnconvertedOnesStayWhereTheyAre() throws {
        let (repo, temp) = try CatalogRepositoryTests.repo()
        let db = try SQLiteDatabase(path: temp.url.appending(path: "catalog.db").path)
        defer { db.close() }
        try db.executeScript("""
            INSERT INTO question (rid, id, category_id, track_id, topic_id, title, summary, known_as, difficulty, answer, status, modes, formats)
              VALUES (900002, 'lld-shelf', 'build', 'lld', 'lld/parking-lot', 'Shelf', 'A shelf', '', 2, 'build', 'verified', 1, 7);
            INSERT INTO question_fts(question_fts) VALUES ('rebuild');
            """)
        let entry = try #require(repo.entry(id: "lld-shelf"))
        #expect(entry.domain == "build")
        #expect(entry.formats == [.classic, .machineCoding, .implementation])
        #expect(entry.isBuild)
        #expect(entry.hasCodeJudge, "its hidden tests are fetched like any question with a judge")
        let unconverted = try #require(repo.entry(id: "design-a-parking-lot"))
        #expect(unconverted.domain == "system-design", "an unconverted question is exactly as it was")
        #expect(unconverted.formats.isEmpty)
        #expect(!unconverted.isBuild)
        #expect(!unconverted.hasCodeJudge)
        var builds = CatalogRepository.ExploreQuery()
        builds.domain = "build"
        #expect(repo.explore(builds).map(\.id) == ["lld-shelf"])
        var dsa = CatalogRepository.ExploreQuery()
        dsa.domain = "dsa"
        #expect(!repo.explore(dsa).contains { $0.id == "lld-shelf" })
        var design = CatalogRepository.ExploreQuery()
        design.domain = "system-design"
        #expect(repo.explore(design).map(\.id) == ["design-a-parking-lot"])
        #expect(repo.systemDesignListings().map(\.id) == ["design-a-parking-lot"], "a converted question is not a talk-and-board page any more")
        let flags = try #require(QuestionFlagSubject(entry: entry))
        #expect(flags.reasons.count == QuestionFlagKind.offered(hasTests: true, hasSolution: true).count)
    }

    private func entry(format: BuildFormat?, at date: Date) -> SessionHistoryEntry {
        var record = SessionRecord.practice(
            sessionID: UUID(), startedAt: date, problem: BuildFixtures.dossier(), isRandom: false, language: .python, targetMinutes: 60,
            candidateName: nil, settings: OpenGrindSettings())
        record.buildFormat = format
        let outcome = PracticeOutcome(
            endedAt: date, timeTaken: 1, timerUsed: false, targetMinutes: 60, lastRun: nil, lastSubmit: nil, runs: 0, submits: 0, finalCode: "",
            hintsRevealed: [], solutionShown: false, solutionShownAt: nil, continuedFrom: nil)
        return SessionHistoryEntry(id: UUID().uuidString, directory: URL(fileURLWithPath: "/tmp/\(UUID().uuidString)"), record: record, practice: outcome)
    }

    @Test func theIndexRecordsTheFormatAndTheNewestOneIsRemembered() throws {
        let temp = TemporaryDirectory("opengrind-format")
        let user = UserStore.open(UserStoreConfig(directory: temp.url, schema: try UserSchema.bundled(), freeSpace: { _ in Int64.max }))
        let store = UserProgressStore(user: user)
        let now = Date(timeIntervalSince1970: 1_800_000_000)
        store.indexAttempts([entry(format: .classic, at: now), entry(format: .implementation, at: now.addingTimeInterval(60)), entry(format: nil, at: now.addingTimeInterval(120))])
        #expect(store.lastBuildFormat(question: "shelf-of-books") == .implementation, "the newest attempt that has a format")
        #expect(store.lastBuildFormat(question: "another") == nil)
    }

    @Test func aFinishedProjectIsWrittenFileByFileAndHistoryStillReadsIt() throws {
        let temp = TemporaryDirectory("opengrind-format")
        let store = SessionStore(paths: OpenGrindPaths(root: temp.url))
        var record = SessionRecord.practice(
            startedAt: Date(timeIntervalSince1970: 1_800_000_000), problem: BuildFixtures.dossier(), isRandom: false, language: .python,
            targetMinutes: 60, candidateName: nil, settings: OpenGrindSettings())
        record.buildFormat = .machineCoding
        var outcome = PracticeOutcome(
            endedAt: record.startedAt, timeTaken: 1, timerUsed: false, targetMinutes: 60, lastRun: nil, lastSubmit: nil, runs: 0, submits: 0,
            finalCode: "class Shelf: pass", hintsRevealed: [], solutionShown: false, solutionShownAt: nil, continuedFrom: nil)
        outcome.buildFormat = .machineCoding
        outcome.stagesPassed = ["fill"]
        let directory = try store.savePractice(record, outcome: outcome, project: BuildFixtures.project(["pkg/a.py": "a\n"]))
        #expect((try? String(contentsOf: directory.projectDirectory.appending(path: "pkg/a.py"), encoding: .utf8)) == "a\n")
        let read = try #require(store.history().first)
        #expect(read.record.buildFormat == .machineCoding)
        #expect(read.practice?.stagesPassed == ["fill"])
        let bad = BuildProject(language: .python, files: ["solution.py": "", "../up.py": ""], entry: "solution.py")
        #expect(throws: BuildDraftError.self) { try directory.writeProject(bad) }
    }
}
