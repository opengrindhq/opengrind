using static OpenGrind.Core.Tests.EngineGuardTests;

namespace OpenGrind.Core.Tests;

/// Help on a card and on a story: talk only, on prompts of their own, and only as help.
public class HelpTalkTests
{
    /// Swift's `static let`, a value a test may change: a new one each time.
    internal static ProblemDossier Card => ProblemDossier.ForTalk(
        id: "card-x", title: "Stack versus queue", difficulty: Difficulty.Easy, statement: "How do a stack and a queue differ?",
        notes: TalkNotes.Card(answer: "A stack takes the newest first; a queue the oldest.", points: ["Last in, first out", "First in, first out"]));

    internal static ProblemDossier Story => ProblemDossier.ForTalk(
        id: "story-x", title: "A hard call", difficulty: Difficulty.Medium, statement: "Tell me about a hard call you made.",
        notes: TalkNotes.Story(followUps: [new TalkNotes.FollowUp("What did you weigh?", "Real trade-offs.")],
                               rubric: [new TalkNotes.RubricRow("Ownership", "Says what they decided.", "Blames others.")]));

    internal static InterviewConfig Config(ProblemDossier dossier, HelpSeed seed, SessionPurpose purpose = SessionPurpose.Help) =>
        new InterviewConfig(dossier, mode: IOMode.Text, purpose: purpose) { Help = seed };

    private static void Has(string text, params string[] parts)
    {
        foreach (var part in parts) Assert.Contains(part, text, StringComparison.Ordinal);
    }

    private static void HasNot(string text, params string[] parts)
    {
        foreach (var part in parts) Assert.DoesNotContain(part, text, StringComparison.Ordinal);
    }

    [Fact]
    public void ACardsPromptsTeachFromWhatTheyKnowAndKeepTheAnswerHidden()
    {
        var config = Config(Card, new HelpSeed(code: "", talk: new HelpSeed.TalkAttempt(lastMark: "Partly", timesMarked: 2)));
        Assert.True(Card.Format == SessionFormat.Card && Card.IsTalk);
        var teacher = new TalkerPrompt(config).SystemPrompt;
        Has(teacher, "# Helping with a card", "then ask what they already know about it", "never read it out", "The card's answer is still hidden.",
            "marked this card 2 times, last as \"Partly\".", "A stack takes the newest first", "- Last in, first out");
        HasNot(teacher, "editor", "[BOARD", "[TO_CODING]");
        Assert.Empty(PromptLibrary.Placeholders(teacher));
        var mentor = new ThinkerSession(config).SystemPrompt;
        Has(mentor, "# A card", "a later help session on this question");
        Assert.Empty(PromptLibrary.Placeholders(mentor));
    }

    /// The story's prompts forbid writing their story or inventing any of it.
    [Fact]
    public void AStorysPromptsForbidWritingTheirStory()
    {
        var text = TalkNotes.StoryText(title: "", situation: "Our release slipped.", action: "", result: "");
        var config = Config(Story, new HelpSeed(code: text, talk: new HelpSeed.TalkAttempt(storyAttached: false)));
        var teacher = new TalkerPrompt(config).SystemPrompt;
        Has(teacher, "Never invent any part of it", "Never write it for them, not a sentence and not a draft to copy, even when they ask.",
            "a nearby one of their own, never one of yours.", "What did you weigh? Listen for: Real trade-offs.", "- Ownership. Strong:",
            "No saved story is on this question yet");
        var mentor = new ThinkerSession(config).SystemPrompt;
        Has(mentor, "Neither of you ever invents any part of their story or writes it for them", "Ready lines ask; they never supply.");
    }

    [Fact]
    public void CardsAndStoriesHaveHelpOnly()
    {
        foreach (var dossier in new[] { Card, Story })
        {
            foreach (var purpose in new[] { SessionPurpose.Learn, SessionPurpose.Interview })
            {
                Assert.Throws<TalkIsHelpOnly>(() => new TalkerPrompt(Config(dossier, new HelpSeed(code: ""), purpose)));
                Assert.Throws<TalkIsHelpOnly>(() => new ThinkerSession(Config(dossier, new HelpSeed(code: ""), purpose)));
            }
        }
    }

    [Fact]
    public void AStoryIsFedAsItsLabelledFields()
    {
        Assert.Equal("", TalkNotes.StoryText(title: " ", situation: "", action: " ", result: ""));
        Assert.Equal("Name: Slip\n\nWhat was happening:\nA\n\nWhat you did:\n(empty)\n\nWhat came of it:\nC",
            TalkNotes.StoryText(title: "Slip", situation: "A", action: "", result: "C"));
    }

    [Fact]
    public void TheLiveStateShowsTheStoryAndNoCode()
    {
        var state = new TalkerTurnState(elapsed: 60, totalDuration: 600, phase: Phase.Coding, phaseElapsed: 10, phaseBudget: 0, language: CodeLanguage.Python,
                                        code: "What was happening:\nA");
        state.Format = SessionFormat.Story;
        state.Untimed = true;
        var story = state.Render();
        Assert.True(story.Contains("Their story as it stands, field by field:\nWhat was happening:\nA", StringComparison.Ordinal)
            && story.Contains("Stage: help", StringComparison.Ordinal));
        state.Format = SessionFormat.Card;
        state.Code = "";
        var card = state.Render();
        Assert.True(card.Contains("a card is answered aloud", StringComparison.Ordinal) && !card.Contains("Code: the editor is empty.", StringComparison.Ordinal));
    }

    [Fact]
    public async Task TheCardsRevealIsItsSolution()
    {
        var h = new Harness(mode: IOMode.Text, talkerFallback: _ => ScriptedChatModel.Reply.Text("[WAIT]"), purpose: SessionPurpose.Help, dossier: Card, help: new HelpSeed(code: ""));
        await h.Engine.Start();
        Assert.Equal("The card's answer: hidden. Don't read it out; Reveal shows it.", await h.Read(e => e.SolutionLine));
        await h.Engine.SolutionShown();
        Assert.True((await h.Read(e => e.SolutionLine))?.StartsWith("The card's answer: they have revealed it.", StringComparison.Ordinal) == true);
    }

    /// A card or a story has no work to wait for: when they are done with the teacher, closing is accepted at any stage, where a
    /// lesson's bare `[END]` is refused until follow-ups or a stop phrase. A lesson's own rules are unchanged.
    [Fact]
    public void ATalkSessionClosesWhenTheyAreDone()
    {
        var guards = new PhaseGuards(new PhaseGuardSettings());
        PhaseFacts Facts(Phase phase, bool talkOnly) =>
            new(phase: phase, elapsed: 300, total: 2700, phaseStartedAt: 200, plan: TimePlan.Standard45.Scaled(45),
                timeLimits: new TimeLimitSettings().Scaled(45), untimed: true, talkOnly: talkOnly);
        foreach (var phase in new[] { Phase.Clarify, Phase.Approach, Phase.Coding })
        {
            Assert.Equal(new PhaseVerdict.Accept(), guards.Verdict(ControlTag.End, Facts(phase, talkOnly: true)));
            Assert.Equal(new PhaseVerdict.Accept(), guards.Verdict(ControlTag.ToWrapUp, Facts(phase, talkOnly: true)));
            Assert.NotEqual(new PhaseVerdict.Accept(), guards.Verdict(ControlTag.End, Facts(phase, talkOnly: false)));  // a lesson still holds its [END] back
        }
        Assert.Equal(new PhaseVerdict.Ignore(), guards.Verdict(ControlTag.ToWrapUp, Facts(Phase.WrapUp, talkOnly: true)));
        Assert.Equal(new PhaseVerdict.Refuse(PhaseGuards.StillOpening), guards.Verdict(ControlTag.End, Facts(Phase.Intro, talkOnly: true)));
    }

    /// Every kind of help shows the teacher one exact reply for letting them go, and the engine ends the session after its
    /// sentence is said (the old wording had them move to wrap-up first, and simulated teachers left out the [END]).
    [Theory]
    [InlineData("coding")]
    [InlineData("build")]
    [InlineData("hld")]
    [InlineData("card")]
    [InlineData("story")]
    public async Task TheWrapUpFormInEveryHelpPromptEndsTheSessionAfterItsSentence(string kind)
    {
        ProblemDossier dossier;
        HelpSeed help;
        var starter = "";
        switch (kind)
        {
            case "coding": dossier = Fixtures.Dossier; help = HelpTests.Seed(); starter = Fixtures.PythonStarter; break;
            case "build": dossier = HelpBuildTests.Dossier(); help = HelpBuildTests.Seed(new HelpSeed.BuildAttempt(BuildFormat.Implementation, stage: "empty")); break;
            case "hld": dossier = Fixtures.DesignDossier; help = HelpDesignTests.Seed(drawn: true); break;
            case "card": dossier = Card; help = new HelpSeed(code: ""); break;
            default: dossier = Story; help = new HelpSeed(code: ""); break;
        }
        var config = new InterviewConfig(dossier, mode: IOMode.Text, purpose: SessionPurpose.Help) { Help = help };
        var teacher = new TalkerPrompt(config).SystemPrompt;
        // The reply as the prompt shows it: the quoted example that starts with the tag.
        var start = teacher.IndexOf("\"[END] ", StringComparison.Ordinal);
        Assert.True(start >= 0);
        var afterQuote = teacher[(start + 1)..];
        var reply = afterQuote[..afterQuote.IndexOf('"')];
        Assert.Equal("[END] Sounds good, it's yours again.", reply);
        var said = reply["[END] ".Length..];

        var h = new Harness(mode: IOMode.Text, starterCode: starter, talkerFallback: _ => ScriptedChatModel.Reply.Text("[WAIT]"), purpose: SessionPurpose.Help, dossier: dossier, help: help);
        await h.Engine.Start();
        await Fakes.Eventually("the first request", () => h.TalkerRequests.Count > 0);
        h.Talker.Enqueue(reply);
        await h.Engine.CandidateTyped("I'll take it from here.");
        await Fakes.Eventually("the session ends", async () => await h.Read(e => e.Ended));
        Assert.Equal(EndReason.Completed, (await h.Snapshot()).EndReason);
        Assert.True((await InterviewerLines(h)).LastOrDefault() == said, "the sentence is said, and the tag is not");
    }

    [Fact]
    public void TheTeacherIsToldHowToClose()
    {
        foreach (var dossier in new[] { Card, Story })
        {
            var teacher = new TalkerPrompt(Config(dossier, new HelpSeed(code: ""))).SystemPrompt;
            Assert.True(teacher.Contains("[END]: the session ends after this line", StringComparison.Ordinal)
                && teacher.Contains("Your whole reply is the tag [END]", StringComparison.Ordinal));
        }
    }

    [Fact]
    public void HelpClosesAtAnyStageWhenAskedToLeave()
    {
        var guards = new PhaseGuards(new PhaseGuardSettings());
        PhaseFacts Facts(Phase phase, bool helping, bool designing) =>
            new(phase: phase, elapsed: 300, total: 2700, phaseStartedAt: 200, plan: TimePlan.Standard45.Scaled(45),
                timeLimits: new TimeLimitSettings().Scaled(45), untimed: true, helping: helping, designing: designing);
        foreach (var designing in new[] { false, true })
        {
            foreach (var phase in new[] { Phase.Clarify, Phase.Approach, Phase.Coding, Phase.Testing })
            {
                Assert.Equal(new PhaseVerdict.Accept(), guards.Verdict(ControlTag.End, Facts(phase, helping: true, designing: designing)));
                Assert.NotEqual(new PhaseVerdict.Accept(), guards.Verdict(ControlTag.End, Facts(phase, helping: false, designing: designing)));  // a lesson holds [END] back
            }
            Assert.Equal(new PhaseVerdict.Refuse(PhaseGuards.StillOpening), guards.Verdict(ControlTag.End, Facts(Phase.Intro, helping: true, designing: designing)));
        }
    }
}
