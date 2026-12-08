// Ported in part: `samplesWaitWhileAnInterviewIsOpen`, which needs the app model and a started room (the screens' own models are all that is tested here).
using System.Runtime.CompilerServices;
using OpenGrind.Core;
using OpenGrind.Session;
using OpenGrind.Speech;
using static OpenGrind.App.Tests.Wait;

namespace OpenGrind.App.Tests;

/// "Play sample": the player's states, driven by a fake voice through the silent mouth.
public class VoiceSampleTests
{
    private static readonly VoiceSettings Kokoro = new() { Engine = VoiceEngine.Kokoro };

    [Fact]
    public void TheLineIsTheEnginesOwnIntroWithTheInterviewersName()
    {
        Assert.Equal("Hi, I'm Sam, thanks for joining.", VoiceSamplePlayer.Sentences("Sam").First());
        Assert.Equal("Hi, I'm Priya, thanks for joining.", VoiceSamplePlayer.Sentences("  Priya ").First());
        // Without a name it is exactly the line the engine says when the talker can't write one.
        Assert.Equal(new StockLines().IntroFallback, string.Join(" ", VoiceSamplePlayer.Sentences(" ")));
    }

    [Fact]
    public async Task ItLoadsThenPlaysThenGoesBackToIdle()
    {
        var rig = new SampleRig(secondsPerSentence: 0.4, held: true);
        var voice = new VoiceSettings();
        rig.Player.Toggle(voice, "Sam");
        Assert.Equal(VoiceSamplePlayer.PhaseType.Loading, rig.Player.Phase); // loading starts at the press
        Assert.Equal(VoiceSamplePlayer.PhaseType.Loading, rig.Player.PhaseFor(voice));
        Assert.Equal(VoiceSamplePlayer.PhaseType.Idle, rig.Player.PhaseFor(Kokoro)); // another voice's button stays idle
        await Quiet(100); // quiet: still loading while the voice warms
        Assert.Equal(VoiceSamplePlayer.PhaseType.Loading, rig.Player.Phase);
        rig.VoiceGate.Open();
        await Eventually(() => rig.Player.Phase == VoiceSamplePlayer.PhaseType.Playing);
        // The second sentence is held back, so "playing" can't come and go between two looks on a busy machine.
        rig.Hold.Open();
        await Eventually(() => rig.Player.Phase == VoiceSamplePlayer.PhaseType.Idle);
        Assert.Null(rig.Player.Current);
        Assert.Null(rig.Player.Note);
        Assert.Equal(VoiceSamplePlayer.Sentences("Sam"), rig.Tts.Spoken);
        Assert.Equal(1, rig.Closes.Value); // the audio engine is let go when the line ends
    }

    [Fact]
    public async Task PressingAgainWhilePlayingStopsIt()
    {
        // Held after the first sentence: on a busy machine the second could otherwise start before the press is seen.
        var rig = new SampleRig(secondsPerSentence: 2, openVoice: true, held: true);
        var voice = new VoiceSettings();
        rig.Player.Toggle(voice, "Sam");
        await Eventually(() => rig.Player.Phase == VoiceSamplePlayer.PhaseType.Playing);
        rig.Player.Toggle(voice, "Sam");
        Assert.Equal(VoiceSamplePlayer.PhaseType.Idle, rig.Player.Phase);
        Assert.Null(rig.Player.Current);
        await Eventually(() => rig.Closes.Value == 1);
        await Quiet(200); // quiet: the stopped line's end doesn't bring it back
        Assert.Equal(VoiceSamplePlayer.PhaseType.Idle, rig.Player.Phase);
        Assert.Single(rig.Tts.Spoken); // nothing more is synthesised
    }

    [Fact]
    public async Task PressingAgainWhileLoadingCancelsAndTheLateVoiceIsIgnored()
    {
        var rig = new SampleRig(secondsPerSentence: 0.2);
        var voice = new VoiceSettings();
        rig.Player.Toggle(voice, "Sam");
        Assert.Equal(VoiceSamplePlayer.PhaseType.Loading, rig.Player.Phase);
        rig.Player.Toggle(voice, "Sam");
        Assert.Equal(VoiceSamplePlayer.PhaseType.Idle, rig.Player.Phase);
        rig.VoiceGate.Open();
        await Quiet(300); // quiet: no output is opened for a cancelled sample
        Assert.Equal(VoiceSamplePlayer.PhaseType.Idle, rig.Player.Phase);
        Assert.Equal(0, rig.OutputsMade.Value); // no output is opened for a cancelled sample
        Assert.Empty(rig.Tts.Spoken);
    }

    [Fact]
    public async Task ANewSampleReplacesTheOnePlaying()
    {
        var rig = new SampleRig(secondsPerSentence: 2, openVoice: true);
        rig.Player.Toggle(new VoiceSettings(), "Sam");
        await Eventually(() => rig.Player.Phase == VoiceSamplePlayer.PhaseType.Playing);
        rig.Player.Toggle(Kokoro, "Sam");
        Assert.Equal(Kokoro, rig.Player.Current); // pressing another voice's button plays that voice
        Assert.Equal(VoiceSamplePlayer.PhaseType.Idle, rig.Player.PhaseFor(new VoiceSettings()));
        await Eventually(() => rig.Closes.Value >= 1);
        await Eventually(() => rig.Player.Phase == VoiceSamplePlayer.PhaseType.Playing);
        rig.Player.Stop();
    }

    [Fact]
    public async Task AVoiceThatIsntDownloadedPlaysInTheSystemVoiceAndSaysSo()
    {
        var rig = new SampleRig(secondsPerSentence: 0.1, openVoice: true, fallback: ("PocketTTS isn't downloaded yet; using the system voice.", ModelManager.Model.PocketTTS));
        var voice = new VoiceSettings();
        rig.Player.Toggle(voice, "Sam");
        await Eventually(() => rig.Player.Phase == VoiceSamplePlayer.PhaseType.Playing || rig.Tts.Spoken.Count == 3);
        await Eventually(() => rig.Player.Phase == VoiceSamplePlayer.PhaseType.Idle);
        Assert.Equal("PocketTTS isn't downloaded yet, so this is the built-in system voice, which sounds flat and robotic, as an interview would be.", rig.Player.NoteFor(voice));
        Assert.Null(rig.Player.NoteFor(Kokoro));
        Assert.Equal(3, rig.Tts.Spoken.Count); // it still plays
    }

    [Fact]
    public async Task AVoiceThatFailedToLoadSaysWhy()
    {
        var rig = new SampleRig(secondsPerSentence: 0.05, openVoice: true, fallback: ("PocketTTS didn't load (boom); using the system voice.", null));
        rig.Player.Toggle(new VoiceSettings(), "Sam");
        await Eventually(() => rig.Player.Phase == VoiceSamplePlayer.PhaseType.Idle && rig.Tts.Spoken.Count == 3);
        Assert.Equal("PocketTTS didn't load (boom); using the system voice.", rig.Player.Note);
    }

    [Fact]
    public async Task NoAudioOutputEndsInANoteNotASpinner()
    {
        var rig = new SampleRig(secondsPerSentence: 0.05, openVoice: true, outputFails: true);
        rig.Player.Toggle(new VoiceSettings(), "Sam");
        await Eventually(() => rig.Player.Phase == VoiceSamplePlayer.PhaseType.Idle);
        Assert.StartsWith("The sample couldn't play", rig.Player.Note);
    }

    [Fact]
    public async Task AnEngineThatSaysNothingIsReported()
    {
        var rig = new SampleRig(secondsPerSentence: 0.05, openVoice: true, engineFails: true);
        rig.Player.Toggle(new VoiceSettings(), "Sam");
        await Eventually(() => rig.Player.Phase == VoiceSamplePlayer.PhaseType.Idle && rig.Player.Note is not null);
        Assert.Equal("The sample made no sound.", rig.Player.Note);
        Assert.Equal(1, rig.Closes.Value);
    }

    /// The demo's player never makes a sound, but goes through every state for the tour.
    [Fact]
    public async Task TheDemoPlayerIsSilentButShowsEveryState()
    {
        var player = VoiceSamplePlayer.Silent();
        Assert.Equal("The demo makes no sound.", player.Notice);
        player.Toggle(new VoiceSettings(), "Sam");
        Assert.Equal(VoiceSamplePlayer.PhaseType.Loading, player.Phase);
        await Eventually(() => player.Phase == VoiceSamplePlayer.PhaseType.Playing);
        player.Stop();
        Assert.Equal(VoiceSamplePlayer.PhaseType.Idle, player.Phase);
    }
}

// MARK: - Fakes

/// A fake voice and a silent mouth, with what happened counted.
internal sealed class SampleRig
{
    public FakeTTS Tts { get; }
    public Gate VoiceGate { get; } = new();
    /// With `held`, every sentence after the first waits for this, so the sample stays playing until the test lets it go on.
    public Gate Hold { get; } = new();
    public Count Closes { get; } = new();
    public Count OutputsMade { get; } = new();
    public VoiceSamplePlayer Player { get; }

    public SampleRig(double secondsPerSentence, bool openVoice = false, (string Reason, ModelManager.Model? Missing)? fallback = null,
        bool outputFails = false, bool engineFails = false, bool held = false)
    {
        var tts = new FakeTTS(secondsPerSentence, engineFails, held ? Hold : null);
        Tts = tts;
        Player = new VoiceSamplePlayer(new VoiceSamplePlayer.Backend(
            voice: async settings =>
            {
                await VoiceGate.Wait();
                return new VoiceChoice(tts, settings.Engine, fallback?.Reason, fallback?.Missing);
            },
            makeOutput: engine =>
            {
                if (outputFails) throw new SampleTestError("no output device");
                OutputsMade.Add();
                return Task.FromResult(new VoiceSampleOutput(new SilentSpeechOutput((ISpeechEngine)engine), () => Closes.Add()));
            }));
        if (openVoice) VoiceGate.Open();
    }
}

internal sealed class SampleTestError(string message) : Exception(message);

/// A TTS engine that "says" each sentence as `secondsPerSentence` of quiet noise, or fails.
internal sealed class FakeTTS(double secondsPerSentence, bool fails, Gate? hold = null) : ISpeechEngine
{
    public string EngineID => "fake";
    public string VoiceID => "fake";
    public double SampleRate => 24_000.0;
    private readonly Lock gate = new();
    private readonly List<string> log = [];
    private int asked;

    public List<string> Spoken
    {
        get { lock (gate) return [.. log]; }
    }

    public Task Prepare() => Task.CompletedTask;

    public async IAsyncEnumerable<float[]> Synthesize(string text, [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        // A held sentence counts as spoken once it is let go, so a sample stopped while it waits has spoken only the first.
        bool isHeld;
        lock (gate)
        {
            isHeld = hold is not null && ++asked > 1;
            if (!fails && !isHeld) log.Add(text);
        }
        var count = (int)(secondsPerSentence * SampleRate);
        if (fails) throw new SampleTestError("no output device");
        if (isHeld)
        {
            await hold!.Wait(cancellationToken);
            lock (gate) log.Add(text);
        }
        else await Task.Yield();
        var piece = new float[count];
        Array.Fill(piece, 0.1f);
        yield return piece;
    }
}
