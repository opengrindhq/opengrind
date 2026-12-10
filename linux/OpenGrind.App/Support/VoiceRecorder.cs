using OpenGrind.Session;
using OpenGrind.Speech;

namespace OpenGrind.App;

/// Microphone permission as voice mode handles it on Linux.
public static class MicrophonePermission
{
    public const string DeniedMessage = "OpenGrind isn't allowed to use the microphone. Check your system sound settings.";
    public const string RefusedMessage = "Microphone access was refused.";

    public static async Task<string?> Problem(MicrophoneAuthorization? authorization = null, Func<Task<bool>>? request = null)
    {
        switch (authorization ?? SpeechStack.MicrophoneAuthorizationNow)
        {
            case MicrophoneAuthorization.Authorized: return null;
            case MicrophoneAuthorization.NotDetermined: return await (request ?? SpeechStack.RequestMicrophoneAccess)() ? null : RefusedMessage;
            default: return DeniedMessage;
        }
    }
}

/// Where a recording's samples come from: the microphone, or a stand-in in tests and the demo.
public interface IVoiceRecordingInput
{
    Task Start(Action<float[], double> receive, Action<string> onProblem);
    void Stop();
}

/// "Record" in Add a voice on Linux: up to 10 s from `MicrophoneRecordingInput` (PipeWire/PulseAudio raw tap),
/// checked against `VoiceClip` cloning requirements.
public sealed class VoiceRecorder : Observable
{
    public enum PhaseType { Idle, Asking, Recording, Recorded, Failed }

    public sealed record Environment
    {
        public Func<MicrophoneAuthorization> Authorization { get; set; }
        public Func<Task<bool>> RequestAccess { get; set; }
        public Func<IVoiceRecordingInput> MakeInput { get; set; }

        public Environment(Func<MicrophoneAuthorization> authorization, Func<Task<bool>> requestAccess, Func<IVoiceRecordingInput> makeInput)
        {
            Authorization = authorization;
            RequestAccess = requestAccess;
            MakeInput = makeInput;
        }

        public static Environment Microphone => new(
            authorization: () => SpeechStack.MicrophoneAuthorizationNow,
            requestAccess: () => SpeechStack.RequestMicrophoneAccess(),
            makeInput: () => new MicrophoneRecordingInput());

        public static Environment Demo => new(
            authorization: () => MicrophoneAuthorization.Authorized,
            requestAccess: () => Task.FromResult(true),
            makeInput: () => new SyntheticRecordingInput());
    }

    private PhaseType phase = PhaseType.Idle;
    public PhaseType Phase { get => phase; private set => Set(ref phase, value); }
    private double elapsed;
    public double Elapsed { get => elapsed; private set => Set(ref elapsed, value); }
    private double level;
    public double Level { get => level; private set => Set(ref level, value); }
    private string? problem;
    public string? Problem { get => problem; private set => Set(ref problem, value); }
    private float[]? recording;
    public float[]? Recording { get => recording; private set => Set(ref recording, value); }
    public double Limit { get; } = VoiceClip.MaximumSeconds;
    public const double SilenceTimeout = 5;

    public double Remaining => Math.Max(0, Limit - Elapsed);
    public bool IsUsable => Phase == PhaseType.Recorded && Recording is not null;

    private readonly Environment environment;
    private readonly MainActor main = new();
    private IVoiceRecordingInput? input;
    private RecordingSink? sink;
    private int generation;
    private DateTime lastBlockAt = DateTime.UtcNow;
    private CancellationTokenSource? watchdog;

    public VoiceRecorder(Environment environment)
    {
        this.environment = environment;
    }

    public async Task Record()
    {
        if (Phase is PhaseType.Asking or PhaseType.Recording) return;
        this.generation += 1;
        var generation = this.generation;
        Problem = null;
        Recording = null;
        Elapsed = 0;
        Level = 0;
        Phase = PhaseType.Asking;
        if (await MicrophonePermission.Problem(environment.Authorization(), environment.RequestAccess) is { } refusal)
        {
            if (generation != this.generation) return;
            Fail(refusal);
            return;
        }
        if (generation != this.generation || Phase != PhaseType.Asking) return;
        var sink = new RecordingSink();
        var input = environment.MakeInput();
        this.input = input;
        try
        {
            await input.Start(
                (block, rate) =>
                {
                    var total = sink.Append(block, rate);
                    var rms = MicrophoneLevelMeter.Rms(block);
                    main.Post(() => Received(total, rms, generation));
                },
                message => main.Post(() => Lost(message, generation)));
        }
        catch (Exception error)
        {
            if (generation != this.generation) return;
            Fail($"The microphone couldn't start: {error.Message}");
            return;
        }
        if (generation != this.generation || Phase != PhaseType.Asking)
        {
            input.Stop();
            return;
        }
        this.sink = sink;
        Phase = PhaseType.Recording;
        lastBlockAt = DateTime.UtcNow;
        var cancel = new CancellationTokenSource();
        watchdog = cancel;
        _ = Watch(generation, cancel.Token);
    }

    private async Task Watch(int generation, CancellationToken token)
    {
        try
        {
            while (!token.IsCancellationRequested)
            {
                await Task.Delay(TimeSpan.FromMilliseconds(500), token);
                if (generation != this.generation || Phase != PhaseType.Recording) return;
                if ((DateTime.UtcNow - lastBlockAt).TotalSeconds > SilenceTimeout)
                {
                    Lost("The microphone stopped sending sound. Check your system sound input, then record again.", generation);
                    return;
                }
            }
        }
        catch (OperationCanceledException) { }
    }

    private void Lost(string message, int generation)
    {
        if (generation != this.generation || Phase != PhaseType.Recording) return;
        Stop();
        if (Phase != PhaseType.Recorded) Problem = message;
    }

    public void Stop()
    {
        if (Phase != PhaseType.Recording || sink is not { } active)
        {
            if (Phase == PhaseType.Asking) Discard();
            return;
        }
        watchdog?.Cancel();
        watchdog = null;
        input?.Stop();
        input = null;
        sink = null;
        Level = 0;
        var (samples, rate) = active.Take();
        if (rate <= 0)
        {
            Fail(new VoiceClip.ProblemType.Silent().Message);
            return;
        }
        var kept = samples.Take((int)(Limit * rate)).ToArray();
        var audio = StreamingResampler.Resample(kept, rate, VoiceClip.SampleRate);
        Recording = audio;
        Elapsed = audio.Length / VoiceClip.SampleRate;
        if (VoiceClip.Problem(audio) is { } problem) Fail(problem.Message);
        else Phase = PhaseType.Recorded;
    }

    public void Discard()
    {
        generation += 1;
        watchdog?.Cancel();
        watchdog = null;
        input?.Stop();
        input = null;
        sink = null;
        Phase = PhaseType.Idle;
        Recording = null;
        Problem = null;
        Elapsed = 0;
        Level = 0;
    }

    private void Fail(string message)
    {
        watchdog?.Cancel();
        watchdog = null;
        input?.Stop();
        input = null;
        sink = null;
        Level = 0;
        Problem = message;
        Phase = PhaseType.Failed;
    }

    private void Received((int Samples, double Rate) total, float rms, int generation)
    {
        if (generation != this.generation || Phase != PhaseType.Recording || total.Rate <= 0) return;
        lastBlockAt = DateTime.UtcNow;
        var seconds = total.Samples / total.Rate;
        Elapsed = Math.Max(Elapsed, Math.Min(Limit, seconds));
        Level = MicrophoneLevelMeter.Smoothed(Level, MicrophoneLevelMeter.NormalizedLevel(rms));
        if (seconds >= Limit) Stop();
    }
}

public sealed class RecordingSink
{
    private readonly Lock gate = new();
    private List<float> samples = [];
    private double rate;

    public (int Samples, double Rate) Append(float[] block, double sampleRate)
    {
        lock (gate)
        {
            if (rate > 0 && rate != sampleRate && samples.Count > 0) samples = [.. StreamingResampler.Resample([.. samples], rate, sampleRate)];
            rate = sampleRate;
            samples.AddRange(block);
            return (samples.Count, rate);
        }
    }

    public (float[] Samples, double Rate) Take()
    {
        lock (gate)
        {
            var taken = (samples.ToArray(), rate);
            samples = [];
            return taken;
        }
    }
}

public sealed class SyntheticRecordingInput : IVoiceRecordingInput
{
    private CancellationTokenSource? task;

    public Task Start(Action<float[], double> receive, Action<string> onProblem)
    {
        var rate = VoiceClip.SampleRate;
        var cancel = new CancellationTokenSource();
        task = cancel;
        _ = Task.Run(async () =>
        {
            var offset = 0;
            var block = (int)(rate / 10);
            try
            {
                while (!cancel.IsCancellationRequested)
                {
                    receive(DemoSpeech.Samples(block, offset, rate), rate);
                    offset += block;
                    await Task.Delay(TimeSpan.FromMilliseconds(100), cancel.Token);
                }
            }
            catch (OperationCanceledException) { }
        });
        return Task.CompletedTask;
    }

    public void Stop()
    {
        task?.Cancel();
        task = null;
    }
}

public static class DemoSpeech
{
    public static float[] Samples(double seconds, double sampleRate = VoiceClip.SampleRate) => Samples((int)(seconds * sampleRate), 0, sampleRate);

    public static float[] Samples(int count, int @from, double sampleRate)
    {
        var samples = new float[count];
        for (var index = 0; index < count; index++)
        {
            var t = (@from + index) / sampleRate;
            var word = t % 1.15;
            var syllable = word % 0.2;
            var voiced = word < 0.8 && syllable < 0.16;
            if (!voiced)
            {
                samples[index] = (float)(Math.Sin(t * 9_000) * 0.002);
                continue;
            }
            var envelope = Math.Sin(Math.PI * syllable / 0.16);
            var pitch = 150 + 25 * Math.Sin(t * 1.7);
            var phase = 2 * Math.PI * pitch * t;
            var buzz = Math.Sin(phase) + 0.5 * Math.Sin(2 * phase) + 0.25 * Math.Sin(3 * phase);
            samples[index] = (float)(0.18 * envelope * buzz);
        }
        return samples;
    }
}
