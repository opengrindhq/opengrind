using static OpenGrind.Core.Tests.EngineTestHelpers;
using static OpenGrind.Core.Tests.EngineGuardTests;

namespace OpenGrind.Core.Tests;

public class DirectQuestionTests
{
    private readonly DirectQuestionSettings q = new();

    [Fact]
    public void TheRealInterviewsQuestionsAskTheInterviewer()
    {
        // Each was said in the first recorded interview; the first was answered with [WAIT].
        foreach (var phase in new[] { Phase.Approach, Phase.Coding, Phase.Testing })
        {
            Assert.True(q.AsksTheInterviewer("What do you think?", phase));
            Assert.True(q.AsksTheInterviewer("Yeah, what do you think?", phase));
            Assert.True(q.AsksTheInterviewer("Hello, are you there?", phase));
            Assert.True(q.AsksTheInterviewer("Does that se cut uh seem right to you?", phase));
            Assert.True(q.AsksTheInterviewer("What do you mean? Can you clarify? What do you mean by return for a single day?", phase));
        }
        // Its statements don't.
        foreach (var text in new[]
        {
            "Just one teacher value.", "And teacher value. Yeah.", "Time complexity and space complexity is of one.",
            "No extra space used.", "I covered max profit X goes to zero. Uh and then first integer will be",
            "and then uh down max properly yep this should work",
        })
        {
            Assert.False(q.AsksTheInterviewer(text, Phase.Approach), text);
            Assert.False(q.AsksTheInterviewer(text, Phase.Coding), text);
        }
    }

    [Fact]
    public void PermissionAndRequestsCountWithoutAQuestionMark()
    {
        foreach (var text in new[]
        {
            "Can I use a hash map", "Okay, so should I start coding?", "Is it okay if I use extra space",
            "Could you repeat the constraints", "Do you want me to run the tests?", "Hello?", "Hello.",
            "I think that's it, what do you think", "Am I on the right track?", "Is that right?",
        })
        {
            Assert.True(q.AsksTheInterviewer(text, Phase.Coding), text);
        }
    }

    [Fact]
    public void QuestionsTheyAskThemselvesDontCount()
    {
        // Thinking aloud while coding or tracing: only the forms above count.
        foreach (var text in new[]
        {
            "What do I need here?", "So what's the minimum so far?", "Is this i or i minus one?",
            "How do I get the max?", "Okay, so that's O of n, right?", "Why is this failing?",
        })
        {
            Assert.False(q.AsksTheInterviewer(text, Phase.Coding), text);
            Assert.False(q.AsksTheInterviewer(text, Phase.Testing), text);
        }
        // In discussion a question is for the interviewer, unless it's about their own next step.
        Assert.True(q.AsksTheInterviewer("Can the prices be negative?", Phase.Clarify));
        Assert.True(q.AsksTheInterviewer("Okay, so that's O of n, right?", Phase.Approach));
        Assert.True(q.AsksTheInterviewer("What am I supposed to return for an empty list?", Phase.Clarify));
        Assert.True(q.AsksTheInterviewer("What should I return for an empty list?", Phase.Clarify));
        foreach (var text in new[]
        {
            "What do I do with the minimum?", "Where was I?", "What else?", "Hmm, what's next?",
            "How can I do better?",
        })
        {
            Assert.False(q.AsksTheInterviewer(text, Phase.Approach), text);
        }
    }

    [Fact]
    public void OnlyTheLastSentenceCounts()
    {
        // Answered or abandoned: no answer is owed.
        Assert.False(q.AsksTheInterviewer("Should I use a map? No, a variable is enough.", Phase.Coding));
        Assert.False(q.AsksTheInterviewer("Is that right? Yeah, it is.", Phase.Approach));
        // A trailing hesitation isn't an answer.
        Assert.True(q.AsksTheInterviewer("Does that make sense? Um.", Phase.Coding));
        Assert.False(q.AsksTheInterviewer("Okay.", Phase.Approach));
        Assert.False(q.AsksTheInterviewer("", Phase.Approach));
        // "Sounds good." and "That makes sense." acknowledge; they don't ask.
        Assert.False(q.AsksTheInterviewer("Okay, sounds good.", Phase.Approach));
        Assert.False(q.AsksTheInterviewer("That makes sense.", Phase.Approach));
    }
}

public class EngineDirectQuestionTests
{
    private const string Answer = "Before that, what does your loop do as the list gets longer?";

    /// The first recorded interview, engine clock 227–246, replayed through the engine as its
    /// ears heard it, with a talker that answers `[WAIT]` unless directed to answer (as the real one
    /// did three times). The two statements stay unanswered; "What do you think?" gets an answer.
    [Fact]
    public async Task AWaitToWhatDoYouThinkIsAskedAgainForAnAnswer()
    {
        var directive = new Directive.AnswerDirectQuestion().Text;
        var h = new Harness(talkerFallback: request =>
            StateText(request).Contains(directive) ? ScriptedChatModel.Reply.Text(Answer) : ScriptedChatModel.Reply.Text("[WAIT]"));
        await h.StartThroughIntro();
        await Fakes.Eventually(async () => await h.Read(e => e.Utterance) is null);
        await h.Engine.Actor.Run(() => h.Engine.SetPhase(Phase.Approach, reason: "replay"));
        await h.ReplaySpeech(RecordedInterview1.WaitedQuestion);
        await h.Advance(1);
        // The whole line, not its transcript entry: the entry shows the sentence the moment its "?"
        // arrives, and the reply's record is logged when the stream ends.
        await h.SpokenLine(2);
        Assert.Equal(Answer, (await InterviewerLines(h)).LastOrDefault());

        var candidate = (await h.Snapshot()).Transcript.Where(e => e.Speaker == Speaker.Candidate).Select(e => e.Text).ToList();
        Assert.Equal(["Just one teacher value.", "And teacher value. Yeah.", "What do you think?"], candidate);
        var asked = h.TalkerRequests.Where(r => StateText(r).Contains(directive)).ToList();
        Assert.Single(asked);
        Assert.Equal("What do you think?", LastUserBlocks(asked[0]).LastOrDefault());
        Assert.Equal([[ControlTag.Wait], [ControlTag.Wait], []], h.ReplyRecords.Skip(1).Select(r => r.Tags).ToList());
        Assert.Contains(GuardNotes(h), n => n.Contains("(\"What do you think?\"): asked again"));
    }

    [Fact]
    public async Task ARhetoricalQuestionWhileCodingIsLeftToWait()
    {
        var h = new Harness(mode: IOMode.Text, settings: QuietSettings());
        await h.StartThroughIntro();
        await h.ReachCoding();
        var before = h.Talker.RequestCount;
        await h.Typed("Okay, so what do I need here?", "[WAIT]");
        Assert.Equal(before + 1, h.Talker.RequestCount);
        Assert.Equal([ControlTag.Wait], h.ReplyRecords.LastOrDefault()?.Tags);
    }

    [Fact]
    public async Task AQuestionIsAskedAgainOnceAndASecondWaitStands()
    {
        var h = new Harness(mode: IOMode.Text, settings: QuietSettings());
        await h.StartThroughIntro();
        await h.ReachCoding();
        var before = h.Talker.RequestCount;
        await h.Typed("Can I use a long for the profit?", "[WAIT]", "[WAIT]");
        Assert.Equal(before + 2, h.Talker.RequestCount);
        Assert.Contains(new Directive.AnswerDirectQuestion().Text, StateText(h.TalkerRequests[^1]));
        Assert.Equal("Okay, go ahead.", (await InterviewerLines(h)).LastOrDefault()); // nothing new was said

        // Asking for time to think may be answered with [WAIT].
        var again = h.Talker.RequestCount;
        await h.Typed("Can I take a minute to think?", "[WAIT]");
        Assert.Equal(again + 1, h.Talker.RequestCount);
    }

    [Fact]
    public async Task ADesignQuestionWaitedTwiceGetsTheStockAnswer()
    {
        var h = new Harness(mode: IOMode.Text, settings: QuietSettings(), dossier: Fixtures.DesignDossier);
        await h.StartThroughIntro();
        await h.Typed("Do you want me to size the budget, or go through how the list is built?", "[WAIT]", "[WAIT]");
        Assert.Equal(InterviewEngine.DirectQuestionFallback, (await InterviewerLines(h)).LastOrDefault()); // not left in silence
    }

    [Fact]
    public async Task ATypedQuestionGetsItsAnswer()
    {
        var h = new Harness(mode: IOMode.Text, settings: QuietSettings());
        await h.StartThroughIntro();
        await h.Typed("Should I handle an empty list?", "[WAIT]", "Yes, return zero.");
        Assert.Equal("Yes, return zero.", (await InterviewerLines(h)).LastOrDefault());
    }
}
