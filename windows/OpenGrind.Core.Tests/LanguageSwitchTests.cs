using System.Text.Json;
using static OpenGrind.Core.Tests.EngineGuardTests;
using static OpenGrind.Core.Tests.EngineTestHelpers;

namespace OpenGrind.Core.Tests;

internal static partial class Fixtures
{
    /// The fixture's signature in Java, as the runner's starter writes it.
    public const string JavaStarter = """
        class Solution {
            public boolean hasPairWithGap(int[] nums, int k) {

            }
        }
        """;

    public const string JavaSolution = """
        class Solution {
            public boolean hasPairWithGap(int[] nums, int k) {
                java.util.Set<Integer> seen = new java.util.HashSet<>();
                for (int x : nums) {
                    if (seen.contains(x - k) || seen.contains(x + k)) return true;
                    seen.add(x);
                }
                return false;
            }
        }
        """;
}

public class EngineLanguageSwitchTests
{
    private static List<(CodeLanguage From, CodeLanguage To)> LanguageEvents(Harness h) =>
        h.Sink.Events.Select(e => e.Kind is SessionEvent.KindType.LanguageChanged c ? (c.From, c.To) : ((CodeLanguage, CodeLanguage)?)null)
            .OfType<(CodeLanguage, CodeLanguage)>().ToList();

    [Fact]
    public async Task ASwitchIsLoggedAndTheModelsGetOneEventLine()
    {
        var h = new Harness(mode: IOMode.Text, settings: QuietSettings());
        await h.StartThroughIntro();
        await h.ReachCoding();
        await h.Engine.CodeChanged(Fixtures.Solution);
        await h.Engine.LanguageChanged(CodeLanguage.Java, code: Fixtures.JavaStarter, starterCode: Fixtures.JavaStarter);

        Assert.True(LanguageEvents(h).Select(e => e.From).SequenceEqual([CodeLanguage.Python])
            && LanguageEvents(h).Select(e => e.To).SequenceEqual([CodeLanguage.Java]));
        var events = (await h.Snapshot()).Transcript.Where(e => e.Speaker == Speaker.Event).Select(e => e.Text).ToList();
        Assert.Equal("[the candidate switched the editor to Java]", events.LastOrDefault());

        await h.Typed("I'll write it in Java instead.", "Sure, go ahead.");
        var request = h.TalkerRequests.Last();
        var blocks = request.Messages.SelectMany(m => m.Content).OfType<ContentBlock.Text>().Select(t => t.Value).ToList();
        Assert.True(blocks.Count(b => b == "[the candidate switched the editor to Java]") == 1, "one line, once");
        var state = StateText(request);
        Assert.Contains("Language: Java now. They switched the editor from Python 3", state);
        Assert.Contains("Code (Java,", state);
        Assert.DoesNotContain("Code (Python 3,", state);
        Assert.True(request.System.FirstOrDefault()?.Text.Contains("They write Python 3", StringComparison.Ordinal) == true,
            "the cached system prompt stays byte-identical");
    }

    [Fact]
    public async Task RunsAndTheReportUseTheNewLanguage()
    {
        var h = new Harness(mode: IOMode.Text, settings: QuietSettings());
        await h.StartThroughIntro();
        await h.ReachCoding();
        await h.Engine.CodeChanged(Fixtures.Solution);
        await h.Engine.RunTests();
        await h.Engine.LanguageChanged(CodeLanguage.Java, code: Fixtures.JavaStarter, starterCode: Fixtures.JavaStarter);
        await h.Advance(30);
        await h.Engine.CodeChanged(Fixtures.JavaSolution);
        await h.Engine.RunTests();
        Assert.Equal([CodeLanguage.Python, CodeLanguage.Java], h.Runner.RunLanguages);
        Assert.Equal(Fixtures.JavaSolution, h.Runner.RunCodes.LastOrDefault());

        var input = await h.Engine.ReportInput();
        Assert.True(input.Config.Language == CodeLanguage.Python, "the config keeps the starting language");
        Assert.Equal(CodeLanguage.Java, input.FinalLanguage);
        Assert.Equal([CodeLanguage.Java], input.LanguageSwitches?.Select(s => s.To));
        var last = input.CodeTimeline.LastOrDefault();
        Assert.NotNull(last);
        Assert.True(last.Code == Fixtures.JavaSolution && last.Language == CodeLanguage.Java);
        Assert.Contains(input.CodeTimeline, s => s.Code == Fixtures.Solution && s.Language is null);
        Assert.Equal([new CodeDraft(CodeLanguage.Python, Fixtures.Solution)], input.OtherDrafts);
    }

    [Fact]
    public async Task CodeWrittenCountsInTheCurrentLanguageOnly()
    {
        var h = new Harness(mode: IOMode.Text, settings: QuietSettings(), starterCode: Fixtures.PythonStarter);
        await h.StartThroughIntro();
        await h.ReachCoding();
        await h.Engine.CodeChanged(Fixtures.Solution);
        Assert.Equal(6, await h.Read(e => e.CodeLinesWritten));
        Assert.Equal(6, await h.Read(e => e.PhaseFacts().CodeLinesWritten));

        await h.Engine.LanguageChanged(CodeLanguage.Java, code: Fixtures.JavaStarter, starterCode: Fixtures.JavaStarter);
        Assert.True(await h.Read(e => e.CodeLinesWritten) == 0, "Java's starter is scaffolding");
        var facts = await h.Read(e => e.PhaseFacts());
        var guards = await h.Read(e => e.PhaseGuards);
        Assert.False(guards.TestingAllowed(facts), "no code in the editor's language yet");
        Assert.True(await h.Read(e => e.StarterCode) == Fixtures.JavaStarter, "the leak check reads the new starter");

        await h.Engine.CodeChanged(Fixtures.JavaSolution);
        Assert.True(await h.Read(e => e.CodeLinesWritten) >= 5);
        Assert.True(guards.TestingAllowed(await h.Read(e => e.PhaseFacts())));

        // Back to Python: its draft, and its count, return with it.
        await h.Engine.LanguageChanged(CodeLanguage.Python, code: Fixtures.Solution, starterCode: Fixtures.PythonStarter);
        Assert.Equal(6, await h.Read(e => e.CodeLinesWritten));
    }

    [Fact]
    public async Task TheLeavingCodeIsKeptEvenIfTheChangeFeedWasBehind()
    {
        var h = new Harness(mode: IOMode.Text, settings: QuietSettings());
        await h.StartThroughIntro();
        await h.Engine.CodeChanged("def has_pair_with_gap(nums, k):\n    pass\n");
        await h.Engine.LanguageChanged(CodeLanguage.Java, code: Fixtures.JavaStarter, starterCode: Fixtures.JavaStarter, leaving: Fixtures.Solution);
        var input = await h.Engine.ReportInput();
        Assert.Equal([new CodeDraft(CodeLanguage.Python, Fixtures.Solution)], input.OtherDrafts);
    }

    [Fact]
    public async Task SwitchingToTheSameLanguageOrAfterTheEndDoesNothing()
    {
        var h = new Harness(mode: IOMode.Text, settings: QuietSettings());
        await h.StartThroughIntro();
        await h.Engine.LanguageChanged(CodeLanguage.Python, code: "x = 1", starterCode: "");
        Assert.Empty(LanguageEvents(h));
        Assert.Empty(await h.Read(e => e.Code));
        await h.Engine.End();
        await h.Engine.LanguageChanged(CodeLanguage.Java, code: Fixtures.JavaStarter, starterCode: Fixtures.JavaStarter);
        Assert.Empty(LanguageEvents(h));
        Assert.Null((await h.Engine.ReportInput()).LanguageSwitches);
    }

    [Fact]
    public async Task TheThinkerHearsTheSwitchAndSeesTheNewLanguage()
    {
        var h = new Harness(mode: IOMode.Text, thinkerEnabled: true);
        await h.StartThroughIntro();
        await h.ReachCoding();
        await h.Engine.CodeChanged(Fixtures.Solution);
        var before = h.Thinker.RequestCount;
        await h.Engine.LanguageChanged(CodeLanguage.Java, code: Fixtures.JavaSolution, starterCode: Fixtures.JavaStarter);
        await h.Advance(20);
        await Fakes.Eventually("the thinker runs after the switch", () => h.Thinker.RequestCount > before);
        var text = string.Join("\n", h.Thinker.Requests.Last().Messages.SelectMany(m => m.Content).OfType<ContentBlock.Text>().Select(t => t.Value));
        Assert.Contains("[the candidate switched the editor to Java]", text);
        Assert.Contains("Language: Java now. The candidate switched the editor from Python 3", text);
        Assert.Contains("Current code (Java", text);
    }
}

public class LanguageSwitchStateTests
{
    [Fact]
    public void TheTalkerStateNamesTheLanguageOnlyAfterASwitch()
    {
        var state = new TalkerTurnState(600, 2700, Phase.Coding, 60, 900, CodeLanguage.Java, code: Fixtures.JavaStarter);
        Assert.DoesNotContain("Language:", state.Render());
        state.StartedIn = CodeLanguage.Python;
        Assert.Contains("Language: Java now. They switched the editor from Python 3", state.Render());
        state.StartedIn = CodeLanguage.Java;
        Assert.DoesNotContain("Language:", state.Render());
    }

    [Fact]
    public void AReportInputFromBeforeSwitchesReadsAsTheStartingLanguage()
    {
        var input = new ReportInput(
            config: new InterviewConfig(Fixtures.Dossier, language: CodeLanguage.Cpp), transcript: [],
            codeTimeline: [new CodeSnapshot(at: 10, code: "int x;")], testRuns: [], evidence: [], finalNotebook: null,
            phaseTimeline: [], hintLevelGiven: 0, endReason: null, elapsed: 60);
        var json = JsonSerializer.SerializeToUtf8Bytes(input, CoreJson.Default.ReportInput);
        var text = System.Text.Encoding.UTF8.GetString(json);
        // Read the snapshot's keys rather than searching the text: the config's own "language" sometimes ended the config object and
        // matched.
        using var document = JsonDocument.Parse(json);
        var snapshot = document.RootElement.GetProperty("codeTimeline")[0];
        Assert.True(!text.Contains("languageSwitches") && !snapshot.TryGetProperty("language", out _),
            "nothing new is written when nothing changed");
        var read = JsonSerializer.Deserialize(json, CoreJson.Default.ReportInput)!;
        Assert.True(read.FinalLanguage == CodeLanguage.Cpp && read.LanguageSwitches is null && read.OtherDrafts.Count == 0);
    }
}

public class ReportLanguageTests
{
    static readonly ReportInput Input = new(
        config: new InterviewConfig(Fixtures.Dossier, language: CodeLanguage.Python),
        transcript: [new TranscriptEntry(Speaker.Event, "[the candidate switched the editor to Java]", start: 750)],
        codeTimeline:
        [
            new CodeSnapshot(at: 300, code: "def has_pair_with_gap(nums, k):\n    seen = set()"),
            new CodeSnapshot(at: 700, code: Fixtures.Solution),
            new CodeSnapshot(at: 750, code: Fixtures.JavaStarter, language: CodeLanguage.Java),
            new CodeSnapshot(at: 900, code: "class Solution {}", language: CodeLanguage.Java),
            new CodeSnapshot(at: 1000, code: "class Solution { int a; }", language: CodeLanguage.Java),
            new CodeSnapshot(at: 1100, code: "class Solution { int b; }", language: CodeLanguage.Java),
            new CodeSnapshot(at: 1200, code: "class Solution { int c; }", language: CodeLanguage.Java),
            new CodeSnapshot(at: 1500, code: Fixtures.JavaSolution, language: CodeLanguage.Java),
        ],
        testRuns: [], evidence: [], finalNotebook: null, phaseTimeline: [], hintLevelGiven: 0, endReason: EndReason.TimeUp,
        elapsed: 2700, languageSwitches: [new LanguageSwitch(at: 750, from: CodeLanguage.Python, to: CodeLanguage.Java)]);

    [Fact]
    public void TheReportIsWrittenForTheFinalLanguageAndSeesEachDraft()
    {
        var request = new ReportGenerator().Request(Input);
        var system = request.System.First().Text;
        Assert.Contains("after a Java coding interview", system);
        Assert.Contains("complete Java code", system);
        var user = request.Messages[0].Text;
        Assert.Contains("in Java (started in Python 3, switched the editor to Java at 12:30;", user);
        Assert.Contains("nothing was translated", user);
        Assert.True(user.Contains(": code at 11:40, Python 3"), "the Python draft left behind is shown");
        Assert.Contains(": final code at 25:00, Java", user);
        Assert.Contains("[12:30] [the candidate switched the editor to Java]", user);
    }

    [Fact]
    public void SnapshotSelectionKeepsTheLastOfEachLanguage()
    {
        var picked = ReportGenerator.SelectSnapshots(Input.CodeTimeline, limit: 3, keepLastOfEachLanguage: true);
        Assert.True(picked.Any(s => s.At == 700), "the Python code as it was left");
        Assert.Equal(1500, picked.Last().At);
        var plain = ReportGenerator.SelectSnapshots(Input.CodeTimeline, limit: 3);
        Assert.Equal(3, plain.Count);
    }

    [Fact]
    public void OtherDraftsAreTheLastCodeOfEachLanguageButTheFinal()
    {
        Assert.Equivalent(new List<CodeDraft> { new(CodeLanguage.Python, Fixtures.Solution) }, Input.OtherDrafts, strict: true);
        Assert.Equal(
            [CodeLanguage.Python, CodeLanguage.Java, CodeLanguage.Python],
            new List<LanguageSwitch>
            {
                new(at: 1, from: CodeLanguage.Python, to: CodeLanguage.Java), new(at: 2, from: CodeLanguage.Java, to: CodeLanguage.Python),
            }.Path(startingWith: CodeLanguage.Python));
    }
}
