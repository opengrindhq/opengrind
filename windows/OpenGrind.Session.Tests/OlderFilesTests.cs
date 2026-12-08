using OpenGrind.Core;

namespace OpenGrind.Session.Tests;

/// Files written by earlier builds still load. The first real session (30 Oct 2026, before the
/// provider settings gained `localSampling` and `localSchemaInPrompt`) disappeared from History
/// on the build that added them: `config.json` embeds the settings, and the store skips a
/// session whose config doesn't decode.
public class OlderFilesTests
{
    /// That session's `config.json`, byte for byte.
    public const string PreSamplingConfig = """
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
    """;

    /// That session's `outcome.json`, byte for byte.
    public const string PreSamplingOutcome = """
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
    """;

    public const string DirectoryName = "2026-10-30-0516-best-time-to-buy-and-sell-stock-a4b7e0";

    [Fact]
    public void ASessionSavedBeforeLocalSamplingIsStillInHistory()
    {
        using var temp = new TemporaryDirectory();
        var directory = temp.File(DirectoryName);
        Directory.CreateDirectory(directory);
        File.WriteAllText(Path.Combine(directory, "config.json"), PreSamplingConfig);
        File.WriteAllText(Path.Combine(directory, "outcome.json"), PreSamplingOutcome);
        var store = new SessionStore(temp.Url);

        var history = store.History();
        Assert.Equal([DirectoryName], history.Select(e => e.Id));
        var entry = history[0];
        Assert.Equal("Best Time to Buy and Sell Stock", entry.Problem.Title);
        Assert.True(entry.IsComplete && entry.Overall == Report.HireSignal.LeanHire);
        Assert.Equal(Strictness.Supportive, entry.Record.Settings.Interview.Strictness); // what the file says is kept
        Assert.Equivalent(new LocalSampling(), entry.Record.Settings.Provider.LocalSampling, strict: true); // what it lacks takes the default
        Assert.True(entry.Record.Settings.Provider.LocalSchemaInPrompt);
        Assert.Equal([ChatRequest.PurposeType.Talker, ChatRequest.PurposeType.Report], entry.Outcome?.Cost.Lines.Select(l => l.Purpose));
        Assert.Equal(["best-time-to-buy-and-sell-stock"], store.PracticedProblemIDs());
        var loaded = store.Load(DirectoryName).Entry;
        Assert.Equivalent(entry.Record, loaded.Record, strict: true);
        Assert.Equivalent(entry.Outcome, loaded.Outcome, strict: true);
    }

    /// The same, for whatever a later build adds: every key a saved type can do without is
    /// filled in, at any depth, wherever the settings are embedded.
    [Fact]
    public void KeysAnOlderFileLacksAreFilledInAtAnyDepth()
    {
        if (JSONValue.Parse(PreSamplingConfig) is not JSONValue.Object { Value: var record } || record["settings"] is not JSONValue.Object { Value: var settings }
            || JSONValue.Parse(PreSamplingOutcome) is not JSONValue.Object { Value: var ended } || ended["cost"] is not JSONValue.Object { Value: var cost })
        {
            Assert.Fail("fixture shape");
            return;
        }
        record.Remove("isRandom");
        settings.Remove("provider");
        settings["voice"] = new JSONValue.Object([]);
        cost.Remove("callsOverStandardContext");
        ended.Remove("latency");

        using var temp = new TemporaryDirectory();
        var url = temp.File("file.json");
        File.WriteAllBytes(url, SettingsTests.Bytes(new JSONValue.Object(record)));
        var read = SessionJSON.Read<SessionRecord>(url);
        Assert.False(read.IsRandom);
        Assert.Equivalent(new ProviderSettings(), read.Settings.Provider, strict: true);
        Assert.Equivalent(new VoiceSettings(), read.Settings.Voice, strict: true);
        Assert.Equal("claude-haiku-5-5", read.Settings.Models.Talker.Model);

        File.WriteAllBytes(url, SettingsTests.Bytes(new JSONValue.Object(ended)));
        var readOutcome = SessionJSON.Read<SessionOutcome>(url);
        Assert.Equal(0, readOutcome.Cost.CallsOverStandardContext);
        Assert.Equivalent(LatencySummary.Empty, readOutcome.Latency, strict: true);
        Assert.Equal(Report.HireSignal.LeanHire, readOutcome.Overall);
    }

    [Fact]
    public void ADamagedValueIsStillAnError()
    {
        // Filling in missing keys must not paper over a wrong one.
        var damaged = PreSamplingConfig.Replace("\"fontSize\" : 14", "\"fontSize\" : \"big\"");
        using var temp = new TemporaryDirectory();
        var url = temp.File("config.json");
        File.WriteAllText(url, damaged);
        Assert.ThrowsAny<System.Text.Json.JsonException>(() => SessionJSON.Read<SessionRecord>(url));
        // And what isn't the record's to default stays required.
        var anonymous = PreSamplingConfig.Replace("\"sessionID\" : \"A4B7E0E4-BAF4-4998-A286-121A5C4BFC3A\",", "");
        Assert.NotEqual(PreSamplingConfig, anonymous);
        File.WriteAllText(url, anonymous);
        Assert.ThrowsAny<System.Text.Json.JsonException>(() => SessionJSON.Read<SessionRecord>(url));
    }

    [Fact]
    public void TheSettingsFileAndTheSessionConfigAreReadTheSameWay()
    {
        var settings = JSONValue.Parse(PreSamplingConfig)["settings"] ?? throw new InvalidOperationException("no settings");
        var fromSettingsFile = SettingsStore.Decode(SettingsTests.Bytes(settings));
        using var temp = new TemporaryDirectory();
        var url = temp.File("config.json");
        File.WriteAllText(url, PreSamplingConfig);
        Assert.Equivalent(fromSettingsFile, SessionJSON.Read<SessionRecord>(url).Settings, strict: true);
    }
}
