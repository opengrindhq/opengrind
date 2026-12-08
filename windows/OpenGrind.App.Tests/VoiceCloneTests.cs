// Ported in part: the list of cloned voices in the pickers, rename and delete, and the saving of a voice into the settings, which need the app model
// (`clonesAreListedAfterPocketTTSsOwnVoices`, `aCloneChosenFromAnotherEngineStaysChosen`, `aPickerNamesTheCloneOrSaysItIsGone`,
// `deletingTheChosenVoiceGoesBackToTheDefault`, `renamingTrimsAndRefusesAnEmptyName`). An upload reads a WAV file only.
using OpenGrind.Session;
using OpenGrind.Speech;
using static OpenGrind.App.Tests.Wait;

namespace OpenGrind.App.Tests;

/// The recorder (with a fake microphone) and Add a voice (with a fake cloner). Nothing here opens the microphone.
public class VoiceCloneTests
{
    // MARK: - The recorder

    [Fact]
    public async Task ARefusedMicrophoneIsNeverOpened()
    {
        var rig = new RecorderRig(authorization: MicrophoneAuthorization.Denied);
        await rig.Recorder.Record();
        Assert.Equal(VoiceRecorder.PhaseType.Failed, rig.Recorder.Phase);
        Assert.Equal(MicrophonePermission.DeniedMessage, rig.Recorder.Problem);
        Assert.Equal(0, rig.InputsMade); // no input was made, so nothing opened the microphone

        var asked = new RecorderRig(authorization: MicrophoneAuthorization.NotDetermined, grants: false);
        await asked.Recorder.Record();
        Assert.Equal(1, asked.Asked); // asked once
        Assert.Equal(MicrophonePermission.RefusedMessage, asked.Recorder.Problem);
        Assert.Equal(0, asked.InputsMade);
    }

    [Fact]
    public async Task ItStopsByItselfAtTenSeconds()
    {
        var rig = new RecorderRig();
        await rig.Recorder.Record();
        Assert.Equal(VoiceRecorder.PhaseType.Recording, rig.Recorder.Phase);
        var input = rig.Input!;
        Assert.True(input.IsRunning);
        // 48 kHz, as a microphone often delivers it; 10.5 s arrive.
        input.Feed(VoiceClipFixtures.Speech(10.5, rate: 48_000), 48_000);
        await Eventually(() => rig.Recorder.Phase != VoiceRecorder.PhaseType.Recording);
        Assert.Equal(VoiceRecorder.PhaseType.Recorded, rig.Recorder.Phase);
        Assert.False(input.IsRunning); // the microphone is closed at the limit
        var recording = rig.Recorder.Recording!;
        Assert.True(Math.Abs(recording.Length / VoiceClip.SampleRate - 10) < 0.01, "cut to 10 s, at 24 kHz");
        Assert.True(rig.Recorder.IsUsable);
        Assert.Null(rig.Recorder.Problem);
        Assert.Equal(0, rig.Recorder.Level);
    }

    [Fact]
    public async Task ItShowsTheLevelAndCountdownWhileRecording()
    {
        var rig = new RecorderRig();
        await rig.Recorder.Record();
        var input = rig.Input!;
        input.Feed(VoiceClipFixtures.Speech(4), VoiceClip.SampleRate);
        await Eventually(() => rig.Recorder.Elapsed >= 4);
        Assert.Equal(VoiceRecorder.PhaseType.Recording, rig.Recorder.Phase);
        Assert.True(Math.Abs(rig.Recorder.Remaining - 6) < 0.01);
        Assert.True(rig.Recorder.Level > 0.3, "speech at about −15 dBFS fills the meter well past a third");
        rig.Recorder.Stop();
        Assert.False(input.IsRunning);
        Assert.Equal(VoiceRecorder.PhaseType.Recorded, rig.Recorder.Phase);
    }

    [Fact]
    public async Task AShortOrSilentTakeSaysWhyAndCanBeHeard()
    {
        var rig = new RecorderRig();
        await rig.Recorder.Record();
        rig.Input?.Feed(VoiceClipFixtures.Speech(2), VoiceClip.SampleRate);
        await Eventually(() => rig.Recorder.Elapsed >= 2);
        rig.Recorder.Stop();
        Assert.Equal(VoiceRecorder.PhaseType.Failed, rig.Recorder.Phase);
        Assert.True(rig.Recorder.Problem?.StartsWith("Only 1.8 s of speech") == true, rig.Recorder.Problem ?? "null");
        Assert.NotNull(rig.Recorder.Recording); // kept, to hear what went wrong
        Assert.False(rig.Recorder.IsUsable);

        await rig.Recorder.Record();
        Assert.Equal(VoiceRecorder.PhaseType.Recording, rig.Recorder.Phase); // Record again
        Assert.True(rig.Recorder.Recording is null && rig.Recorder.Problem is null);
        rig.Input?.Feed(new float[6 * 24_000], VoiceClip.SampleRate);
        await Eventually(() => rig.Recorder.Elapsed >= 6);
        rig.Recorder.Stop();
        Assert.Equal(new VoiceClip.ProblemType.Silent().Message, rig.Recorder.Problem);
        Assert.Equal(2, rig.InputsMade);
    }

    [Fact]
    public async Task DiscardClosesTheMicrophone()
    {
        var rig = new RecorderRig();
        await rig.Recorder.Record();
        var input = rig.Input!;
        rig.Recorder.Discard();
        Assert.False(input.IsRunning);
        Assert.Equal(VoiceRecorder.PhaseType.Idle, rig.Recorder.Phase);
        input.Feed(VoiceClipFixtures.Speech(1), VoiceClip.SampleRate);
        await Quiet(100); // quiet: a late block from the closed input is ignored
        Assert.Equal(0, rig.Recorder.Elapsed); // a late block from the closed input is ignored
    }

    [Fact]
    public async Task AMicrophoneThatGoesQuietMidRecordingEndsItInsteadOfHanging()
    {
        var rig = new RecorderRig();
        await rig.Recorder.Record();
        var input = rig.Input!;
        input.Feed(VoiceClipFixtures.Speech(1), VoiceClip.SampleRate);
        // Nothing more arrives, as when a device change took the input away.
        await Eventually(() => rig.Recorder.Phase != VoiceRecorder.PhaseType.Recording);
        Assert.Equal(VoiceRecorder.PhaseType.Failed, rig.Recorder.Phase);
        Assert.True(rig.Recorder.Problem?.StartsWith("The microphone stopped sending sound") == true, rig.Recorder.Problem ?? "null");
        Assert.False(input.IsRunning);
    }

    [Fact]
    public async Task AMicrophoneLostAfterEnoughSpeechKeepsTheRecording()
    {
        var rig = new RecorderRig();
        await rig.Recorder.Record();
        var input = rig.Input!;
        input.Feed(VoiceClipFixtures.Speech(8), VoiceClip.SampleRate);
        await Eventually(() => rig.Recorder.Elapsed >= 8);
        input.OnProblem?.Invoke("The microphone stopped after an audio device change: gone");
        await Eventually(() => rig.Recorder.Phase != VoiceRecorder.PhaseType.Recording);
        Assert.True(rig.Recorder.Phase == VoiceRecorder.PhaseType.Recorded, rig.Recorder.Problem ?? "null");
        Assert.True(rig.Recorder.IsUsable);
    }

    [Fact]
    public async Task ANewSampleRateMidRecordingKeepsItOnePiece()
    {
        var rig = new RecorderRig();
        await rig.Recorder.Record();
        var input = rig.Input!;
        // A USB microphone at 48 kHz, then a headset at 24 kHz after a device change.
        input.Feed(VoiceClipFixtures.Speech(4, rate: 48_000), 48_000);
        input.Feed(VoiceClipFixtures.Speech(4, rate: 24_000), 24_000);
        await Eventually(() => rig.Recorder.Elapsed >= 7.9);
        rig.Recorder.Stop();
        var recording = rig.Recorder.Recording!;
        Assert.True(Math.Abs(recording.Length / VoiceClip.SampleRate - 8) < 0.05, "8 s, not 4 s of 48 kHz read as 24 kHz");
    }

    [Fact]
    public async Task AnInputThatWontStartIsAFailure()
    {
        var rig = new RecorderRig(inputFails: true);
        await rig.Recorder.Record();
        Assert.Equal(VoiceRecorder.PhaseType.Failed, rig.Recorder.Phase);
        Assert.Equal("The microphone couldn't start: no input device", rig.Recorder.Problem);
    }

    // MARK: - Add a voice

    [Fact]
    public async Task ARecordingIsClonedPreviewedAndSaved()
    {
        var rig = new CloneRig();
        var model = rig.Model;
        Assert.False(model.CanClone); // nothing recorded yet
        await model.Recorder.Record();
        rig.Recorders.Input?.Feed(VoiceClipFixtures.Speech(8), VoiceClip.SampleRate);
        await Eventually(() => model.Recorder.Elapsed >= 8);
        model.Recorder.Stop();
        Assert.True(model.CanClone);
        model.Name = "  ";
        Assert.False(model.CanClone); // a voice needs a name
        model.Name = " Priya ";

        await model.Clone();
        var voice = model.PendingVoice!;
        Assert.Equal("Priya", voice.Name);
        Assert.True(Math.Abs((voice.Seconds ?? 0) - 7.91) < 0.05, "the take, its trailing pause trimmed");
        Assert.Equal(new List<VoiceCloneStep> { new VoiceCloneStep.DownloadingEncoder(0.5), new VoiceCloneStep.Encoding() }, rig.Cloner.Steps);
        Assert.Contains(new AddVoiceModel.StageType.Cloning(new VoiceCloneStep.DownloadingEncoder(0.5)), rig.Cloner.SeenStages); // progress reached the sheet
        Assert.Equal(new[] { voice.Id }, rig.Cloner.Clones.Select(c => c.Id));
        Assert.True(Math.Abs(rig.Cloner.Clones[0].Peak - 0.89) < 0.01, "levelled before cloning");

        Assert.Equal(voice, model.Finish());
        await model.Cancel(); // the sheet's Unloaded after Save
        Assert.Empty(rig.Cloner.Discarded); // a saved voice is kept
    }

    [Fact]
    public async Task BackOrCancelDeletesTheVoiceMade()
    {
        var rig = new CloneRig();
        var model = rig.Model;
        model.Source = AddVoiceModel.SourceType.Upload;
        model.SetUpload(new AddVoiceModel.UploadType("intro.wav", VoiceClipFixtures.Speech(8)));
        Assert.Equal("intro", model.Name); // named after the file
        await model.Clone();
        var first = model.PendingVoice!;
        await model.Back();
        Assert.IsType<AddVoiceModel.StageType.Choosing>(model.Stage);
        Assert.Equal(new List<Guid> { first.Id }, rig.Cloner.Discarded);

        await model.Clone();
        var second = model.PendingVoice!;
        await model.Cancel();
        Assert.Equal(new List<Guid> { first.Id, second.Id }, rig.Cloner.Discarded);
    }

    [Fact]
    public async Task AFailedCloneSaysWhyAndCleansUp()
    {
        var rig = new CloneRig(cloneFails: true);
        var model = rig.Model;
        model.Source = AddVoiceModel.SourceType.Upload;
        model.SetUpload(new AddVoiceModel.UploadType("intro.wav", VoiceClipFixtures.Speech(6)));
        await model.Clone();
        Assert.Equal(new AddVoiceModel.StageType.Failed("The voice couldn't be made: the encoder ran out of memory"), model.Stage);
        Assert.Single(rig.Cloner.Discarded);
        await model.Back();
        Assert.IsType<AddVoiceModel.StageType.Choosing>(model.Stage);
        Assert.True(model.CanClone);
    }

    [Fact]
    public async Task ALongUploadIsClonedFromTheChosenTenSeconds()
    {
        var rig = new CloneRig();
        var model = rig.Model;
        model.Source = AddVoiceModel.SourceType.Upload;
        // 12 s of silence, then 14 s of speech.
        var samples = VoiceClipFixtures.Silence(12).Concat(VoiceClipFixtures.Speech(14)).ToArray();
        model.SetUpload(new AddVoiceModel.UploadType("call.wav", samples));
        Assert.True(model.Upload!.IsLong);
        Assert.Equal((0.0, 10.0), model.Window);
        Assert.StartsWith(new VoiceClip.ProblemType.Silent().Message, model.ClipProblem);
        Assert.EndsWith("Move the 10 seconds to where the voice speaks.", model.ClipProblem);
        Assert.False(model.CanClone);

        model.Start = 40;
        Assert.Equal((16.0, 26.0), model.Window); // clamped to the end
        Assert.Null(model.ClipProblem);
        model.Start = 13;
        Assert.Equal((13.0, 23.0), model.Window);
        await model.Clone();
        // 13–23 s is all speech (from 0 to 10 would have been refused as silent); the last word ends at 22.76 s and 0.15 s is kept after it.
        var voice = model.PendingVoice!;
        Assert.True(Math.Abs((voice.Seconds ?? 0) - 9.91) < 0.03, $"{voice.Seconds ?? 0} s");
    }

    [Fact]
    public async Task AnUnreadableFileSaysSo()
    {
        var rig = new CloneRig(readFails: true);
        var model = rig.Model;
        model.Source = AddVoiceModel.SourceType.Upload;
        await model.Choose("/tmp/notes.txt");
        Assert.Null(model.Upload);
        Assert.Equal("OpenGrind couldn't read notes.txt. Use a WAV file.", model.ClipProblem);
        Assert.False(model.CanClone);
    }

    [Fact]
    public void AShortUploadIsRefused()
    {
        var rig = new CloneRig();
        var model = rig.Model;
        model.Source = AddVoiceModel.SourceType.Upload;
        model.SetUpload(new AddVoiceModel.UploadType("hi.wav", VoiceClipFixtures.Speech(2)));
        Assert.StartsWith("Only", model.ClipProblem);
        Assert.False(model.CanClone);
    }

    [Fact]
    public void TheWaveformIsEachBarsLoudestSampleScaledToTheLoudest()
    {
        Assert.Empty(ClipWaveform.Peaks([]));
        var peaks = ClipWaveform.Peaks(VoiceClipFixtures.Speech(6), bars: 60);
        Assert.Equal(60, peaks.Length);
        Assert.Equal(1f, peaks.Max());
        Assert.True(peaks.All(p => p is >= 0 and <= 1));
    }
}

// MARK: - Fakes

public static class VoiceClipFixtures
{
    /// Syllables of a voiced buzz at about −15 dBFS, a pause after every fourth.
    public static float[] Speech(double seconds, double rate = VoiceClip.SampleRate) =>
        Enumerable.Range(0, (int)(seconds * rate)).Select(index =>
        {
            var t = index / rate;
            var word = t % 1.0;
            var syllable = word % 0.2;
            if (!(word < 0.8 && syllable < 0.16)) return 0f;
            return 0.3f * (float)(Math.Sin(Math.PI * syllable / 0.16) * Math.Sin(2 * Math.PI * 160 * t));
        }).ToArray();

    public static float[] Silence(double seconds) => new float[(int)(seconds * VoiceClip.SampleRate)];
}

/// A microphone the test speaks for.
public sealed class FakeRecordingInput(bool fails = false) : IVoiceRecordingInput
{
    private Action<float[], double>? receive;
    private volatile bool running;
    public bool IsRunning => running;
    public Action<string>? OnProblem { get; private set; }

    public Task Start(Action<float[], double> receive, Action<string> onProblem)
    {
        if (fails) throw new InvalidOperationException("no input device");
        this.receive = receive;
        OnProblem = onProblem;
        running = true;
        return Task.CompletedTask;
    }

    public void Stop() => running = false;

    /// Delivers `samples` in 0.1 s blocks, as fast as it can (a closed input still delivers a late block, as a real tap can).
    public void Feed(float[] samples, double rate)
    {
        var block = (int)(rate / 10);
        for (var start = 0; start < samples.Length; start += block)
            receive?.Invoke(samples[start..Math.Min(samples.Length, start + block)], rate);
    }
}

/// A recorder on fake microphones, counting the inputs made and the permission prompts.
public sealed class RecorderRig
{
    private readonly List<FakeRecordingInput> inputs = [];
    private int asked;

    public VoiceRecorder Recorder { get; }
    public FakeRecordingInput? Input => inputs.LastOrDefault();
    public int InputsMade => inputs.Count;
    public int Asked => asked;

    public RecorderRig(MicrophoneAuthorization authorization = MicrophoneAuthorization.Authorized, bool grants = true, bool inputFails = false)
    {
        Recorder = new VoiceRecorder(new VoiceRecorder.Environment(
            authorization: () => authorization,
            requestAccess: () =>
            {
                Interlocked.Increment(ref asked);
                return Task.FromResult(grants);
            },
            makeInput: () =>
            {
                var input = new FakeRecordingInput(inputFails);
                inputs.Add(input);
                return input;
            }));
    }
}

/// A cloner that remembers what it was given.
public sealed class FakeCloner
{
    public sealed record CloneMade(Guid Id, float Peak, float First);

    private readonly Lock gate = new();
    private readonly List<CloneMade> clones = [];
    private readonly List<VoiceCloneStep> steps = [];
    private readonly List<AddVoiceModel.StageType> seenStages = [];
    private readonly List<Guid> discarded = [];

    public List<CloneMade> Clones { get { lock (gate) return [.. clones]; } }
    public List<VoiceCloneStep> Steps { get { lock (gate) return [.. steps]; } }
    public List<AddVoiceModel.StageType> SeenStages { get { lock (gate) return [.. seenStages]; } }
    public List<Guid> Discarded { get { lock (gate) return [.. discarded]; } }

    public void Add(CloneMade clone) { lock (gate) clones.Add(clone); }
    public void Add(VoiceCloneStep step, AddVoiceModel.StageType? stage)
    {
        lock (gate)
        {
            steps.Add(step);
            if (stage is not null) seenStages.Add(stage);
        }
    }
    public void Discard(Guid id) { lock (gate) discarded.Add(id); }
}

public sealed class CloneRig
{
    public RecorderRig Recorders { get; } = new();
    public FakeCloner Cloner { get; } = new();
    public AddVoiceModel Model { get; }

    public CloneRig(bool cloneFails = false, bool readFails = false)
    {
        var cloner = Cloner;
        AddVoiceModel? model = null;
        Model = new AddVoiceModel(
            host: null,
            new AddVoiceModel.Backend(
                read: _ => readFails ? throw new InvalidDataException("not a WAV") : Task.FromResult(VoiceClipFixtures.Speech(6)),
                clone: async (id, clip, progress) =>
                {
                    foreach (var step in new VoiceCloneStep[] { new VoiceCloneStep.DownloadingEncoder(0.5), new VoiceCloneStep.Encoding() })
                    {
                        await progress(step);
                        cloner.Add(step, model?.Stage);
                    }
                    var peak = clip.Max(Math.Abs);
                    cloner.Add(new FakeCloner.CloneMade(id, peak, clip.FirstOrDefault()));
                    if (cloneFails) throw new InvalidOperationException("the encoder ran out of memory");
                },
                discard: id =>
                {
                    cloner.Discard(id);
                    return Task.CompletedTask;
                }),
            Recorders.Recorder, new SilentClipPlayer());
        model = Model;
    }
}
