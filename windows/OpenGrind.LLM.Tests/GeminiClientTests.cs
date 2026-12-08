using System.Text;
using OpenGrind.Core;
using static OpenGrind.LLM.Tests.Collection;
using static OpenGrind.LLM.Tests.Fixtures;

namespace OpenGrind.LLM.Tests;

/// Chunks of `streamGenerateContent?alt=sse`: each event is a whole `GenerateContentResponse`.
internal static class GeminiSSE
{
    public static string Chunk(string json) => $"data: {json}\r\n\r\n";

    public static string Text(string piece, bool thought = false)
    {
        var part = thought
            ? Tpl.J("{'text':$0,'thought':true}", ClaudeSSE.Quoted(piece))
            : Tpl.J("{'text':$0}", ClaudeSSE.Quoted(piece));
        return Chunk(Tpl.J("{'candidates':[{'content':{'parts':[$0],'role':'model'},'index':0}],'modelVersion':'gemini-3.8-flash'}", part));
    }

    public static string Finish(string reason = "STOP", int prompt = 9_000, int cached = 8_000, int output = 20, int thoughts = 5) =>
        Chunk(Tpl.J(
            "{'candidates':[{'content':{'parts':[{'text':''}],'role':'model'},'finishReason':'$0','index':0}]," +
            "'usageMetadata':{'promptTokenCount':$1,'cachedContentTokenCount':$2,'candidatesTokenCount':$3," +
            "'thoughtsTokenCount':$4,'totalTokenCount':$5},'modelVersion':'gemini-3.8-flash'}",
            reason, prompt, cached, output, thoughts, prompt + output + thoughts));

    public static string Reply(List<string> pieces, string reason = "STOP") =>
        string.Concat(pieces.Select(p => Text(p))) + Finish(reason);

    public static string ErrorBody(int code, string status, string message, string details = "[]") =>
        Tpl.J("{'error':{'code':$0,'message':$1,'status':'$2','details':$3}}", code, ClaudeSSE.Quoted(message), status, details);
}

public class GeminiClientTests
{
    private static JSONValue Json(string text) => JSONValue.Parse(text);

    private static GeminiClient Client(MockServer server, RetryPolicy? retry = null, int? maxOutput = null) =>
        new(new GeminiClient.ConfigurationType(
                apiKey: () => Task.FromResult("g-test"), baseURL: server.BaseURL, idleTimeout: 5, retryPolicy: retry ?? RetryPolicy.None,
                maxOutputTokens: maxOutput),
            server.Transport);

    private static ChatRequest Talker(List<ChatMessage> messages, string model = "gemini-3.5-flash-lite") =>
        ChatRequest.Talker(model: model, messages: messages);

    [Fact]
    public async Task SendsTheKeyTheModelPathAndAFoldedConversation()
    {
        var server = new MockServer([MockReply.Sse(GeminiSSE.Reply(["Yes."]))]);
        var thinking = Json("""{"type": "thinking", "thinking": "", "signature": "abc"}""");
        var request = Talker(
        [
            ChatMessage.User("Hi."),
            new ChatMessage(ChatMessage.RoleType.Assistant, [new ContentBlock.Raw(thinking), new ContentBlock.Raw(Json("""{"type": "text", "text": "Hello."}"""))]),
            new ChatMessage(ChatMessage.RoleType.User, [new ContentBlock.Text("Sorted?")], cacheBreakpoint: true),
            ChatMessage.System("Clock: 40:00 left.", turnScoped: true),
        ]);
        request.System.Add(new SystemBlock("Dossier: two sum.", cache: true));
        request.StopSequences = ["\n\n"];
        await Collect(Client(server).Stream(request));

        var sent = Assert.Single(server.Requests);
        Assert.Equal("POST", sent.Method);
        Assert.Equal("/v1beta/models/gemini-3.5-flash-lite:streamGenerateContent", sent.Url.AbsolutePath);
        Assert.Equal("alt=sse", sent.Url.QueryText);
        Assert.Equal("g-test", sent.Header("x-goog-api-key"));
        Assert.Null(sent.Header("authorization"));
        Assert.Equal(Json("""
            {
              "systemInstruction": {"parts": [{"text": "You are Sam, a calm interviewer."}, {"text": "Dossier: two sum."}]},
              "contents": [
                {"role": "user", "parts": [{"text": "Hi."}]},
                {"role": "model", "parts": [{"text": "Hello."}]},
                {"role": "user", "parts": [
                  {"text": "Sorted?"},
                  {"text": "<interviewer_state>\nClock: 40:00 left.\n</interviewer_state>"}
                ]}
              ],
              "generationConfig": {"maxOutputTokens": 250, "stopSequences": ["\n\n"], "thinkingConfig": {"thinkingLevel": "minimal"}}
            }
            """), sent.Json);
        // Thinking off on Flash-Lite is its lowest level, `minimal`; no temperature is ever sent.
    }

    [Fact]
    public void ThinkingFollowsEachModelsLevels()
    {
        JSONValue? Config(string model, ThinkingMode thinking, Effort? effort) =>
            GeminiWire.ThinkingConfig(new ChatRequest(model, [], [ChatMessage.User("x")], maxTokens: 10, ChatRequest.PurposeType.Other, thinking, effort));
        // 3.8 Flash and 4 Argon reject `minimal`: thinking off is their lowest level, `low`.
        Assert.Equal(Json("""{"thinkingLevel": "low"}"""), Config("gemini-3.8-flash", ThinkingMode.Disabled, Effort.Low));
        Assert.Equal(Json("""{"thinkingLevel": "low"}"""), Config("gemini-4-argon", ThinkingMode.Disabled, Effort.High));
        Assert.Equal(Json("""{"thinkingLevel": "minimal"}"""), Config("gemini-3.6-flash", ThinkingMode.Disabled, Effort.Low));
        Assert.Equal(Json("""{"thinkingLevel": "medium"}"""), Config("gemini-3.8-flash", ThinkingMode.Adaptive, Effort.Medium));
        Assert.Equal(Json("""{"thinkingLevel": "high"}"""), Config("gemini-4-argon", ThinkingMode.Adaptive, Effort.Max));  // above high is high
        Assert.Null(Config("gemini-3.8-flash", ThinkingMode.Adaptive, null));  // no effort leaves the model's default
        Assert.Equal(Json("""{"thinkingBudget": 0}"""), Config("gemini-2.5-flash", ThinkingMode.Disabled, Effort.Low));
        Assert.Null(Config("gemini-2.5-pro", ThinkingMode.Disabled, Effort.Low));  // 2.5 Pro can't stop thinking
        Assert.Null(Config("gemini-2.5-flash", ThinkingMode.Adaptive, Effort.High));  // budgets aren't mapped from efforts
        Assert.Equal(Json("""{"thinkingLevel": "low"}"""), Config("gemini-3.9-flash", ThinkingMode.Disabled, Effort.Low));  // a typed Gemini 3 id
        Assert.Null(Config("gemma-4-27b", ThinkingMode.Disabled, Effort.Low));  // not a thinking model
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task StreamsTextSkipsThoughtsAndReadsUsage(bool crlf)
    {
        List<string> pieces = ["Okay. ", "Naïve — café ✓, ", "and 𝑛 log 𝑛", " works."];
        var body = GeminiSSE.Text("let me think", thought: true) + string.Concat(pieces.Select(p => GeminiSSE.Text(p))) + GeminiSSE.Finish();
        if (!crlf) body = body.Replace("\r\n", "\n");
        var server = new MockServer([MockReply.Sse(body, chunkSizes: AwkwardSizes)]);
        var @out = await Collect(Client(server).Stream(Talker([ChatMessage.User("Sorted?")])));
        Assert.True(@out.FirstByteCameFirst);
        Assert.Equal(pieces, @out.Deltas);
        var completion = Assert.IsType<ChatCompletion>(@out.Completion);
        Assert.Equal(string.Concat(pieces), completion.Text);
        Assert.Equal(ChatCompletion.StopReasonType.EndTurn, completion.StopReason);
        // promptTokenCount includes the cached tokens; thoughts are billed as output.
        Assert.Equal(new Usage(inputTokens: 1_000, outputTokens: 25, cacheReadTokens: 8_000), completion.Usage);
        Assert.Equal("gemini-3.5-flash-lite", completion.Model);
        Assert.Equal([(JSONValue)new Dictionary<string, JSONValue> { ["type"] = "text", ["text"] = string.Concat(pieces) }], completion.RawContent);
    }

    [Theory]
    [InlineData("MAX_TOKENS", ChatCompletion.StopReasonType.MaxTokens)]
    [InlineData("SAFETY", ChatCompletion.StopReasonType.Refusal)]
    [InlineData("RECITATION", ChatCompletion.StopReasonType.Refusal)]
    [InlineData("PROHIBITED_CONTENT", ChatCompletion.StopReasonType.Refusal)]
    [InlineData("MALFORMED_RESPONSE", ChatCompletion.StopReasonType.Other)]
    [InlineData("STOP", ChatCompletion.StopReasonType.EndTurn)]
    public async Task FinishReasonsMapToStopReasons(string reason, ChatCompletion.StopReasonType expected)
    {
        var server = new MockServer([MockReply.Sse(GeminiSSE.Reply(["Partial"], reason: reason))]);
        var completion = Assert.IsType<ChatCompletion>((await Collect(Client(server).Stream(Talker([ChatMessage.User("x")])))).Completion);
        Assert.Equal(expected, completion.StopReason);
    }

    [Fact]
    public async Task ABlockedPromptIsARefusal()
    {
        var body = GeminiSSE.Chunk("""{"promptFeedback":{"blockReason":"PROHIBITED_CONTENT"},"usageMetadata":{"promptTokenCount":12}}""");
        var server = new MockServer([MockReply.Sse(body)]);
        var completion = Assert.IsType<ChatCompletion>((await Collect(Client(server).Stream(Talker([ChatMessage.User("x")])))).Completion);
        Assert.Equal(ChatCompletion.StopReasonType.Refusal, completion.StopReason);
        Assert.Empty(completion.Text);
        Assert.Equal(12, completion.Usage.InputTokens);
    }

    [Fact]
    public async Task StructuredOutputSendsTheSchemaAndReturnsTheObject()
    {
        var schema = Json("""{"type": "object", "properties": {"ok": {"type": "boolean"}}, "required": ["ok"], "additionalProperties": false}""");
        var server = new MockServer([MockReply.Sse(GeminiSSE.Reply(["```json\n", """{"ok": true}""", "\n```"]))]);
        var request = new ChatRequest(
            "gemini-3.8-flash", [new SystemBlock("Judge.")], [ChatMessage.User("Go")], maxTokens: 8000, ChatRequest.PurposeType.Thinker,
            ThinkingMode.Adaptive, Effort.Medium, schema);
        var completion = Assert.IsType<ChatCompletion>((await Collect(Client(server).Stream(request))).Completion);
        Assert.Equal("""{"ok": true}""", completion.Text);
        var generation = server.Requests[0].Json["generationConfig"];
        Assert.Equal((JSONValue)"application/json", generation?["responseMimeType"]);
        Assert.Equal(schema, generation?["responseJsonSchema"]);
        Assert.Equal(Json("""{"thinkingLevel": "medium"}"""), generation?["thinkingConfig"]);
    }

    [Fact]
    public async Task ARejectedSchemaMovesIntoThePromptOnce()
    {
        var schema = Json("""{"type": "object", "properties": {"ok": {"type": "boolean"}}}""");
        var server = new MockServer(
        [
            MockReply.Json(400, GeminiSSE.ErrorBody(400, "INVALID_ARGUMENT", "Invalid JSON payload: unknown name \"responseJsonSchema\"")),
            MockReply.Sse(GeminiSSE.Reply(["""{"ok": true}"""])),
        ]);
        var gemini = Client(server);
        var request = new ChatRequest(
            "gemini-3.8-flash", [new SystemBlock("Judge.")], [ChatMessage.User("Go")], maxTokens: 100, ChatRequest.PurposeType.Report,
            jsonSchema: schema);
        var completion = Assert.IsType<ChatCompletion>((await Collect(gemini.Stream(request))).Completion);
        Assert.Equal("""{"ok": true}""", completion.Text);
        Assert.True(gemini.UsesPromptedJSON);
        var retried = server.Requests[1].Json;
        Assert.Null(retried["generationConfig"]?["responseJsonSchema"]);
        Assert.Equal((JSONValue)"application/json", retried["generationConfig"]?["responseMimeType"]);
        var system = retried["systemInstruction"]?["parts"]?.ArrayValue?[^1]["text"]?.StringValue ?? "";
        Assert.Contains(schema.CompactText, system);
    }

    [Fact]
    public async Task ARejectedThinkingSettingIsDropped()
    {
        var server = new MockServer(
        [
            MockReply.Json(400, GeminiSSE.ErrorBody(400, "INVALID_ARGUMENT", "Thinking level MINIMAL is not supported for this model.")),
            MockReply.Sse(GeminiSSE.Reply(["Hi."])),
        ]);
        var gemini = Client(server);
        await Collect(gemini.Stream(Talker([ChatMessage.User("x")], "gemini-3.6-flash")));
        Assert.Equal(2, server.Requests.Count);
        Assert.Null(server.Requests[1].Json["generationConfig"]?["thinkingConfig"]);
        Assert.False(gemini.SendsThinkingConfig);
    }

    [Fact]
    public async Task ErrorsKeepTheStatusAndMessage()
    {
        var server = new MockServer([MockReply.Json(400, GeminiSSE.ErrorBody(400, "INVALID_ARGUMENT", "Request contains an invalid argument."))]);
        var (_, error) = await CollectUntilError(Client(server).Stream(Talker([ChatMessage.User("x")])));
        Assert.Equal(new ChatModelError.Http(400, "INVALID_ARGUMENT", "Request contains an invalid argument."), error);
        // Some endpoints wrap the error in a list.
        var wrapped = new MockServer([MockReply.Json(403, "[" + GeminiSSE.ErrorBody(403, "PERMISSION_DENIED", "Denied.") + "]")]);
        var (_, other) = await CollectUntilError(Client(wrapped).Stream(Talker([ChatMessage.User("x")])));
        Assert.Equal(new ChatModelError.Http(403, "PERMISSION_DENIED", "Denied."), other);
    }

    [Fact]
    public async Task ALongRetryDelayIsNotWaitedFor()
    {
        const string details = """[{"@type":"type.googleapis.com/google.rpc.RetryInfo","retryDelay":"42s"}]""";
        var server = new MockServer([MockReply.Json(429, GeminiSSE.ErrorBody(429, "RESOURCE_EXHAUSTED", "Quota exceeded.", details))]);
        var (_, error) = await CollectUntilError(Client(server, QuickRetry).Stream(Talker([ChatMessage.User("x")])));
        Assert.Equal(new ChatModelError.Http(429, "RESOURCE_EXHAUSTED", "Quota exceeded."), error);
        Assert.True(server.Requests.Count == 1, "RetryInfo asked for 42 s; the policy allows 0.5");
    }

    [Fact]
    public async Task AnOverloadIsRetriedBeforeText()
    {
        var server = new MockServer(
        [
            MockReply.Json(503, GeminiSSE.ErrorBody(503, "UNAVAILABLE", "The model is overloaded.")),
            MockReply.Sse(GeminiSSE.Reply(["Fine."])),
        ]);
        var @out = await Collect(Client(server, QuickRetry).Stream(Talker([ChatMessage.User("x")])));
        Assert.Equal("Fine.", @out.Completion?.Text);
        Assert.Equal(2, server.Requests.Count);
    }

    [Fact]
    public async Task AStreamWithoutAFinishReasonIsCutShort()
    {
        var server = new MockServer([MockReply.Sse(GeminiSSE.Text("Half"))]);
        var (@out, error) = await CollectUntilError(Client(server, QuickRetry).Stream(Talker([ChatMessage.User("x")])));
        Assert.Equal(["Half"], @out.Deltas);
        var transport = Assert.IsType<ChatModelError.Transport>(error);
        Assert.Contains("finish reason", transport.Detail);
        Assert.True(server.Requests.Count == 1, "the talker's text was out: no retry");
    }

    [Fact]
    public async Task AnErrorInsideTheStreamFailsTheCall()
    {
        var body = GeminiSSE.Text("Hel") + GeminiSSE.Chunk(GeminiSSE.ErrorBody(500, "INTERNAL", "Internal error."));
        var server = new MockServer([MockReply.Sse(body)]);
        var (@out, error) = await CollectUntilError(Client(server).Stream(Talker([ChatMessage.User("x")])));
        Assert.Equal(["Hel"], @out.Deltas);
        Assert.Equal(new ChatModelError.Http(500, "INTERNAL", "Internal error."), error);
    }

    [Fact]
    public async Task TheOutputLimitIsCappedToTheModels()
    {
        var server = new MockServer([MockReply.Sse(GeminiSSE.Reply(["x"]))]);
        var request = new ChatRequest("gemini-4-argon", [], [ChatMessage.User("x")], maxTokens: 100_000, ChatRequest.PurposeType.Report);
        await Collect(Client(server, maxOutput: 65_536).Stream(request));
        Assert.Equal((JSONValue)65_536, server.Requests[0].Json["generationConfig"]?["maxOutputTokens"]);
    }

    [Fact]
    public async Task NoKeyFailsBeforeSending()
    {
        var server = new MockServer([MockReply.Sse(GeminiSSE.Reply(["x"]))]);
        var gemini = new GeminiClient(new GeminiClient.ConfigurationType(() => Task.FromResult(""), server.BaseURL), server.Transport);
        var (_, error) = await CollectUntilError(gemini.Stream(Talker([ChatMessage.User("x")])));
        Assert.Equal(new ChatModelError.MissingAPIKey(), error);
        Assert.Empty(server.Requests);
    }

    [Fact]
    public async Task WarmUpListsOneModelWithTheKey()
    {
        var server = new MockServer([MockReply.Json(200, """{"models":[]}""")]);
        Assert.NotNull(await Client(server).WarmUp());
        var sent = server.Requests[0];
        Assert.Equal("GET", sent.Method);
        Assert.Equal("/v1beta/models", sent.Url.AbsolutePath);
        Assert.Equal("pageSize=1", sent.Url.QueryText);
        Assert.Equal("g-test", sent.Header("x-goog-api-key"));
    }

    [Fact]
    public async Task CancellingStopsTheRequest()
    {
        var server = new MockServer([new MockReply(chunks: [Encoding.UTF8.GetBytes(GeminiSSE.Text("Hi"))], holdOpen: true)]);
        await foreach (var @event in Client(server).Stream(Talker([ChatMessage.User("x")])))
        {
            if (@event is ChatEvent.TextDelta) break;
        }
        Assert.True(await server.WaitUntil(s => s.Cancellations == 1));
    }
}
