using System.Text.Json;

namespace OpenGrind.Core.Tests;

/// Help on a system design question: the design lesson's prompts take help's slots, and the engine joins a
/// page that makes no attempt: no code, no runs, only a drawing or none.
public class HelpDesignTests
{
    internal static HelpSeed Seed(bool? drawn, double? solutionShownAt = null) =>
        new(code: "", solutionShownAt: solutionShownAt, openSeconds: 600, drawn: drawn);

    internal static InterviewConfig Config(ProblemDossier dossier, bool? drawn, SessionPurpose purpose = SessionPurpose.Help)
    {
        var config = new InterviewConfig(dossier, mode: IOMode.Text, purpose: purpose);
        if (purpose == SessionPurpose.Help) config.Help = Seed(drawn);
        return config;
    }

    public static TheoryData<string> Dossiers => new(["hld", "ml"]);

    [Theory]
    [MemberData(nameof(Dossiers))]
    public void ADesignHelpPromptSaysItJoinedTheDrawing(string which)
    {
        var dossier = which == "hld" ? Fixtures.DesignDossier : Fixtures.MlDossier;
        var teacher = new TalkerPrompt(Config(dossier, drawn: true)).SystemPrompt;
        Assert.True(teacher.Contains("# Joining their attempt", StringComparison.Ordinal) && teacher.Contains("Open for 10:00 before help was asked for.", StringComparison.Ordinal));
        Assert.Contains("They had drawn on the board already: it is in front of you.", teacher, StringComparison.Ordinal);
        Assert.True(teacher.Contains("No drawing yet: start from the requirements", StringComparison.Ordinal) && teacher.Contains("A drawing: work from it", StringComparison.Ordinal));
        Assert.True(teacher.Contains("- Intro: none.", StringComparison.Ordinal) && teacher.Contains("The whole design is not yours to give", StringComparison.Ordinal));
        Assert.Contains("it is on the question's page", teacher, StringComparison.Ordinal);
        // Nothing a coding attempt has: no runs, no editor, no solution button, no run of their own to put up.
        foreach (var coding in new[] { "Their runs, oldest first", "An empty editor", "their own run", "solution button", "write it themselves" })
        {
            Assert.False(teacher.Contains(coding, StringComparison.Ordinal), coding);
        }
        Assert.True(!teacher.Contains("their summary is on its way", StringComparison.Ordinal)
            && !teacher.Contains("Their written summary comes after the session", StringComparison.Ordinal));
        Assert.Empty(PromptLibrary.Placeholders(teacher));
        var mentor = new ThinkerSession(Config(dossier, drawn: true)).SystemPrompt;
        Assert.True(mentor.Contains("This session joined their own practice partway", StringComparison.Ordinal)
            && mentor.Contains("a later help session on this question", StringComparison.Ordinal));
        Assert.True(mentor.Contains("then say the solution is on the question's page", StringComparison.Ordinal) && !mentor.Contains("solution button", StringComparison.Ordinal));
        Assert.Empty(PromptLibrary.Placeholders(mentor));
    }

    [Fact]
    public void TheNoteSaysWhetherThereWasADrawing()
    {
        var dossier = Fixtures.DesignDossier;
        Assert.Contains("They had not drawn anything yet.", new TalkerPrompt(Config(dossier, drawn: false)).SystemPrompt, StringComparison.Ordinal);
        var unknown = new TalkerPrompt(Config(dossier, drawn: null)).SystemPrompt;
        Assert.True(!unknown.Contains("They had not drawn", StringComparison.Ordinal) && !unknown.Contains("They had drawn", StringComparison.Ordinal));
    }

    /// A lesson keeps its own words, and a coding help keeps its runs and its editor.
    [Fact]
    public void ALessonAndACodingHelpAreAsTheyWere()
    {
        var lesson = new TalkerPrompt(Config(Fixtures.DesignDossier, drawn: null, purpose: SessionPurpose.Learn)).SystemPrompt;
        Assert.True(!lesson.Contains("Joining their attempt", StringComparison.Ordinal)
            && lesson.Contains("say back, in their own words, what it must do", StringComparison.Ordinal));
        Assert.True(lesson.Contains("explain it fully and kindly, a part at a time", StringComparison.Ordinal)
            && lesson.Contains("the question that shaped the design most", StringComparison.Ordinal));
        Assert.Contains("their summary is on its way", lesson, StringComparison.Ordinal);
        Assert.Contains("(encourage one more try first, then the explanation in a few plain sentences)",
            new ThinkerSession(Config(Fixtures.DesignDossier, drawn: null, purpose: SessionPurpose.Learn)).SystemPrompt, StringComparison.Ordinal);

        var coding = new InterviewConfig(Fixtures.Dossier, mode: IOMode.Text, purpose: SessionPurpose.Help) { Help = HelpTests.Seed(runs: [HelpTests.FailingRun]) };
        var text = new TalkerPrompt(coding).SystemPrompt;
        Assert.True(text.Contains("Their runs, oldest first", StringComparison.Ordinal) && text.Contains("An empty editor: ask where they would start.", StringComparison.Ordinal));
        Assert.True(text.Contains("that run can go up as yours", StringComparison.Ordinal) && text.Contains("the solution button has it", StringComparison.Ordinal));
        Assert.DoesNotContain("No drawing yet", text, StringComparison.Ordinal);
    }

    [Fact]
    public void TheJoinStageFollowsTheDrawing()
    {
        Assert.Equal(Phase.Clarify, Seed(drawn: false).JoinStage(""));  // no drawing: from the requirements
        Assert.Equal(Phase.Coding, Seed(drawn: true).JoinStage(""));  // a drawing: the high-level design
        // The page has no code to say otherwise.
        Assert.Equal(Phase.Clarify, new HelpSeed(code: "x", drawn: false).JoinStage(""));
    }

    [Fact]
    public async Task TheEngineJoinsAtThatStageAndKnowsWhereTheSolutionIs()
    {
        foreach (var (drawn, stage) in new[] { (false, Phase.Clarify), (true, Phase.Coding) })
        {
            var h = new Harness(mode: IOMode.Text, talkerFallback: _ => ScriptedChatModel.Reply.Text("[WAIT]"), purpose: SessionPurpose.Help, dossier: Fixtures.DesignDossier,
                                help: Seed(drawn: drawn));
            await h.Engine.Start();
            await Fakes.Eventually("the first request", () => h.TalkerRequests.Count > 0);
            Assert.Equal(stage, await h.Phase());
            var state = h.TalkerRequests[0].Messages.LastOrDefault(m => m.Role == ChatMessage.RoleType.System)?.Text ?? "";
            Assert.Contains("Solution: not opened. Don't give it or name its technique; it is on the question's page.", state, StringComparison.Ordinal);
            Assert.DoesNotContain("solution button", state, StringComparison.Ordinal);
            Assert.Contains(new Directive.HelpJoin().TextFor(SessionFormat.SystemDesign), state, StringComparison.Ordinal);
        }
        // A solution the page had open is shown from the start: the hold on the technique is off.
        var seen = new Harness(mode: IOMode.Text, talkerFallback: _ => ScriptedChatModel.Reply.Text("[WAIT]"), purpose: SessionPurpose.Help, dossier: Fixtures.DesignDossier,
                               help: Seed(drawn: true, solutionShownAt: 120));
        await seen.Engine.Start();
        Assert.True(await seen.Engine.HelpSolutionShown);
    }

    /// The page's picture reaches the engine through the room's queue after Start, which has made the first request by then: so
    /// the seed, and the picture given before start, are what the first turn knows the drawing from.
    [Fact]
    public async Task TheFirstTurnKnowsWhatIsDrawn()
    {
        var picture = new BoardSnapshot(png: [9, 9, 9], width: 40, height: 30, elementCount: 3);
        // A seed that says there is a drawing, with no picture: the live state still says so, and not "nothing".
        var seedOnly = new Harness(mode: IOMode.Text, talkerFallback: _ => ScriptedChatModel.Reply.Text("[WAIT]"), purpose: SessionPurpose.Help, dossier: Fixtures.DesignDossier,
                                   help: Seed(drawn: true));
        await seedOnly.Engine.Start();
        await Fakes.Eventually("the first request", () => seedOnly.TalkerRequests.Count > 0);
        var bare = seedOnly.TalkerRequests[0].Messages.LastOrDefault(m => m.Role == ChatMessage.RoleType.System)?.Text ?? "";
        Assert.True(bare.Contains("they have drawn on the whiteboard", StringComparison.Ordinal) && !bare.Contains("nothing is on the whiteboard", StringComparison.Ordinal));
        Assert.True(!bare.Contains("drawing right now", StringComparison.Ordinal), "a drawing from before the join is not one in progress");

        // With the picture given before start, the first request carries it too.
        var seen = new Harness(mode: IOMode.Text, talkerFallback: _ => ScriptedChatModel.Reply.Text("[WAIT]"), talkerSeesImages: true, purpose: SessionPurpose.Help,
                               dossier: Fixtures.DesignDossier, help: Seed(drawn: true));
        await seen.Engine.SetJoinBoard(picture);
        await seen.Engine.Start();
        await Fakes.Eventually("the first request", () => seen.TalkerRequests.Count > 0);
        var first = seen.TalkerRequests[0];
        Assert.Contains(first.Messages.SelectMany(m => m.Content), c => c.Equals(new ContentBlock.Image(picture.Png, "image/png")));
        Assert.True(first.Messages.LastOrDefault(m => m.Role == ChatMessage.RoleType.System)?.Text.Contains("they have drawn on the whiteboard", StringComparison.Ordinal) == true);
        // The room's queue gives the same picture again: nothing changes.
        await seen.Engine.BoardChanged(picture);
        Assert.Equal(picture, await seen.Read(e => e.Board));

        // Nothing drawn: still nothing on the whiteboard.
        var blank = new Harness(mode: IOMode.Text, talkerFallback: _ => ScriptedChatModel.Reply.Text("[WAIT]"), purpose: SessionPurpose.Help, dossier: Fixtures.DesignDossier,
                                help: Seed(drawn: false));
        await blank.Engine.Start();
        await Fakes.Eventually("the first request", () => blank.TalkerRequests.Count > 0);
        Assert.True(blank.TalkerRequests[0].Messages.LastOrDefault(m => m.Role == ChatMessage.RoleType.System)?.Text.Contains("nothing is on the whiteboard yet", StringComparison.Ordinal) == true);
    }

    [Fact]
    public void TheSeedKeepsItsDrawingAndAnOlderOneHasNone()
    {
        var seed = Seed(drawn: true);
        Assert.Equivalent(seed, JsonSerializer.Deserialize(JsonSerializer.Serialize(seed, CoreJson.Default.HelpSeed), CoreJson.Default.HelpSeed), strict: true);
        Assert.Null(JsonSerializer.Deserialize("""{"code": ""}""", CoreJson.Default.HelpSeed)!.Drawn);
    }
}
