using System.Text.Json;
using System.Text.RegularExpressions;

namespace OpenGrind.Core.Tests;

/// The report cites ids and the app copies the words: every quote is exactly what was said or written, and a citation that names
/// nothing shown is dropped and counted.
public class CitationTests
{
    static ReportInput Input(List<TranscriptEntry> transcript, List<CodeSnapshot>? code = null, ProblemDossier? dossier = null) =>
        new(
            config: new InterviewConfig(dossier ?? Fixtures.Dossier, language: CodeLanguage.Python), transcript: transcript,
            codeTimeline: code ?? [], testRuns: [], evidence: [], finalNotebook: null, phaseTimeline: [], hintLevelGiven: 0,
            endReason: EndReason.TimeUp, elapsed: 2700);

    static TranscriptEntry Said(string text, double at) => new(Speaker.Candidate, text, start: at);
    static TranscriptEntry Asked(string text, double at) => new(Speaker.Interviewer, text, start: at);

    static readonly ReportInput Session = Input(
        [
            Asked("The problem is on your screen.", at: 2),
            Said("Can k be zero? I think it can.", at: 40),
            new TranscriptEntry(Speaker.Interviewer, "", plannedText: "never heard", start: 45, interrupted: true),
            Said("Then two equal values count.", at: 50),
            Asked("Have you thought about a set?", at: 60),
            Said("I'll keep a set of what I've seen.", at: 90),
            new TranscriptEntry(Speaker.Event, "[ran the tests: 1/2 passed]", start: 120),
            Said("Now both pass.", at: 130),
        ],
        [
            new CodeSnapshot(at: 600, code: "def has_pair_with_gap(nums, k):\n    pass"),
            new CodeSnapshot(at: 900, code: "def has_pair_with_gap(nums, k):\n    seen = set()\n    for x in nums:\n        if x - k in seen:\n            return True\n        seen.add(x)\n    return False"),
        ]);

    /// The printed session, read back: every id it shows resolves to exactly the words printed after it.
    static List<(string Id, string Words)> PrintedIDs(string text)
    {
        var @out = new List<(string, string)>();
        string? snapshot = null;
        string? file = null;
        foreach (var line in text.Split('\n'))
        {
            if (Regex.Match(line, @"^(T\d+) (.*)$") is { Success: true } t) @out.Add((t.Groups[1].Value, t.Groups[2].Value));
            if (Regex.Match(line, @"^### (C\d+):") is { Success: true } c) { snapshot = c.Groups[1].Value; file = null; }
            if (BuildProjectText.PathInHeader(line) is { } p) file = p;
            if (snapshot is not null && Regex.Match(line, @"^\s*(\d+)\| (.*)$") is { Success: true } n)
            {
                @out.Add((file is null ? $"{snapshot}:{n.Groups[1].Value}" : $"{snapshot}:{file}:{n.Groups[1].Value}", n.Groups[2].Value));
            }
        }
        return @out;
    }

    // Every id the session prints resolves to the words printed with it, exactly
    [Fact]
    public void PrintedIDsResolve()
    {
        var text = ReportGenerator.RenderSession(Session, numbered: true);
        var ids = PrintedIDs(text);
        Assert.Equal(["T1", "T2", "T3", "T4", "T5"], ids.Select(i => i.Id).Where(id => id.StartsWith('T')));
        var index = new SessionIndex(Session);
        foreach (var (id, words) in ids) Assert.True(words == index.Resolve(id)?.Quote, id);
        Assert.Contains("[0:40] Candidate:\nT1 Can k be zero?\nT2 I think it can.", text);
        Assert.True(text.Contains("[1:00] Interviewer: Have you thought about a set?"), "the interviewer's lines carry no id");
        Assert.Contains("### C2: final code at 15:00", text);
    }

    // The session says how to cite, and every example it gives resolves
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void HowToCite(bool project)
    {
        var code = project ? "=== src/garage.py ===\nclass Garage:\n    pass\n=== car.py ===\nclass Car:\n    pass\n"
            : "def f(nums):\n    return 1\n";
        var input = Input([Said("I would start with the plain loop.", at: 10)], [new CodeSnapshot(at: 60, code: code)]);
        var text = ReportGenerator.RenderSession(input, numbered: true);
        var legend = text.Split("## How to cite")[^1].Split("## Transcript")[0];
        Assert.True(legend.Contains($"at most {SessionIndex.MaxTranscriptIDs} ids") && legend.Contains($"at most {SessionIndex.MaxCodeLines} lines"));
        Assert.Equal(project, legend.Contains("C<k>:<file>:<line>"));
        var examples = Regex.Matches(legend, @"for example (\S+)\.").Select(m => m.Groups[1].Value).ToList();
        Assert.True(examples.Count == 2, legend);
        var index = new SessionIndex(input);
        foreach (var example in examples) Assert.True(index.Resolve(example) is not null, example);
        // Printed before the transcript, and only when the session is numbered.
        Assert.True(text.IndexOf("## How to cite", StringComparison.Ordinal) < text.IndexOf("## Transcript", StringComparison.Ordinal));
        Assert.DoesNotContain("How to cite", ReportGenerator.RenderSession(input, numbered: false));
    }

    // A session with nothing to cite prints no way to cite
    [Fact]
    public void NothingToCite()
    {
        var text = ReportGenerator.RenderSession(Input([Asked("Hello.", at: 1)]), numbered: true);
        Assert.DoesNotContain("How to cite", text);
    }

    // Printed and resolved agree on a long transcript and on code cut and left out
    [Fact]
    public void AgreeWhenCut()
    {
        var @long = string.Join("\n", Enumerable.Range(1, 400).Select(i => $"    x{i} = {i}"));
        var project = "=== a.py ===\n" + string.Join("\n", Enumerable.Range(1, 150).Select(i => $"a{i} = 1")) + "\n=== b.py ===\n"
            + string.Join("\n", Enumerable.Range(1, 150).Select(i => $"b{i} = 2"));
        var speech = Enumerable.Range(1, 60).Select(i => Said($"Sentence {i} of mine. And another one, number {i}.", at: i * 10.0)).ToList();
        var input = Input(speech, [new CodeSnapshot(at: 100, code: @long), new CodeSnapshot(at: 200, code: project)]);
        var text = ReportGenerator.RenderSession(input, numbered: true);
        Assert.True(text.Contains("lines omitted") && text.Contains("the rest is cut here"));
        var ids = PrintedIDs(text);
        Assert.True(ids.Count > 300);
        var index = new SessionIndex(input);
        foreach (var (id, words) in ids) Assert.True(words == index.Resolve(id)?.Quote, id);
        // A line left out of the listing names nothing.
        Assert.Null(index.Resolve("C1:100"));
        Assert.Equal("a3 = 1", index.Resolve("C2:a.py:3")?.Quote);
    }

    // A range joins pieces of one run: exact within a turn, a line break between turns
    [Fact]
    public void Ranges()
    {
        var index = new SessionIndex(Session);
        Assert.Equal("Can k be zero? I think it can.", index.Resolve("T1-T2")?.Quote);
        Assert.True("Can k be zero? I think it can.\nThen two equal values count." == index.Resolve("T1-3")?.Quote,
            "an unheard interviewer line doesn't break the run");
        Assert.Equal("    seen = set()\n    for x in nums:", index.Resolve("C2:2-3")?.Quote);
        Assert.Equal("I'll keep a set of what I've seen.", index.Resolve(" t4 ")?.Quote);
    }

    // What names nothing shown resolves to nothing
    [Theory]
    [InlineData("T3-T4")]
    [InlineData("T4-T5")]
    [InlineData("T0")]
    [InlineData("T6")]
    [InlineData("T1-T5")]
    [InlineData("T2-T1")]
    [InlineData("")]
    [InlineData("X1")]
    [InlineData("T")]
    [InlineData("C3:1")]
    [InlineData("C2:0")]
    [InlineData("C2:1-9")]
    [InlineData("C2:8")]
    [InlineData("C1:x.py:1")]
    [InlineData("C2")]
    [InlineData("Tone")]
    public void Unresolved(string cite)
    {
        Assert.True(new SessionIndex(Session).Resolve(cite) is null, cite);
    }

    // The minute is the source's, never the model's
    [Fact]
    public void MinuteFromSource()
    {
        var index = new SessionIndex(Session);
        Assert.Equal(50.0 / 60, index.Resolve("T3")!.Value.Minute);
        Assert.Equal(15, index.Resolve("C2:4")!.Value.Minute);
    }

    // A project's file name may hold dots and slashes
    [Fact]
    public void ProjectPaths()
    {
        var project = "=== src/v1.2/shelf.py ===\nclass Shelf:\n    pass\n=== book.py ===\nclass Book:\n    pass\n";
        var index = new SessionIndex(Input([], [new CodeSnapshot(at: 60, code: project)]));
        Assert.Equal("class Shelf:\n    pass", index.Resolve("C1:src/v1.2/shelf.py:1-2")?.Quote);
        Assert.Equal("class Book:", index.Resolve("C1:book.py:1")?.Quote);
        Assert.True(index.Resolve("C1:1") is null, "a project's line needs its file");
    }

    // An unpunctuated minute of speech becomes pieces of at most the limit, cut between words
    [Fact]
    public void LongSpeechIsCut()
    {
        var words = string.Join(" ", Enumerable.Range(1, 400).Select(i => $"word{i}"));
        var index = new SessionIndex(Input([Said(words, at: 10)]));
        var pieces = Enumerable.Range(1, index.Pieces.Count).Select(i => index.Resolve($"T{i}")?.Quote).OfType<string>().ToList();
        Assert.True(pieces.Count > 5 && pieces.All(p => Characters.Count(p) <= SessionIndex.MaxPiece));
        Assert.True(string.Join(" ", pieces) == words, "nothing lost between pieces");
        // A script written without spaces still cuts, at the system's word boundaries.
        var unspaced = string.Concat(Enumerable.Repeat("今日は良い天気です", 60));
        var cut = new SessionIndex(Input([Said(unspaced, at: 10)]));
        var parts = Enumerable.Range(1, cut.Pieces.Count).Select(i => cut.Resolve($"T{i}")?.Quote).OfType<string>().ToList();
        Assert.True(parts.Count > 1 && parts.All(p => Characters.Count(p) <= SessionIndex.MaxPiece) && string.Concat(parts) == unspaced);
    }

    static Report MakeReport(Dictionary<RubricDimension, List<string?>> cites, string quote = "") =>
        new(
            overall: Report.HireSignal.LeanHire, headline: "h",
            dimensions: RubricDimension.Dimensions(SessionFormat.Coding).Select(d =>
                new Report.DimensionAssessment(d, Report.HireSignal.LeanHire, "s",
                    (cites.GetValueOrDefault(d) ?? []).Select(c => new Report.EvidenceQuote(minute: null, quote: quote, comment: "c", cite: c)).ToList())).ToList(),
            strengths: [], focusAreas: [], timeline: [], optimalSolution: Report.OptimalSolutionType.Empty);

    // Citations that name nothing are dropped and counted, and an interviewer's words can't be cited
    [Fact]
    public void DroppedAndCounted()
    {
        var cited = MakeReport(new()
        {
            [RubricDimension.Communication] = ["T1", "T9"], [RubricDimension.Coding] = ["C2:2"],
            [RubricDimension.ProblemSolving] = ["T4", null, ""],
        }, quote: "a quote the model wrote itself").Citing(Session);
        Assert.Equal(["Can k be zero?"], cited.Dimensions.First(d => d.Dimension == RubricDimension.Communication).Evidence.Select(e => e.Quote));
        Assert.Equal("    seen = set()", cited.Dimensions.First(d => d.Dimension == RubricDimension.Coding).Evidence.FirstOrDefault()?.Quote);
        Assert.Equal(new List<string?> { "T4" }, cited.Dimensions.First(d => d.Dimension == RubricDimension.ProblemSolving).Evidence.Select(e => e.Cite));
        Assert.Equivalent(
            new Report.QuoteCheckType(@checked: 6, dropped: 3, dimensionsWithoutQuote: [RubricDimension.Testing, RubricDimension.Complexity]),
            cited.QuoteCheck, strict: true);
        // No id points at an interviewer's line: "Have you thought about a set?" is not one of T1…T5.
        var index = new SessionIndex(Session);
        Assert.DoesNotContain(Enumerable.Range(1, 5), i => index.Resolve($"T{i}")?.Quote.Contains("Have you thought") == true);
    }

    // A dimension left with no quote is named, and its score stands
    [Fact]
    public void WithoutQuote()
    {
        var cited = MakeReport(new() { [RubricDimension.Testing] = ["T77"] }).Citing(Session);
        var testing = cited.Dimensions.First(d => d.Dimension == RubricDimension.Testing);
        Assert.True(testing.Evidence.Count == 0 && testing.Score == 3 && cited.LacksQuote(testing));
        Assert.True(!MakeReport([]).LacksQuote(testing), "a report from before checks shows what it always did");
    }

    // A saved report keeps its quotes and citations, and is never resolved again on load
    [Fact]
    public void SaveAndReload()
    {
        var cited = MakeReport(new() { [RubricDimension.Coding] = ["C2:2", "T99"] }).Citing(Session);
        var data = JsonSerializer.SerializeToUtf8Bytes(cited, CoreJson.Default.Report);
        var back = JsonSerializer.Deserialize(data, CoreJson.Default.Report)!;
        Assert.Equivalent(cited, back, strict: true);
        Assert.Empty(back.DecodingRepairs);
        var first = back.Dimensions.First(d => d.Dimension == RubricDimension.Coding).Evidence.FirstOrDefault();
        Assert.Equal(("    seen = set()", "C2:2"), (first?.Quote ?? "", first?.Cite));
    }

    // An old saved report, with quotes and no citations or check, reads and shows as before
    [Fact]
    public void OldReport()
    {
        var json = """
            {"overall":"leanHire","headline":"h","dimensions":[{"dimension":"coding","signal":"hire","score":4,"summary":"s","evidence":[
              {"minute":20,"quote":"seen = set()","comment":"c"}]}],
             "strengths":[],"focusAreas":[],"timeline":[],"optimalSolution":{"name":"n","idea":"i","timeComplexity":"t",
             "spaceComplexity":"s","explanation":"e","code":"c","comparedToCandidate":"x"}}
            """;
        var report = JsonSerializer.Deserialize(json, CoreJson.Default.Report)!;
        var e = Assert.Single(report.Dimensions[0].Evidence);
        Assert.True(e.Quote == "seen = set()" && e.Minute == 20 && e.Cite is null);
        Assert.True(report.QuoteCheck is null && !report.LacksQuote(report.Dimensions[0]) && report.DecodingRepairs.Count == 0);
    }

    // The generator reads a reply that cites, and fills its quotes from the session
    [Fact]
    public void GeneratorCites()
    {
        var json = """
            {"overall":"leanHire","headline":"h","dimensions":[{"dimension":"coding","signal":"hire","summary":"s","evidence":[
              {"cite":"C2:2","comment":"c"},{"cite":"C2:40","comment":"c"},{"comment":"no id"}]}],
             "strengths":[],"focusAreas":[],"timeline":[],"optimalSolution":{"name":"n","idea":"i","timeComplexity":"t",
             "spaceComplexity":"s","explanation":"e","code":"c","comparedToCandidate":"x"}}
            """;
        var report = ReportGenerator.Of("{{LANGUAGE}}{{STRICTNESS}}{{DOSSIER}}").Read(
            new ChatCompletion(text: json, stopReason: ChatCompletion.StopReasonType.EndTurn, usage: new Usage(), totalTime: 1, model: "m"),
            Session);
        Assert.Equal(["    seen = set()"], report.Dimensions[0].Evidence.Select(e => e.Quote));
        Assert.True(report.QuoteCheck?.Dropped == 1, "the one with no id never got past reading");
        Assert.Single(report.DecodingRepairs);
    }

    // Without ids the session reads exactly as before: what the learning summary is sent
    [Fact]
    public void UnnumberedUnchanged()
    {
        var text = ReportGenerator.RenderSession(Session);
        Assert.Contains("[0:40] Candidate: Can k be zero? I think it can.", text);
        Assert.True(text.Contains("### final code at 15:00") && !text.Contains("T1 ") && !text.Contains("### C1"));
    }
}
