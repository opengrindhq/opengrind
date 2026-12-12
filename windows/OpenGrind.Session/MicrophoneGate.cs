using OpenGrind.Core;

namespace OpenGrind.Session;

/// A `ISpeechInput` with a mute switch, wrapped around the real ears.
///
/// Muting works like muting a video call: the interviewer stops hearing the candidate. The
/// engine has no notion of mute, so the gate does it at the event level:
///
/// - While muted, voice events (speech started, partials, pauses, scores, transcripts, levels)
///   are dropped. Problems still go through.
/// - Muting with a turn open (mid-sentence, or paused with its transcript still to come) ends it
///   on the words said before the mute: the ears end the speech now (`ISpeechInput.EndSpeech`) and
///   that turn's pause, score, evidence and transcript still come through, so the engine decides
///   the end of the turn as at any pause, on the re-decoded words. Nothing new does.
/// - Unmuting discards whatever the ears accumulated while muted (`CommitTurn`), so a cough or
///   an aside to someone in the room never leaks into the next transcript.
/// - Speech heard while muted is reported on `SpeechWhileMuted`, at most once a second, so the
///   room can say "You're muted".
///
/// Push-to-talk (`SetPushToTalk`) uses the same gate: shut unless the talk key is held.
/// Pressing opens it like unmuting (what was heard before the press is discarded). Releasing
/// ends the held turn the way muting does. Mute wins over a held key.
///
/// The microphone itself stays open. Closing and reopening VPIO capture rebuilds the audio
/// graph (docs/mac/modules/audio.md § AudioIO), which restarts the player's timeline and would cut
/// off a line the interviewer is speaking. Commands from the engine (`CommitTurn`,
/// `SetInterviewerSpeaking`, `SetVocabulary`) always pass through.
public sealed class MicrophoneGate : ISpeechInput, IDisposable
{
    private readonly AsyncStreamSource<SpeechInputEvent> source = AsyncStreamSource<SpeechInputEvent>.Unbounded();
    public IAsyncEnumerable<SpeechInputEvent> Events => source.Stream;
    private readonly AsyncStreamSource<double> mutedSpeech = AsyncStreamSource<double>.Newest(1);
    /// The engine-clock time of speech the gate dropped because it was muted, at most once a second.
    public IAsyncEnumerable<double> SpeechWhileMuted => mutedSpeech.Stream;
    private readonly ISpeechInput inner;
    private readonly GateState gate;
    private readonly CancellationTokenSource forwarding = new();

    /// - Parameter clock: the engine's clock, for the times on `SpeechWhileMuted`.
    public MicrophoneGate(ISpeechInput wrapping, IInterviewClock clock)
    {
        inner = wrapping;
        gate = new GateState(source, mutedSpeech);
        var events = wrapping.Events;
        var token = forwarding.Token;
        var state = gate;
        var output = source;
        var muted = mutedSpeech;
        _ = Task.Run(async () =>
        {
            try
            {
                await foreach (var @event in events.WithCancellation(token)) state.Forward(@event, clock.Now);
            }
            catch { }
            output.Finish();
            muted.Finish();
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
    public Task SetMuted(bool muted) => Act(gate.Change(s => s.Muted = muted));

    /// Turns push-to-talk on (the gate shuts until the key is held) or off.
    public Task SetPushToTalk(bool on) => Act(gate.Change(s => { s.PushToTalk = on; s.Held = false; }));

    /// The talk key went down or up (push-to-talk).
    public Task SetTalkHeld(bool held) => Act(gate.Change(s => s.Held = held));

    private async Task Act(GateChange change)
    {
        switch (change)
        {
            case GateChange.Opened: await inner.CommitTurn().ConfigureAwait(false); break;
            case GateChange.Ending: await inner.EndSpeech().ConfigureAwait(false); break;
            case GateChange.Shut or GateChange.None: break;
        }
    }

    private enum GateChange
    {
        None,
        /// Opened (unmuted, or the talk key pressed): discard what was heard while shut.
        Opened,
        /// Shut with no turn open.
        Shut,
        /// Shut with a turn open (muted, or the talk key released): it ends now, on its own words.
        Ending,
    }

    /// The mute state and the output, behind one lock so that forwarded events
    /// and the level reset on a shut come out in a single order.
    private sealed class GateState(AsyncStreamSource<SpeechInputEvent> output, AsyncStreamSource<double> mutedSpeech)
    {
        public sealed class StateType
        {
            public bool Muted;
            public bool PushToTalk;
            public bool Held;
            /// A turn was forwarded and its transcript hasn't been.
            public bool TurnOpen;
            /// Shut with a turn open: that turn's closing events still pass.
            public bool Closing;
            /// When speech dropped while muted was last reported.
            public double? MutedSpeechReportedAt;
            public bool Open => !Muted && (!PushToTalk || Held);
        }

        private readonly Lock gate = new();
        private readonly StateType state = new();

        public bool IsMuted
        {
            get { lock (gate) return state.Muted; }
        }

        public void Forward(SpeechInputEvent @event, double now)
        {
            lock (gate)
            {
                if (!Passes(@event, state.Open, state.Closing))
                {
                    if (state.Muted && IsNewSpeech(@event, state.Closing)
                        && (state.MutedSpeechReportedAt is not { } reported || now - reported >= 1))
                    {
                        state.MutedSpeechReportedAt = now;
                        mutedSpeech.Yield(now);
                    }
                    return;
                }
                switch (@event)
                {
                    case SpeechInputEvent.SpeechStarted or SpeechInputEvent.Resumed or SpeechInputEvent.Partial:
                        state.TurnOpen = true; break;
                    case SpeechInputEvent.Transcript:
                        state.TurnOpen = false; state.Closing = false; break;
                }
                output.Yield(@event);
            }
        }

        /// Applies `update` and says what the ears must do about it.
        public GateChange Change(Action<StateType> update)
        {
            lock (gate)
            {
                var wasOpen = state.Open;
                update(state);
                if (wasOpen == state.Open) return GateChange.None;
                if (state.Open)
                {
                    state.Closing = false;
                    return GateChange.Opened;
                }
                // A turn in progress ends on the words said before this moment: the ears end the
                // speech themselves; its pause, score, evidence and transcript still come through.
                state.Closing = state.TurnOpen;
                output.Yield(new SpeechInputEvent.Level(0));
                return state.Closing ? GateChange.Ending : GateChange.Shut;
            }
        }

        /// The engine ended the turn: anything of it still to come is no longer wanted.
        public void TurnCommitted()
        {
            lock (gate)
            {
                state.TurnOpen = false;
                state.Closing = false;
            }
        }

        public void Finish()
        {
            output.Finish();
            mutedSpeech.Finish();
        }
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

    /// The candidate speaking: what makes the room say "You're muted". A partial while a turn is
    /// closing is that turn's tail, not new speech.
    private static bool IsNewSpeech(SpeechInputEvent @event, bool closing) => @event switch
    {
        SpeechInputEvent.SpeechStarted or SpeechInputEvent.Resumed => true,
        SpeechInputEvent.Partial => !closing,
        _ => false,
    };

    // MARK: - ISpeechInput

    public Task Start() => inner.Start();
    public Task Stop() => inner.Stop();
    public Task CommitTurn()
    {
        gate.TurnCommitted();
        return inner.CommitTurn();
    }
    public Task EndSpeech() => inner.EndSpeech();
    public Task SetInterviewerSpeaking(bool speaking) => inner.SetInterviewerSpeaking(speaking);
    public Task SetVocabulary(List<string> terms) => inner.SetVocabulary(terms);
    public bool MeasuresRoom => inner.MeasuresRoom;
}
