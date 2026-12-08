import Foundation
import OpenGrindCore
import OpenGrindLLM
import Testing
@testable import OpenGrindSession

/// `opengrind dev call`: one paid call through the app's own client, under a hard cap kept in a ledger.
@Suite("Dev call")
struct DevCallTests {
    private func scratchLedger() -> URL {
        FileManager.default.temporaryDirectory.appendingPathComponent("devcall-\(UUID().uuidString)/ledger.jsonl")
    }

    private func job(_ id: String, maxTokens: Int = 200, schema: JSONValue? = nil) -> DevCall.Job {
        DevCall.Job(id: id, model: "claude-haiku-5-5", system: String(repeating: "a rule. ", count: 400), user: "a turn",
                    effort: .low, thinking: "off", maxTokens: maxTokens, schema: schema)
    }

    @Test func theJobBecomesTheRequestTheAppSends() throws {
        let request = try DevCall.request(for: job("a", schema: ["type": "object"]))
        #expect(request.system.count == 1 && request.system[0].cache, "the system prompt carries the cache breakpoint")
        #expect(request.messages.map(\.role) == [.user])
        #expect(request.thinking == .disabled && request.effort == .low && request.maxTokens == 200)
        #expect(request.jsonSchema == ["type": "object"])
        var conversation = job("b")
        conversation.user = nil
        conversation.messages = [.init(role: "user", text: "q"), .init(role: "assistant", text: "a"), .init(role: "user", text: "why")]
        #expect(try DevCall.request(for: conversation).messages.map(\.role) == [.user, .assistant, .user])
        conversation.messages?.removeLast()
        #expect(throws: DevCall.Failure.self) { try DevCall.request(for: conversation) }
    }

    @Test func theWorstCaseBoundsTheInputAndTheWholeOutputLimit() throws {
        let request = try DevCall.request(for: job("a", maxTokens: 1000))
        let worst = try DevCall.worstCase(of: request)
        let characters = request.system[0].text.utf8.count + request.messages[0].text.utf8.count
        #expect(worst.inputTokens == Int((Double(characters) / 2).rounded(.up)) + 500)
        let pricing = try #require(Pricing.pricing(for: "claude-haiku-5-5"))
        let expected = pricing.cost(of: Usage(outputTokens: 1000, cacheWriteTokens: worst.inputTokens))
        #expect(abs(worst.costUSD - expected) < 1e-12, "every input token is priced as a cache write")
        var unknown = job("x")
        unknown.model = "a-model-with-no-price"
        #expect(throws: DevCall.Failure.unpriced("a-model-with-no-price")) {
            try DevCall.worstCase(of: try DevCall.request(for: unknown))
        }
    }

    @Test func noKeyMeansNoCall() async throws {
        let ledger = scratchLedger()
        let model = ScriptedChatModel("never")
        await #expect(throws: DevCall.Failure.self) {
            _ = try await DevCall.run(job("a"), ledger: ledger, hasKey: false) { model }
        }
        #expect(model.requests.isEmpty)
        #expect(try DevCall.entries(in: ledger).isEmpty)
    }

    @Test func theCapRefusesACallWhoseWorstCaseWouldPassIt() async throws {
        let ledger = scratchLedger()
        let model = ScriptedChatModel(script: .sequence([ScriptedChatModel.Response("ok", usage: Usage(inputTokens: 900, outputTokens: 50))]))
        let first = try await DevCall.run(job("first"), ledger: ledger, capUSD: 1, hasKey: true) { model }
        let worst = try DevCall.worstCase(of: try DevCall.request(for: job("next")))
        // A cap that holds what is spent plus a little less than the next call's worst case.
        let cap = first.spentAfterUSD + worst.costUSD * 0.99
        var built = false
        await #expect(throws: DevCall.Failure.self) {
            _ = try await DevCall.run(job("next"), ledger: ledger, capUSD: cap, hasKey: true) { built = true; return model }
        }
        #expect(!built, "the client is never built once the cap refuses")
        #expect(model.requests.count == 1)
        #expect(try DevCall.entries(in: ledger).map(\.state) == ["reserved", "settled"])
        await #expect(throws: DevCall.Failure.capAboveCeiling(3.5)) {
            _ = try await DevCall.run(job("big"), ledger: ledger, capUSD: 3.5, hasKey: true) { model }
        }
    }

    @Test func theLedgerAddsUpAndAFailedCallIsChargedItsWorstCase() async throws {
        let ledger = scratchLedger()
        // Usage within the job's worst case (about 2,100 input tokens): a call above it stops every later one.
        let usages = [Usage(inputTokens: 200, outputTokens: 80, cacheWriteTokens: 1500),
                      Usage(inputTokens: 40, outputTokens: 120, cacheReadTokens: 1500)]
        let model = ScriptedChatModel(script: .sequence(usages.map { ScriptedChatModel.Response("reply", usage: $0) }
            + [.failure(ChatModelError.transport("cut"))]))
        let a = try await DevCall.run(job("a"), ledger: ledger, hasKey: true) { model }
        let b = try await DevCall.run(job("b"), ledger: ledger, hasKey: true) { model }
        let priced = usages.map { Pricing.cost(of: $0, model: "claude-haiku-5-5")! }
        #expect(abs(a.costUSD - priced[0]) < 1e-12 && abs(b.costUSD - priced[1]) < 1e-12)
        #expect(abs(b.spentBeforeUSD - a.spentAfterUSD) < 1e-12)
        #expect(abs(try DevCall.spent(in: ledger) - priced.reduce(0, +)) < 1e-12)
        await #expect(throws: ChatModelError.self) {
            _ = try await DevCall.run(job("c"), ledger: ledger, hasKey: true) { model }
        }
        let entries = try DevCall.entries(in: ledger).filter { $0.state == "settled" }
        #expect(entries.map(\.job) == ["a", "b", "c"])
        let worst = try DevCall.worstCase(of: try DevCall.request(for: job("c"))).costUSD
        #expect(abs(entries[2].costUSD - worst) < 1e-12 && entries[2].usage == nil)
        #expect(abs(try DevCall.spent(in: ledger) - (priced.reduce(0, +) + worst)) < 1e-12)
    }

    @Test func aSchemaJobSendsTheSchemaAndReturnsStructuredOutput() async throws {
        let ledger = scratchLedger()
        let schema: JSONValue = [
            "type": "object", "additionalProperties": false, "required": ["id"],
            "properties": ["id": ["type": "string"]],
        ]
        let model = ScriptedChatModel(#"{"id":"a-figure"}"#)
        let result = try await DevCall.run(job("s", schema: schema), ledger: ledger, hasKey: true) { model }
        #expect(model.requests.first?.jsonSchema == schema)
        let reply = try JSONSerialization.jsonObject(with: Data(result.text.utf8)) as? [String: String]
        #expect(reply == ["id": "a-figure"])
    }

    @Test func aCallKilledBeforeItSettlesStaysChargedItsWorstCase() async throws {
        let ledger = scratchLedger()
        let model = ScriptedChatModel(script: .sequence([ScriptedChatModel.Response("ok", usage: Usage(inputTokens: 10, outputTokens: 5))]))
        _ = try await DevCall.run(job("a"), ledger: ledger, hasKey: true) { model }
        let settled = try DevCall.spent(in: ledger)
        // What a process killed mid-call leaves: a reservation and no settled line.
        let worst = try DevCall.worstCase(of: try DevCall.request(for: job("b"))).costUSD
        let orphan = DevCall.Entry(time: Date(), job: "b", call: "orphan", state: "reserved", model: "claude-haiku-5-5", usage: nil,
                                   costUSD: worst, worstCaseUSD: worst, charged: "worst case, before sending")
        try DevCall.append(orphan, to: ledger)
        #expect(abs(try DevCall.spent(in: ledger) - (settled + worst)) < 1e-12)
    }

    @Test func aCallThatCostMoreThanItsWorstCaseStopsEveryLaterCall() async throws {
        let ledger = scratchLedger()
        // Far more input than the job's text could be at two characters a token.
        let model = ScriptedChatModel(script: .sequence([ScriptedChatModel.Response("ok", usage: Usage(inputTokens: 2_000_000, outputTokens: 5))]))
        let first = try await DevCall.run(job("a"), ledger: ledger, capUSD: 3, hasKey: true) { model }
        #expect(first.costUSD > first.worstCaseUSD, "the ledger records what it really cost")
        var built = false
        await #expect(throws: DevCall.Failure.boundBroken("a")) {
            _ = try await DevCall.run(job("b"), ledger: ledger, capUSD: 3, hasKey: true) { built = true; return model }
        }
        #expect(!built)
    }

    @Test func onlyAFileThatDoesNotExistIsAnEmptyLedger() throws {
        #expect(try DevCall.entries(in: scratchLedger()).isEmpty)
        let dir = FileManager.default.temporaryDirectory.appendingPathComponent("devcall-\(UUID().uuidString)")
        try FileManager.default.createDirectory(at: dir, withIntermediateDirectories: true)
        let ledger = dir.appendingPathComponent("ledger.jsonl")
        try Data().write(to: ledger)
        try FileManager.default.setAttributes([.posixPermissions: 0o000], ofItemAtPath: dir.path)
        defer { try? FileManager.default.setAttributes([.posixPermissions: 0o755], ofItemAtPath: dir.path) }
        #expect(throws: DevCall.Failure.self, "a ledger that can't be seen is not a ledger that holds nothing") {
            try DevCall.entries(in: ledger)
        }
        // A dangling link is there but can't be read.
        let link = FileManager.default.temporaryDirectory.appendingPathComponent("devcall-\(UUID().uuidString).jsonl")
        try FileManager.default.createSymbolicLink(atPath: link.path, withDestinationPath: "/nonexistent/\(UUID().uuidString)")
        #expect(throws: DevCall.Failure.self) { try DevCall.entries(in: link) }
    }

    @Test func keysAreCutFromErrorText() {
        let text = #"401 for https://x/v1?key=AIzaSyA1234567890abcdefgh with sk-ant-api03-abcdefghijkl and "x-api-key": "secret1""#
        let out = DevCall.redacted(text)
        #expect(!out.contains("AIzaSyA1234567890abcdefgh") && !out.contains("sk-ant-api03-abcdefghijkl") && !out.contains("secret1"))
    }

    @Test func aLedgerThatCantBeWrittenStopsTheCall() async throws {
        let ledger = scratchLedger()
        try FileManager.default.createDirectory(at: ledger.deletingLastPathComponent(), withIntermediateDirectories: true)
        try Data().write(to: ledger)
        try FileManager.default.setAttributes([.posixPermissions: 0o444], ofItemAtPath: ledger.path)
        let model = ScriptedChatModel("never")
        await #expect(throws: DevCall.Failure.self) {
            _ = try await DevCall.run(job("a"), ledger: ledger, hasKey: true) { model }
        }
        #expect(model.requests.isEmpty, "nothing is sent unless its worst case can be written down first")
    }

    @Test func anUnreadableLedgerStopsTheCall() async throws {
        let ledger = scratchLedger()
        try FileManager.default.createDirectory(at: ledger.deletingLastPathComponent(), withIntermediateDirectories: true)
        try Data("not an entry\n".utf8).write(to: ledger)
        let model = ScriptedChatModel("never")
        await #expect(throws: DevCall.Failure.self) {
            _ = try await DevCall.run(job("a"), ledger: ledger, hasKey: true) { model }
        }
        #expect(model.requests.isEmpty)
    }

    // MARK: the reply's file: never pay for a reply that can't be saved

    /// A scratch folder whose path has spaces, as the app's data folder does.
    private func spacedFolder() -> URL {
        FileManager.default.temporaryDirectory.appendingPathComponent("devcall out \(UUID().uuidString)/Application Support")
    }

    @Test func aMissingOutputFolderIsMadeBeforeTheCall() async throws {
        let root = spacedFolder()
        let ledger = root.appendingPathComponent("dev-ledger.jsonl")
        let out = root.appendingPathComponent("paid runs/replies/voice/q one/lesson/0-opening/a.json")
        let model = ScriptedChatModel("the reply")
        let result = try await DevCall.run(job("voice/q one/lesson/0-opening/a"), ledger: ledger, hasKey: true, out: out) { model }
        let saved = try JSONDecoder().decode(DevCall.Result.self, from: Data(contentsOf: out))
        #expect(saved.text == "the reply" && saved.costUSD == result.costUSD)
        #expect(try DevCall.entries(in: ledger).map(\.state) == ["reserved", "settled"])
    }

    @Test func anOutputPathThatCantBeWrittenRefusesBeforeSendingAndChargesNothing() async throws {
        let root = spacedFolder()
        let ledger = root.appendingPathComponent("dev-ledger.jsonl")
        let locked = root.appendingPathComponent("locked folder")
        try FileManager.default.createDirectory(at: locked, withIntermediateDirectories: true)
        try FileManager.default.setAttributes([.posixPermissions: 0o555], ofItemAtPath: locked.path)
        defer { try? FileManager.default.setAttributes([.posixPermissions: 0o755], ofItemAtPath: locked.path) }
        let model = ScriptedChatModel("never")
        var built = false
        for out in [locked.appendingPathComponent("a.json"), locked.appendingPathComponent("deeper/a.json"), locked] {
            await #expect(throws: DevCall.Failure.self) {
                _ = try await DevCall.run(job("a"), ledger: ledger, hasKey: true, out: out) { built = true; return model }
            }
        }
        #expect(!built && model.requests.isEmpty, "nothing is built or sent")
        #expect(try DevCall.entries(in: ledger).isEmpty && (try DevCall.spent(in: ledger)) == 0, "nothing is charged")
    }

    @Test func aReplyThatCantBeWrittenAfterThePaidCallIsKeptBesideTheLedger() async throws {
        let root = spacedFolder()
        let ledger = root.appendingPathComponent("dev-ledger.jsonl")
        let folder = root.appendingPathComponent("paid runs/replies")
        let out = folder.appendingPathComponent("a.json")
        // The folder is taken away while the call is out, so the write after it fails.
        let model = OnSend(ScriptedChatModel("a paid reply")) {
            try? FileManager.default.setAttributes([.posixPermissions: 0o555], ofItemAtPath: folder.path)
        }
        defer { try? FileManager.default.setAttributes([.posixPermissions: 0o755], ofItemAtPath: folder.path) }
        var thrown: DevCall.Failure?
        do {
            _ = try await DevCall.run(job("a"), ledger: ledger, hasKey: true, out: out) { model }
        } catch let failure as DevCall.Failure {
            thrown = failure
        }
        guard case .replyNotSaved(let to, _, let kept?, nil) = thrown else {
            Issue.record("expected the reply to be kept, got \(String(describing: thrown))")
            return
        }
        #expect(to == out.path)
        #expect(thrown?.localizedDescription.contains(kept) == true, "the error says where the reply is")
        let entries = try DevCall.entries(in: ledger)
        let call = try #require(entries.last?.call)
        #expect(kept == DevCall.keptReplies(beside: ledger).appendingPathComponent("\(call).json").path, "kept under its call id")
        let saved = try JSONDecoder().decode(DevCall.Result.self, from: Data(contentsOf: URL(fileURLWithPath: kept)))
        #expect(saved.text == "a paid reply")
        #expect(entries.map(\.state) == ["reserved", "settled"], "the call is charged as it was paid")
    }
}

/// A model that runs `onSend` when a request goes out, then answers as `inner`.
private struct OnSend: ChatModel {
    let inner: ScriptedChatModel
    let onSend: @Sendable () -> Void
    init(_ inner: ScriptedChatModel, onSend: @escaping @Sendable () -> Void) { self.inner = inner; self.onSend = onSend }
    var providerName: String { inner.providerName }
    func stream(_ request: ChatRequest) -> AsyncThrowingStream<ChatEvent, Error> {
        onSend()
        return inner.stream(request)
    }
}
