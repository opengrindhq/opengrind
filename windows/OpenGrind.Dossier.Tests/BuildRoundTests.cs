using System.Text;
using OpenGrind.Core;

namespace OpenGrind.Dossier.Tests;

/// A Build question with a dossier opens Interview and Learn.
public class BuildRoundTests
{
    internal const string DossierJSONText = """
        "dossier": {"schema": 1,
          "clarifications": [{"question": "Do we take payment?", "answer": "No.", "volunteer": false}],
          "entities": [{"class": "Shelf", "responsibility": "Holds the books and hands them out."}],
          "approaches": [{"id": "one", "name": "One class", "idea": "i", "keyInsight": "k"}, {"id": "split", "name": "Split", "idea": "i", "keyInsight": "k", "strong": true}],
          "wrongApproaches": [{"id": "w", "idea": "i", "whyWrong": "y", "counterexample": "c", "probe": "p"}],
          "hints": [{"level": 1, "text": "h", "when": "w"}],
          "deepDives": [{"question": "dq", "goodAnswer": "da", "stage": "fill"}],
          "followUps": [{"question": "fq", "goodAnswer": "fa", "twist": "tw"}],
          "rubric": [{"dimension": "modelling", "strong": "s", "weak": "w"}, {"dimension": "codeQuality", "strong": "s", "weak": "w"}],
          "neverReveal": ["shelving"], "interviewerNotes": "notes about the round",
          "teaching": {"intuition": "i", "prerequisites": [], "analogies": [], "visualScripts": [], "practiceVariants": []},
          "referenceDesign": {"classic": "the classic chapter", "implementation": "the implementation chapter"}},
        "tests":
        """;

    internal static string Page => BuildCatalogQuestionTests.Page.Replace("\"tests\":", DossierJSONText, StringComparison.Ordinal);

    private static ProblemDossier Practice(string page) => CatalogQuestion.Decode(Encoding.UTF8.GetBytes(page)).Dossier();

    [Fact]
    public void APageWithADossierBecomesARound()
    {
        var practice = Practice(Page);
        Assert.Equal(SessionFormat.Coding, practice.Format);  // Practice stays as it was
        Assert.Equal(["Shelf"], practice.Build?.Dossier?.Entities.Select(e => e.ClassName).ToList());
        var round = Assert.IsType<ProblemDossier>(practice.ForBuildRound(BuildFormat.Implementation));
        Assert.Equal(SessionFormat.Build, round.Format);
        Assert.Equal(BuildFormat.Implementation, round.BuildRound?.Format);
        Assert.Equal("the implementation chapter", round.BuildRound?.ReferenceDesign);
        Assert.Equal(["Do we take payment?"], round.Clarifications.Select(c => c.Question).ToList());
        Assert.Equal([false, true], round.SolutionLadder.Select(s => s.Optimal).ToList());
        Assert.Equal([RubricDimension.Modelling, RubricDimension.CodeQuality], round.Rubric.Select(r => r.Dimension).ToList());
        Assert.Equal(BuildFormat.Implementation.Minutes, round.TimePlan.Total);
        Assert.Equal(BuildFormat.Implementation, practice.ForBuildRound(BuildFormat.MachineCoding)?.BuildRound?.Format);  // machine coding is a round alone
        Assert.Equal("the classic chapter", round.ForBuildRound(BuildFormat.Classic)?.BuildRound?.ReferenceDesign);
    }

    [Fact]
    public void APageWithoutADossierHasNoRound() =>
        Assert.Null(Practice(BuildCatalogQuestionTests.Page).ForBuildRound(BuildFormat.Implementation));

    [Fact]
    public void TheVoicesSeeTheStagesButNotTheChapter()
    {
        var round = Practice(Page).ForBuildRound(BuildFormat.Classic)!;
        var talker = DossierRenderer.Render(round, DossierRenderer.Audience.Talker);
        Assert.Contains("hidden until asked", talker);
        Assert.Contains("If asked \"a\": b", talker);
        Assert.Contains("Shelf: Holds the books", talker);
        Assert.Contains("(once stage fill is built)", talker);
        Assert.False(talker.Contains("the classic chapter", StringComparison.Ordinal), "a design in a voice's context gets read out");
        Assert.Contains("the classic chapter", DossierRenderer.Render(round, DossierRenderer.Audience.Thinker));
    }

    [Fact]
    public void TheSpecShowsOnlyTheStagesReached()
    {
        var round = Practice(Page).ForBuildRound(BuildFormat.Implementation)!;
        var first = BuildSpec.Markdown(round, BuildFormat.Implementation, "fill", CodeLanguage.Java);
        Assert.True(first.Contains("## Fill", StringComparison.Ordinal) && !first.Contains("Empty", StringComparison.Ordinal));
        Assert.Contains("`put()` Adds a book.", first);
        var second = BuildSpec.Markdown(round, BuildFormat.Implementation, "empty", CodeLanguage.Python);
        Assert.True(second.Contains("## Empty", StringComparison.Ordinal) && second.Contains("## Earlier: Fill", StringComparison.Ordinal) && second.Contains("> s", StringComparison.Ordinal));
        Assert.StartsWith("# Design a shelf.", BuildSpec.Markdown(round, BuildFormat.Classic, "fill", CodeLanguage.Python));
    }

    [Fact]
    public void AProjectIsOneTextAndBack()
    {
        var project = new BuildProject(CodeLanguage.Python,
            new Dictionary<string, string> { ["solution.py"] = "import books\n", ["books.py"] = "x = 1", ["a/b.py"] = "" }, "solution.py");
        var text = BuildProjectText.Text(project);
        Assert.StartsWith("=== solution.py ===\nimport books\n", text);
        Assert.Equal(
            new Dictionary<string, string> { ["solution.py"] = "import books\n", ["books.py"] = "x = 1\n", ["a/b.py"] = "" },
            BuildProjectText.Files(text, "solution.py"));
        // a bare text is the entry file
        Assert.Equal(new Dictionary<string, string> { ["solution.py"] = "class A: pass\n" }, BuildProjectText.Files("class A: pass\n", "solution.py"));
        var numbered = BuildProjectText.Numbered(text, maxLines: 50, maxChars: 5000);
        Assert.Contains("=== books.py ===\n  1| x = 1", numbered);  // each file numbered from 1
    }

    [Fact]
    public void ABuildRoundsVoiceMaySayItIsAnAIAndDropsItsNameLabel()
    {
        var settings = new OutputFilter.Settings();
        var context = new OutputFilter.Context(Phase.Coding, hintLevelReached: 0, candidateText: "", recentLines: []);
        // the older prompts never say it
        Assert.Equal(new OutputFilter.Verdict.Drop(OutputFilter.DropReason.AiIdentity),
            new OutputFilter([], [], settings).Clean("Yes, I'm an AI interviewer.", context));
        settings.HonestAboutAI = true;
        settings.OwnName = "Sam";
        var filter = new OutputFilter([], [], settings);
        Assert.Equal(new OutputFilter.Verdict.Keep("Yes, I'm an AI interviewer."), filter.Clean("Yes, I'm an AI interviewer.", context));
        Assert.Equal(new OutputFilter.Verdict.Keep("Hmm. Which class owns that?"), filter.Clean("Sam: Hmm. Which class owns that?", context));
        settings.HoldsDesignVerdict = true;
        var interviewer = new OutputFilter([], [], settings);
        foreach (var graded in new[] { "Yes, that's the direction.", "That's the shape I'd want.", "Your opt-in choice is sound.", "Right, that's the idea." })
            Assert.True(interviewer.Clean(graded, context) == new OutputFilter.Verdict.Drop(OutputFilter.DropReason.Praise), graded);
        foreach (var graded in new[]
        {
            "You're heading in the right direction.", "That split looks solid.", "I think you're on the right track.",
            "Confirming the rates is the right instinct.", "That's the right split.",
        })
            Assert.True(interviewer.Clean(graded, context) == new OutputFilter.Verdict.Drop(OutputFilter.DropReason.Praise), graded);
        // Neutral lines that only share a word with a verdict are kept: the filter mustn't shorten an ordinary turn.
        foreach (var neutral in new[]
        {
            "Which direction does the arrow go?", "The test looks solid, run it again.", "Is that the right way to count?",
            "That's the idea of a ticket, then?", "What's the right rate for a medium spot?", "It's the direction of the call I'm asking about.",
        })
            Assert.True(interviewer.Clean(neutral, context) == new OutputFilter.Verdict.Keep(neutral), neutral);
        Assert.Equal(new OutputFilter.Verdict.Drop(OutputFilter.DropReason.Narration),
            interviewer.Clean("They asked how free_spots should count, so that's theirs to define.", context));
        Assert.Equal(new OutputFilter.Verdict.Keep("They can share one small spot."), interviewer.Clean("They can share one small spot.", context));
    }

    [Fact]
    public void ALaterStagesWordIsHeldBackUntilItOpens()
    {
        var round = Practice(Page).ForBuildRound(BuildFormat.Implementation)!;
        var filter = new OutputFilter(["shelving"], [], new OutputFilter.Settings());
        var before = new OutputFilter.Context(Phase.Coding, hintLevelReached: 0, candidateText: "", recentLines: []);
        Assert.Equal(new OutputFilter.Verdict.Drop(OutputFilter.DropReason.Leak), filter.Clean("What about shelving?", before));
        var read = BuildSpec.Markdown(round, BuildFormat.Implementation, "fill", CodeLanguage.Python) + " shelving";
        var after = new OutputFilter.Context(Phase.Coding, hintLevelReached: 0, candidateText: read, recentLines: []);
        Assert.Equal(new OutputFilter.Verdict.Keep("What about shelving?"), filter.Clean("What about shelving?", after));
    }
}
