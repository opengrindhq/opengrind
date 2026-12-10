import Foundation
import OpenGrindCore
import OpenGrindSession
import Testing
@testable import OpenGrindApp

/// Help in the Build practice rooms: what each format hands across, and that it comes back as the help
/// room leaves it.
@MainActor
@Suite("Help in a Build room")
struct HelpBuildRoomTests {
    static func dossier() -> ProblemDossier {
        var dossier = AppFixtures.dossier(id: "shelf-of-books", title: "Shelf")
        dossier.signature = .design(DesignSignature(className: "Shelf", constructor: [], methods: [
            .init(name: "put", params: [], returns: .int), .init(name: "take", params: [], returns: .int), .init(name: "name_of", params: [], returns: .string),
        ]))
        dossier.tests = [
            TestCase(id: "fill-a", args: [], expected: 1, visible: true, stage: "fill"),
            TestCase(id: "empty-a", args: [], expected: 1, visible: true, stage: "empty"),
            TestCase(id: "tag-a", args: [], expected: 1, visible: true, stage: "tag"),
        ]
        dossier.build = BuildBlueprint(
            formats: [.classic, .machineCoding, .implementation],
            scenario: BuildScenario(opener: "Design a shelf.", brief: "A shelf holds books."),
            requirements: [
                BuildRequirement(id: "fill", stage: "fill", text: "Books go on the left.", ask: "Where do books go?", answer: "On the left."),
                BuildRequirement(id: "empty", stage: "empty", text: "Taking the last book empties it.", ask: "What empties it?", answer: "The last book."),
            ],
            stages: [BuildStage(id: "fill", title: "Fill", goal: "Put books on."), BuildStage(id: "empty", title: "Empty", goal: "Take books off."),
                     BuildStage(id: "tag", title: "Tag", goal: "Name books.")],
            twists: [BuildTwist(id: "tag", say: "Now books have tags.", listenFor: [], stage: "tag")],
            design: BuildDesign(overview: "A shelf and its books."),
            methodStages: ["put": "fill", "take": "empty", "name_of": "tag"])
        dossier.build?.dossier = BuildDossier(
            clarifications: [], entities: [], approaches: [], wrongApproaches: [], hints: [], deepDives: [], followUps: [], rubric: [],
            neverReveal: [], interviewerNotes: "")
        return dossier
    }

    static func model(_ format: BuildFormat) -> PracticeModel {
        let model = PracticeModel(
            problem: dossier(), language: .python, isRandom: false, settings: OpenGrindSettings(), runner: RecordingRunner(), store: nil,
            clock: ManualClock(), appIsDark: false, buildFormat: format)
        model.codeSource = { nil }
        model.projectSource = { nil }
        return model
    }

    static func pass(_ ids: [String]) -> RunResult {
        RunResult(status: .passed, language: .python, cases: ids.map { CaseResult(testID: $0, passed: true, visible: true, args: [], expected: 1, actual: 1) },
                  wallTimeMs: 5)
    }

    /// The help room the sheet's Start would make, on the demo's scripted teacher.
    static func helpRoom(over practice: PracticeModel, app: AppModel, store: SessionStore) async throws -> InterviewModel {
        let round = try #require(practice.helpDossier)
        var setup = InterviewSetup(problem: round, language: practice.language, mode: .text, kind: .help)
        setup.help = await practice.helpSeed(earlier: [], past: [])
        let session = InterviewSession(
            setup: setup, settings: OpenGrindSettings(),
            services: SessionServices(models: .provided(DemoInterview.models(for: setup.problem, language: .python, learn: true)),
                                      runner: RecordingRunner(), store: store))
        await session.prepare()
        try await session.start()
        let room = InterviewModel(session: session, initialState: await session.state, settings: OpenGrindSettings(), isDemo: true,
                                  store: store, joining: (practice, practice.helpHandover))
        room.codeReadTimeout = hangLimit
        app.enterHelp(room, over: practice)
        return room
    }

    /// Implementation: the project's files, the open stage and the skipped ones go across and come back as the room left them.
    @Test(.timeLimit(.minutes(10)))
    func aProjectAndItsStagesComeBackUnchanged() async throws {
        let temp = TemporaryDirectory()
        let store = SessionStore(root: temp.url.appending(path: "sessions"))
        let app = RoomFixtures.app(root: temp.url, questionsOnDisk: false)
        let practice = Self.model(.implementation)
        app.showPractice(practice)
        let build = try #require(practice.build)
        let entry = build.files.entry
        build.files.setText("class Shelf:\n    def put(self):\n        return 1\n", for: entry)
        practice.applyBuildRun(Self.pass(["fill-a"]), dossier: practice.problem.forBuildStage(through: "fill"))
        practice.skipStage()
        #expect(build.progress.stage == "tag" && build.progress.skipped == ["empty"])

        let seed = await practice.helpSeed(earlier: [], past: [])
        #expect(seed.build == HelpSeed.BuildAttempt(format: .implementation, stage: "tag", skipped: ["empty"]))
        #expect(seed.code.contains("=== \(entry) ===") && seed.code.contains("return 1"))
        #expect(seed.starter?.contains("=== \(entry) ===") == true)

        let room = try await Self.helpRoom(over: practice, app: app, store: store)
        #expect(app.practiceUnderHelp === practice && room.editor === practice.editor)
        #expect(room.buildFiles == build.files, "the project goes across as it is, not the round's starter")
        #expect(room.helpHandover?.statement === practice, "the Build room's own problem panel, its stages and its solution")
        #expect(room.setup.problem.isBuildRound && room.setup.problem.id == practice.problem.id)
        try await eventually { room.snapshot.buildStage == "tag" }

        // The page isn't what this test drives: the room reads its project as the events left it.
        room.codeSource = { [weak room] in room?.buildFiles.map { BuildProjectText.text($0.project) } }
        // Worked on in the room: a new file, and the entry file changed.
        #expect(room.createBuildFile(name: "book.py") == nil)
        // A tab's menu renames a file, except the entry file the tests load.
        #expect(room.renameBuildFile("book.py", to: "books.py") == nil)
        #expect(room.buildFiles?.project.files["books.py"] != nil && room.buildFiles?.project.files["book.py"] == nil)
        #expect(room.renameBuildFile(entry, to: "other.py")?.contains("keeps its name") == true)
        room.handleEditorEvent(.fileChange(path: entry, code: "class Shelf:\n    pass\n"))
        let filesInRoom = try #require(room.buildFiles)

        let back = await app.turnOffHelp()
        #expect(back === practice && app.practice === practice && !practice.isHelpOn && practice.helpSessions.count == 1)
        #expect(build.files == filesInRoom, "the files come back as the room left them")
        #expect(build.files.project.files["books.py"] != nil && build.files.project.files[entry] == "class Shelf:\n    pass\n")
        #expect(build.progress.stage == "tag" && build.progress.skipped == ["empty"], "the open stage and the skipped one are unchanged")
        #expect(practice.acceptsHelp, "Ask Sam is offered again")
    }

    /// Machine coding has no Learn round: help runs it as implementation, from its last main stage, with every requirement
    /// already shown on the room's own panel.
    @Test func machineCodingRunsAsImplementationWithEveryRequirementShown() async throws {
        let practice = Self.model(.machineCoding)
        #expect(practice.helpDossier?.buildRound?.format == .implementation)
        let seed = await practice.helpSeed(earlier: [], past: [])
        #expect(seed.build?.format == .machineCoding && seed.build?.stage == "empty", "the last main stage: every requirement")
        #expect(practice.build?.progress.reached.map(\.id) == ["fill", "empty"], "the panel shows the whole spec")
        #expect(practice.helpHandover.statement === practice)
    }

    /// Classic: talk and sketch. The drawing goes across, the pane it was on, what was drawn out; it comes back drawn on.
    @Test(.timeLimit(.minutes(10)))
    func classicCarriesItsSketch() async throws {
        let temp = TemporaryDirectory()
        let store = SessionStore(root: temp.url.appending(path: "sessions"))
        let app = RoomFixtures.app(root: temp.url, questionsOnDisk: false)
        let practice = Self.model(.classic)
        // The test plays the page's part (its changes below), so the real page, which starts when a picture of the sketch is asked for,
        // must not send its own scene in between.
        practice.board.silencePageForTest()
        app.showPractice(practice)
        practice.board.handle(.change(scene: "{\"sketch\":1}", elementCount: 2))
        practice.revealNext()
        #expect(practice.helpDossier?.buildRound?.format == .classic)
        let handover = practice.helpHandover
        #expect(handover.boardScene == "{\"sketch\":1}" && handover.pane == .board)
        let seed = await practice.helpSeed(earlier: [], past: [])
        #expect(seed.build == HelpSeed.BuildAttempt(format: .classic, drawnOut: ["Where do books go?"]))

        let room = try await Self.helpRoom(over: practice, app: app, store: store)
        room.board.silencePageForTest()
        #expect(room.board.latestScene == "{\"sketch\":1}", "the help room's board opens on the sketch")
        #expect(room.panel.shown == .board)
        #expect(room.snapshot.buildStage == nil)

        room.board.handle(.change(scene: "{\"sketch\":2}", elementCount: 3))
        await app.turnOffHelp()
        #expect(practice.board.latestScene == "{\"sketch\":2}" && practice.board.hasDrawn, "what was drawn in help comes back")
        #expect(!practice.isHelpOn)
    }

    /// Show solution in a Build room with help on tells the session, once, as a coding room's does.
    @Test func showingTheBuildSolutionDuringHelpTellsTheSession() {
        var dossier = Self.dossier()
        dossier.build?.chapter = BuildChapter([.implementation: [BuildChapter.Part(part: "stages", title: "Stage by stage", html: "<p>s</p>")]])
        let practice = PracticeModel(
            problem: dossier, language: .python, isRandom: false, settings: OpenGrindSettings(), runner: RecordingRunner(), store: nil,
            clock: ManualClock(), appIsDark: false, buildFormat: .implementation)
        practice.codeSource = { nil }
        practice.projectSource = { nil }
        var told = 0
        practice.helpJoined(HelpLink(hintShown: { _ in }, solutionShown: { told += 1 }))
        practice.openSolution()
        practice.hideSolution()
        practice.openSolution()
        #expect(practice.solutionStage == .shown && told == 1, "told when it is first shown, not each time it is opened")
    }

    /// A sketch loaded from its file reports no element count until it is touched, and still goes across: the help room opens on
    /// it, so what comes back is the old sketch with the new strokes, not the new strokes alone.
    @Test func aSketchLoadedFromFileGoesAcross() {
        let practice = Self.model(.classic)
        let scene = "{\"elements\":[{\"id\":\"a\",\"isDeleted\":false},{\"id\":\"b\",\"isDeleted\":true}]}"
        practice.board.load(scene: scene)
        #expect(practice.board.elementCount == 0 && practice.hasDrawing)
        #expect(practice.helpHandover.boardScene == scene)
        let blank = Self.model(.classic)
        #expect(!blank.hasDrawing && blank.helpHandover.boardScene == nil)
    }
}
