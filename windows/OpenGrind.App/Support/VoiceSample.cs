using OpenGrind.Core;
using OpenGrind.Session;

namespace OpenGrind.App;

/// "Play sample": the interviewer's opening line in a chosen engine and voice, through an interview's own mouth (`LocalSpeechOutput`) on a
/// playback-only audio engine. Output only: nothing here opens the microphone. One player for the app (`AppModel.VoiceSample`), so a sample
/// started on the setup screen and one in Settings never talk over each other.
///
/// idle → loading (the voice loads and warms: seconds the first time, then cached for interviews too) → playing (from the first audible
/// sample) → idle when the line ends. Pressing again while loading or playing stops it; so does a newer sample.
public sealed class VoiceSamplePlayer : Observable
{
    public enum PhaseType { Idle, Loading, Playing }

    /// Where voices and playback come from: the speech stack, a silent stand-in in the demo, fakes in tests.
    public sealed record Backend
    {
        /// A prepared engine for the settings, or the system voice and why.
        public Func<VoiceSettings, Task<VoiceChoice>> Voice { get; set; }
        /// Somewhere to play one sample.
        public Func<ITTSEngine, Task<VoiceSampleOutput>> MakeOutput { get; set; }
        /// Said beside every sample (the demo's "no sound").
        public string? Notice { get; set; }

        public Backend(Func<VoiceSettings, Task<VoiceChoice>> voice, Func<ITTSEngine, Task<VoiceSampleOutput>> makeOutput, string? notice = null)
        {
            Voice = voice;
            MakeOutput = makeOutput;
            Notice = notice;
        }
    }

    private PhaseType phase = PhaseType.Idle;
    public PhaseType Phase { get => phase; private set => Set(ref phase, value); }
    private VoiceSettings? current;
    /// The voice being loaded or played, so a button shows the state only for its own voice.
    public VoiceSettings? Current { get => current; private set => Set(ref current, value); }
    private VoiceSettings? last;
    /// The voice of the latest sample, kept after it ends: `Note` is about it.
    public VoiceSettings? Last { get => last; private set => Set(ref last, value); }
    private string? note;
    /// What the listener should know about the latest sample: the system voice stood in, or it couldn't play. Cleared by the next one.
    public string? Note { get => note; private set => Set(ref note, value); }
    public string? Notice { get; }

    private readonly Backend backend;
    private CancellationTokenSource? task;
    private VoiceSampleOutput? output;
    /// Bumped by every play and stop; work from an older one finds it changed and backs off.
    private int generation;

    public VoiceSamplePlayer(Backend backend)
    {
        this.backend = backend;
        Notice = backend.Notice;
    }

    /// The engine's own intro (`StockLines.IntroFallback`, what the interviewer says when the talker can't write one) with the interviewer's
    /// name, a sentence at a time as the talker would stream it.
    public static List<string> Sentences(string interviewer)
    {
        var name = interviewer.Trim();
        return
        [
            name.Length == 0 ? "Hi, thanks for joining." : $"Hi, I'm {name}, thanks for joining.",
            "The problem is on your screen.",
            "Take a minute to read it, and ask me anything before you start.",
        ];
    }

    /// Whether `voice` is the one loading or playing.
    public bool IsBusy(VoiceSettings voice) => Phase != PhaseType.Idle && Current == voice;

    /// What a button for `voice` shows: its own state, idle while another voice plays.
    public PhaseType PhaseFor(VoiceSettings voice) => Current == voice ? Phase : PhaseType.Idle;

    /// The note about `voice`'s latest sample, if there is one.
    public string? NoteFor(VoiceSettings voice) => Last == voice ? Note : null;

    /// Plays `voice`, or stops it if it is the one loading or playing.
    public void Toggle(VoiceSettings voice, string interviewer)
    {
        if (IsBusy(voice)) Stop(); else Play(voice, interviewer);
    }

    public void Play(VoiceSettings voice, string interviewer)
    {
        Stop();
        var generation = this.generation;
        Phase = PhaseType.Loading;
        Current = voice;
        Last = voice;
        Note = null;
        var sentences = Sentences(interviewer);
        var cancel = new CancellationTokenSource();
        task = cancel;
        _ = Run(voice, sentences, generation, cancel.Token);
    }

    /// Stops whatever is loading or playing, with the mouth's short fade.
    public void Stop()
    {
        generation += 1;
        task?.Cancel();
        task = null;
        if (output is { } playing)
        {
            _ = Task.Run(async () =>
            {
                try { await playing.Output.Stop(null).ConfigureAwait(false); } catch { }
                playing.Close();
            });
        }
        output = null;
        Phase = PhaseType.Idle;
        Current = null;
    }

    private bool IsCurrent(int generation, CancellationToken token) => generation == this.generation && !token.IsCancellationRequested;

    private async Task Run(VoiceSettings voice, List<string> sentences, int generation, CancellationToken token)
    {
        try
        {
            var choice = await backend.Voice(voice);
            if (!IsCurrent(generation, token)) return;
            if (choice.IsFallback) Note = FallbackNote(choice, voice.Engine);
            VoiceSampleOutput made;
            try
            {
                made = await backend.MakeOutput(choice.Engine);
            }
            catch (Exception error)
            {
                if (!IsCurrent(generation, token)) return;
                Log.Error($"Voice sample: no audio output: {error.Message}");
                Note = $"The sample couldn't play: {error.Message}";
                Finish(generation);
                return;
            }
            if (!IsCurrent(generation, token))
            {
                made.Close();
                return;
            }
            output = made;
            var id = Guid.NewGuid();
            var events = made.Output.Events;
            await made.Output.Speak(id, Chunks(sentences));
            await foreach (var @event in events.WithCancellation(token))
            {
                if (!IsCurrent(generation, token)) return;
                switch (@event)
                {
                    case PlaybackEvent.Started started when started.Id == id:
                        Phase = PhaseType.Playing;
                        break;
                    case PlaybackEvent.Finished finished when finished.Id == id:
                        if (finished.HeardText.Length == 0 && Note is null) Note = "The sample made no sound.";
                        Finish(generation);
                        return;
                }
            }
        }
        catch (OperationCanceledException) { }
        catch (Exception error)
        {
            Log.Error($"Voice sample: {error.Message}");
            if (generation == this.generation)
            {
                Note ??= $"The sample couldn't play: {error.Message}";
                Finish(generation);
            }
        }
    }

    private static async IAsyncEnumerable<string> Chunks(List<string> sentences)
    {
        foreach (var sentence in sentences) yield return sentence;
        await Task.CompletedTask;
    }

    /// The line ended by itself: let the audio engine go.
    private void Finish(int generation)
    {
        if (generation != this.generation) return;
        output?.Close();
        output = null;
        task = null;
        Phase = PhaseType.Idle;
        Current = null;
    }

    /// The demo's player: it loads for a moment and "plays" without a sound, so the tour can show every state and the demo stays silent.
    public static VoiceSamplePlayer Silent() => new(new Backend(
        voice: async settings =>
        {
            await Task.Delay(TimeSpan.FromMilliseconds(800));
            return new VoiceChoice(new SilentTTS(), settings.Engine);
        },
        makeOutput: engine => Task.FromResult(new VoiceSampleOutput(new SilentSpeechOutput((OpenGrind.Speech.ISpeechEngine)engine))),
        notice: "The demo makes no sound."));

    /// Why the sample isn't in the chosen voice: the same fallback an interview would make.
    public static string FallbackNote(VoiceChoice choice, VoiceEngine requested)
    {
        if (choice.MissingModel is not null)
            return $"{requested.DisplayName} isn't downloaded yet, so this is the built-in system voice, which sounds flat and robotic, as an interview would be.";
        return choice.FallbackReason ?? $"{requested.DisplayName} couldn't be used; this is the built-in system voice, which sounds flat and robotic.";
    }
}

/// What the Voice pane and the start sheet still call the sample's words by: the sentences are `VoiceSamplePlayer.Sentences`.
public static class VoiceSample
{
    public static List<string> Sentences(string interviewer) => VoiceSamplePlayer.Sentences(interviewer);

    /// Why nothing plays where there is no speech stack.
    public const string NotOnWindows = "Speaking isn't on Windows yet";
}
