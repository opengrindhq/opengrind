using System.Text;
using OpenGrind.Core;
using static OpenGrind.LLM.Tests.Collection;
using static OpenGrind.LLM.Tests.Fixtures;

namespace OpenGrind.LLM.Tests;

using Stopwatch = System.Diagnostics.Stopwatch;

/// The client against a mock server that speaks the documented SSE format.
public class AnthropicClientTests
{
    private static JSONValue Json(string text) => JSONValue.Parse(text);

    private static List<JSONValue> TextBlock(string text) => [new Dictionary<string, JSONValue> { ["type"] = "text", ["text"] = text }];

    private const string TextBlockStart = """{"type":"content_block_start","index":0,"content_block":{"type":"text","text":""}}""";

    [Fact]
    public async Task SendsHeadersAndBody()
    {
        var server = new MockServer([MockReply.Sse(ClaudeSSE.Reply(["Yes."]))]);
        var request = ChatRequest.Talker(messages: [ChatMessage.User("Sorted?"), ChatMessage.System("state", turnScoped: true)]);
        await Collect(AnthropicClient(server).Stream(request));

        var sent = Assert.Single(server.Requests);
        Assert.Equal("POST", sent.Method);
        Assert.Equal("/v1/messages", sent.Url.AbsolutePath);
        Assert.Equal("sk-test", sent.Header("x-api-key"));
        Assert.Equal("2026-10-21", sent.Header("anthropic-version"));
        Assert.Equal("mid-conversation-system-clear-at-2026-08-21", sent.Header("anthropic-beta"));
        Assert.Equal("application/json", sent.Header("content-type"));
        Assert.Equal(AnthropicWire.Render(request, SystemMessageMode.Native, new AnthropicWire.Shape.Streaming()).Body, sent.Json);
    }

    [Fact]
    public async Task NoBetaHeaderWithoutTurnScopedMessages()
    {
        var server = new MockServer([MockReply.Sse(ClaudeSSE.Reply(["Yes."]))]);
        await Collect(AnthropicClient(server).Stream(ChatRequest.Talker()));
        Assert.Null(server.Requests.FirstOrDefault()?.Header("anthropic-beta"));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task StreamsDeltasSplitAtAwkwardBoundaries(bool crlf)
    {
        List<string> pieces = ["Okay. ", "Naïve — café ✓, ", "and 𝑛 log 𝑛", " works."];
        var body = ClaudeSSE.MessageStart(input: 40, cacheRead: 2048, cacheWrite: 0)
            + ClaudeSSE.Ping + ": keep-alive comment\n\n" + ClaudeSSE.TextBlock(0, pieces)
            + ClaudeSSE.MessageEnd(output: 17);
        if (crlf) body = body.Replace("\n", "\r\n");
        var server = new MockServer([MockReply.Sse(body, chunkSizes: AwkwardSizes)]);

        var @out = await Collect(AnthropicClient(server).Stream(ChatRequest.Talker()));
        Assert.True(@out.FirstByteCameFirst);
        Assert.Equal(pieces, @out.Deltas);
        var completion = Assert.IsType<ChatCompletion>(@out.Completion);
        Assert.Equal(string.Concat(pieces), completion.Text);
        Assert.Equal(ChatCompletion.StopReasonType.EndTurn, completion.StopReason);
        Assert.Equal(new Usage(inputTokens: 40, outputTokens: 17, cacheReadTokens: 2048, cacheWriteTokens: 0), completion.Usage);
        Assert.Equal("claude-haiku-5-5", completion.Model);
        Assert.Equal(TextBlock(string.Concat(pieces)), completion.RawContent);
        Assert.NotNull(completion.TimeToFirstToken);
        Assert.True(completion.TotalTime >= completion.TimeToFirstToken!.Value);
    }

    [Fact]
    public async Task DeltasArriveWhileTheResponseIsStillStreaming()
    {
        string[] parts =
        [
            ClaudeSSE.MessageStart(),
            ClaudeSSE.Event("content_block_start", TextBlockStart),
            ClaudeSSE.Event("content_block_delta", """{"type":"content_block_delta","index":0,"delta":{"type":"text_delta","text":"One. "}}"""),
            ClaudeSSE.Event("content_block_delta", """{"type":"content_block_delta","index":0,"delta":{"type":"text_delta","text":"Two."}}"""),
            ClaudeSSE.Event("content_block_stop", """{"type":"content_block_stop","index":0}"""),
            ClaudeSSE.MessageEnd(),
        ];
        var server = new MockServer([new MockReply(chunks: parts.Select(Encoding.UTF8.GetBytes).ToList(), chunkDelay: TimeSpan.FromMilliseconds(40))]);
        long? firstDeltaAt = null;
        long? completedAt = null;
        await foreach (var @event in AnthropicClient(server).Stream(ChatRequest.Talker()))
        {
            if (@event is ChatEvent.TextDelta && firstDeltaAt is null) firstDeltaAt = Stopwatch.GetTimestamp();
            if (@event is ChatEvent.Completed) completedAt = Stopwatch.GetTimestamp();
        }
        var gap = Stopwatch.GetElapsedTime(firstDeltaAt!.Value, completedAt!.Value);
        Assert.True(gap >= TimeSpan.FromMilliseconds(80));
    }

    [Fact]
    public async Task MultiLineDataAndEventsWithoutNamesParse()
    {
        // `data:` split over two lines joins with "\n", which is JSON whitespace.
        const string start = """data: {"type":"message_start","message":{"model":"claude-haiku-5-5","usage":{"input_tokens":3}}}""";
        const string block = "data: {\"type\":\"content_block_start\",\"index\":0,\ndata: \"content_block\":{\"type\":\"text\",\"text\":\"\"}}";
        const string delta = """data: {"type":"content_block_delta","index":0,"delta":{"type":"text_delta","text":"Hi"}}""";
        var body = string.Join("\n\n", [start, block, delta, ClaudeSSE.MessageEnd()]);
        var server = new MockServer([MockReply.Sse(body, chunkSizes: [5])]);
        var @out = await Collect(AnthropicClient(server).Stream(ChatRequest.Talker()));
        Assert.Equal("Hi", @out.Completion?.Text);
        Assert.Equal(3, @out.Completion?.Usage.InputTokens);
    }

    [Fact]
    public async Task ThinkingBlocksAreReassembledForVerbatimReplay()
    {
        var body = ClaudeSSE.MessageStart(model: "claude-sonnet-5-5")
            + ClaudeSSE.ThinkingBlock(0, [], ["EqQBCgIYAhIM", "1gbcDa9GJwZA=="])
            + ClaudeSSE.RedactedBlock(1, "EmwKAhgBEgy3va3pzix")
            + ClaudeSSE.ThinkingBlock(2, ["The candidate ", "is on two pointers."], ["Sig2"])
            + ClaudeSSE.TextBlock(3, ["""{"understanding":""", "\"understood\"}"])
            + ClaudeSSE.MessageEnd();
        var server = new MockServer([MockReply.Sse(body, chunkSizes: AwkwardSizes), MockReply.Sse(ClaudeSSE.Reply(["ok"]))]);
        var client = AnthropicClient(server);

        var request = new ChatRequest(
            "claude-sonnet-5-5", [new SystemBlock("dossier", cache: true)], [ChatMessage.User("turn 1")], maxTokens: 4000,
            ChatRequest.PurposeType.Thinker, ThinkingMode.Adaptive);
        var completion = Assert.IsType<ChatCompletion>((await Collect(client.Stream(request))).Completion);

        List<JSONValue> expected =
        [
            Json("""{"type": "thinking", "thinking": "", "signature": "EqQBCgIYAhIM1gbcDa9GJwZA=="}"""),
            Json("""{"type": "redacted_thinking", "data": "EmwKAhgBEgy3va3pzix"}"""),
            Json("""{"type": "thinking", "thinking": "The candidate is on two pointers.", "signature": "Sig2"}"""),
            new Dictionary<string, JSONValue> { ["type"] = "text", ["text"] = """{"understanding":"understood"}""" },
        ];
        Assert.Equal(expected, completion.RawContent);
        Assert.Equal("""{"understanding":"understood"}""", completion.Text);

        // Replaying the turn sends the blocks back exactly as received.
        var next = request with { Messages = [.. request.Messages] };
        next.Messages.AddRange([
            new ChatMessage(ChatMessage.RoleType.Assistant, completion.RawContent.Select(c => (ContentBlock)new ContentBlock.Raw(c)).ToList()),
            ChatMessage.User("turn 2"),
        ]);
        await Collect(client.Stream(next));
        var replayed = server.Requests[^1].Json["messages"]?.ArrayValue?[1]["content"];
        Assert.Equal((JSONValue)expected, replayed);
    }

    [Fact]
    public async Task RefusalIsReported()
    {
        var body = ClaudeSSE.MessageStart() + ClaudeSSE.Event("message_delta",
            """{"type":"message_delta","delta":{"stop_reason":"refusal","stop_details":{"category":"cyber"}},"usage":{"output_tokens":0}}""")
            + ClaudeSSE.Event("message_stop", """{"type":"message_stop"}""");
        var server = new MockServer([MockReply.Sse(body)]);
        var completion = Assert.IsType<ChatCompletion>((await Collect(AnthropicClient(server).Stream(ChatRequest.Talker()))).Completion);
        Assert.Equal(ChatCompletion.StopReasonType.Refusal, completion.StopReason);
        Assert.Empty(completion.Text);
        Assert.Empty(completion.RawContent);
    }

    [Theory]
    [InlineData("max_tokens", ChatCompletion.StopReasonType.MaxTokens)]
    [InlineData("stop_sequence", ChatCompletion.StopReasonType.StopSequence)]
    [InlineData("pause_turn", ChatCompletion.StopReasonType.Other)]
    public async Task StopReasonsMap(string raw, ChatCompletion.StopReasonType expected)
    {
        var server = new MockServer([MockReply.Sse(ClaudeSSE.Reply(["x"], stopReason: raw))]);
        var completion = Assert.IsType<ChatCompletion>((await Collect(AnthropicClient(server).Stream(ChatRequest.Talker()))).Completion);
        Assert.Equal(expected, completion.StopReason);
    }

    [Fact]
    public async Task HttpErrorsMapToTypeAndMessage()
    {
        var server = new MockServer([MockReply.Json(401, ClaudeSSE.ErrorBody("authentication_error", "invalid x-api-key"))]);
        var (_, error) = await CollectUntilError(AnthropicClient(server).Stream(ChatRequest.Talker()));
        Assert.Equal(new ChatModelError.Http(401, "authentication_error", "invalid x-api-key"), error);
    }

    [Fact]
    public async Task NonJSONErrorBodyKeepsTheText()
    {
        var server = new MockServer([new MockReply(
            status: 502, headers: new() { ["content-type"] = "text/html" }, chunks: [Encoding.UTF8.GetBytes("<html>Bad gateway</html>")])]);
        var (_, error) = await CollectUntilError(AnthropicClient(server).Stream(ChatRequest.Talker()));
        Assert.Equal(new ChatModelError.Http(502, null, "<html>Bad gateway</html>"), error);
    }

    [Fact]
    public async Task MissingKeyFailsWithoutARequest()
    {
        var server = new MockServer([MockReply.Sse(ClaudeSSE.Reply(["x"]))]);
        var client = new AnthropicClient(new AnthropicClient.ConfigurationType(() => Task.FromResult(""), server.BaseURL), server.Transport);
        var (_, error) = await CollectUntilError(client.Stream(ChatRequest.Talker()));
        Assert.Equal(new ChatModelError.MissingAPIKey(), error);
        Assert.Empty(server.Requests);
    }

    // MARK: - Retries

    [Fact]
    public async Task RetriesOverloadedThenSucceeds()
    {
        var server = new MockServer(
        [
            MockReply.Json(529, ClaudeSSE.ErrorBody("overloaded_error", "Overloaded")),
            MockReply.Json(429, ClaudeSSE.ErrorBody("rate_limit_error", "slow down"), new() { ["retry-after"] = "0" }),
            MockReply.Sse(ClaudeSSE.Reply(["Back."])),
        ]);
        var @out = await Collect(AnthropicClient(server, QuickRetry).Stream(ChatRequest.Talker()));
        Assert.Equal("Back.", @out.Completion?.Text);
        Assert.Equal(3, server.Requests.Count);
    }

    [Fact]
    public async Task GivesUpWhenRetryAfterExceedsTheBudget()
    {
        var server = new MockServer(
        [
            MockReply.Json(429, ClaudeSSE.ErrorBody("rate_limit_error", "slow down"), new() { ["retry-after"] = "30" }),
            MockReply.Sse(ClaudeSSE.Reply(["never"])),
        ]);
        var (_, error) = await CollectUntilError(AnthropicClient(server, QuickRetry).Stream(ChatRequest.Talker()));
        Assert.Equal(new ChatModelError.Http(429, "rate_limit_error", "slow down"), error);
        Assert.Single(server.Requests);
    }

    [Fact]
    public async Task StopsAfterMaxRetries()
    {
        var server = new MockServer([MockReply.Json(529, ClaudeSSE.ErrorBody("overloaded_error", "Overloaded"))]);
        var (_, error) = await CollectUntilError(AnthropicClient(server, QuickRetry).Stream(ChatRequest.Talker()));
        Assert.Equal(new ChatModelError.Http(529, "overloaded_error", "Overloaded"), error);
        Assert.Equal(3, server.Requests.Count);
    }

    [Fact]
    public async Task DoesNotRetryClientErrors()
    {
        var server = new MockServer([MockReply.Json(400, ClaudeSSE.ErrorBody("invalid_request_error", "max_tokens: too large"))]);
        var (_, error) = await CollectUntilError(AnthropicClient(server, QuickRetry).Stream(ChatRequest.Talker()));
        Assert.Equal(new ChatModelError.Http(400, "invalid_request_error", "max_tokens: too large"), error);
        Assert.Single(server.Requests);
    }

    [Fact]
    public async Task RetriesAMidStreamErrorBeforeAnyText()
    {
        var failing = ClaudeSSE.MessageStart() + ClaudeSSE.Ping + ClaudeSSE.Error("overloaded_error", "Overloaded");
        var server = new MockServer([MockReply.Sse(failing), MockReply.Sse(ClaudeSSE.Reply(["Fine."]))]);
        var @out = await Collect(AnthropicClient(server, QuickRetry).Stream(ChatRequest.Talker()));
        Assert.Equal(["Fine."], @out.Deltas);
        Assert.Single(@out.Events, e => e is ChatEvent.FirstByte);
        Assert.Equal(2, server.Requests.Count);
    }

    [Fact]
    public async Task MidStreamErrorAfterTextIsNotRetried()
    {
        var failing = ClaudeSSE.MessageStart()
            + ClaudeSSE.Event("content_block_start", TextBlockStart)
            + ClaudeSSE.Event("content_block_delta",
                """{"type":"content_block_delta","index":0,"delta":{"type":"text_delta","text":"Let me "}}""")
            + ClaudeSSE.Error("overloaded_error", "Overloaded");
        var server = new MockServer([MockReply.Sse(failing), MockReply.Sse(ClaudeSSE.Reply(["again"]))]);
        var (@out, error) = await CollectUntilError(AnthropicClient(server, QuickRetry).Stream(ChatRequest.Talker()));
        Assert.Equal(["Let me "], @out.Deltas);
        Assert.Equal(new ChatModelError.Http(529, "overloaded_error", "Overloaded"), error);
        Assert.Single(server.Requests);
    }

    /// The thinker and the report only read the finished answer, so an overload after their JSON
    /// has started streaming is retried; it used to fail the whole call.
    [Fact]
    public async Task MidStreamErrorAfterTextIsRetriedWhenNobodyReadsTheDeltas()
    {
        var failing = ClaudeSSE.MessageStart()
            + ClaudeSSE.Event("content_block_start", TextBlockStart)
            + ClaudeSSE.Event("content_block_delta",
                """{"type":"content_block_delta","index":0,"delta":{"type":"text_delta","text":"{\"overall\":"}}""")
            + ClaudeSSE.Error("overloaded_error", "Overloaded");
        var server = new MockServer([MockReply.Sse(failing), MockReply.Sse(ClaudeSSE.Reply(["{}"]))]);
        var policy = QuickRetry with { RetriesAfterOutput = true };
        var completion = await AnthropicClient(server, policy).Complete(ChatRequest.Talker());
        Assert.Equal("{}", completion.Text);
        Assert.Equal(2, server.Requests.Count);
        Assert.True(RetryPolicy.Background.RetriesAfterOutput && !RetryPolicy.Standard.RetriesAfterOutput
            && !RetryPolicy.LowLatency.RetriesAfterOutput);
    }

    [Fact]
    public async Task RetriesADroppedConnection()
    {
        var dropped = MockReply.Sse(ClaudeSSE.MessageStart());
        dropped.Failure = new HttpRequestException(HttpRequestError.ConnectionError, "The network connection was lost.");
        var server = new MockServer([dropped, MockReply.Sse(ClaudeSSE.Reply(["ok"]))]);
        var @out = await Collect(AnthropicClient(server, QuickRetry).Stream(ChatRequest.Talker()));
        Assert.Equal("ok", @out.Completion?.Text);
        Assert.Equal(2, server.Requests.Count);
    }

    [Fact]
    public async Task TruncatedStreamIsAnError()
    {
        var server = new MockServer([MockReply.Sse(ClaudeSSE.MessageStart() + ClaudeSSE.TextBlock(0, ["half"]))]);
        var (_, error) = await CollectUntilError(AnthropicClient(server).Stream(ChatRequest.Talker()));
        Assert.IsType<ChatModelError.Transport>(error);
    }

    // MARK: - System message fallback

    [Fact]
    public async Task UnsupportedSystemRoleFallsBackToFoldingAndRemembers()
    {
        var server = new MockServer(
        [
            MockReply.Json(400, ClaudeSSE.ErrorBody("invalid_request_error", "role 'system' is not supported on this model")),
            MockReply.Sse(ClaudeSSE.Reply(["Sure."])),
        ]);
        var client = AnthropicClient(server);
        var request = ChatRequest.Talker(messages: [ChatMessage.User("Sorted?"), ChatMessage.System("Clock: 40:00 left.", turnScoped: true)]);

        var @out = await Collect(client.Stream(request));
        Assert.Equal("Sure.", @out.Completion?.Text);
        Assert.Equal(2, server.Requests.Count);
        Assert.Equal(SystemMessageMode.FoldAll, client.SystemMessageMode);

        var retried = server.Requests[^1];
        Assert.Null(retried.Header("anthropic-beta"));
        Assert.Equal(Json("""
            [{"role": "user", "content": [
              {"type": "text", "text": "Sorted?"},
              {"type": "text", "text": "<interviewer_state>\nClock: 40:00 left.\n</interviewer_state>"}
            ]}]
            """), retried.Json["messages"]);

        // The next request goes straight to the fallback shape.
        await Collect(client.Stream(request));
        Assert.Equal(3, server.Requests.Count);
        Assert.Equal(retried.Json, server.Requests[2].Json);
    }

    [Fact]
    public async Task BetaNotEnabledFoldsOnlyTurnScopedMessages()
    {
        var server = new MockServer(
        [
            MockReply.Json(400, ClaudeSSE.ErrorBody("invalid_request_error",
                "Unexpected value(s) `mid-conversation-system-clear-at-2026-08-21` for the `anthropic-beta` header.")),
            MockReply.Sse(ClaudeSSE.Reply(["Sure."])),
        ]);
        var client = AnthropicClient(server);
        var request = ChatRequest.Talker(messages:
        [
            ChatMessage.User("dupes?"), ChatMessage.System("Clarified: duplicates allowed."), ChatMessage.Assistant("They can repeat."),
            ChatMessage.User("ok"), ChatMessage.System("state", turnScoped: true),
        ]);
        await Collect(client.Stream(request));
        Assert.Equal(SystemMessageMode.FoldTurnScoped, client.SystemMessageMode);
        var retried = server.Requests[^1];
        Assert.Null(retried.Header("anthropic-beta"));
        var messages = Assert.IsType<List<JSONValue>>(retried.Json["messages"]?.ArrayValue);
        Assert.Equal(Json("""{"role": "system", "content": "Clarified: duplicates allowed."}"""), messages[1]);
        Assert.Equal((JSONValue)"<interviewer_state>\nstate\n</interviewer_state>", messages[^1]["content"]?.ArrayValue?[^1]["text"]);
    }

    [Fact]
    public async Task UnrelatedBadRequestDoesNotTriggerTheFallback()
    {
        var server = new MockServer([MockReply.Json(400, ClaudeSSE.ErrorBody("invalid_request_error", "max_tokens: 0 < 1"))]);
        var client = AnthropicClient(server);
        var (_, error) = await CollectUntilError(client.Stream(ChatRequest.Talker(messages: [ChatMessage.User("q"), ChatMessage.System("s", turnScoped: true)])));
        Assert.NotNull(error);
        Assert.Equal(SystemMessageMode.Native, client.SystemMessageMode);
        Assert.Single(server.Requests);
    }

    // MARK: - Cancellation

    [Fact]
    public async Task BreakingOutOfTheStreamCancelsTheHTTPTask()
    {
        var head = ClaudeSSE.MessageStart()
            + ClaudeSSE.Event("content_block_start", TextBlockStart)
            + ClaudeSSE.Event("content_block_delta",
                """{"type":"content_block_delta","index":0,"delta":{"type":"text_delta","text":"Hmm"}}""");
        var reply = MockReply.Sse(head);
        reply.HoldOpen = true;
        var server = new MockServer([reply]);

        await foreach (var @event in AnthropicClient(server).Stream(ChatRequest.Talker()))
        {
            if (@event is ChatEvent.TextDelta) break;
        }
        Assert.True(await server.WaitUntil(s => s.Cancellations == 1));
    }

    [Fact]
    public async Task CancellingTheConsumingTaskCancelsTheHTTPTask()
    {
        var reply = MockReply.Sse(ClaudeSSE.MessageStart());
        reply.HoldOpen = true;
        var server = new MockServer([reply]);
        var client = AnthropicClient(server);
        using var cancel = new CancellationTokenSource();
        var consumer = Task.Run(() => Collect(client.Stream(ChatRequest.Talker()), cancel.Token));
        Assert.True(await server.WaitUntil(s => s.Requests.Count == 1));
        var started = Stopwatch.GetTimestamp();
        cancel.Cancel();
        Assert.True(await server.WaitUntil(s => s.Cancellations == 1));
        Assert.True(Stopwatch.GetElapsedTime(started) < TimeSpan.FromSeconds(60), "the request held open is let go at the cancel");
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => consumer);
    }

    // MARK: - Priming and warm-up

    [Fact]
    public async Task PrimeCacheSendsMaxTokensZeroWithoutStreaming()
    {
        const string response = """{"id":"msg_1","type":"message","role":"assistant","content":[],"stop_reason":"max_tokens",""" +
            """ "usage":{"input_tokens":4,"cache_creation_input_tokens":3100,"cache_read_input_tokens":0,"output_tokens":0}}""";
        var server = new MockServer([MockReply.Json(200, response)]);
        var request = ChatRequest.Talker(messages: [ChatMessage.User("warmup")]);
        request.JsonSchema = Json("""{"type": "object"}""");
        var usage = await AnthropicClient(server).PrimeCache(request);

        Assert.Equal(new Usage(inputTokens: 4, outputTokens: 0, cacheReadTokens: 0, cacheWriteTokens: 3100), usage);
        var sent = server.Requests[0].Json;
        Assert.Equal((JSONValue)0, sent["max_tokens"]);
        Assert.Null(sent["stream"]);
        Assert.Equal(Json("""{"effort": "low"}"""), sent["output_config"]);
        Assert.Equal(Json("""{"type": "disabled"}"""), sent["thinking"]);
        Assert.Equal(Json("""{"type": "ephemeral"}"""), sent["system"]?.ArrayValue?[0]["cache_control"]);
    }

    [Fact]
    public async Task PrimeCacheFallsBackToOneTokenIfZeroIsRefused()
    {
        const string ok = """{"content":[{"type":"text","text":"."}],"usage":{"input_tokens":4,"cache_creation_input_tokens":3100,"output_tokens":1}}""";
        var server = new MockServer(
        [
            MockReply.Json(400, ClaudeSSE.ErrorBody("invalid_request_error", "max_tokens: must be greater than or equal to 1")),
            MockReply.Json(200, ok),
        ]);
        var usage = await AnthropicClient(server).PrimeCache(ChatRequest.Talker());
        Assert.Equal(3100, usage.CacheWriteTokens);
        Assert.Equal<JSONValue?>([0, 1], server.Requests.Select(r => r.Json["max_tokens"]).ToList());
    }

    [Fact]
    public async Task WarmUpListsOneModel()
    {
        var server = new MockServer([MockReply.Json(200, """{"data":[],"has_more":true}""")]);
        var elapsed = await AnthropicClient(server).WarmUp();
        Assert.NotNull(elapsed);
        var sent = server.Requests[0];
        Assert.Equal("GET", sent.Method);
        Assert.Equal("/v1/models", sent.Url.AbsolutePath);
        Assert.Equal("limit=1", sent.Url.QueryText);
        Assert.Equal("2026-10-21", sent.Header("anthropic-version"));
        Assert.Equal("sk-test", sent.Header("x-api-key"));
    }
}
