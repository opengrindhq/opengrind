using System.Text;
using OpenGrind.Core;

namespace OpenGrind.LLM.Tests;

/// The exact request body for every feature the talker, thinker and dossier use.
public class AnthropicWireTests
{
    private static (JSONValue Body, List<string> Betas) Render(ChatRequest request, SystemMessageMode mode = SystemMessageMode.Native)
    {
        var rendered = AnthropicWire.Render(request, mode, new AnthropicWire.Shape.Streaming());
        return (rendered.Body, rendered.Betas);
    }

    private static JSONValue Json(string text) => JSONValue.Parse(text);

    [Fact]
    public void TalkerRequestHasTheDocumentedShape()
    {
        var request = ChatRequest.Talker(messages:
        [
            ChatMessage.User("Hi, I'm ready."),
            ChatMessage.Assistant("Great. Here's the problem."),
            new ChatMessage(ChatMessage.RoleType.User, [new ContentBlock.Text("Can I assume it's sorted?")], cacheBreakpoint: true),
            ChatMessage.System("Clock: 41:30 left. Phase: clarify.", turnScoped: true),
        ]);
        var (body, betas) = Render(request);

        Assert.Equal(Json("""
            {
              "model": "claude-haiku-5-5",
              "max_tokens": 250,
              "stream": true,
              "system": [{"type": "text", "text": "You are Sam, a calm interviewer.", "cache_control": {"type": "ephemeral"}}],
              "messages": [
                {"role": "user", "content": [{"type": "text", "text": "Hi, I'm ready."}]},
                {"role": "assistant", "content": [{"type": "text", "text": "Great. Here's the problem."}]},
                {"role": "user", "content": [
                  {"type": "text", "text": "Can I assume it's sorted?", "cache_control": {"type": "ephemeral"}}
                ]},
                {"role": "system", "content": "Clock: 41:30 left. Phase: clarify.", "clear_at": "next_user_message"}
              ],
              "thinking": {"type": "disabled"},
              "output_config": {"effort": "low"}
            }
            """), body);
        Assert.Equal(["mid-conversation-system-clear-at-2026-08-21"], betas);
    }

    [Fact]
    public void NeverSendsSamplingParameters()
    {
        var (body, _) = Render(ChatRequest.Talker());
        foreach (var key in new[] { "temperature", "top_p", "top_k" }) Assert.Null(body[key]);
    }

    [Fact]
    public void DurableSystemMessageNeedsNoBeta()
    {
        var request = ChatRequest.Talker(messages:
        [
            ChatMessage.User("What if there are duplicates?"),
            ChatMessage.System("Clarification given: duplicates are allowed."),
            ChatMessage.Assistant("Duplicates can appear."),
            ChatMessage.User("Okay."),
        ]);
        var (body, betas) = Render(request);
        Assert.Empty(betas);
        Assert.Equal(Json("""{"role": "system", "content": "Clarification given: duplicates are allowed."}"""), body["messages"]?.ArrayValue?[1]);
    }

    [Fact]
    public void BreakpointOnTurnScopedMessageMovesToThePrecedingUserTurn()
    {
        var state = ChatMessage.System("state", turnScoped: true);
        state.CacheBreakpoint = true;
        var (body, _) = Render(ChatRequest.Talker(messages: [ChatMessage.User("question"), state]));
        var messages = Assert.IsType<List<JSONValue>>(body["messages"]?.ArrayValue);
        Assert.Equal(Json("""{"type": "ephemeral"}"""), messages[0]["content"]?.ArrayValue?[0]["cache_control"]);
        Assert.Null(messages[1]["cache_control"]);
        Assert.Equal((JSONValue)"state", messages[1]["content"]);
    }

    [Fact]
    public void ThinkingFollowsThePerModelTable()
    {
        JSONValue? Thinking(string model, ThinkingMode mode, Effort? effort = Effort.High) =>
            Render(ChatRequest.Talker(model: model, thinking: mode, effort: effort)).Body["thinking"];
        Assert.Equal(Json("""{"type": "disabled"}"""), Thinking("claude-haiku-5-5", ThinkingMode.Disabled));
        Assert.Equal(Json("""{"type": "between_tools"}"""), Thinking("claude-sonnet-5-5", ThinkingMode.Disabled));
        Assert.Null(Thinking("claude-opus-5-5", ThinkingMode.Disabled));
        Assert.Null(Thinking("claude-opus-5-5", ThinkingMode.Disabled, effort: Effort.Max));
        foreach (var model in new[] { "claude-haiku-5-5", "claude-sonnet-5-5", "claude-opus-5-5" })
        {
            Assert.Equal(Json("""{"type": "adaptive"}"""), Thinking(model, ThinkingMode.Adaptive));
            Assert.Null(Thinking(model, ThinkingMode.ProviderDefault));
        }
        // Unknown models get the caller's choice unchanged.
        Assert.Equal(Json("""{"type": "disabled"}"""), Thinking("claude-future-9", ThinkingMode.Disabled, effort: Effort.Max));
    }

    [Theory]
    [InlineData("claude-haiku-5-5", Effort.Xhigh)]
    [InlineData("claude-haiku-5-5", Effort.Max)]
    [InlineData("claude-sonnet-5-5", Effort.Xhigh)]
    [InlineData("claude-sonnet-5-5", Effort.Max)]
    public void ThinkingOffAboveHighEffortFailsBeforeSending(string model, Effort effort)
    {
        Assert.ThrowsAny<ChatModelError>(() => Render(ChatRequest.Talker(model: model, thinking: ThinkingMode.Disabled, effort: effort)));
    }

    [Fact]
    public void StructuredOutputAndEffortShareOutputConfig()
    {
        var schema = Json("""
            {"type": "object", "properties": {"summary": {"type": "string"}}, "required": ["summary"], "additionalProperties": false}
            """);
        var request = new ChatRequest(
            "claude-sonnet-5-5", [new SystemBlock("dossier", cache: true)], [ChatMessage.User("turn 3 delta")],
            maxTokens: 4000, ChatRequest.PurposeType.Thinker, ThinkingMode.Adaptive, Effort.Medium, schema, ["</notebook>"]);
        var (body, _) = Render(request);
        var expected = new Dictionary<string, JSONValue>
        {
            ["effort"] = "medium",
            ["format"] = new Dictionary<string, JSONValue> { ["type"] = "json_schema", ["schema"] = schema },
        };
        Assert.Equal((JSONValue)expected, body["output_config"]);
        Assert.Equal(Json("""["</notebook>"]"""), body["stop_sequences"]);
    }

    /// The thinker's request: the interview log's blocks with
    /// the breakpoint on the last one, then a durable system message with the run's state after
    /// the breakpoint. It needs no beta. Folded, for a model without system messages, the state
    /// joins the log's user turn after it and the breakpoint stays on the log.
    [Fact]
    public void ThinkerLogIsCachedAndItsStateFollowsUncached()
    {
        var request = new ChatRequest(
            "claude-sonnet-5-5", [new SystemBlock("rules and dossier", cache: true)],
            [new ChatMessage(ChatMessage.RoleType.User, [new ContentBlock.Text("log 1"), new ContentBlock.Text("log 2")], cacheBreakpoint: true),
             ChatMessage.System("state")],
            maxTokens: 8000, ChatRequest.PurposeType.Thinker, ThinkingMode.Adaptive, Effort.Medium);
        const string log1 = """{"type": "text", "text": "log 1"}""";
        const string log2 = """{"type": "text", "text": "log 2", "cache_control": {"type": "ephemeral"}}""";
        foreach (var mode in new[] { SystemMessageMode.Native, SystemMessageMode.FoldTurnScoped })
        {
            var (body, betas) = Render(request, mode);
            Assert.Empty(betas);
            Assert.True(
                Json($$"""[{"role": "user", "content": [{{log1}}, {{log2}}]}, {"role": "system", "content": "state"}]""")
                    .Equals(body["messages"]),
                mode.ToString());
        }
        var (folded, _) = Render(request, SystemMessageMode.FoldAll);
        Assert.Equal(Json($$"""
            [{"role": "user", "content": [{{log1}}, {{log2}}, {"type": "text", "text": "<interviewer_state>\nstate\n</interviewer_state>"}]}]
            """), folded["messages"]);
    }

    [Fact]
    public void RawBlocksReplayVerbatimAndBreakpointsSkipThinking()
    {
        var thinking = Json("""{"type": "thinking", "thinking": "", "signature": "EqQBCgIYAhIM"}""");
        var redacted = Json("""{"type": "redacted_thinking", "data": "EmwKAhgB"}""");
        var assistant = new ChatMessage(ChatMessage.RoleType.Assistant, [new ContentBlock.Raw(thinking), new ContentBlock.Raw(redacted)]);
        assistant.CacheBreakpoint = true;
        var request = new ChatRequest(
            "claude-sonnet-5-5", [], [ChatMessage.User("a"), assistant, ChatMessage.User("b")], maxTokens: 100, ChatRequest.PurposeType.Thinker);
        var (body, _) = Render(request);
        var replayed = Assert.IsType<List<JSONValue>>(body["messages"]?.ArrayValue?[1]["content"]?.ArrayValue);
        Assert.Equal([thinking, redacted], replayed);  // untouched: no block can carry the marker

        var mixed = new ChatMessage(
            ChatMessage.RoleType.Assistant, [new ContentBlock.Raw(thinking), new ContentBlock.Raw(Json("""{"type": "text", "text": "{}"}"""))]);
        mixed.CacheBreakpoint = true;
        var (body2, _) = Render(new ChatRequest(
            "claude-sonnet-5-5", [], [ChatMessage.User("a"), mixed, ChatMessage.User("b")], maxTokens: 100, ChatRequest.PurposeType.Thinker));
        var blocks = Assert.IsType<List<JSONValue>>(body2["messages"]?.ArrayValue?[1]["content"]?.ArrayValue);
        Assert.Equal(thinking, blocks[0]);
        Assert.Equal(Json("""{"type": "text", "text": "{}", "cache_control": {"type": "ephemeral"}}"""), blocks[1]);
    }

    [Fact]
    public void AssistantPrefillIsRejectedLocally()
    {
        var request = ChatRequest.Talker(messages: [ChatMessage.User("hi"), ChatMessage.Assistant("Sure, ")]);
        Assert.ThrowsAny<ChatModelError>(() => Render(request));
    }

    [Fact]
    public void MisplacedSystemMessageIsRejectedLocally()
    {
        // A system message followed by another user turn is a 400 on the API; catching it
        // here keeps it from being mistaken for "system messages unsupported".
        var request = ChatRequest.Talker(messages: [ChatMessage.User("a"), ChatMessage.System("s", turnScoped: true), ChatMessage.User("b")]);
        Assert.ThrowsAny<ChatModelError>(() => Render(request));
        Assert.ThrowsAny<ChatModelError>(() => Render(ChatRequest.Talker(messages: [ChatMessage.System("first"), ChatMessage.User("a")])));
    }

    [Fact]
    public void AtMostFourBreakpointsKeepingSystemAndTheLatest()
    {
        var messages = new List<ChatMessage>();
        for (var i = 0; i < 6; i++)
        {
            messages.Add(new ChatMessage(ChatMessage.RoleType.User, [new ContentBlock.Text($"u{i}")], cacheBreakpoint: true));
            messages.Add(ChatMessage.Assistant($"a{i}"));
        }
        messages.Add(ChatMessage.User("last"));
        var request = new ChatRequest(
            "claude-haiku-5-5", [new SystemBlock("rules", cache: true), new SystemBlock("dossier", cache: true)],
            messages, maxTokens: 10, ChatRequest.PurposeType.Talker);
        var data = AnthropicWire.Render(request, SystemMessageMode.Native, new AnthropicWire.Shape.Streaming()).Data;
        var text = Encoding.UTF8.GetString(data);
        Assert.Equal(4, text.Split("cache_control").Length - 1);
        var (body, _) = Render(request);
        var marked = (body["messages"]?.ArrayValue ?? [])
            .Select(m => m["content"]?.ArrayValue?.FirstOrDefault())
            .Where(block => block is not null && block["cache_control"] is not null)
            .Select(block => block!["text"]?.StringValue)
            .ToList();
        Assert.Equal(["u4", "u5"], marked);
    }

    [Fact]
    public void EmptyTextBlocksAreDropped()
    {
        var request = ChatRequest.Talker(messages:
            [new ChatMessage(ChatMessage.RoleType.User, [new ContentBlock.Text(""), new ContentBlock.Text("hello")])]);
        var (body, _) = Render(request);
        Assert.Equal(Json("""[{"type": "text", "text": "hello"}]"""), body["messages"]?.ArrayValue?[0]["content"]);
    }

    [Fact]
    public void FoldTurnScopedKeepsDurableSystemMessagesNative()
    {
        var request = ChatRequest.Talker(messages:
        [
            ChatMessage.User("q1"), ChatMessage.System("durable"), ChatMessage.Assistant("a1"),
            new ChatMessage(ChatMessage.RoleType.User, [new ContentBlock.Text("q2")], cacheBreakpoint: true),
            ChatMessage.System("state", turnScoped: true),
        ]);
        var (body, betas) = Render(request, SystemMessageMode.FoldTurnScoped);
        Assert.Empty(betas);
        var messages = Assert.IsType<List<JSONValue>>(body["messages"]?.ArrayValue);
        Assert.Equal(4, messages.Count);
        Assert.Equal(Json("""{"role": "system", "content": "durable"}"""), messages[1]);
        Assert.Equal(Json("""
            {"role": "user", "content": [
              {"type": "text", "text": "q2", "cache_control": {"type": "ephemeral"}},
              {"type": "text", "text": "<interviewer_state>\nstate\n</interviewer_state>"}
            ]}
            """), messages[3]);
    }

    [Fact]
    public void FoldAllKeepsEarlierCopiesAndAlternation()
    {
        var request = ChatRequest.Talker(messages:
        [
            ChatMessage.User("q1"), ChatMessage.System("state 1", turnScoped: true), ChatMessage.Assistant("a1"),
            ChatMessage.User("q2"), ChatMessage.System("clarified"), ChatMessage.System("state 2", turnScoped: true),
        ]);
        var (body, betas) = Render(request, SystemMessageMode.FoldAll);
        Assert.Empty(betas);
        var messages = Assert.IsType<List<JSONValue>>(body["messages"]?.ArrayValue);
        Assert.Equal(["user", "assistant", "user"], messages.Select(m => m["role"]?.StringValue).ToList());
        Assert.Equal(
            ["q1", "<interviewer_state>\nstate 1\n</interviewer_state>"],
            messages[0]["content"]?.ArrayValue?.Select(b => b["text"]?.StringValue).ToList());
        Assert.Equal(
            ["q2", "<interviewer_state>\nclarified\n</interviewer_state>", "<interviewer_state>\nstate 2\n</interviewer_state>"],
            messages[2]["content"]?.ArrayValue?.Select(b => b["text"]?.StringValue).ToList());
    }

    [Fact]
    public void PrimeCacheShapeDropsStreamAndFormatButKeepsThinkingAndEffort()
    {
        var request = ChatRequest.Talker(thinking: ThinkingMode.Disabled, effort: Effort.Low);
        request.JsonSchema = Json("""{"type": "object"}""");
        var body = AnthropicWire.Render(request, SystemMessageMode.Native, new AnthropicWire.Shape.PrimeCache(0)).Body;
        Assert.Null(body["stream"]);
        Assert.Equal((JSONValue)0, body["max_tokens"]);
        Assert.Equal(Json("""{"effort": "low"}"""), body["output_config"]);
        Assert.Equal(Json("""{"type": "disabled"}"""), body["thinking"]);
    }

    [Fact]
    public void SerializationIsDeterministic()
    {
        var request = ChatRequest.Talker(messages: [ChatMessage.User("a"), ChatMessage.System("b", turnScoped: true)]);
        var a = AnthropicWire.Render(request, SystemMessageMode.Native, new AnthropicWire.Shape.Streaming()).Data;
        var b = AnthropicWire.Render(request, SystemMessageMode.Native, new AnthropicWire.Shape.Streaming()).Data;
        Assert.Equal(a, b);
    }
}
