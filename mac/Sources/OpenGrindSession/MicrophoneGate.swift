import Foundation
import OpenGrindCore
import Synchronization

/// A `SpeechInput` with a mute switch, wrapped around the real ears.
///
/// Muting works like muting a video call: the interviewer stops hearing the candidate. The
/// engine has no notion of mute, so the gate does it at the event level:
///
/// - While muted, voice events (speech started, partials, pauses, scores, transcripts, levels)
///   are dropped. Problems still go through.
/// - Muting while the candidate is mid-sentence sends the engine a `paused` at the moment of
///   the mute, so their turn ends the way a cut-off call would: what was said so far is the
///   turn. Without it the engine would keep a turn open (and the "listening" state) for as
///   long as the mute lasts.
/// - Unmuting discards whatever the ears accumulated while muted (`commitTurn`), so a cough or
///   an aside to someone in the room never leaks into the next transcript.
///
/// Push-to-talk (`setPushToTalk`) uses the same gate: shut unless the talk key is held.
/// Pressing opens it like unmuting (what was heard before the press is discarded). Releasing
/// asks the ears to end the speech now (`SpeechInput.endSpeech`) and lets that turn's pause,
/// score, evidence and transcript through, so the turn ends on its last words; anything new
/// stays out until the next press. Mute wins over a held key.
///
/// The microphone itself stays open. Closing and reopening VPIO capture rebuilds the audio
/// graph (docs/mac/modules/audio.md § AudioIO), which restarts the player's timeline and would cut
/// off a line the interviewer is speaking. Commands from the engine (`commitTurn`,
/// `setInterviewerSpeaking`, `setVocabulary`) always pass through.
public final class MicrophoneGate: SpeechInput {
    public let events: AsyncStream<SpeechInputEvent>
    private let inner: any SpeechInput
    private let clock: any InterviewClock
    private let gate: Gate
    private let forwarding: Task<Void, Never>

    /// - Parameter clock: the engine's clock, for the time of the synthetic pause on mute.
    public init(wrapping inner: any SpeechInput, clock: any InterviewClock) {
        self.inner = inner
        self.clock = clock
        let (events, continuation) = AsyncStream.makeStream(of: SpeechInputEvent.self)
        self.events = events
        let gate = Gate(continuation: continuation)
        self.gate = gate
        let source = inner.events
        forwarding = Task {
            for await event in source { gate.forward(event) }
            continuation.finish()
        }
    }

    deinit {
        forwarding.cancel()
        gate.finish()
    }

    /// Whether events are being dropped because of mute.
    public var isMuted: Bool { gate.isMuted }

    /// Mutes or unmutes. Muting mid-turn ends the turn at this moment (see the type's notes).
    public func setMuted(_ muted: Bool) async {
        await act(gate.change(now: clock.now) { $0.muted = muted })
    }

    /// Turns push-to-talk on (the gate shuts until the key is held) or off.
    public func setPushToTalk(_ on: Bool) async {
        await act(gate.change(now: clock.now) { $0.pushToTalk = on; $0.held = false })
    }

    /// The talk key went down or up (push-to-talk).
    public func setTalkHeld(_ held: Bool) async {
        await act(gate.change(now: clock.now) { $0.held = held })
    }

    private func act(_ change: Gate.Change) async {
        switch change {
        case .opened: await inner.commitTurn()
        case .released: await inner.endSpeech()
        case .shut, .none: break
        }
    }

    /// The mute state and the output continuation, behind one lock so that forwarded events
    /// and the synthetic pause from `setMuted` come out in a single order.
    private final class Gate: Sendable {
        enum Change {
            case none
            /// Opened (unmuted, or the talk key pressed): discard what was heard while shut.
            case opened
            /// Shut by mute, or by push-to-talk being turned on.
            case shut
            /// Shut by releasing the talk key: the turn in progress ends now.
            case released
        }

        struct State {
            var muted = false
            var pushToTalk = false
            var held = false
            /// The last voice event forwarded left a turn in progress (speech not yet paused).
            var speaking = false
            /// A turn was forwarded and its transcript hasn't been.
            var turnOpen = false
            /// After a release: the open turn's closing events still pass.
            var closing = false
            var open: Bool { !muted && (!pushToTalk || held) }
        }

        private let state = Mutex(State())
        private let continuation: AsyncStream<SpeechInputEvent>.Continuation

        init(continuation: AsyncStream<SpeechInputEvent>.Continuation) {
            self.continuation = continuation
        }

        var isMuted: Bool { state.withLock { $0.muted } }

        func forward(_ event: SpeechInputEvent) {
            state.withLock { s in
                guard MicrophoneGate.passes(event, open: s.open, closing: s.closing) else { return }
                switch event {
                case .speechStarted, .resumed, .partial: s.speaking = true; s.turnOpen = true
                case .paused: s.speaking = false
                case .transcript: s.turnOpen = false; s.closing = false
                default: break
                }
                continuation.yield(event)
            }
        }

        /// Applies `update` and says what the ears must do about it.
        func change(now: TimeInterval, _ update: (inout State) -> Void) -> Change {
            state.withLock { s in
                let wasOpen = s.open
                let wasHeld = s.held && !s.muted
                update(&s)
                guard wasOpen != s.open else { return .none }
                if s.open {
                    s.closing = false
                    return .opened
                }
                if wasHeld && s.pushToTalk && !s.muted {
                    // Released: the ears end the speech themselves; its pause, score and
                    // transcript still come through.
                    s.closing = s.turnOpen
                    continuation.yield(.level(0))
                    return .released
                }
                s.closing = false
                if s.speaking {
                    s.speaking = false
                    continuation.yield(.paused(at: now))
                }
                continuation.yield(.level(0))
                return .shut
            }
        }

        func finish() { continuation.finish() }
    }

    static func passes(_ event: SpeechInputEvent, open: Bool, closing: Bool = false) -> Bool {
        if open { return true }
        switch event {
        case .problem, .roomMeasured: return true
        case .paused, .turnScore, .evidence, .transcript: return closing
        default: return false
        }
    }

    // MARK: - SpeechInput

    public func start() async throws { try await inner.start() }
    public func stop() async { await inner.stop() }
    public func commitTurn() async { await inner.commitTurn() }
    public func endSpeech() async { await inner.endSpeech() }
    public func setInterviewerSpeaking(_ speaking: Bool) async { await inner.setInterviewerSpeaking(speaking) }
    public func setVocabulary(_ terms: [String]) async { await inner.setVocabulary(terms) }
    public var measuresRoom: Bool { inner.measuresRoom }
}
