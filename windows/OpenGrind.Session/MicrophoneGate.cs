using OpenGrind.Core;

namespace OpenGrind.Session;

/// A `ISpeechInput` with a mute switch, wrapped around the real ears.
///
/// Muting works like muting a video call: the interviewer stops hearing the candidate. The
/// engine has no notion of mute, so the gate does it at the event level:
///
/// - While muted, voice events (speech started, partials, pauses, scores, transcripts, levels)
///   are dropped. Problems still go through.
/// - Muting while the candidate is mid-sentence sends the engine a `Paused` at the moment of
///   the mute, so their turn ends the way a cut-off call would: what was said so far is the
///   turn. Without it the engine would keep a turn open (and the "listening" state) for as
///   long as the mute lasts.
/// - Unmuting discards whatever the ears accumulated while muted (`CommitTurn`), so a cough or
///   an aside to someone in the room never leaks into the next transcript.
///
/// Push-to-talk (`SetPushToTalk`) uses the same gate: shut unless the talk key is held.
/// Pressing opens it like unmuting (what was heard before the press is discarded). Releasing
/// asks the ears to end the speech now (`ISpeechInput.EndSpeech`) and lets that turn's pause,
/// score, evidence and transcript through, so the turn ends on its last words; anything new
/// stays out until the next press. Mute wins over a held key.
///
/// The microphone itself stays open. Closing and reopening VPIO capture rebuilds the audio
/// graph (docs/mac/modules/audio.md § AudioIO), which restarts the player's timeline and would cut
/// off a line the interviewer is speaking. Commands from the engine (`CommitTurn`,
/// `SetInterviewerSpeaking`, `SetVocabulary`) always pass through.
public sealed class MicrophoneGate : ISpeechInput, IDisposable
{
    private readonly AsyncStreamSource<SpeechInputEvent> source = AsyncStreamSource<SpeechInputEvent>.Unbounded();
    public IAsyncEnumerable<SpeechInputEvent> Events => source.Stream;
    private readonly ISpeechInput inner;
    private readonly IInterviewClock clock;
    private readonly GateState gate;
    private readonly CancellationTokenSource forwarding = new();

    /// - Parameter clock: the engine's clock, for the time of the synthetic pause on mute.
    public MicrophoneGate(ISpeechInput wrapping, IInterviewClock clock)
    {
        inner = wrapping;
        this.clock = clock;
        gate = new GateState(source);
        var events = wrapping.Events;
        var token = forwarding.Token;
        var state = gate;
        var output = source;
        _ = Task.Run(async () =>
        {
            try
            {
                await foreach (var @event in events.WithCancellation(token)) state.Forward(@event);
            }
            catch { }
            output.Finish();
        });
    }

    public void Dispose()
    {
        forwarding.Cancel();
        gate.Finish();
    }

    /// Whether events are being dropped because of mute.
    public bool IsMuted => gate.IsMuted;

    /// Mutes or unmutes. Muting mid-turn ends the turn at this moment (see the type's notes).
    public Task SetMuted(bool muted) => Act(gate.Change(clock.Now, s => s.Muted = muted));

    /// Turns push-to-talk on (the gate shuts until the key is held) or off.
    public Task SetPushToTalk(bool on) => Act(gate.Change(clock.Now, s => { s.PushToTalk = on; s.Held = false; }));

    /// The talk key went down or up (push-to-talk).
    public Task SetTalkHeld(bool held) => Act(gate.Change(clock.Now, s => s.Held = held));

    private async Task Act(GateChange change)
    {
        switch (change)
        {
            case GateChange.Opened: await inner.CommitTurn().ConfigureAwait(false); break;
            case GateChange.Released: await inner.EndSpeech().ConfigureAwait(false); break;
            case GateChange.Shut or GateChange.None: break;
        }
    }

    private enum GateChange
    {
        None,
        /// Opened (unmuted, or the talk key pressed): discard what was heard while shut.
        Opened,
        /// Shut by mute, or by push-to-talk being turned on.
        Shut,
        /// Shut by releasing the talk key: the turn in progress ends now.
        Released,
    }

    /// The mute state and the output, behind one lock so that forwarded events
    /// and the synthetic pause from `SetMuted` come out in a single order.
    private sealed class GateState(AsyncStreamSource<SpeechInputEvent> output)
    {
        public sealed class StateType
        {
            public bool Muted;
            public bool PushToTalk;
            public bool Held;
            /// The last voice event forwarded left a turn in progress (speech not yet paused).
            public bool Speaking;
            /// A turn was forwarded and its transcript hasn't been.
            public bool TurnOpen;
            /// After a release: the open turn's closing events still pass.
            public bool Closing;
            public bool Open => !Muted && (!PushToTalk || Held);
        }

        private readonly Lock gate = new();
        private readonly StateType state = new();

        public bool IsMuted
        {
            get { lock (gate) return state.Muted; }
        }

        public void Forward(SpeechInputEvent @event)
        {
            lock (gate)
            {
                if (!Passes(@event, state.Open, state.Closing)) return;
                switch (@event)
                {
                    case SpeechInputEvent.SpeechStarted or SpeechInputEvent.Resumed or SpeechInputEvent.Partial:
                        state.Speaking = true; state.TurnOpen = true; break;
                    case SpeechInputEvent.Paused:
                        state.Speaking = false; break;
                    case SpeechInputEvent.Transcript:
                        state.TurnOpen = false; state.Closing = false; break;
                }
                output.Yield(@event);
            }
        }

        /// Applies `update` and says what the ears must do about it.
        public GateChange Change(double now, Action<StateType> update)
        {
            lock (gate)
            {
                var wasOpen = state.Open;
                var wasHeld = state.Held && !state.Muted;
                update(state);
                if (wasOpen == state.Open) return GateChange.None;
                if (state.Open)
                {
                    state.Closing = false;
                    return GateChange.Opened;
                }
                if (wasHeld && state.PushToTalk && !state.Muted)
                {
                    // Released: the ears end the speech themselves; its pause, score and
                    // transcript still come through.
                    state.Closing = state.TurnOpen;
                    output.Yield(new SpeechInputEvent.Level(0));
                    return GateChange.Released;
                }
                state.Closing = false;
                if (state.Speaking)
                {
                    state.Speaking = false;
                    output.Yield(new SpeechInputEvent.Paused(now));
                }
                output.Yield(new SpeechInputEvent.Level(0));
                return GateChange.Shut;
            }
        }

        public void Finish() => output.Finish();
    }

    internal static bool Passes(SpeechInputEvent @event, bool open, bool closing = false)
    {
        if (open) return true;
        return @event switch
        {
            SpeechInputEvent.Problem or SpeechInputEvent.RoomMeasured => true,
            SpeechInputEvent.Paused or SpeechInputEvent.TurnScore or SpeechInputEvent.Evidence or SpeechInputEvent.Transcript => closing,
            _ => false,
        };
    }

    // MARK: - ISpeechInput

    public Task Start() => inner.Start();
    public Task Stop() => inner.Stop();
    public Task CommitTurn() => inner.CommitTurn();
    public Task EndSpeech() => inner.EndSpeech();
    public Task SetInterviewerSpeaking(bool speaking) => inner.SetInterviewerSpeaking(speaking);
    public Task SetVocabulary(List<string> terms) => inner.SetVocabulary(terms);
    public bool MeasuresRoom => inner.MeasuresRoom;
}
