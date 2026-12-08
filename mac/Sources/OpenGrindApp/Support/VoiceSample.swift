import Foundation
import Observation
import OpenGrindAudio
import OpenGrindCore
import OpenGrindSession

/// "Play sample": the interviewer's opening line in a chosen engine and voice, through an
/// interview's own mouth (`LocalSpeechOutput`) on a playback-only audio engine. Output only:
/// nothing here opens the microphone. One player for the app (`AppModel.voiceSample`), so a
/// sample started on the setup screen and one in Settings never talk over each other.
///
/// idle → loading (the voice loads and warms: seconds the first time, then cached for
/// interviews too) → playing (from the first audible sample) → idle when the line ends.
/// Pressing again while loading or playing stops it; so does a newer sample.
@MainActor @Observable
final class VoiceSamplePlayer {
    enum Phase: Equatable { case idle, loading, playing }

    /// Where voices and playback come from: the speech stack, a silent stand-in in the demo,
    /// fakes in tests.
    struct Backend: Sendable {
        /// A prepared engine for the settings, or the system voice and why.
        var voice: @Sendable (VoiceSettings) async -> VoiceChoice
        /// Somewhere to play one sample.
        var makeOutput: @Sendable (any TTSEngine) async throws -> VoiceSampleOutput
        /// Said beside every sample (the demo's "no sound").
        var notice: String?
    }

    private(set) var phase = Phase.idle
    /// The voice being loaded or played, so a button shows the state only for its own voice.
    private(set) var current: VoiceSettings?
    /// The voice of the latest sample, kept after it ends: `note` is about it.
    private(set) var last: VoiceSettings?
    /// What the listener should know about the latest sample: the system voice stood in, or it
    /// couldn't play. Cleared by the next one.
    private(set) var note: String?
    let notice: String?

    @ObservationIgnored private let backend: Backend
    @ObservationIgnored private var task: Task<Void, Never>?
    @ObservationIgnored private var output: VoiceSampleOutput?
    /// Bumped by every play and stop; work from an older one finds it changed and backs off.
    @ObservationIgnored private var generation = 0

    init(backend: Backend) {
        self.backend = backend
        notice = backend.notice
    }

    /// The engine's own intro (`StockLines.introFallback`, what the interviewer says when the
    /// talker can't write one) with the interviewer's name, a sentence at a time as the talker
    /// would stream it.
    nonisolated static func sentences(interviewer: String) -> [String] {
        let name = interviewer.trimmingCharacters(in: .whitespacesAndNewlines)
        return [
            name.isEmpty ? "Hi, thanks for joining." : "Hi, I'm \(name), thanks for joining.",
            "The problem is on your screen.",
            "Take a minute to read it, and ask me anything before you start.",
        ]
    }

    /// Whether `voice` is the one loading or playing.
    func isBusy(with voice: VoiceSettings) -> Bool { phase != .idle && current == voice }

    /// What a button for `voice` shows: its own state, idle while another voice plays.
    func phase(for voice: VoiceSettings) -> Phase { current == voice ? phase : .idle }

    /// The note about `voice`'s latest sample, if there is one.
    func note(for voice: VoiceSettings) -> String? { last == voice ? note : nil }

    /// Plays `voice`, or stops it if it is the one loading or playing.
    func toggle(_ voice: VoiceSettings, interviewer: String) {
        if isBusy(with: voice) { stop() } else { play(voice, interviewer: interviewer) }
    }

    func play(_ voice: VoiceSettings, interviewer: String) {
        stop()
        let generation = self.generation
        phase = .loading
        current = voice
        last = voice
        note = nil
        let sentences = Self.sentences(interviewer: interviewer)
        task = Task { await self.run(voice, sentences: sentences, generation: generation) }
    }

    /// Stops whatever is loading or playing, with the mouth's short fade.
    func stop() {
        generation += 1
        task?.cancel()
        task = nil
        if let output {
            Task.detached {
                await output.output.stop(id: nil)
                output.close()
            }
        }
        output = nil
        phase = .idle
        current = nil
    }

    private func isCurrent(_ generation: Int) -> Bool { generation == self.generation && !Task.isCancelled }

    private func run(_ voice: VoiceSettings, sentences: [String], generation: Int) async {
        let choice = await backend.voice(voice)
        guard isCurrent(generation) else { return }
        if choice.isFallback { note = Self.fallbackNote(choice, requested: voice.engine) }
        let output: VoiceSampleOutput
        do {
            output = try await backend.makeOutput(choice.engine)
        } catch {
            guard isCurrent(generation) else { return }
            Log.error("Voice sample: no audio output: \(error.localizedDescription)")
            note = "The sample couldn't play: \(error.localizedDescription)"
            finish(generation)
            return
        }
        guard isCurrent(generation) else {
            output.close()
            return
        }
        self.output = output
        let id = UUID()
        let events = output.output.events
        let (chunks, continuation) = AsyncStream.makeStream(of: String.self)
        for sentence in sentences { continuation.yield(sentence) }
        continuation.finish()
        await output.output.speak(id: id, chunks: chunks)
        for await event in events {
            guard isCurrent(generation) else { return }
            switch event {
            case .started(let line, _) where line == id:
                phase = .playing
            case .finished(let line, let heard, _, _) where line == id:
                if heard.isEmpty, note == nil { note = "The sample made no sound." }
                finish(generation)
                return
            default:
                break
            }
        }
    }

    /// The line ended by itself: let the audio engine go.
    private func finish(_ generation: Int) {
        guard generation == self.generation else { return }
        output?.close()
        output = nil
        task = nil
        phase = .idle
        current = nil
    }

    /// The demo's player: it loads for a moment and "plays" without a sound, so the tour can
    /// show every state and the demo stays silent.
    static func silent() -> VoiceSamplePlayer {
        VoiceSamplePlayer(backend: Backend(
            voice: { settings in
                try? await Task.sleep(for: .milliseconds(800))
                return VoiceChoice(engine: SilentTTS(), requested: settings.engine)
            },
            makeOutput: { engine in VoiceSampleOutput(output: SilentSpeechOutput(engine: engine)) },
            notice: "The demo makes no sound."))
    }

    /// Why the sample isn't in the chosen voice: the same fallback an interview would make.
    nonisolated static func fallbackNote(_ choice: VoiceChoice, requested: VoiceEngine) -> String {
        if choice.missingModel != nil {
            return "\(requested.displayName) isn't downloaded yet, so this is the built-in system voice, which sounds flat and robotic, as an interview would be."
        }
        return choice.fallbackReason ?? "\(requested.displayName) couldn't be used; this is the built-in system voice, which sounds flat and robotic."
    }
}
