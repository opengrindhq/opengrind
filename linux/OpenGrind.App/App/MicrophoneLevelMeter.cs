using OpenGrind.Speech;

namespace OpenGrind.App;

/// The "say something" level meter on the first-run and setup screens on Linux.
/// Uses `MicrophoneTapFactory.Create()` (raw `LinuxMicrophoneTap` without AEC/NS) and opens the mic only on `Start()`.
public sealed class MicrophoneLevelMeter : Observable
{
    private double level;
    public double Level { get => level; private set => Set(ref level, value); }
    private bool isRunning;
    public bool IsRunning { get => isRunning; private set => Set(ref isRunning, value); }
    private string? problem;
    public string? Problem { get => problem; private set => Set(ref problem, value); }

    private IMicrophoneTap? microphone;
    private readonly MainActor main = new();
    private int generation;

    public async Task Start()
    {
        if (IsRunning || microphone is not null) return;
        this.generation += 1;
        var generation = this.generation;
        Problem = null;
        if (await MicrophonePermission.Problem() is { } refusal)
        {
            Problem = refusal;
            return;
        }
        if (generation != this.generation) return;
        var tap = MicrophoneTapFactory.Create();
        microphone = tap;
        try
        {
            await Task.Run(() => tap.Start(
                (block, _) =>
                {
                    var rms = Rms(block);
                    main.Post(() => Receive(rms));
                },
                message => main.Post(() => Lost(message, generation))));
        }
        catch (Exception error)
        {
            if (generation != this.generation) return;
            microphone = null;
            tap.Dispose();
            Problem = $"The microphone couldn't start: {error.Message}";
            return;
        }
        if (generation != this.generation)
        {
            tap.Dispose();
            return;
        }
        IsRunning = true;
    }

    public void Stop()
    {
        generation += 1;
        microphone?.Dispose();
        microphone = null;
        IsRunning = false;
        Level = 0;
    }

    private void Lost(string message, int generation)
    {
        if (generation != this.generation) return;
        Stop();
        Problem = message;
    }

    private void Receive(float rms)
    {
        if (!IsRunning) return;
        Level = Smoothed(Level, NormalizedLevel(rms));
    }

    public static float Rms(float[] block)
    {
        if (block.Length == 0) return 0;
        float sum = 0;
        foreach (var sample in block) sum += sample * sample;
        return MathF.Sqrt(sum / block.Length);
    }

    public static double NormalizedLevel(float rms)
    {
        var db = 20 * Math.Log10(Math.Max(rms, 1e-7));
        return Math.Min(1, Math.Max(0, (db + 60) / 48));
    }

    public static double Smoothed(double previous, double @new) => @new >= previous ? @new : Math.Max(@new, previous * 0.8);
}
