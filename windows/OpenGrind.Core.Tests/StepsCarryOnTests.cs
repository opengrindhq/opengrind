using static OpenGrind.Core.Tests.EngineGuardTests;
using static OpenGrind.Core.Tests.EngineTestHelpers;

namespace OpenGrind.Core.Tests;

/// A stepped lesson's carry-on: it waits while a step's deciding question waits for their answer, and once it is answered (or
/// told, or the step has none) the rest of the step carries on as a walkthrough's stretches do, stopping for their words; the
/// next step waits again. Also what a step opening does to the lost switch and the backstop, and the question test in the
/// stepped prompts.
public class StepsCarryOnTests
{
    private const string Intro = "Hi, I'm Sam. We'll take this one step by step, and I'll ask you one question a step. Ready to start?";

    /// Distinct explaining stretches for every carry-on past the queue, so the repetition guard keeps them; [WAIT] otherwise.
    private sealed class Stretches
    {
        private readonly Lock gate = new();
        private int said;

        public ScriptedChatModel.Reply Reply(ChatRequest request)
        {
            if (!StateText(request).Contains("Carry on the lesson", StringComparison.Ordinal)) return ScriptedChatModel.Reply.Text("[WAIT]");
            lock (gate)
            {
                said += 1;
                return ScriptedChatModel.Reply.Text($"Here is stretch number {said} of the step.");
            }
        }
    }

    private static Harness MakeHarness(IOMode mode = IOMode.Voice, ProblemDossier? dossier = null, bool lost = false,
                                       Stretches? stretches = null) =>
        new(mode: mode, talkerFallback: stretches is null ? null : stretches.Reply, purpose: SessionPurpose.Learn,
            dossier: dossier ?? Fixtures.WalkDossier, teachingStyle: TeachingStyle.Socratic, lost: lost);

    /// A typed turn and the reply to it, finished, with no voice to wait for.
    private static async Task Typed(Harness h, string text, string reply)
    {
        h.Talker.Enqueue(reply);
        int Answers() => h.Talker.Requests.Count(r => !StateText(r).Contains("Carry on the lesson", StringComparison.Ordinal));
        var before = Answers();
        await h.Engine.CandidateTyped(text);
        await Fakes.Eventually($"the reply to {text}", () => Answers() > before && h.ReplyRecords.Any(r => r.Raw.Contains(reply, StringComparison.Ordinal)));
        await Fakes.Eventually("said", async () => await h.Read(e => e.Run?.IsEarlyCarryOn ?? true));
    }

    private static async Task<List<string>> Said(Harness h) =>
        (await h.Snapshot()).Transcript.Where(e => e.Speaker == Speaker.Interviewer).Select(e => e.Text).ToList();

    private static async Task Begin(Harness h, params string[] replies)
    {
        h.Talker.Enqueue(Intro);
        foreach (var reply in replies) h.Talker.Enqueue(reply);
        await h.Engine.Start();
        await Fakes.Eventually("opening heard", async () => await h.Phase() == Phase.Clarify);
    }

    /// The learner types a turn, and the reply to it is heard as interviewer line `line`.
    private static async Task Answer(Harness h, string text, int line)
    {
        await h.Engine.CandidateTyped(text);
        await h.SpokenLine(line);
        await Fakes.Eventually($"line {line} heard", async () => await h.Read(e => e.Utterance) is null && h.Output!.Lines.Count >= line);
    }

    private static int CarryOns(Harness h) => h.ReplyRecords.Count(r => r.Trigger == "carryOn");

    private static int Nudges(Harness h) => h.Sink.Events.Select(e => e.Kind).OfType<SessionEvent.KindType.Nudge>().Count();

    // MARK: Carrying on

    [Fact]
    public async Task TheDecidingQuestionWaitsThenTheRestOfTheStepCarriesOnAndTheNextStepWaitsAgain()
    {
        var h = MakeHarness();
        await Begin(h, "[STEP 1] Shoppers read their carts. What must it do first?", "Yes. It shows the cart first.",
                    "Looks beat buys ten to one.", "[STEP 2] Now what it keeps. Which two things does it store?");
        await Answer(h, "Ready.", line: 2);
        var (waits, carrying) = (await h.Read(e => e.StepCarriesOn), await h.Read(e => e.CarryingOn));
        Assert.True(!waits && !carrying, "the question waits");
        await h.Advance(20);
        Assert.True(h.Talker.RequestCount == 2 && h.Output!.Lines.Count == 2, "no carry-on while the question waits");

        await Answer(h, "Show the cart.", line: 3);
        var (carries, walking) = (await h.Read(e => e.StepCarriesOn), await h.Read(e => e.Walking));
        Assert.True(carries && !walking, "carries on, as a stepped lesson");
        await h.Advance(4);
        Assert.Contains("Looks beat buys", await h.SpokenLine(4), StringComparison.Ordinal);
        Assert.True(CarryOns(h) >= 1);
        var carryOn = h.TalkerRequests.First(r => StateText(r).Contains("Carry on the lesson", StringComparison.Ordinal));
        Assert.Contains("The lesson now carries on by itself", StateText(carryOn), StringComparison.Ordinal);
        var progress = (await h.Snapshot()).Lesson!;
        Assert.True(progress.Asks && !progress.WaitingForGoOn, "no Go on");

        await h.Advance(4);
        await h.SpokenLine(5);
        await Fakes.Eventually("on step 2", async () => (await h.Snapshot()).Lesson?.Current == 1);
        var (askedIn, answeredIn) = (await h.Read(e => e.Walk?.AskedIn), await h.Read(e => e.Walk?.AnsweredIn));
        Assert.True(askedIn == 1 && answeredIn is null);
        Assert.False(await h.Read(e => e.StepCarriesOn));
        var asked = h.Talker.RequestCount;
        await h.Advance(20);
        Assert.True(h.Talker.RequestCount == asked && h.Output!.Lines.Count == 5, "the next step waits for its answer");
    }

    [Fact]
    public async Task AStepOpenedWithoutItsQuestionCarriesOnToIt()
    {
        var h = MakeHarness();
        await Begin(h, "[STEP 1] Here's who uses it: shoppers, a million a day.", "So what must it do for them first?");
        await Answer(h, "Ready.", line: 2);
        Assert.True(await h.Read(e => e.StepCarriesOn), "not asked yet: the frame carries on");
        await h.Advance(4);
        Assert.Contains("what must it do for them first?", await h.SpokenLine(3), StringComparison.Ordinal);
        Assert.Equal(0, await h.Read(e => e.Walk?.AskedIn));
        Assert.False(await h.Read(e => e.StepCarriesOn));
    }

    [Fact]
    public async Task AStretchOfTheExplanationAsksNothing()
    {
        var h = MakeHarness();
        await Begin(h, "[STEP 1] Shoppers read their carts. What must it do first?", "Yes. It shows the cart first.",
                    "Looks beat buys ten to one. Does that make sense?");
        await Answer(h, "Ready.", line: 2);
        await Answer(h, "Show the cart.", line: 3);
        await h.Advance(4);
        var line = await h.SpokenLine(4);
        Assert.True(line.Contains("Looks beat buys", StringComparison.Ordinal) && !line.Contains("make sense", StringComparison.Ordinal));
        Assert.Contains(GuardNotes(h), n => n.Contains("a stretch ended on a question and it wasn't said", StringComparison.Ordinal));
    }

    [Fact]
    public async Task TheirWordsStopTheCarryOnAndItGoesOnAfterTheAnswer()
    {
        var h = MakeHarness(stretches: new Stretches());
        await Begin(h, "[STEP 1] Shoppers read their carts. What must it do first?", "Yes. It shows the cart first.");
        await Answer(h, "Ready.", line: 2);
        await Answer(h, "Show the cart.", line: 3);
        await h.Advance(4);
        Assert.Contains("stretch number", await h.SpokenLine(4), StringComparison.Ordinal);
        h.Talker.Enqueue("Because people look far more often than they buy.");
        await Answer(h, "Why do reads come first?", line: 5);
        Assert.Contains("people look far more", h.Output!.Lines[4].Text, StringComparison.Ordinal);
        var before = CarryOns(h);
        await h.Advance(4);
        await h.SpokenLine(6);
        Assert.True(CarryOns(h) > before, "it carries on again after answering them");
        Assert.Contains("stretch number", h.Output!.Lines[5].Text, StringComparison.Ordinal);
    }

    [Fact]
    public async Task AnOkayInTheExplanationIsListening()
    {
        var h = MakeHarness(stretches: new Stretches());
        await Begin(h, "[STEP 1] Shoppers read their carts. What must it do first?", "Yes. It shows the cart first.");
        await Answer(h, "Ready.", line: 2);
        await Answer(h, "Show the cart.", line: 3);
        await h.Say("Okay.", score: 0.95, speakingFor: 0.5);
        await h.Advance(4);
        Assert.Contains("stretch number", await h.SpokenLine(4), StringComparison.Ordinal);
        Assert.DoesNotContain(h.ReplyRecords, r => r.Trigger == "candidateTurn");
    }

    [Fact]
    public async Task AFollowUpWaitsForItsAnswer()
    {
        var h = MakeHarness();
        await Begin(h, "[STEP 1] Shoppers read their carts. What must it do first?",
                    "Partly: it shows the cart. And when they add an item?", "Yes, it saves it.", "Saves are rare.");
        await Answer(h, "Ready.", line: 2);
        await Answer(h, "Show the cart.", line: 3);
        var (askedIn, answeredIn) = (await h.Read(e => e.Walk?.AskedIn), await h.Read(e => e.Walk?.AnsweredIn));
        Assert.True(askedIn == 0 && answeredIn is null, "the follow-up waits");
        var asked = h.Talker.RequestCount;
        await h.Advance(20);
        Assert.Equal(asked, h.Talker.RequestCount);
        await Answer(h, "It saves it.", line: 4);
        Assert.Equal(0, await h.Read(e => e.Walk?.AnsweredIn));
        await h.Advance(4);
        Assert.Contains("Saves are rare", await h.SpokenLine(5), StringComparison.Ordinal);
    }

    // MARK: The lost switch

    [Fact]
    public async Task ASilenceNudgeThatTellsTheAnswerCountsAsToldAndTheExplanationCarriesOn()
    {
        var h = MakeHarness(lost: true, stretches: new Stretches());
        await Begin(h, "[STEP 1] Shoppers read their carts. What must it do first?",
                    "It shows them their cart first, since that's what they came for.");
        await Answer(h, "Ready.", line: 2);
        var asked = h.Talker.RequestCount;
        await h.Advance(90, step: 1);
        await Fakes.Eventually("the nudge", () => h.Talker.RequestCount >= asked + 1);
        Assert.True(StateText(h.TalkerRequests[asked]).Contains("answer it yourself", StringComparison.Ordinal), "the first nudge gives the answer");
        await h.SpokenLine(3);
        Assert.True(await h.Read(e => e.Walk?.AnsweredIn) == 0, "told");
        Assert.True(await h.Read(e => e.StepCarriesOn));
        await h.Advance(8);
        Assert.True((await h.SpokenLine(4)).Contains("stretch number", StringComparison.Ordinal), "the explanation carries on by itself");
        await h.Advance(30, step: 1);
        Assert.True(CarryOns(h) >= 2);
        Assert.True(Nudges(h) == 1, "no silence nudge in the explanation, and no hold");
        Assert.DoesNotContain(GuardNotes(h), n => n.Contains("the lesson holds", StringComparison.Ordinal));
    }

    [Fact]
    public async Task AFollowUpsSilenceStillHolds()
    {
        var h = MakeHarness(lost: true);
        await Begin(h, "[STEP 1] Shoppers read their carts. What must it do first?",
                    "Partly: it shows the cart. And when they add an item?", "When they add an item, it saves it.");
        await Answer(h, "Ready.", line: 2);
        await Answer(h, "Show the cart.", line: 3);
        var asked = h.Talker.RequestCount;
        await h.Advance(90, step: 1);
        await Fakes.Eventually("the nudge", () => h.Talker.RequestCount == asked + 1);
        Assert.Contains("answer it yourself", StateText(h.TalkerRequests[asked]), StringComparison.Ordinal);
        await h.SpokenLine(4);
        Assert.False(await h.Read(e => e.StepCarriesOn), "a follow-up told by the nudge still waits for them");
        await h.Advance(200, step: 2);
        Assert.True(h.Talker.RequestCount == asked + 1, "a second long silence holds");
        Assert.Contains(GuardNotes(h), n => n.Contains("the lesson holds", StringComparison.Ordinal));
    }

    [Fact]
    public async Task AStepsQuestionAndItsFollowUpDontCountForTheBackstop()
    {
        var h = MakeHarness(lost: true);
        await Begin(h, "[STEP 1] Shoppers read their carts. What must it do first?", "Partly. And when they add an item?",
                    "Right. And when they pay?");
        await Answer(h, "Ready.", line: 2);
        var (exempt, inARow) = (await h.Read(e => e.Lost.ExemptQuestions), await h.Read(e => e.Lost.QuestionsInARow));
        Assert.True(exempt == 1 && inARow == 0, "the step's question is exempt");
        await Answer(h, "Show the cart.", line: 3);
        (exempt, inARow) = (await h.Read(e => e.Lost.ExemptQuestions), await h.Read(e => e.Lost.QuestionsInARow));
        Assert.True(exempt == 0 && inARow == 0, "so is its one follow-up");
        await Answer(h, "Save it.", line: 4);
        Assert.True(await h.Read(e => e.Lost.QuestionsInARow) == 1, "a third question counts");
    }

    [Fact]
    public async Task AStepOpeningTurnsTheSwitchOffAndItsSignsStartAgain()
    {
        var h = MakeHarness(lost: true);
        await Begin(h, "[STEP 1] Shoppers read their carts. What must it do first?",
                    "What it shows first. So what must it do first?",
                    "[STEP 2] Now what it keeps. Which two things does it store?");
        await Answer(h, "Ready.", line: 2);
        await Answer(h, "Wait, what do you mean?", line: 3);
        await h.Engine.CandidateTyped("I don't know.");
        Assert.True(await h.Read(e => e.Lost.On), "two signs in the step");
        await h.SpokenLine(4);
        Assert.False(h.Output!.Lines[3].Text.Contains("Which two things", StringComparison.Ordinal), "a question while lost isn't said");
        await Fakes.Eventually("on step 2", async () => await h.Read(e => e.Walk?.Current) == 1);
        var (on, signals, scope, exempt) = (await h.Read(e => e.Lost.On), await h.Read(e => e.Lost.Signals.Count),
            await h.Read(e => e.Lost.Scope), await h.Read(e => e.Lost.ExemptQuestions));
        Assert.True(!on && signals == 0 && scope == "step 2");
        Assert.Equal(Exempt, exempt);
        var switches = h.Sink.Events.Select(e => e.Kind).OfType<SessionEvent.KindType.LostSwitch>().Select(e => e.On).ToList();
        Assert.Equal([true, false], switches);
    }

    /// The step's question was cut while they were lost, so none is spent of the new step's two.
    private const int Exempt = InterviewEngine.QuestionsExemptAStep;

    // MARK: Review fixes

    [Fact]
    public async Task ReadRepliesCarryOnOnceTheLineHasBeenRead()
    {
        var h = MakeHarness(mode: IOMode.Text, stretches: new Stretches());
        await Begin(h);
        await Typed(h, "Ready.", "[STEP 1] Shoppers read their carts. What must it do first?");
        const string Reply = "Yes. It shows the cart first, because shoppers look far more often than they buy.";
        await Typed(h, "Show the cart.", Reply);
        Assert.True(await h.Read(e => e.StepCarriesOn));
        var reading = Reply.SpokenWords.Count / new EngineSettings().Silence.ReadingWordsPerSecond;
        await h.Advance(3 + reading - 1, step: 0.5);
        Assert.False(((await Said(h)).LastOrDefault() ?? "").Contains("stretch number", StringComparison.Ordinal), "not before the line was read");
        await h.Advance(3, step: 0.5);
        await Fakes.Eventually("carried on", async () => ((await Said(h)).LastOrDefault() ?? "").Contains("stretch number", StringComparison.Ordinal));
        Assert.True((await h.Snapshot()).Lesson?.WaitingForGoOn == false, "no Go on");
    }

    [Fact]
    public async Task AQuestionAThinkingRequestOrAnOkayIsNoAnswer()
    {
        var h = MakeHarness(stretches: new Stretches());
        await Begin(h, "[STEP 1] Shoppers read their carts. What must it do first?");
        await Answer(h, "Ready.", line: 2);
        h.Talker.Enqueue("A cart is what they mean to buy. So what must it do first?");
        await Answer(h, "What is a cart here, exactly?", line: 3);
        Assert.True(await h.Read(e => e.Walk?.AnsweredIn) is null, "a question to the teacher");
        h.Talker.Enqueue("Sure, take your time.");
        await Answer(h, "Hold on, let me think.", line: 4);
        Assert.True(await h.Read(e => e.Walk?.AnsweredIn) is null, "time to think");
        await h.Engine.CandidateTyped("Okay.");
        await h.Advance(1);
        Assert.True(await h.Read(e => e.Walk?.AnsweredIn) is null, "a listening okay");
    }

    [Fact]
    public async Task AStepPastTwiceItsShareIsToldToCloseAndOpenTheNext()
    {
        var h = MakeHarness(stretches: new Stretches());
        await Begin(h, "[STEP 1] Shoppers read their carts. What must it do first?", "Yes. It shows the cart first.");
        await Answer(h, "Ready.", line: 2);
        await Answer(h, "Show the cart.", line: 3);
        Assert.False(await h.Read(e => e.StepOverrun));
        Assert.DoesNotContain(h.TalkerRequests, r => StateText(r).Contains("run past twice its time", StringComparison.Ordinal));
        var waited = 0;
        while (!await h.Read(e => e.StepOverrun) && waited < 80)
        {
            await h.Advance(15);
            waited += 1;
        }
        Assert.True(await h.Read(e => e.StepOverrun), "the step ran past twice its share");
        await Fakes.Eventually("said", async () => await h.Read(e => e.Utterance) is null);
        await Typed(h, "Wait, why does the cart come before the price?", "Because it's what they open. [STEP 2] Now what it keeps.");
        var answered = h.TalkerRequests.Last(r => !StateText(r).Contains("Carry on the lesson", StringComparison.Ordinal));
        Assert.Contains("This step has run past twice its time", StateText(answered), StringComparison.Ordinal);   // their side question gets the order to close the step
    }

    [Fact]
    public async Task TheEarlyCarryOnKeepsTheLostSwitchsDirectives()
    {
        var h = MakeHarness(lost: true, stretches: new Stretches());
        await Begin(h, "[STEP 1] Shoppers read their carts. What must it do first?");
        await Answer(h, "Ready.", line: 2);
        h.Talker.Enqueue("That's fine. It shows the cart.");
        await Answer(h, "I don't know.", line: 3);
        h.Talker.Enqueue("Let's go slowly. The cart comes first.");
        await Answer(h, "I'm lost.", line: 4);
        Assert.True(await h.Read(e => e.Lost.On));
        await h.Advance(4);
        Assert.Contains("stretch number", await h.SpokenLine(5), StringComparison.Ordinal);
        Assert.DoesNotContain(GuardNotes(h), n => n.Contains("the lesson changed while the next stretch waited", StringComparison.Ordinal));
        var carry = h.TalkerRequests.Last(r => StateText(r).Contains("Carry on the lesson", StringComparison.Ordinal));
        Assert.Contains("They are lost", StateText(carry), StringComparison.Ordinal);
    }

    [Fact]
    public async Task YourTurnCountsLostSignsByTheStage()
    {
        var h = MakeHarness(dossier: Fixtures.CodingWalkDossier, lost: true);
        var code = LessonOutline.Of(Fixtures.CodingWalkDossier)!.CodeStep!.Value;
        await Begin(h, $"[STEP {code}] A tempting idea: compare neighbours. Why does it fail?",
                    $"[STEP {code + 1}] Now it's yours to write. The starter code is in your editor.");
        await Answer(h, "Ready.", line: 2);
        Assert.Equal($"step {code}", await h.Read(e => e.LostScope));
        await Answer(h, "It misses pairs that aren't neighbours.", line: 3);
        await Fakes.Eventually("their turn", async () => (await h.Snapshot()).Lesson?.YourTurn == true);
        var (scope, unit) = (await h.Read(e => e.LostScope), await h.Read(e => e.LostUnit));
        Assert.True(scope == RawEnum.Of(Phase.Coding) && unit == "stage");
    }

    [Fact]
    public async Task EachQuestionHasItsOwnWaitAndFirstNudge()
    {
        var h = MakeHarness(lost: true, stretches: new Stretches());
        await Begin(h, "[STEP 1] Shoppers read their carts. What must it do first?",
                    "It shows them their cart first, since that's what they came for.",
                    "[STEP 2] Now what it keeps. Which two things does it store?");
        await Answer(h, "Ready.", line: 2);
        await h.Advance(80, step: 1);
        await Fakes.Eventually("the nudge", () => h.Talker.RequestCount >= 3);
        await h.SpokenLine(3);
        Assert.True(await h.Read(e => e.Lost.Wait?.Answered) == true);
        await h.Advance(4);
        await h.SpokenLine(4);
        await Fakes.Eventually("on step 2", async () => await h.Read(e => e.Walk?.Current) == 1);
        Assert.True(await h.Read(e => e.Lost.Wait?.Answered) == false, "a new question, a new wait");
        var asked = h.Talker.RequestCount;
        await h.Advance(90, step: 1);
        await Fakes.Eventually("its own nudge", () => h.Talker.RequestCount > asked);
        Assert.True(StateText(h.TalkerRequests[asked]).Contains("answer it yourself", StringComparison.Ordinal), "its first nudge tells too");
    }

    [Fact]
    public async Task AskedTwiceToBeTaughtTheStepHasNoQuestion()
    {
        var h = MakeHarness(lost: true, stretches: new Stretches());
        await Begin(h);
        await Typed(h, "Just teach me, please.", "Sure.");
        await Typed(h, "Stop asking me questions.", "[STEP 1] Shoppers read their carts.");
        await Fakes.Eventually("on step 1", async () => await h.Read(e => e.Walk?.Current) == 0);
        var line = await h.Read(e => e.LessonLine()) ?? "";
        Assert.Contains("Its deciding question: none.", line, StringComparison.Ordinal);
    }

    [Fact]
    public async Task AQuestionLaterInTheExplanationIsNoFollowUp()
    {
        var h = MakeHarness(stretches: new Stretches());
        await Begin(h, "[STEP 1] Shoppers read their carts. What must it do first?", "Yes. It shows the cart first.");
        await Answer(h, "Ready.", line: 2);
        await Answer(h, "Show the cart.", line: 3);
        h.Talker.Enqueue("Because they look first. Want to see an example?");
        await Answer(h, "Why the cart first?", line: 4);
        var (answeredIn, followUp) = (await h.Read(e => e.Walk?.AnsweredIn), await h.Read(e => e.Walk?.FollowUpWaits));
        Assert.True(answeredIn == 0 && followUp == false);
        Assert.True(await h.Read(e => e.StepCarriesOn));
    }

    [Fact]
    public async Task PickingTheCurrentStepAgainStartsItAfresh()
    {
        var h = MakeHarness(lost: true);
        await Begin(h, "[STEP 1] Shoppers read their carts. What must it do first?", "Partly. And when they add an item?");
        await Answer(h, "Ready.", line: 2);
        await Answer(h, "Show the cart.", line: 3);
        Assert.Equal(0, await h.Read(e => e.Lost.ExemptQuestions));
        h.Talker.Enqueue("[STEP 1] Back to the start: shoppers read their carts. What must it do first?");
        await h.Engine.PickStep(1);
        await h.SpokenLine(4);
        await Fakes.Eventually("heard", async () => await h.Read(e => e.Utterance) is null);
        var (askedIn, answeredIn, followUp) = (await h.Read(e => e.Walk?.AskedIn), await h.Read(e => e.Walk?.AnsweredIn),
            await h.Read(e => e.Walk?.FollowUpWaits));
        Assert.True(askedIn == 0 && answeredIn is null && followUp == false);
        Assert.True(await h.Read(e => e.Lost.ExemptQuestions) == 1, "its question exempt again, as when it opened");
    }

    // MARK: The prompts

    [Fact]
    public void TheSteppedPromptsHaveTheQuestionTestOnce()
    {
        foreach (var (dossier, language) in new[]
                 {
                     (PromptSnapshotTests.WalkDossier(Fixtures.DesignDossier), CodeLanguage.Python), (Fixtures.CodingWalkDossier, CodeLanguage.Python),
                     (Fixtures.SqlWalkDossier, CodeLanguage.Sql), (Fixtures.BuildWalkDossier, CodeLanguage.Python),
                 })
        {
            var config = new InterviewConfig(dossier, language: language, interviewerName: "Sam", purpose: SessionPurpose.Learn)
            {
                TeachingStyle = TeachingStyle.Socratic,
            };
            Assert.True(PromptName.Steps(config));
            var talker = new TalkerPrompt(config).SystemPrompt;
            Assert.True(talker.Split("# Asking or telling").Length == 2, "the talker's test, once");
            Assert.Contains("the lesson carries on by itself", talker, StringComparison.Ordinal);
            var thinker = new ThinkerSession(config).SystemPrompt;
            Assert.True(thinker.Split("# Questions in the playbook").Length == 2, "the second mentor's test, once");
            Assert.Contains("the first playbook line is always the deciding question", thinker, StringComparison.Ordinal);
            Assert.Contains("the test under \"Questions in the playbook\" below", thinker, StringComparison.Ordinal);
            Assert.True(PromptLibrary.Placeholders(talker).Count == 0 && PromptLibrary.Placeholders(thinker).Count == 0);
        }
    }
}
