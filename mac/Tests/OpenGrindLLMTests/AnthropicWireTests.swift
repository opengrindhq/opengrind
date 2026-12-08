import Foundation
import OpenGrindCore
import Testing
@testable import OpenGrindLLM

/// The exact request body for every feature the talker, thinker and dossier use.
@Suite struct AnthropicWireTests {
    private func render(_ request: ChatRequest, mode: SystemMessageMode = .native) throws -> (JSONValue, [String]) {
        let rendered = try AnthropicWire.render(request, mode: mode, shape: .streaming)
        return (rendered.body, rendered.betas)
    }

    @Test func talkerRequestHasTheDocumentedShape() throws {
        let request = ChatRequest.talker(messages: [
            .user("Hi, I'm ready."),
            .assistant("Great. Here's the problem."),
            ChatMessage(role: .user, content: [.text("Can I assume it's sorted?")], cacheBreakpoint: true),
            .system("Clock: 41:30 left. Phase: clarify.", turnScoped: true),
        ])
        let (body, betas) = try render(request)

        #expect(body == [
            "model": "claude-haiku-5-5",
            "max_tokens": 250,
            "stream": true,
            "system": [["type": "text", "text": "You are Sam, a calm interviewer.", "cache_control": ["type": "ephemeral"]]],
            "messages": [
                ["role": "user", "content": [["type": "text", "text": "Hi, I'm ready."]]],
                ["role": "assistant", "content": [["type": "text", "text": "Great. Here's the problem."]]],
                ["role": "user", "content": [
                    ["type": "text", "text": "Can I assume it's sorted?", "cache_control": ["type": "ephemeral"]],
                ]],
                ["role": "system", "content": "Clock: 41:30 left. Phase: clarify.", "clear_at": "next_user_message"],
            ],
            "thinking": ["type": "disabled"],
            "output_config": ["effort": "low"],
        ])
        #expect(betas == ["mid-conversation-system-clear-at-2026-08-21"])
    }

    @Test func neverSendsSamplingParameters() throws {
        let (body, _) = try render(.talker())
        for key in ["temperature", "top_p", "top_k"] { #expect(body[key] == nil) }
    }

    @Test func durableSystemMessageNeedsNoBeta() throws {
        let request = ChatRequest.talker(messages: [
            .user("What if there are duplicates?"),
            .system("Clarification given: duplicates are allowed."),
            .assistant("Duplicates can appear."),
            .user("Okay."),
        ])
        let (body, betas) = try render(request)
        #expect(betas.isEmpty)
        #expect(body["messages"]?.arrayValue?[1] == ["role": "system", "content": "Clarification given: duplicates are allowed."])
    }

    @Test func breakpointOnTurnScopedMessageMovesToThePrecedingUserTurn() throws {
        var state = ChatMessage.system("state", turnScoped: true)
        state.cacheBreakpoint = true
        let (body, _) = try render(.talker(messages: [.user("question"), state]))
        let messages = try #require(body["messages"]?.arrayValue)
        #expect(messages[0]["content"]?.arrayValue?[0]["cache_control"] == ["type": "ephemeral"])
        #expect(messages[1]["cache_control"] == nil)
        #expect(messages[1]["content"] == "state")
    }

    @Test func thinkingFollowsThePerModelTable() throws {
        func thinking(_ model: String, _ mode: ThinkingMode, effort: Effort? = .high) throws -> JSONValue? {
            try render(.talker(model: model, thinking: mode, effort: effort)).0["thinking"]
        }
        #expect(try thinking("claude-haiku-5-5", .disabled) == ["type": "disabled"])
        #expect(try thinking("claude-sonnet-5-5", .disabled) == ["type": "between_tools"])
        #expect(try thinking("claude-opus-5-5", .disabled) == nil)
        #expect(try thinking("claude-opus-5-5", .disabled, effort: .max) == nil)
        for model in ["claude-haiku-5-5", "claude-sonnet-5-5", "claude-opus-5-5"] {
            #expect(try thinking(model, .adaptive) == ["type": "adaptive"])
            #expect(try thinking(model, .providerDefault) == nil)
        }
        // Unknown models get the caller's choice unchanged.
        #expect(try thinking("claude-future-9", .disabled, effort: .max) == ["type": "disabled"])
    }

    @Test(arguments: ["claude-haiku-5-5", "claude-sonnet-5-5"], [Effort.xhigh, .max])
    func thinkingOffAboveHighEffortFailsBeforeSending(model: String, effort: Effort) {
        #expect(throws: ChatModelError.self) { try render(.talker(model: model, thinking: .disabled, effort: effort)) }
    }

    @Test func structuredOutputAndEffortShareOutputConfig() throws {
        let schema: JSONValue = [
            "type": "object", "properties": ["summary": ["type": "string"]], "required": ["summary"],
            "additionalProperties": false,
        ]
        let request = ChatRequest(
            model: "claude-sonnet-5-5", system: [SystemBlock("dossier", cache: true)], messages: [.user("turn 3 delta")],
            maxTokens: 4000, thinking: .adaptive, effort: .medium, jsonSchema: schema, stopSequences: ["</notebook>"],
            purpose: .thinker)
        let (body, _) = try render(request)
        #expect(body["output_config"] == ["effort": "medium", "format": ["type": "json_schema", "schema": schema]])
        #expect(body["stop_sequences"] == ["</notebook>"])
    }

    /// The thinker's request (amendment of 30 Oct 2026): the interview log's blocks with
    /// the breakpoint on the last one, then a durable system message with the run's state after
    /// the breakpoint. It needs no beta. Folded, for a model without system messages, the state
    /// joins the log's user turn after it and the breakpoint stays on the log.
    @Test func thinkerLogIsCachedAndItsStateFollowsUncached() throws {
        let request = ChatRequest(
            model: "claude-sonnet-5-5", system: [SystemBlock("rules and dossier", cache: true)],
            messages: [ChatMessage(role: .user, content: [.text("log 1"), .text("log 2")], cacheBreakpoint: true), .system("state")],
            maxTokens: 8000, thinking: .adaptive, effort: .medium, purpose: .thinker)
        let log1: JSONValue = ["type": "text", "text": "log 1"]
        let log2: JSONValue = ["type": "text", "text": "log 2", "cache_control": ["type": "ephemeral"]]
        for mode in [SystemMessageMode.native, .foldTurnScoped] {
            let (body, betas) = try render(request, mode: mode)
            #expect(betas.isEmpty)
            #expect(body["messages"] == [["role": "user", "content": [log1, log2]], ["role": "system", "content": "state"]], "\(mode)")
        }
        let (folded, _) = try render(request, mode: .foldAll)
        #expect(folded["messages"] == [["role": "user", "content": [
            log1, log2, ["type": "text", "text": "<interviewer_state>\nstate\n</interviewer_state>"],
        ]]])
    }

    @Test func rawBlocksReplayVerbatimAndBreakpointsSkipThinking() throws {
        let thinking: JSONValue = ["type": "thinking", "thinking": "", "signature": "EqQBCgIYAhIM"]
        let redacted: JSONValue = ["type": "redacted_thinking", "data": "EmwKAhgB"]
        var assistant = ChatMessage(role: .assistant, content: [.raw(thinking), .raw(redacted)])
        assistant.cacheBreakpoint = true
        let request = ChatRequest(
            model: "claude-sonnet-5-5", system: [], messages: [.user("a"), assistant, .user("b")], maxTokens: 100,
            purpose: .thinker)
        let (body, _) = try render(request)
        let replayed = try #require(body["messages"]?.arrayValue?[1]["content"]?.arrayValue)
        #expect(replayed == [thinking, redacted])  // untouched: no block can carry the marker

        var mixed = ChatMessage(role: .assistant, content: [.raw(thinking), .raw(["type": "text", "text": "{}"])])
        mixed.cacheBreakpoint = true
        let (body2, _) = try render(ChatRequest(model: "claude-sonnet-5-5", system: [], messages: [.user("a"), mixed, .user("b")],
                                                maxTokens: 100, purpose: .thinker))
        let blocks = try #require(body2["messages"]?.arrayValue?[1]["content"]?.arrayValue)
        #expect(blocks[0] == thinking)
        #expect(blocks[1] == ["type": "text", "text": "{}", "cache_control": ["type": "ephemeral"]])
    }

    @Test func assistantPrefillIsRejectedLocally() {
        let request = ChatRequest.talker(messages: [.user("hi"), .assistant("Sure, ")])
        #expect(throws: ChatModelError.self) { try render(request) }
    }

    @Test func misplacedSystemMessageIsRejectedLocally() {
        // A system message followed by another user turn is a 400 on the API; catching it
        // here keeps it from being mistaken for "system messages unsupported".
        let request = ChatRequest.talker(messages: [.user("a"), .system("s", turnScoped: true), .user("b")])
        #expect(throws: ChatModelError.self) { try render(request) }
        #expect(throws: ChatModelError.self) { try render(.talker(messages: [.system("first"), .user("a")])) }
    }

    @Test func atMostFourBreakpointsKeepingSystemAndTheLatest() throws {
        var messages: [ChatMessage] = []
        for i in 0..<6 {
            messages.append(ChatMessage(role: .user, content: [.text("u\(i)")], cacheBreakpoint: true))
            messages.append(.assistant("a\(i)"))
        }
        messages.append(.user("last"))
        let request = ChatRequest(
            model: "claude-haiku-5-5", system: [SystemBlock("rules", cache: true), SystemBlock("dossier", cache: true)],
            messages: messages, maxTokens: 10, purpose: .talker)
        let data = try AnthropicWire.render(request, mode: .native, shape: .streaming).data
        let text = String(decoding: data, as: UTF8.self)
        #expect(text.components(separatedBy: "cache_control").count - 1 == 4)
        let (body, _) = try render(request)
        let marked = (body["messages"]?.arrayValue ?? []).compactMap { m -> String? in
            guard let block = m["content"]?.arrayValue?.first, block["cache_control"] != nil else { return nil }
            return block["text"]?.stringValue
        }
        #expect(marked == ["u4", "u5"])
    }

    @Test func emptyTextBlocksAreDropped() throws {
        let request = ChatRequest.talker(messages: [ChatMessage(role: .user, content: [.text(""), .text("hello")])])
        let (body, _) = try render(request)
        #expect(body["messages"]?.arrayValue?[0]["content"] == [["type": "text", "text": "hello"]])
    }

    @Test func foldTurnScopedKeepsDurableSystemMessagesNative() throws {
        let request = ChatRequest.talker(messages: [
            .user("q1"), .system("durable"), .assistant("a1"),
            ChatMessage(role: .user, content: [.text("q2")], cacheBreakpoint: true), .system("state", turnScoped: true),
        ])
        let (body, betas) = try render(request, mode: .foldTurnScoped)
        #expect(betas.isEmpty)
        let messages = try #require(body["messages"]?.arrayValue)
        #expect(messages.count == 4)
        #expect(messages[1] == ["role": "system", "content": "durable"])
        #expect(messages[3] == ["role": "user", "content": [
            ["type": "text", "text": "q2", "cache_control": ["type": "ephemeral"]],
            ["type": "text", "text": "<interviewer_state>\nstate\n</interviewer_state>"],
        ]])
    }

    @Test func foldAllKeepsEarlierCopiesAndAlternation() throws {
        let request = ChatRequest.talker(messages: [
            .user("q1"), .system("state 1", turnScoped: true), .assistant("a1"),
            .user("q2"), .system("clarified"), .system("state 2", turnScoped: true),
        ])
        let (body, betas) = try render(request, mode: .foldAll)
        #expect(betas.isEmpty)
        let messages = try #require(body["messages"]?.arrayValue)
        #expect(messages.map { $0["role"] } == ["user", "assistant", "user"])
        #expect(messages[0]["content"]?.arrayValue?.map { $0["text"] } == [
            "q1", "<interviewer_state>\nstate 1\n</interviewer_state>",
        ])
        #expect(messages[2]["content"]?.arrayValue?.map { $0["text"] } == [
            "q2", "<interviewer_state>\nclarified\n</interviewer_state>",
            "<interviewer_state>\nstate 2\n</interviewer_state>",
        ])
    }

    @Test func primeCacheShapeDropsStreamAndFormatButKeepsThinkingAndEffort() throws {
        var request = ChatRequest.talker(thinking: .disabled, effort: .low)
        request.jsonSchema = ["type": "object"]
        let body = try AnthropicWire.render(request, mode: .native, shape: .primeCache(maxTokens: 0)).body
        #expect(body["stream"] == nil)
        #expect(body["max_tokens"] == 0)
        #expect(body["output_config"] == ["effort": "low"])
        #expect(body["thinking"] == ["type": "disabled"])
    }

    @Test func serializationIsDeterministic() throws {
        let request = ChatRequest.talker(messages: [.user("a"), .system("b", turnScoped: true)])
        let a = try AnthropicWire.render(request, mode: .native, shape: .streaming).data
        let b = try AnthropicWire.render(request, mode: .native, shape: .streaming).data
        #expect(a == b)
    }
}
