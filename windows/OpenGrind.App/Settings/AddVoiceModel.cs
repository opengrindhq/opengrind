// Ported in part: an upload reads a WAV file only (the file picker says so): there is no decoder for M4A, MP3 or AIFF here.
using OpenGrind.Session;
using OpenGrind.Speech;

namespace OpenGrind.App;

/// Settings → Voice → Add a voice: a clip (recorded or uploaded), a name, then the clone and a sample of it before it is saved.
///
/// choosing → cloning (the one-time encoder download, then the encoder's pass) → preview → saved by `Finish()`; or failed, with Back to try
/// again. The clip is written and cloned before Save, so the preview plays the real voice; Back, Cancel or closing the sheet deletes it again
/// (`Discard`).
public sealed class AddVoiceModel : Observable
{
    public enum SourceType { Record, Upload }

    public static string Title(SourceType source) => source == SourceType.Record ? "Record" : "Upload";

    public abstract record StageType
    {
        private StageType() { }
        public sealed record Choosing : StageType;
        public sealed record Cloning(VoiceCloneStep Step) : StageType;
        public sealed record Preview(ClonedVoice Voice) : StageType;
        public sealed record Failed(string Message) : StageType;
    }

    /// A file read for upload, as 24 kHz mono.
    public sealed record UploadType
    {
        public string FileName { get; }
        public float[] Samples { get; }
        /// For the waveform, worked out once: an upload can be minutes long.
        public float[] Peaks { get; }

        public UploadType(string fileName, float[] samples)
        {
            FileName = fileName;
            Samples = samples;
            Peaks = ClipWaveform.Peaks(samples);
        }

        public double Duration => Samples.Length / VoiceClip.SampleRate;
        public bool IsLong => Duration > VoiceClip.MaximumSeconds + 0.05;
    }

    /// Reading files, making the voice, deleting one that wasn't kept: the speech stack, the demo's stand-in, fakes in tests.
    public sealed class Backend
    {
        /// A WAV file as 24 kHz mono.
        public Func<string, Task<float[]>> Read { get; set; }
        /// Saves the prepared clip for `id` and clones it, reporting each step.
        public Func<Guid, float[], Func<VoiceCloneStep, Task>, Task> Clone { get; set; }
        /// Deletes what `Clone` made for `id`.
        public Func<Guid, Task> Discard { get; set; }

        public Backend(Func<string, Task<float[]>> read, Func<Guid, float[], Func<VoiceCloneStep, Task>, Task> clone, Func<Guid, Task> discard)
        {
            Read = read;
            Clone = clone;
            Discard = discard;
        }
    }

    /// What to read aloud: about ten seconds at a natural pace, with most of English's sounds, a question and a list, in the register Sam speaks in. It
    /// doesn't open with a greeting or any word Sam's lines start with: PocketTTS can carry the start of the reference into what it says, and a script
    /// opening "Hi, thanks for joining" gave the intro a doubled "Hi" (30 Oct).
    public const string Script = "Picture a row of houses along a quiet street, each holding some gold. You can't take from two neighbours. Walk me through how you'd choose, and think out loud as you go.";

    /// What upload accepts: WAV files.
    public static readonly string[] FileTypes = [".wav"];

    public Guid Id { get; } = Guid.NewGuid();
    /// The view that opened it, which presents the sheet (Settings shows in two windows); null: whichever Voice pane is on screen.
    public Guid? Host { get; }
    public VoiceRecorder Recorder { get; }

    private SourceType source = SourceType.Record;
    public SourceType Source
    {
        get => source;
        set
        {
            if (!Set(ref source, value)) return;
            StopPlayback();
            Changed(nameof(CanClone));
            Changed(nameof(ClipProblem));
        }
    }

    private string name = "My voice";
    public string Name
    {
        get => name;
        set { if (Set(ref name, value)) Changed(nameof(CanClone)); }
    }

    private UploadType? upload;
    public UploadType? Upload { get => upload; private set { if (Set(ref upload, value)) Changed(nameof(CanClone)); } }
    private double start;
    /// Where the 10 s window starts in a long upload.
    public double Start
    {
        get => start;
        set { if (Set(ref start, value)) CheckWindow(); }
    }
    private string? uploadProblem;
    public string? UploadProblem { get => uploadProblem; private set { if (Set(ref uploadProblem, value)) Changed(nameof(ClipProblem)); } }
    private string? windowProblem;
    public string? WindowProblem { get => windowProblem; private set { if (Set(ref windowProblem, value)) Changed(nameof(ClipProblem)); } }
    private bool isReadingFile;
    public bool IsReadingFile { get => isReadingFile; private set => Set(ref isReadingFile, value); }
    private StageType stage = new StageType.Choosing();
    public StageType Stage { get => stage; private set { if (Set(ref stage, value)) Changed(nameof(CanClone)); } }
    private SourceType? playing;
    /// What is playing: the recording, or the upload's window.
    public SourceType? Playing { get => playing; private set => Set(ref playing, value); }

    private readonly Backend backend;
    private readonly IClipPlaying player;
    private readonly MainActor main = new();
    private bool saved;
    private int cloneGeneration;
    private CancellationTokenSource? playbackEnd;

    public AddVoiceModel(Guid? host, Backend backend, VoiceRecorder recorder, IClipPlaying player)
    {
        Host = host;
        this.backend = backend;
        Recorder = recorder;
        this.player = player;
        // What a take is, and what is wrong with it, decide whether there is something to clone.
        recorder.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName is not (nameof(VoiceRecorder.Phase) or nameof(VoiceRecorder.Recording) or nameof(VoiceRecorder.Problem))) return;
            Changed(nameof(CanClone));
            Changed(nameof(ClipProblem));
        };
    }

    // MARK: - The clip

    /// The upload's window in seconds, when there is an upload.
    public (double Lower, double Upper)? Window => Upload is { } file ? VoiceClip.Window(Start, file.Duration) : null;

    /// Why what would be cloned now can't be, if it can't.
    public string? ClipProblem => Source switch
    {
        SourceType.Record => Recorder.Problem,
        _ => UploadProblem ?? WindowProblem,
    };

    public string TrimmedName => Name.Trim();

    /// The clip and where its window starts, if there is one with nothing wrong.
    private (float[] Samples, double Start)? Clip()
    {
        switch (Source)
        {
            case SourceType.Record:
                return Recorder.IsUsable && Recorder.Recording is { } recording ? (recording, 0) : null;
            default:
                return Upload is { } file && UploadProblem is null && WindowProblem is null ? (file.Samples, Start) : null;
        }
    }

    public bool CanClone => Stage is StageType.Choosing && Clip() is not null && TrimmedName.Length > 0;

    /// Reads a chosen file.
    public async Task Choose(string path)
    {
        StopPlayback();
        UploadProblem = null;
        IsReadingFile = true;
        var fileName = System.IO.Path.GetFileName(path);
        try
        {
            float[] samples;
            try
            {
                samples = await backend.Read(path);
            }
            catch
            {
                Upload = null;
                UploadProblem = $"OpenGrind couldn't read {fileName}. Use a WAV file.";
                return;
            }
            if (samples.Length == 0)
            {
                Upload = null;
                UploadProblem = $"{fileName} has no audio in it.";
                return;
            }
            SetUpload(new UploadType(fileName, samples));
        }
        finally { IsReadingFile = false; }
    }

    /// An upload read elsewhere (the demo's).
    public void SetUpload(UploadType upload, double start = 0)
    {
        StopPlayback();
        UploadProblem = null;
        Upload = upload;
        if (Name == "My voice" || Name.Trim().Length == 0)
            Name = System.IO.Path.GetFileNameWithoutExtension(upload.FileName).Replace('_', ' ');
        Start = Math.Min(Math.Max(0, start), VoiceClip.LatestStart(upload.Duration));
        CheckWindow();
    }

    public void ClearUpload()
    {
        StopPlayback();
        Upload = null;
        UploadProblem = null;
        WindowProblem = null;
        Start = 0;
    }

    private void CheckWindow()
    {
        if (Upload is not { } file || Window is not { } window)
        {
            WindowProblem = null;
            return;
        }
        if (file.Duration < VoiceClip.MinimumSeconds)
        {
            WindowProblem = new VoiceClip.ProblemType.TooShort(file.Duration).Message;
            return;
        }
        var problem = VoiceClip.Problem(VoiceClip.Cut(file.Samples, window));
        WindowProblem = problem is null ? null
            : file.IsLong && problem is not VoiceClip.ProblemType.TooQuiet
                ? $"{problem.Message} Move the 10 seconds to where the voice speaks." : problem.Message;
    }

    // MARK: - Playback

    /// Plays (or stops) the recording or the upload's window.
    public void TogglePlayback()
    {
        if (Playing is not null)
        {
            StopPlayback();
            return;
        }
        float[]? samples = Source switch
        {
            SourceType.Record => Recorder.Recording,
            _ => Upload is { } file && Window is { } window ? VoiceClip.Cut(file.Samples, window) : null,
        };
        if (samples is null || samples.Length == 0) return;
        try
        {
            player.Play(samples, VoiceClip.SampleRate);
        }
        catch (Exception error)
        {
            Log.Error($"Add a voice: playback failed: {error.Message}");
            return;
        }
        Playing = Source;
        var cancel = new CancellationTokenSource();
        playbackEnd = cancel;
        _ = PlaybackEnds(samples.Length / VoiceClip.SampleRate, cancel.Token);
    }

    private async Task PlaybackEnds(double seconds, CancellationToken token)
    {
        try { await Task.Delay(TimeSpan.FromSeconds(seconds), token); }
        catch (OperationCanceledException) { return; }
        if (!token.IsCancellationRequested) StopPlayback();
    }

    public void StopPlayback()
    {
        playbackEnd?.Cancel();
        playbackEnd = null;
        if (Playing is not null) player.Stop();
        Playing = null;
    }

    // MARK: - Cloning

    /// Prepares the clip (`VoiceClip.Prepare`) and clones it.
    public async Task Clone()
    {
        if (!CanClone || Clip() is not { } clip) return;
        StopPlayback();
        float[] prepared;
        try
        {
            prepared = VoiceClip.Prepare(clip.Samples, start: clip.Start);
        }
        catch (Exception error)
        {
            Stage = new StageType.Failed(error.Message);
            return;
        }
        var voice = new ClonedVoice(Guid.NewGuid(), TrimmedName, seconds: prepared.Length / VoiceClip.SampleRate);
        cloneGeneration += 1;
        var generation = cloneGeneration;
        Stage = new StageType.Cloning(new VoiceCloneStep.Encoding());
        try
        {
            await backend.Clone(voice.Id, prepared, step =>
            {
                // On the window's thread, and done before the step is called reported.
                var done = new TaskCompletionSource();
                main.Post(() =>
                {
                    try { if (cloneGeneration == generation && Stage is StageType.Cloning) Stage = new StageType.Cloning(step); }
                    finally { done.SetResult(); }
                });
                return done.Task;
            });
        }
        catch (Exception error)
        {
            await backend.Discard(voice.Id);
            if (generation != cloneGeneration) return;
            Stage = new StageType.Failed(Describe(error));
            return;
        }
        if (generation != cloneGeneration)
        {
            // Cancelled while it was being made.
            await backend.Discard(voice.Id);
            return;
        }
        Stage = new StageType.Preview(voice);
    }

    /// From the preview or a failure back to the clip, deleting a voice that was made.
    public async Task Back()
    {
        cloneGeneration += 1;
        var pending = PendingVoice;
        Stage = new StageType.Choosing();
        if (pending is not null) await backend.Discard(pending.Id);
    }

    /// Save: the voice made, to be added to the settings. It is no longer deleted on close.
    public ClonedVoice? Finish()
    {
        if (PendingVoice is not { } voice) return null;
        saved = true;
        return voice;
    }

    /// Cancel or close: stops everything, and deletes a voice made but not saved.
    public async Task Cancel()
    {
        cloneGeneration += 1;
        StopPlayback();
        Recorder.Discard();
        var pending = saved ? null : PendingVoice;
        if (Stage is StageType.Cloning) Stage = new StageType.Choosing();
        if (pending is not null) await backend.Discard(pending.Id);
    }

    public ClonedVoice? PendingVoice => Stage is StageType.Preview preview ? preview.Voice : null;

    private static string Describe(Exception error) => $"The voice couldn't be made: {error.Message}";
}
