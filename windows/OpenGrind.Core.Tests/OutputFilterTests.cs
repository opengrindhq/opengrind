using Verdict = OpenGrind.Core.OutputFilter.Verdict;
using DropReason = OpenGrind.Core.OutputFilter.DropReason;
using Context = OpenGrind.Core.OutputFilter.Context;

namespace OpenGrind.Core.Tests;

public class OutputFilterTests
{
    private readonly OutputFilter filter = new(Fixtures.Dossier);
    private readonly Context approach = new(Phase.Approach);

    private static Verdict Drop(DropReason reason) => new Verdict.Drop(reason);
    private static Verdict Keep(string text) => new Verdict.Keep(text);

    private string? Clean(string s, Context? context = null) =>
        filter.Clean(s, context ?? approach) is Verdict.Keep keep ? keep.Text : null;

    // MARK: Formatting

    [Fact]
    public void StripsMarkdownAndBullets()
    {
        Assert.Equal("Okay, what's the complexity?", Clean("**Okay**, what's the _complexity_?"));
        Assert.Equal("Check the empty case.", Clean("- Check the empty case."));
        Assert.Equal("Then run it.", Clean("2) Then run it."));
        Assert.Equal("Next step", Clean("## Next step"));
        Assert.Equal("Look at seen on line 4.", Clean("Look at `seen` on line 4."));
        Assert.Equal("See the docs later.", Clean("See [the docs](https://example.com) later."));
    }

    [Fact]
    public void StripsMarkupButNotComparisons()
    {
        Assert.Equal("That is the hot key.", Clean("That is the hot key.</br>"));
        Assert.Equal("One shard holds it, not two.", Clean("One shard<br/>holds it, <b>not</b> two."));
        Assert.Equal("Is a < b when b > a?", Clean("Is a < b when b > a?"));
    }

    [Fact]
    public void KeepsCodeLikeTextIntact()
    {
        Assert.Equal("What is nums[left] when left is 0?", Clean("What is nums[left] when left is 0?"));
        Assert.Equal("What does max_profit hold?", Clean("What does max_profit hold?"));
        Assert.Equal("Is it n * m in the worst case?", Clean("Is it n * m in the worst case?"));
    }

    [Fact]
    public void DropsStageDirectionsAndEmoji()
    {
        Assert.Equal("Fair enough.", Clean("[laughs] Fair enough."));
        Assert.Equal("Thanks.", Clean("[Sam, still on the interview] Thanks."));
        Assert.Equal("Okay.", Clean("[Here, the read-only checks are done for now; no further tool work.] Okay."));   // a bracketed aside
        Assert.Equal("Say it goes big.", Clean("[Hysteresis fits, but where does it leave the posts?] Say it goes big."));
        // a list in brackets stays
        Assert.Equal("Return [apple, banana, cherry, date] sorted.", Clean("Return [apple, banana, cherry, date] sorted."));
        Assert.Equal("Nice try", Clean("Nice try 😀"));
    }

    [Fact]
    public void DropsEmptySentences()
    {
        Assert.Equal(Drop(DropReason.Empty), filter.Clean("  ** ", approach));
        Assert.Equal(Drop(DropReason.Empty), filter.Clean("...", approach));
    }

    // MARK: Praise

    [Theory]
    [InlineData("Great question!")]
    [InlineData("Excellent.")]
    [InlineData("Awesome!")]
    [InlineData("That's a great question.")]
    [InlineData("Perfect.")]
    [InlineData("Nice job!")]
    public void DropsBarePraise(string line)
    {
        Assert.Equal(Drop(DropReason.Praise), filter.Clean(line, approach));
    }

    [Fact]
    public void RemovesLeadingPraiseAndKeepsTheRest()
    {
        Assert.Equal("The list is never empty.", Clean("Great question, the list is never empty."));
        Assert.Equal("And what's the space cost?", Clean("Excellent, and what's the space cost?"));
        Assert.Equal("But what about duplicates?", Clean("That's an excellent point, but what about duplicates?"));
    }

    [Fact]
    public void AbsolutelyBecomesYes()
    {
        Assert.Equal("Yes.", Clean("Absolutely!"));
        Assert.Equal("Yes, it can be negative.", Clean("Absolutely, it can be negative."));
    }

    [Fact]
    public void DropsEmbeddedPraise()
    {
        Assert.Equal(Drop(DropReason.Praise), filter.Clean("You've done an excellent job so far.", approach));
        Assert.Equal(Drop(DropReason.Praise), filter.Clean("I love how you handled that.", approach));
    }

    [Fact]
    public void PlainAcknowledgementsSurvive()
    {
        foreach (var line in new[] { "Okay.", "Right.", "Mm-hm.", "Got it.", "Great, go ahead and code it.", "Good. What next?",
                     "Is it a perfect binary tree?", "Are you absolutely sure about the bound?" })
        {
            Assert.Equal(line, Clean(line));
        }
    }

    // MARK: Character and internals

    [Theory]
    [InlineData("As an AI, I can't say.")]
    [InlineData("I'm an AI interviewer.")]
    [InlineData("I'm just a language model.")]
    [InlineData("My notebook says you're close.")]
    [InlineData("The dossier lists two approaches.")]
    [InlineData("That's next on the playbook.")]
    [InlineData("You're on level two of the hint ladder.")]
    public void DropsCharacterBreaksAndInternalTerms(string line)
    {
        var verdict = filter.Clean(line, approach);
        Assert.True(verdict == Drop(DropReason.AiIdentity) || verdict == Drop(DropReason.InternalTerm));
    }

    // MARK: Talking about the candidate instead of to them

    /// The raw reply of the first recorded interview (Claude Haiku talker), all of which was spoken.
    internal const string PlannedReply = "The candidate stopped partway through the 1, 5, 3, 6 example, so the next thing to do is help them finish the trade-by-trade sum, not judge it. Ask what total they get from those two trades and whether one trade can earn that much.\n\nAsk: Okay. What total do you get from those two trades, and can a single trade earn that much on 1, 5, 3, 6?";
    internal const string PlannedLine = "Okay. What total do you get from those two trades, and can a single trade earn that much on 1, 5, 3, 6?";

    [Fact]
    public void PlanningBeforeASpeechLabelIsNotSaid()
    {
        var testing = new Context(Phase.Testing);
        Assert.Equal(PlannedLine, filter.Filter(PlannedReply, testing));
        // Streamed sentence by sentence, the narration and the instruction are dropped the same way.
        var segmenter = new SentenceSegmenter();
        var s = filter.NewSession(testing);
        var sentences = segmenter.Feed(PlannedReply);
        sentences.AddRange(segmenter.Finish());
        foreach (var sentence in sentences) _ = s.Process(sentence);
        Assert.Equal(PlannedLine, string.Join(" ", s.Kept));
        Assert.Equal([DropReason.Narration, DropReason.Narration], s.Dropped);
    }

    [Fact]
    public void OnlyTheTextAfterTheLastLabelIsSaid()
    {
        Assert.Equal("What's the time complexity?", Clean("Interviewer: What's the time complexity?"));
        Assert.Equal("Yes, it can be negative.", Clean("Answer: yes, it can be negative."));
        Assert.Equal("The live day slides.", Clean("Beat to say: the live day slides."));
        Assert.Equal("What would you check first?", filter.Filter("Say: Take your time.\nAsk: What would you check first?", approach));
    }

    [Theory]
    [InlineData("The candidate seems stuck on the trace.")]
    [InlineData("Let the candidate's loop finish.")]
    [InlineData("Help them finish the sum.")]
    [InlineData("Ask them to trace the second example.")]
    [InlineData("Ask what total they get from those two trades.")]
    [InlineData("So the next thing to do is a hint about the order.")]
    [InlineData("Remind her that the list can be empty.")]
    [InlineData("They misread one thing: watching twice counts as two views.")]
    public void DropsNarrationAndInstructions(string line)
    {
        Assert.Equal(Drop(DropReason.Narration), filter.Clean(line, approach));
    }

    /// The interviewer says "you" to the candidate; "they" and imperatives are fine with it, and
    /// "them" is often values.
    [Fact]
    public void LinesToTheCandidateStay()
    {
        foreach (var line in new[] { "Ask yourself what happens when the array is empty.", "Tell me what they add up to.",
                     "Many candidates forget the empty case.", "Push them onto the heap first.", "Let's see what they sum to.",
                     "What's the next thing you'd do?", "Help me understand why that works.", "Can you ask what they mean by k?",
                     "They want yesterday's top 100, midnight to midnight." })
        {
            Assert.Equal(line, Clean(line));
        }
    }

    [Fact]
    public void ASentenceAboutTheHiddenNotesIsDropped()
    {
        Assert.Equal(Drop(DropReason.InternalTerm), filter.Clean("The notes don't set a minimum watch time.", approach));
        Assert.NotNull(Clean("I'll put that in the notes column."));
    }

    [Fact]
    public void AReplyToTheirTurnDropsTheyOpeningAboutThem()
    {
        var replying = new Context(Phase.Approach) { LastCandidateTurn = "We're almost out of time, so I'll stop there." };
        Assert.Equal(Drop(DropReason.Narration), filter.Clean("They're stopping, and they want the viral part to write down.", replying));
        Assert.NotNull(Clean("They want yesterday's top 100, midnight to midnight."));   // a lesson's own stretch tells a story's people
        Assert.NotNull(Clean("They want you to keep a running count.", replying));   // said to them
    }

    [Fact]
    public void NarrationAloneFallsBack()
    {
        var s = filter.NewSession(approach);
        _ = s.Process("The candidate is still thinking.");
        Assert.Equal("What would you try next?", s.Finish());
    }

    /// A lesson's reply filtered to nothing falls back to a teacher's line, never the interview's.
    [Fact]
    public void ALessonFallsBackToATeachersLine()
    {
        var context = approach with { Phase = Phase.Clarify, Teaching = true };
        var s = filter.NewSession(context);
        _ = s.Process("The candidate is still thinking.");
        var line = s.Finish();
        Assert.NotNull(line);
        Assert.Contains(line, OutputFilter.LessonFallbackLines);
        Assert.NotEqual("Any other questions before you start?", line);
    }

    // MARK: Leaks

    [Fact]
    public void NeverRevealPhrasesUnlockAtTheirHintLevel()
    {
        var line = "Could you keep the values in a hash set?";
        Assert.Equal(2, new OutputFilter(Fixtures.Dossier).LockedPhrases.First(p => p.Phrase == "hash set").UnlockLevel);
        Assert.Equal(Drop(DropReason.Leak), filter.Clean(line, new Context(Phase.Approach, hintLevelReached: 1)));
        Assert.Equal(line, Clean(line, new Context(Phase.Approach, hintLevelReached: 2)));
    }

    [Fact]
    public void PhraseInNoHintStaysLockedUntilTheCandidateSaysIt()
    {
        var line = "Look up the partner value.";
        Assert.Equal(Drop(DropReason.Leak), filter.Clean(line, new Context(Phase.Coding, hintLevelReached: 3)));
        var said = new Context(Phase.Coding, hintLevelReached: 0, candidateText: "maybe I find the partner-value directly");
        Assert.Equal(line, Clean(line, said));
    }

    [Fact]
    public void LeakMatchingIgnoresHyphensCaseAndPlurals()
    {
        Assert.Equal(Drop(DropReason.Leak), filter.Clean("Two Hash-Sets would work.", approach));
        Assert.True(filter.Leaks("Use hash sets.", approach));
        Assert.False(filter.Leaks("Use a rehash setting.", approach));
    }

    [Fact]
    public void WrapUpLiftsTheLock()
    {
        Assert.Equal("The trick was a hash set.", Clean("The trick was a hash set.", new Context(Phase.WrapUp)));
    }

    // MARK: Leaks: how a phrase is read (LeakWords)

    /// A filter over the given phrases, each unlocked by no hint.
    private static OutputFilter Locking(string[] phrases) => new(phrases, []);

    /// The voice says `MinPriorityQueue` as "min priority queue"; the check used to read it as one word.
    [Fact]
    public void IdentifiersAreReadAsTheVoiceSaysThem()
    {
        var f = Locking(["priority queue", "min-heap"]);
        Assert.True(f.Leaks("JavaScript has MinPriorityQueue preloaded.", approach));
        Assert.True(f.Leaks("You could use a MinHeap there.", approach));
        Assert.True(f.Leaks("In C++ that's a priority_queue.", approach));
        // The candidate's identifiers count as their words.
        var typed = new Context(Phase.Coding, candidateText: "PriorityQueue<Integer> minHeap = new PriorityQueue<>();");
        Assert.False(f.Leaks("So the priority queue holds k values, a min-heap.", typed));
    }

    /// Coin Change locked "dynamic programming" and "shortest path" while "DP", "memoize" and
    /// "BFS" got through (review finding coin-change-dp-memo-bfs-unlocked).
    [Fact]
    public void AbbreviationsAndSpellingsMeetTheirPhrase()
    {
        var f = Locking(["dynamic programming", "breadth first", "memoize", "prefix max"]);
        foreach (var line in new[] { "This looks like a DP problem.", "What about BFS over the amounts?",
                     "Have you thought about a breadth-first search?", "Could you memoise the remainders?",
                     "What about memoization?", "Try memoizing it.", "Keep a memo of each amount.",
                     "Could you precompute the prefix maxima?", "Build a prefix maximum array." })
        {
            Assert.True(f.Leaks(line, approach), line);
        }
        // The candidate's short form unlocks the long one, and their `dp` array counts.
        Assert.False(f.Leaks("Dynamic programming works.", new Context(Phase.Approach, candidateText: "I'd use DP")));
        Assert.False(f.Leaks("What does dp of i hold?", new Context(Phase.Coding, candidateText: "dp = [0] * (amount + 1)")));
    }

    /// The loop-order insight in its usual spoken forms (review finding cc2-loop-order-not-blocked).
    [Fact]
    public void InflectionsAndDeterminersDontHideAPhrase()
    {
        var f = Locking(["pointer at each end", "order of the loops", "swap the loops", "one coin at a time"]);
        foreach (var line in new[] { "Put pointers at each end.", "Does the order of your loops matter?", "What about the order of loops?",
                     "What happens if you're swapping the loops?", "Have you tried swapping your loops?",
                     "Settle 1 coin at a time." })
        {
            Assert.True(f.Leaks(line, approach), line);
        }
    }

    /// Ordinary words stay sayable: matching is on whole words, so a phrase never matches the
    /// start of a longer word, and folding never joins two everyday words.
    [Fact]
    public void OrdinaryWordsStillPass()
    {
        var f = Locking(["top k", "min-heap", "dynamic programming", "hash set", "memoize", "order of the loops"]);
        foreach (var line in new[] { "Is the top key unique?", "What's the minimum here?", "Use a rehash setting.", "What does memory cost?",
                     "Is it dynamic?", "The program never stops.", "Which heap would you use?", "Is the order of the values fixed?",
                     "Walk me through your loop.", "What's the top of the stack?", "Okay, what's the time complexity?" })
        {
            Assert.False(f.Leaks(line, approach), line);
        }
    }

    [Fact]
    public void FoldingMeetsAtOneBase()
    {
        Assert.Equal(Enumerable.Repeat("memoiz", 7), LeakWords.Of("memoize memoise memoised memoizing memoization memoisation memos"));
        Assert.Equal(Enumerable.Repeat("swap", 4), LeakWords.Of("swap swaps swapped swapping"));
        Assert.Equal(Enumerable.Repeat("mov", 4), LeakWords.Of("move moves moved moving"));
        Assert.Equal(["query", "query"], LeakWords.Of("query queries"));
        Assert.Equal(["kadan", "maximum"], LeakWords.Of("Kadane's maxes"));
        Assert.Equal(["string", "thing", "need", "class", "plus", "axis"], LeakWords.Of("string thing need class plus axis"));
        Assert.Equal(["k", "th", "largest"], LeakWords.Of("k-th largest"));
    }

    // MARK: Leaks: the candidate's code

    /// The untouched starter isn't something the candidate said (agent note 2a): a ListNode
    /// starter's "Definition for singly-linked list." unlocked "linked list".
    [Fact]
    public void StarterLinesAreNotTheCandidatesWords()
    {
        var starter = "# Definition for singly-linked list.\n# class ListNode:\n#     def __init__(self, val=0, next=None):\n\ndef reverse_list(head):\n    pass\n";
        var code = starter.Replace("    pass\n", "    # walk the linked list once\n    prev = None\n");
        var own = OutputFilter.OwnCode(code, starter);
        Assert.Equal("# walk the linked list once\nprev = None", own);
        // With an empty starter every line is theirs: no line is read as a comment in any language.
        Assert.Equal(6, OutputFilter.OwnCode(code, "").Split('\n', StringSplitOptions.RemoveEmptyEntries).Length);
        var f = Locking(["linked list"]);
        Assert.False(f.Leaks("A linked list?", new Context(Phase.Coding, candidateText: starter)));
        Assert.True(f.Leaks("A linked list?", new Context(Phase.Coding, candidateText: OutputFilter.OwnCode(starter, starter))));
        Assert.False(f.Leaks("A linked list?", new Context(Phase.Coding, candidateText: OutputFilter.OwnCode(starter, ""))));
    }

    // MARK: Session: caps and fallback

    [Fact]
    public void AStepOpeningIsAStretchOfItsOwnUnderTheLongCaps()
    {
        var s = filter.NewSession(approach);
        foreach (var line in new[] { "One.", "Two.", "Three." }) Assert.Equal(line, s.Process(line));
        Assert.Null(s.Process("Four."));
        s.StartStretch(true);
        foreach (var line in new[] { "Five.", "Six.", "Seven.", "Eight." }) Assert.Equal(line, s.Process(line));
        Assert.Equal([DropReason.LengthCap], s.Dropped);
    }

    [Fact]
    public void CapsSentencesAndWords()
    {
        var s = filter.NewSession(approach);
        Assert.Equal("One.", s.Process("One."));
        Assert.Equal("Two.", s.Process("Two."));
        Assert.Equal("Three.", s.Process("Three."));
        Assert.Null(s.Process("Four."));
        Assert.Equal([DropReason.LengthCap], s.Dropped);
    }

    [Fact]
    public void WordCapDropsTheSentenceThatWouldExceedIt()
    {
        var s = filter.NewSession(approach);
        var forty = string.Join(" ", Enumerable.Repeat("word", 40)) + ".";
        Assert.NotNull(s.Process(forty));
        Assert.Null(s.Process(forty));
        Assert.Null(s.Process("Short."));
    }

    [Fact]
    public void ASocraticReplyIsCutAtFourSentencesAndKeepsItsClosingQuestion()
    {
        var settings = new OutputFilter.Settings(maxSentences: 4, maxWords: 60) { KeepsClosingQuestion = true };
        var s = new OutputFilter(Fixtures.Dossier, settings).NewSession(approach);
        foreach (var sentence in new[] { "One.", "Two.", "Three.", "Four." }) Assert.Equal(sentence, s.Process(sentence));
        Assert.Null(s.Process("Five."));   // an explanation past the cut
        Assert.Null(s.Process("Say a node dies."));   // held for the question
        // its question is still asked, with the sentence just before it that sets it up
        Assert.Equal("Say a node dies. So which one fits here?", s.Process("So which one fits here?"));
        Assert.Null(s.Process("Six?"));   // and nothing after it
        var words = new OutputFilter(Fixtures.Dossier, settings).NewSession(approach);
        var forty = string.Join(" ", Enumerable.Repeat("word", 40)) + ".";
        Assert.True(words.Process(forty) is not null && words.Process(forty) is null);
        Assert.NotNull(words.Process("What would you keep?"));   // past the word cut too
        var longOne = new OutputFilter(Fixtures.Dossier, settings).NewSession(approach);
        foreach (var sentence in new[] { "One.", "Two.", "Three.", "Four." }) longOne.Process(sentence);
        Assert.Null(longOne.Process(string.Join(" ", Enumerable.Repeat("word", 26)) + "?"));   // a long question is no closing one
        var plain = filter.NewSession(approach);
        foreach (var sentence in new[] { "One.", "Two.", "Three." }) plain.Process(sentence);
        Assert.Null(plain.Process("Which?"));   // off, a question past the cap goes like any sentence
    }

    [Fact]
    public void FirstSentenceSurvivesTheWordCap()
    {
        var s = filter.NewSession(approach);
        var longLine = string.Join(" ", Enumerable.Repeat("word", 80)) + ".";
        Assert.NotNull(s.Process(longLine));
    }

    [Fact]
    public void IntroAllowsALongerTurn()
    {
        var s = filter.NewSession(new Context(Phase.Intro));
        for (var i = 1; i <= 6; i++) Assert.NotNull(s.Process($"Sentence {i}."));
    }

    [Fact]
    public void AnOpeningWithCapsOfItsOwnKeepsThem()
    {
        var settings = new EngineSettings();
        settings.AdaptForLearning();
        settings.AdaptForSteps();
        var s = new OutputFilter(Fixtures.Dossier, settings.OutputFilter).NewSession(new Context(Phase.Intro));
        s.StartStretch(true);
        for (var i = 1; i <= 10; i++) Assert.NotNull(s.Process($"Sentence {i}."));   // the whole question
        Assert.Null(s.Process("Eleven."));
        var later = new OutputFilter(Fixtures.Dossier, settings.OutputFilter).NewSession(approach);
        later.StartStretch(true);
        for (var i = 1; i <= 5; i++) later.Process($"Sentence {i}.");
        Assert.Null(later.Process("Six."));   // a step's opening keeps the long form
    }

    [Fact]
    public void FallbackWhenEverythingWasFilteredOut()
    {
        var s = filter.NewSession(approach);
        _ = s.Process("Great question!");
        _ = s.Process("Use a hash set.");
        Assert.Equal("What would you try next?", s.Finish());
        Assert.Equal(["What would you try next?"], s.Kept);
    }

    [Fact]
    public void NoFallbackForAnEmptyReply()
    {
        var s = filter.NewSession(approach);
        Assert.Null(s.Finish());
    }

    [Fact]
    public void WholeReplyFilter()
    {
        var reply = "Great question! The list is never empty. As an AI I know the answer. What would you check first?";
        Assert.Equal("The list is never empty. What would you check first?", filter.Filter(reply, approach));
    }

    // MARK: A Codebase voice keeps its hands off

    /// A small model told the candidate what to run, what to open and what to take next, said its own doubt aloud, and once said the
    /// candidate's answer back as its own line, in the simulated Codebase interviews of 19 Nov. The prompt forbids all of it.
    private static (OutputFilter Filter, Context Context) Codebase(string turn = "")
    {
        var settings = new OutputFilter.Settings { HoldsHands = true };
        var context = new Context(Phase.Coding) { LastCandidateTurn = turn };
        return (new OutputFilter(Fixtures.Dossier, settings), context);
    }

    [Fact]
    public void ACodebaseVoiceDropsWhatTellsThemWhatToDo()
    {
        var (f, c) = Codebase();
        foreach (var told in new[] {
            "Run the examples now and tell me what you expect to see.", "Open sheet.py and point me to the lines.",
            "Okay. Run it and tell me what you expect.", "Go ahead and run it.",
            "Build a single diamond and tell me what it says.", "I'm not sure how that reply fits, so I'll stay out of this part.",
            "Ask a probe you haven't asked yet, then we'll close.",
        })
        {
            Assert.True(Drop(DropReason.Directing) == f.Clean(told, c), told);
        }
    }

    [Fact]
    public void ACodebaseVoiceDropsAnAnnouncementOfItsNextQuestion()
    {
        var (f, c) = Codebase();
        foreach (var told in new[] { "Probe time.", "Okay, probe time.", "Next question.", "One more question.", "Quick question.", "Time for a question.",
                     "Let me ask you something.", "Here's my next question.", "Follow-up time!" })
        {
            Assert.True(Drop(DropReason.Directing) == f.Clean(told, c), told);
        }
        foreach (var kept in new[] { "Probe time: what grows with n?", "Next question: what happens with a cycle?", "What is the question the cache answers?",
                     "One more thing: does it ever return early?", "Let me ask you about the cache: what does it hold?",
                     "Which question does that test answer?", "Quick check on the cache: what is stored?" })
        {
            Assert.True(Keep(kept) == f.Clean(kept, c), kept);
        }
    }

    [Fact]
    public void ACodebaseVoiceKeepsWhatAsks()
    {
        var (f, c) = Codebase();
        foreach (var kept in new[] {
            "Running that on the empty list, what would you see?", "Runtime on a big trace: what grows?",
            "Opening that file, what did you notice?", "Run me through what you changed.", "Run through it once for me.",
            "Open-ended question: why?", "Take this case: two spans start together. Which wins?", "Start by telling me what you expect.",
            "Take the next part and have a read.", "The next part is up on your screen. Take a read of it.",
            "Before you run it, walk me through what this does.", "Walk me through what the new set does.", "Have a read of it.",
            "What do you expect the examples to show?", "Talk me through where you are.", "Which lines tell you that?",
        })
        {
            Assert.True(Keep(kept) == f.Clean(kept, c), kept);
        }
    }

    [Fact]
    public void ACodebaseVoiceKeepsTheQuestionAndLosesTheNotesLabel()
    {
        var (f, c) = Codebase();
        Assert.Equal(Keep("What happens to a formula with a few thousand open brackets?"),
            f.Clean("Ask about the parser: what happens to a formula with a few thousand open brackets?", c));
        Assert.Equal(Keep("Ask me anything you like about the brief."), f.Clean("Ask me anything you like about the brief.", c));
        Assert.Equal(Keep("What happens at the edge of a range?"), f.Clean("Ask about sheet.py: what happens at the edge of a range?", c));
        // A file name keeps its lower case.
        Assert.Equal(Keep("tally.py holds the count. What does it start at?"), f.Clean("tally.py holds the count. What does it start at?", c));
    }

    [Fact]
    public void ACodebaseVoiceKeepsItsIntro()
    {
        var (f, _) = Codebase();
        var intro = new Context(Phase.Intro);
        Assert.NotEqual(Drop(DropReason.Directing), f.Clean("Take the first part on your screen and have a read.", intro));
    }

    [Fact]
    public void ACodebaseVoiceDropsTheCandidatesTurnSaidBack()
    {
        var turn = "No, a second call costs the same as the first. Slowest loops over every trace and nothing is cached or kept between calls.";
        var (f, c) = Codebase(turn);
        Assert.Equal(Drop(DropReason.Directing), f.Clean("The second call costs the same as the first, since nothing is cached between calls.", c));
        Assert.NotEqual(Drop(DropReason.Directing), f.Clean("Which line makes it cost the same as the first?", c)); // a question is never an echo
        Assert.NotEqual(Drop(DropReason.Directing), f.Clean("What would you keep between calls?", c));
        var (g, d) = Codebase("Honestly, I haven't tested that. The assistant said the parser recurses once per bracket.");
        Assert.Equal(Drop(DropReason.Directing), g.Clean("Honestly, I haven't tried it.", d));
        Assert.NotEqual(Drop(DropReason.Directing), g.Clean("Okay. The parser is the next part.", d)); // short and new is kept
    }

    /// A simulated help session (19 Nov): the teacher said a learner's answer back, in the learner's own voice. Help's teacher
    /// may still say "run it", so it has the echo rule alone.
    [Fact]
    public void ACodebaseHelpTeacherDropsTheLearnersTurnSaidBackButMayTellThemToRun()
    {
        var settings = new OutputFilter.Settings { DropsEchoes = true };
        var context = new Context(Phase.Coding)
        {
            LastCandidateTurn = "Answering your question: I'd walk the readers from A1 with a stack and a set of cells already seen. "
                + "B1 and C1 go in first. When I reach D1 through B1, I add it and mark it seen, so C1 leading to D1 again is stopped.",
        };
        var f = new OutputFilter(Fixtures.Dossier, settings);
        Assert.Equal(Drop(DropReason.Directing),
            f.Clean("I'd walk the readers from A1 with a stack and a set of cells already seen. B1 and C1 go in first.", context));
        Assert.NotEqual(Drop(DropReason.Directing), f.Clean("Run it and tell me which of the four moved.", context));
        Assert.NotEqual(Drop(DropReason.Directing), f.Clean("What does the set do when C1 leads to D1 again?", context));
    }

    [Fact]
    public void OtherRoomsKeepTheirImperatives()
    {
        Assert.Equal("Run it and tell me what you see.", Clean("Run it and tell me what you see."));
    }

    [Fact]
    public void OnlyACodebaseInterviewHoldsItsHands()
    {
        var codebase = CodebaseInterviewTests.Dossier;
        Assert.True(InterviewEngine.HoldsHands(new InterviewConfig(codebase, durationMinutes: 60, mode: IOMode.Text, strictness: Strictness.Standard)));
        Assert.False(InterviewEngine.HoldsHands(new InterviewConfig(Fixtures.Dossier, durationMinutes: 45, mode: IOMode.Text, strictness: Strictness.Standard)),
            "another interview's interviewer may say run it");
        var learn = new InterviewConfig(codebase, durationMinutes: 60, mode: IOMode.Text, strictness: Strictness.Standard);
        learn.Purpose = SessionPurpose.Learn;
        Assert.False(InterviewEngine.HoldsHands(learn));
        learn.Purpose = SessionPurpose.Help;
        Assert.False(InterviewEngine.HoldsHands(learn), "Codebase help is not a Codebase interview");
    }
}
