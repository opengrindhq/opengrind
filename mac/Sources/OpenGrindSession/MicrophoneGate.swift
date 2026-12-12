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
/// - Muting with a turn open (mid-sentence, or paused with its transcript still to come) ends it
///   on the words said before the mute: the ears end the speech now (`SpeechInput.endSpeech`) and
///   that turn's pause, score, evidence and transcript still come through, so the engine decides
///   the end of the turn as at any pause, on the re-decoded words. Nothing new does.
/// - Unmuting discards whatever the ears accumulated while muted (`commitTurn`), so a cough or
///   an aside to someone in the room never leaks into the next transcript.
/// - Speech heard while muted is reported on `speechWhileMuted`, at most once a second, so the
///   room can say "You're muted".
///
/// Push-to-talk (`setPushToTalk`) uses the same gate: shut unless the talk key is held.
/// Pressing opens it like unmuting (what was heard before the press is discarded). Releasing
/// ends the held turn the way muting does. Mute wins over a held key.
///
/// The microphone itself stays open. Closing and reopening VPIO capture rebuilds the audio
/// graph (docs/mac/modules/audio.md § AudioIO), which restarts the player's timeline and would cut
/// off a line the interviewer is speaking. Commands from the engine (`commitTurn`,
/// `setInterviewerSpeaking`, `setVocabulary`) always pass through.
public final class MicrophoneGate: SpeechInput {
    public let events: AsyncStream<SpeechInputEvent>
    /// The engine-clock time of speech the gate dropped because it was muted, at most once a second.
    public let speechWhileMuted: AsyncStream<TimeInterval>
    private let inner: any SpeechInput
    private let gate: Gate
    private let forwarding: Task<Void, Never>

    /// - Parameter clock: the engine's clock, for the times on `speechWhileMuted`.
    public init(wrapping inner: any SpeechInput, clock: any InterviewClock) {
        self.inner = inner
        let (events, continuation) = AsyncStream.makeStream(of: SpeechInputEvent.self)
        self.events = events
        let (mutedSpeech, mutedContinuation) = AsyncStream.makeStream(of: TimeInterval.self, bufferingPolicy: .bufferingNewest(1))
        speechWhileMuted = mutedSpeech
        let gate = Gate(continuation: continuation, mutedSpeech: mutedContinuation)
        self.gate = gate
        let source = inner.events
        forwarding = Task {
            for await event in source { gate.forward(event, now: clock.now) }
            continuation.finish()
            mutedContinuation.finish()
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
        await act(gate.change { $0.muted = muted })
    }

    /// Turns push-to-talk on (the gate shuts until the key is held) or off.
    public func setPushToTalk(_ on: Bool) async {
        await act(gate.change { $0.pushToTalk = on; $0.held = false })
    }

    /// The talk key went down or up (push-to-talk).
    public func setTalkHeld(_ held: Bool) async {
        await act(gate.change { $0.held = held })
    }

    private func act(_ change: Gate.Change) async {
        switch change {
        case .opened: await inner.commitTurn()
        case .ending: await inner.endSpeech()
        case .shut, .none: break
        }
    }

    /// The mute state and the output continuation, behind one lock so that forwarded events
    /// and the level reset on a shut come out in a single order.
    private final class Gate: Sendable {
        enum Change {
            case none
            /// Opened (unmuted, or the talk key pressed): discard what was heard while shut.
            case opened
            /// Shut with no turn open.
            case shut
            /// Shut with a turn open (muted, or the talk key released): it ends now, on its own words.
            case ending
        }

        struct State {
            var muted = false
            var pushToTalk = false
            var held = false
            /// A turn was forwarded and its transcript hasn't been.
            var turnOpen = false
            /// Shut with a turn open: that turn's closing events still pass.
            var closing = false
            /// When speech dropped while muted was last reported.
            var mutedSpeechReportedAt: TimeInterval?
            var open: Bool { !muted && (!pushToTalk || held) }
        }

        private let state = Mutex(State())
        private let continuation: AsyncStream<SpeechInputEvent>.Continuation
        private let mutedSpeech: AsyncStream<TimeInterval>.Continuation

        init(continuation: AsyncStream<SpeechInputEvent>.Continuation, mutedSpeech: AsyncStream<TimeInterval>.Continuation) {
            self.continuation = continuation
            self.mutedSpeech = mutedSpeech
        }

        var isMuted: Bool { state.withLock { $0.muted } }

        func forward(_ event: SpeechInputEvent, now: TimeInterval) {
            state.withLock { s in
                guard MicrophoneGate.passes(event, open: s.open, closing: s.closing) else {
                    if s.muted, event.isNewSpeech(closing: s.closing), s.mutedSpeechReportedAt.map({ now - $0 >= 1 }) ?? true {
                        s.mutedSpeechReportedAt = now
                        mutedSpeech.yield(now)
                    }
                    return
                }
                switch event {
                case .speechStarted, .resumed, .partial: s.turnOpen = true
                case .transcript: s.turnOpen = false; s.closing = false
                default: break
                }
                continuation.yield(event)
            }
        }

        /// Applies `update` and says what the ears must do about it.
        func change(_ update: (inout State) -> Void) -> Change {
            state.withLock { s in
                let wasOpen = s.open
                update(&s)
                guard wasOpen != s.open else { return .none }
                if s.open {
                    s.closing = false
                    return .opened
                }
                // A turn in progress ends on the words said before this moment: the ears end the
                // speech themselves; its pause, score, evidence and transcript still come through.
                s.closing = s.turnOpen
                continuation.yield(.level(0))
                return s.closing ? .ending : .shut
            }
        }

        /// The engine ended the turn: anything of it still to come is no longer wanted.
        func turnCommitted() {
            state.withLock { s in
                s.turnOpen = false
                s.closing = false
            }
        }

        func finish() {
            continuation.finish()
            mutedSpeech.finish()
        }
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
    public func commitTurn() async {
        gate.turnCommitted()
        await inner.commitTurn()
    }
    public func endSpeech() async { await inner.endSpeech() }
    public func setInterviewerSpeaking(_ speaking: Bool) async { await inner.setInterviewerSpeaking(speaking) }
    public func setVocabulary(_ terms: [String]) async { await inner.setVocabulary(terms) }
    public var measuresRoom: Bool { inner.measuresRoom }
}

private extension SpeechInputEvent {
    /// The candidate speaking: what makes the room say "You're muted". A partial while a turn is
    /// closing is that turn's tail, not new speech.
    func isNewSpeech(closing: Bool) -> Bool {
        switch self {
        case .speechStarted, .resumed: true
        case .partial: !closing
        default: false
        }
    }
}
