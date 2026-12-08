using System.Text.Json;

namespace OpenGrind.Core.Tests;

/// The cue log's sentences and the page's answers handed to a session: the parts the room and the simulator
/// share.
public class CueLogTests
{
    [Fact]
    public void ATagBelongsToTheSentenceItSitsInOrOpens()
    {
        const string tag = "[BOARD see a]";
        Assert.Equal("Here are the values.", CueLog.SentenceAround(tag, $"First. {tag} Here are the values. Then more."));
        Assert.Equal("Look at the middle one?", CueLog.SentenceAround(tag, $"Look at {tag} the middle one? Yes."));
        Assert.Equal("Start here.", CueLog.SentenceAround(tag, $"{tag} Start here."));
        // after the last sentence
        Assert.Equal("Two is 1.5 long.", CueLog.SentenceAround(tag, $"One. Two is 1.5 long. {tag}"));
        Assert.Null(CueLog.SentenceAround(tag, "No tag here."));
        // other tags are taken out
        Assert.Equal("A and b.", CueLog.SentenceAround(tag, $"A [BOARD point a:0] and {tag} b."));
    }

    /// The same tag written twice is two reads, each matched to its own drawing; a read never drawn keeps no seq.
    [Fact]
    public void ARepeatedTagIsMatchedReadByRead()
    {
        const string tag = "[BOARD clear a]";
        static SessionEvent Read(double t) => new(t, t, new SessionEvent.KindType.CuesRead(tag, ["clear a"], []));
        static SessionEvent Reply(double t, int n) => new(t, t, new SessionEvent.KindType.TalkerReply(new TalkerReplyRecord(
            trigger: "turn", tags: [], raw: $"Step {n}. {tag} Gone {n}.", spoken: $"Step {n}. Gone {n}.", dropped: [], directives: [],
            stopReason: null)));
        var events = new List<SessionEvent> { Read(1), Reply(1.5, 1), Read(5), Reply(5.5, 2), Read(9), Reply(9.5, 3) };
        InterviewerDrawing Drawing(int id, double at) =>
            new(id, at, new BoardDrawing.CuesCase(new CueTag(tag, [new Cue("clear", "clear a")])));
        var entries = CueLog.Entries(events, [Drawing(1, 2), Drawing(2, 6)], new Dictionary<int, CuePageOutcome> { [2] = new CuePageOutcome.Whole("not-open: closed") });
        Assert.Equal<int?[]>([1, 2, null], entries.Select(e => e.Seq).ToArray());
        Assert.Equal<string?[]>(["Gone 1.", "Gone 2.", "Gone 3."], entries.Select(e => e.Sentence).ToArray());
        Assert.Equal(new CueLogEntry.PageType(ok: false, code: "not-open", hint: "closed"), entries[1].Page);
        // no answer recorded for seq 1
        Assert.Null(entries[0].Page);
    }

    /// A run and a step carry the run line the page gave after their tag; another cue of the tag does not.
    [Fact]
    public void ARunAndAStepCarryTheRunLine()
    {
        const string tag = "[BOARD step; point a:0]";
        var events = new List<SessionEvent>
        {
            new(1, 1, new SessionEvent.KindType.CuesRead(tag, ["step", "point a:0"], [])),
            new(1.5, 1.5, new SessionEvent.KindType.TalkerReply(new TalkerReplyRecord(
                trigger: "turn", tags: [], raw: $"Next. {tag} Here.", spoken: "Next. Here.", dropped: [], directives: [], stopReason: null))),
        };
        var drawing = new InterviewerDrawing(1, 2, new BoardDrawing.CuesCase(new CueTag(tag, [new Cue("step", "step"), new Cue("point", "point a:0")])));
        var results = new List<BoardResult> { new("step", true, did: "step 1 of 3"), new("point a:0", true) };
        var entries = CueLog.Entries(events, [drawing], new Dictionary<int, CuePageOutcome> { [1] = new CuePageOutcome.Performed(results, Run: "Run s on t: step 1 of 3.") });
        Assert.Equal<string?[]>(["Run s on t: step 1 of 3.", null], entries.Select(e => e.Page?.Run).ToArray());
        Assert.Equal("step 1 of 3", entries.First().Page?.Did);
    }

    /// Records what the page's answers tell a session.
    private sealed class Recorder : IBoardFeedback
    {
        private readonly Lock gate = new();
        private readonly List<string> list = [];

        public List<string> Said
        {
            get { lock (gate) return [.. list]; }
        }

        private void Add(string line)
        {
            lock (gate) list.Add(line);
        }

        public Task BoardReport(BoardReport report) { Add($"report {report.Through}"); return Task.CompletedTask; }
        public Task DrawingFailed(string tag, string reason) { Add($"refused {tag}: {reason}"); return Task.CompletedTask; }
        public Task BoardCuesFailed(int seq, List<string> cues, string reason)
        {
            Add($"failed {seq} {string.Join(",", cues)}: {reason}");
            return Task.CompletedTask;
        }
    }

    [Fact]
    public async Task ThePagesAnswersReachTheSessionAsTheRoomHandsThemOn()
    {
        static BoardResponse Response(string json) => JsonSerializer.Deserialize(json, CoreJson.Default.BoardResponse)!;
        var tag = new CueTag("[BOARD see a; point a:0]", [new Cue("see", "see a"), new Cue("point", "point a:0")]);

        var opened = new Recorder();
        Assert.Null(await BoardPageAnswer.Opened(Response("""{"v":1,"id":"c1","ok":true,"report":{"through":0,"figures":[],"text":"empty"}}"""), opened));
        Assert.Equal(["report 0"], opened.Said);
        Assert.True((await BoardPageAnswer.Opened(null, new Recorder()))?.StartsWith("not-open: ", StringComparison.Ordinal) == true);

        var performed = new Recorder();
        var answer = Response("""
            {"v":1,"id":"c2","ok":true,"seq":3,"results":[{"cue":"see a","ok":true,"did":"showed a"},
             {"cue":"point a:0","ok":false,"code":"bad-target","hint":"no a:0"}],"report":{"through":3,"figures":[],"text":"a"}}
            """);
        var applied = await BoardPageAnswer.Applied(answer, 3, tag, performed);
        Assert.Equal(new BoardPageAnswer.AppliedType.Performed([new BoardPageAnswer.Refusal("point a:0", "bad-target: no a:0")]), applied);
        Assert.Equal(["refused point a:0: bad-target: no a:0", "report 3"], performed.Said);

        var whole = new Recorder();
        var refused = Response("""{"v":1,"id":"c3","ok":false,"error":{"code":"not-open","hint":"open the board first"}}""");
        Assert.Equal(new BoardPageAnswer.AppliedType.Whole("not-open: open the board first"), await BoardPageAnswer.Applied(refused, 4, tag, whole));
        Assert.Equal(["failed 4 see a,point a:0: not-open: open the board first"], whole.Said);
    }
}
