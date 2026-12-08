using System.Diagnostics;
using OpenGrind.Core;

namespace OpenGrind.Speech;

/// The ears fed from files or injected samples instead of a microphone: the same pipeline, models and events as `LocalSpeechInput`. Used by
/// tests, the bench, and the VM runs where Windows has no microphone to speak into: a recorded or synthesised answer is "spoken" into the
/// interview with `Inject`.
///
/// Audio is fed in 20 ms blocks. Between injections the input is either silent (`Unpaced`: time stands still until more audio arrives) or
/// keeps feeding silence in real time, the way a quiet room would.
public sealed class FileSpeechInput : ISpeechInput, IDisposable
{
    public enum PaceKind { Unpaced, RealTime }

    private readonly EventStream<SpeechInputEvent> stream = new();
    public IAsyncEnumerable<SpeechInputEvent> Events => stream.Stream;
    private readonly SpeechPipeline pipeline;
    private readonly PaceKind pace;
    private readonly IInterviewClock? clock;
    private readonly double origin;
    private const int BlockSamples = 320;
    public bool MeasuresRoom { get; }

    private readonly Lock gate = new();
    private readonly Queue<float> queued = new();
    private long fed;
    private int blocksSinceDrain;
    private bool running;
    private CancellationTokenSource? cancel;
    private TaskCompletionSource wake = new(TaskCreationOptions.RunContinuationsAsynchronously);
    private readonly List<TaskCompletionSource> idleWaiters = [];
    private int eventsSent;

    /// `configuration` defaults to inline pause analysis, so results don't depend on how fast this machine runs the models. `clock`, when
    /// set, gives the event times (use with `RealTime` and the engine's clock); otherwise they are audio time starting at `origin`.
    public FileSpeechInput(SpeechModels models, PipelineConfiguration? configuration = null, PaceKind pace = PaceKind.Unpaced,
        IInterviewClock? clock = null, double origin = 0)
    {
        configuration ??= PipelineConfiguration.FileInput;
        pipeline = new SpeechPipeline(models, configuration, @event =>
        {
            Interlocked.Increment(ref eventsSent);
            stream.Yield(@event);
        });
        MeasuresRoom = configuration.RoomMeasurement is not null;
        this.pace = pace;
        this.clock = clock;
        this.origin = origin;
    }

    /// How many events have been put on `Events` so far.
    public int EventsSent => Volatile.Read(ref eventsSent);

    /// Seconds of audio fed so far.
    public double ElapsedAudio => Interlocked.Read(ref fed) / 16_000.0;

    // Feeding

    /// Queues 16 kHz mono samples to be "heard" after whatever is already queued.
    public void Inject(float[] samples)
    {
        lock (gate)
        {
            foreach (var s in samples) queued.Enqueue(s);
            wake.TrySetResult();
        }
    }

    /// Queues `seconds` of silence.
    public void InjectSilence(double seconds) => Inject(new float[(int)(seconds * 16_000)]);

    /// Returns when everything queued has been fed and processed (including pause analysis).
    public async Task WaitUntilIdle()
    {
        Task? idle = null;
        lock (gate)
        {
            if (queued.Count > 0)
            {
                var waiter = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
                idleWaiters.Add(waiter);
                idle = waiter.Task;
            }
        }
        if (idle is not null) await idle.ConfigureAwait(false);
        await pipeline.Drain().ConfigureAwait(false);
    }

    // ISpeechInput

    public Task Start()
    {
        lock (gate)
        {
            if (running) return Task.CompletedTask;
            running = true;
            cancel = new CancellationTokenSource();
        }
        var token = cancel!.Token;
        _ = Task.Run(() => FeedLoop(token));
        return Task.CompletedTask;
    }

    public Task Stop()
    {
        lock (gate)
        {
            running = false;
            cancel?.Cancel();
            wake.TrySetResult();
        }
        ResumeIdleWaiters();
        return Task.CompletedTask;
    }

    public Task CommitTurn() { pipeline.CommitTurn(); return Task.CompletedTask; }
    public Task EndSpeech() { pipeline.EndSpeech(); return Task.CompletedTask; }
    public Task SetInterviewerSpeaking(bool speaking) { pipeline.SetInterviewerSpeaking(speaking); return Task.CompletedTask; }
    public Task SetVocabulary(List<string> terms) { pipeline.SetVocabulary(terms); return Task.CompletedTask; }

    private async Task FeedLoop(CancellationToken token)
    {
        var wallStart = Stopwatch.GetTimestamp();
        var startFed = Interlocked.Read(ref fed);
        while (!token.IsCancellationRequested)
        {
            float[] block;
            Task? waiting = null;
            lock (gate)
            {
                if (queued.Count > 0)
                {
                    block = new float[Math.Min(BlockSamples, queued.Count)];
                    for (var i = 0; i < block.Length; i++) block[i] = queued.Dequeue();
                }
                else if (pace == PaceKind.Unpaced)
                {
                    wake = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
                    waiting = wake.Task;
                    block = [];
                }
                else block = new float[BlockSamples];
            }
            if (waiting is not null)
            {
                ResumeIdleWaiters();
                try { await waiting.WaitAsync(token).ConfigureAwait(false); } catch (OperationCanceledException) { return; }
                continue;
            }
            var total = Interlocked.Add(ref fed, block.Length);
            var captured = clock?.Now ?? origin + total / 16_000.0;
            pipeline.Ingest(block, captured);
            bool empty;
            lock (gate) empty = queued.Count == 0;
            if (empty) ResumeIdleWaiters();

            if (pace == PaceKind.RealTime)
            {
                var due = (total - startFed) / 16_000.0;
                var wait = due - Stopwatch.GetElapsedTime(wallStart).TotalSeconds;
                if (wait > 0) try { await Task.Delay(TimeSpan.FromSeconds(wait), token).ConfigureAwait(false); } catch (OperationCanceledException) { return; }
            }
            else if (++blocksSinceDrain == 50)
            {
                // Keep the pipeline's queue short so memory stays flat on long files.
                blocksSinceDrain = 0;
                await pipeline.Drain().ConfigureAwait(false);
            }
        }
    }

    private void ResumeIdleWaiters()
    {
        List<TaskCompletionSource> waiters;
        lock (gate)
        {
            waiters = [.. idleWaiters];
            idleWaiters.Clear();
        }
        foreach (var waiter in waiters) waiter.TrySetResult();
    }

    public void Dispose()
    {
        _ = Stop();
        pipeline.Dispose();
        stream.Finish();
    }
}
