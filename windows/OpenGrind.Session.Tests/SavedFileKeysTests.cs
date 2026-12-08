using System.Text.Json;
using OpenGrind.Core;

namespace OpenGrind.Session.Tests;

/// Which keys a saved file can't do without, for every file a session or the settings write.
///
/// Each key of a full sample (at any depth; the first item of each list) is removed in turn and
/// the file read back the way the app reads it. The keys whose removal fails are listed here.
/// A non-optional field added to a saved type without a default in its `backfill` makes this
/// test fail: an older file lacks the new key, so that build would no longer read it (the
/// settings' `localSampling` did this to every saved session). Make the field optional, give it
/// a backfill, or, if older files really must stop loading, add it here.
public class SavedFileKeysTests
{
    [Fact]
    public void SettingsNeedNoKeyAtAll()
    {
        var settings = new OpenGrindSettings();
        settings.Voice.Voice = "alba";
        settings.Interview.CandidateName = "Ada";
        settings.Interview.Teaching = TeachingStyle.Socratic;
        Check(JSONValue.Parse(SettingsStore.Encode(settings)), [], data => SettingsStore.Decode(data));
    }

    private static byte[] Utf8(string text) => System.Text.Encoding.UTF8.GetBytes(text);

    [Fact]
    public void ASessionRecordNeedsOnlyWhatMakesItThatSession()
    {
        var record = SessionJSON.Decode<SessionRecord>(Utf8(OlderFilesTests.PreSamplingConfig));
        record.CandidateName = "Ada";
        record.Settings.Voice.Voice = "alba";
        // A lesson's style is optional: a file from before there were two styles has no key.
        record.Teaching = TeachingStyle.Walkthrough;
        Check(JSONValue.Parse(SessionJSON.Encode(record, SessionJson.Default.SessionRecord)),
        [
            "sessionID", "startedAt", "problem", "problem.id", "problem.title", "problem.difficulty",
            "language", "durationMinutes", "strictness", "mode", "interviewerName",
        ], data => SessionJSON.Decode<SessionRecord>(data));
    }

    [Fact]
    public void ASettingsFileFromBeforeTeachingStylesReadsAsWalkthrough()
    {
        var json = JSONValue.Parse(SettingsStore.Encode(new OpenGrindSettings())).ObjectValue!;
        var interview = json["interview"].ObjectValue!;
        Assert.True(interview.ContainsKey("teaching"), "the key this checks is written now");
        interview.Remove("teaching");
        json["interview"] = new JSONValue.Object(interview);
        var older = SettingsStore.Decode(Utf8(new JSONValue.Object(json).CompactText));
        Assert.Equal(TeachingStyle.Walkthrough, older.Interview.Teaching);
    }

    /// Files from before the catalog carry `problem.source` (a site link); it's no longer read,
    /// and a file that has it, whole or in part, still loads.
    [Fact]
    public void AnOlderRecordsSiteLinkIsIgnored()
    {
        var config = JSONValue.Parse(OlderFilesTests.PreSamplingConfig);
        Assert.NotNull(config["problem"]?["source"]); // the older file still has the key this checks
        var record = SessionJSON.Decode<SessionRecord>(Utf8(OlderFilesTests.PreSamplingConfig));
        Assert.Equivalent(new SessionProblem("best-time-to-buy-and-sell-stock", "Best Time to Buy and Sell Stock", Difficulty.Easy), record.Problem, strict: true);
        foreach (var key in new[] { "site", "number", "slug", "title", "url" })
        {
            var partial = Removing([new Step.Key("problem"), new Step.Key("source"), new Step.Key(key)], config);
            SessionJSON.Decode<SessionRecord>(SettingsTests.Bytes(partial)); // doesn't throw
        }
        var rewritten = JSONValue.Parse(SessionJSON.Encode(record, SessionJson.Default.SessionRecord));
        Assert.Null(rewritten["problem"]?["source"]); // a file written now has no site link
    }

    [Fact]
    public void AnOutcomeNeedsItsFactsAndListItemsButNotItsSummaries()
    {
        var outcome = SessionJSON.Decode<SessionOutcome>(Utf8(OlderFilesTests.PreSamplingOutcome));
        outcome.ReportError = "x";
        outcome.Cost.UnpricedModels = ["local"];
        outcome.FinalLanguage = CodeLanguage.Java;
        Check(JSONValue.Parse(SessionJSON.Encode(outcome, SessionJson.Default.SessionOutcome)),
        [
            "endedAt", "elapsed", "lastPhase", "lastRun.passed", "lastRun.status", "lastRun.total",
            "cost.lines[0].calls", "cost.lines[0].costUSD", "cost.lines[0].models", "cost.lines[0].purpose",
            "cost.lines[0].usage", "cost.lines[0].usage.cacheReadTokens", "cost.lines[0].usage.cacheWriteTokens",
            "cost.lines[0].usage.inputTokens", "cost.lines[0].usage.outputTokens",
            "latency.stages[0].count", "latency.stages[0].median", "latency.stages[0].name",
        ], data => SessionJSON.Decode<SessionOutcome>(data));
    }

    [Fact]
    public void TranscriptEntriesNeedTheirContent()
    {
        var entry = new TranscriptEntry(Speaker.Interviewer, "Hi", 0, plannedText: "Hi there", end: 1, interrupted: true);
        Check(JSONValue.Parse(SessionJSON.Encode([entry], SessionJson.Default.ListTranscriptEntry)),
            ["[0].id", "[0].speaker", "[0].text", "[0].start", "[0].interrupted"],
            data => SessionJSON.Decode(data, SessionJson.Default.ListTranscriptEntry));
    }

    [Fact]
    public void AReportInputNeedsWhatTheReportIsWrittenFrom()
    {
        var input = new ReportInput(
            new InterviewConfig(Fixtures.Dossier(), candidateName: "Ada"),
            [new TranscriptEntry(Speaker.Candidate, "Hi", 0, plannedText: "x", end: 1)],
            [new CodeSnapshot(10, "x", CodeLanguage.Java)],
            [new TestRunRecord(20, "x", Fixtures.PassingRun)],
            [new Notebook.EvidenceNote(1, RubricDimension.Coding, Notebook.EvidenceNote.PolarityType.Positive, "o", "q")],
            null, [new PhaseMark(Phase.Intro, 0)], 1, EndReason.UserEnded,
            30, languageSwitches: [new LanguageSwitch(5, CodeLanguage.Python, CodeLanguage.Java)],
            quietChecks: [new QuietCheck(25, CodeLanguage.Python, "s1", Brief, final: true, fromTheirRun: true)]);
        // The dossier has its own format and version (schema 1, or a converted catalog question), and the test run's
        // result is the runner's; neither is this module's to backfill.
        Check(JSONValue.Parse(SessionJSON.Encode(input, CoreJson.Default.ReportInput)),
        [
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
        ], data => SessionJSON.Decode(data, CoreJson.Default.ReportInput), skipped: ["config.dossier", "testRuns[0].result"]);
    }

    /// A brief with every optional field filled, so each is tried.
    internal static RunBrief Brief
    {
        get
        {
            var brief = new RunBrief(Fixtures.PassingRun, Fixtures.Dossier())
            {
                Failing = [new FailedCase("t", false, "s1", "[1]", "1", "2", 3)],
                Message = "m",
                Stages = "Stage 1 1/2",
                LoadError = true,
            };
            return brief;
        }
    }

    // MARK: - Helpers

    private abstract record Step
    {
        public sealed record Key(string Name) : Step;
        public sealed record Index(int At) : Step;
    }

    internal static void Check(JSONValue json, HashSet<string> expected, Func<byte[], object> read, HashSet<string>? skipped = null)
    {
        skipped ??= [];
        read(SettingsTests.Bytes(json)); // the sample itself reads back
        var required = new HashSet<string>();
        foreach (var path in Paths(json, []))
        {
            var name = Describe(path);
            if (skipped.Any(s => name != s && name.StartsWith(s, StringComparison.Ordinal))) continue;
            try
            {
                read(SettingsTests.Bytes(Removing(path, json)));
            }
            catch
            {
                required.Add(name);
            }
        }
        Assert.True(required.SetEquals(expected),
            $"newly required {string.Join(", ", required.Except(expected).Order())}; no longer required {string.Join(", ", expected.Except(required).Order())}");
    }

    /// Every key path, through objects and the first item of each list.
    private static List<List<Step>> Paths(JSONValue json, List<Step> prefix) => json switch
    {
        JSONValue.Object o => o.Value.Keys.Order(StringComparer.Ordinal).SelectMany(key =>
        {
            List<Step> here = [.. prefix, new Step.Key(key)];
            return new[] { here }.Concat(Paths(o.Value[key], here));
        }).ToList(),
        JSONValue.Array a when a.Value.Count > 0 => Paths(a.Value[0], [.. prefix, new Step.Index(0)]),
        _ => [],
    };

    private static JSONValue Removing(List<Step> path, JSONValue json)
    {
        if (path.Count == 0) return json;
        var rest = path.Skip(1).ToList();
        switch (path[0], json)
        {
            case (Step.Key key, JSONValue.Object o):
                var fields = new Dictionary<string, JSONValue>(o.Value);
                if (rest.Count == 0) fields.Remove(key.Name);
                else if (fields.TryGetValue(key.Name, out var inner)) fields[key.Name] = Removing(rest, inner);
                return new JSONValue.Object(fields);
            case (Step.Index index, JSONValue.Array a):
                var items = new List<JSONValue>(a.Value);
                items[index.At] = Removing(rest, items[index.At]);
                return new JSONValue.Array(items);
            default:
                return json;
        }
    }

    private static string Describe(List<Step> path) => path.Aggregate("", (output, step) => step switch
    {
        Step.Key key => output.Length == 0 ? key.Name : $"{output}.{key.Name}",
        Step.Index index => $"{output}[{index.At}]",
        _ => output,
    });
}
