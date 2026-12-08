using static OpenGrind.Core.Tests.EngineTestHelpers;

namespace OpenGrind.Core.Tests;

/// The lost switch's words: what says they don't follow, and the requests that stand.
public class LostSignalsTests
{
    private readonly LostSettings l = new();

    [Fact]
    public void TheRealLessonsLostTurnsAreSigns()
    {
        foreach (var text in new[] { "I don't know.", "Wait, what? I didn't get you.", "I don't understand anything.", "No idea.",
                     "What do you mean by small class?", "I'm not able to follow.", "Sorry, can you repeat that?",
                     "What was the question?", "Hmm, I’m lost.", "what are we trying to solve here", "What does that mean?",
                     "Okay, what does it mean?" })
        {
            Assert.True(l.SoundsLost(text), text);
        }
        foreach (var text in new[] { "I'd keep a set of what I've seen.", "Seven.", "I know, it's the hash.", "Yes, a lock.",
                     "Can the prices be negative?", "I understand now.", "What does hashing mean?",
                     "So a set of what I've seen, and what does that mean for the cost?" })
        {
            Assert.False(l.SoundsLost(text), text);
        }
    }

    [Fact]
    public void TeachMeAndDoTheMathAreRequests()
    {
        foreach (var text in new[] { "Just teach me.", "I want you to teach me everything.", "Tell me.", "Okay, just tell me.", "Can you just tell me?",
                     "Please stop asking me questions.", "Just explain it instead.", "Teach me instead." })
        {
            Assert.True(l.AsksToBeTaught(text), text);
        }
        foreach (var text in new[] { "Can you tell me what a hash is?", "Let me explain my idea.", "I'll tell you what I think.", "Teaching is hard.",
                     "Can you explain it to me?", "Please explain the second part.", "Explain it." })
        {
            Assert.False(l.AsksToBeTaught(text), text);
        }
        foreach (var text in new[] { "Do the math.", "Can you do the math?", "You do the maths, please.", "Can you calculate it?" })
        {
            Assert.True(l.AsksForTheMath(text), text);
        }
        Assert.False(l.AsksForTheMath("I'll calculate it: five times three is fifteen."));
    }
}

/// The lost switch in a lesson, with a scripted teacher.
public class LostSwitchTests
{
    /// A lesson by stages: a question with no outline, so it isn't stepped (`StepsCarryOnTests` has the stepped one).
    private static async Task<Harness> Lesson(SessionPurpose purpose = SessionPurpose.Learn, EngineSettings? settings = null, bool lost = true)
    {
        var h = new Harness(mode: IOMode.Text, settings: settings, talkerFallback: _ => ScriptedChatModel.Reply.Text("[WAIT]"), purpose: purpose,
                            dossier: Fixtures.SocraticDossier, lost: lost);
        await h.StartThroughIntro("Hi, I'm Sam. We'll learn this one together. Tell me what it's asking.");
        return h;
    }

    /// One typed turn and the teacher's reply to it, finished.
    private static async Task Typed(Harness h, string text, string replies)
    {
        h.Talker.Enqueue(replies);
        var before = h.Talker.RequestCount;
        await h.Engine.CandidateTyped(text);
        await Fakes.Eventually($"a request for {text}", () => h.Talker.RequestCount > before);
        await Fakes.Eventually($"the reply to {text}", async () => await h.Read(e => e.Run) is null && h.Talker.RequestCount > before);
    }

    private static string State(Harness h) => h.TalkerRequests.Count > 0 ? StateText(h.TalkerRequests[^1]) : "";

    private static List<bool> Switches(Harness h) =>
        h.Sink.Events.Select(e => e.Kind).OfType<SessionEvent.KindType.LostSwitch>().Select(e => e.On).ToList();

    private static async Task<List<string>> Said(Harness h) =>
        (await h.Snapshot()).Transcript.Where(e => e.Speaker == Speaker.Interviewer).Select(e => e.Text).ToList();

    private static bool Noted(Harness h, string words) =>
        h.Sink.Events.Select(e => e.Kind).OfType<SessionEvent.KindType.Notice>().Any(n => n.Value.Message.Contains(words, StringComparison.Ordinal));

    private const string Explains = "They are lost";

    [Fact]
    public async Task TwoSignsTurnItOnAndAQuestionEndingTheReplyIsntSaid()
    {
        var h = await Lesson();
        await Typed(h, "I don't know.", "That's fine. We keep each number we've passed.");
        Assert.DoesNotContain(Explains, State(h), StringComparison.Ordinal);
        await Typed(h, "Wait, what? I didn't get you.",
                    "We keep every number we've passed in a set. Then each new one is one look. Does that make sense?");
        Assert.Contains(Explains, State(h), StringComparison.Ordinal);
        Assert.Equal([true], Switches(h));
        var last = (await Said(h)).LastOrDefault() ?? "";
        Assert.Contains("one look", last, StringComparison.Ordinal);
        Assert.DoesNotContain("Does that make sense?", last, StringComparison.Ordinal);
        Assert.True(Noted(h, "while they were lost"));
    }

    [Fact]
    public async Task AQuestionOfTheirOwnTurnsItOff()
    {
        var h = await Lesson();
        await Typed(h, "No idea.", "We keep the numbers we've passed.");
        await Typed(h, "I'm confused.", "We keep the numbers in a set.");
        Assert.Equal([true], Switches(h));
        await Typed(h, "Why a set and not a list?", "A set answers whether a number is in it at once. Which would you use?");
        Assert.Equal([true, false], Switches(h));
        Assert.DoesNotContain(Explains, State(h), StringComparison.Ordinal);
        Assert.EndsWith("Which would you use?", (await Said(h)).LastOrDefault() ?? "", StringComparison.Ordinal);
    }

    [Fact]
    public async Task ARightAnswerTheMentorRecordsTurnsItOff()
    {
        var h = await Lesson();
        await Typed(h, "I don't know.", "We keep the numbers we've passed.");
        await Typed(h, "I don't get it.", "We keep the numbers in a set.");
        await h.Engine.OnActor(e => e.HandleNotebook(Fixtures.Notebook(evidence: [
            new Notebook.EvidenceNote(0, RubricDimension.ProblemSolving, Notebook.EvidenceNote.PolarityType.Positive, "an earlier right answer"),
        ])));
        Assert.Equal([true], Switches(h));
        await Typed(h, "Oh, so a set.", "Yes.");
        var minute = await h.Read(e => e.Elapsed) / 60;
        await h.Engine.OnActor(e => e.HandleNotebook(Fixtures.Notebook(evidence: [
            new Notebook.EvidenceNote(minute, RubricDimension.ProblemSolving, Notebook.EvidenceNote.PolarityType.Positive, "named the set"),
        ])));
        Assert.Equal([true, false], Switches(h));
    }

    [Fact]
    public async Task TheNextStageTurnsItOffAndItsSignsStartAgain()
    {
        var h = await Lesson();
        await Typed(h, "I don't know.", "We keep the numbers we've passed.");
        await Typed(h, "No idea.", "We keep them in a set.");
        await h.Engine.OnActor(e => e.SetPhase(Phase.Approach, reason: "test"));
        Assert.Equal([true, false], Switches(h));
        await Typed(h, "I don't know.", "Okay.");
        Assert.DoesNotContain(Explains, State(h), StringComparison.Ordinal);
    }

    [Fact]
    public async Task TheStuckFlagCountsOnceATurn()
    {
        var h = await Lesson();
        Notebook Stuck(double stuck)
        {
            var n = Fixtures.Notebook();
            n.Flags = new Notebook.FlagsType(stuck: stuck);
            return n;
        }
        await Typed(h, "Hmm, maybe sort it.", "Sorting is one way.");
        await h.Engine.OnActor(e => e.HandleNotebook(Stuck(0.9)));
        await h.Engine.OnActor(e => e.HandleNotebook(Stuck(0.9)));
        Assert.Empty(Switches(h));
        await Typed(h, "Maybe a loop?", "A loop over what?");
        await h.Engine.OnActor(e => e.HandleNotebook(Stuck(0.9)));
        Assert.Equal([true], Switches(h));
        await h.Engine.OnActor(e => e.HandleNotebook(Stuck(0.5)));
        Assert.Equal([true], Switches(h));
    }

    [Fact]
    public async Task OnlyARightAnswerAfterTheSwitchCameOnTurnsItOff()
    {
        var h = await Lesson();
        await Typed(h, "I don't know.", "We keep the numbers we've passed.");
        await h.Advance(30, step: 1);
        await Typed(h, "I don't get it.", "We keep the numbers in a set.");
        Assert.Equal([true], Switches(h));
        var onAt = await h.Read(e => e.Lost.OnAt);
        await Typed(h, "Oh, so a set.", "Yes.");
        await h.Engine.OnActor(e => e.HandleNotebook(Fixtures.Notebook(evidence: [
            new Notebook.EvidenceNote((onAt - 20) / 60, RubricDimension.ProblemSolving, Notebook.EvidenceNote.PolarityType.Positive, "right, just before"),
        ])));
        Assert.True(Switches(h).SequenceEqual([true]), "evidence from before it came on doesn't count");
    }

    [Fact]
    public async Task TheStuckFlagIsNoSignInHelp()
    {
        var h = await Lesson(SessionPurpose.Help);
        var stuck = Fixtures.Notebook();
        stuck.Flags = new Notebook.FlagsType(stuck: 0.9);
        await Typed(h, "Hmm, maybe sort it.", "Sorting is one way.");
        await h.Engine.OnActor(e => e.HandleNotebook(stuck));
        await Typed(h, "Maybe a loop?", "A loop over what?");
        await h.Engine.OnActor(e => e.HandleNotebook(stuck));
        Assert.True(Switches(h).Count == 0, "being stuck at their own code is normal in help");
    }

    [Fact]
    public async Task ASilenceAfterAQuestionIsASignThenTheAnswerThenAHold()
    {
        var h = await Lesson();
        await Typed(h, "I don't know.", "That's fine. We keep each number we've passed.");
        await Typed(h, "Okay.", "So here's three, one, two. Which pair adds to three?");
        var before = h.Talker.RequestCount;
        await h.Advance(64, step: 1);
        Assert.Equal([true], Switches(h));
        Assert.Equal(before, h.Talker.RequestCount);
        h.Talker.Enqueue("One and two add to three, so that's the pair.");
        await h.Advance(30, step: 1);
        await Fakes.Eventually("the nudge", () => h.Talker.RequestCount == before + 1);
        var nudge = StateText(h.TalkerRequests[before]);
        Assert.Contains("answer it yourself", nudge, StringComparison.Ordinal);
        Assert.DoesNotContain("Nudge gently", nudge, StringComparison.Ordinal);
        await Fakes.Eventually("the answer said", async () => await h.Read(e => e.Run) is null);
        await h.Advance(400, step: 2);
        Assert.Equal(before + 1, h.Talker.RequestCount);
        Assert.True(Noted(h, "the lesson holds"));
        await Typed(h, "Sorry, I was away.", "No problem.");
        Assert.Null(await h.Read(e => e.Lost.Wait));
    }

    [Fact]
    public async Task TeachMeAndDoTheMathStandForTheRestOfTheLesson()
    {
        var h = await Lesson();
        await Typed(h, "Just teach me.", "Sure.");
        Assert.Contains("ask at most one question a stage", State(h), StringComparison.Ordinal);
        await Typed(h, "Can you do the math?", "Sure.");
        Assert.Contains("they asked you to do the sums", State(h), StringComparison.Ordinal);
        await h.Engine.OnActor(e => e.SetPhase(Phase.Approach, reason: "test"));
        await Typed(h, "I want you to teach me everything.", "Sure.");
        var s = State(h);
        Assert.Contains("Ask them no more questions", s, StringComparison.Ordinal);
        Assert.DoesNotContain("ask at most one question", s, StringComparison.Ordinal);
        Assert.Contains("they asked you to do the sums", s, StringComparison.Ordinal);
        Assert.Empty(Switches(h));
    }

    [Fact]
    public async Task TwoRepliesInARowThatAskGetAnExplainingOne()
    {
        var h = await Lesson();
        await Typed(h, "It wants two numbers that differ by k.", "Right. What would you try first?");
        await Typed(h, "Every pair.", "Okay. How many pairs is that for four numbers?");
        await Typed(h, "Six.", "Yes, six pairs. Every pair grows fast.");
        Assert.DoesNotContain("explain the next point yourself", StateText(h.TalkerRequests[^2]), StringComparison.Ordinal);
        Assert.Contains("explain the next point yourself", State(h), StringComparison.Ordinal);
        await Typed(h, "Okay.", "Go on.");
        Assert.DoesNotContain("explain the next point yourself", State(h), StringComparison.Ordinal);
    }

    [Fact]
    public async Task InterviewsAndOffSettingsHaveNone()
    {
        var interview = await Lesson(purpose: SessionPurpose.Interview);
        await Typed(interview, "I don't know.", "Okay.");
        await Typed(interview, "No idea.", "What would you try? Which one?");
        Assert.DoesNotContain(Explains, State(interview), StringComparison.Ordinal);
        Assert.Empty(Switches(interview));
        var off = await Lesson(lost: false);
        await Typed(off, "I don't know.", "Okay.");
        await Typed(off, "No idea.", "Okay.");
        Assert.Empty(Switches(off));
    }

    [Fact]
    public async Task HelpHasItToo()
    {
        var h = await Lesson(purpose: SessionPurpose.Help);
        await Typed(h, "I don't know.", "That's fine.");
        await Typed(h, "I don't understand.", "Let's look at your loop.");
        Assert.Contains(Explains, State(h), StringComparison.Ordinal);
    }
}
