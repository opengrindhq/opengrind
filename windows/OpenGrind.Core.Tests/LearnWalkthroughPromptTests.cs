using System.Text.Json;
using static OpenGrind.Core.Tests.EngineTestHelpers;

namespace OpenGrind.Core.Tests;

/// A system design walkthrough's prompts: the teacher's, what it knows of the question, and the summary. A Socratic lesson on the
/// same outline has its own (`StepsTests`); one with no outline is pinned unchanged by PromptSnapshotTests.
public class LearnWalkthroughPromptTests
{
    private static InterviewConfig Config(ProblemDossier? dossier = null, SessionPurpose purpose = SessionPurpose.Learn,
                                          TeachingStyle? style = TeachingStyle.Walkthrough) =>
        new(dossier ?? PromptSnapshotTests.WalkDossier(Fixtures.DesignDossier), language: CodeLanguage.Python, interviewerName: "Sam",
            candidateName: "Ada", mode: IOMode.Voice, purpose: purpose)
        {
            TeachingStyle = style,
        };

    [Fact]
    public void OnlyADesignLessonInTheWalkthroughStyleWalks()
    {
        Assert.Equal(PromptName.DesignLearnWalk, PromptName.Speaker(Config()));
        Assert.Equal(PromptName.DesignLearnWalk, PromptName.Speaker(Config(Fixtures.MlDossier)));
        Assert.Equal(PromptName.DesignLearnSteps, PromptName.Speaker(Config(style: TeachingStyle.Socratic)));   // Socratic on the outline goes by its steps
        Assert.Equal(PromptName.DesignLearnSteps, PromptName.Speaker(Config(style: null)));
        Assert.Equal(PromptName.DesignLearn, PromptName.Speaker(Config(Fixtures.DesignDossier, style: TeachingStyle.Socratic)));   // no lesson, no steps
        Assert.Equal(PromptName.DesignLearn, PromptName.Speaker(Config(purpose: SessionPurpose.Help)));   // help stays Socratic
        Assert.Equal(PromptName.LearnWalk, PromptName.Speaker(Config(Fixtures.Dossier)));   // a DSA walkthrough has its own prompt
        Assert.Equal(PromptName.Learn, PromptName.Speaker(Config(Fixtures.SqlDossier)));   // no ladder, no outline: Socratic
        Assert.Equal(PromptName.BuildLearn, PromptName.Speaker(Config(Fixtures.BuildDossier(BuildFormat.Implementation))));   // no lesson: Socratic
        Assert.Equal(PromptName.BuildLearnWalk, PromptName.Speaker(Config(Fixtures.BuildWalkDossier)));
        Assert.Equal(PromptName.BuildLearnThinker, PromptName.Watcher(Config(Fixtures.BuildWalkDossier)));   // Your turn's watcher
        Assert.Equal(PromptName.DesignLearnThinker, PromptName.Watcher(Config()));
    }

    [Fact]
    public void TheTeacherExplainsTheLessonStepByStep()
    {
        var p = new TalkerPrompt(Config()).SystemPrompt;
        Assert.StartsWith("You are Sam, a teacher taking one person through one system design question", p, StringComparison.Ordinal);
        Assert.Contains("The learner's name is Ada.", p, StringComparison.Ordinal);
        Assert.True(p.Contains("[STEP n]", StringComparison.Ordinal) && p.Contains("[WAIT]", StringComparison.Ordinal) && p.Contains("[END]", StringComparison.Ordinal));
        Assert.True(!p.Contains("[TO_DESIGN]", StringComparison.Ordinal) && !p.Contains("[NEED_THINKER]", StringComparison.Ordinal)
            && !p.Contains("hint ladder", StringComparison.Ordinal));
        Assert.Empty(PromptLibrary.Placeholders(p));
        // The lesson, numbered for its step tags, with the question as its first step and the recap as its last.
        Assert.Contains("1. Question: The question: who uses the system", p, StringComparison.Ordinal);
        Assert.Contains("2. Question: What must the system keep?\n   Goal: Names what is stored and why.\n   Figures: parts, parts:store", p, StringComparison.Ordinal);
        Assert.Contains("3. Question: What breaks at peak?", p, StringComparison.Ordinal);
        Assert.Contains("4. Question: Recap:", p, StringComparison.Ordinal);
        // The written solution, which a Socratic teacher never sees.
        Assert.Contains("REFERENCE-DESIGN-TEXT", p, StringComparison.Ordinal);
        var unoutlined = PromptSnapshotTests.WalkDossier(Fixtures.DesignDossier);
        unoutlined.Teaching!.Lesson = [];
        Assert.DoesNotContain("REFERENCE-DESIGN-TEXT", new TalkerPrompt(Config(unoutlined, style: TeachingStyle.Socratic)).SystemPrompt, StringComparison.Ordinal);
    }

    [Fact]
    public void TheWalkersDossierHoldsNothingBack()
    {
        var d = PromptSnapshotTests.WalkDossier(Fixtures.DesignDossier);
        d.Hints = [new Hint(level: 1, text: "HINT-TEXT", when: "stuck")];
        d.NeverReveal = ["HELD-BACK"];
        var walker = DossierRenderer.Render(d, DossierRenderer.Audience.Walker);
        Assert.True(!walker.Contains("HINT-TEXT", StringComparison.Ordinal) && !walker.Contains("Words that give", StringComparison.Ordinal));
        Assert.DoesNotContain("Probe question", walker, StringComparison.Ordinal);
        Assert.Contains("explain them in this order", walker, StringComparison.Ordinal);
        var teacher = DossierRenderer.Render(d, DossierRenderer.Audience.Teacher);
        Assert.True(teacher.Contains("HINT-TEXT", StringComparison.Ordinal) && teacher.Contains("HELD-BACK", StringComparison.Ordinal)
            && !teacher.Contains("REFERENCE-DESIGN-TEXT", StringComparison.Ordinal));
        Assert.Equal(4, DossierRenderer.WalkthroughSteps(d.Teaching!).Count);   // the question, two steps, the recap
    }

    private const string WalkJSON = """
        {"headline":"You saw the whole design.","pattern":{"name":"Split the paths","explanation":"Reads and writes apart."},
         "keyInsight":"The ratio decides it.","howItWorks":"Two paths.","mistakes":[],
         "covered":["The store keeps rows.","Peak decides the cache."],
         "questions":[{"question":"Why not one box?","answer":"It falls over at peak.","minute":3.5},{"answer":"no question"}],
         "connections":[],"nextSteps":[{"kind":"practise","text":"Draw it again.","inDays":1}],"solutionCode":null}
        """;

    [Fact]
    public void TheSummaryHasWhatTheLessonCoveredAndTheQuestionsAsked()
    {
        var s = StructuredReply.Decode(CoreJson.Default.LearnSummary, WalkJSON);
        Assert.Equal(["The store keeps rows.", "Peak decides the cache."], s.Covered);
        Assert.Equal([new LearnSummary.QuestionType("Why not one box?", "It falls over at peak.", 3.5)], s.Questions);
        var saved = JsonSerializer.Serialize(s, CoreJson.Default.LearnSummary);
        Assert.Equal(saved, JsonSerializer.Serialize(JsonSerializer.Deserialize(saved, CoreJson.Default.LearnSummary)!, CoreJson.Default.LearnSummary));
        var md = s.Markdown("text");
        Assert.Contains("## What the lesson covered\n\n1. The store keeps rows.\n2. Peak decides the cache.", md, StringComparison.Ordinal);
        Assert.Contains("## Your questions\n\n- [3:30] **Why not one box?** It falls over at peak.", md, StringComparison.Ordinal);
        // A Socratic summary has neither, and nothing is repaired for their absence.
        var socratic = StructuredReply.Decode(CoreJson.Default.LearnSummary, LearnTests.SummaryJSON);
        Assert.True(socratic.Covered is null && socratic.Questions is null);
        Assert.DoesNotContain(socratic.DecodingRepairs, r => r.Path == "covered" || r.Path == "questions");
        var socraticSaved = JsonSerializer.Serialize(socratic, CoreJson.Default.LearnSummary);
        Assert.True(!socraticSaved.Contains("covered", StringComparison.Ordinal) && !socraticSaved.Contains("questions", StringComparison.Ordinal));
    }

    [Fact]
    public void TheSummaryRequestHasItsOwnPromptAndSchema()
    {
        static ReportInput Input(InterviewConfig config) =>
            new(config, transcript: [new TranscriptEntry(Speaker.Candidate, "Why not one box?", 210)], codeTimeline: [], testRuns: [],
                evidence: [], finalNotebook: null, phaseTimeline: [], hintLevelGiven: 0, endReason: EndReason.Completed, elapsed: 900);
        var walk = new LearnSummaryGenerator().Request(Input(Config()));
        Assert.StartsWith("You write the summary a learner reads after a walkthrough", walk.System[0].Text, StringComparison.Ordinal);
        Assert.Contains("REFERENCE-DESIGN-TEXT", walk.System[0].Text, StringComparison.Ordinal);
        Assert.Equal(LearnSummary.WalkSchema, walk.JsonSchema);
        var required = (LearnSummary.WalkSchema["required"]?.ArrayValue ?? []).Select(v => v.StringValue).OfType<string>().ToList();
        Assert.Equal(["covered", "questions"], required.TakeLast(2));
        var unoutlined = PromptSnapshotTests.WalkDossier(Fixtures.DesignDossier);
        unoutlined.Teaching!.Lesson = [];
        var socratic = new LearnSummaryGenerator().Request(Input(Config(unoutlined, style: TeachingStyle.Socratic)));
        Assert.Equal(LearnSummary.Schema, socratic.JsonSchema);
        Assert.StartsWith("You write the summary a learner reads after a one-to-one learning session", socratic.System[0].Text, StringComparison.Ordinal);
        Assert.True(walk.Messages.Count == socratic.Messages.Count && walk.Messages.Zip(socratic.Messages).All(pair => Same(pair.First, pair.Second)),
            "the session is rendered the same way");
    }

    [Fact]
    public void ABuildTeacherExplainsTheDesignThenTheProject()
    {
        var d = Fixtures.BuildWalkDossier;
        d.Hints = [new Hint(1, "HINT-TEXT", "stuck")];
        d.NeverReveal = ["HELD-BACK"];
        d.BuildRound!.ReferenceDesign = "BUILD-CHAPTER-TEXT";
        var p = new TalkerPrompt(Config(d)).SystemPrompt;
        Assert.StartsWith("You are Sam, a teacher taking one person through one low-level design problem", p, StringComparison.Ordinal);
        Assert.True(p.Contains("[STEP n]") && p.Contains("[YOUR_TURN]") && p.Contains("# Your turn"));
        Assert.Empty(PromptLibrary.Placeholders(p));
        // Its own outline, numbered for the step tags: the class picture, the written steps, the project, the recap. The written
        // lesson isn't numbered a second time.
        Assert.Contains("1. The big picture\n   Question: The big picture: what does the question ask of the classes, and where do we start?", p,
                        StringComparison.Ordinal);
        Assert.Contains("2. What does the shelf remember between calls?\n   Question: What does the shelf remember between calls?", p, StringComparison.Ordinal);
        Assert.Contains("4. The code\n   Question: How does the project say it, file by file?", p, StringComparison.Ordinal);
        Assert.True(p.Contains("5. Recap\n") && !p.Contains("1. Question: What does the shelf"));
        // Every stage open, the chapter, nothing held back.
        Assert.True(p.Contains("every one is on their screen from the start") && p.Contains("BUILD-CHAPTER-TEXT"));
        Assert.True(!p.Contains("HINT-TEXT") && !p.Contains("HELD-BACK") && !p.Contains("Probe question"));
        d.Teaching!.Lesson = [];
        var socratic = new TalkerPrompt(Config(d, style: TeachingStyle.Socratic)).SystemPrompt;
        Assert.True(socratic.Contains("HINT-TEXT") && !socratic.Contains("BUILD-CHAPTER-TEXT"), "Socratic with no outline");
    }

    [Fact]
    public void ABuildWalkthroughsSummaryHasItsOwnPrompt()
    {
        var input = new ReportInput(Config(Fixtures.BuildWalkDossier), transcript: [], codeTimeline: [], testRuns: [], evidence: [],
                                    finalNotebook: null, phaseTimeline: [], hintLevelGiven: 0, endReason: EndReason.Completed, elapsed: 900);
        var request = new LearnSummaryGenerator().Request(input);
        Assert.StartsWith("You write the summary a learner reads after a walkthrough of a low-level design", request.System[0].Text, StringComparison.Ordinal);
        Assert.Contains("4. The code", request.System[0].Text, StringComparison.Ordinal);
        Assert.Equal(LearnSummary.WalkSchema, request.JsonSchema);
    }
}
