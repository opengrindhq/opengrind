import Foundation
import OpenGrindAudio
import OpenGrindCore
import OpenGrindSession
import Testing
@testable import OpenGrindApp

/// Talk and read: voice in, text out, offered on the help start sheet alone.
@MainActor
@Suite("Help: talk and read")
struct HelpTalkReadTests {
    typealias Model = SessionReadinessTests.Model

    // MARK: - Readiness: the key or plan, the microphone and the ears; never the voice

    @Test func asksForTheEarsAndNotTheVoice() {
        let r = SessionReadiness(SessionReadinessTests.inputs(.help, .voiceInTextOut, downloaded: [], teacher: true))
        #expect(r.missingModels == [.vad, .batchASR, .streamingASR])
        #expect(!r.missingModels.contains(.pocketTTS))
        #expect(r.items.map(\.title) == ["Download the listening models"])
        #expect(r.items[0].reason.hasPrefix("These let the teacher hear you accurately, on this Mac."))

        // Whatever voice engine is chosen, there is no voice model to fetch.
        let kokoro = SessionReadiness(SessionReadinessTests.inputs(.help, .voiceInTextOut, engine: .kokoro, downloaded: [], teacher: true))
        #expect(kokoro.missingModels == [.vad, .batchASR, .streamingASR])
        // The ears alone are enough.
        let ears: Set<Model> = [.vad, .batchASR, .streamingASR]
        #expect(SessionReadiness(SessionReadinessTests.inputs(.help, .voiceInTextOut, engine: .kokoro, downloaded: ears, teacher: true)).isReady)
        // Talk and listen, for comparison, still wants its voice.
        #expect(SessionReadiness(SessionReadinessTests.inputs(.help, .voice, engine: .kokoro, downloaded: ears, teacher: true)).missingModels == [.kokoro])
    }

    @Test func asksForTheMicrophone() {
        let ears: Set<Model> = [.vad, .batchASR, .streamingASR]
        let denied = SessionReadiness(SessionReadinessTests.inputs(.help, .voiceInTextOut, downloaded: ears, microphone: .denied, teacher: true))
        #expect(denied.items.map(\.fix) == [.microphoneDenied])
        #expect(denied.items[0].reason.hasPrefix("Talking needs it."))
        let asked = SessionReadiness(SessionReadinessTests.inputs(.help, .voiceInTextOut, downloaded: ears, microphone: .notDetermined, teacher: true))
        #expect(asked.isReady, "Start asks")
        // Typing and listening needs no microphone, as before.
        #expect(SessionReadiness(SessionReadinessTests.inputs(.help, .textInVoiceOut, microphone: .denied, teacher: true)).isReady)
    }

    @Test func asksForTheKeyOrThePlanFirst() {
        let r = SessionReadiness(SessionReadinessTests.inputs(
            .help, .voiceInTextOut, chat: .missingKey(.anthropic), downloaded: [.vad], microphone: .denied, teacher: true))
        #expect(r.items.map(\.id) == ["chatKey", "voiceDownload", "microphone"])
    }

    // MARK: - Where it is offered

    /// The fixture app is a demo, which is text only. This one isn't, so the setup offers the modes a person has.
    static func app(root: URL) -> AppModel {
        try? BuiltCatalog.link(into: root)
        let options = LaunchOptions.parse(["/x/OpenGrind", "--data-root=\(root.path)"])
        let app = TestApp.make(options: options)
        app.catalogSession = OfflineURLProtocol.session
        app.stopWatchingNetwork()
        return app
    }

    @Test func theSheetOffersFourModesAndLearnsPickerThree() {
        #expect(IOMode.allCases == [.voice, .textInVoiceOut, .text, .voiceInTextOut])
        #expect(IOMode.offered == [.voice, .textInVoiceOut, .text])
        #expect(Format.mode(.voiceInTextOut) == "Voice in, text out")
    }

    @Test(.enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func theHelpSheetOffersItAndLearnAndInterviewDoNot() async throws {
        let temp = TemporaryDirectory()
        let app = Self.app(root: temp.url)
        try await eventually { app.repo != nil }
        let id = try #require(app.allEntries(limit: 1).first?.id)
        let entry = try #require(app.allEntries(limit: 1).first)
        let dossier = try await app.loadDossier(id: id)
        app.enterPractice(problem: dossier, language: .python, isRandom: false)
        let practice = try #require(app.practice)
        practice.codeSource = { nil }

        app.askForHelp(practice)
        let sheet = try #require(app.helpStart)
        #expect(sheet.offeredModes == IOMode.allCases)
        #expect(sheet.availableModes.contains(.voiceInTextOut))
        await app.closeHelpStart()

        for kind in [SessionKind.learn, .interview] {
            app.settings.interview.kind = kind
            let setup = SetupModel(app: app, entry: entry, isRandom: false)
            #expect(setup.offeredModes == IOMode.offered, "\(kind)")
            #expect(!setup.availableModes.contains(.voiceInTextOut), "\(kind)")
        }
    }

    // MARK: - Remembering

    @Test(.enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func theHelpSheetPrePicksItAndOtherSetupsFallBackToVoice() async throws {
        let temp = TemporaryDirectory()
        let app = Self.app(root: temp.url)
        try await eventually { app.repo != nil }
        let id = try #require(app.allEntries(limit: 1).first?.id)
        let entry = try #require(app.allEntries(limit: 1).first)
        let dossier = try await app.loadDossier(id: id)
        app.enterPractice(problem: dossier, language: .python, isRandom: false)
        let practice = try #require(app.practice)
        practice.codeSource = { nil }

        app.settings.interview.mode = .voiceInTextOut
        app.askForHelp(practice)
        #expect(app.helpStart?.mode == .voiceInTextOut, "the last choice, already picked")
        await app.closeHelpStart()

        for kind in [SessionKind.learn, .interview] {
            app.settings.interview.kind = kind
            let setup = SetupModel(app: app, entry: entry, isRandom: false)
            #expect(setup.mode == .voice, "\(kind) doesn't offer it, so it opens with the nearest: the person talks")
        }
        // The other three are remembered as they were.
        for mode in IOMode.offered {
            app.settings.interview.mode = mode
            #expect(SetupModel(app: app, entry: entry, isRandom: false).mode == mode)
        }
    }

    // MARK: - Reading the replies

    /// The caption is how a read reply arrives: it stays until the person answers, where a heard one fades after a few seconds.
    @Test func aReadReplyStaysUpUntilTheyAnswer() {
        let reply = TranscriptEntry(speaker: .interviewer, text: "Where would you start?", start: 10, end: 12)
        #expect(Captions.current(transcript: [reply], interviewer: .listening, elapsed: 12 + Captions.linger + 30) == nil)
        #expect(Captions.current(transcript: [reply], interviewer: .listening, elapsed: 12 + Captions.linger + 30, lingers: false) == reply)
        let answer = TranscriptEntry(speaker: .candidate, text: "With a set.", start: 40, end: 42)
        #expect(Captions.current(transcript: [reply, answer], interviewer: .thinking, elapsed: 43, lingers: false) == nil)
    }
}
