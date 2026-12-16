import Foundation
import OpenGrindCore
@testable import OpenGrindSession
import Synchronization
import Testing
@testable import OpenGrindApp

/// The one start sheet: what it opens with for each kind of question, what an "again" fills in, the formats an
/// Interview can't run, the key check at Start, and that every way in opens it.
@MainActor
@Suite("Start sheet", .serialized)
struct StartSheetTests {
    // MARK: - Questions of each kind

    private static let dsa = CatalogEntry(id: "pair-gap", title: "Pair With Gap", difficulty: .easy, topics: [])
    private static let build = CatalogEntry(
        id: "parking-lot", title: "Parking Lot", difficulty: .medium, topics: [], domain: "lld", category: "build", answer: "build",
        formats: [.implementation, .machineCoding, .classic])
    private static let codebase = CatalogEntry(
        id: "spreadsheet-formulas", title: "Spreadsheet Formulas", difficulty: .medium, topics: [], modes: [.practice, .interview],
        domain: "codebase", category: "debug-review", answer: "fix", codebaseFormats: [.inheritedProject, .codeReading, .assessment, .onYourOwn])

    private static func record(_ entry: CatalogEntry) -> SessionRecord {
        SessionRecord(
            sessionID: UUID(), startedAt: Date(), problem: SessionProblem(id: entry.id, title: entry.title, difficulty: entry.difficulty),
            isRandom: false, language: .python, durationMinutes: 45, strictness: .standard, mode: .voice, interviewerName: "Sam",
            candidateName: nil, settings: OpenGrindSettings(), voiceUsed: nil)
    }

    /// A real (not demo) app on its own data root: modes aren't forced to text, and nothing reaches the Keychain.
    private func app(_ temp: TemporaryDirectory, catalog: URL? = nil) -> AppModel {
        let app = TestApp.make(options: LaunchOptions.parse(["/x/OpenGrind", "--data-root=\(temp.url.path)"] + (catalog.map { ["--catalog-dir=\($0.path)"] } ?? [])))
        app.catalogSession = OfflineURLProtocol.session
        app.stopWatchingNetwork()
        return app
    }

    @Test func aCodingQuestionOpensOnTheSessionClickedWithTheLastChoices() {
        let temp = TemporaryDirectory()
        let app = app(temp)
        app.settings.interview.language = .java
        app.settings.interview.durationMinutes = 60
        app.settings.interview.mode = .text
        let sheet = SetupModel(app: app, entry: Self.dsa, isRandom: false, kind: .practice)
        #expect(sheet.kind == .practice, "the button clicked, not the kind last chosen")
        #expect(sheet.kinds == [.practice, .learn, .interview], "the question page's order")
        #expect(sheet.language == .java && sheet.languages == CodeLanguage.programming, "Practice has a language too")
        #expect(sheet.durationMinutes == 60 && sheet.mode == .text)
        #expect(!sheet.hasFormats && sheet.codebase == nil && !sheet.needsModels)
        #expect(SetupModel(app: app, entry: Self.dsa, isRandom: false, kind: .interview).needsModels)
        _ = temp
    }

    @Test func anInterviewTalksAloudUnlessTypedWasTheLastChoice() {
        let temp = TemporaryDirectory()
        let app = app(temp)
        #expect(app.settings.interview.mode == .voice, "Aloud is the default")
        #expect(SetupModel(app: app, entry: Self.dsa, isRandom: false, kind: .interview).mode == .voice)
        let codebase = SetupModel(app: app, entry: Self.codebase, isRandom: false, kind: .interview)
        #expect(codebase.codebaseMode == .voice, "a Codebase Interview opens aloud, not typed")
        app.settings.interview.mode = .text
        #expect(SetupModel(app: app, entry: Self.codebase, isRandom: false, kind: .interview).codebaseMode == .text, "typed, as last chosen")
        app.settings.interview.mode = .textInVoiceOut
        #expect(SetupModel(app: app, entry: Self.codebase, isRandom: false, kind: .interview).codebaseMode == .voice)
        _ = temp
    }

    @Test func aChoiceIsRememberedAsSoonAsItIsMade() {
        let temp = TemporaryDirectory()
        let app = app(temp)
        let sheet = SetupModel(app: app, entry: Self.dsa, isRandom: false, kind: .practice)
        sheet.kind = .learn
        #expect(app.settings.interview.kind == .learn)
        _ = temp
    }

    @Test func aBuildQuestionHasItsThreeFormatsAndMachineCodingHasNoInterview() {
        let temp = TemporaryDirectory()
        let app = app(temp)
        let sheet = SetupModel(app: app, entry: Self.build, isRandom: false, kind: .practice)
        #expect(sheet.hasFormats && sheet.buildFormat == .implementation)
        sheet.choose(.machineCoding)
        #expect(sheet.buildFormat == .machineCoding && sheet.formatIsPracticeOnly)
        #expect(sheet.kindUnavailable(.interview) == "Machine coding is a round alone, so it has no interview.")
        #expect(sheet.kindUnavailable(.practice) == nil && sheet.kindUnavailable(.learn) == nil)
        sheet.kind = .interview
        #expect(sheet.buildFormat == .implementation, "an Interview moves to a format it can run")
        sheet.choose(.machineCoding)
        #expect(sheet.buildFormat == .implementation, "and keeps to them")
        sheet.choose(.classic)
        #expect(sheet.buildFormat == .classic)
        sheet.kind = .learn
        #expect(!sheet.hasFormats, "Learn is staged: no format to choose")
        app.buildFormatChoice[Self.build.id] = .machineCoding
        #expect(SetupModel(app: app, entry: Self.build, isRandom: false, kind: .interview).buildFormat == .implementation,
                "opened on Interview, a round alone isn't kept")
        _ = temp
    }

    @Test func aCodebaseQuestionHasItsFourFormatsAndAssessmentHasNoInterview() {
        let temp = TemporaryDirectory()
        let app = app(temp)
        let sheet = SetupModel(app: app, entry: Self.codebase, isRandom: false, kind: .practice)
        let part = try! #require(sheet.codebase)
        #expect(sheet.kinds == [.practice, .interview], "Codebase has no Learn")
        #expect(part.format == .inheritedProject && sheet.needsModels, "With AI first, and it needs the plan or a key")
        #expect(StartSheet.sessionDetail(.practice, model: sheet) == "You, the tests and an AI assistant")
        sheet.choose(.onYourOwn)
        #expect(!sheet.needsModels, "On your own needs nothing")
        #expect(StartSheet.sessionDetail(.practice, model: sheet) == "Just you and the tests, no AI")
        sheet.choose(.assessment)
        #expect(sheet.kindUnavailable(.interview) == "Assessment is a round alone, so it has no interview.")
        sheet.kind = .interview
        #expect(part.format == .inheritedProject)
        sheet.choose(.assessment)
        #expect(part.format == .inheritedProject)
        #expect(sheet.modelRoles.contains(.assistant) && sheet.modelRoles.contains(.talker))
        _ = temp
    }

    @Test func aSystemDesignQuestionHasLearnAndInterviewOnly() {
        let temp = TemporaryDirectory()
        let app = app(temp)
        let entry = CatalogEntry(id: "hld-x", title: "X", difficulty: .medium, topics: [], modes: [.learn, .interview])
        let sheet = SetupModel(app: app, entry: entry, isRandom: false, designLevel: .medium, kind: .practice)
        #expect(sheet.kind == .interview, "its Practice is the board, not a session")
        #expect(sheet.kinds == [.learn, .interview] && sheet.languages.isEmpty)
        _ = temp
    }

    // MARK: - Teaching style

    private static let design = CatalogEntry(id: "hld-x", title: "X", difficulty: .medium, topics: [], modes: [.learn, .interview])

    private static let sql = CatalogEntry(
        id: "active-businesses", title: "Active Businesses", difficulty: .medium, topics: [], domain: "sql", category: "sql", answer: "query")

    @Test func theTeachingRowIsOnALearnSheetOfADesignDSASQLOrBuildQuestion() {
        let temp = TemporaryDirectory()
        let app = app(temp)
        #expect(app.settings.interview.teaching == .walkthrough, "Walkthrough is the default")
        let learn = SetupModel(app: app, entry: Self.design, isRandom: false, designLevel: .medium, kind: .learn)
        #expect(learn.offersTeachingStyle && learn.teaching == .walkthrough && learn.teachingToStart == .walkthrough)
        learn.teaching = .socratic
        #expect(learn.teachingToStart == .socratic)
        learn.kind = .interview
        #expect(!learn.offersTeachingStyle && learn.teachingToStart == .socratic, "an interview has no style")
        // A DSA, SQL or Build lesson has the row too, and a remembered Walkthrough starts one.
        for entry in [Self.dsa, Self.sql, Self.build] {
            let lesson = SetupModel(app: app, entry: entry, isRandom: false, kind: .learn)
            #expect(lesson.offersTeachingStyle && lesson.teachingToStart == .walkthrough, "\(entry.id)")
            lesson.kind = .interview
            #expect(!lesson.offersTeachingStyle && lesson.teachingToStart == .socratic, "\(entry.id)")
        }
        // A Build question reached through the design list too.
        #expect(SetupModel(app: app, entry: Self.build, isRandom: false, designLevel: .medium, kind: .learn).offersTeachingStyle)
        // A Codebase question: no row, and whatever was remembered, the lesson is Socratic.
        let other = SetupModel(app: app, entry: Self.codebase, isRandom: false, kind: .learn)
        #expect(!other.offersTeachingStyle && other.teaching == .walkthrough && other.teachingToStart == .socratic)
        #expect(!SetupModel(app: app, entry: Self.dsa, isRandom: false, kind: .practice).offersTeachingStyle)
        _ = temp
    }

    @Test func helpHasNoTeachingRow() {
        let temp = TemporaryDirectory()
        let app = app(temp)
        let help = SetupModel(app: app, entry: Self.design, isRandom: false, designLevel: .medium, kind: .help)
        #expect(!help.offersTeachingStyle && help.teachingToStart == .socratic)
        _ = temp
    }

    @Test func theSheetOpensOnTheRememberedStyleOrTheOneAnOlderLessonUsed() {
        let temp = TemporaryDirectory()
        let app = app(temp)
        app.settings.interview.teaching = .socratic
        #expect(SetupModel(app: app, entry: Self.design, isRandom: false, designLevel: .medium, kind: .learn).teaching == .socratic)
        app.settings.interview.teaching = .walkthrough
        var record = Self.record(Self.design)
        record.kind = .learn
        #expect(StartPrefill(record: record).teaching == .socratic, "a lesson from before there were two styles was Socratic")
        record.teaching = .walkthrough
        let again = SetupModel(app: app, entry: Self.design, isRandom: false, designLevel: .medium, prefill: StartPrefill(record: record))
        #expect(again.kind == .learn && again.teaching == .walkthrough)
        record.kind = .interview
        #expect(StartPrefill(record: record).teaching == nil)
        _ = temp
    }

    // MARK: - Again

    @Test func againIsFilledInFromTheAttempt() throws {
        let temp = TemporaryDirectory()
        let app = app(temp)
        app.settings.interview.mode = .voice
        var record = Self.record(Self.dsa)
        record.kind = .interview
        record.language = .cpp
        record.mode = .text
        record.durationMinutes = 30
        record.strictness = .supportive
        let sheet = SetupModel(app: app, entry: Self.dsa, isRandom: false, prefill: StartPrefill(record: record))
        #expect(sheet.kind == .interview && sheet.language == .cpp && sheet.mode == .text)
        #expect(sheet.durationMinutes == 30 && sheet.strictness == .supportive)

        record.kind = .practice
        record.codebaseFormat = .codeReading
        let practice = StartPrefill(record: record)
        #expect(practice.kind == .practice && practice.mode == nil && practice.durationMinutes == nil, "a practice chose no talk mode or length")
        let codebase = SetupModel(app: app, entry: Self.codebase, isRandom: false, prefill: practice)
        #expect(codebase.codebase?.format == .codeReading && codebase.codebase?.preferredLanguage == .cpp)

        record.kind = .help
        #expect(StartPrefill(record: record).kind == .practice, "help repeats as the practice it joined")
        _ = temp
    }

    @Test func aCodebaseInterviewRepeatsAsAnInterview() throws {
        var record = Self.record(Self.codebase)
        record.kind = .practice
        record.mode = .voice
        var outcome = PracticeOutcome(
            endedAt: Date(), timeTaken: 60, timerUsed: false, targetMinutes: 60, lastRun: nil, lastSubmit: nil, runs: 0, submits: 0,
            finalCode: "", hintsRevealed: [], solutionShown: false, solutionShownAt: nil, continuedFrom: nil)
        outcome.codebaseInterview = true
        outcome.codebaseFormat = .inheritedProject
        outcome.finalLanguage = .java
        let entry = SessionHistoryEntry(id: "a", directory: URL(filePath: "/tmp/a"), record: record, outcome: nil, practice: outcome)
        let prefill = StartPrefill(entry: entry)
        #expect(prefill.kind == .interview && prefill.mode == .voice && prefill.codebaseFormat == .inheritedProject && prefill.language == .java)
    }

    // MARK: - The key check at Start


    @Test func anInvalidRememberedLanguageOrFormatFallsBack() {
        let temp = TemporaryDirectory()
        let app = app(temp)
        #expect(SetupModel.resolvedLanguage(preferred: .java, installed: [.python, .cpp]) == .python, "a language that can't run here")
        #expect(SetupModel.resolvedLanguage(preferred: .java, installed: nil) == .java, "toolchains not looked for yet")
        let fewer = CatalogEntry(id: "kv", title: "KV", difficulty: .medium, topics: [], domain: "lld", category: "build", answer: "build",
                                 formats: [.implementation, .classic])
        #expect(SetupModel(app: app, entry: fewer, isRandom: false, prefill: StartPrefill(kind: .practice, buildFormat: .machineCoding)).buildFormat
                == .implementation, "a remembered format the question doesn't offer")
        let onlyTwo = CatalogEntry(id: "cb", title: "CB", difficulty: .medium, topics: [], domain: "codebase", codebaseFormats: [.codeReading, .onYourOwn])
        app.codebaseFormatChoice["cb"] = .assessment
        #expect(SetupModel(app: app, entry: onlyTwo, isRandom: false, kind: .practice).codebase?.format == .codeReading)
        _ = temp
    }

    @Test func learnNeverLeavesTheInterviewTileOffWithNoWayToChange() {
        let temp = TemporaryDirectory()
        let app = app(temp)
        app.buildFormatChoice[Self.build.id] = .machineCoding
        let sheet = SetupModel(app: app, entry: Self.build, isRandom: false, kind: .learn)
        #expect(sheet.buildFormat != .machineCoding && sheet.kindUnavailable(.interview) == nil)
        let practice = SetupModel(app: app, entry: Self.build, isRandom: false, kind: .practice)
        #expect(practice.buildFormat == .machineCoding && practice.kindUnavailable(.interview) != nil, "in Practice the Format row is there to change it")
        practice.kind = .learn
        #expect(practice.kindUnavailable(.interview) == nil)
        _ = temp
    }

    @Test func aCodebaseInterviewKeepsAThreeWayTalkModeRemembered() {
        #expect(SetupModel.rememberedMode(.voice, over: .textInVoiceOut) == .textInVoiceOut)
        #expect(SetupModel.rememberedMode(.voice, over: .text) == .voice)
        #expect(SetupModel.rememberedMode(.text, over: .textInVoiceOut) == .text)
        #expect(SetupModel.rememberedMode(.voice, over: .voice) == .voice)
    }

    @Test(.timeLimit(.minutes(10)))
    func aCodebaseInterviewRunsInTheSheetsVoiceAndKeepsTheTalkModeRemembered() async throws {
        let temp = TemporaryDirectory()
        let app = app(temp)
        app.factories = Tripwire(fails: false).factories
        app.choosePlan(false)
        app.settings.interview.mode = .textInVoiceOut
        let sheet = SetupModel(app: app, entry: Self.codebase, isRandom: false, kind: .interview)
        app.replaceSetup(with: sheet)
        var picked = VoiceSettings()
        picked.engine = .system
        sheet.voice = picked
        #expect(app.settings.voice != picked)
        await sheet.start()
        #expect(app.settings.voice == picked, "the room reads the app's voice, now the sheet's")
        #expect(app.settings.interview.mode == .textInVoiceOut, "Voice here doesn't overwrite the three-way choice")
        app.closeStartSheet()
        _ = temp
    }

    @Test func aRandomPickIsAnInterviewAndNamesNothing() {
        let temp = TemporaryDirectory()
        let app = app(temp)
        let sheet = SetupModel(app: app, entry: Self.codebase, isRandom: true, kind: .interview)
        #expect(sheet.kinds == [.interview] && sheet.title == ProblemPresentation.hiddenTitle)
        _ = temp
    }

    // MARK: - The key check at Start

    /// A real app with Add Up on disk, its own Claude key stored, the key server stubbed in the process, and factories that record.
    private func keyed(_ temp: TemporaryDirectory, server: KeyServer.Answer, fails: Bool = true) async throws -> (AppModel, SetupModel, Tripwire) {
        let folder = temp.url.appending(path: "built", directoryHint: .isDirectory)
        try AppFixtures.writeQuestion(id: "add-up", title: "Add Up", to: folder)
        let app = app(temp, catalog: folder)
        // The launch's own work done first: once the catalog is open it lets go of a sheet for a question the catalog doesn't list, and
        // this one is only in the folder. With the catalog cloned in a moment that happened mid-test (28 Nov).
        try await eventually("the launch finished") { app.launchWorkDone && app.toolchainsCheckedAt != nil && !app.isCheckingToolchains }
        let tripwire = Tripwire(fails: fails)
        app.factories = tripwire.factories
        KeyServer.reset(server)
        app.factories.keyVerifier = KeyServer.verifier()
        // A server that answers is waited for: on a busy Mac its answer can take longer than the app's own limit. Only the test of a
        // server that never answers sets that short limit.
        app.keyCheckTimeout = .seconds(120)
        app.choosePlan(false)
        try app.keys.setKey("sk-ant-a-key-long-enough-to-mask", for: .anthropic)
        app.keyController(.anthropic).refresh()
        // Read from the catalog folder at Start, as the plan tests do: no catalog database is needed.
        let entry = CatalogEntry(id: "add-up", title: "Add Up", difficulty: .easy, topics: [], modes: [.practice, .interview])
        let sheet = SetupModel(app: app, entry: entry, isRandom: false, kind: .interview)
        // Typed: a spoken round's readiness looks at the speech models, which isn't what this checks.
        sheet.mode = .text
        app.replaceSetup(with: sheet)
        return (app, sheet, tripwire)
    }

    @Test(.timeLimit(.minutes(10)))
    func aRejectedKeyShowsItsRowInsteadOfStarting() async throws {
        let temp = TemporaryDirectory()
        let (app, sheet, tripwire) = try await keyed(temp, server: .refuse)
        #expect(sheet.readiness(in: app).isReady, "a stored key looks fine until it is asked")

        await sheet.start()
        #expect(KeyServer.asked == 1, "one free request was made")
        #expect(tripwire.calls.isEmpty, "nothing was prepared: \(tripwire.calls)")
        #expect(app.interview == nil && sheet.stage == .choosing && app.setup === sheet, "the sheet stays up")
        let readiness = sheet.readiness(in: app)
        #expect(readiness.items.map(\.fix) == [.chatKey(.anthropic)], "the key's row, with its field as the fix")
        #expect(!sheet.canStart(readiness))
        #expect(sheet.keyCheckNote == nil)

        // The key is fixed: the provider accepts it, the row goes, and Start goes ahead.
        KeyServer.reset(.accept)
        #expect(await app.keyController(.anthropic).checkAtStart(using: KeyServer.verifier()) == .accepted)
        #expect(sheet.readiness(in: app).isReady, "the row clears once the key is accepted")
        _ = temp
    }

    @Test(.timeLimit(.minutes(10)))
    func noAnswerStartsAnywayWithANoteAndAGoodKeyIsAskedOnce() async throws {
        let temp = TemporaryDirectory()
        let (app, sheet, tripwire) = try await keyed(temp, server: .offline, fails: false)
        await sheet.start()
        #expect(sheet.keyCheckNote?.hasPrefix("Couldn't reach") == true)
        #expect(!tripwire.calls.isEmpty, "offline is not a refusal: the session went on to prepare")
        #expect(sheet.readiness(in: app).isReady, "and the key isn't marked")
        await sheet.cancel()
        app.interview?.close()

        // A server that never answers: the same, after the short limit.
        app.keyCheckTimeout = .milliseconds(500)
        KeyServer.reset(.hang)
        let started = ContinuousClock.now
        #expect(await app.checkKeysAtStart(roles: [.talker]).unreached == [.anthropic])
        #expect(ContinuousClock.now - started < .seconds(60), "the half-second limit here, not the request's own 600 s")

        // Accepted once, not asked again this run.
        KeyServer.reset(.accept)
        #expect(await app.checkKeysAtStart(roles: [.talker, .thinker, .report]) == (nil, []))
        #expect(KeyServer.asked == 1, "the three roles share one account, asked once")
        _ = await app.checkKeysAtStart(roles: [.talker])
        #expect(KeyServer.asked == 1, "remembered for the run")
        _ = temp
    }

    @Test(.timeLimit(.minutes(10)))
    func twoStartsMakeOneCheck() async throws {
        let temp = TemporaryDirectory()
        // The sheet holds its app weakly: the test keeps it.
        let (app, sheet, _) = try await keyed(temp, server: .refuse)
        async let first: Void = sheet.start()
        async let second: Void = sheet.start()
        _ = await (first, second)
        #expect(KeyServer.asked == 1)
        _ = (temp, app)
    }

    @Test(.timeLimit(.minutes(10)))
    func practiceAsksNoServer() async throws {
        let temp = TemporaryDirectory()
        let (app, _, _) = try await keyed(temp, server: .refuse)
        #expect(await app.checkKeysAtStart(roles: []) == (nil, []))
        let sheet = SetupModel(app: app, entry: CatalogEntry(id: "add-up", title: "Add Up", difficulty: .easy, topics: []), isRandom: false, kind: .practice)
        #expect(sheet.modelRoles.isEmpty && !sheet.needsModels)
        #expect(KeyServer.asked == 0)
        _ = temp
    }

    // MARK: - Every way in

    @Test(.timeLimit(.minutes(10)))
    func everyWayInOpensTheSheet() async throws {
        let temp = TemporaryDirectory()
        let app = app(temp)
        app.factories = Tripwire().factories
        let entry = CatalogEntry(id: "pair-gap", title: "Pair With Gap", difficulty: .easy, topics: [])
        app.listedForTests = [entry.id: entry, Self.codebase.id: Self.codebase]
        // A fresh data root opens on the first-run sheet, and nothing starts under a sheet.
        app.isOnboardingPresented = false
        let id = entry.id
        func opened(_ note: String, kind: SessionKind = .practice, on question: String = "pair-gap") {
            #expect(app.setup?.entry.id == question && app.setup?.kind == kind, "\(note): \(String(describing: app.setup?.kind))")
            #expect(app.practice == nil && app.interview == nil, "\(note): nothing starts until Start")
            app.closeStartSheet()
            #expect(app.setup == nil)
        }

        app.go(.explore)
        app.open(.question(id))
        let page = app.path
        for kind in [SessionKind.learn, .practice, .interview] {
            app.startSession(on: id, kind: kind)
            #expect(app.path == page, "the sheet goes over the page")
            opened("the question page's \(kind)", kind: kind)
        }

        let items = app.questionMenu(id: id, entry: entry, open: {}).compactMap { if case .action(let title, _, _, _, _) = $0 { title } else { nil } }
        #expect(items.filter { ["Learn", "Practice", "Interview"].contains($0) } == ["Practice", "Learn", "Interview"], "the right-click menu's order")
        for kind in [SessionKind.learn, .practice, .interview] {
            let menu = app.questionMenu(id: id, entry: entry, open: {})
            for case .action(let title, _, _, _, let run) in menu where title == SessionKindTiles.title(kind) { run() }
            opened("the right-click menu's \(kind)", kind: kind)
        }

        app.practice(SearchHit(id: id, kind: .question, target: .question(id), title: entry.title, canPractice: true))
        opened("the search box's ⌘Return")

        app.startRandom(.practice, among: [entry])
        opened("Random practice")

        app.practiseNow(problemID: id, language: .python)
        opened("a Learn summary's Practice")
        app.interviewOn(problemID: id)
        opened("a Learn summary's Interview", kind: .interview)

        // Interview again, from a real History row: its choices come with it.
        var record = Self.record(entry)
        record.kind = .interview
        record.language = .java
        record.durationMinutes = 30
        let folder = try app.store.create(record)
        await app.reloadHistory()
        app.practiseAgain(problemID: id, sessionID: folder.id)
        #expect(app.setup?.language == .java && app.setup?.durationMinutes == 30)
        opened("Interview again", kind: .interview)

        app.startSession(on: Self.codebase.id, kind: .interview)
        #expect(app.setup?.codebase != nil)
        opened("a Codebase question's Interview", kind: .interview, on: Self.codebase.id)

        app.startRandom(.interview, among: [Self.codebase])
        #expect(app.setup?.isRandom == true && app.setup?.kinds == [.interview] && app.path == page, "the pick's sheet, over the page, naming nothing")
        app.closeStartSheet()
        _ = temp
    }
}

/// The provider's key endpoint, in the process: nothing leaves this Mac. It refuses (401), accepts, is offline, or never answers.
enum KeyServer {
    enum Answer { case refuse, accept, offline, hang }
    private static let state = Mutex((answer: Answer.refuse, asked: 0))

    static var asked: Int { state.withLock { $0.asked } }
    static func reset(_ answer: Answer) { state.withLock { $0 = (answer, 0) } }

    static func verifier() -> APIKeyVerifier {
        let configuration = URLSessionConfiguration.ephemeral
        configuration.protocolClasses = [StubProtocol.self]
        // A request waits up to 600 s: far longer than any ceiling a test sets, so a test of the app's own short limit isn't about speed.
        return APIKeyVerifier(baseURLs: [.anthropic: URL(string: "https://keys.test")!], session: URLSession(configuration: configuration),
                              requestTimeout: 600)
    }

    final class StubProtocol: URLProtocol, @unchecked Sendable {
        override class func canInit(with request: URLRequest) -> Bool { true }
        override class func canonicalRequest(for request: URLRequest) -> URLRequest { request }
        override func startLoading() {
            let answer = KeyServer.state.withLock { state in
                state.asked += 1
                return state.answer
            }
            switch answer {
            case .hang:
                return
            case .offline:
                client?.urlProtocol(self, didFailWithError: URLError(.notConnectedToInternet))
            case .refuse, .accept:
                let refused = answer == .refuse
                let body = refused ? #"{"type":"error","error":{"type":"authentication_error","message":"invalid x-api-key"}}"# : #"{"data":[]}"#
                let response = HTTPURLResponse(url: request.url!, statusCode: refused ? 401 : 200, httpVersion: "HTTP/1.1", headerFields: ["content-type": "application/json"])!
                client?.urlProtocol(self, didReceive: response, cacheStoragePolicy: .notAllowed)
                client?.urlProtocol(self, didLoad: Data(body.utf8))
                client?.urlProtocolDidFinishLoading(self)
            }
        }
        override func stopLoading() {}
    }
}
