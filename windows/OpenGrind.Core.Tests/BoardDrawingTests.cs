using O =OpenGrind.Core.TalkerReplyParser.Output;

namespace OpenGrind.Core.Tests;

// MARK: - The policy

public class BoardDrawingPolicyTests
{
    [Fact]
    public void StrictnessGivesThePolicy()
    {
        Assert.Equal(BoardDrawingPolicy.InputsWhenHelpful, BoardDrawingPolicy.Of(Strictness.Supportive));
        Assert.Equal(BoardDrawingPolicy.InputsWhenAsked, BoardDrawingPolicy.Of(Strictness.Standard));
        Assert.Equal(BoardDrawingPolicy.Off, BoardDrawingPolicy.Of(Strictness.Demanding));
        var config = new InterviewConfig(Fixtures.Dossier, strictness: Strictness.Demanding);
        Assert.Equal(BoardDrawingPolicy.Off, config.DrawingPolicy);
        config.BoardDrawing = BoardDrawingPolicy.Teaching;
        Assert.Equal(BoardDrawingPolicy.Teaching, config.DrawingPolicy);
    }

    [Fact]
    public void AskingForADrawing()
    {
        foreach (var text in new[] { "Could you draw it?", "Can you sketch the tree", "put it on the whiteboard please",
                                     "show me on the board", "Can you write it down?", "a diagram would help" })
            Assert.True(BoardDrawingPolicy.AsksForADrawing(text), text);
        foreach (var text in new[] { "I'd keep a dashboard of counts", "Let me think about it", "The keyboard is fine", "What's the onboarding", "so the sketch is a tiny summary per minute", "But the board says one sketch each, and I don't know what a sketch is", "I'll put that on the board under reports" })
            Assert.False(BoardDrawingPolicy.AsksForADrawing(text), text);
    }
}

// MARK: - Tags in a reply

public class BoardTagParserTests
{
    static List<O> Parse(string text, int pieceSize)
    {
        var p = new TalkerReplyParser();
        var output = new List<O>();
        var chars = Characters.Of(text);
        for (var i = 0; i < chars.Count; i += pieceSize)
            output.AddRange(p.Feed(string.Concat(chars.Skip(i).Take(pieceSize))));
        output.AddRange(p.Finish());
        return output;
    }

    /// The same outputs however the stream is cut.
    static List<O> Parse(string text)
    {
        var all = new[] { 1, 2, 3, 7, 50, 1000 }.Select(n => Parse(text, n)).ToList();
        foreach (var other in all.Skip(1)) Assert.Equal(all[0], other);
        return all[0];
    }

    [Fact]
    public void ATagBetweenSentencesGoesWithTheNextOne() =>
        Assert.Equal([new O.Sentence("Okay."), new O.Board("BOARD array 3 1 2"), new O.Sentence("Let's dry run it on this.")],
                     Parse("Okay. [BOARD array 3 1 2] Let's dry run it on this."));

    [Fact]
    public void ATagInsideASentenceGoesWithIt()
    {
        Assert.Equal([new O.Sentence("Okay."), new O.Board("BOARD array 3 1", At: 3), new O.Sentence("Try it on this array.")],
                     Parse("Okay. Try it on [BOARD array 3 1] this array."));
        Assert.Equal([new O.Board("BOARD array 3 1", At: 5), new O.Sentence("Try it on this array.")], Parse("Try it on this array [BOARD array 3 1]."));
        Assert.Equal([new O.Board("BOARD array 3 1", At: 5), new O.Sentence("Try it on this one:")], Parse("Try it on this one: [BOARD array 3 1]"));
    }

    /// A sentence cut at a clause break for length takes only the tags within its own words.
    [Fact]
    public void ALongSentenceCutForLengthKeepsEachTagWithItsPiece()
    {
        var first = string.Join(" ", Enumerable.Range(1, 10).Select(i => $"word{i}"));
        var second = string.Join(" ", Enumerable.Range(11, 30).Select(i => $"word{i}"));
        var output = Parse($"{first}, {second.Replace("word30", "[BOARD point 1] word30")} end.");
        var boards = output.OfType<O.Board>().Select(b => b.At).ToList();
        var sentences = output.OfType<O.Sentence>().Select(s => s.Text).ToList();
        Assert.Equal(2, sentences.Count);
        Assert.Equal([19], boards);
        Assert.Equal(1, output.FindIndex(o => o is O.Board));
    }

    [Fact]
    public void ATagAfterTheLastSentenceComesLast() =>
        Assert.Equal([new O.Sentence("Let's dry run it."), new O.Board("BOARD array 3 1")], Parse("Let's dry run it. [BOARD array 3 1]"));

    [Fact]
    public void BoardTagsDoNotTakeTheControlTagsPlace()
    {
        Assert.Equal([new O.Tag(ControlTag.ToTesting), new O.Board("BOARD array 3 1"), new O.Sentence("Walk me through this.")],
                     Parse("[BOARD array 3 1] [TO_TESTING] Walk me through this."));
        Assert.Equal([new O.Tag(ControlTag.ToTesting), new O.Board("BOARD array 3 1"), new O.Board("BOARD pointer 0 i"), new O.Sentence("Walk me through this.")],
                     Parse("[TO_TESTING] [BOARD array 3 1] [BOARD pointer 0 i] Walk me through this."));
    }

    [Fact]
    public void NestedBracketsAndLowerCase()
    {
        Assert.Equal([new O.Board("board array [9, 4, 6]"), new O.Sentence("What comes first?")], Parse("[board array [9, 4, 6]] What comes first?"));
        Assert.Equal([new O.Board("BOARD pointer 1 i", At: 2), new O.Sentence("Check nums here.")], Parse("Check nums[BOARD pointer 1 i] here."));
        Assert.Equal([new O.Sentence("Check nums[board] here.")], Parse("Check nums[board] here."));
        Assert.Equal([new O.Sentence("Try [boards, 2] then.")], Parse("Try [boards, 2] then."));
    }

    [Fact]
    public void ATagCutOffByTheTokenLimitIsNeverSpoken()
    {
        Assert.Equal([new O.Sentence("Let's try this."), new O.StrayTag("[BOARD array 3 1 4 1")], Parse("Let's try this. [BOARD array 3 1 4 1"));
        Assert.Equal([new O.Sentence("Let's try"), new O.StrayTag("[BOA")], Parse("Let's try [BOA"));
    }

    [Fact]
    public void ALongTagFitsInOneTag()
    {
        var rows = string.Join("; ", Enumerable.Range(0, 8).Select(r => $"r{r}: " + string.Join(" ", Enumerable.Range(0, 10).Select(i => $"{i * r}"))));
        Assert.Equal([new O.Board($"BOARD grid \"dp\" {rows}"), new O.Sentence("Here's the table.")], Parse($"[BOARD grid \"dp\" {rows}] Here's the table."));
    }

    /// A teacher's `[CODE …]` rides with its sentence as a board tag does, so its lines are marked as the voice reaches them.
    [Fact]
    public void ACodeTagIsReadAsABoardTagIs()
    {
        Assert.Equal([new O.Sentence("Now the loop."), new O.Board("CODE solution.py:4-9"), new O.Sentence("It walks the list once.")],
                     Parse("Now the loop. [CODE solution.py:4-9] It walks the list once."));
        Assert.Equal([new O.Board("CODE 6", At: 3), new O.Sentence("The check on line six stops it.")], Parse("The check on [CODE 6] line six stops it."));
        Assert.Equal([new O.Step(4), new O.Board("code: Board.java:12-18"), new O.Sentence("Start in the board.")],
                     Parse("[STEP 4] [code: Board.java:12-18] Start in the board."));
        // Another capitalised word is no code tag.
        Assert.Equal([new O.Sentence("Look at the"), new O.StrayTag("[CODEX]"), new O.Sentence("here.")], Parse("Look at the [CODEX] here."));
    }
}

// MARK: - A code tag

public class CodeLinesTests
{
    private static string?[]? Read(string inner) =>
        CodeLines.Of(inner) is { } lines
            ? [lines.Path, lines.First?.ToString(System.Globalization.CultureInfo.InvariantCulture), lines.Last?.ToString(System.Globalization.CultureInfo.InvariantCulture)]
            : null;

    [Fact]
    public void ReadsTheFileAndTheLines()
    {
        Assert.Equal(["Board.java", "12", "18"], Read("CODE Board.java:12-18")!);
        Assert.Equal("[CODE Board.java:12-18]", CodeLines.Of("CODE Board.java:12-18")?.Text);
        Assert.Equal([null, "4", "9"], Read("CODE 4-9")!);   // a single file needs no path
        Assert.Equal([null, "7", "7"], Read("code: 7")!);
        Assert.Equal(["src/game/board.py", "3", "7"], Read("CODE src/game/board.py:3 – 7")!);
        Assert.Equal(["Board.java", "12", "18"], Read("CODE Board.java lines 12 to 18")!);
        Assert.Equal([null, "12", "18"], Read("CODE 18-12")!);
        Assert.Equal(["Board.java", null, null], Read("CODE Board.java")!);   // a file alone
        Assert.Equal(["v2.py", null, null], Read("CODE v2.py")!);   // a digit in a name is no line
        Assert.True(Read("CODE") is null && Read("CODE 0") is null && Read("CODEX 4") is null && Read("BOARD note \"x\"") is null);
    }

    [Fact]
    public void FindsTheFileItNames()
    {
        string[] paths = ["Board.java", "game/Player.java", "Main.java", "a/Main.java"];
        string? File(string? path) => new CodeLines("", path, 1, 1).File(paths);
        Assert.Equal("Board.java", File("Board.java"));
        Assert.Equal("Board.java", File("board.java"));   // in another case
        Assert.Equal("game/Player.java", File("Player.java"));   // by its name
        Assert.Equal("Main.java", File("Main.java"));
        Assert.Null(File("x/main.java"));   // two files have that name
        Assert.True(File("Nope.java") is null && File(null) is null);
    }
}

// MARK: - When a tag lands, and what the talker remembers

public class BoardTimingTests
{
    /// "The request goes to [BOARD point …] the cache first.": four words before it, so it lands
    /// as the fourth is heard and the fifth begins.
    [Fact]
    public void ATagLandsOnTheWordAfterIt()
    {
        Assert.False(InterviewEngine.Reached(4, written: 7, spoken: 7, before: 0, heard: 3, first: true));
        Assert.True(InterviewEngine.Reached(4, written: 7, spoken: 7, before: 0, heard: 4, first: true));
        // "O(n)" is said "O of n": the place is scaled to the words as spoken.
        Assert.False(InterviewEngine.Reached(2, written: 4, spoken: 8, before: 10, heard: 13, first: false));
        Assert.True(InterviewEngine.Reached(2, written: 4, spoken: 8, before: 10, heard: 14, first: false));
        // A tag opening a sentence lands as it starts.
        Assert.False(InterviewEngine.Reached(0, written: 4, spoken: 4, before: 3, heard: 3, first: false));
        Assert.True(InterviewEngine.Reached(0, written: 4, spoken: 4, before: 3, heard: 4, first: false));
    }

    [Fact]
    public void TheTalkerRemembersEachTagWhereItSat()
    {
        var chunks = new List<Chunk> { new(display: "Look at this.", spoken: "Look at this."), new(display: "The cache sits in front.", spoken: "The cache sits in front.") };
        var drawn = new List<DrawnTag> { new(tag: "[BOARD x]", chunk: 0, at: 0), new(tag: "[BOARD point c]", chunk: 1, at: 1) };
        Assert.Equal("[BOARD x] Look at this. The [BOARD point c] cache sits in front.", InterviewEngine.LineWithTags(chunks, drawn, heardWords: 8));
        Assert.Equal("[BOARD x] Look at this. The [BOARD point c]", InterviewEngine.LineWithTags(chunks, drawn, heardWords: 4));
        Assert.Equal("Look at this. The cache sits in front. [BOARD y]",
            InterviewEngine.LineWithTags(chunks, [new DrawnTag(tag: "[BOARD y]", chunk: 1, at: 9)], heardWords: 8));
    }

    [Fact]
    public void TheLearnersMarksLineSaysWhetherTheyHaveDrawn()
    {
        Assert.Equal("Their own marks on the board: none, so everything on it is yours.", InterviewEngine.LearnerMarksLine(0));
        Assert.Equal("Their own marks on the board: some (the picture shows them in indigo; yours are in the plain pen, apart from your highlights and pointers).", InterviewEngine.LearnerMarksLine(3));
        Assert.Equal("The learner's own marks on the board: none, so everything on it is the mentor's.", InterviewEngine.LearnerMarksLine(0, forThinker: true));
        Assert.Equal("The learner's own marks on the board: some (the picture shows them in indigo; the mentor's are in the plain pen, apart from its highlights and pointers).",
            InterviewEngine.LearnerMarksLine(3, forThinker: true));
        Assert.Null(InterviewEngine.LearnerMarksLine(null));  // a page that doesn't count says nothing, rather than none
    }
}

// MARK: - The board's pictures

public class BoardPictureEngineTests
{
    /// The interviewer's own drawing in a picture isn't the candidate working: the talker sees it,
    /// but no nudge is held off and the notes don't go stale.
    [Fact]
    public async Task APictureOfOnlyTheInterviewersDrawingIsNotWork()
    {
        var h = new Harness(mode: IOMode.Text, talkerSeesImages: true);
        await h.StartThroughIntro();
        var picture = Fixtures.BoardPicture(7);
        picture.ByCandidate = false;
        var revision = await h.Read(e => e.WorkRevision);
        await h.Engine.BoardChanged(picture);
        Assert.Null(await h.Read(e => e.LastDrewAt));
        Assert.Equal(revision, await h.Read(e => e.WorkRevision));
        Assert.Equal(picture, await h.Read(e => e.Board));  // the models still see it
        await h.Engine.BoardChanged(Fixtures.BoardPicture(8));
        Assert.NotNull(await h.Read(e => e.LastDrewAt));
        Assert.Equal(revision + 1, await h.Read(e => e.WorkRevision));
    }
}
