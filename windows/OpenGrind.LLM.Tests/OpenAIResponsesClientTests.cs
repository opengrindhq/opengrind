using System.Text;
using OpenGrind.Core;
using static OpenGrind.LLM.Tests.Collection;
using static OpenGrind.LLM.Tests.Fixtures;

namespace OpenGrind.LLM.Tests;

/// Responses API streaming events, as `event:` + `data:` lines.
internal static class ResponsesSSE
{
    public static string Event(string json)
    {
        string type;
        try
        {
            type = JSONValue.Parse(json)["type"]?.StringValue ?? "message";
        }
        catch (System.Text.Json.JsonException)
        {
            type = "message";
        }
        return $"event: {type}\ndata: {json}\n\n";
    }

    public static readonly string Created =
        Event("""{"type":"response.created","sequence_number":0,"response":{"id":"resp_1","status":"in_progress","output":[]}}""");

    public static string Delta(string text, int n = 1) =>
        Event(Tpl.J("{'type':'response.output_text.delta','item_id':'msg_1','output_index':0,'content_index':0,'delta':$0,'sequence_number':$1,'logprobs':[]}",
            ClaudeSSE.Quoted(text), n));

    public static string Usage(int input = 9_000, int cached = 8_000, int written = 500, int output = 30) =>
        Tpl.J("{'input_tokens':$0,'input_tokens_details':{'cached_tokens':$1,'cache_write_tokens':$2},'output_tokens':$3,'output_tokens_details':{'reasoning_tokens':10},'total_tokens':$4}",
            input, cached, written, output, input + output);

    public static string Completed(string output = "[]", string? usage = null) =>
        Event(Tpl.J("{'type':'response.completed','sequence_number':99,'response':{'id':'resp_1','status':'completed','model':'gpt-6.1-terra-2026-10-01','output':$0,'usage':$1}}",
            output, usage ?? Usage()));

    public static string Incomplete(string reason) =>
        Event(Tpl.J("{'type':'response.incomplete','sequence_number':99,'response':{'id':'resp_1','status':'incomplete','incomplete_details':{'reason':'$0'},'output':[],'usage':$1}}",
            reason, Usage()));

    public static string Reply(List<string> pieces) =>
        Created + string.Concat(pieces.Select((piece, i) => Delta(piece, i + 1))) + Completed();

    public static string ErrorBody(string message, string type = "invalid_request_error", string? param = null, string? code = null)
    {
        var p = param is { } pv ? $"\"{pv}\"" : "null";
        var c = code is { } cv ? $"\"{cv}\"" : "null";
        return Tpl.J("{'error':{'message':$0,'type':'$1','param':$2,'code':$3}}", ClaudeSSE.Quoted(message), type, p, c);
    }
}

public class OpenAIResponsesClientTests
{
    private static JSONValue Json(string text) => JSONValue.Parse(text);

    private static OpenAIResponsesClient Client(MockServer server, RetryPolicy? retry = null, int? maxOutput = null) =>
        new(new OpenAIResponsesClient.ConfigurationType(
                apiKey: () => Task.FromResult("sk-openai-test"), baseURL: server.BaseURL.AppendingPath("v1"), idleTimeout: 5,
                retryPolicy: retry ?? RetryPolicy.None, maxOutputTokens: maxOutput),
            server.Transport);

    [Fact]
    public async Task SendsDeveloperInstructionsFoldedStateAndNoStorage()
    {
        var server = new MockServer([MockReply.Sse(ResponsesSSE.Reply(["Yes."]))]);
        var thinking = Json("""{"type": "thinking", "thinking": "", "signature": "abc"}""");
        var request = ChatRequest.Talker(model: "gpt-6.1-terra", messages:
        [
            ChatMessage.User("Hi."),
            new ChatMessage(ChatMessage.RoleType.Assistant, [new ContentBlock.Raw(thinking), new ContentBlock.Raw(Json("""{"type": "text", "text": "Hello."}"""))]),
            new ChatMessage(ChatMessage.RoleType.User, [new ContentBlock.Text("Sorted?")], cacheBreakpoint: true),
            ChatMessage.System("Clock: 40:00 left.", turnScoped: true),
        ]);
        await Collect(Client(server).Stream(request));

        var sent = Assert.Single(server.Requests);
        Assert.Equal("POST", sent.Method);
        Assert.Equal("/v1/responses", sent.Url.AbsolutePath);
        Assert.Equal("Bearer sk-openai-test", sent.Header("authorization"));
        Assert.Equal(Json("""
            {
              "model": "gpt-6.1-terra",
              "stream": true,
              "store": false,
              "max_output_tokens": 250,
              "prompt_cache_key": "opengrind-talker",
              "reasoning": {"effort": "none"},
              "input": [
                {"role": "developer", "content": [
                  {"type": "input_text", "text": "You are Sam, a calm interviewer.", "prompt_cache_breakpoint": {"mode": "explicit"}}
                ]},
                {"role": "user", "content": [{"type": "input_text", "text": "Hi."}]},
                {"role": "assistant", "content": "Hello."},
                {"role": "user", "content": [
                  {"type": "input_text", "text": "Sorted?", "prompt_cache_breakpoint": {"mode": "explicit"}},
                  {"type": "input_text", "text": "<interviewer_state>\nClock: 40:00 left.\n</interviewer_state>",
                   "prompt_cache_breakpoint": {"mode": "explicit"}}
                ]}
              ]
            }
            """), sent.Json);
        // Thinking off on Terra is `none`.
    }

    /// The thinker's log grows by a block per run inside one user message; every block carries a
    /// breakpoint so the next run can match the previous run's prefix. Its state is a durable
    /// system message: a developer message after the log, uncached.
    [Fact]
    public void TheThinkersLogIsCachedBlockByBlockAndItsStateStaysDeveloper()
    {
        var log = new ChatMessage(
            ChatMessage.RoleType.User, [new ContentBlock.Text("run 1"), new ContentBlock.Text("run 2"), new ContentBlock.Text("run 3")],
            cacheBreakpoint: true);
        var schema = Json("""{"type": "object", "properties": {}, "required": [], "additionalProperties": false}""");
        var request = new ChatRequest(
            "gpt-6.1-sol", [new SystemBlock("You are the thinker.", cache: true)], [log, ChatMessage.System("Notebook and code.")],
            maxTokens: 8000, ChatRequest.PurposeType.Thinker, ThinkingMode.Adaptive, Effort.Medium, schema);
        var body = OpenAIResponsesWire.Render(request, new OpenAIResponsesWire.Fallbacks(), 128_000);
        var input = Assert.IsType<List<JSONValue>>(body["input"]?.ArrayValue);
        Assert.Equal(3, input.Count);
        Assert.True(input[1]["content"]?.ArrayValue?.All(block => block["prompt_cache_breakpoint"] is not null) == true);
        Assert.Equal(Json("""{"role": "developer", "content": [{"type": "input_text", "text": "Notebook and code."}]}"""), input[2]);
        Assert.Equal(Json("""{"effort": "medium"}"""), body["reasoning"]);
        Assert.Equal(
            Json("""{"format": {"type": "json_schema", "name": "response", "schema": {"type": "object", "properties": {}, "required": [], "additionalProperties": false}, "strict": true}}"""),
            body["text"]);
        Assert.Equal((JSONValue)"opengrind-thinker", body["prompt_cache_key"]);
    }

    [Fact]
    public void EffortFollowsEachModelsLevels()
    {
        JSONValue? Effort(string model, ThinkingMode thinking, OpenGrind.Core.Effort? effort) =>
            OpenAIResponsesWire.Render(
                new ChatRequest(model, [], [ChatMessage.User("x")], maxTokens: 10, ChatRequest.PurposeType.Other, thinking, effort),
                new OpenAIResponsesWire.Fallbacks(), null)["reasoning"];
        // Astra answers `none` with a 400, and Sol doesn't take it either: their lowest is `low`.
        Assert.Equal(Json("""{"effort": "low"}"""), Effort("gpt-6-astra", ThinkingMode.Disabled, OpenGrind.Core.Effort.Low));
        Assert.Equal(Json("""{"effort": "low"}"""), Effort("gpt-6.1-sol", ThinkingMode.Disabled, OpenGrind.Core.Effort.Medium));
        Assert.Equal(Json("""{"effort": "none"}"""), Effort("gpt-6-luna", ThinkingMode.Disabled, OpenGrind.Core.Effort.Low));
        Assert.Equal(Json("""{"effort": "max"}"""), Effort("gpt-6-astra", ThinkingMode.Adaptive, OpenGrind.Core.Effort.Max));
        Assert.Equal(Json("""{"effort": "low"}"""), Effort("gpt-6.1-sol-2026-09-01", ThinkingMode.Disabled, OpenGrind.Core.Effort.Low));  // a dated snapshot
        Assert.Null(Effort("gpt-6-astra", ThinkingMode.Adaptive, null));  // no effort leaves the default
        Assert.Equal(Json("""{"effort": "high"}"""), Effort("o-unknown", ThinkingMode.Adaptive, OpenGrind.Core.Effort.Xhigh));  // unknown models get low-high
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task StreamsDeltasAndReadsUsage(bool crlf)
    {
        List<string> pieces = ["Okay. ", "Naïve — café ✓, ", "and 𝑛 log 𝑛", " works."];
        var body = ResponsesSSE.Created + ": keep-alive\n\n" + string.Concat(pieces.Select((piece, i) => ResponsesSSE.Delta(piece, i + 1)))
            + ResponsesSSE.Event("""{"type":"response.output_text.done","text":"ignored","sequence_number":9}""")
            + ResponsesSSE.Completed();
        if (crlf) body = body.Replace("\n", "\r\n");
        var server = new MockServer([MockReply.Sse(body, chunkSizes: AwkwardSizes)]);
        var @out = await Collect(Client(server).Stream(ChatRequest.Talker(model: "gpt-6.1-terra")));
        Assert.True(@out.FirstByteCameFirst);
        Assert.Equal(pieces, @out.Deltas);
        var completion = Assert.IsType<ChatCompletion>(@out.Completion);
        Assert.Equal(string.Concat(pieces), completion.Text);
        Assert.Equal(ChatCompletion.StopReasonType.EndTurn, completion.StopReason);
        // input_tokens counts cached and newly written tokens too.
        Assert.Equal(new Usage(inputTokens: 500, outputTokens: 30, cacheReadTokens: 8_000, cacheWriteTokens: 500), completion.Usage);
        Assert.Equal("gpt-6.1-terra", completion.Model);  // the id chosen, which the price table knows
    }

    [Theory]
    [InlineData("max_output_tokens", ChatCompletion.StopReasonType.MaxTokens)]
    [InlineData("content_filter", ChatCompletion.StopReasonType.Refusal)]
    [InlineData("steered", ChatCompletion.StopReasonType.Other)]
    public async Task IncompleteResponsesSayWhy(string reason, ChatCompletion.StopReasonType expected)
    {
        var server = new MockServer([MockReply.Sse(ResponsesSSE.Created + ResponsesSSE.Delta("Par") + ResponsesSSE.Incomplete(reason))]);
        var completion = Assert.IsType<ChatCompletion>((await Collect(Client(server).Stream(ChatRequest.Talker(model: "gpt-6-luna")))).Completion);
        Assert.Equal(expected, completion.StopReason);
        Assert.Equal(30, completion.Usage.OutputTokens);
    }

    [Fact]
    public async Task ARefusalIsARefusal()
    {
        var refusalDelta = ResponsesSSE.Event(
            """{"type":"response.refusal.delta","item_id":"msg_1","output_index":0,"content_index":0,"delta":"I can't help with that.","sequence_number":1}""");
        var server = new MockServer([MockReply.Sse(ResponsesSSE.Created + refusalDelta + ResponsesSSE.Completed())]);
        var @out = await Collect(Client(server).Stream(ChatRequest.Talker(model: "gpt-6-luna")));
        Assert.True(@out.Deltas.Count == 0, "refusal text is never spoken");
        Assert.Equal(ChatCompletion.StopReasonType.Refusal, @out.Completion?.StopReason);
        // …and when it only appears in the final output.
        const string whole = """[{"type":"message","content":[{"type":"refusal","refusal":"No."}]}]""";
        var second = new MockServer([MockReply.Sse(ResponsesSSE.Created + ResponsesSSE.Completed(output: whole))]);
        Assert.Equal(ChatCompletion.StopReasonType.Refusal,
            (await Collect(Client(second).Stream(ChatRequest.Talker(model: "gpt-6-luna")))).Completion?.StopReason);
    }

    [Fact]
    public async Task AFailedResponseIsRetriedBeforeText()
    {
        var failed = ResponsesSSE.Event(
            """{"type":"response.failed","sequence_number":1,"response":{"id":"resp_1","status":"failed","error":{"code":"server_error","message":"The model failed to generate a response."}}}""");
        var server = new MockServer([MockReply.Sse(ResponsesSSE.Created + failed), MockReply.Sse(ResponsesSSE.Reply(["Fine."]))]);
        var @out = await Collect(Client(server, QuickRetry).Stream(ChatRequest.Talker(model: "gpt-6-luna")));
        Assert.Equal("Fine.", @out.Completion?.Text);
        Assert.Equal(2, server.Requests.Count);

        var once = new MockServer([MockReply.Sse(ResponsesSSE.Created + failed)]);
        var (_, error) = await CollectUntilError(Client(once).Stream(ChatRequest.Talker(model: "gpt-6-luna")));
        Assert.Equal(new ChatModelError.Http(500, "server_error", "The model failed to generate a response."), error);
    }

    [Fact]
    public async Task AnErrorEventMapsItsCode()
    {
        var error = ResponsesSSE.Event(
            """{"type":"error","code":"rate_limit_exceeded","message":"Slow down.","param":null,"sequence_number":1}""");
        var server = new MockServer([MockReply.Sse(ResponsesSSE.Delta("Hel") + error)]);
        var (@out, failure) = await CollectUntilError(Client(server, QuickRetry).Stream(ChatRequest.Talker(model: "gpt-6-luna")));
        Assert.Equal(["Hel"], @out.Deltas);
        Assert.Equal(new ChatModelError.Http(429, "rate_limit_exceeded", "Slow down."), failure);
        Assert.True(server.Requests.Count == 1, "text was out: the talker isn't retried");
    }

    [Fact]
    public async Task HttpErrorsKeepTheProvidersWords()
    {
        var server = new MockServer([MockReply.Json(401, ResponsesSSE.ErrorBody("Incorrect API key provided.", code: "invalid_api_key"))]);
        var (_, error) = await CollectUntilError(Client(server).Stream(ChatRequest.Talker(model: "gpt-6-luna")));
        // `code` names the error more precisely than `type` ("invalid_request_error").
        Assert.Equal(new ChatModelError.Http(401, "invalid_api_key", "Incorrect API key provided."), error);
        Assert.True(error is ChatModelError chat && chat.Message.Contains("Check the key"));
    }

    [Fact]
    public async Task AStreamWithoutATerminalEventIsCutShort()
    {
        var server = new MockServer([MockReply.Sse(ResponsesSSE.Created + ResponsesSSE.Delta("Half"))]);
        var (_, error) = await CollectUntilError(Client(server).Stream(ChatRequest.Talker(model: "gpt-6-luna")));
        var transport = Assert.IsType<ChatModelError.Transport>(error);
        Assert.Contains("response.completed", transport.Detail);
    }

    [Fact]
    public async Task RejectedFieldsAreDroppedOneAtATime()
    {
        var schema = Json("""{"type": "object", "properties": {"ok": {"type": "boolean"}}}""");
        var server = new MockServer(
        [
            MockReply.Json(400, ResponsesSSE.ErrorBody("Unsupported parameter.", param: "prompt_cache_breakpoint")),
            MockReply.Json(400, ResponsesSSE.ErrorBody(
                "Unsupported parameter: 'reasoning.effort' is not supported with this model.", param: "reasoning.effort", code: "unsupported_parameter")),
            MockReply.Json(400, ResponsesSSE.ErrorBody("Invalid schema for response_format 'response'.", param: "text.format.schema")),
            MockReply.Sse(ResponsesSSE.Reply(["""{"ok": true}"""])),
        ]);
        var openai = Client(server);
        var request = new ChatRequest(
            "gpt-4.1", [new SystemBlock("Judge.", cache: true)], [ChatMessage.User("Go")], maxTokens: 100, ChatRequest.PurposeType.Report,
            ThinkingMode.Adaptive, Effort.High, schema);
        var completion = Assert.IsType<ChatCompletion>((await Collect(openai.Stream(request))).Completion);
        Assert.Equal("""{"ok": true}""", completion.Text);
        Assert.Equal(4, server.Requests.Count);
        var last = server.Requests[3].Json;
        Assert.Null(last["reasoning"]);
        Assert.Null(last["text"]);
        Assert.DoesNotContain("prompt_cache_breakpoint", last.CompactText);
        var developer = last["input"]?.ArrayValue?[0]["content"]?.ArrayValue?[^1]["text"]?.StringValue ?? "";
        Assert.True(developer.Contains(schema.CompactText), "the schema moved into the developer message");
        Assert.Equal(new OpenAIResponsesWire.Fallbacks { PromptedJSON = true, NoReasoning = true, NoCacheBreakpoints = true }, openai.CurrentFallbacks);

        // An unrelated 400 surfaces.
        var plain = new MockServer([MockReply.Json(400, ResponsesSSE.ErrorBody("Input is too long."))]);
        var (_, error) = await CollectUntilError(Client(plain).Stream(ChatRequest.Talker(model: "gpt-6-luna")));
        Assert.Equal(new ChatModelError.Http(400, "invalid_request_error", "Input is too long."), error);
        Assert.Single(plain.Requests);
    }

    [Fact]
    public void TheOutputLimitIsCappedAndNeverBelowTheMinimum()
    {
        var big = new ChatRequest("gpt-6-astra", [], [ChatMessage.User("x")], maxTokens: 200_000, ChatRequest.PurposeType.Report);
        Assert.Equal((JSONValue)128_000, OpenAIResponsesWire.Render(big, new OpenAIResponsesWire.Fallbacks(), 128_000)["max_output_tokens"]);
        var tiny = new ChatRequest("gpt-6-luna", [], [ChatMessage.User("x")], maxTokens: 1, ChatRequest.PurposeType.Warmup);
        Assert.Equal((JSONValue)16, OpenAIResponsesWire.Render(tiny, new OpenAIResponsesWire.Fallbacks(), null)["max_output_tokens"]);
    }

    [Fact]
    public async Task WarmUpListsModelsWithTheKey()
    {
        var server = new MockServer([MockReply.Json(200, """{"data":[]}""")]);
        Assert.NotNull(await Client(server).WarmUp());
        var sent = Assert.Single(server.Requests);
        Assert.Equal("GET", sent.Method);
        Assert.Equal("/v1/models", sent.Url.AbsolutePath);
        Assert.Equal("Bearer sk-openai-test", sent.Header("authorization"));
    }
}

/// The presets for hosted OpenAI-compatible services: the reasoning parameter and the output cap.
public class HostedCompatibleTests
{
    private static string Done() =>
        """data: {"id":"c1","choices":[{"index":0,"delta":{"content":"Hi."},"finish_reason":"stop"}]}""" + "\n\ndata: [DONE]\n\n";

    private static OpenAICompatibleClient Client(
        MockServer server, OpenAICompatibleClient.Reasoning.StyleType style, ReasoningLevels levels, int? maxOutput = null) =>
        new(new OpenAICompatibleClient.ConfigurationType(
                baseURL: server.BaseURL.AppendingPath("v1"), apiKey: () => Task.FromResult("k"), model: "m", idleTimeout: 5,
                schemaInPrompt: false, reasoning: new OpenAICompatibleClient.Reasoning(style, levels), maxOutputTokens: maxOutput),
            server.Transport);

    [Fact]
    public async Task GroqTakesATopLevelEffortAndOpenRouterAnObject()
    {
        var qwen = new ReasoningLevels(["low", "medium", "high"], off: "none");
        var groq = new MockServer([MockReply.Sse(Done())]);
        await Collect(Client(groq, OpenAICompatibleClient.Reasoning.StyleType.ReasoningEffort, qwen).Stream(ChatRequest.Talker()));
        Assert.Equal((JSONValue)"none", groq.Requests[0].Json["reasoning_effort"]);  // the talker's thinking off
        Assert.Equal("Bearer k", groq.Requests[0].Header("authorization"));

        var router = new MockServer([MockReply.Sse(Done())]);
        var request = new ChatRequest(
            "x", [], [ChatMessage.User("x")], maxTokens: 64_000, ChatRequest.PurposeType.Report, ThinkingMode.Adaptive, Effort.Xhigh);
        await Collect(Client(
            router, OpenAICompatibleClient.Reasoning.StyleType.ReasoningObject, new ReasoningLevels(["low", "medium", "high"]),
            maxOutput: 16_384).Stream(request));
        Assert.Equal(JSONValue.Parse("""{"effort": "high"}"""), router.Requests[0].Json["reasoning"]);
        Assert.Equal((JSONValue)16_384, router.Requests[0].Json["max_tokens"]);  // capped to the model's output limit
        Assert.Null(router.Requests[0].Json["reasoning_effort"]);
    }

    [Fact]
    public async Task ARejectedReasoningSettingIsDropped()
    {
        var server = new MockServer(
        [
            MockReply.Json(400, """{"error":{"message":"reasoning_effort is not supported with this model","type":"invalid_request_error"}}"""),
            MockReply.Sse(Done()),
        ]);
        var @out = await Collect(Client(server, OpenAICompatibleClient.Reasoning.StyleType.ReasoningEffort, new ReasoningLevels(["low"])).Stream(ChatRequest.Talker()));
        Assert.Equal("Hi.", @out.Completion?.Text);
        Assert.Equal(2, server.Requests.Count);
        Assert.Null(server.Requests[1].Json["reasoning_effort"]);
    }
}

public class ReasoningLevelsTests
{
    [Fact]
    public void MapsThinkingAndEffortOntoWhatTheModelTakes()
    {
        var gpt = new ReasoningLevels(["low", "medium", "high", "xhigh", "max"], off: "none");
        Assert.Equal("none", gpt.Value(ThinkingMode.Disabled, Effort.High));
        Assert.Equal("xhigh", gpt.Value(ThinkingMode.Adaptive, Effort.Xhigh));
        Assert.Null(gpt.Value(ThinkingMode.ProviderDefault, null));
        var flash = new ReasoningLevels(["low", "medium", "high"]);
        Assert.False(flash.CanTurnOff);
        Assert.Equal("low", flash.Value(ThinkingMode.Disabled, Effort.Max)); // off is the lowest level
        Assert.Equal("high", flash.Value(ThinkingMode.Adaptive, Effort.Max));
        var lite = new ReasoningLevels(["minimal", "low", "medium", "high"]);
        Assert.Equal("minimal", lite.Value(ThinkingMode.Disabled, Effort.Low));
        Assert.Equal("low", lite.Value(ThinkingMode.Adaptive, Effort.Low));
        var highOnly = new ReasoningLevels(["high", "max"]);
        Assert.Equal("high", highOnly.Value(ThinkingMode.Adaptive, Effort.Low)); // everything above: the lowest
    }
}
