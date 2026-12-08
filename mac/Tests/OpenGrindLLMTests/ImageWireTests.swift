import Foundation
import OpenGrindCore
import Testing
@testable import OpenGrindLLM

/// The whiteboard's picture on each provider's wire, and which models are sent one. Field names are from each API's image-input documentation.
@Suite struct ImageWireTests {
    static let png = Data([0x89, 0x50, 0x4E, 0x47, 1, 2, 3])
    static var base64: String { png.base64EncodedString() }

    /// A talker turn ending in the board line and its picture, then the live state.
    static func request(model: String) -> ChatRequest {
        .talker(model: model, messages: [
            .user("Hi."),
            .assistant("Hello."),
            ChatMessage(role: .user, content: [
                .text("Here's my tree."), .text("[the whiteboard as it is now, 12:30]"), .image(png, mediaType: "image/png"),
            ], cacheBreakpoint: true),
            .system("Clock: 32:30 left.", turnScoped: true),
        ])
    }

    @Test func claudeGetsABase64ImageBlockCarryingTheBreakpoint() throws {
        let body = try AnthropicWire.render(Self.request(model: "claude-haiku-5-5"), mode: .native, shape: .streaming).body
        let content = try #require(body["messages"]?.arrayValue?[2]["content"]?.arrayValue)
        #expect(content.count == 3)
        #expect(content[2] == [
            "type": "image",
            "source": ["type": "base64", "media_type": "image/png", "data": .string(Self.base64)],
            "cache_control": ["type": "ephemeral"],
        ])
    }

    @Test func geminiGetsInlineDataBetweenTheTextParts() throws {
        let body = GeminiWire.render(Self.request(model: "gemini-3.8-flash"), fallbacks: .init(), maxOutputTokens: nil)
        let contents = try #require(body["contents"]?.arrayValue)
        #expect(contents.count == 3)
        #expect(contents[2]["parts"] == [
            ["text": "Here's my tree."],
            ["text": "[the whiteboard as it is now, 12:30]"],
            ["inline_data": ["mime_type": "image/png", "data": .string(Self.base64)]],
            ["text": "<interviewer_state>\nClock: 32:30 left.\n</interviewer_state>"],
        ])
    }

    @Test func openAIResponsesGetsAnInputImageWithoutABreakpoint() throws {
        let body = OpenAIResponsesWire.render(Self.request(model: "gpt-6.1-terra"), fallbacks: .init(), maxOutputTokens: nil)
        let input = try #require(body["input"]?.arrayValue)
        let content = try #require(input.last?["content"]?.arrayValue)
        #expect(content.count == 4)
        #expect(content[2] == [
            "type": "input_image", "image_url": .string("data:image/png;base64,\(Self.base64)"), "detail": "high",
        ])
        // Text blocks of the cached turn keep their breakpoints.
        #expect(content[1]["prompt_cache_breakpoint"] != nil)
        #expect(content[3]["type"] == "input_text")
    }

    @Test func chatCompletionsUseContentPartsOnlyForATurnWithAPicture() throws {
        let client = OpenAICompatibleClient(configuration: .init(model: "qwen3-vl"))
        let body = client.render(Self.request(model: "claude-haiku-5-5"), serverRejectedSchema: false)
        let messages = try #require(body["messages"]?.arrayValue)
        #expect(messages[1] == ["role": "user", "content": "Hi."])
        #expect(messages[3] == ["role": "user", "content": [
            ["type": "text", "text": "Here's my tree."],
            ["type": "text", "text": "[the whiteboard as it is now, 12:30]"],
            ["type": "image_url", "image_url": ["url": .string("data:image/png;base64,\(Self.base64)")]],
            ["type": "text", "text": "<interviewer_state>\nClock: 32:30 left.\n</interviewer_state>"],
        ]])
    }

    @Test func picturesGoOnlyToCloudModelsTheTablesKnow() {
        let claude = AnthropicClient(configuration: .init(apiKey: { "k" }))
        #expect(claude.acceptsImages(model: "claude-haiku-5-5") && claude.acceptsImages(model: "claude-opus-5-5"))
        #expect(!claude.acceptsImages(model: "claude-unknown-9"))

        let gemini = GeminiClient(configuration: .init(apiKey: { "k" }))
        #expect(gemini.acceptsImages(model: "gemini-3.8-flash") && gemini.acceptsImages(model: "models/gemini-4-argon"))
        #expect(!gemini.acceptsImages(model: "gemma-4-27b"))

        let openai = OpenAIResponsesClient(configuration: .init(apiKey: { "k" }))
        #expect(openai.acceptsImages(model: "gpt-6.1-sol") && openai.acceptsImages(model: "gpt-6.1-sol-2026-09-01"))
        #expect(!openai.acceptsImages(model: "gpt-7-nova"))

        // A local or hosted OpenAI-compatible server's model may be anything.
        let local = OpenAICompatibleClient(configuration: .init(model: "qwen3-vl"))
        #expect(!local.acceptsImages(model: "qwen3-vl") && !local.acceptsImages(model: "claude-haiku-5-5"))
        #expect(!ScriptedChatModel("x").acceptsImages(model: "claude-haiku-5-5"))
        #expect(ScriptedChatModel(script: .sequence([]), seesImages: true).acceptsImages(model: "anything"))
    }
}
