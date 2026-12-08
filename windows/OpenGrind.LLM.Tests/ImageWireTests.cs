using OpenGrind.Core;

namespace OpenGrind.LLM.Tests;

/// The whiteboard's picture on each provider's wire, and which models are sent one. Field names are from each API's image-input documentation.
public class ImageWireTests
{
    private static readonly byte[] Png = [0x89, 0x50, 0x4E, 0x47, 1, 2, 3];
    private static string Base64 => Convert.ToBase64String(Png);

    private static JSONValue Json(string text) => JSONValue.Parse(text.Replace("BASE64", Base64));

    /// A talker turn ending in the board line and its picture, then the live state.
    private static ChatRequest Request(string model) =>
        ChatRequest.Talker(model: model, messages:
        [
            ChatMessage.User("Hi."),
            ChatMessage.Assistant("Hello."),
            new ChatMessage(
                ChatMessage.RoleType.User,
                [new ContentBlock.Text("Here's my tree."), new ContentBlock.Text("[the whiteboard as it is now, 12:30]"), new ContentBlock.Image(Png, "image/png")],
                cacheBreakpoint: true),
            ChatMessage.System("Clock: 32:30 left.", turnScoped: true),
        ]);

    [Fact]
    public void ClaudeGetsABase64ImageBlockCarryingTheBreakpoint()
    {
        var body = AnthropicWire.Render(Request("claude-haiku-5-5"), SystemMessageMode.Native, new AnthropicWire.Shape.Streaming()).Body;
        var content = Assert.IsType<List<JSONValue>>(body["messages"]?.ArrayValue?[2]["content"]?.ArrayValue);
        Assert.Equal(3, content.Count);
        Assert.Equal(Json("""
            {
              "type": "image",
              "source": {"type": "base64", "media_type": "image/png", "data": "BASE64"},
              "cache_control": {"type": "ephemeral"}
            }
            """), content[2]);
    }

    [Fact]
    public void GeminiGetsInlineDataBetweenTheTextParts()
    {
        var body = GeminiWire.Render(Request("gemini-3.8-flash"), new GeminiWire.Fallbacks(), null);
        var contents = Assert.IsType<List<JSONValue>>(body["contents"]?.ArrayValue);
        Assert.Equal(3, contents.Count);
        Assert.Equal(Json("""
            [
              {"text": "Here's my tree."},
              {"text": "[the whiteboard as it is now, 12:30]"},
              {"inline_data": {"mime_type": "image/png", "data": "BASE64"}},
              {"text": "<interviewer_state>\nClock: 32:30 left.\n</interviewer_state>"}
            ]
            """), contents[2]["parts"]);
    }

    [Fact]
    public void OpenAIResponsesGetsAnInputImageWithoutABreakpoint()
    {
        var body = OpenAIResponsesWire.Render(Request("gpt-6.1-terra"), new OpenAIResponsesWire.Fallbacks(), null);
        var input = Assert.IsType<List<JSONValue>>(body["input"]?.ArrayValue);
        var content = Assert.IsType<List<JSONValue>>(input[^1]["content"]?.ArrayValue);
        Assert.Equal(4, content.Count);
        Assert.Equal(Json("""
            {"type": "input_image", "image_url": "data:image/png;base64,BASE64", "detail": "high"}
            """), content[2]);
        // Text blocks of the cached turn keep their breakpoints.
        Assert.NotNull(content[1]["prompt_cache_breakpoint"]);
        Assert.Equal((JSONValue)"input_text", content[3]["type"]);
    }

    [Fact]
    public void ChatCompletionsUseContentPartsOnlyForATurnWithAPicture()
    {
        var client = new OpenAICompatibleClient(new OpenAICompatibleClient.ConfigurationType(model: "qwen3-vl"));
        var body = client.Render(Request("claude-haiku-5-5"), serverRejectedSchema: false);
        var messages = Assert.IsType<List<JSONValue>>(body["messages"]?.ArrayValue);
        Assert.Equal(Json("""{"role": "user", "content": "Hi."}"""), messages[1]);
        Assert.Equal(Json("""
            {"role": "user", "content": [
              {"type": "text", "text": "Here's my tree."},
              {"type": "text", "text": "[the whiteboard as it is now, 12:30]"},
              {"type": "image_url", "image_url": {"url": "data:image/png;base64,BASE64"}},
              {"type": "text", "text": "<interviewer_state>\nClock: 32:30 left.\n</interviewer_state>"}
            ]}
            """), messages[3]);
    }

    [Fact]
    public void PicturesGoOnlyToCloudModelsTheTablesKnow()
    {
        var claude = new AnthropicClient(new AnthropicClient.ConfigurationType(() => Task.FromResult("k")));
        Assert.True(claude.AcceptsImages("claude-haiku-5-5") && claude.AcceptsImages("claude-opus-5-5"));
        Assert.False(claude.AcceptsImages("claude-unknown-9"));

        var gemini = new GeminiClient(new GeminiClient.ConfigurationType(() => Task.FromResult("k")));
        Assert.True(gemini.AcceptsImages("gemini-3.8-flash") && gemini.AcceptsImages("models/gemini-4-argon"));
        Assert.False(gemini.AcceptsImages("gemma-4-27b"));

        var openai = new OpenAIResponsesClient(new OpenAIResponsesClient.ConfigurationType(() => Task.FromResult("k")));
        Assert.True(openai.AcceptsImages("gpt-6.1-sol") && openai.AcceptsImages("gpt-6.1-sol-2026-09-01"));
        Assert.False(openai.AcceptsImages("gpt-7-nova"));

        // A local or hosted OpenAI-compatible server's model may be anything.
        var local = new OpenAICompatibleClient(new OpenAICompatibleClient.ConfigurationType(model: "qwen3-vl"));
        Assert.True(!local.AcceptsImages("qwen3-vl") && !local.AcceptsImages("claude-haiku-5-5"));
        Assert.False(new ScriptedChatModel("x").AcceptsImages("claude-haiku-5-5"));
        Assert.True(new ScriptedChatModel(new ScriptedChatModel.Script.Sequence([]), seesImages: true).AcceptsImages("anything"));
    }
}
