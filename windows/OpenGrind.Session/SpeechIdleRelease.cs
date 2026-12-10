namespace OpenGrind.Session;

/// When the speech models may go: `SpeechStack`'s clock for letting them go a while after the last voice session.
///
/// A voice interview's models hold about 1.4 GB on Windows (less on a Mac, where CoreML keeps them), and nothing needs them
/// between sessions. Anything that uses them takes a hold (`Hold()`): a session from its preparation to its end, a preload
/// while it loads. When the last hold goes, or something uses the models without one (`Touch()`: a voice sample, a
/// download), the release runs `Delay` later unless a hold or a touch comes first.
///
/// Windows' release disposes the models, so it runs inside the lock: a hold asked for while it runs waits for it, and no
/// hold ever sees a model being disposed under it.
public sealed class SpeechIdleRelease
{
    /// Long enough to read a report and start another session with the models warm; short enough that a person who has
    /// gone back to reading questions gets the memory back soon.
    public static readonly TimeSpan DefaultDelay = TimeSpan.FromSeconds(180);

    private readonly Lock gate = new();
    private int holds;
    /// Bumped by every hold and touch: a timer from before finds it changed and does nothing.
    private int generation;
    private CancellationTokenSource? timer;
    private Action? release;

    public TimeSpan Delay { get; }

    public SpeechIdleRelease(TimeSpan? after = null)
    {
        Delay = after ?? DefaultDelay;
    }

    /// What letting go does. Set once, by the owner.
    internal void SetRelease(Action release)
    {
        lock (gate) this.release = release;
    }

    /// Whether nothing holds the models now.
    public bool IsIdle
    {
        get { lock (gate) return holds == 0; }
    }

    /// Keeps the models until the hold is released.
    public SpeechHold Hold()
    {
        lock (gate)
        {
            holds += 1;
            generation += 1;
            timer?.Cancel();
            timer = null;
        }
        return new SpeechHold(LetGo);
    }

    /// The models were used without a hold: the release waits `Delay` from now.
    public void Touch()
    {
        lock (gate) Schedule();
    }

    private void LetGo()
    {
        lock (gate)
        {
            holds = Math.Max(0, holds - 1);
            Schedule();
        }
    }

    private void Schedule()
    {
        generation += 1;
        timer?.Cancel();
        timer = null;
        if (holds != 0) return;
        var scheduled = generation;
        var cancel = new CancellationTokenSource();
        timer = cancel;
        _ = Wait(scheduled, cancel.Token);
    }

    private async Task Wait(int scheduled, CancellationToken cancellationToken)
    {
        try { await Task.Delay(Delay, cancellationToken).ConfigureAwait(false); }
        catch (OperationCanceledException) { return; }
        Fire(scheduled);
    }

    private void Fire(int scheduled)
    {
        lock (gate)
        {
            if (generation != scheduled || holds != 0) return;
            timer = null;
            try { release?.Invoke(); } catch { }
        }
    }
}

/// One user of the speech models (`SpeechIdleRelease.Hold()`). Released once, by `Release()`.
public sealed class SpeechHold
{
    private Action? onRelease;

    internal SpeechHold(Action onRelease)
    {
        this.onRelease = onRelease;
    }

    public void Release() => Interlocked.Exchange(ref onRelease, null)?.Invoke();
}
