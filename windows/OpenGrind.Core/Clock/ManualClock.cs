namespace OpenGrind.Core;

/// An `IInterviewClock` whose time moves only when someone advances it.
///
/// Tests use it to drive the engine's timers (end of turn, silence nudges, phase budgets, time limits) without waiting in real
/// time; replay tools use it to feed a recorded session through the engine faster than real time. Sleepers whose deadline is
/// reached resume, in deadline order, when the clock is advanced past it.
public sealed class ManualClock : IInterviewClock
{
    private sealed class Sleeper(ulong id, double deadline, TaskCompletionSource completion)
    {
        public ulong Id { get; } = id;
        public double Deadline { get; } = deadline;
        public TaskCompletionSource Completion { get; } = completion;
    }

    private readonly Lock gate = new();
    private double now;
    private ulong nextID;
    private readonly List<Sleeper> sleepers = [];

    public ManualClock(double now = 0)
    {
        this.now = now;
    }

    public double Now
    {
        get { lock (gate) return now; }
    }

    /// Number of tasks currently suspended in `Sleep`.
    public int SleeperCount
    {
        get { lock (gate) return sleepers.Count; }
    }

    /// The earliest deadline anyone is waiting for, if any.
    public double? NextDeadline
    {
        get
        {
            lock (gate) return sleepers.Count == 0 ? null : sleepers.Min(s => s.Deadline);
        }
    }

    public async Task Sleep(double until, CancellationToken cancellationToken = default)
    {
        // Cancelled before it started: the task throws, deadline reached or not.
        cancellationToken.ThrowIfCancellationRequested();
        Sleeper sleeper;
        lock (gate)
        {
            if (until <= now) return;
            nextID += 1;
            // Asynchronous continuations: resuming a sleeper never runs the sleeper's code inside the caller of `Advance`.
            sleeper = new Sleeper(nextID, until, new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously));
            sleepers.Add(sleeper);
        }
        // The callback runs at once if the token was cancelled since the check above.
        using var registration = cancellationToken.Register(() =>
        {
            bool removed;
            lock (gate) removed = sleepers.Remove(sleeper);
            if (removed) sleeper.Completion.TrySetCanceled(cancellationToken);
        });
        await sleeper.Completion.Task;
    }

    /// Moves time forward by `by` seconds and resumes every sleeper that is now due.
    public void Advance(double by) => AdvanceTo(Now + by);

    /// Moves time forward to `time` (never backwards) and resumes every sleeper that is now due.
    public void AdvanceTo(double time)
    {
        List<Sleeper> due;
        lock (gate)
        {
            now = Math.Max(now, time);
            var current = now;
            due = sleepers.Where(s => s.Deadline <= current).OrderBy(s => s.Deadline).ToList();
            sleepers.RemoveAll(s => s.Deadline <= current);
        }
        foreach (var sleeper in due) sleeper.Completion.TrySetResult();
    }
}
