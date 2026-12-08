using System.Threading.Channels;

namespace OpenGrind.Core;

/// What Swift's `actor` gives the interview engine: one piece of its code runs at a time, and only an `await` lets another in.
///
/// The engine's code all runs on one exclusive scheduler. A call from outside it (`Run`) is queued there; a call from inside it
/// runs at once, in the caller, as a call to one's own method does in Swift. After an `await` the continuation is queued on the
/// same scheduler (`await` returns to `TaskScheduler.Current`), so state is only ever touched by one piece at a time, and, as in
/// an actor, whatever else is queued may have run in between: the code re-checks what it read before the `await`.
///
/// A Swift `Task { ... }` made inside the actor is `Spawn`; `Task.detached` is `Task.Run`, which runs off the scheduler.
internal sealed class EngineActor
{
    private readonly TaskScheduler scheduler = new ConcurrentExclusiveSchedulerPair().ExclusiveScheduler;

    /// The caller is running on the engine's scheduler.
    public bool IsOnActor => TaskScheduler.Current == scheduler;

    /// Runs `work` inside the actor and completes when it has run. From inside, it runs at once.
    public Task Run(Action work)
    {
        if (IsOnActor) { work(); return Task.CompletedTask; }
        return Task.Factory.StartNew(work, CancellationToken.None, TaskCreationOptions.DenyChildAttach, scheduler);
    }

    public Task<T> Run<T>(Func<T> work)
    {
        if (IsOnActor) return Task.FromResult(work());
        return Task.Factory.StartNew(work, CancellationToken.None, TaskCreationOptions.DenyChildAttach, scheduler);
    }

    /// An `async` body: from inside it starts at once and runs to its first `await`; the awaits come back to the scheduler.
    public Task Run(Func<Task> work)
    {
        if (IsOnActor) return work();
        return Task.Factory.StartNew(work, CancellationToken.None, TaskCreationOptions.DenyChildAttach, scheduler).Unwrap();
    }

    public Task<T> Run<T>(Func<Task<T>> work)
    {
        if (IsOnActor) return work();
        return Task.Factory.StartNew(work, CancellationToken.None, TaskCreationOptions.DenyChildAttach, scheduler).Unwrap();
    }

    /// Swift's `Task { ... }` inside the actor: starts later, on the scheduler, after the code that made it gives way. The
    /// token is the task's own: `EngineTask.Cancel()` is Swift's `task.cancel()`, and the body reads `token.IsCancellationRequested`
    /// where Swift reads `Task.isCancelled`.
    public EngineTask Spawn(Func<CancellationToken, Task> work)
    {
        var cts = new CancellationTokenSource();
        var task = Task.Factory.StartNew(() => work(cts.Token), CancellationToken.None, TaskCreationOptions.DenyChildAttach, scheduler).Unwrap();
        return new EngineTask(task, cts);
    }

    public EngineTask Spawn(Func<Task> work) => Spawn(_ => work());

    /// A `Task` whose work is one synchronous piece.
    public EngineTask Spawn(Action work) => Spawn(_ => { work(); return Task.CompletedTask; });
}

/// Swift's `Task<Void, Never>`: a handle to work that can be cancelled and waited for. Its failure is swallowed, as `Never` says
/// it has none: `Value` completes when the work ends, however it ends.
internal sealed class EngineTask
{
    private readonly CancellationTokenSource cts;
    private readonly Task work;

    public EngineTask(Task work, CancellationTokenSource cts)
    {
        this.work = work; this.cts = cts;
        Value = Swallow(work);
    }

    /// `await task.value`.
    public Task Value { get; }

    public bool IsCancelled => cts.IsCancellationRequested;

    /// `task.cancel()`.
    public void Cancel()
    {
        try { cts.Cancel(); } catch (ObjectDisposedException) { }
    }

    private static async Task Swallow(Task task)
    {
        try { await task.ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing); } catch { }
    }
}

/// Swift's `AsyncStream` made with `makeStream`: values go in with `Yield`, come out as an `IAsyncEnumerable` that ends after
/// `Finish`. `bufferingNewest(1)` is `Newest(1)`; no policy is unbounded. One consumer.
internal sealed class AsyncStreamSource<T>
{
    private readonly Channel<T> channel;

    private AsyncStreamSource(Channel<T> channel) { this.channel = channel; }

    /// Unbounded: nothing is dropped.
    public static AsyncStreamSource<T> Unbounded() =>
        new(Channel.CreateUnbounded<T>(new UnboundedChannelOptions { SingleReader = true }));

    /// `bufferingPolicy: .bufferingNewest(count)`: a slow reader skips the older values.
    public static AsyncStreamSource<T> Newest(int count) =>
        new(Channel.CreateBounded<T>(new BoundedChannelOptions(count) { FullMode = BoundedChannelFullMode.DropOldest, SingleReader = true }));

    public void Yield(T value) => channel.Writer.TryWrite(value);

    /// `continuation.finish()`.
    public void Finish() => channel.Writer.TryComplete();

    public IAsyncEnumerable<T> Stream => Read(CancellationToken.None);

    public IAsyncEnumerable<T> StreamUntil(CancellationToken token) => Read(token);

    /// Not `ReadAllAsync`: its wait goes through the thread pool before it comes back to the reader's scheduler, so a value yielded
    /// before the clock moves reached the engine after the tick it caused. This wait returns to the reader's scheduler straight from
    /// `Yield`, in the order things happened, as an actor's stream does.
    private async IAsyncEnumerable<T> Read([System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken token = default)
    {
        while (await channel.Reader.WaitToReadAsync(token))
            while (channel.Reader.TryRead(out var value)) yield return value;
    }
}
