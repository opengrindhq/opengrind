import Foundation
import OpenGrindCore
import Testing
@testable import OpenGrindLLM

/// The plan's server asks for two headers on every call, and answers its own refusals as `{error: {code, message}}` with no type.
@Suite("Extra headers and the plan's error shape")
struct ExtraHeadersTests {
    static let extra = ["OpenGrind-Client": "mac/1.2.3", "OpenGrind-Role": "thinker"]
    static let refusal = MockReply.json(402, #"{"error":{"code":"used_up","message":"Used up."}}"#)

    private func drain(_ model: any ChatModel, _ request: ChatRequest = .talker()) async -> Error? {
        do { for try await _ in model.stream(request) {}; return nil } catch { return error }
    }

    @Test func claudeSendsThemAndKeepsItsOwn() async throws {
        let server = MockServer(replies: [Self.refusal])
        let client = AnthropicClient(
            configuration: .init(apiKey: { "sess" }, baseURL: server.baseURL, idleTimeout: 5, retryPolicy: .none,
                                 extraHeaders: Self.extra.merging(["x-api-key": "must-not-win"]) { $1 }),
            transport: server.transport)
        let error = await drain(client)
        let request = try #require(server.requests.first)
        #expect(request.header("OpenGrind-Client") == "mac/1.2.3")
        #expect(request.header("OpenGrind-Role") == "thinker")
        #expect(request.header("x-api-key") == "sess", "a header the client sets is never overridden")
        #expect(error as? ChatModelError == .http(status: 402, type: "used_up", message: "Used up."))
    }

    @Test func chatSendsThemAndReadsTheCodeAsTheType() async throws {
        let server = MockServer(replies: [Self.refusal])
        let client = OpenAICompatibleClient(
            configuration: .init(baseURL: server.baseURL.appending(path: "v1/ai/chat"), apiKey: { "sess" }, model: "m", idleTimeout: 5,
                                 extraHeaders: Self.extra),
            transport: server.transport)
        let error = await drain(client)
        let request = try #require(server.requests.first)
        #expect(request.url.path == "/v1/ai/chat/chat/completions")
        #expect(request.header("OpenGrind-Role") == "thinker")
        #expect(request.header("authorization") == "Bearer sess")
        #expect(error as? ChatModelError == .http(status: 402, type: "used_up", message: "Used up."))
    }

    @Test func geminiSendsThemAndReadsTheCodeAsTheType() async throws {
        let server = MockServer(replies: [.json(429, #"{"error":{"code":"daily_limit","message":"Tomorrow."}}"#)])
        let client = GeminiClient(
            configuration: .init(apiKey: { "sess" }, baseURL: server.baseURL.appending(path: "v1/ai/gemini"), idleTimeout: 5,
                                 retryPolicy: .none, extraHeaders: Self.extra),
            transport: server.transport)
        let error = await drain(client, .talker(model: "gemini-3.8-flash"))
        let request = try #require(server.requests.first)
        #expect(request.url.path == "/v1/ai/gemini/v1beta/models/gemini-3.8-flash:streamGenerateContent")
        #expect(request.header("OpenGrind-Client") == "mac/1.2.3")
        #expect(request.header("x-goog-api-key") == "sess")
        #expect(error as? ChatModelError == .http(status: 429, type: "daily_limit", message: "Tomorrow."))
    }

    @Test func noExtraHeadersChangesNothing() async throws {
        let server = MockServer(replies: [Self.refusal])
        let client = AnthropicClient(configuration: .init(apiKey: { "k" }, baseURL: server.baseURL, idleTimeout: 5, retryPolicy: .none),
                                     transport: server.transport)
        _ = await drain(client)
        #expect(server.requests.first?.header("OpenGrind-Client") == nil)
    }
}
