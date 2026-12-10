import Foundation
import OpenGrindCore
import OpenGrindLLM
import OpenGrindRunner
import OpenGrindSession
import Synchronization
@testable import OpenGrindApp

/// A runner that takes its time and counts its calls: enough to catch a run that was queued
/// instead of dropped.
final class SlowRunner: CodeRunner {
    let delay: Duration
    private let count = Mutex(0)

    init(delay: Duration) {
        self.delay = delay
    }

    var calls: Int { count.withLock { $0 } }

    func availableLanguages() async -> [CodeLanguage] { CodeLanguage.allCases }

    func run(code: String, language: CodeLanguage, dossier: ProblemDossier, tests: [TestCase]) async -> RunResult {
        count.withLock { $0 += 1 }
        try? await Task.sleep(for: delay)
        return RunResult(status: .passed, language: language, cases: [], wallTimeMs: 1)
    }
}

@MainActor
enum RoomFixtures {
    /// A text interview on the fixture dossier with the demo's scripted models, prepared,
    /// started, and wrapped in the room's model as the app would.
    static func startedRoom(
        runner: (any CodeRunner)? = nil, store: SessionStore? = nil, report: (any ChatModel)? = nil,
        minutes: Double = 45, clock: any InterviewClock = SystemClock(), ears: (any SpeechInput)? = nil,
        kind: SessionKind = .interview, talker: (any ChatModel)? = nil, dossier: ProblemDossier? = nil,
        teaching: TeachingStyle = .socratic
    ) async throws -> (room: InterviewModel, session: InterviewSession) {
        let dossier = dossier ?? AppFixtures.dossier()
        var setup = InterviewSetup(
            problem: dossier, language: .python, durationMinutes: minutes, mode: ears == nil ? .text : .voice, kind: kind)
        setup.teaching = teaching
        var models = DemoInterview.models(for: dossier, language: .python, learn: kind == .learn, walkthrough: setup.walks)
        if let report { models.report = report }
        if let talker { models.talker = talker }
        let ports: SessionServices.SpeechPortsFactory? = ears.map { ears in
            { @Sendable _, _ in SpeechPorts(input: ears, output: SilentMouth(), route: .headphones) }
        }
        let session = InterviewSession(
            setup: setup, settings: OpenGrindSettings(),
            services: SessionServices(
                models: .provided(models), speechPorts: ports, runner: runner, store: store, clock: clock))
        await session.prepare()
        try await session.start()
        let room = InterviewModel(
            session: session, initialState: await session.state, settings: OpenGrindSettings(), isDemo: true,
            store: store ?? SessionStore(root: FileManager.default.temporaryDirectory.appending(path: "opengrind-unused-\(UUID())")))
        room.codeReadTimeout = hangLimit
        room.defaults = TestApp.defaults()
        return (room, session)
    }

    /// A report model that answers only after `delay`: a report "being written".
    static func slowReport(delay: Duration) -> ScriptedChatModel {
        let report = DemoInterview.report(for: AppFixtures.dossier(), language: .python)
        let json = String(decoding: (try? JSONEncoder().encode(report)) ?? Data(), as: UTF8.self)
        return ScriptedChatModel(
            script: .handler { _, _ in ScriptedChatModel.Response(json) },
            pacing: ScriptedChatModel.Pacing(firstTokenDelay: delay, perTokenDelay: .zero), providerName: "slow-report")
    }

    /// A demo app on its own data root that doesn't start the scripted interview by itself.
    /// It never reaches a server; with `questionsOnDisk` every catalog question opens as if
    /// downloaded before, without it none does (none ships with the app). `catalogDirectory` is read first, as `--catalog-dir`.
    static func app(root: URL, startsInterview: Bool = false, questionsOnDisk: Bool = true, catalogDirectory: URL? = nil,
                    runner: LocalCodeRunner = TestRunners.fake) -> AppModel {
        if questionsOnDisk { try? BuiltCatalog.link(into: root) }
        var options = LaunchOptions.parse(["/x/OpenGrind", "--demo", "--data-root=\(root.path)"] + (catalogDirectory.map { ["--catalog-dir=\($0.path)"] } ?? []))
        options.demoStartsInterview = startsInterview
        let app = TestApp.make(options: options, runner: runner)
        app.catalogSession = OfflineURLProtocol.session
        app.stopWatchingNetwork()
        return app
    }
}

extension BoardController {
    /// The board's real page no longer speaks to its controller: for a test that plays the page's part itself (a change, a picture).
    /// Otherwise the page, loaded sooner or later with the Mac's load, sends its own scene in between the test's, and which one the
    /// controller ends up with depends on timing (28 Nov). Calls to the page still go; a page that never said it was ready is read
    /// from what the test sent.
    func silencePageForTest() {
        start()
        webView?.configuration.userContentController.removeScriptMessageHandler(forName: "opengrind")
    }
}

/// Ears the test speaks for: whatever it sends is what the microphone "heard".
final class FakeEars: SpeechInput {
    let events: AsyncStream<SpeechInputEvent>
    private let continuation: AsyncStream<SpeechInputEvent>.Continuation

    init() {
        (events, continuation) = AsyncStream.makeStream(of: SpeechInputEvent.self)
    }

    func send(_ event: SpeechInputEvent) { continuation.yield(event) }

    func start() async throws {}
    func stop() async {}
    func commitTurn() async {}
    func setInterviewerSpeaking(_ speaking: Bool) async {}
    func setVocabulary(_ terms: [String]) async {}
}

/// A mouth that "plays" every line at once.
final class SilentMouth: SpeechOutput {
    let events: AsyncStream<PlaybackEvent>
    private let continuation: AsyncStream<PlaybackEvent>.Continuation

    init() {
        (events, continuation) = AsyncStream.makeStream(of: PlaybackEvent.self)
    }

    func prepare(phrases: [String]) async {}

    func speak(id: UUID, chunks: AsyncStream<String>) async {
        var text: [String] = []
        for await chunk in chunks { text.append(chunk) }
        continuation.yield(.started(id: id, at: 0))
        continuation.yield(.finished(id: id, heardText: text.joined(separator: " "), completed: true, at: 0))
    }

    func stop(id: UUID?) async {}
}
