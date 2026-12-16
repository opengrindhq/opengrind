using Output = OpenGrind.Core.TalkerReplyParser.Output;

namespace OpenGrind.Core.Tests;

public class TalkerReplyParserTests
{
    private static Output Tag(ControlTag tag) => new Output.Tag(tag);
    private static Output Sentence(string text) => new Output.Sentence(text);
    private static Output Stray(string text) => new Output.StrayTag(text);
    private static Output LateEnd(string text) => new Output.LateEnd(text);

    private static List<Output> Parse(IEnumerable<string> deltas)
    {
        var p = new TalkerReplyParser();
        var output = deltas.SelectMany(p.Feed).ToList();
        output.AddRange(p.Finish());
        return output;
    }

    private static List<Output> Parse(string text, int pieceSize = 2)
    {
        var chars = Characters.Of(text);
        var pieces = new List<string>();
        for (var i = 0; i < chars.Count; i += pieceSize) pieces.Add(string.Concat(chars.Skip(i).Take(pieceSize)));
        return Parse(pieces);
    }

    [Fact]
    public void LeadingTagThenSentences()
    {
        Assert.Equal([Tag(ControlTag.ToCoding), Sentence("Sounds good."), Sentence("Go ahead and code it.")],
            Parse("[TO_CODING] Sounds good. Go ahead and code it."));
    }

    [Fact]
    public void WaitAlone()
    {
        Assert.Equal([Tag(ControlTag.Wait)], Parse("[WAIT]"));
        Assert.Equal([Tag(ControlTag.Wait)], Parse(["  [WA", "IT]"]));
    }

    public static TheoryData<ControlTag> AllTags => new(RawEnum.AllCases<ControlTag>());

    [Theory]
    [MemberData(nameof(AllTags))]
    public void EveryTagIsRecognisedSplitAcrossDeltas(ControlTag tag)
    {
        Assert.Equal([Tag(tag), Sentence("Okay.")], Parse(tag.Literal + " Okay.", pieceSize: 1));
    }

    /// Only a tag at the very start is the reply's tag; a late one is a stray: reported for
    /// the log, never spoken, never acted on.
    [Fact]
    public void LateTagIsAStrayAndNeverSpoken()
    {
        Assert.Equal([Sentence("Okay, go ahead."), Stray("[TO_CODING]")], Parse("Okay, go ahead. [TO_CODING]"));
        Assert.Equal([Tag(ControlTag.ToCoding), Stray("[WAIT]"), Sentence("Go ahead.")], Parse("[TO_CODING] [WAIT] Go ahead."));
    }

    /// The 27-tag reply from the first local simulation, shortened.
    [Fact]
    public void DegenerateReplyKeepsItsSentencesAndLosesEveryTag()
    {
        var waits = string.Join(" ", Enumerable.Repeat("[WAIT]", 25));
        var reply = "Okay. What happens if no combination adds up? You return -1. [TO_CODING] Go ahead and write the code. "
            + waits + " [TO_CODING]";
        foreach (var pieceSize in new[] { 1, 3, 50 })
        {
            var output = Parse(reply, pieceSize);
            Assert.DoesNotContain(output, o => o is Output.Tag); // nothing at the start, so nothing honoured
            Assert.Equal(27, output.Count(o => o is Output.StrayTag));
            var spoken = output.OfType<Output.Sentence>().Select(s => s.Text).ToList();
            Assert.Equal(["Okay.", "What happens if no combination adds up?", "You return -1.", "Go ahead and write the code."], spoken);
        }
    }

    [Theory]
    [InlineData("[to coding] Okay.", ControlTag.ToCoding)]
    [InlineData("[TO-FOLLOW-UPS] Okay.", ControlTag.ToFollowUps)]
    [InlineData("[Wait]", ControlTag.Wait)]
    [InlineData("[ END ] Okay.", ControlTag.End)]
    [InlineData("[To_Wrap_Up] Okay.", ControlTag.ToWrapUp)]
    [InlineData("[NEED THINKER]", ControlTag.NeedThinker)]
    [InlineData("[WAIT — they're still thinking]", ControlTag.Wait)]
    [InlineData("[[WAIT]]", ControlTag.Wait)]
    public void MisspelledLeadingTagsAreHonoured(string reply, ControlTag tag)
    {
        var output = Parse(reply);
        Assert.Equal(Tag(tag), output.First());
        Assert.DoesNotContain(output, o => o is Output.Sentence s && (s.Text.Contains('[') || s.Text.Contains(']')));
    }

    [Fact]
    public void TagsGluedToWordsAreStrays()
    {
        Assert.Equal([Sentence("Okay."), Stray("[WAIT]")], Parse("Okay.[WAIT]"));
        Assert.Equal([Sentence("Sounds good"), Stray("[END]"), Sentence("Thanks.")], Parse("Sounds good[END] Thanks."));
    }

    /// 18 Nov: a talker wrote `[END]` after its goodbye seven times running. It is the one tag
    /// read from later in the reply, with its words kept.
    [Fact]
    public void AnEndAfterTheGoodbyeIsReadNotRemoved()
    {
        foreach (var pieceSize in new[] { 1, 3, 50 })
        {
            Assert.Equal([Sentence("Thanks for taking the time today."), Sentence("Good luck."), LateEnd("[END]")],
                Parse("Thanks for taking the time today. Good luck. [END]", pieceSize));
            Assert.Equal([Sentence("Thanks, you too."), Sentence("Good luck."), LateEnd("[END]")],
                Parse("Thanks, you too. Good luck.\n\n[END]", pieceSize));
            Assert.Equal([Sentence("Thanks, Sam."), Sentence("It is O(k log k)."), LateEnd("[END]"), Sentence("Good luck.")],
                Parse("Thanks, Sam. It is O(k log k). [END] Good luck.", pieceSize));
        }
        Assert.Equal([Sentence("Okay, bye"), LateEnd("[end]"), Sentence("and thanks.")], Parse("Okay, bye [end] and thanks."));
    }

    [Fact]
    public void OnlyAnEndIsReadFromLaterInTheReply()
    {
        Assert.Equal([Sentence("Okay."), Stray("[TO_WRAPUP]"), Sentence("Any questions?")], Parse("Okay. [TO_WRAPUP] Any questions?"));
        Assert.Equal([Sentence("Okay."), Stray("[ENDING]"), Sentence("Bye.")], Parse("Okay. [ENDING] Bye."));
        Assert.Equal([Tag(ControlTag.Wait), Sentence("Okay."), LateEnd("[END]")], Parse("[WAIT] Okay. [END]"));
    }

    [Fact]
    public void CodeIndexingIsNeverATag()
    {
        Assert.Equal([Sentence("What is in nums[end] there?")], Parse("What is in nums[end] there?"));
        Assert.Equal([Sentence("Why dp[MAX_N] and not dp[n]?")], Parse("Why dp[MAX_N] and not dp[n]?"));
        Assert.Equal([Sentence("Try [4, 6] with 7.")], Parse("Try [4, 6] with 7."));
    }

    [Fact]
    public void LabelsAndCapitalsInBracketsAreStrays()
    {
        Assert.Equal([Stray("[NOTE: ask about k]"), Sentence("What about k?")], Parse("[NOTE: ask about k] What about k?"));
        Assert.Equal([Sentence("Okay."), Stray("[PHASE: CODING]"), Sentence("Go ahead.")], Parse("Okay. [PHASE: CODING] Go ahead."));
    }

    [Fact]
    public void ATagCutOffByTheTokenLimitIsDropped()
    {
        Assert.Equal([Sentence("Go ahead."), Stray("[TO_COD")], Parse("Go ahead. [TO_COD"));
        Assert.Equal([Sentence("Try [1, 2")], Parse("Try [1, 2"));
    }

    [Fact]
    public void StageDirectionsAreDropped()
    {
        Assert.Equal([Sentence("Fair enough."), Sentence("What next?")], Parse("[laughs] Fair enough. What next?"));
    }

    [Fact]
    public void IndexingAndListsAreNotTags()
    {
        Assert.Equal([Sentence("Look at nums[i] there.")], Parse("Look at nums[i] there."));
        Assert.Equal([Sentence("Try [1, 2, 3] as input.")], Parse("Try [1, 2, 3] as input."));
    }

    [Fact]
    public void CodeFencesAreDropped()
    {
        var reply = "Here's a thought.\n```python\nfor i in range(n):\n    pass\n```\nWhat would that do?";
        Assert.Equal([Sentence("Here's a thought."), Sentence("What would that do?")], Parse(reply, pieceSize: 3));
    }

    [Fact]
    public void InlineBackticksPassThroughForTheFilter()
    {
        Assert.Equal([Sentence("What does `seen` hold?")], Parse("What does `seen` hold?"));
    }

    [Fact]
    public void UnknownCapitalsBracketIsAStrayNotSpeech()
    {
        Assert.Equal([Stray("[NOT_A_TAG]"), Sentence("fine.")], Parse("[NOT_A_TAG] fine."));
    }

    /// A model's note to itself can run to a sentence; it is never spoken, however it streams.
    [Fact]
    public void LongLabelsAndTagWordGroupsAreStrays()
    {
        var note = "[NOTE: the candidate hasn't described an approach yet, so don't move on]";
        foreach (var pieceSize in new[] { 1, 4, 100 })
        {
            Assert.Equal([Sentence("Okay."), Stray(note), Sentence("How would you start?")],
                Parse("Okay. " + note + " How would you start?", pieceSize));
        }
        Assert.Equal([Sentence("Okay."), Stray("[wait, they're still going]"), Sentence("Go on.")],
            Parse("Okay. [wait, they're still going] Go on."));
        // Not an exact tag, so not honoured even at the start.
        Assert.Equal([Stray("[to coding now]"), Sentence("Go ahead.")], Parse("[to coding now] Go ahead."));
        // Cut off by the token limit.
        Assert.Equal([Sentence("Go ahead."), Stray("[NOTE: they have the right idea and the clock is fine")],
            Parse("Go ahead. [NOTE: they have the right idea and the clock is fine"));
    }

    [Fact]
    public void OrdinaryBracketsStillPassThrough()
    {
        Assert.Equal([Sentence("Compare [left, right] with [0, n).")], Parse("Compare [left, right] with [0, n)."));
        Assert.Equal([Sentence("What does dp[amount - coin] hold?")], Parse("What does dp[amount - coin] hold?"));
    }

    [Fact]
    public void LooseTagNamesMatchOnLettersOnly()
    {
        Assert.Equal(ControlTag.ToFollowUps, ControlTag.Loose("to_follow_ups"));
        Assert.Equal(ControlTag.NeedThinker, ControlTag.Loose("Need-Thinker"));
        Assert.Null(ControlTag.Loose("waits"));
        Assert.Null(ControlTag.Loose("pause"));
    }

    // MARK: The step tag

    private static Output Step(int number) => new Output.Step(number);

    [Fact]
    public void AStepTagOpeningTheReplyIsReadWithItsNumber()
    {
        Assert.Equal([Step(4), Sentence("Now the cache."), Sentence("It sits in front.")], Parse("[STEP 4] Now the cache. It sits in front.", pieceSize: 1));
        Assert.Equal([Step(12), Sentence("Recap time.")], Parse("  [step: 12] Recap time."));
        Assert.Equal([Step(3), Sentence("Go.")], Parse(["[ST", "EP 3", "] Go."]));
    }

    [Fact]
    public void BoardTagsMayComeBeforeTheStepTag()
    {
        var output = Parse("[BOARD show diagram] [STEP 2] Here is the picture.");
        Assert.True(output.Contains(Step(2)) && output.Contains(Sentence("Here is the picture.")));
        Assert.True(output.IndexOf(Step(2)) < output.IndexOf(Sentence("Here is the picture.")));
    }

    [Fact]
    public void AStepTagLateInTheFirstSentenceStillOpensItsStep()
    {
        Assert.Equal([Sentence("Okay."), Step(2), Sentence("Next part.")], Parse("Okay. [STEP 2] Next part."));
        Assert.Equal([Sentence("Now one request through every box."), Step(9), Sentence("It starts at the edge.")],
            Parse("Now one request through every box. [step 9] It starts at the edge.", pieceSize: 1));
        Assert.Equal([Sentence("Now the cache"), Step(3), Sentence("in front.")], Parse("Now the cache [STEP 3] in front."));
    }

    [Fact]
    public void AStepTagAfterAFinishedSentenceFurtherOnOpensItsStep()
    {
        Assert.Equal([Sentence("Okay."), Sentence("Right."), Step(2), Sentence("Next part.")], Parse("Okay. Right. [STEP 2] Next part."));
        Assert.Equal([Sentence("Yes."), Sentence("It stays exact."), Sentence("Come back later."), Step(6), Sentence("Two lists here.")],
            Parse("Yes. It stays exact. Come back later. [STEP 6] [BOARD show merge] Two lists here.", pieceSize: 1).Where(o => o is not TalkerReplyParser.Output.Board).ToList());
    }

    [Fact]
    public void AStepTagInsideALaterSentenceOrASecondOneIsAStrayAndNeverSpoken()
    {
        var inside = Parse("Okay. Right. Now [STEP 2] the next part.");
        Assert.Contains(Stray("[STEP 2]"), inside);
        Assert.DoesNotContain(Step(2), inside);
        Assert.Equal([Step(1), Stray("[STEP 2]"), Sentence("Go.")], Parse("[STEP 1] [STEP 2] Go."));
        Assert.Equal([Step(1), Sentence("Go."), Stray("[STEP 2]"), Sentence("On.")], Parse("[STEP 1] Go. [STEP 2] On."));
    }

    [Fact]
    public void AStepTagCanSitBesideAControlTag()
    {
        Assert.Equal([Step(5), Tag(ControlTag.Wait)], Parse("[STEP 5] [WAIT]"));
        Assert.Equal([Step(5)], Parse("[STEP 5]"));
    }

    [Fact]
    public void AStrayMarkupTagIsNeverSpokenHoweverItIsSplit()
    {
        foreach (var pieceSize in new[] { 1, 2, 3, 5, 50 })
        {
            Assert.Equal([Sentence("It finds nothing."), Sentence("An empty list."), Stray("</you>")],
                Parse("It finds nothing. An empty list.</you>", pieceSize));
            Assert.Equal([Sentence("How many stops?"), Stray("</think>"), Sentence("Next one.")], Parse("How many stops?</think> Next one.", pieceSize));
            Assert.Equal([Stray("<think>"), Tag(ControlTag.Wait)], Parse("<think>[WAIT]", pieceSize));   // the control tag still opens the reply
            Assert.Equal([Stray("</think>"), Sentence("The car stops.")], Parse("The </think> car stops.", pieceSize));
            Assert.Equal([Sentence("The car stops."), Stray("</thi")], Parse("The car stops.</thi", pieceSize));   // cut by the token limit
            Assert.Equal([Sentence("The car stops."), Stray("</teacher_note>")], Parse("The car stops.</teacher_note>", pieceSize));
        }
    }

    [Fact]
    public void ComparisonsGenericsAndCodeAreNoMarkup()
    {
        string[] texts = ["Is a < b here?", "So a<b and c>d hold.", "Use a Map<K, V> here.", "A List<user> holds them.", "Close it with </div> there.",
            "Type `</think>` or `<user>` there.", "Is i <n at the end?", "It is x <", "Wrap it in <button> first."];
        foreach (var text in texts)
            foreach (var pieceSize in new[] { 1, 2, 50 }) Assert.Equal([Sentence(text)], Parse(text, pieceSize));
        Assert.Equal([Sentence("Look."), new TalkerReplyParser.Output.Board("BOARD note \"a < b\"", 0), Sentence("Here.")], Parse("Look. [BOARD note \"a < b\"] Here."));
    }

    [Fact]
    public void AStepWithoutANumberIsNoStep()
    {
        Assert.Null(TalkerReplyParser.StepNumber("STEP"));
        Assert.Null(TalkerReplyParser.StepNumber("STEP four"));
        Assert.Null(TalkerReplyParser.StepNumber("steps 2"));
        Assert.Equal(7, TalkerReplyParser.StepNumber("Step #7"));
    }
}
