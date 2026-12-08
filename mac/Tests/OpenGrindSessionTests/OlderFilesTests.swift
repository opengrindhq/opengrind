import Foundation
import OpenGrindCore
import Testing
@testable import OpenGrindSession

/// Files written by earlier builds still load. The first real session (30 Oct 2026, before the
/// provider settings gained `localSampling` and `localSchemaInPrompt`) disappeared from History
/// on the build that added them: `config.json` embeds the settings, and the store skips a
/// session whose config doesn't decode.
@Suite("Files from earlier builds")
struct OlderFilesTests {
    /// That session's `config.json`, byte for byte.
    static let preSamplingConfig = """
    {
      "durationMinutes" : 30,
      "format" : 1,
      "interviewerName" : "Sam",
      "isRandom" : false,
      "language" : "cpp",
      "mode" : "voice",
      "problem" : {
        "difficulty" : "easy",
        "id" : "best-time-to-buy-and-sell-stock",
        "source" : {
          "number" : 121,
          "site" : "example",
          "slug" : "best-time-to-buy-and-sell-stock",
          "title" : "Best Time to Buy and Sell Stock",
          "url" : "https://example.com/problems/best-time-to-buy-and-sell-stock/"
        },
        "title" : "Best Time to Buy and Sell Stock"
      },
      "sessionID" : "A4B7E0E4-BAF4-4998-A286-121A5C4BFC3A",
      "settings" : {
        "debug" : {
          "keepRecordings" : false,
          "showDrawer" : false
        },
        "editor" : {
          "fontSize" : 14,
          "theme" : "system",
          "vimMode" : false
        },
        "interview" : {
          "durationMinutes" : 30,
          "interviewerName" : "Sam",
          "language" : "cpp",
          "mode" : "voice",
          "strictness" : "supportive"
        },
        "models" : {
          "dossier" : {
            "effort" : "high",
            "model" : "claude-opus-5-5"
          },
          "report" : {
            "effort" : "high",
            "model" : "claude-opus-5-5"
          },
          "talker" : {
            "effort" : "low",
            "model" : "claude-haiku-5-5"
          },
          "thinker" : {
            "effort" : "medium",
            "model" : "claude-sonnet-5-5"
          }
        },
        "provider" : {
          "kind" : "anthropic",
          "localBaseURL" : "http://127.0.0.1:8080/v1",
          "localModel" : "",
          "localRoles" : [
            "talker",
            "thinker",
            "dossier",
            "report"
          ]
        },
        "showCaptions" : true,
        "turnTaking" : "balanced",
        "version" : 1,
        "voice" : {
          "engine" : "pocket"
        }
      },
      "startedAt" : "2026-10-29T23:46:28Z",
      "strictness" : "supportive",
      "voiceUsed" : "pocket/alba"
    }
    """

    /// That session's `outcome.json`, with the latency stages cut to two.
    static let preSamplingOutcome = """
    {
      "cost" : {
        "callsOverStandardContext" : 0,
        "lines" : [
          {
            "calls" : 29,
            "costUSD" : 0.00589849,
            "models" : [
              "claude-haiku-5-5"
            ],
            "purpose" : "talker",
            "usage" : {
              "cacheReadTokens" : 224439,
              "cacheWriteTokens" : 1676,
              "inputTokens" : 26596,
              "outputTokens" : 1570
            }
          },
          {
            "calls" : 1,
            "costUSD" : 0.17410399999999998,
            "models" : [
              "claude-opus-5-5"
            ],
            "purpose" : "report",
            "usage" : {
              "cacheReadTokens" : 0,
              "cacheWriteTokens" : 0,
              "inputTokens" : 18546,
              "outputTokens" : 4996
            }
          }
        ],
        "totalUSD" : 1.5675493150000002,
        "unpricedModels" : [

        ]
      },
      "elapsed" : 880.637011917,
      "endReason" : "userEnded",
      "endedAt" : "2026-10-30T00:01:58Z",
      "lastPhase" : "followUps",
      "lastRun" : {
        "passed" : 24,
        "status" : "passed",
        "total" : 24
      },
      "latency" : {
        "connectionRoundTrip" : 0.390369667,
        "measuredTurns" : 28,
        "medianTimeToFirstToken" : 0.9155519580000373,
        "medianTotal" : 1.6797760420000145,
        "p90Total" : 3.467727625000066,
        "stages" : [
          {
            "count" : 28,
            "median" : 0.2867023329999938,
            "name" : "pause detected"
          },
          {
            "count" : 28,
            "median" : 0.08731437500000538,
            "name" : "first audio"
          }
        ],
        "worstTotal" : 3.684923249999997
      },
      "overall" : "leanHire"
    }
    """

    static let directoryName = "2026-10-30-0516-best-time-to-buy-and-sell-stock-a4b7e0"

    @Test func aSessionSavedBeforeLocalSamplingIsStillInHistory() throws {
        let temp = TemporaryDirectory()
        let directory = temp.url.appending(path: Self.directoryName, directoryHint: .isDirectory)
        try FileManager.default.createDirectory(at: directory, withIntermediateDirectories: true)
        try Data(Self.preSamplingConfig.utf8).write(to: directory.appending(path: "config.json"))
        try Data(Self.preSamplingOutcome.utf8).write(to: directory.appending(path: "outcome.json"))
        let store = SessionStore(root: temp.url)

        let history = store.history()
        #expect(history.map(\.id) == [Self.directoryName])
        let entry = try #require(history.first)
        #expect(entry.problem.title == "Best Time to Buy and Sell Stock")
        #expect(entry.isComplete && entry.overall == .leanHire)
        #expect(entry.record.settings.interview.strictness == .supportive, "what the file says is kept")
        #expect(entry.record.settings.provider.localSampling == LocalSampling(), "what it lacks takes the default")
        #expect(entry.record.settings.provider.localSchemaInPrompt)
        #expect(entry.outcome?.cost.lines.map(\.purpose) == [.talker, .report])
        #expect(store.practicedProblemIDs() == ["best-time-to-buy-and-sell-stock"])
        let loaded = try store.load(id: Self.directoryName).entry
        #expect(loaded.record == entry.record && loaded.outcome == entry.outcome)
    }

    /// The same, for whatever a later build adds: every key a saved type can do without is
    /// filled in, at any depth, wherever the settings are embedded.
    @Test func keysAnOlderFileLacksAreFilledInAtAnyDepth() throws {
        var config = try JSONValue.parse(Self.preSamplingConfig)
        var outcome = try JSONValue.parse(Self.preSamplingOutcome)
        guard case .object(var record) = config, case .object(var settings) = record["settings"],
              case .object(var ended) = outcome, case .object(var cost) = ended["cost"]
        else { Issue.record("fixture shape"); return }
        record.removeValue(forKey: "isRandom")
        settings.removeValue(forKey: "provider")
        settings["voice"] = .object([:])
        record["settings"] = .object(settings)
        config = .object(record)
        cost.removeValue(forKey: "callsOverStandardContext")
        ended["cost"] = .object(cost)
        ended.removeValue(forKey: "latency")
        outcome = .object(ended)

        let temp = TemporaryDirectory()
        let url = temp.url.appending(path: "file.json")
        try JSONEncoder().encode(config).write(to: url)
        let read = try SessionJSON.read(SessionRecord.self, from: url)
        #expect(!read.isRandom)
        #expect(read.settings.provider == ProviderSettings())
        #expect(read.settings.voice == VoiceSettings())
        #expect(read.settings.models.talker.model == "claude-haiku-5-5")

        try JSONEncoder().encode(outcome).write(to: url)
        let readOutcome = try SessionJSON.read(SessionOutcome.self, from: url)
        #expect(readOutcome.cost.callsOverStandardContext == 0)
        #expect(readOutcome.latency == .empty)
        #expect(readOutcome.overall == .leanHire)
    }

    @Test func aDamagedValueIsStillAnError() throws {
        // Filling in missing keys must not paper over a wrong one.
        let damaged = Self.preSamplingConfig.replacingOccurrences(of: #""fontSize" : 14"#, with: #""fontSize" : "big""#)
        let temp = TemporaryDirectory()
        let url = temp.url.appending(path: "config.json")
        try Data(damaged.utf8).write(to: url)
        #expect(throws: DecodingError.self) { try SessionJSON.read(SessionRecord.self, from: url) }
        // And what isn't the record's to default stays required.
        let anonymous = Self.preSamplingConfig.replacingOccurrences(
            of: #""sessionID" : "A4B7E0E4-BAF4-4998-A286-121A5C4BFC3A","#, with: "")
        try Data(anonymous.utf8).write(to: url)
        #expect(throws: DecodingError.self) { try SessionJSON.read(SessionRecord.self, from: url) }
    }

    @Test func theSettingsFileAndTheSessionConfigAreReadTheSameWay() throws {
        let settings = try #require(try JSONValue.parse(Self.preSamplingConfig)["settings"])
        let fromSettingsFile = try SettingsStore.decode(JSONEncoder().encode(settings))
        let temp = TemporaryDirectory()
        let url = temp.url.appending(path: "config.json")
        try Data(Self.preSamplingConfig.utf8).write(to: url)
        #expect(try SessionJSON.read(SessionRecord.self, from: url).settings == fromSettingsFile)
    }
}
