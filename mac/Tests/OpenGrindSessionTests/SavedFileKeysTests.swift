import Foundation
import OpenGrindCore
import Testing
@testable import OpenGrindSession

/// Which keys a saved file can't do without, for every file a session or the settings write.
///
/// Each key of a full sample (at any depth; the first item of each list) is removed in turn and
/// the file read back the way the app reads it. The keys whose removal fails are listed here.
/// A non-optional field added to a saved type without a default in its `backfill` makes this
/// test fail: an older file lacks the new key, so that build would no longer read it (the
/// settings' `localSampling` did this to every saved session). Make the field optional, give it
/// a backfill, or, if older files really must stop loading, add it here.
@Suite("Keys a saved file needs")
struct SavedFileKeysTests {
    @Test func settingsNeedNoKeyAtAll() throws {
        var settings = OpenGrindSettings()
        settings.voice.voice = "alba"
        settings.interview.candidateName = "Ada"
        settings.interview.teaching = .socratic
        try Self.check(settings, required: []) { try SettingsStore.decode($0) }
    }

    @Test func aSessionRecordNeedsOnlyWhatMakesItThatSession() throws {
        var record = try SessionJSON.decode(SessionRecord.self, from: Data(OlderFilesTests.preSamplingConfig.utf8))
        record.candidateName = "Ada"
        record.settings.voice.voice = "alba"
        // A lesson's style is optional: a file from before there were two styles has no key.
        record.teaching = .walkthrough
        try Self.check(record, required: [
            "sessionID", "startedAt", "problem", "problem.id", "problem.title", "problem.difficulty",
            "language", "durationMinutes", "strictness", "mode", "interviewerName",
        ]) { try SessionJSON.decode(SessionRecord.self, from: $0) }
    }

    @Test func aSettingsFileFromBeforeTeachingStylesReadsAsWalkthrough() throws {
        var json = try JSONValue.parse(JSONEncoder().encode(OpenGrindSettings())).objectValue!
        var interview = try #require(json["interview"]?.objectValue)
        #expect(interview["teaching"] != nil, "the key this checks is written now")
        interview["teaching"] = nil
        json["interview"] = .object(interview)
        let older = try SettingsStore.decode(JSONEncoder().encode(JSONValue.object(json)))
        #expect(older.interview.teaching == .walkthrough)
    }

    /// Files from before the catalog carry `problem.source` (a site link); it's no longer read,
    /// and a file that has it, whole or in part, still loads.
    @Test func anOlderRecordsSiteLinkIsIgnored() throws {
        let config = try JSONValue.parse(OlderFilesTests.preSamplingConfig)
        #expect(config["problem"]?["source"] != nil, "the older file still has the key this checks")
        let record = try SessionJSON.decode(SessionRecord.self, from: Data(OlderFilesTests.preSamplingConfig.utf8))
        #expect(record.problem == SessionProblem(id: "best-time-to-buy-and-sell-stock", title: "Best Time to Buy and Sell Stock", difficulty: .easy))
        for key in ["site", "number", "slug", "title", "url"] {
            let partial = Self.removing([.key("problem"), .key("source"), .key(key)], from: config)
            #expect(throws: Never.self) { try SessionJSON.decode(SessionRecord.self, from: JSONEncoder().encode(partial)) }
        }
        let rewritten = try JSONValue.parse(String(decoding: SessionJSON.encode(record), as: UTF8.self))
        #expect(rewritten["problem"]?["source"] == nil, "a file written now has no site link")
    }

    @Test func anOutcomeNeedsItsFactsAndListItemsButNotItsSummaries() throws {
        var outcome = try SessionJSON.decode(SessionOutcome.self, from: Data(OlderFilesTests.preSamplingOutcome.utf8))
        outcome.reportError = "x"
        outcome.cost.unpricedModels = ["local"]
        outcome.finalLanguage = .java
        try Self.check(outcome, required: [
            "endedAt", "elapsed", "lastPhase", "lastRun.passed", "lastRun.status", "lastRun.total",
            "cost.lines[0].calls", "cost.lines[0].costUSD", "cost.lines[0].models", "cost.lines[0].purpose",
            "cost.lines[0].usage", "cost.lines[0].usage.cacheReadTokens", "cost.lines[0].usage.cacheWriteTokens",
            "cost.lines[0].usage.inputTokens", "cost.lines[0].usage.outputTokens",
            "latency.stages[0].count", "latency.stages[0].median", "latency.stages[0].name",
        ]) { try SessionJSON.decode(SessionOutcome.self, from: $0) }
    }

    @Test func transcriptEntriesNeedTheirContent() throws {
        let entry = TranscriptEntry(speaker: .interviewer, text: "Hi", plannedText: "Hi there", start: 0, end: 1, interrupted: true)
        try Self.check([entry], required: ["[0].id", "[0].speaker", "[0].text", "[0].start", "[0].interrupted"]) {
            try SessionJSON.decode([TranscriptEntry].self, from: $0)
        }
    }

    @Test func aReportInputNeedsWhatTheReportIsWrittenFrom() throws {
        let input = ReportInput(
            config: InterviewConfig(dossier: Fixtures.dossier(), candidateName: "Ada"),
            transcript: [TranscriptEntry(speaker: .candidate, text: "Hi", plannedText: "x", start: 0, end: 1)],
            codeTimeline: [CodeSnapshot(at: 10, code: "x", language: .java)],
            testRuns: [TestRunRecord(at: 20, code: "x", result: Fixtures.passingRun)],
            evidence: [Notebook.EvidenceNote(minute: 1, dimension: .coding, polarity: .positive, observation: "o", quote: "q")],
            finalNotebook: nil, phaseTimeline: [PhaseMark(phase: .intro, at: 0)], hintLevelGiven: 1, endReason: .userEnded,
            elapsed: 30, languageSwitches: [LanguageSwitch(at: 5, from: .python, to: .java)],
            quietChecks: [QuietCheck(at: 25, final: true, fromTheirRun: true, language: .python, stage: "s1", brief: Self.brief)])
        // The dossier has its own format and version (schema 1, or a converted catalog question), and the test run's
        // result is the runner's; neither is this module's to backfill.
        try Self.check(input, skipping: ["config.dossier", "testRuns[0].result"], required: [
            "config", "config.dossier", "config.language", "config.durationMinutes", "config.interviewerName", "config.mode",
            "config.strictness", "transcript", "transcript[0].id", "transcript[0].speaker", "transcript[0].text",
            "transcript[0].start", "transcript[0].interrupted", "codeTimeline", "codeTimeline[0].at", "codeTimeline[0].code",
            "testRuns", "testRuns[0].at", "testRuns[0].code", "testRuns[0].result", "evidence", "evidence[0].minute",
            "evidence[0].dimension", "evidence[0].polarity", "evidence[0].observation", "phaseTimeline",
            "phaseTimeline[0].phase", "phaseTimeline[0].at", "hintLevelGiven", "elapsed",
            "languageSwitches[0].at", "languageSwitches[0].from", "languageSwitches[0].to",
            // New with quiet checks: the list is optional, its items' own fields are not.
            "quietChecks[0].at", "quietChecks[0].language", "quietChecks[0].brief", "quietChecks[0].brief.status",
            "quietChecks[0].brief.passed", "quietChecks[0].brief.total", "quietChecks[0].brief.passingIDs",
            "quietChecks[0].brief.failingIDs", "quietChecks[0].brief.notRunIDs", "quietChecks[0].brief.failing",
            "quietChecks[0].brief.failing[0].testID", "quietChecks[0].brief.failing[0].visible",
            "quietChecks[0].brief.failing[0].input", "quietChecks[0].brief.failing[0].expected",
            "quietChecks[0].brief.failing[0].got", "quietChecks[0].brief.failing[0].size", "quietChecks[0].brief.wallTimeMs",
        ]) { try SessionJSON.decode(ReportInput.self, from: $0) }
    }

    /// A brief with every optional field filled, so each is tried.
    static var brief: RunBrief {
        var brief = RunBrief(Fixtures.passingRun, in: Fixtures.dossier())
        brief.failing = [FailedCase(testID: "t", visible: false, stage: "s1", input: "[1]", expected: "1", got: "2", size: 3)]
        brief.message = "m"
        brief.stages = "Stage 1 1/2"
        brief.loadError = true
        return brief
    }

    // MARK: - Helpers

    enum Step: Hashable { case key(String), index(Int) }

    static func check<T: Encodable>(
        _ sample: T, skipping skipped: Set<String> = [], required expected: Set<String>,
        sourceLocation: SourceLocation = #_sourceLocation, read: (Data) throws -> Any
    ) throws {
        let json = try JSONDecoder().decode(JSONValue.self, from: SessionJSON.encode(sample))
        _ = try read(JSONEncoder().encode(json))  // the sample itself reads back
        var required: Set<String> = []
        for path in paths(in: json) {
            let name = describe(path)
            if skipped.contains(where: { name != $0 && name.hasPrefix($0) }) { continue }
            do {
                _ = try read(JSONEncoder().encode(removing(path, from: json)))
            } catch {
                required.insert(name)
            }
        }
        #expect(required == expected, """
            \(T.self): newly required \(required.subtracting(expected).sorted()); \
            no longer required \(expected.subtracting(required).sorted())
            """, sourceLocation: sourceLocation)
    }

    /// Every key path, through objects and the first item of each list.
    static func paths(in json: JSONValue, under prefix: [Step] = []) -> [[Step]] {
        switch json {
        case .object(let fields):
            fields.keys.sorted().flatMap { key in [prefix + [.key(key)]] + paths(in: fields[key]!, under: prefix + [.key(key)]) }
        case .array(let items):
            items.first.map { paths(in: $0, under: prefix + [.index(0)]) } ?? []
        default:
            []
        }
    }

    static func removing(_ path: [Step], from json: JSONValue) -> JSONValue {
        guard let step = path.first else { return json }
        let rest = Array(path.dropFirst())
        switch (step, json) {
        case (.key(let key), .object(var fields)):
            if rest.isEmpty { fields.removeValue(forKey: key) } else { fields[key] = fields[key].map { removing(rest, from: $0) } }
            return .object(fields)
        case (.index(let index), .array(var items)):
            items[index] = removing(rest, from: items[index])
            return .array(items)
        default:
            return json
        }
    }

    static func describe(_ path: [Step]) -> String {
        path.reduce(into: "") { out, step in
            switch step {
            case .key(let key): out += out.isEmpty ? key : ".\(key)"
            case .index(let index): out += "[\(index)]"
            }
        }
    }
}
