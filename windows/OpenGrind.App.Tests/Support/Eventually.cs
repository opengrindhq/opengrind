namespace OpenGrind.App.Tests;

/// Waits for what a test is looking for, as the Mac's `eventually` does. The limit is not a budget: a healthy run never comes near it, on a
/// busy machine too (docs/mac/testing.md), so a test waits for the thing itself and never passes a shorter deadline.
public static class Wait
{
    public static readonly TimeSpan Limit = TimeSpan.FromSeconds(240);

    public static async Task Eventually(Func<bool> condition, string what = "the condition")
    {
        var deadline = DateTime.UtcNow + Limit;
        while (!condition())
        {
            if (DateTime.UtcNow > deadline) throw new TimeoutException($"Waited for {what} and it never came.");
            await Task.Delay(10);
        }
    }

    /// A moment in which nothing should happen: the quiet that a test checks after an event it expects not to bring anything back.
    public static Task Quiet(int milliseconds) => Task.Delay(milliseconds);
}

/// Suspends callers until opened; open for good after that.
public sealed class Gate
{
    private readonly TaskCompletionSource opened = new(TaskCreationOptions.RunContinuationsAsynchronously);

    public Task Wait(CancellationToken cancellationToken = default) => opened.Task.WaitAsync(cancellationToken);

    public void Open() => opened.TrySetResult();
}

/// A count that any thread may add to.
public sealed class Count
{
    private int count;
    public void Add() => Interlocked.Increment(ref count);
    public int Value => Volatile.Read(ref count);
}
