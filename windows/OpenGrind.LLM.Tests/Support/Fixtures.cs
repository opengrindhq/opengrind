using OpenGrind.Core;

namespace OpenGrind.LLM.Tests;

/// Text with the JSON written the short way: `'` stands for `"` and `$0`, `$1`... for the arguments, which go in as they are.
/// (A C# raw string can't hold JSON that ends in `}}}` and interpolates.)
internal static class Tpl
{
    public static string J(string template, params object[] args)
    {
        var text = template.Replace('\'', '"');
        return System.Text.RegularExpressions.Regex.Replace(
            text, @"\$(\d)", match => Convert.ToString(args[match.Groups[1].Value[0] - '0'], System.Globalization.CultureInfo.InvariantCulture)!);
    }
}

/// Builders for Messages API event streams in the documented SSE format.
internal static class ClaudeSSE
{
    public static string Event(string name, string json) => $"event: {name}\ndata: {json}\n\n";

    public static string Quoted(string s) => ((JSONValue)s).CompactText;

    public static string MessageStart(string model = "claude-haiku-5-5", int input = 12, int cacheRead = 0, int cacheWrite = 0) =>
        Event("message_start", Tpl.J(
            "{'type':'message_start','message':{'id':'msg_01','type':'message','role':'assistant','model':'$0'," +
            "'content':[],'stop_reason':null,'stop_sequence':null,'usage':{'input_tokens':$1," +
            "'cache_creation_input_tokens':$2,'cache_read_input_tokens':$3,'output_tokens':1}}}", model, input, cacheWrite, cacheRead));

    public static string TextBlock(int index, List<string> pieces)
    {
        var s = Event("content_block_start", Tpl.J("{'type':'content_block_start','index':$0,'content_block':{'type':'text','text':''}}", index));
        foreach (var piece in pieces)
        {
            s += Event("content_block_delta",
                Tpl.J("{'type':'content_block_delta','index':$0,'delta':{'type':'text_delta','text':$1}}", index, Quoted(piece)));
        }
        return s + Event("content_block_stop", Tpl.J("{'type':'content_block_stop','index':$0}", index));
    }

    public static string ThinkingBlock(int index, List<string> thinking, List<string> signature)
    {
        var s = Event("content_block_start",
            Tpl.J("{'type':'content_block_start','index':$0,'content_block':{'type':'thinking','thinking':'','signature':''}}", index));
        foreach (var piece in thinking)
        {
            s += Event("content_block_delta",
                Tpl.J("{'type':'content_block_delta','index':$0,'delta':{'type':'thinking_delta','thinking':$1}}", index, Quoted(piece)));
        }
        foreach (var piece in signature)
        {
            s += Event("content_block_delta",
                Tpl.J("{'type':'content_block_delta','index':$0,'delta':{'type':'signature_delta','signature':$1}}", index, Quoted(piece)));
        }
        return s + Event("content_block_stop", Tpl.J("{'type':'content_block_stop','index':$0}", index));
    }

    public static string RedactedBlock(int index, string data) =>
        Event("content_block_start",
            Tpl.J("{'type':'content_block_start','index':$0,'content_block':{'type':'redacted_thinking','data':$1}}", index, Quoted(data)))
        + Event("content_block_stop", Tpl.J("{'type':'content_block_stop','index':$0}", index));

    public static string MessageEnd(string stopReason = "end_turn", int output = 9) =>
        Event("message_delta",
            Tpl.J("{'type':'message_delta','delta':{'stop_reason':'$0','stop_sequence':null},'usage':{'output_tokens':$1}}", stopReason, output))
        + Event("message_stop", Tpl.J("{'type':'message_stop'}"));

    public static readonly string Ping = Event("ping", Tpl.J("{'type': 'ping'}"));

    public static string Error(string type, string message) =>
        Event("error", Tpl.J("{'type':'error','error':{'type':'$0','message':$1}}", type, Quoted(message)));

    public static string ErrorBody(string type, string message) =>
        Tpl.J("{'type':'error','error':{'type':'$0','message':$1},'request_id':'req_01'}", type, Quoted(message));

    /// A complete plain-text response.
    public static string Reply(List<string> pieces, string stopReason = "end_turn") =>
        MessageStart() + TextBlock(0, pieces) + MessageEnd(stopReason: stopReason);
}

/// Everything a stream produced.
internal sealed class Collected
{
    public List<ChatEvent> Events { get; } = [];
    public List<string> Deltas { get; } = [];
    public ChatCompletion? Completion { get; set; }
    public double? FirstByteLatency { get; set; }

    public bool FirstByteCameFirst => Events.Count > 0 && Events[0] is ChatEvent.FirstByte;
}

internal static class Collection
{
    public static async Task<Collected> Collect(IAsyncEnumerable<ChatEvent> stream)
    {
        var @out = new Collected();
        await foreach (var @event in stream)
        {
            @out.Events.Add(@event);
            switch (@event)
            {
                case ChatEvent.FirstByte f: @out.FirstByteLatency = f.Latency; break;
                case ChatEvent.TextDelta t: @out.Deltas.Add(t.Value); break;
                case ChatEvent.Completed c: @out.Completion = c.Value; break;
            }
        }
        return @out;
    }

    /// `collect` inside a task that is cancelled with `cancellationToken`: the enumeration ends with an `OperationCanceledException`.
    public static async Task<Collected> Collect(IAsyncEnumerable<ChatEvent> stream, CancellationToken cancellationToken)
    {
        var @out = new Collected();
        await foreach (var @event in stream.WithCancellation(cancellationToken))
        {
            @out.Events.Add(@event);
            if (@event is ChatEvent.TextDelta t) @out.Deltas.Add(t.Value);
            if (@event is ChatEvent.Completed c) @out.Completion = c.Value;
        }
        return @out;
    }

    /// Collects what a stream produced before it failed, and the error.
    public static async Task<(Collected, Exception?)> CollectUntilError(IAsyncEnumerable<ChatEvent> stream)
    {
        var @out = new Collected();
        try
        {
            await foreach (var @event in stream)
            {
                @out.Events.Add(@event);
                if (@event is ChatEvent.TextDelta t) @out.Deltas.Add(t.Value);
                if (@event is ChatEvent.Completed c) @out.Completion = c.Value;
            }
            return (@out, null);
        }
        catch (Exception error)
        {
            return (@out, error);
        }
    }
}

internal static class ChatRequestFixtures
{
    extension(ChatRequest)
    {
        public static ChatRequest Talker(
            string model = "claude-haiku-5-5", List<ChatMessage>? messages = null, ThinkingMode thinking = ThinkingMode.Disabled,
            Effort? effort = Effort.Low) =>
            new(model, [new SystemBlock("You are Sam, a calm interviewer.", cache: true)],
                messages ?? [ChatMessage.User("Can I assume the array is sorted?")], maxTokens: 250, ChatRequest.PurposeType.Talker,
                thinking, effort);
    }
}

internal static class Fixtures
{
    public static AnthropicClient AnthropicClient(MockServer server, RetryPolicy? retry = null, SystemMessageMode mode = SystemMessageMode.Native) =>
        new(new AnthropicClient.ConfigurationType(
                apiKey: () => Task.FromResult("sk-test"), baseURL: server.BaseURL, idleTimeout: 5, retryPolicy: retry ?? RetryPolicy.None,
                initialSystemMessageMode: mode),
            server.Transport);

    /// Fast retries for tests.
    public static readonly RetryPolicy QuickRetry = new(maxRetries: 2, initialBackoff: 0.001, maxBackoff: 0.005, maxRetryAfter: 0.5);

    /// Chunk sizes that split lines, events, multi-byte characters and CRLF pairs.
    public static readonly int[] AwkwardSizes = [1, 7, 3, 64, 2, 13, 5, 1, 1, 29];
}
