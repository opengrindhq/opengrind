using OpenGrind.Core;

namespace OpenGrind.LLM;

/// A `ChatModel` that plays back scripted responses, for engine tests and CLI dry runs.
///
/// It streams like a real model: `.FirstByte` after a simulated first-token delay, the
/// text in word-sized deltas at a simulated pace, then `.Completed`. Every request it
/// receives is recorded, so tests can assert on what the talker or thinker sent.
public sealed class ScriptedChatModel : IChatModel
{
    /// One scripted reply.
    public sealed record Response
    {
        public string Text { get; set; }
        public ChatCompletion.StopReasonType StopReason { get; set; }
        public Usage Usage { get; set; }
        /// Defaults to one text block holding `text`.
        public List<JSONValue>? RawContent { get; set; }
        /// Thrown instead of answering, after the first-token delay.
        public Exception? Error { get; set; }
        /// Overrides the model's pacing for this reply.
        public Pacing? Pacing { get; set; }

        public Response(
            string text, ChatCompletion.StopReasonType stopReason = ChatCompletion.StopReasonType.EndTurn, Usage? usage = null,
            List<JSONValue>? rawContent = null, Pacing? pacing = null)
        {
            Text = text; StopReason = stopReason; Usage = usage ?? new Usage();
            RawContent = rawContent; Pacing = pacing;
        }

        /// A reply that fails with `error`.
        public static Response Failure(Exception error, Pacing? pacing = null) => new("", pacing: pacing) { Error = error };
    }

    /// Simulated timing.
    public sealed record Pacing
    {
        /// From the request to the first byte and first token.
        public TimeSpan FirstTokenDelay { get; set; }
        /// Between consecutive text deltas.
        public TimeSpan PerTokenDelay { get; set; }

        public Pacing(TimeSpan firstTokenDelay, TimeSpan perTokenDelay)
        {
            FirstTokenDelay = firstTokenDelay; PerTokenDelay = perTokenDelay;
        }

        public static readonly Pacing Instant = new(TimeSpan.Zero, TimeSpan.Zero);
        /// Roughly a fast cloud model: 400 ms to first token, ~100 tokens per second.
        public static readonly Pacing Realistic = new(TimeSpan.FromMilliseconds(400), TimeSpan.FromMilliseconds(10));
    }

    /// Where replies come from.
    public abstract record Script
    {
        private Script() { }

        /// Replies in order, whatever the request.
        public sealed record Sequence(List<Response> Value) : Script;
        /// A separate queue per purpose, so talker and thinker calls can interleave freely.
        public sealed record ByPurpose(Dictionary<ChatRequest.PurposeType, List<Response>> Value) : Script;
        /// Computed from the request and its 0-based index among all requests.
        public sealed record Handler(Func<ChatRequest, int, Task<Response>> Value) : Script;
    }

    /// What to do when a queue runs dry.
    public enum Exhaustion
    {
        /// Fail the request with `ScriptError.Exhausted`.
        Fail,
        /// Keep answering with the queue's last reply.
        RepeatLast,
    }

    public abstract class ScriptError : Exception
    {
        private ScriptError(string message) : base(message) { }

        public sealed class Exhausted(ChatRequest.PurposeType purpose)
            : ScriptError($"The scripted {RawEnum.Of(purpose)} model ran out of replies.")
        {
            public ChatRequest.PurposeType Purpose { get; } = purpose;
            public override bool Equals(object? obj) => obj is Exhausted o && o.Purpose == Purpose;
            public override int GetHashCode() => Purpose.GetHashCode();
        }
    }

    private readonly Lock gate = new();
    private readonly List<ChatRequest> requestList = [];
    private readonly List<Response> sequence = [];
    private readonly Dictionary<ChatRequest.PurposeType, List<Response>> byPurpose = [];
    /// Swift's `lastServed` is keyed by an optional purpose: nil for a sequence.
    private readonly Dictionary<ChatRequest.PurposeType, Response> lastServedByPurpose = [];
    private Response? lastServedOfSequence;

    public string ProviderName { get; }
    /// What `AcceptsImages(model)` answers for every model: false, as for a local server, unless
    /// a test wants the pictures.
    public bool SeesImages { get; }
    private readonly Pacing pacing;
    private readonly Exhaustion exhaustion;
    private readonly Func<ChatRequest, int, Task<Response>>? handler;

    public ScriptedChatModel(
        Script script, Pacing? pacing = null, Exhaustion exhaustion = Exhaustion.Fail, string providerName = "scripted",
        bool seesImages = false)
    {
        ProviderName = providerName;
        SeesImages = seesImages;
        this.pacing = pacing ?? Pacing.Instant;
        this.exhaustion = exhaustion;
        switch (script)
        {
            case Script.Sequence s: sequence.AddRange(s.Value); break;
            case Script.ByPurpose p:
                foreach (var (purpose, queue) in p.Value) byPurpose[purpose] = [.. queue];
                break;
            case Script.Handler h: handler = h.Value; break;
        }
    }

    /// Replies in order.
    public ScriptedChatModel(params string[] texts) : this(new Script.Sequence(texts.Select(t => new Response(t)).ToList()), Pacing.Instant) { }

    /// Replies in order, at `pacing`.
    public ScriptedChatModel(Pacing pacing, params string[] texts) : this(new Script.Sequence(texts.Select(t => new Response(t)).ToList()), pacing) { }

    public bool AcceptsImages(string model) => SeesImages;

    /// Every request received so far, in arrival order.
    public List<ChatRequest> Requests
    {
        get
        {
            lock (gate) return [.. requestList];
        }
    }

    public IAsyncEnumerable<ChatEvent> Stream(ChatRequest request)
    {
        // Recorded and dequeued synchronously, so the order of `Stream` calls is the order
        // of the script even when the streams are consumed concurrently.
        int index;
        Response? scripted = null;
        ScriptError? scriptError = null;
        lock (gate)
        {
            requestList.Add(request);
            index = requestList.Count - 1;
            if (handler is null) (scripted, scriptError) = Dequeue(request.Purpose);
        }
        return ChatStream.Run(async (continuation, cancellationToken) =>
        {
            Response response;
            if (scriptError is not null) throw scriptError;
            if (scripted is not null) response = scripted;
            else response = await handler!(request, index);
            await Play(response, request, continuation, cancellationToken);
        });
    }

    private (Response?, ScriptError?) Dequeue(ChatRequest.PurposeType purpose)
    {
        var usesPurpose = byPurpose.Count > 0;
        Response? next = null;
        if (usesPurpose)
        {
            if (byPurpose.TryGetValue(purpose, out var queue) && queue.Count > 0)
            {
                next = queue[0];
                queue.RemoveAt(0);
            }
        }
        else if (sequence.Count > 0)
        {
            next = sequence[0];
            sequence.RemoveAt(0);
        }
        if (next is not null)
        {
            if (usesPurpose) lastServedByPurpose[purpose] = next;
            else lastServedOfSequence = next;
            return (next, null);
        }
        if (exhaustion == Exhaustion.RepeatLast)
        {
            var last = usesPurpose ? lastServedByPurpose.GetValueOrDefault(purpose) : lastServedOfSequence;
            if (last is not null) return (last, null);
        }
        return (null, new ScriptError.Exhausted(purpose));
    }

    private async Task Play(Response response, ChatRequest request, ChatContinuation continuation, CancellationToken cancellationToken)
    {
        var pacing = response.Pacing ?? this.pacing;
        var clock = new Stopwatch();
        if (pacing.FirstTokenDelay > TimeSpan.Zero) await SleepAtLeast(pacing.FirstTokenDelay, cancellationToken);
        if (response.Error is { } error) throw error;
        continuation.Yield(new ChatEvent.FirstByte(clock.Elapsed));
        double? timeToFirstToken = null;
        var tokens = Tokens(response.Text);
        for (var i = 0; i < tokens.Count; i++)
        {
            if (i > 0 && pacing.PerTokenDelay > TimeSpan.Zero) await SleepAtLeast(pacing.PerTokenDelay, cancellationToken);
            cancellationToken.ThrowIfCancellationRequested();
            timeToFirstToken ??= clock.Elapsed;
            continuation.Yield(new ChatEvent.TextDelta(tokens[i]));
        }
        continuation.Yield(new ChatEvent.Completed(new ChatCompletion(
            response.Text, response.StopReason, response.Usage, totalTime: clock.Elapsed, model: request.Model,
            rawContent: response.RawContent ?? (response.Text.Length == 0 ? [] : [new Dictionary<string, JSONValue> { ["type"] = "text", ["text"] = response.Text }]),
            timeToFirstToken: timeToFirstToken)));
    }

    /// Task.Delay can fire a hair before the span has passed on a stopwatch; a pacing is a floor (Swift's `Task.sleep` is too).
    private static async Task SleepAtLeast(TimeSpan span, CancellationToken cancellationToken)
    {
        var start = System.Diagnostics.Stopwatch.GetTimestamp();
        while (true)
        {
            var remaining = span - System.Diagnostics.Stopwatch.GetElapsedTime(start);
            if (remaining <= TimeSpan.Zero) return;
            await Task.Delay(remaining < TimeSpan.FromMilliseconds(1) ? TimeSpan.FromMilliseconds(1) : remaining, cancellationToken);
        }
    }

    /// Word-sized pieces with their trailing whitespace, so the deltas join back to the
    /// exact text and a sentence segmenter downstream sees realistic boundaries.
    internal static List<string> Tokens(string text)
    {
        var tokens = new List<string>();
        var current = new System.Text.StringBuilder();
        var lastIsWhitespace = false;
        foreach (var character in TextElements.Of(text))
        {
            var isWhitespace = TextElements.IsWhitespace(character);
            if (!isWhitespace && current.Length > 0 && lastIsWhitespace)
            {
                tokens.Add(current.ToString());
                current.Clear();
            }
            current.Append(character);
            lastIsWhitespace = isWhitespace;
        }
        if (current.Length > 0) tokens.Add(current.ToString());
        return tokens;
    }
}
