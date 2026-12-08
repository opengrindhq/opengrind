import Foundation
import OpenGrindCore
import Testing
@testable import OpenGrindSession

@Suite("Session store")
struct SessionStoreTests {
    static func record(
        problem: ProblemDossier = Fixtures.dossier(), startedAt: Date = Date(timeIntervalSince1970: 1_800_000_000),
        id: UUID = UUID(uuidString: "3FA2C1D4-0000-4000-8000-000000000001")!
    ) -> SessionRecord {
        SessionRecord(
            sessionID: id, startedAt: startedAt, problem: SessionProblem(problem), isRandom: false, language: .python,
            durationMinutes: 45, strictness: .standard, mode: .text, interviewerName: "Sam", candidateName: nil,
            settings: OpenGrindSettings(), voiceUsed: nil)
    }

    static func outcome(overall: Report.HireSignal? = .hire, elapsed: TimeInterval = 1200) -> SessionOutcome {
        SessionOutcome(
            endedAt: Date(timeIntervalSince1970: 1_800_001_200), endReason: .userEnded, elapsed: elapsed, lastPhase: .coding,
            overall: overall, reportError: nil, lastRun: TestTally(Fixtures.passingRun), cost: .empty, latency: .empty)
    }

    /// A walkthrough's step picture is the last board that held anything during the step: a clear at the step's end leaves it be, and an
    /// empty file stays for a step whose board was clear all through.
    @Test func aStepKeepsTheLastBoardThatHeldAnythingEvenWhenTheTeacherClearsItAtTheEnd() throws {
        let directory = SessionDirectory(url: TemporaryDirectory("opengrind-step-boards").url)
        func picture(_ bytes: [UInt8], elements: Int) -> BoardSnapshot { BoardSnapshot(png: Data(bytes), width: 1, height: 1, elementCount: elements) }
        func kept(_ step: Int) -> Data? { try? Data(contentsOf: directory.stageBoardsDirectory.appending(path: "step-\(step).png", directoryHint: .notDirectory)) }
        try directory.writeStepBoard(picture([1], elements: 3), step: 3)
        try directory.writeStepBoard(picture([2, 2], elements: 5), step: 3)
        try directory.writeStepBoard(picture([], elements: 0), step: 3)  // the clear before step 4 opens, still in step 3
        #expect(kept(3) == Data([2, 2]), "the hand trace stays: the last board that held anything")
        try directory.writeStepBoard(picture([], elements: 0), step: 4)  // step 4 opens on the cleared board
        #expect(kept(4) == Data(), "a step whose board was clear all through reads as clear")
        try directory.writeStepBoard(picture([7], elements: 2), step: 4)
        #expect(kept(4) == Data([7]), "what is drawn later in the step replaces it")
        try directory.writeStepBoard(picture([8], elements: 2), step: 3)
        #expect(kept(3) == Data([8]), "a later picture of a step replaces the earlier")
    }

    @Test func directoryNamesSayWhenAndWhat() {
        let date = Date(timeIntervalSince1970: 1_800_000_000)  // 2027-01-15 08:00 UTC
        let utc = TimeZone(identifier: "UTC")!
        #expect(SessionStore.directoryName(date: date, problemID: "trapping-rain-water", shortID: "3fa2c1", timeZone: utc)
            == "2027-01-15-0800-trapping-rain-water-3fa2c1")
        let kolkata = TimeZone(identifier: "Asia/Kolkata")!
        #expect(SessionStore.directoryName(date: date, problemID: "coin-change", shortID: "abcdef", timeZone: kolkata)
            == "2027-01-15-1330-coin-change-abcdef")
    }

    @Test func createWritesTheConfig() throws {
        let temp = TemporaryDirectory()
        let store = SessionStore(root: temp.url.appending(path: "sessions"))
        let record = Self.record()
        let directory = try store.create(record)
        #expect(directory.id.hasSuffix("-pair-gap-3fa2c1"))
        #expect(directory.url.deletingLastPathComponent().lastPathComponent == "sessions")
        #expect(FileManager.default.fileExists(atPath: directory.configURL.path))
        let saved = try SessionJSON.read(SessionRecord.self, from: directory.configURL)
        #expect(saved == record)
        #expect(saved.format == SessionRecord.currentFormat)
        let text = try String(contentsOf: directory.configURL, encoding: .utf8)
        #expect(text.contains("\"startedAt\" : \"2027-01-15T08:00:00Z\""), "ISO 8601 dates")
        #expect(!text.contains("sk-ant"), "no secrets in the config")
    }

    @Test func aCollidingNameGetsALongerSuffix() throws {
        let temp = TemporaryDirectory()
        let store = SessionStore(root: temp.url)
        let first = try store.create(Self.record(id: UUID(uuidString: "3FA2C1D4-0000-4000-8000-000000000001")!))
        let second = try store.create(Self.record(id: UUID(uuidString: "3FA2C1D4-0000-4000-8000-000000000002")!))
        #expect(first.id != second.id)
        #expect(second.id.hasSuffix("-3fa2c1d400"))
    }

    @Test func savesAndLoadsEverything() throws {
        let temp = TemporaryDirectory()
        let store = SessionStore(root: temp.url)
        let directory = try store.create(Self.record())
        let transcript = [
            TranscriptEntry(speaker: .interviewer, text: "Hi, I'm Sam.", start: 0, end: 2),
            TranscriptEntry(speaker: .candidate, text: "Can the list be empty?", start: 5, end: 6),
        ]
        try directory.writeTranscript(transcript)
        try directory.writeCode([
            CodeSnapshot(at: 61.7, code: "def f():\n    pass\n"),
            CodeSnapshot(at: 61.9, code: "def f():\n    return 1\n"),
            CodeSnapshot(at: 754.2, code: "def f():\n    return 2\n"),
        ], language: .python)
        try directory.writeNotebook(.blank)
        try directory.writeReport(Fixtures.report)
        try directory.writeOutcome(Self.outcome())

        let files = try FileManager.default.contentsOfDirectory(atPath: directory.codeDirectory.path).sorted()
        #expect(files == ["0061-1.py", "0061.py", "0754.py"])

        let saved = try store.load(id: directory.id)
        #expect(saved.transcript == transcript)
        #expect(saved.codeSnapshots.map(\.code) == ["def f():\n    pass\n", "def f():\n    return 1\n", "def f():\n    return 2\n"])
        #expect(saved.codeSnapshots.map(\.at) == [61, 61, 754])
        #expect(saved.notebook == .blank)
        #expect(saved.report == Fixtures.report)
        #expect(saved.entry.outcome == Self.outcome())
        #expect(saved.entry.isComplete)
        #expect(saved.reportInput == nil)
    }

    @Test func historyIsNewestFirstAndSkipsJunk() throws {
        let temp = TemporaryDirectory()
        let store = SessionStore(root: temp.url)
        #expect(store.history().isEmpty, "no directory yet")
        let older = try store.create(Self.record(
            problem: Fixtures.dossier(id: "coin-change", title: "Coin Change"), startedAt: Date(timeIntervalSince1970: 1_700_000_000),
            id: UUID()))
        try older.writeOutcome(Self.outcome(overall: .leanNoHire, elapsed: 2700))
        let newer = try store.create(Self.record(startedAt: Date(timeIntervalSince1970: 1_800_000_000), id: UUID()))
        try FileManager.default.createDirectory(at: temp.url.appending(path: "not-a-session"), withIntermediateDirectories: true)
        try Data("x".utf8).write(to: temp.url.appending(path: "stray.txt"))

        let history = store.history()
        #expect(history.map(\.id) == [newer.id, older.id])
        #expect(history[0].isComplete == false, "no outcome: interrupted")
        #expect(history[0].duration == nil)
        #expect(history[1].overall == .leanNoHire)
        #expect(history[1].duration == 2700)
        #expect(history[1].problem.title == "Coin Change")
        #expect(store.practicedProblemIDs() == ["coin-change"], "only finished sessions count")
    }

    @Test func theRunFieldRoundTrips() throws {
        let temp = TemporaryDirectory()
        let store = SessionStore(root: temp.url)
        var record = Self.record()
        record.run = AssessmentRunMark(id: UUID(uuidString: "0A0B0C0D-0000-4000-8000-000000000001")!, part: 2, minutes: 60)
        let directory = try store.create(record)
        let text = try String(contentsOf: directory.configURL, encoding: .utf8)
        #expect(text.contains("\"run\" : {"))
        #expect(text.contains("\"part\" : 2"))
        let saved = try SessionJSON.read(SessionRecord.self, from: directory.configURL)
        #expect(saved.run == record.run)
    }

    @Test func anOlderRecordWithoutTheRunReadsAsBefore() throws {
        let temp = TemporaryDirectory()
        let store = SessionStore(root: temp.url)
        let directory = try store.create(Self.record())
        let text = try String(contentsOf: directory.configURL, encoding: .utf8)
        #expect(!text.contains("\"run\""), "no run, no key")
        let saved = try SessionJSON.read(SessionRecord.self, from: directory.configURL)
        #expect(saved.run == nil)
        #expect(saved == Self.record())
    }

    @Test func deletesAndRefusesPathsOutsideTheRoot() throws {
        let temp = TemporaryDirectory()
        let store = SessionStore(root: temp.url.appending(path: "sessions"))
        let directory = try store.create(Self.record())
        #expect(throws: SessionStoreError.notFound(id: "../sessions")) { try store.load(id: "../sessions") }
        #expect(throws: SessionStoreError.notFound(id: "nope")) { try store.delete(id: "nope") }
        try store.delete(id: directory.id)
        #expect(!FileManager.default.fileExists(atPath: directory.url.path))
        #expect(store.history().isEmpty)
    }

    @Test func eventsAreReadBackSkippingBadLines() throws {
        let temp = TemporaryDirectory()
        let store = SessionStore(root: temp.url)
        let directory = try store.create(Self.record())
        let sink = try JSONLinesEventSink(url: directory.eventsURL)
        sink.record(SessionEvent(t: 0, clock: 10, kind: .paused))
        sink.record(SessionEvent(t: 1, clock: 11, kind: .resumed))
        sink.close()
        let handle = try FileHandle(forWritingTo: directory.eventsURL)
        try handle.seekToEnd()
        try handle.write(contentsOf: Data("{\"t\": 2, \"kind\": {\"fromTheFuture\": {}}}\n{\"t\": 3".utf8))
        try handle.close()
        let events = try store.load(id: directory.id).events()
        #expect(events.map(\.kind) == [.paused, .resumed])
    }
}

@Suite("Summaries")
struct SummaryTests {
    static func latency(_ trigger: String, ended: TimeInterval, firstAudio: TimeInterval, sent: TimeInterval? = nil, token: TimeInterval? = nil)
        -> TurnLatency
    {
        var turn = TurnLatency(trigger: trigger)
        turn.speechEndedAt = ended
        turn.requestSentAt = sent
        turn.firstTokenAt = token
        turn.firstAudioAt = firstAudio
        return turn
    }

    @Test func latencyCountsRepliesOnly() {
        let turns = [
            Self.latency("intro", ended: 0, firstAudio: 3),
            Self.latency("candidateTurn", ended: 10, firstAudio: 10.8, sent: 10.3, token: 10.6),
            Self.latency("candidateTurn", ended: 20, firstAudio: 21.0, sent: 20.4, token: 20.8),
            Self.latency("typed", ended: 30, firstAudio: 30.9, sent: 30.1, token: 30.5),
            Self.latency("nudge", ended: 40, firstAudio: 45),
        ]
        let summary = LatencySummary(turns: turns, connectionRoundTrip: 0.3)
        #expect(summary.measuredTurns == 3)
        #expect(abs((summary.medianTotal ?? 0) - 0.9) < 1e-9)
        #expect(abs((summary.p90Total ?? 0) - 1.0) < 1e-9)
        #expect(abs((summary.worstTotal ?? 0) - 1.0) < 1e-9)
        #expect(abs((summary.medianTimeToFirstToken ?? 0) - 0.4) < 1e-9)
        #expect(summary.stages.map(\.name) == ["request sent", "first token", "first audio"])
        #expect(summary.connectionRoundTrip == 0.3)
        #expect(LatencySummary.empty.medianTotal == nil)
        #expect(LatencySummary.empty.stages.isEmpty)
    }

    @Test func percentilesUseNearestRank() {
        let values: [TimeInterval] = [1, 2, 3, 4, 5, 6, 7, 8, 9, 10]
        #expect(LatencySummary.percentile(values, 0.5) == 5)
        #expect(LatencySummary.percentile(values, 0.9) == 9)
        #expect(LatencySummary.percentile([4], 0.9) == 4)
        #expect(LatencySummary.percentile([], 0.5) == nil)
    }

    @Test func costIsPerPurposeInAFixedOrder() {
        var ledger = UsageLedger()
        ledger.record(Usage(inputTokens: 1_000_000), model: "claude-opus-5-5", purpose: .report)
        ledger.record(Usage(outputTokens: 1_000_000), model: "claude-haiku-5-5", purpose: .talker)
        ledger.record(Usage(inputTokens: 500), model: "qwen3-4b", purpose: .thinker)
        let cost = CostSummary(ledger: ledger)
        #expect(cost.lines.map(\.purpose) == [.talker, .thinker, .report])
        #expect(abs(cost.totalUSD - 4.5) < 1e-9, "$4 of Opus input plus $0.50 of Haiku output")
        #expect(cost.unpricedModels == ["qwen3-4b"])
        #expect(cost.lines[0].calls == 1)
        #expect(CostSummary.empty.totalUSD == 0)
    }

    @Test func aCallCanBeAddedToASavedSummary() {
        // A report written later from History: only the saved summary is left, not the ledger.
        var ledger = UsageLedger()
        ledger.record(Usage(outputTokens: 1_000_000), model: "claude-haiku-5-5", purpose: .talker)
        ledger.record(Usage(inputTokens: 1_000), model: "claude-sonnet-5-5", purpose: .thinker)
        var cost = CostSummary(ledger: ledger)

        cost.record(Usage(inputTokens: 1_000_000), model: "claude-opus-5-5", purpose: .report)
        ledger.record(Usage(inputTokens: 1_000_000), model: "claude-opus-5-5", purpose: .report)
        let expected = CostSummary(ledger: ledger)
        #expect(cost.lines == expected.lines, "the same as if the ledger had seen the call")
        #expect(abs(cost.totalUSD - expected.totalUSD) < 1e-12)
        #expect(cost.lines.map(\.purpose) == [.talker, .thinker, .report])

        cost.record(Usage(inputTokens: 500), model: "qwen3-4b", purpose: .report)
        let report = cost.lines[2]
        #expect(report.calls == 2)
        #expect(report.models == ["claude-opus-5-5", "qwen3-4b"])
        #expect(report.usage.inputTokens == 1_000_500)
        #expect(cost.unpricedModels == ["qwen3-4b"])
        #expect(abs(cost.totalUSD - CostSummary(ledger: ledger).totalUSD) < 1e-12, "unpriced calls add nothing")
    }
}
