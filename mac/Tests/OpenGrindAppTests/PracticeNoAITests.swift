import Foundation
import OpenGrindCore
import OpenGrindLLM
import OpenGrindSession
import Synchronization
import Testing
@testable import OpenGrindApp

/// Every call a tripwire factory saw.
@MainActor
final class Tripwire {
    private(set) var calls: [String] = []
    /// False for the control test, which expects calls.
    let fails: Bool

    init(fails: Bool = true) {
        self.fails = fails
    }

    func hit(_ what: String) {
        calls.append(what)
        if fails { Issue.record("Practice reached the AI side: \(what)") }
    }

    /// Factories that record every call and, unless `fails` is false, fail the test.
    var factories: AIFactories {
        AIFactories(
            sessionServices: { [self] _, setup in
                hit("an interview's services (chat models) for \(setup.problem.id)")
                return SessionServices(models: .provided(TripwireModel.models(self)))
            },
            speechStack: { [self] paths in
                hit("the speech stack")
                return SpeechStack(paths: paths)
            },
            openMicrophone: { [self] _ in hit("the microphone") },
            codebaseAssistant: { [self] _, format in
                hit("a Codebase assistant for \(format.rawValue)")
                return AppModel.demoAssistant(for: format, pacing: .instant)
            },
            codebaseReportModel: { [self] _ in
                hit("a Codebase report's model")
                return (TripwireModel(tripwire: self), RoleModel(provider: .anthropic, model: "tripwire", effort: .low))
            })
    }
}

/// A chat model that must never be asked anything.
struct TripwireModel: ChatModel {
    let tripwire: Tripwire
    var providerName: String { "tripwire" }

    func stream(_ request: ChatRequest) -> AsyncThrowingStream<ChatEvent, Error> {
        Task { @MainActor in tripwire.hit("a chat model call (\(request.purpose))") }
        return AsyncThrowingStream { $0.finish(throwing: CancellationError()) }
    }

    @MainActor static func models(_ tripwire: Tripwire) -> ChatModels {
        let model = TripwireModel(tripwire: tripwire)
        return ChatModels(talker: model, thinker: model, report: model)
    }
}

/// Counts calls per role, in front of real (scripted) models.
final class CallCounter: Sendable {
    private let counts = Mutex<[ModelRole: Int]>([:])

    func record(_ role: ModelRole) { counts.withLock { $0[role, default: 0] += 1 } }
    func calls(_ role: ModelRole) -> Int { counts.withLock { $0[role] ?? 0 } }
    var total: Int { counts.withLock { $0.values.reduce(0, +) } }
}

struct CountingModel: ChatModel {
    let role: ModelRole
    let base: any ChatModel
    let counter: CallCounter
    var providerName: String { base.providerName }

    func stream(_ request: ChatRequest) -> AsyncThrowingStream<ChatEvent, Error> {
        counter.record(role)
        return base.stream(request)
    }
}

@MainActor
@Suite("Practice uses no AI")
struct PracticeNoAITests {
    /// The whole practice path, setup to History, with factories that fail if called: choosing
    /// Practice, the microphone check (with voice mode chosen underneath), starting, the timer,
    /// a hint, the solution, Run and Submit through the real runner, Finish and the attempt in
    /// History.
    @Test(.enabled(if: BundledPaths.available && BuiltCatalog.hasPublishedTests, "run mac/scripts/bundle-shards.sh with no flag first: its dry run leaves the hidden tests"))
    func fromSetupToHistoryNothingBuildsAModelSpeechOrTheMicrophone() async throws {
        let temp = TemporaryDirectory()
        let app = RoomFixtures.app(root: temp.url)
        let tripwire = Tripwire()
        app.factories = tripwire.factories
        try await eventually { app.repo != nil }
        let problemID = try #require(app.allEntries(limit: 1).first?.id)
        try #require(BuiltCatalog.installTests(for: problemID, in: app), "run mac/scripts/bundle-shards.sh: the tests come from its last run")
        app.selectedProblemID = problemID
        let setup = try #require(app.setup)

        setup.kind = .practice
        #expect(app.settings.interview.kind == .practice, "the choice is remembered as soon as it is made")
        setup.mode = .voice
        await setup.checkMicrophone()
        await setup.start()
        let practice = try #require(app.practice)
        #expect(app.setup == nil && app.interview == nil)
        #expect(practice.problem.id == problemID)

        practice.startTimer()
        practice.revealNextHint()
        practice.openSolution()
        practice.run()
        try await eventually { practice.runs == 1 && !practice.isRunningCode }

        await app.finishPractice()
        let id = try #require(practice.savedSessionID)
        // The attempt's page opens at once; the list that holds it is read just after.
        try await eventually { app.section == .history && app.historyPath.last == id && app.history.contains { $0.id == id } }
        let entry = try #require(app.history.first { $0.id == id })
        #expect(entry.isPractice)
        #expect(entry.practice?.hintsRevealed.count == 1)
        #expect(entry.practice?.solutionShown == true)
        #expect(entry.practice?.finalTally?.hiddenTotal ?? 0 > 0, "the run included the hidden tests")
        #expect(app.practiced.contains(problemID), "practice counts for the Practised filter")
        #expect(app.practice == nil)
        #expect(tripwire.calls.isEmpty)
    }

    /// With Codebase: an On your own room, opened, edited, run and finished, reaches no model.
    @Test func anOnYourOwnCodebaseRoomReachesNoModel() async throws {
        let temp = TemporaryDirectory()
        let app = RoomFixtures.app(root: temp.url)
        let tripwire = Tripwire()
        app.factories = tripwire.factories
        try await app.enterCodebase(Codebase.question(), format: .onYourOwn, model: .fast)
        let practice = try #require(app.practice)
        let codebase = try #require(practice.codebase)
        practice.codeSource = { nil }
        practice.projectSource = { nil }
        #expect(codebase.session.rights == nil)
        practice.handleEditorEvent(.fileChange(path: "pkg/a.py", code: "x = 3\n"))
        codebase.prompt = "Help me"
        practice.askAssistant()
        await app.finishPractice()
        #expect(codebase.session.chat.isEmpty)
        #expect(tripwire.calls.isEmpty)
    }

    /// The control for it: a With AI room asks the same tripwire for its assistant, once, as it opens.
    @Test func aWithAICodebaseRoomAsksForItsAssistantOnce() async throws {
        let temp = TemporaryDirectory()
        let app = RoomFixtures.app(root: temp.url)
        let tripwire = Tripwire(fails: false)
        app.factories = tripwire.factories
        try await app.enterCodebase(Codebase.question(), format: .inheritedProject, model: .fast)
        #expect(app.practice?.codebase?.session.rights != nil)
        #expect(tripwire.calls == ["a Codebase assistant for inherited-project"])
        app.practice?.close()
        app.clearPractice()
    }

    /// The control: the same tripwire does go off for an interview, so the test above would
    /// catch practice reaching for a model.
    @Test(.enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first")) func theTripwireCatchesAnInterview() async throws {
        let temp = TemporaryDirectory()
        let app = RoomFixtures.app(root: temp.url)
        let tripwire = Tripwire(fails: false)
        app.factories = tripwire.factories
        try await eventually { app.repo != nil }
        app.selectedProblemID = app.allEntries(limit: 1).first?.id
        let setup = try #require(app.setup)
        setup.kind = .interview
        setup.mode = .voice
        await setup.checkMicrophone()
        #expect(tripwire.calls == ["the microphone"])
        setup.mode = .text
        await setup.start()
        #expect(tripwire.calls.contains { $0.hasPrefix("an interview's services") })
        await setup.cancel()
    }

    /// "Continue without the interviewer": same problem, code and language, the time kept, the
    /// interviewer stopped, and not one model call after it returns.
    @Test func continuingWithoutTheInterviewerStopsItForGood() async throws {
        let temp = TemporaryDirectory()
        let store = SessionStore(root: temp.url.appending(path: "sessions"))
        let counter = CallCounter()
        let dossier = AppFixtures.dossier()
        let setup = InterviewSetup(problem: dossier, language: .python, durationMinutes: 30, mode: .text)
        let models = DemoInterview.models(for: dossier, language: .python).mapped { role, model in
            CountingModel(role: role, base: model, counter: counter)
        }
        let session = InterviewSession(
            setup: setup, settings: OpenGrindSettings(),
            services: SessionServices(models: .provided(models), runner: RecordingRunner(), store: store))
        await session.prepare()
        try await session.start()
        let room = InterviewModel(
            session: session, initialState: await session.state, settings: OpenGrindSettings(), isDemo: true, store: store)
        room.codeReadTimeout = hangLimit
        room.codeSource = { "def has_pair_with_gap(nums, k):\n    return 42\n" }

        let app = RoomFixtures.app(root: temp.url)
        let tripwire = Tripwire()
        app.factories = tripwire.factories
        app.enterRoom(room)
        try await eventually { room.snapshot.transcript.contains { $0.speaker == .interviewer && $0.end != nil } }
        #expect(counter.calls(.talker) > 0, "the interviewer was talking")
        let interviewID = try #require(await session.state.directory?.lastPathComponent)
        let elapsed = room.snapshot.elapsed
        room.showPane(.board)

        let practice = try #require(await app.continueWithoutInterviewer(room))
        let callsAtHandover = counter.total
        #expect(app.practice === practice)
        #expect(app.interview == nil)
        #expect(practice.problem.id == dossier.id)
        #expect(practice.language == .python)
        #expect(practice.latestCode.contains("return 42"), "the code on screen")
        #expect(practice.timer.isRunning && practice.timerElapsed >= elapsed, "the time already used carries on")
        #expect(practice.timer.targetMinutes == 30, "the interview's length is the target")
        #expect(practice.continuedFrom == interviewID)
        #expect(practice.panel.shown == .board, "the pane the room had on screen")

        guard case .finished(let result) = await session.state.status else {
            Issue.record("the interview session didn't finish")
            return
        }
        #expect(result.report == nil)
        #expect(result.outcome.reportError == nil, "no report was asked for")
        #expect(counter.calls(.report) == 0)

        // Nothing reaches a model afterwards, whatever is sent the stopped session's way.
        await session.send("Are you still there?")
        _ = await session.runTests(code: "x")
        try await Task.sleep(for: .seconds(1.5))  // quiet: a stopped room can't hand over twice
        #expect(counter.total == callsAtHandover)
        #expect(await app.continueWithoutInterviewer(room) == nil, "a stopped room can't hand over twice")

        // The interview stays in History without a report; the attempt points back to it.
        await app.finishPractice()
        let history = store.history()
        #expect(history.count == 2)
        let attempt = try #require(history.first { $0.isPractice })
        #expect(attempt.practice?.continuedFrom == interviewID)
        #expect(attempt.practice?.finalCode.contains("return 42") == true)
        let interview = try #require(history.first { !$0.isPractice })
        #expect(interview.id == interviewID && interview.isComplete && interview.overall == nil)
        #expect(tripwire.calls.isEmpty)
    }
}
