using System.Text;
using OpenGrind.Core;
using static OpenGrind.LLM.Tests.Collection;

namespace OpenGrind.LLM.Tests;

public class OpenAICompatibleClientTests
{
    private static JSONValue Json(string text) => JSONValue.Parse(text);

    private static OpenAICompatibleClient Client(
        MockServer server, string? model = "qwen3-4b", bool startsInsideThink = false, Dictionary<string, JSONValue>? extraBody = null,
        OpenAICompatibleClient.Sampling? sampling = null, bool schemaInPrompt = true) =>
        new(new OpenAICompatibleClient.ConfigurationType(
                baseURL: server.BaseURL.AppendingPath("v1"), model: model, idleTimeout: 5, outputStartsInsideThink: startsInsideThink,
                extraBody: extraBody, sampling: sampling, schemaInPrompt: schemaInPrompt),
            server.Transport);

    /// The system message the server received on request `index`.
    private static string? SystemText(MockServer server, int index = 0) =>
        server.Requests[index].Json["messages"]?.ArrayValue?[0]["content"]?.StringValue;

    private static string Chunk(string? content, string? finish = null)
    {
        var delta = content is { } c ? Tpl.J("{'content':$0}", ClaudeSSE.Quoted(c)) : "{}";
        var reason = finish is { } f ? $"\"{f}\"" : "null";
        return Tpl.J("data: {'id':'c1','object':'chat.completion.chunk','choices':[{'index':0,'delta':$0,'finish_reason':$1}]}", delta, reason)
            + "\n\n";
    }

    private static string Stream(List<string> pieces, string finish = "stop", string? usage = null)
    {
        var s = string.Concat(pieces.Select(p => Chunk(p))) + Chunk(null, finish);
        if (usage is not null) s += Tpl.J("data: {'id':'c1','choices':[],'usage':$0}", usage) + "\n\n";
        return s + "data: [DONE]\n\n";
    }

    private static List<JSONValue> TextBlock(string text) => [new Dictionary<string, JSONValue> { ["type"] = "text", ["text"] = text }];

    [Fact]
    public async Task RequestFoldsStateAndDropsClaudeOnlyParts()
    {
        var server = new MockServer([MockReply.Sse(Stream(["Sure."]))]);
        var thinking = Json("""{"type": "thinking", "thinking": "", "signature": "abc"}""");
        var request = new ChatRequest(
            "claude-haiku-5-5",
            [new SystemBlock("You are Sam.", cache: true), new SystemBlock("Dossier: two sum.", cache: true)],
            [
                ChatMessage.User("Hi."),
                new ChatMessage(ChatMessage.RoleType.Assistant, [new ContentBlock.Raw(thinking), new ContentBlock.Raw(Json("""{"type": "text", "text": "Hello."}"""))]),
                new ChatMessage(ChatMessage.RoleType.User, [new ContentBlock.Text("Sorted?")], cacheBreakpoint: true),
                ChatMessage.System("Clock: 40:00 left.", turnScoped: true),
            ],
            maxTokens: 250, ChatRequest.PurposeType.Talker, ThinkingMode.Disabled, Effort.Low, stopSequences: ["\n\n"]);
        await Collect(Client(server, extraBody: new()
        {
            ["chat_template_kwargs"] = Json("""{"enable_thinking": false}"""),
            ["model"] = "ignored",
        }).Stream(request));

        var sent = Assert.Single(server.Requests);
        Assert.Equal("/v1/chat/completions", sent.Url.AbsolutePath);
        Assert.Null(sent.Header("authorization"));
        Assert.Equal(Json("""
            {
              "model": "qwen3-4b",
              "stream": true,
              "max_tokens": 250,
              "stop": ["\n\n"],
              "stream_options": {"include_usage": true},
              "chat_template_kwargs": {"enable_thinking": false},
              "messages": [
                {"role": "system", "content": "You are Sam.\n\nDossier: two sum."},
                {"role": "user", "content": "Hi."},
                {"role": "assistant", "content": "Hello."},
                {"role": "user", "content": "Sorted?\n\n<interviewer_state>\nClock: 40:00 left.\n</interviewer_state>"}
              ]
            }
            """), sent.Json);
    }

    [Fact]
    public async Task StreamsDeltasStripsThinkingAndReportsUsage()
    {
        var body = Stream(["<think>", "they asked about sorting", "</think>\n\n", "Yes, ", "it's sorted."],
            usage: """{"prompt_tokens":900,"completion_tokens":20,"prompt_tokens_details":{"cached_tokens":850}}""");
        var server = new MockServer([MockReply.Sse(body, chunkSizes: Fixtures.AwkwardSizes)]);
        var @out = await Collect(Client(server).Stream(ChatRequest.Talker()));
        Assert.True(@out.FirstByteCameFirst);
        Assert.Equal("Yes, it's sorted.", string.Concat(@out.Deltas));
        var completion = Assert.IsType<ChatCompletion>(@out.Completion);
        Assert.Equal("Yes, it's sorted.", completion.Text);
        Assert.Equal(ChatCompletion.StopReasonType.EndTurn, completion.StopReason);
        Assert.Equal(new Usage(inputTokens: 50, outputTokens: 20, cacheReadTokens: 850, cacheWriteTokens: 0), completion.Usage);
        Assert.Equal("qwen3-4b", completion.Model);
        Assert.Equal(TextBlock("Yes, it's sorted."), completion.RawContent);
    }

    [Fact]
    public async Task ReasoningDeltasAreNeverSpoken()
    {
        var body = """data: {"choices":[{"index":0,"delta":{"reasoning_content":"hmm"},"finish_reason":null}]}""" + "\n\n"
            + Stream(["Okay."]);
        var server = new MockServer([MockReply.Sse(body)]);
        var @out = await Collect(Client(server).Stream(ChatRequest.Talker()));
        Assert.Equal(["Okay."], @out.Deltas);
    }

    [Fact]
    public async Task TemplatesThatOpenThinkInThePrompt()
    {
        var server = new MockServer([MockReply.Sse(Stream(["let me see", "</think>", "\nGo ahead."]))]);
        var @out = await Collect(Client(server, startsInsideThink: true).Stream(ChatRequest.Talker()));
        Assert.Equal("Go ahead.", @out.Completion?.Text);
    }

    [Fact]
    public async Task LengthFinishMapsToMaxTokens()
    {
        var server = new MockServer([MockReply.Sse(Stream(["cut"], finish: "length"))]);
        Assert.Equal(ChatCompletion.StopReasonType.MaxTokens, (await Collect(Client(server).Stream(ChatRequest.Talker()))).Completion?.StopReason);
    }

    [Fact]
    public async Task StructuredOutputUsesResponseFormat()
    {
        var server = new MockServer([MockReply.Sse(Stream(["""{"ok":""", "true}"]))]);
        var schema = Json("""{"type": "object", "properties": {"ok": {"type": "boolean"}}}""");
        var request = ChatRequest.Talker();
        request.JsonSchema = schema;
        var @out = await Collect(Client(server).Stream(request));
        Assert.Equal("""{"ok":true}""", @out.Completion?.Text);
        Assert.Equal(Json("""
            {"type": "json_schema", "json_schema": {"name": "response", "schema": {"type": "object", "properties": {"ok": {"type": "boolean"}}}, "strict": true}}
            """), server.Requests[0].Json["response_format"]);
    }

    [Fact]
    public async Task RejectedResponseFormatFallsBackToPromptedJSON()
    {
        var server = new MockServer(
        [
            MockReply.Json(400, """{"error":{"message":"Unsupported parameter: response_format","type":"invalid_request_error"}}"""),
            MockReply.Sse(Stream(["Sure! ```json\n", """{"ok": true}""", "\n```"])),
        ]);
        var schema = Json("""{"type": "object"}""");
        var request = ChatRequest.Talker();
        request.JsonSchema = schema;
        var c = Client(server);
        var @out = await Collect(c.Stream(request));

        Assert.Equal("""{"ok": true}""", @out.Completion?.Text);
        Assert.True(c.UsesPromptedJSON);
        var retried = server.Requests[^1].Json;
        Assert.Null(retried["response_format"]);
        var system = Assert.IsType<string>(retried["messages"]?.ArrayValue?[0]["content"]?.StringValue);
        Assert.StartsWith("You are Sam, a calm interviewer.\n\nRespond with one JSON object", system);
        Assert.EndsWith("""{"type":"object"}""", system);
        Assert.Equal(2, server.Requests.Count);
    }

    [Fact]
    public async Task TheSchemaGoesIntoThePromptByDefault()
    {
        // mlx_lm.server 0.32 accepts response_format and ignores it, so a model sent only the
        // field never learns the fields the thinker and report prompts rely on.
        var server = new MockServer([MockReply.Sse(Stream(["""{"ok": true}"""]))]);
        var schema = Json("""{"type": "object", "properties": {"ok": {"type": "boolean"}}}""");
        var request = ChatRequest.Talker();
        request.JsonSchema = schema;
        await Collect(Client(server).Stream(request));

        var system = Assert.IsType<string>(SystemText(server));
        Assert.StartsWith("You are Sam, a calm interviewer.\n\nRespond with one JSON object", system);
        Assert.EndsWith(schema.CompactText, system);
        Assert.NotNull(server.Requests[0].Json["response_format"]);  // a server that honours it still gets it
    }

    [Fact]
    public async Task TrustingTheServerLeavesThePromptAlone()
    {
        var server = new MockServer([MockReply.Sse(Stream(["""{"ok": true}"""]))]);
        var request = ChatRequest.Talker();
        request.JsonSchema = Json("""{"type": "object"}""");
        await Collect(Client(server, schemaInPrompt: false).Stream(request));
        Assert.Equal("You are Sam, a calm interviewer.", SystemText(server));
        Assert.NotNull(server.Requests[0].Json["response_format"]);
    }

    [Fact]
    public async Task ASchemaAlreadyInThePromptIsNotSentTwice()
    {
        // A caller that already put the schema in its prompt (as the CLI did before the client
        // did it itself) shouldn't pay for it twice.
        var server = new MockServer([MockReply.Sse(Stream(["""{"ok": true}"""]))]);
        var schema = Json("""{"type": "object", "properties": {"ok": {"type": "boolean"}}}""");
        var request = ChatRequest.Talker();
        request.JsonSchema = schema;
        request.System.Add(new SystemBlock($"Answer in JSON matching:\n{schema.CompactText}"));
        await Collect(Client(server).Stream(request));
        var system = Assert.IsType<string>(SystemText(server));
        Assert.Equal(2, system.Split(schema.CompactText).Length);  // exactly one copy
        Assert.DoesNotContain("Respond with one JSON object", system);
    }

    [Fact]
    public async Task ARejectedResponseFormatPutsTheSchemaInThePromptEvenWhenTrusted()
    {
        var server = new MockServer(
        [
            MockReply.Json(422, """{"detail":"response_format: extra fields not permitted"}"""),
            MockReply.Sse(Stream(["""{"ok": true}"""])),
        ]);
        var request = ChatRequest.Talker();
        request.JsonSchema = Json("""{"type": "object"}""");
        var c = Client(server, schemaInPrompt: false);
        await Collect(c.Stream(request));
        Assert.True(c.UsesPromptedJSON);
        Assert.Equal("You are Sam, a calm interviewer.", SystemText(server, 0));
        Assert.True(SystemText(server, 1)?.EndsWith("""{"type":"object"}""") == true);
        Assert.Null(server.Requests[1].Json["response_format"]);
    }

    [Fact]
    public async Task SamplingIsSentOnlyWhenConfigured()
    {
        // Local servers decode greedily unless told otherwise; greedy decoding looped a 4B talker.
        var server = new MockServer([MockReply.Sse(Stream(["a"])), MockReply.Sse(Stream(["b"])), MockReply.Sse(Stream(["c"]))]);
        await Collect(Client(server, sampling: OpenAICompatibleClient.Sampling.Qwen3Instruct).Stream(ChatRequest.Talker()));
        var sampled = server.Requests[0].Json;
        Assert.Equal((JSONValue)0.7, sampled["temperature"]);
        Assert.Equal((JSONValue)0.8, sampled["top_p"]);
        Assert.Equal((JSONValue)20, sampled["top_k"]);

        await Collect(Client(server).Stream(ChatRequest.Talker()));
        var unsampled = server.Requests[1].Json;
        Assert.True(unsampled["temperature"] is null && unsampled["top_p"] is null && unsampled["top_k"] is null,
            "nothing sent leaves the server's own default");

        // A field left null can still come from extraBody, which never overrides one the client sets.
        await Collect(Client(
            server, extraBody: new() { ["top_k"] = 40, ["temperature"] = 0.1, ["min_p"] = 0.05 },
            sampling: new OpenAICompatibleClient.Sampling(temperature: 0.6)).Stream(ChatRequest.Talker()));
        var mixed = server.Requests[2].Json;
        Assert.Equal((JSONValue)0.6, mixed["temperature"]);
        Assert.Equal((JSONValue)40, mixed["top_k"]);
        Assert.Equal((JSONValue)0.05, mixed["min_p"]);
        Assert.Null(mixed["top_p"]);
    }

    [Fact]
    public async Task ErrorsMapForEachServerStyle()
    {
        (MockReply, ChatModelError)[] cases =
        [
            (MockReply.Json(404, """{"error":"model 'qwen9' not found"}"""), new ChatModelError.Http(404, null, "model 'qwen9' not found")),
            (MockReply.Json(400, """{"error":{"message":"bad","type":"invalid_request_error","code":null}}"""),
             new ChatModelError.Http(400, "invalid_request_error", "bad")),
            (MockReply.Json(422, """{"detail":"messages: field required"}"""), new ChatModelError.Http(422, null, "messages: field required")),
        ];
        foreach (var (reply, expected) in cases)
        {
            var server = new MockServer([reply]);
            var (_, error) = await CollectUntilError(Client(server).Stream(ChatRequest.Talker()));
            Assert.Equal(expected, error);
        }
    }

    [Fact]
    public async Task MidStreamErrorIsRaised()
    {
        var body = Chunk("Partial ") + """data: {"error":{"message":"out of memory","type":"server_error"}}""" + "\n\n";
        var server = new MockServer([MockReply.Sse(body)]);
        var (@out, error) = await CollectUntilError(Client(server).Stream(ChatRequest.Talker()));
        Assert.Equal(["Partial "], @out.Deltas);
        Assert.Equal(new ChatModelError.Http(500, "server_error", "out of memory"), error);
    }

    [Fact]
    public async Task SendsBearerKeyWhenConfigured()
    {
        var server = new MockServer([MockReply.Sse(Stream(["x"]))]);
        var c = new OpenAICompatibleClient(
            new OpenAICompatibleClient.ConfigurationType(baseURL: server.BaseURL.AppendingPath("v1"), apiKey: () => Task.FromResult("lm-studio")),
            server.Transport);
        await Collect(c.Stream(ChatRequest.Talker()));
        Assert.Equal("Bearer lm-studio", server.Requests[0].Header("authorization"));
        Assert.Equal((JSONValue)"claude-haiku-5-5", server.Requests[0].Json["model"]);
    }

    [Fact]
    public async Task CancellingStopsTheRequest()
    {
        var reply = MockReply.Sse(Chunk("Hmm"));
        reply.HoldOpen = true;
        var server = new MockServer([reply]);
        await foreach (var @event in Client(server).Stream(ChatRequest.Talker()))
        {
            if (@event is ChatEvent.TextDelta) break;
        }
        Assert.True(await server.WaitUntil(s => s.Cancellations == 1));
    }
}
