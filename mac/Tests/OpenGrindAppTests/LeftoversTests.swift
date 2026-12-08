import Foundation
import OpenGrindCore
import OpenGrindLLM
import OpenGrindSession
import Testing
@testable import OpenGrindApp

/// The session- and app-side leftovers of the redesign, each pinned by what was wrong.
@Suite("Session and app leftovers", .serialized)
@MainActor
struct LeftoversTests {
    /// final-code-when-engine-ends (the app's half): the room hands the session a way to read
    /// the editor, so time-up saves the code on screen, not the last debounced change.
    @Test(.timeLimit(.minutes(10)))
    func timeUpSavesTheCodeOnScreen() async throws {
        let temp = TemporaryDirectory()
        let clock = ManualClock()
        let (room, session) = try await RoomFixtures.startedRoom(store: SessionStore(root: temp.url), minutes: 1, clock: clock)
        defer { room.close() }
        let heard = "def has_pair_with_gap(nums, k):\n    return 1\n"
        let onScreen = "def has_pair_with_gap(nums, k):\n    return 2\n"
        room.handleEditorEvent(.change(heard))
        room.codeSource = { onScreen }
        try await eventually { await session.latestSnapshot?.phase != .notStarted }

        // Time passes on the room's clock until the engine ends the interview.
        try await eventually("the interview ended") {
            if room.result != nil { return true }
            clock.advance(by: 5)
            return false
        }
        #expect(room.result?.outcome.endReason == .timeUp)
        #expect(room.result?.finalCode == onScreen)
    }

    /// mic-meter-stand-in: the dock's meter moved on a made-up rhythm whenever the candidate
    /// spoke. It now shows the engine's microphone level, and nothing when muted.
    @Test(.timeLimit(.minutes(10)))
    func theDockMeterShowsTheMicrophoneLevel() async throws {
        let ears = FakeEars()
        let (room, _) = try await RoomFixtures.startedRoom(ears: ears)
        defer { room.close() }
        #expect(room.usesMicrophone)
        #expect(room.microphoneLevel == 0)
        ears.send(.level(0.6))
        try await eventually { abs(room.microphoneLevel - 0.6) < 0.001 }
        ears.send(.level(0.2))
        try await eventually { abs(room.microphoneLevel - 0.2) < 0.001 }

        room.toggleMute()
        try await eventually { room.state.isMicrophoneMuted }
        #expect(room.microphoneLevel == 0)
        ears.send(.level(0.9))
        try await Task.sleep(for: .milliseconds(150))  // quiet: a muted microphone shows nothing
        #expect(room.microphoneLevel == 0, "a muted microphone shows nothing")
    }

    @Test(.timeLimit(.minutes(10)))
    func aTextRoomHasNoMeterLevel() async throws {
        let (room, _) = try await RoomFixtures.startedRoom()
        defer { room.close() }
        #expect(!room.usesMicrophone)
        #expect(room.microphoneLevel == 0)
    }

    // MARK: - The talker's caption

    /// talker-caption-wrong-for-opus: every model was "with thinking off for speed".
    @Test func theTalkerCaptionSaysHowTheChosenModelRuns() {
        var settings = OpenGrindSettings()
        #expect(TalkerCaption.text(for: settings) == "Says every interviewer line, with thinking off for speed.")

        settings.models.talker = RoleModel(model: "claude-haiku-5-5", effort: .xhigh)
        #expect(TalkerCaption.text(for: settings) == "Says every interviewer line, with thinking off for speed. "
            + "Haiku 5.5 doesn't allow extra high effort with thinking off, so it runs at high.")

        settings.models.talker = RoleModel(model: "claude-opus-5-5", effort: .high)
        let opus = TalkerCaption.text(for: settings)
        #expect(!opus.contains("thinking off for speed"))
        #expect(opus == "Says every interviewer line. Opus 5.5 can't turn thinking off, so it thinks before each line at "
            + "high effort: slower replies than a model with thinking off.")
        settings.models.talker.effort = .max
        #expect(TalkerCaption.text(for: settings).contains("at max effort"))

        settings.models.talker = RoleModel(model: "claude-sonnet-5-5", effort: .low)
        #expect(TalkerCaption.text(for: settings) == "Says every interviewer line, with thinking at the lowest Sonnet 5.5 "
            + "allows (it can't be turned off completely, which risks slower replies).")

        settings.models.talker = RoleModel(model: "claude-haiku-5-5-20270101", effort: .max)
        #expect(TalkerCaption.text(for: settings) == "Says every interviewer line, with thinking off for speed.",
                "an unknown id is passed through for the API to judge")

        settings.models.talker = RoleModel(provider: .custom, model: "mlx-community/Qwen3-4B-Instruct-2507-4bit", effort: .low)
        #expect(TalkerCaption.text(for: settings) == "Says every interviewer line, from Custom server "
            + "(mlx-community/Qwen3-4B-Instruct-2507-4bit). The effort and thinking settings aren't sent to it.")
        settings.models.talker = RoleModel(model: "claude-haiku-5-5", effort: .low)
        settings.models.report = RoleModel(provider: .ollama, model: "qwen3", effort: .high)
        #expect(TalkerCaption.text(for: settings).hasPrefix("Says every interviewer line, with thinking off"))

        settings.models.talker = RoleModel(provider: .openai, model: "gpt-6.1-terra", effort: .low)
        #expect(TalkerCaption.text(for: settings) == "Says every interviewer line, with reasoning off for speed.")
        settings.models.talker = RoleModel(provider: .gemini, model: "gemini-3.5-flash-lite", effort: .low)
        #expect(TalkerCaption.text(for: settings) == "Says every interviewer line. Gemini 3.5 Flash-Lite can't turn thinking "
            + "off, so it thinks before each line at minimal: slower replies than a model with thinking off.")
        settings.models.talker = RoleModel(provider: .groq, model: "llama-3.3-70b-versatile", effort: .low)
        #expect(TalkerCaption.text(for: settings) == "Says every interviewer line; Llama 3.3 70B has no reasoning setting.")
    }
}
