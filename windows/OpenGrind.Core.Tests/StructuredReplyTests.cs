using System.Text.Json;
using System.Threading.Channels;

namespace OpenGrind.Core.Tests;

/// Lenient decoding of the thinker's notebook and the report, and the error text when nothing usable is there. The malformed
/// samples reproduce what local runs produced: evidence dimension "edgeCases" lost a whole notebook, and hire signal "strong" lost
/// a whole report.
public class StructuredReplyTests
{
    // MARK: - Finding the object

    [Fact]
    public void FindsTheObjectInsideProseAndFences()
    {
        var text = "Sure! Here it is:\n```json\n{\"a\": {\"b\": \"x}y\"}, \"c\": [1, 2]}\n```\nDone.";
        Assert.Equal("{\"a\": {\"b\": \"x}y\"}, \"c\": [1, 2]}", StructuredReply.FirstJSONObject(text));
    }

    [Fact]
    public void HandlesEscapedQuotesAndSkipsBrokenCandidates()
    {
        var text = """{not json} then {"q": "say \"}\" ok"}""";
        Assert.Equal("""{"q": "say \"}\" ok"}""", StructuredReply.FirstJSONObject(text));
    }

    [Fact]
    public void ReturnsNilWithoutAnObject()
    {
        Assert.Null(StructuredReply.FirstJSONObject("no braces here"));
        Assert.Null(StructuredReply.FirstJSONObject("{\"unterminated\": 1"));
    }

    [Fact]
    public void RawNewlinesAndTabsInsideStringsAreEscaped()
    {
        // What Qwen3-4B wrote as the simulated candidate: code with literal newlines and tabs.
        var text = "{\"say\": \"Here.\", \"code\": \"def f():\n\treturn 1\", \"runTests\": true}";
        Assert.Equal("""{"say": "Here.", "code": "def f():\n\treturn 1", "runTests": true}""", StructuredReply.FirstJSONObject(text));
        var move = StructuredReply.Decode(CoreJson.Default.SimulatedCandidateReply, text);
        Assert.True(move.Code == "def f():\n\treturn 1" && move.RunTests);
    }

    // MARK: - Notebook

    /// A notebook as a small local model writes it: right shape, a few wrong values.
    const string LocalNotebook = """
        {"summary": "Traced the edge case correctly.",
         "understanding": {"level": "Understood", "evidence": "restated the problem"},
         "approach": {"current": "prefix-max", "description": "left and right maxima", "correctness": "correct",
                      "timeComplexity": "O(n)", "spaceComplexity": "O(n)", "concerns": []},
         "codeReview": {"status": "complete", "bugs": [], "missingEdgeCases": []},
         "flags": {"misunderstanding": 0, "wrongApproach": "0.1", "stuck": 0, "rambling": 0, "offTrack": 0},
         "cutIn": {"should": false, "reason": "none", "confidence": 0, "line": null},
         "hint": {"levelGiven": 0, "due": false, "nextLevel": null, "wording": null},
         "playbook": [{"if": "they ask about space", "say": "Could you do it in constant space?"}],
         "phaseAdvice": {"moveTo": "follow-ups", "reason": "tests pass"},
         "newClarifications": [],
         "evidence": [
            {"minute": 6.8, "dimension": "edgeCases", "polarity": "positive", "observation": "Traced [0, 3, 0, 1].", "quote": null},
            {"minute": 7.1, "dimension": "communication", "polarity": "positive", "observation": "Explained clearly.", "quote": null}
         ]}
        """;

    [Fact]
    public void ANearMissEnumNoLongerLosesTheNotebook()
    {
        var n = ThinkerSession.DecodeNotebook(LocalNotebook);
        Assert.Equal([RubricDimension.Testing, RubricDimension.Communication], n.Evidence.Select(e => e.Dimension));
        Assert.Equal(Notebook.UnderstandingType.LevelType.Understood, n.Understanding.Level);
        Assert.Equal(Notebook.CodeReviewType.StatusType.BelievedComplete, n.CodeReview.Status);
        Assert.Equal(0.1, n.Flags.WrongApproach);
        Assert.Equal(Phase.FollowUps, n.PhaseAdvice.MoveTo);
        Assert.Single(n.Playbook);
        Assert.Equal(new HashSet<string> { "understanding.level", "codeReview.status", "flags.wrongApproach", "phaseAdvice.moveTo", "evidence[0].dimension" },
            n.DecodingRepairs.Select(r => r.Path).ToHashSet());
        Assert.All(n.DecodingRepairs, r => Assert.Equal(DecodingRepair.KindType.Mapped, r.Kind));
        Assert.Contains(n.DecodingRepairs, r => r.Detail == "\"edgeCases\" read as testing");
    }

    [Fact]
    public void UnreadableListItemsAreDroppedAndCounted()
    {
        var json = """
            {"summary": "s", "evidence": [
                {"minute": 1, "dimension": "vibes", "polarity": "positive", "observation": "?"},
                {"dimension": "coding", "polarity": "negative", "observation": "no minute"},
                "not an object",
                {"minute": "4.5", "dimension": "coding", "polarity": "meh", "observation": "kept"}],
             "playbook": [{"if": "x"}, {"condition": "they stall", "say": "What would you try?"}],
             "codeReview": {"status": "inProgress", "bugs": [{"severity": "high", "line": "12", "description": "off by one"},
                                                           {"severity": "minor"}], "missingEdgeCases": ["empty", 3]}}
            """;
        var n = ThinkerSession.DecodeNotebook(json);
        Assert.Single(n.Evidence);
        Assert.True(n.Evidence[0].Minute == 4.5 && n.Evidence[0].Polarity == Notebook.EvidenceNote.PolarityType.Neutral);
        Assert.Equal([new Notebook.PlaybookLine("they stall", "What would you try?")], n.Playbook);
        Assert.Equal([new Notebook.Bug(Notebook.Bug.SeverityType.Major, 12, "off by one", null)], n.CodeReview.Bugs);
        Assert.Equal(["empty"], n.CodeReview.MissingEdgeCases);
        var dropped = n.DecodingRepairs.Where(r => r.Kind == DecodingRepair.KindType.Dropped).Select(r => r.Path);
        Assert.Equal(["codeReview.bugs[1]", "codeReview.missingEdgeCases[1]", "playbook[0]", "evidence[0]", "evidence[1]", "evidence[2]"], dropped);
        Assert.Contains(n.DecodingRepairs, r => r.Path == "evidence[0]" && r.Detail.Contains("\"vibes\" isn't one of"));
    }

    [Fact]
    public void MissingSectionsMeanTheEngineDoesNothing()
    {
        var n = ThinkerSession.DecodeNotebook("""{"summary": "Only a summary."}""");
        Assert.Equal("Only a summary.", n.Summary);
        Assert.Equal(new Notebook.FlagsType(), n.Flags);
        Assert.Equal(Notebook.CutInAdvice.None, n.CutIn);
        Assert.True(n.Hint.LevelGiven == 0 && !n.Hint.Due);
        Assert.Null(n.PhaseAdvice.MoveTo);
        Assert.True(n.Playbook.Count == 0 && n.Evidence.Count == 0 && n.NewClarifications.Count == 0);
        Assert.Equal(10, n.DecodingRepairs.Count);
        Assert.All(n.DecodingRepairs, r => Assert.Equal(DecodingRepair.KindType.Defaulted, r.Kind));
    }

    [Fact]
    public void ConfidencesAndFlagsAreReadSafely()
    {
        var json = """
            {"summary": "s", "flags": {"misunderstanding": 85, "wrongApproach": 250, "stuck": -1, "rambling": "0.3"},
             "cutIn": {"should": "yes", "reason": "bug", "confidence": "90", "line": 7},
             "hint": {"levelGiven": -2, "due": 1, "nextLevel": 2.0, "wording": "Which values have you seen?"}}
            """;
        var n = ThinkerSession.DecodeNotebook(json);
        Assert.Equal(0.85, n.Flags.Misunderstanding);  // a percentage, not certainty
        Assert.True(n.Flags.WrongApproach == 0 && n.Flags.Stuck == 0);  // out of range counts as nothing
        Assert.True(n.Flags.Rambling == 0.3 && n.Flags.OffTrack == 0);
        Assert.True(n.CutIn.Should && n.CutIn.Reason == CutInReason.None);  // there is no bug cut-in
        Assert.True(n.CutIn.Confidence == 0.9 && n.CutIn.Line is null);
        Assert.True(n.Hint.LevelGiven == 0 && n.Hint.Due && n.Hint.NextLevel == 2);
    }

    [Fact]
    public void ANotebookWithoutASummaryIsStillAnError()
    {
        Assert.ThrowsAny<StructuredReplyError>(() => ThinkerSession.DecodeNotebook("{\"summary\": 3}"));
        Assert.ThrowsAny<StructuredReplyError>(() => ThinkerSession.DecodeNotebook("{\"flags\": {}}"));
        Assert.ThrowsAny<StructuredReplyError>(() => ThinkerSession.DecodeNotebook("[1, 2]"));
    }

    [Fact]
    public void RepairsAreSavedOnlyWhenThereAreSome()
    {
        var repaired = ThinkerSession.DecodeNotebook(LocalNotebook);
        var saved = JSONValue.SortedCompactText(repaired, CoreJson.Default.Notebook);
        Assert.Contains("\"decodingRepairs\"", saved);
        var reloaded = JsonSerializer.Deserialize(saved, CoreJson.Default.Notebook)!;
        // Reading our own file back adds no repairs and keeps the saved ones.
        Assert.Equivalent(repaired, reloaded, strict: true);

        var clean = Fixtures.Notebook();
        Assert.DoesNotContain("decodingRepairs", Fixtures.NotebookJSON(clean));
        Assert.Empty(ThinkerSession.DecodeNotebook(Fixtures.NotebookJSON(clean)).DecodingRepairs);
    }

    // MARK: - Report

    static string ReportJSON(string dimensions, string overall = "leanHire",
        string timeline = """{"minute": 0, "phase": "intro", "event": "Problem presented"}""") =>
        $$$"""
        {"overall": "{{{overall}}}", "headline": "Solid.", "dimensions": [{{{dimensions}}}],
         "wentWell": ["Traced an example"], "toWorkOn": ["Ask about space"], "timeline": [{{{timeline}}}],
         "optimalSolution": {"name": "Two pointers", "idea": "i", "timeComplexity": "O(n)", "spaceComplexity": "O(1)",
                             "explanation": "e", "code": "c", "comparedToCandidate": "x"}}
        """;

    static readonly ReportGenerator Generator = ReportGenerator.Of("{{LANGUAGE}}{{STRICTNESS}}{{DOSSIER}}");

    static Report Parse(ChatCompletion completion) => Generator.Parse(completion);

    static Report Parse(string json) => Parse(new ChatCompletion(json, ChatCompletion.StopReasonType.EndTurn, new Usage(), totalTime: 1, model: "m"));

    [Fact]
    public void StrongIsAStrongHireAndTheReportSurvives()
    {
        // dimensions[1].signal was "strong" in the trapping-rain-water run, which lost the report.
        var json = ReportJSON("""
            {"dimension": "problemSolving", "signal": "hire", "summary": "Found it.", "evidence": []},
            {"dimension": "coding", "signal": "strong", "summary": "Clean.", "evidence": [{"minute": 6, "quote": "left_max", "comment": "Good."}]}
            """, overall: "Strong Hire");
        var report = Parse(json);
        Assert.Equal(Report.HireSignal.StrongHire, report.Overall);
        Assert.Equal([Report.HireSignal.Hire, Report.HireSignal.StrongHire], report.Dimensions.Select(d => d.Signal));
        Assert.Equal(["dimensions[1].signal: \"strong\" read as strongHire", "overall: \"Strong Hire\" read as strongHire"],
            report.DecodingRepairs.Select(r => r.Description));
    }

    [Fact]
    public void BadEntriesAreDroppedAndOverallIsDerivedWhenUnreadable()
    {
        var json = ReportJSON("""
            {"dimension": "coding", "signal": "hire", "summary": "a", "evidence": [{"minute": null, "quote": "x", "comment": "y"}, {"comment": "no quote"}]},
            {"dimension": "edge cases", "signal": "noHire", "summary": "b", "evidence": []},
            {"dimension": "testing", "signal": "leanHire", "summary": "the row the model wrote for testing", "evidence": []},
            {"dimension": "communication", "signal": "mixed", "summary": "c", "evidence": []},
            {"dimension": "complexity", "signal": "leanNoHire", "summary": "d"}
            """, overall: "borderline", timeline: """
            {"minute": 3, "phase": "debrief", "event": "?"}, {"minute": 5, "phase": "Coding", "event": "Started coding"}
            """);
        var report = Parse(json);
        Assert.Equal([RubricDimension.Coding, RubricDimension.Testing, RubricDimension.Complexity], report.Dimensions.Select(d => d.Dimension));
        Assert.Equal("the row the model wrote for testing", report.Dimensions[1].Summary);
        Assert.Single(report.Dimensions[0].Evidence);
        Assert.Equal(Report.HireSignal.LeanHire, report.Overall);  // median of hire, leanHire, leanNoHire
        Assert.Equal([new Report.TimelineEntry(5, Phase.Coding, "Started coding")], report.Timeline);
        var dropped = report.DecodingRepairs.Where(r => r.Kind == DecodingRepair.KindType.Dropped).Select(r => r.Path).ToHashSet();
        Assert.Equal(new HashSet<string> { "dimensions[0].evidence[1]", "dimensions[1]", "dimensions[3]", "timeline[0]" }, dropped);
        Assert.Contains(report.DecodingRepairs, r => r.Path == "overall" && r.Kind == DecodingRepair.KindType.Defaulted);
    }

    /// A near miss mapped onto a dimension the model also wrote by name is the duplicate, wherever it comes: the exact entry is the
    /// model's own row for that dimension.
    [Fact]
    public void AnExactDimensionWinsOverANearMissMappedOntoIt()
    {
        var nearMiss = """{"dimension": "debugging", "signal": "noHire", "summary": "near miss", "evidence": []}""";
        var exact = """{"dimension": "testing", "signal": "hire", "summary": "exact", "evidence": []}""";
        foreach (var dimensions in new[] { $"{nearMiss}, {exact}", $"{exact}, {nearMiss}" })
        {
            var report = Parse(ReportJSON(dimensions));
            Assert.Equal(["exact"], report.Dimensions.Select(d => d.Summary));
            Assert.Contains(report.DecodingRepairs, r => r.Kind == DecodingRepair.KindType.Dropped && r.Detail.StartsWith("a second entry for testing"));
        }
        // Two near misses, or two exact entries: the first is kept.
        var other = """{"dimension": "edge cases", "signal": "hire", "summary": "second", "evidence": []}""";
        Assert.Equal(["near miss"], Parse(ReportJSON($"{nearMiss}, {other}")).Dimensions.Select(d => d.Summary));
    }

    /// The reply a model gives when it never saw the schema and guesses the field names.
    [Fact]
    public void AVerdictWithNothingBehindItIsNotAReport()
    {
        var guessed = """
            {"overall": "Hire", "summary": "Strong candidate.", "assessments": [{"area": "coding", "rating": 4}],
             "strengths": ["Fast"], "improvements": ["Testing"]}
            """;
        var error = Assert.ThrowsAny<StructuredReplyError>(() => Parse(guessed));
        Assert.Equal("The report model's answer didn't match the schema: no readable dimension "
            + "and no headline (the answer's fields: assessments, improvements, overall, strengths, summary)", error.Message);
        Assert.ThrowsAny<StructuredReplyError>(() => Parse("""{"overall": "hire", "headline": "  ", "dimensions": []}"""));
        // Either a headline or one readable dimension is enough to keep it.
        Assert.Equal("Clear hire.", Parse("""{"overall": "hire", "headline": "Clear hire."}""").Headline);
    }

    // MARK: - Stop reasons

    static ChatCompletion Completion(string text, ChatCompletion.StopReasonType stop, int outputTokens = 0) =>
        new(text, stop, new Usage(outputTokens: outputTokens), totalTime: 1, model: "m");

    [Fact]
    public void AReportCutOffAtTheTokenLimitSaysSo()
    {
        // Everything but the end of optimalSolution arrived. Read as it stands, the first complete object in it is
        // dimensions[0], and the error blamed a missing "overall".
        var full = ReportJSON("""
            {"dimension": "problemSolving", "signal": "hire", "summary": "Found it.", "evidence": []},
            {"dimension": "coding", "signal": "hire", "summary": "Clean.", "evidence": []}
            """);
        var cut = full[..full.IndexOf("\"explanation\"", StringComparison.Ordinal)];
        var error = Assert.ThrowsAny<StructuredReplyError>(() => Parse(Completion(cut, ChatCompletion.StopReasonType.MaxTokens, outputTokens: 16_000)));
        Assert.Equal(new StructuredReplyError.CutOff("Report", 16_000), error);
        Assert.Equal("The report model's answer was cut off after 16000 output tokens, before it "
            + "was complete. A lower effort for that model in Settings leaves more room for the answer.", error.Message);
        // The same text with any other stop reason is what it is: a schema problem.
        var other = Assert.ThrowsAny<StructuredReplyError>(() => Parse(Completion(cut, ChatCompletion.StopReasonType.EndTurn)));
        Assert.Equal(new StructuredReplyError.Undecodable("Report", "overall: missing, and no readable dimension to derive it from"), other);
        // A provider that reports no usage still gets a sentence that reads.
        Assert.StartsWith("The thinker model's answer was cut off at its output limit, before it was complete.",
            new StructuredReplyError.CutOff("Notebook", 0).Message);
    }

    [Fact]
    public void ARefusedReportIsDiscardedUnread()
    {
        var full = ReportJSON("""{"dimension": "coding", "signal": "hire", "summary": "s", "evidence": []}""");
        foreach (var text in new[] { "", full })
        {
            var error = Assert.ThrowsAny<StructuredReplyError>(() => Parse(Completion(text, ChatCompletion.StopReasonType.Refusal)));
            Assert.Equal(new StructuredReplyError.Refused("Report"), error);
        }
        Assert.Equal("The report model declined to answer (a refusal), so nothing it wrote was used. Trying again may work.",
            new StructuredReplyError.Refused("Report").Message);
    }

    [Fact]
    public void ACompleteReportFollowedByRamblingUpToTheLimitIsKept()
    {
        var full = ReportJSON("""{"dimension": "coding", "signal": "hire", "summary": "s", "evidence": []}""");
        var report = Parse(Completion(full + "\nThat's the report. Also, also, also", ChatCompletion.StopReasonType.MaxTokens));
        Assert.Equal(Report.HireSignal.LeanHire, report.Overall);
    }

    [Fact]
    public void TheReportHasRoomToThinkAtEveryEffort()
    {
        // Opus 5.5 can't turn thinking off, and thinking counts toward max_tokens; the API guide asks for at least 64K at effort xhigh
        // or max, which Settings offers for the report.
        Assert.True(Generator.MaxTokens >= 64_000);
        Assert.True(new ReportGenerator(effort: Effort.Max).MaxTokens >= 64_000);
    }

    [Fact]
    public void MedianSignalIsTheCautiousOne()
    {
        Assert.Null(Report.OverallOf([]));
        Assert.Equal(Report.HireSignal.StrongHire, Report.OverallOf([Report.HireSignal.StrongHire]));
        Assert.Equal(Report.HireSignal.NoHire, Report.OverallOf([Report.HireSignal.Hire, Report.HireSignal.NoHire]));
        Assert.Equal(Report.HireSignal.LeanHire,
            Report.OverallOf([Report.HireSignal.StrongHire, Report.HireSignal.Hire, Report.HireSignal.LeanHire, Report.HireSignal.NoHire]));
    }

    [Fact]
    public void MissingTextIsLeftEmptyNotFatal()
    {
        var report = Parse("""{"overall": "hire", "dimensions": [{"dimension": "coding", "signal": "hire", "summary": "s", "evidence": []}]}""");
        Assert.True(report.Overall == Report.HireSignal.Hire && report.Headline.Length == 0);
        Assert.Equal(Report.OptimalSolutionType.Empty, report.OptimalSolution);
        Assert.Equal(new HashSet<string> { "headline", "wentWell", "toWorkOn", "timeline", "optimalSolution" },
            report.DecodingRepairs.Select(r => r.Path).ToHashSet());
    }

    [Fact]
    public void AReplyWithNothingToJudgeByIsAReadableError()
    {
        var error = Assert.ThrowsAny<StructuredReplyError>(() => Parse("""{"headline": "I liked them."}"""));
        Assert.Equal("The report model's answer didn't match the schema: overall: missing, and no readable dimension to derive it from", error.Message);
        var prose = Assert.ThrowsAny<StructuredReplyError>(() => Parse("I can't write this report."));
        Assert.Equal("The report model's answer had no JSON object in it.", prose.Message);
    }

    [Fact]
    public void ASavedReportRoundTrips()
    {
        var report = Parse(ReportJSON("""{"dimension": "coding", "signal": "strong", "summary": "s", "evidence": []}"""));
        var data = JsonSerializer.SerializeToUtf8Bytes(report, CoreJson.Default.Report);
        Assert.Equivalent(report, JsonSerializer.Deserialize(data, CoreJson.Default.Report), strict: true);
    }

    // MARK: - Simulated candidate

    [Fact]
    public void ACandidateMoveWithoutRunTestsIsNotLost()
    {
        var move = StructuredReply.Decode(CoreJson.Default.SimulatedCandidateReply, """{"say": "Can k be zero?"}""");
        Assert.True(move.Say == "Can k be zero?" && move.Code is null && !move.RunTests);
        Assert.Equal(["runTests"], move.DecodingRepairs.Select(r => r.Path));
        var codeOnly = StructuredReply.Decode(CoreJson.Default.SimulatedCandidateReply, """{"code": "x = 1", "runTests": "true"}""");
        Assert.True(codeOnly.Say.Length == 0 && codeOnly.Code == "x = 1" && codeOnly.RunTests);
        Assert.Throws<StructuredReplyError.Undecodable>(() => StructuredReply.Decode(CoreJson.Default.SimulatedCandidateReply, """{"runTests": true}"""));
    }

    // MARK: - Enum tables

    [Fact]
    public void NearMissesOfEveryCaseMatch()
    {
        Assert.Equal(Report.HireSignal.StrongNoHire, LenientEnum.LenientMatch<Report.HireSignal>("strong_no_hire")?.Value);
        Assert.Equal(Report.HireSignal.LeanNoHire, LenientEnum.LenientMatch<Report.HireSignal>("LEAN-NO-HIRE")?.Value);
        Assert.True(LenientEnum.LenientMatch<Report.HireSignal>("hire")?.Exact);
        Assert.Null(LenientEnum.LenientMatch<Report.HireSignal>("mixed"));  // not guessed
        Assert.Equal(Phase.WrapUp, LenientEnum.LenientMatch<Phase>("Wrap up")?.Value);
        Assert.Equal(RubricDimension.ProblemSolving, LenientEnum.LenientMatch<RubricDimension>("Problem Solving")?.Value);
        Assert.Equal(CutInReason.TimeLimit, LenientEnum.LenientMatch<CutInReason>("time limit")?.Value);
    }

    [Fact]
    public void AmbiguousDimensionWordsAreNotGuessed()
    {
        // The app calls the complexity row "Complexity analysis", and problem solving is analysis too; "optimization" is either the
        // optimal approach or its complexity.
        foreach (var word in new[] { "analysis", "Analysis", "optimization", "optimisation" })
            Assert.Null(LenientEnum.LenientMatch<RubricDimension>(word));
        Assert.Equal(RubricDimension.Complexity, LenientEnum.LenientMatch<RubricDimension>("Complexity Analysis")?.Value);
    }

    static void Check<E>() where E : struct, Enum
    {
        var caseKeys = RawEnum.AllCases<E>().Select(c => LenientEnum.LenientKey(RawEnum.Of(c))).ToHashSet();
        foreach (var key in LenientEnums.Synonyms<E>().Keys)
        {
            Assert.True(LenientEnum.LenientKey(key) == key, $"{typeof(E).Name} synonym {key} isn't normalised");
            Assert.False(caseKeys.Contains(key), $"{typeof(E).Name} synonym {key} shadows a case");
        }
        Assert.NotEmpty(LenientEnums.Synonyms<E>());
    }

    [Fact]
    public void SynonymTablesAreNormalisedAndUnambiguous()
    {
        Check<Report.HireSignal>();
        Check<RubricDimension>();
        Check<Phase>();
        Check<Notebook.UnderstandingType.LevelType>();
        Check<Notebook.ApproachAssessment.CorrectnessType>();
        Check<Notebook.CodeReviewType.StatusType>();
        Check<Notebook.Bug.SeverityType>();
        Check<Notebook.EvidenceNote.PolarityType>();
        Check<CutInReason>();
    }
}

public class ModelErrorTextTests
{
    [Fact]
    public void ChatModelErrorsSayWhatHappenedAndWhatToDo()
    {
        Assert.Equal("The API key was rejected (HTTP 401 authentication_error: invalid x-api-key). Check the key in Settings.",
            new ChatModelError.Http(401, "authentication_error", "invalid x-api-key").Message);
        Assert.Equal("Claude is overloaded right now (HTTP 529 overloaded_error: Overloaded). Try again in a minute.",
            new ChatModelError.Http(529, "overloaded_error", "Overloaded").Message);
        Assert.Equal("The model or endpoint wasn't found (HTTP 404: model 'qwen9' not found). Check the model name and server URL in Settings.",
            new ChatModelError.Http(404, null, "model 'qwen9' not found").Message);
        Assert.Equal("The local model server has stopped generating (HTTP 404: generation thread died). Restart it.",
            new ChatModelError.Http(404, null, "generation thread died").Message);
        Assert.Equal("Couldn't reach the model: The Internet connection appears to be offline.",
            new ChatModelError.Transport("The Internet connection appears to be offline.").Message);
        foreach (ChatModelError error in new ChatModelError[] { new ChatModelError.NoCompletion(), new ChatModelError.MissingAPIKey(),
                     new ChatModelError.UnsupportedFeature("x"), new ChatModelError.Decoding("y") })
        {
            Assert.DoesNotContain("couldn't be completed", error.Message);
        }
    }

    [Fact]
    public void StructuredReplyErrorsNameTheRole()
    {
        Assert.Equal("The thinker model's answer didn't match the schema: summary: missing",
            new StructuredReplyError.Undecodable("Notebook", "summary: missing").Message);
        Assert.Equal("The simulated candidate model's answer didn't match the schema: say: missing, and so is code",
            new StructuredReplyError.Undecodable("SimulatedCandidateReply", "say: missing, and so is code").Message);
        Assert.StartsWith("The thinker model declined to answer", new StructuredReplyError.Refused("Notebook").Message);
        Assert.Equal("The model's Notebook was cut off at the token limit (8000 output tokens)",
            new StructuredReplyError.CutOff("Notebook", 8000).Description);
    }
}

public class CompleteTests
{
    /// A model whose stream never ends by itself.
    sealed class HangingModel : IChatModel
    {
        public string ProviderName => "hanging";
        public List<Channel<ChatEvent>> Channels { get; } = [];

        public IAsyncEnumerable<ChatEvent> Stream(ChatRequest request)
        {
            var channel = Channel.CreateUnbounded<ChatEvent>();
            Channels.Add(channel);
            return channel.Reader.ReadAllAsync();
        }
    }

    [Fact]
    public async Task ACancelledCallThrowsCancellationNotNoCompletion()
    {
        var model = new HangingModel();
        var request = new ChatRequest("m", [], [ChatMessage.User("Hi")], 10, ChatRequest.PurposeType.Thinker);
        using var cancel = new CancellationTokenSource();
        var call = model.Complete(request, cancel.Token);
        await Task.Delay(30, TestContext.Current.CancellationToken);  // quiet: lets the call start; a cancel before it starts throws the same
        cancel.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => call);
    }
}
