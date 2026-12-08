namespace OpenGrind.Core.Tests;

/// The explain step's words and rules: answers as drafts until Submit, the tabs, the banner and Submit's words from the progress,
/// and citations as text in an answer.
public class CodebaseExplainTests
{
    internal static CodebasePhase Explain => new("explain", "Explain the code", CodebasePhaseKind.Explain,
        "Answer the three questions about zone.py and registry.py.", minutes: new() { ["code-reading"] = 10 });
    internal static CodebasePhase Fix => new("fix", "Fix the answers", CodebasePhaseKind.Fix, "Customers have reported two wrong answers.");
    internal static CodebasePhase Speed => new("speed-up", "Speed it up", CodebasePhaseKind.SpeedUp, "Make it fast.");
    internal static List<string> Files => ["zones/service.py", "zones/registry.py", "zones/zone.py"];

    internal static CodebaseQuestion Question(List<CodebasePhase> phases, int questions = 3) => new(
        id: "q", title: "Q", summary: "", difficulty: Difficulty.Easy, track: "projects", topic: "reading", statement: "Brief.",
        formats: [CodebaseFormat.CodeReading, CodebaseFormat.OnYourOwn], phases: phases,
        start: new() { [CodeLanguage.Python] = new BuildProject(CodeLanguage.Python, Files.ToDictionary(f => f, _ => ""), "zones/service.py") },
        explain: Enumerable.Range(1, questions).Select(n => new CodebaseExplainQuestion($"e{n}", phases[0].Id, $"Question {n}?")).ToList(),
        methodPhases: [], dossier: Fixtures.Dossier, testsMissing: false);

    [Fact]
    public void CitationsAreTheProjectsFilesWithALineOrARange()
    {
        var text = "find keeps every zone (registry.py 29–32), see zone.py 21. Also zones/zone.py 40-43, nothing.py 3, myzone.py 4, "
            + "registry.py 29–32 again, zone.py 0.";
        Assert.Equal(
            [new CodebaseLines("zones/registry.py", 29, 32), new CodebaseLines("zones/zone.py", 21, 21), new CodebaseLines("zones/zone.py", 40, 43)],
            CodebaseExplain.Citations(text, Files));
        // A name two files share is the first of them by path.
        Assert.Equal([new CodebaseLines("a/zone.py", 7, 7)], CodebaseExplain.Citations("zone.py 7", ["b/zone.py", "a/zone.py"]));
    }

    [Fact]
    public void ACitationIsAddedAtTheAnswersEnd()
    {
        var lines = new CodebaseLines("zones/zone.py", 43, 40);
        Assert.Equal("zone.py 40–43", lines.Reference);
        Assert.Equal("zone.py 21", new CodebaseLines("zones/zone.py", 21, 21).Reference);
        Assert.Equal("zone.py 40–43", CodebaseExplain.Cite(lines, ""));
        Assert.Equal("It counts zone.py 40–43", CodebaseExplain.Cite(lines, "It counts"));
        Assert.Equal("It counts\nzone.py 40–43", CodebaseExplain.Cite(lines, "It counts\n"));
        // What is added is what the chips read back.
        Assert.Equal([lines], CodebaseExplain.Citations(CodebaseExplain.Cite(lines, "It counts"), Files));
    }

    [Fact]
    public void ADraftCountsOverTheSavedAnswer()
    {
        var texts = CodebaseExplain.Texts(new() { ["e1"] = "saved", ["e3"] = "kept" }, new() { ["e1"] = "  ", ["e2"] = "typed" });
        Assert.Equal(["e2", "e3"], CodebaseExplain.Answered(["e1", "e2", "e3"], texts));
    }

    [Fact]
    public void OneCardIsOpenAndNextGoesToTheNextUnanswered()
    {
        List<string> ids = ["e1", "e2", "e3"];
        Assert.Equal("e2", CodebaseExplain.OpenQuestion(null, ids, ["e1"], due: true));
        Assert.Equal("e1", CodebaseExplain.OpenQuestion(null, ids, [.. ids], due: true));
        Assert.Equal("e3", CodebaseExplain.OpenQuestion("e3", ids, [], due: false));
        Assert.Null(CodebaseExplain.OpenQuestion("gone", ids, [], due: false));
        Assert.Equal("e3", CodebaseExplain.NextUnanswered("e2", ids, ["e1"]));
        Assert.Equal("e2", CodebaseExplain.NextUnanswered("e3", ids, ["e1"]));
        Assert.Null(CodebaseExplain.NextUnanswered("e3", ids, ["e1", "e2"]));
        Assert.Equal("e2", CodebaseExplain.Next("e1", ids, [.. ids]));
        Assert.Null(CodebaseExplain.Next("e3", ids, [.. ids]));
    }

    [Fact]
    public void TheTabGoesBackToTheBriefWhenAPhaseOpens()
    {
        Assert.Equal(CodebaseTaskTab.Questions, CodebaseExplain.Tab(CodebaseTaskTab.Questions, chosenAt: 1, openNow: 1));
        Assert.Equal(CodebaseTaskTab.Brief, CodebaseExplain.Tab(CodebaseTaskTab.Questions, chosenAt: 1, openNow: 2));
        Assert.Equal("The brief", CodebaseExplain.TabTitle(CodebaseTaskTab.Brief, answered: 1, total: 3, due: true));
        Assert.Equal("Questions 1/3", CodebaseExplain.TabTitle(CodebaseTaskTab.Questions, answered: 1, total: 3, due: true));
        Assert.Equal("Your answers 3/3", CodebaseExplain.TabTitle(CodebaseTaskTab.Questions, answered: 3, total: 3, due: false));
    }

    [Fact]
    public void TheBannerAndSubmitAreWordedFromTheProgress()
    {
        var progress = new CodebaseProgress(Question([Explain, Fix, Speed]), CodebaseFormat.CodeReading);
        Assert.True(CodebaseExplain.IsDue(progress));
        var step = CodebaseExplain.Step(progress)!;
        Assert.True(step.Number == 1 && step.Count == 3 && step.Next?.Id == "fix" && step.OpensRun);
        Assert.Equal("about 10 min", step.Minutes);
        var banner = CodebaseExplain.Banner(step, questions: 3);
        Assert.Equal("Step 1 of 3: answer these to go on.", banner.Lead);
        Assert.Equal("Say what the code does now, in your own words. Submitting all three opens step 2 and Run.", banner.Body);
        Assert.Equal("Submit answers and open step 2", CodebaseExplain.SubmitTitle(step, questions: 3));
        Assert.Equal("1 of 3 answered", CodebaseExplain.ProgressLine(answered: 1, total: 3));
        Assert.Equal("Two more to go. You can still change an answer after this.", CodebaseExplain.Footnote(left: 2, due: true));
        Assert.Equal("You can still change an answer after this.", CodebaseExplain.Footnote(left: 0, due: true));
        // On your own has no pace for it here.
        Assert.Null(CodebaseExplain.Step(new CodebaseProgress(Question([Explain, Fix]), CodebaseFormat.OnYourOwn))?.Minutes);
        foreach (var id in new[] { "e1", "e2", "e3" }) progress.Answer(id, "An answer.");
        Assert.False(CodebaseExplain.IsDue(progress));
        Assert.Null(CodebaseExplain.Step(progress));
        Assert.Equal("Your answers are in. You can still change one and save it.", CodebaseExplain.Footnote(left: 0, due: false));
        Assert.Equal("7.5", CodebaseExplain.Minutes(7.5));
    }

    [Fact]
    public void RunIsNamedOnlyWhenTheNextStepHasTestsAndTheLastStepEndsItself()
    {
        var second = new CodebasePhase("explain-2", "Explain more", CodebasePhaseKind.Explain, "More.");
        var step = CodebaseExplain.Step(new CodebaseProgress(Question([Explain, second], questions: 2), CodebaseFormat.CodeReading))!;
        Assert.False(step.OpensRun);
        Assert.Equal("Say what the code does now, in your own words. Submitting both opens step 2.", CodebaseExplain.Banner(step, questions: 2).Body);
        var last = CodebaseExplain.Step(new CodebaseProgress(Question([Explain], questions: 1), CodebaseFormat.CodeReading))!;
        Assert.Equal(("Step 1 of 1: answer this to go on.", "Say what the code does now, in your own words. Submitting your answer ends this step."),
            CodebaseExplain.Banner(last, questions: 1));
        Assert.Equal("Submit answer", CodebaseExplain.SubmitTitle(last, questions: 1));
        Assert.Equal(("Next: 1 question", "Answer it to finish this step. The brief stays one click away."), CodebaseExplain.NextCard(last, questions: 1, files: []));
    }

    [Fact]
    public void TheBriefsCardNamesTheFilesTheBriefNames()
    {
        var named = CodebaseExplain.FilesNamed("Answer the questions about zone.py and registry.py. Not myzone.py.", Files);
        Assert.Equal(["zone.py", "registry.py"], named);
        var step = CodebaseExplain.Step(new CodebaseProgress(Question([Explain, Fix]), CodebaseFormat.CodeReading))!;
        Assert.Equal(("Next: 3 questions about zone.py and registry.py", "Answer them to open step 2 and Run. The brief stays one click away."),
            CodebaseExplain.NextCard(step, questions: 3, files: named));
        Assert.Equal("a, b and c", CodebaseExplain.Listed(["a", "b", "c"]));
    }

    [Fact]
    public void SelectedLinesAreSaidAndPointedAt()
    {
        var lines = new CodebaseLines("zones/zone.py", 40, 43);
        Assert.Equal("Lines 40–43 of zone.py selected", CodebaseExplain.SelectionLine(lines));
        Assert.Equal("Line 21 of zone.py selected", CodebaseExplain.SelectionLine(new CodebaseLines("zones/zone.py", 21, 21)));
        Assert.Equal("About zones/zone.py lines 40–43: Which comparisons count?", CodebaseExplain.Prompt("Which comparisons count?", lines));
        Assert.Equal("Hi", CodebaseExplain.Prompt("Hi", null));
    }
}
