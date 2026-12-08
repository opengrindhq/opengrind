using static OpenGrind.Core.Tests.EngineTestHelpers;
using System.Text;

namespace OpenGrind.Core.Tests;

internal static partial class Fixtures
{
    /// A board picture with a real PNG header, so its size can be read back (`BoardSnapshot.PngSize`).
    public static BoardSnapshot BoardPicture(byte seed, int width = 600, int height = 450, int elements = 4)
    {
        static byte[] Be(int v) => [(byte)(v >> 24), (byte)(v >> 16), (byte)(v >> 8), (byte)v];
        byte[] header = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, .. Be(13), .. "IHDR"u8, .. Be(width), .. Be(height)];
        return new BoardSnapshot([.. header, 8, 6, 0, 0, 0, seed], width, height, elements);
    }
}

/// What the board suites below read off a request.
internal static class BoardTestReads
{
    public static List<byte[]> Images(ChatRequest r) =>
        r.Messages.SelectMany(m => m.Content).OfType<ContentBlock.Image>().Select(i => i.Data).ToList();

    public static List<ContentBlock> LastUserContent(ChatRequest r) =>
        r.Messages.LastOrDefault(m => m.Role == ChatMessage.RoleType.User)?.Content ?? [];

    /// The texts of the last user message's blocks.
    public static List<string> LastUserBlocks(ChatRequest r) =>
        LastUserContent(r).OfType<ContentBlock.Text>().Select(t => t.Value).ToList();

    public static string StateText(ChatRequest r) => r.Messages.LastOrDefault()?.Text ?? "";

    /// The messages as history keeps them, one string each: breakpoints move from request to request, the bytes don't. (A record
    /// holding a list compares it by reference, so the messages are compared by what they say.)
    public static List<string> WithoutBreakpoints(IEnumerable<ChatMessage> messages) =>
        messages.Select(m => $"{m.Role}|{m.TurnScoped}|" + string.Join("¦", m.Content.Select(c => c switch
        {
            ContentBlock.Text t => "T:" + t.Value,
            ContentBlock.Image i => "I:" + Convert.ToBase64String(i.Data) + ":" + i.MediaType,
            ContentBlock.Raw r => "R:" + r.Value.CompactText,
            _ => "?",
        }))).ToList();
}

// MARK: - The talker

public class EngineBoardTests
{
    private static readonly BoardSnapshot EmptyBoard = new([1], 1, 1, 0);

    [Fact]
    public async Task APictureStartsNoTurnAndIsLoggedWithoutItsBytes()
    {
        var h = new Harness(mode: IOMode.Text, talkerSeesImages: true);
        await h.StartThroughIntro();
        var picture = Fixtures.BoardPicture(1);
        await h.Engine.BoardChanged(picture);
        await h.Advance(30, step: 1);
        Assert.True(h.Talker.RequestCount == 1, "a drawing doesn't need an answer by itself");
        var logged = h.Sink.Events.Select(e => e.Kind as SessionEvent.KindType.BoardChanged).OfType<SessionEvent.KindType.BoardChanged>()
            .Where(b => b.Width == 600 && b.Height == 450 && b.ElementCount == 4).Select(b => b.Hash).ToList();
        Assert.True(logged.SequenceEqual([picture.Hash]) && picture.Hash.Length == 12);
        var line = h.Sink.Events.First(e => e.Kind is SessionEvent.KindType.BoardChanged);
        Assert.True(line.JsonLine().Length < 200, "never the bytes");
    }

    /// The log says who changed the board: the reports draw only the candidate's changes as theirs.
    [Fact]
    public async Task APictureIsLoggedWithWhoChangedTheBoard()
    {
        var h = new Harness(mode: IOMode.Text, talkerSeesImages: true);
        await h.StartThroughIntro();
        var theirs = Fixtures.BoardPicture(1);
        theirs.ByCandidate = false;
        await h.Engine.BoardChanged(theirs);
        await h.Engine.BoardChanged(Fixtures.BoardPicture(2));
        var lines = h.Sink.Events.Where(e => e.Kind is SessionEvent.KindType.BoardChanged).ToList();
        var who = lines.Select(e => ((SessionEvent.KindType.BoardChanged)e.Kind).ByCandidate).ToList();
        Assert.Equal<bool?>([false, true], who);
        Assert.Equal([true, false], lines.Select(l => l.JsonLine()).Select(j => j.Contains("\"byCandidate\":false", StringComparison.Ordinal)).ToList());
        Assert.Contains("\"byCandidate\":true", lines[1].JsonLine(), StringComparison.Ordinal);
    }

    /// The newest picture goes once, at the end of the next user turn; history keeps it and is
    /// only ever appended to.
    [Fact]
    public async Task TheNextRequestCarriesTheNewestPictureOnce()
    {
        var h = new Harness(mode: IOMode.Text, talkerSeesImages: true);
        await h.StartThroughIntro();
        await h.Advance(5, step: 1);
        await h.Engine.BoardChanged(Fixtures.BoardPicture(1));
        await h.Advance(30, step: 1);
        var second = Fixtures.BoardPicture(2);
        await h.Engine.BoardChanged(second);
        h.Talker.Enqueue("Mm-hm.");
        await h.Engine.CandidateTyped("Here's the tree.");
        await Fakes.Eventually(async () => (await h.Snapshot()).Transcript.LastOrDefault()?.Text == "Mm-hm.");

        var first = h.TalkerRequests[1];
        Assert.Equal([
            new ContentBlock.Text("Here's the tree."), new ContentBlock.Text("[the whiteboard as it is now, 0:35]"), new ContentBlock.Image(second.Png, "image/png"),
        ], BoardTestReads.LastUserContent(first));
        Assert.Equal([second.Png], BoardTestReads.Images(first));  // only the newest picture

        h.Talker.Enqueue("Go on.");
        await h.Engine.CandidateTyped("So the root is seven.");
        await Fakes.Eventually(async () => (await h.Snapshot()).Transcript.LastOrDefault()?.Text == "Go on.");
        var next = h.TalkerRequests[2];
        Assert.Equal([new ContentBlock.Text("So the root is seven.")], BoardTestReads.LastUserContent(next));  // nothing new on the board
        Assert.Equal([second.Png], BoardTestReads.Images(next));
        Assert.Equal(BoardTestReads.WithoutBreakpoints(first.Messages), BoardTestReads.WithoutBreakpoints(next.Messages.Take(first.Messages.Count)));

        var third = Fixtures.BoardPicture(3);
        await h.Engine.BoardChanged(third);
        await h.Engine.CandidateTyped("I added the leaves.");
        await Fakes.Eventually(() => h.Talker.RequestCount == 4);
        var last = h.TalkerRequests[3];
        Assert.Equal([second.Png, third.Png], BoardTestReads.Images(last));
        Assert.Equal(BoardTestReads.WithoutBreakpoints(next.Messages), BoardTestReads.WithoutBreakpoints(last.Messages.Take(next.Messages.Count)));
    }

    [Fact]
    public async Task ATextOnlyTalkerIsToldOnceAndSeesNoPicture()
    {
        var h = new Harness(mode: IOMode.Text, talkerFallback: _ => ScriptedChatModel.Reply.Text("Mm-hm."));
        await h.StartThroughIntro();
        await h.Engine.BoardChanged(Fixtures.BoardPicture(1));
        await h.Engine.CandidateTyped("Look at this.");
        await Fakes.Eventually(async () => (await h.Snapshot()).Transcript.LastOrDefault()?.Text == "Mm-hm.");
        Assert.Equal(["Look at this.", InterviewEngine.BoardUnseenNote], BoardTestReads.LastUserBlocks(h.TalkerRequests[1]));

        await h.Engine.BoardChanged(Fixtures.BoardPicture(2));
        await h.Engine.CandidateTyped("And now this.");
        await Fakes.Eventually(() => h.Talker.RequestCount == 3);
        Assert.Equal(["And now this."], BoardTestReads.LastUserBlocks(h.TalkerRequests[2]));
        Assert.True(h.TalkerRequests.All(r => BoardTestReads.Images(r).Count == 0));
    }

    [Fact]
    public async Task ClearingTheBoardIsSaidInWords()
    {
        var h = new Harness(mode: IOMode.Text, talkerFallback: _ => ScriptedChatModel.Reply.Text("Mm-hm."), talkerSeesImages: true);
        await h.StartThroughIntro();
        // Empty before anything was drawn: nothing to say.
        await h.Engine.BoardChanged(EmptyBoard);
        Assert.DoesNotContain(h.Sink.Events, e => e.Kind is SessionEvent.KindType.BoardChanged);
        await h.Engine.BoardChanged(Fixtures.BoardPicture(1));
        await h.Engine.CandidateTyped("Here.");
        await Fakes.Eventually(async () => (await h.Snapshot()).Transcript.LastOrDefault()?.Text == "Mm-hm.");
        await h.Advance(10, step: 1);
        await h.Engine.BoardChanged(EmptyBoard);
        await h.Engine.CandidateTyped("Let me start over.");
        await Fakes.Eventually(() => h.Talker.RequestCount == 3);
        Assert.Equal(["Let me start over.", "[the candidate cleared the whiteboard, 0:10]"], BoardTestReads.LastUserBlocks(h.TalkerRequests[2]));
        Assert.True(BoardTestReads.Images(h.TalkerRequests[2]).Count == 1, "no picture of an empty board");
        Assert.Null((await h.Engine.ReportInput()).Board);
    }

    [Fact]
    public async Task DrawingHoldsOffTheNudgesInAnyPhase()
    {
        var h = new Harness(talkerFallback: _ => ScriptedChatModel.Reply.Text("What are you thinking?"));
        await h.StartThroughIntro();
        // Discussion nudges come after 75 s of silence; a stroke every 5 s for 120 s is work.
        for (var i = 0; i < 24; i++)
        {
            await h.Engine.BoardActivity();
            await h.Advance(5, step: 1);
        }
        Assert.Equal(1, h.Talker.RequestCount);
        await h.Advance(71, step: 1);
        await Fakes.Eventually(() => h.Talker.RequestCount == 2);
        Assert.Equal(["[silent for 75 s]"], BoardTestReads.LastUserBlocks(h.TalkerRequests[1]));
    }

    /// A reply being written in the reply box is talking: no nudge over it, and the quiet counts from the last edit.
    [Fact]
    public async Task WritingAReplyHoldsOffTheNudges()
    {
        var h = new Harness(mode: IOMode.Text, talkerFallback: _ => ScriptedChatModel.Reply.Text("What are you thinking?"));
        await h.StartThroughIntro();
        for (var i = 0; i < 24; i++)
        {
            await h.Engine.DraftActivity();
            await h.Advance(5, step: 1);
        }
        Assert.Equal(1, h.Talker.RequestCount);
        await h.Advance(71, step: 1);
        await Fakes.Eventually(() => h.Talker.RequestCount == 2);
        Assert.Equal(["[silent for 75 s]"], BoardTestReads.LastUserBlocks(h.TalkerRequests[1]));
    }

    [Fact]
    public async Task TheLiveStateSaysWhileTheyAreDrawing()
    {
        var h = new Harness(mode: IOMode.Text, talkerFallback: _ => ScriptedChatModel.Reply.Text("Mm-hm."), talkerSeesImages: true);
        await h.StartThroughIntro();
        await h.Engine.BoardActivity();
        await h.Advance(2, step: 1);
        await h.Engine.CandidateTyped("One second, drawing it.");
        await Fakes.Eventually(async () => (await h.Snapshot()).Transcript.LastOrDefault()?.Text == "Mm-hm.");
        Assert.Contains("Whiteboard: they're drawing right now (last stroke 0:02 ago)", BoardTestReads.StateText(h.TalkerRequests[1]), StringComparison.Ordinal);
        await h.Engine.BoardChanged(Fixtures.BoardPicture(1));
        await h.Engine.CandidateTyped("There.");
        await Fakes.Eventually(() => h.Talker.RequestCount == 3);
        Assert.DoesNotContain("drawing right now", BoardTestReads.StateText(h.TalkerRequests[2]), StringComparison.Ordinal);
    }

    /// A talker switched in mid-interview that can't see pictures never receives one, and is
    /// told about the board once.
    [Fact]
    public async Task ASwitchToATextOnlyTalkerTakesThePicturesOut()
    {
        var h = new Harness(mode: IOMode.Text, talkerFallback: _ => ScriptedChatModel.Reply.Text("Mm-hm."), talkerSeesImages: true);
        await h.StartThroughIntro();
        await h.Engine.BoardChanged(Fixtures.BoardPicture(1));
        await h.Engine.CandidateTyped("Here.");
        await Fakes.Eventually(async () => (await h.Snapshot()).Transcript.LastOrDefault()?.Text == "Mm-hm.");
        var blind = new ScriptedChatModel(fallback: _ => ScriptedChatModel.Reply.Text("Go on."));
        await h.Engine.ReplaceTalker(blind, "qwen3", null, ThinkingMode.Disabled, 250);
        await h.Engine.CandidateTyped("Can you see it?");
        await Fakes.Eventually(() => blind.RequestCount == 1);
        var r = blind.Requests[0];
        Assert.Empty(BoardTestReads.Images(r));
        Assert.Contains(r.Messages, m => m.Content.Contains(new ContentBlock.Text(InterviewEngine.PictureUnseen)));
        Assert.Equal(["Can you see it?", InterviewEngine.BoardUnseenNote], BoardTestReads.LastUserBlocks(r));
    }
}

// MARK: - The thinker

public class EngineBoardThinkerTests
{
    private static List<ContentBlock> LogContent(ChatRequest r) => r.Messages.FirstOrDefault()?.Content ?? [];

    [Fact]
    public async Task TheThinkerGetsThePictureInItsLogAfterTheQuiet()
    {
        var h = new Harness(mode: IOMode.Text, thinkerEnabled: true, talkerSeesImages: true, thinkerSeesImages: true);
        await h.StartThroughIntro();
        await h.Advance(30, step: 1);
        var before = h.Thinker.RequestCount;
        var picture = Fixtures.BoardPicture(1);
        await h.Engine.BoardChanged(picture);
        await h.Advance(19, step: 1);
        Assert.True(h.Thinker.RequestCount == before, "a code change's quiet first");
        await h.Advance(2, step: 1);
        await Fakes.Eventually(() => h.Thinker.RequestCount == before + 1);
        var run = h.Thinker.Requests[before];
        Assert.Contains("Why you're running: boardChanged.", BoardTestReads.StateText(run), StringComparison.Ordinal);
        var log = LogContent(run);
        Assert.Equal(new ContentBlock.Image(picture.Png, "image/png"), log.Last());
        var block = Assert.IsType<ContentBlock.Text>(log[^2]).Value;
        Assert.EndsWith("[0:30] Whiteboard: the picture after this block is the board as it is now; it replaces any earlier picture.", block, StringComparison.Ordinal);

        // The next run reads the same log from the cache, the picture in it once.
        await h.Engine.CandidateTyped("I think a heap works.");
        await h.Advance(2, step: 1);
        await Fakes.Eventually(() => h.Thinker.RequestCount == before + 2);
        var next = h.Thinker.Requests[before + 1];
        Assert.Equal(log, LogContent(next).Take(log.Count).ToList());
        Assert.Equal([picture.Png], BoardTestReads.Images(next));
    }

    [Fact]
    public async Task ATextOnlyThinkerIsToldOnce()
    {
        var h = new Harness(mode: IOMode.Text, thinkerEnabled: true);
        await h.StartThroughIntro();
        await h.Engine.BoardChanged(Fixtures.BoardPicture(1));
        await h.Advance(21, step: 1);
        await Fakes.Eventually(() => h.Thinker.Requests.Any(r => BoardTestReads.StateText(r).Contains("boardChanged", StringComparison.Ordinal)));
        var told = h.Thinker.Requests.Last();
        Assert.Empty(BoardTestReads.Images(told));
        Assert.Contains("[0:00] The candidate drew on the whiteboard; you can't see it.", told.Messages[0].Text, StringComparison.Ordinal);
        var count = h.Thinker.RequestCount;
        await h.Engine.BoardChanged(Fixtures.BoardPicture(2));
        await h.Advance(21, step: 1);
        await Fakes.Eventually(() => h.Thinker.RequestCount > count);
        Assert.Equal(2, h.Thinker.Requests.Last().Messages[0].Text.Split("you can't see it").Length);
    }
}

// MARK: - Pieces

public class BoardPiecesTests
{
    [Fact]
    public void ABoardChangeIsRunLikeAnEditAfterItsQuiet()
    {
        var c = new ThinkerCadence(new ThinkerSchedule());
        var due = c.BoardChanged(at: 100);
        Assert.Equal(120, due);
        Assert.Equal(new ThinkerCadence.Decision.Idle(), c.Check(at: 110, inFlight: false, phase: Phase.Approach, codeUnsent: false, boardUnsent: true));
        Assert.Equal(new ThinkerCadence.Decision.Run([ThinkerUpdate.Reason.BoardChanged]), c.Check(at: 120, inFlight: false, phase: Phase.Approach, codeUnsent: false, boardUnsent: true));
        // Already seen (a run for another reason took it): nothing to do.
        _ = c.BoardChanged(at: 200);
        Assert.Equal(new ThinkerCadence.Decision.Idle(), c.Check(at: 220, inFlight: false, phase: Phase.Approach, codeUnsent: false, boardUnsent: false));
    }

    [Fact]
    public void OnlyTheNewestAttachmentWaitsUntilARequestCarryingItIsCommitted()
    {
        var c = new TalkerConversation();
        c.Add("[joins]");
        c.Attach(new TalkerConversation.AttachmentType(1, [new ContentBlock.Text("[board 1]")]));
        c.Attach(new TalkerConversation.AttachmentType(2, [new ContentBlock.Text("[board 2]")]));
        var cancelled = c.Prepare(state: "S1", extra: "Hi.");
        Assert.Equal([new ContentBlock.Text("[joins]"), new ContentBlock.Text("Hi."), new ContentBlock.Text("[board 2]")], cancelled.UserContent);
        c.Restore(cancelled);
        Assert.Equal(2, c.Attachment?.Id);  // an abandoned request leaves it waiting
        var t = c.Prepare(state: "S2", extra: "Hi.");
        c.Attach(new TalkerConversation.AttachmentType(3, [new ContentBlock.Text("[board 3]")]));
        c.Commit(t, interviewerSaid: "Hello.");
        Assert.Equal(3, c.Attachment?.Id);  // a newer one, arrived meanwhile, still waits
        Assert.Equal(new ContentBlock.Text("[board 2]"), c.Messages[0].Content[^1]);
        c.Commit(c.Prepare(state: "S3"), interviewerSaid: "Go on.");
        Assert.Null(c.Attachment);
        Assert.False(c.HasImages);
    }

    [Fact]
    public void PngSizeAndTokens()
    {
        var p = Fixtures.BoardPicture(1, width: 900, height: 706);
        Assert.Equal((900, 706), BoardSnapshot.PngSize(p.Png)!.Value);
        Assert.Null(BoardSnapshot.PngSize("not a png at all, really not"u8.ToArray()));
        // The test board: 900 × 706 is about 850 tokens.
        Assert.Equal(848, p.EstimatedTokens);
        Assert.Equal(1920, BoardSnapshot.EstimatedTokensFor(1200, 1200));
    }

    [Fact]
    public void PicturesAreReplacedForAModelThatCantSeeThem()
    {
        var r = new ChatRequest("m", [], [
            new ChatMessage(ChatMessage.RoleType.User, [new ContentBlock.Text("a"), new ContentBlock.Image([1], "image/png")]),
        ], maxTokens: 10, purpose: ChatRequest.PurposeType.Talker);
        Assert.True(r.HasImages);
        var blind = r.ReplacingImages("[picture]");
        Assert.False(blind.HasImages);
        Assert.Equal([new ContentBlock.Text("a"), new ContentBlock.Text("[picture]")], blind.Messages[0].Content);
    }
}

// MARK: - The report

public class BoardReportTests
{
    private readonly ReportGenerator generator = ReportGenerator.Of("Write the report.");

    private static ReportInput Input(BoardPicture? board) =>
        new(new InterviewConfig(Fixtures.Dossier), transcript: [], codeTimeline: [], testRuns: [], evidence: [], finalNotebook: null,
            phaseTimeline: [], hintLevelGiven: 0, endReason: EndReason.UserEnded, elapsed: 600, board: board);

    [Fact]
    public void TheReportSeesTheFinalBoardAfterItsText()
    {
        var picture = Fixtures.BoardPicture(1);
        var r = generator.Request(Input(new BoardPicture(picture, 750)));
        var content = r.Messages[0].Content;
        Assert.True(content.Count == 2 && content[1].Equals(new ContentBlock.Image(picture.Png, "image/png")));
        Assert.Contains("## Whiteboard\nThe candidate's whiteboard as they left it (last changed at 12:30) is the picture after this text.", r.Messages[0].Text, StringComparison.Ordinal);

        var blind = generator.Request(Input(new BoardPicture(picture, 750)), images: false);
        Assert.True(!blind.HasImages && blind.Messages[0].Text.Contains("drew on a whiteboard (last changed at 12:30); you can't see it.", StringComparison.Ordinal));

        var none = generator.Request(Input(null));
        Assert.True(!none.HasImages && !none.Messages[0].Text.Contains("Whiteboard", StringComparison.Ordinal));
    }

    /// `report-input.json` keeps the facts; the picture is `board.png`.
    [Fact]
    public void TheSavedReportInputLeavesThePictureOut()
    {
        var saved = System.Text.Json.JsonSerializer.SerializeToUtf8Bytes(Input(new BoardPicture(Fixtures.BoardPicture(1), 750)), CoreJson.Default.ReportInput);
        var text = Encoding.UTF8.GetString(saved);
        Assert.True(text.Contains("\"elementCount\":4", StringComparison.Ordinal) && !text.Contains("png", StringComparison.Ordinal));
        var read = System.Text.Json.JsonSerializer.Deserialize(saved, CoreJson.Default.ReportInput)!;
        Assert.True(read.Board?.Width == 600 && read.Board?.Png.Length == 0);
        // Files from before the board read as having none.
        var older = System.Text.Json.JsonSerializer.Deserialize(System.Text.Json.JsonSerializer.SerializeToUtf8Bytes(Input(null), CoreJson.Default.ReportInput), CoreJson.Default.ReportInput)!;
        Assert.Null(older.Board);
    }
}
