import Foundation
import OpenGrindCore
import OpenGrindLLM
import OpenGrindSession
import Testing
@testable import OpenGrindApp

/// The room's side of a failing model, with the demo's failing stand-ins: the analysis banner,
/// the paused interview, Switch model resuming it with the transcript kept, End saving it, and
/// the report's failure card data.
@MainActor @Suite("Room failures", .serialized)
struct RoomFailureTests {
    static func room(store: SessionStore) async throws -> (InterviewModel, InterviewSession) {
        let dossier = AppFixtures.dossier()
        let setup = InterviewSetup(problem: dossier, language: .python, durationMinutes: 45, mode: .text)
        let session = InterviewSession(
            setup: setup, settings: OpenGrindSettings(),
            services: SessionServices(
                models: .provided(DemoFailures.failing(DemoInterview.models(for: dossier, language: .python))),
                store: store, baseEngineSettings: DemoInterview.engineSettings,
                modelSwitch: DemoFailures.modelSwitch(for: dossier, language: .python)))
        await session.prepare()
        try await session.start()
        let room = InterviewModel(session: session, initialState: await session.state, settings: OpenGrindSettings(),
                                  isDemo: true, store: store)
        room.codeReadTimeout = hangLimit
        return (room, session)
    }

    @Test func aKeySavedFromThePausedRoomIsPutToWork() async throws {
        let temp = TemporaryDirectory()
        let store = SessionStore(root: temp.url)
        let (room, _) = try await Self.room(store: store)
        defer { room.close() }
        try await eventually { room.snapshot.problemRevealed }
        room.draft = "Can the input be empty?"
        room.send()
        try await eventually { room.thinkerFailure != nil }
        room.draft = "I'd keep a running best."
        room.send()
        try await eventually { room.talkerFailure != nil }

        let model = room.failures.models.talker
        room.reloadKey(provider: .gemini)
        try await Task.sleep(for: .milliseconds(200))  // quiet: another provider's key changes nothing here
        #expect(room.talkerFailure != nil, "another provider's key changes nothing here")

        room.reloadKey(provider: model.provider)
        try await eventually { room.talkerFailure == nil && room.thinkerFailure == nil }
        #expect(room.failures.models.talker == model, "the same model, with a new client")
        #expect(!room.snapshot.isPaused)
    }

    @Test func aFailingTalkerPausesTheRoomAndASwitchResumesIt() async throws {
        let temp = TemporaryDirectory()
        let store = SessionStore(root: temp.url)
        let (room, _) = try await Self.room(store: store)
        defer { room.close() }
        try await eventually { room.snapshot.problemRevealed }
        room.draft = "Can the input be empty?"
        room.send()
        try await eventually { room.thinkerFailure != nil }
        #expect(room.thinkerFailure?.kind == .temporary)
        #expect(room.talkerFailure == nil, "the interview goes on without the analysis")
        room.hideThinkerFailure()
        #expect(room.thinkerFailure == nil)

        room.draft = "I'd keep a running best."
        room.send()
        try await eventually { room.talkerFailure != nil }
        #expect(room.talkerFailure?.kind == .outOfCredit)
        #expect(room.snapshot.isPaused)
        let words = ModelFailureText(try #require(room.talkerFailure))
        #expect(words.advice.contains("Claude Console"))

        let linesBefore = room.snapshot.transcript.count
        room.switchModel(.talker, to: RoleModel(provider: .anthropic, model: "claude-sonnet-5-5", effort: .low))
        try await eventually { room.talkerFailure == nil && room.snapshot.transcript.count > linesBefore }
        #expect(room.failures.models.talker.model == "claude-sonnet-5-5")
        #expect(!room.snapshot.isPaused)
        #expect(room.snapshot.transcript.map(\.text).contains("I'd keep a running best."))

        room.end()
        try await eventually { room.result != nil }
        #expect(room.reportFailure?.kind == .modelUnavailable)
    }
}
