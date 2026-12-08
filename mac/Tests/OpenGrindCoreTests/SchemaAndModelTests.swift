import Foundation
import Testing
@testable import OpenGrindCore

@Suite struct SchemaTests {
    @Test(arguments: [("notebook", Notebook.schema), ("report", Report.schema), ("candidate", SimulatedCandidateReply.schema)])
    func schemasFollowStructuredOutputRules(name: String, schema: JSONValue) {
        #expect(Schema.violations(in: schema) == [], "\(name)")
    }

    @Test func lintCatchesEachRule() {
        let bad: JSONValue = [
            "type": "object",
            "properties": ["a": ["type": "integer", "minimum": 0], "b": ["type": "object", "properties": ["c": ["type": "string"]]]],
            "required": ["a"],
        ]
        let v = Schema.violations(in: bad)
        #expect(v.contains { $0.contains("additionalProperties") })
        #expect(v.contains { $0.contains("$.b: property not listed") })
        #expect(v.contains { $0.contains("forbidden keyword 'minimum'") })
        #expect(v.contains { $0.contains("$.b.c: property not listed") })
    }

    @Test func nullableUsesAnyOf() {
        let n = Schema.nullable(Schema.string())
        #expect(n["anyOf"]?.arrayValue?.count == 2)
        #expect(n["anyOf"]?.arrayValue?.last == ["type": "null"])
    }

    @Test func notebookRoundTripsThroughJSONWithIfKey() throws {
        var n = Fixtures.notebook(cutIn: Notebook.CutInAdvice(should: true, reason: .misunderstanding, confidence: 0.9, line: "What should it return?"),
                                  phaseAdvice: .approach,
                                  evidence: [Notebook.EvidenceNote(minute: 3.5, dimension: .communication, polarity: .positive, observation: "Asked about k = 0", quote: "can k be zero")])
        n.playbook = [Notebook.PlaybookLine(condition: "they ask about negatives", say: "They can be negative.")]
        let json = Fixtures.notebookJSON(n)
        #expect(json.contains("\"if\":\"they ask about negatives\""))
        #expect(try ThinkerSession.decodeNotebook(json) == n)
        #expect(try ThinkerSession.decodeNotebook("```json\n\(json)\n```") == n)
    }

    @Test func notebookFromHandWrittenJSON() throws {
        let json = """
        {"summary":"Brute force so far.","understanding":{"level":"understood","evidence":"restated it"},
         "approach":{"current":"brute","description":"check all pairs","correctness":"correct","timeComplexity":"O(n^2)","spaceComplexity":null,"concerns":[]},
         "codeReview":{"status":"notStarted","bugs":[{"severity":"major","line":4,"description":"k = 0 matches itself","exposedBy":"a single element with k zero"}],"missingEdgeCases":["k = 0"]},
         "flags":{"misunderstanding":0,"wrongApproach":0.1,"stuck":0.2,"rambling":0,"offTrack":0},
         "cutIn":{"should":false,"reason":"none","confidence":0,"line":null},
         "hint":{"levelGiven":0,"due":true,"nextLevel":1,"wording":"What about values you've passed?"},
         "playbook":[{"if":"they say done","say":"Walk me through the first example?"}],
         "phaseAdvice":{"moveTo":null,"reason":""},"newClarifications":[],"evidence":[]}
        """
        let n = try ThinkerSession.decodeNotebook(json)
        #expect(n.codeReview.bugs.first?.line == 4)
        #expect(n.hint.nextLevel == 1)
        #expect(n.playbook.first?.condition == "they say done")
        #expect(n.approach.spaceComplexity == nil)
    }

    @Test func undecodableNotebookIsAClearError() {
        #expect(throws: StructuredReplyError.self) { try ThinkerSession.decodeNotebook("sorry, I can't") }
        #expect(throws: StructuredReplyError.self) { try ThinkerSession.decodeNotebook("{\"summary\": 3}") }
    }
}

@Suite struct PricingTests {
    @Test func pricesPerModel() throws {
        let u = Usage(inputTokens: 1_000_000, outputTokens: 1_000_000, cacheReadTokens: 1_000_000, cacheWriteTokens: 1_000_000)
        let haiku: Double = try #require(Pricing.cost(of: u, model: "claude-haiku-5-5"))
        let sonnet: Double = try #require(Pricing.cost(of: u, model: "claude-sonnet-5-5"))
        let opus: Double = try #require(Pricing.cost(of: u, model: "claude-opus-5-5"))
        // 4M tokens of prompt: over Haiku's 100K line, so every Haiku price is 5×.
        let expectedHaiku: Double = (0.10 + 0.50 + 0.01 + 0.125) * 5
        let expectedSonnet: Double = 2 + 10 + 0.1 + 2.5
        let expectedOpus: Double = 4 + 20 + 0.2 + 5
        #expect(abs(haiku - expectedHaiku) < 1e-9)
        #expect(abs(sonnet - expectedSonnet) < 1e-9)
        #expect(abs(opus - expectedOpus) < 1e-9)
    }

    /// Only Haiku 5.5 charges more for a long prompt; Sonnet and Opus charge one rate.
    @Test func onlyHaikuPricesLongPromptsHigher() throws {
        let long = Usage(inputTokens: 1_000, outputTokens: 100, cacheReadTokens: 120_000)
        let short = Usage(inputTokens: 1_000, outputTokens: 100, cacheReadTokens: 90_000)
        let haikuLong = try #require(Pricing.cost(of: long, model: "claude-haiku-5-5"))
        let haikuRate = (1_000 * 0.10 + 120_000 * 0.01 + 100 * 0.50) / 1_000_000
        #expect(abs(haikuLong - haikuRate * 5) < 1e-12)
        let haikuShort = try #require(Pricing.cost(of: short, model: "claude-haiku-5-5"))
        #expect(abs(haikuShort - (1_000 * 0.10 + 90_000 * 0.01 + 100 * 0.50) / 1_000_000) < 1e-12)
        let sonnetLong = try #require(Pricing.cost(of: long, model: "claude-sonnet-5-5"))
        #expect(abs(sonnetLong - (1_000 * 2.0 + 120_000 * 0.1 + 100 * 10.0) / 1_000_000) < 1e-12)
    }

    @Test func datedSnapshotsMatchTheirFamilyAndUnknownModelsHaveNoPrice() {
        #expect(Pricing.pricing(for: "claude-haiku-5-5-20261015") == Pricing.models["claude-haiku-5-5"])
        #expect(Pricing.pricing(for: "qwen3-30b-local") == nil)
        #expect(Pricing.pricing(for: "claude-haiku-5-55") == nil)
    }

    @Test func ledgerAccumulatesPerPurpose() {
        var ledger = UsageLedger()
        let u = Usage(inputTokens: 1000, outputTokens: 100, cacheReadTokens: 10_000)
        ledger.record(u, model: "claude-haiku-5-5", purpose: .talker)
        ledger.record(u, model: "claude-haiku-5-5", purpose: .talker)
        ledger.record(u, model: "claude-sonnet-5-5", purpose: .thinker)
        ledger.record(u, model: "local-model", purpose: .talker)
        #expect(ledger.byPurpose[.talker]?.calls == 3)
        #expect(ledger.byPurpose[.talker]?.models == ["claude-haiku-5-5", "local-model"])
        #expect(ledger.byPurpose[.talker]?.usage.inputTokens == 3000)
        #expect(ledger.unpricedModels == ["local-model"])
        let haikuOne = (1000 * 0.10 + 10_000 * 0.01 + 100 * 0.50) / 1_000_000
        let sonnetOne = (1000 * 2.0 + 10_000 * 0.1 + 100 * 10.0) / 1_000_000
        #expect(abs(ledger.totalCostUSD - (2 * haikuOne + sonnetOne)) < 1e-12)
        #expect(ledger.callsOverStandardContext == 0)
        ledger.record(Usage(inputTokens: 50_000, cacheReadTokens: 60_000), model: "claude-opus-5-5", purpose: .report)
        #expect(ledger.callsOverStandardContext == 1)
    }
}

@Suite struct ManualClockTests {
    @Test func sleepersResumeInDeadlineOrderWhenAdvanced() async throws {
        let clock = ManualClock()
        let order = OrderLog()
        let a = Task { try await clock.sleep(until: 2); order.append("a") }
        let b = Task { try await clock.sleep(until: 1); order.append("b") }
        try await eventually { clock.sleeperCount == 2 }
        #expect(clock.nextDeadline == 1)
        clock.advance(by: 1.5)
        try await eventually { order.items == ["b"] }
        clock.advance(to: 2)
        try await a.value
        try await b.value
        #expect(order.items == ["b", "a"])
        #expect(clock.now == 2)
    }

    @Test func pastDeadlineReturnsImmediately() async throws {
        let clock = ManualClock(now: 10)
        try await clock.sleep(until: 5)
        #expect(clock.sleeperCount == 0)
    }

    @Test func cancellationWakesTheSleeperWithAnError() async throws {
        let clock = ManualClock()
        let t = Task { try await clock.sleep(until: 100) }
        try await eventually { clock.sleeperCount == 1 }
        t.cancel()
        await #expect(throws: CancellationError.self) { try await t.value }
        #expect(clock.sleeperCount == 0)
    }

    @Test func timeNeverGoesBackwards() {
        let clock = ManualClock(now: 5)
        clock.advance(to: 3)
        #expect(clock.now == 5)
    }
}

final class OrderLog: Sendable {
    private let lock = NSLock()
    nonisolated(unsafe) private var _items: [String] = []
    func append(_ s: String) { lock.withLock { _items.append(s) } }
    var items: [String] { lock.withLock { _items } }
}

@Suite struct SessionEventTests {
    @Test func eventsEncodeAsOneJSONLineAndDecodeBack() throws {
        let events: [SessionEvent] = [
            SessionEvent(t: 1.5, clock: 101.5, kind: .speechInput(event: .turnScore(probability: 0.9, at: 101.4))),
            SessionEvent(t: 2, clock: 102, kind: .phaseChanged(from: .clarify, to: .approach, reason: "thinker")),
            SessionEvent(t: 3, clock: 103, kind: .latency(turn: TurnLatency(trigger: "candidateTurn"))),
            SessionEvent(t: 4, clock: 104, kind: .ended(reason: .timeUp)),
            SessionEvent(t: 5, clock: 105, kind: .quietCheck(check: QuietCheck(
                at: 4, final: true, language: .python, stage: nil, brief: RunBrief(Fixtures.passingRun, in: Fixtures.dossier)))),
        ]
        for e in events {
            let line = try e.jsonLine()
            #expect(!line.contains("\n"))
            #expect(try JSONDecoder().decode(SessionEvent.self, from: Data(line.utf8)) == e)
        }
    }

    @Test func jsonLinesSinkAppends() throws {
        let url = FileManager.default.temporaryDirectory.appendingPathComponent("opengrind-test-\(UUID()).jsonl")
        defer { try? FileManager.default.removeItem(at: url) }
        let sink = try JSONLinesEventSink(url: url)
        sink.record(SessionEvent(t: 0, clock: 0, kind: .paused))
        sink.record(SessionEvent(t: 1, clock: 1, kind: .resumed))
        sink.close()
        let lines = try String(contentsOf: url, encoding: .utf8).split(separator: "\n")
        #expect(lines.count == 2)
    }

    @Test func latencyStagesAndTotal() {
        var l = TurnLatency(trigger: "candidateTurn")
        l.speechEndedAt = 10
        l.pauseDetectedAt = 10.15
        l.endOfTurnAt = 10.35
        l.requestSentAt = 10.36
        l.firstTokenAt = 10.8
        l.firstSentenceAt = 11.0
        l.speechRequestedAt = 11.01
        l.firstAudioAt = 11.2
        #expect(abs(l.total! - 1.2) < 1e-9)
        #expect(l.stages.map(\.name) == ["pause detected", "end of turn", "request sent", "first token", "first sentence", "to speech", "first audio"])
    }
}
