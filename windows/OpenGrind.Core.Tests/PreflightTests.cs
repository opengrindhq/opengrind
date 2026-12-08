using static OpenGrind.Core.Tests.EngineGuardTests;
using System.Text.Json;

namespace OpenGrind.Core.Tests;

/// A board page for the pre-flight: each trial is answered by `judge`, given the tried tag's cues, after `gate`
/// when one is set. Every call is kept as JSON.
internal sealed class TrialPage
{
    private readonly Lock lockObject = new();
    private readonly List<JSONValue> calls = [];
    private readonly Gate? gate;
    private readonly int through;
    private readonly Func<List<string>, List<JSONValue>?> judge;

    public TrialPage(Func<List<string>, List<JSONValue>?> judge, Gate? gate = null, int through = 0)
    {
        this.gate = gate; this.through = through; this.judge = judge;
    }

    public List<JSONValue> Ops { get { lock (lockObject) return [.. calls]; } }
    public List<JSONValue> Trials => Ops.Where(o => o["op"]?.StringValue == "trial").ToList();

    public static JSONValue Ok(string cue) =>
        new JSONValue.Object(new() { ["cue"] = cue, ["ok"] = true, ["did"] = "shown", ["effects"] = new JSONValue.Array([]) });

    public static JSONValue Refused(string cue, string code, string hint, string? fix = null, bool sure = true)
    {
        var r = new Dictionary<string, JSONValue> { ["cue"] = cue, ["ok"] = false, ["code"] = code, ["hint"] = hint };
        if (fix is not null) r["fix"] = new JSONValue.Object(new() { ["cue"] = fix, ["sure"] = sure });
        return new JSONValue.Object(r);
    }

    public BoardPageCall Call => async op =>
    {
        var json = JSONValue.Parse(JsonSerializer.SerializeToUtf8Bytes(new BoardRequest("t", op), CoreJson.Default.BoardRequest));
        lock (lockObject) calls.Add(json);
        if (json["op"]?.StringValue != "trial") return null;
        if (gate is not null) await gate.Wait();
        var tags = (json["tags"]?.ArrayValue ?? []).Select(tag => (tag["cues"]?.ArrayValue ?? []).Select(c => c["text"]?.StringValue).OfType<string>().ToList()).ToList();
        var last = (json["tag"]?["cues"]?.ArrayValue ?? []).Select(c => c["text"]?.StringValue).OfType<string>().ToList();
        if (judge(last) is not { } results) return null;
        var tried = tags.Select(t => (JSONValue)new JSONValue.Array(t.Select(Ok).ToList())).ToList();
        tried.Add(new JSONValue.Array(results));
        var body = new JSONValue.Object(new() { ["v"] = 1, ["id"] = "t", ["ok"] = true, ["tried"] = new JSONValue.Array(tried), ["through"] = through });
        try { return JsonSerializer.Deserialize(body.CompactText, CoreJson.Default.BoardResponse); }
        catch (JsonException) { return null; }
    };
}

/// The pre-flight, the sure-fix swap, the repair call and the typed effects, with a scripted page and talker.
public class PreflightTests
{
    /// A lesson whose page is `page`, with an empty board reported.
    private static async Task<CueHarness> Lesson(TrialPage page, IOMode mode = IOMode.Text)
    {
        var (facts, _) = CueTimingTests.WorkedLines(BoardRoom.Lesson, count: 1);
        var h = new CueHarness(facts, SessionPurpose.Learn, mode: mode);
        await h.Engine.SetBoardPage(page.Call);
        await h.StartThroughIntro();
        await h.Engine.BoardReport(new BoardReport(through: 0, figures: []));
        return h;
    }

    private static List<SessionEvent.KindType> Events(CueHarness h) => h.Sink.Events.Select(e => e.Kind).ToList();

    private static List<string> Verdicts(CueHarness h) =>
        Events(h).OfType<SessionEvent.KindType.BoardTrial>().Select(t => t.Verdict).ToList();

    private static List<string> Repairs(CueHarness h) =>
        Events(h).OfType<SessionEvent.KindType.BoardRepair>().Select(r => r.Result).ToList();

    /// A reply with one tag, said in text mode, and the talker's next answer queued for a repair.
    private static async Task Reply(CueHarness h, string text, ChatModelReplyBox? repair = null)
    {
        h.Talker.Enqueue(text);
        if (repair is not null) h.Talker.Enqueue(repair.Reply);
        var before = h.TalkerRequests.Count;
        await h.Engine.CandidateTyped("Show me.");
        await Fakes.Eventually("the reply ends", async () =>
        {
            var (run, line) = await h.Read(e => (e.Run, e.Utterance));
            return h.TalkerRequests.Count > before && run is null && line is null;
        });
    }

    private static async Task<bool> CuesAre(CueHarness h, params string[] expected) => (await h.Cues()).SequenceEqual(expected);

    // MARK: - Verdicts

    [Fact]
    public async Task ATagThePagePassesDrawsAsRead()
    {
        var page = new TrialPage(cues => cues.Select(TrialPage.Ok).ToList());
        var h = await Lesson(page);
        await Reply(h, "Here is the idea. [BOARD note \"first try\"] Look.");
        await Fakes.Eventually(async () => await CuesAre(h, "note \"first try\""));
        Assert.Equal(["ok"], Verdicts(h));
        Assert.Single(page.Trials);
        Assert.Equal(new JSONValue.Array([]), page.Trials[0]["tags"]);  // nothing was waiting
    }

    [Fact]
    public async Task ASureFixIsDrawnInPlaceAndTheTeacherIsToldTheForm()
    {
        var page = new TrialPage(cues => cues.Select(c =>
            c == "note \"first try\"" ? TrialPage.Refused(c, "bad-body", "made up for the test", fix: "note \"kept both\"") : TrialPage.Ok(c)).ToList());
        var h = await Lesson(page);
        await Reply(h, "Here is the idea. [BOARD note \"first try\"] Look.");
        await Fakes.Eventually(async () => await CuesAre(h, "note \"kept both\""));
        Assert.Equal(["fixed"], Verdicts(h));
        Assert.Contains(Events(h), k => k is SessionEvent.KindType.BoardSwap { Cue: "note \"first try\"", Fix: "note \"kept both\"" });
        Assert.True(Repairs(h).Count == 0, "a sure fix costs no call");
        await h.Typed("Okay.", "Go on.");
        var state = h.State(2);
        Assert.True(state.Contains("note \"first try\" was refused (bad-body: made up for the test), so the board drew note \"kept both\" in its place"), state);
        Assert.DoesNotContain("did NOT reach", state);
    }

    [Fact]
    public async Task ARefusedMarkIsDroppedBeforeItsWordAndTold()
    {
        var page = new TrialPage(cues => cues.Select(c =>
            c.StartsWith("point", StringComparison.Ordinal) ? TrialPage.Refused(c, "bad-target", "no part zz", fix: "point a:0", sure: false) : TrialPage.Ok(c)).ToList());
        var h = await Lesson(page);
        await Reply(h, "Here. [BOARD note \"first try\"; point zz] Look.");
        await Fakes.Eventually(async () => await CuesAre(h, "note \"first try\""));
        Assert.Equal(["dropped"], Verdicts(h));
        await h.Typed("Okay.", "Go on.");
        Assert.True(h.State(2).Contains("point zz: bad-target: no part zz (this may draw: point a:0)"), h.State(2));
        Assert.DoesNotContain(Events(h), k => k is SessionEvent.KindType.BoardRefused);  // nothing is refused after its word
        var entries = CueLog.Entries(h.Sink.Events, (await h.Engine.CurrentSnapshot()).BoardDrawings);
        Assert.Contains(entries, e => e.Cue == "note \"first try\"" && e.From == "left of [BOARD note \"first try\"; point zz]" && e.Seq is not null);
    }

    [Fact]
    public async Task AStaleAnswerIsIgnoredAndTheTagDrawsAsRead()
    {
        // The page tried it on a board older than the report the session holds.
        var page = new TrialPage(cues => cues.Select(c => TrialPage.Refused(c, "bad-body", "old board", fix: "note \"other\"")).ToList(), through: 0);
        var h = await Lesson(page);
        await h.Engine.BoardReport(new BoardReport(through: 3, figures: []));
        await Reply(h, "Here is the idea. [BOARD note \"first try\"] Look.");
        await Fakes.Eventually(async () => await CuesAre(h, "note \"first try\""));
        Assert.Equal(["stale"], Verdicts(h));
    }

    [Fact]
    public async Task NoAnswerLetsTheTagGoAsRead()
    {
        var page = new TrialPage(_ => null);
        var h = await Lesson(page);
        await Reply(h, "Here is the idea. [BOARD note \"first try\"] Look.");
        await Fakes.Eventually(async () => await CuesAre(h, "note \"first try\""));
        Assert.Equal(["none"], Verdicts(h));
    }

    // MARK: - The repair call

    [Fact]
    public async Task AFigureRefusedWithNoSureFixIsRepairedByOneShortCall()
    {
        var page = new TrialPage(cues => cues.Select(c =>
            c == "note \"first try\"" ? TrialPage.Refused(c, "bad-body", "made up for the test") : TrialPage.Ok(c)).ToList());
        var h = await Lesson(page);
        await Reply(h, "Here is the idea. [BOARD note \"first try\"] Look.", new ChatModelReplyBox("[BOARD note \"mended\"]"));
        await Fakes.Eventually(async () => await CuesAre(h, "note \"mended\""));
        Assert.Equal(["drawn"], Repairs(h));
        var call = h.Talker.Requests.First(r => r.Purpose == ChatRequest.PurposeType.BoardRepair);
        Assert.True(call.System.SequenceEqual(h.TalkerRequests[0].System), "the talker's own frozen system prompt, so the cache holds");
        Assert.True(call.Messages.Count == 1 && call.MaxTokens == InterviewEngine.RepairMaxTokens);
        var asked = call.Messages[0].Text;
        Assert.True(asked.Contains("The tag: [BOARD note \"first try\"]") && asked.Contains("note \"first try\": bad-body: made up for the test"), asked);
        Assert.True(asked.Contains("The sentence: Look."), $"the sentence the tag opens: {asked}");
        Assert.True(page.Trials.Count == 2, "the repaired tag is tried too");
        Assert.True(Events(h).Any(k => k is SessionEvent.KindType.ModelCall { Purpose: ChatRequest.PurposeType.BoardRepair }), "its cost is logged");
        var entries = CueLog.Entries(h.Sink.Events, (await h.Engine.CurrentSnapshot()).BoardDrawings);
        Assert.Contains(entries, e => e.Cue == "note \"mended\"" && e.From == "repair of [BOARD note \"first try\"]" && e.Seq is not null);
        Assert.Contains(entries, e => e.Cue == "note \"first try\"" && e.Preflight == "refused bad-body, repair: drawn");
    }

    [Fact]
    public async Task ARepairIsBoundedToOneTagAndItsStopIsMended()
    {
        // The provider stops at the tag's closing bracket and leaves it out: the engine puts it back.
        var page = new TrialPage(cues => cues.Select(c =>
            c == "note \"first try\"" ? TrialPage.Refused(c, "bad-body", "made up for the test") : TrialPage.Ok(c)).ToList());
        var h = await Lesson(page);
        await Reply(h, "Here is the idea. [BOARD note \"first try\"] Look.", new ChatModelReplyBox("[BOARD note \"mended\""));
        await Fakes.Eventually(async () => await CuesAre(h, "note \"mended\""));
        var call = h.Talker.Requests.First(r => r.Purpose == ChatRequest.PurposeType.BoardRepair);
        Assert.Equal(["]"], call.StopSequences);
        Assert.Equal(ThinkingMode.Disabled, call.Thinking);
        Assert.True(call.MaxTokens <= 200);
        Assert.Equal("[NONE]", InterviewEngine.ClosedTag("[NONE"));
        Assert.Equal("[BOARD point a:b]", InterviewEngine.ClosedTag("[BOARD point a:b]"));
    }

    [Fact]
    public async Task ARepairThePageRefusesTooDrawsNothingAndIsTold()
    {
        var page = new TrialPage(cues => cues.Select(c => TrialPage.Refused(c, "bad-body", "still wrong")).ToList());
        var h = await Lesson(page);
        await Reply(h, "Here is the idea. [BOARD note \"first try\"] Look.", new ChatModelReplyBox("[BOARD note \"mended\"]"));
        await Fakes.Eventually(() => Repairs(h).Count == 1);
        Assert.Equal(["refused by the board: bad-body"], Repairs(h));
        await Fakes.Settle(30);  // quiet: nothing more happens
        Assert.Empty(await h.Cues());
        await h.Typed("Okay.", "Go on.");
        Assert.True(h.State(2).Contains("note \"first try\": bad-body: still wrong"), h.State(2));
    }

    /// The page refuses a note whose numbers it can check (bad-number: a wrong sum, a working that corrects itself, a variable of the
    /// run given another value): the note is a figure, so its refusal is repaired, and the repair is told the page's reason.
    private const string WrongNumber = "the run has best at 3 at step 2 of 4 of the run, and the note says 10: write the value the run line gives";

    [Fact]
    public async Task ANoteWithAWrongNumberIsRepairedWithTheBoardsReason()
    {
        var page = new TrialPage(cues => cues.Select(c =>
            c == "note \"best so far is ten\"" ? TrialPage.Refused(c, "bad-number", WrongNumber) : TrialPage.Ok(c)).ToList());
        var h = await Lesson(page);
        await Reply(h, "Here is the idea. [BOARD note \"best so far is ten\"] Look.", new ChatModelReplyBox("[BOARD note \"best so far is three\"]"));
        await Fakes.Eventually(async () => await CuesAre(h, "note \"best so far is three\""));
        Assert.Equal(["drawn"], Repairs(h));
        var call = h.Talker.Requests.First(r => r.Purpose == ChatRequest.PurposeType.BoardRepair);
        Assert.True(call.Messages[0].Text.Contains($"bad-number: {WrongNumber}"), call.Messages[0].Text);
    }

    [Fact]
    public async Task ANoteThatStaysWrongIsToldWithTheBoardsReason()
    {
        var page = new TrialPage(cues => cues.Select(c => TrialPage.Refused(c, "bad-number", WrongNumber)).ToList());
        var h = await Lesson(page);
        await Reply(h, "Here is the idea. [BOARD note \"best is ten\"] Look.", new ChatModelReplyBox("[BOARD note \"best is eleven\"]"));
        await Fakes.Eventually(() => Repairs(h).Count == 1);
        Assert.Equal(["refused by the board: bad-number"], Repairs(h));
        Assert.Empty(await h.Cues());
        await h.Typed("Okay.", "Go on.");
        Assert.True(h.State(2).Contains($"note \"best is ten\": bad-number: {WrongNumber}"), h.State(2));
    }

    [Fact]
    public async Task ARepairThatAnswersNoneDrawsNothing()
    {
        var page = new TrialPage(cues => cues.Select(c => TrialPage.Refused(c, "bad-body", "no way")).ToList());
        var h = await Lesson(page);
        await Reply(h, "Here is the idea. [BOARD note \"first try\"] Look.", new ChatModelReplyBox("[NONE]"));
        await Fakes.Eventually(() => Repairs(h).SequenceEqual(["none"]));
        Assert.Empty(await h.Cues());
    }

    [Fact]
    public async Task ARepairTheReaderDropsDrawsNothing()
    {
        var page = new TrialPage(cues => cues.Select(c => TrialPage.Refused(c, "bad-body", "no way")).ToList());
        var h = await Lesson(page);
        await Reply(h, "Here is the idea. [BOARD note \"first try\"] Look.", new ChatModelReplyBox("[BOARD frobnicate everything]"));
        await Fakes.Eventually(() => Repairs(h).Count == 1);
        Assert.True(Repairs(h)[0].StartsWith("dropped by the reader", StringComparison.Ordinal), string.Join("|", Repairs(h)));
        Assert.Empty(await h.Cues());
    }

    [Fact]
    public async Task ARepairThatTimesOutLetsWhatPassedGo()
    {
        var gate = new Gate();
        var page = new TrialPage(cues => cues.Select(c =>
            c == "note \"first try\"" ? TrialPage.Refused(c, "bad-body", "slow") : TrialPage.Ok(c)).ToList());
        var h = await Lesson(page);
        var mark = "note \"other words\"";
        await Reply(h, $"Here is the idea. [BOARD note \"first try\"; {mark}] Look.", new ChatModelReplyBox(ScriptedChatModel.Reply.Text("[BOARD note \"late\"]", gate: gate)));
        await Fakes.Eventually(() => h.Talker.Requests.Any(r => r.Purpose == ChatRequest.PurposeType.BoardRepair));
        await Fakes.Settle(30);  // quiet: it waits for the repair
        Assert.True((await h.Cues()).Count == 0, "it waits for the repair");
        await h.Advance(InterviewEngine.RepairWait + 0.25);
        await Fakes.Eventually(async () => await CuesAre(h, mark));
        Assert.Equal(["timeout"], Repairs(h));
        gate.Open();
        await Fakes.Eventually(() => Repairs(h).SequenceEqual(["timeout", "late"]));
        Assert.True(await CuesAre(h, mark), "a late repair draws nothing");
    }

    [Fact]
    public async Task AHeldClearFallsWithItsRefusedFigure()
    {
        var page = new TrialPage(cues => cues.Select(c =>
            c == "clear" ? TrialPage.Refused(c, "held", "note \"first try\" would be refused")
            : c.StartsWith("note", StringComparison.Ordinal) ? TrialPage.Refused(c, "bad-body", "no way") : TrialPage.Ok(c)).ToList());
        var h = await Lesson(page);
        await h.Engine.BoardReport(new BoardReport(through: 0, figures: [new BoardReport.Figure(id: "g", form: "row", title: "g", made: "cue")]));
        await Reply(h, "Start again. [BOARD clear; note \"first try\"] Look.", new ChatModelReplyBox("[NONE]"));
        await Fakes.Eventually(() => Repairs(h).SequenceEqual(["none"]));
        await Fakes.Settle(30);  // quiet: the board keeps what it had
        Assert.True((await h.Cues()).Count == 0, "the board keeps what it had");
    }

    [Fact]
    public async Task AtMostTwoRepairsAReply()
    {
        var page = new TrialPage(cues => cues.Select(c => TrialPage.Refused(c, "bad-body", "no way")).ToList());
        var h = await Lesson(page);
        h.Talker.Enqueue("One. [BOARD note \"aa\"] Two. [BOARD note \"bb\"] Three. [BOARD note \"cc\"] Done.");
        h.Talker.Enqueue("[NONE]", "[NONE]", "[NONE]");
        await h.Engine.CandidateTyped("Show me.");
        await Fakes.Eventually(() => Repairs(h).Count == 3);
        Assert.Equal(["none", "none", "skipped"], Repairs(h).Order(StringComparer.Ordinal).ToList());
        Assert.Equal(2, h.Talker.Requests.Count(r => r.Purpose == ChatRequest.PurposeType.BoardRepair));
    }

    // MARK: - The reader's drops go to the repair too

    [Fact]
    public async Task AFigureTheReaderDropsAloneIsRepairedBeforeItsWord()
    {
        var page = new TrialPage(cues => cues.Select(TrialPage.Ok).ToList());
        var h = await Lesson(page);
        await Reply(h, "Here is the idea. [BOARD put a 1 2 3] Look.", new ChatModelReplyBox("[BOARD put a = 1 2 3]"));
        await Fakes.Eventually(async () => await CuesAre(h, "put a = 1 2 3"));
        Assert.Equal(["drawn"], Repairs(h));
        Assert.Equal(["repair"], Verdicts(h));
        var asked = h.Talker.Requests.First(r => r.Purpose == ChatRequest.PurposeType.BoardRepair).Messages[0].Text;
        Assert.True(asked.Contains("The tag: [BOARD put a 1 2 3]") && asked.Contains("put a 1 2 3: bad-format: put stops fitting its form"), $"the reader's hint: {asked}");
        Assert.True(page.Trials.Count == 1, "only the repaired tag is tried: the page had nothing to try before");
        await h.Typed("Okay.", "Go on.");
        Assert.False(h.State(2).Contains("put a 1 2 3: bad-format"), $"a mended cue is not told as dropped: {h.State(2)}");
    }

    [Fact]
    public async Task ATooLongNoteIsRepairedAndWhatPassedWaitsWithIt()
    {
        var page = new TrialPage(cues => cues.Select(TrialPage.Ok).ToList());
        var h = await Lesson(page);
        var @long = "note \"" + new string('w', CueGrammar.Shared.WordsMost + 10) + "\"";
        await Reply(h, $"Here is the idea. [BOARD note \"kept\"; {@long}] Look.", new ChatModelReplyBox("[BOARD note \"kept\"; note \"short\"]"));
        await Fakes.Eventually(async () => await CuesAre(h, "note \"kept\"", "note \"short\""));
        Assert.Equal(["drawn"], Repairs(h));
        Assert.True(page.Trials.Count == 2, "the tag as read is tried, then the repair");
    }

    [Fact]
    public async Task AReaderDropTheRepairCantMendIsToldAsBefore()
    {
        var page = new TrialPage(cues => cues.Select(TrialPage.Ok).ToList());
        var h = await Lesson(page);
        await Reply(h, "Here is the idea. [BOARD note \"kept\"; put a 1 2 3] Look.", new ChatModelReplyBox("[NONE]"));
        await Fakes.Eventually(() => Repairs(h).SequenceEqual(["none"]));
        await Fakes.Eventually(async () => await CuesAre(h, "note \"kept\""));
        await h.Typed("Okay.", "Go on.");
        Assert.True(h.State(2).Contains("put a 1 2 3: bad-format"), h.State(2));
    }

    [Fact]
    public async Task AMarkTheReaderDropsIsToldWithNoRepair()
    {
        var page = new TrialPage(cues => cues.Select(TrialPage.Ok).ToList());
        var h = await Lesson(page);
        await Reply(h, "Here is the idea. [BOARD note \"kept\"; pointer] Look.");
        await Fakes.Eventually(async () => await CuesAre(h, "note \"kept\""));
        Assert.Empty(Repairs(h));
        Assert.DoesNotContain(h.Talker.Requests, r => r.Purpose == ChatRequest.PurposeType.BoardRepair);
        await h.Typed("Okay.", "Go on.");
        Assert.True(h.State(2).Contains("pointer: bad-format"), h.State(2));
    }

    [Fact]
    public async Task ReaderDropsShareTheReplysRepairLimit()
    {
        var page = new TrialPage(cues => cues.Select(TrialPage.Ok).ToList());
        var h = await Lesson(page);
        h.Talker.Enqueue("One. [BOARD put a 1] Two. [BOARD put b 2] Three. [BOARD put c 3] Done.");
        h.Talker.Enqueue("[NONE]", "[NONE]", "[NONE]");
        await h.Engine.CandidateTyped("Show me.");
        await Fakes.Eventually(() => Repairs(h).Count == 3);
        Assert.Equal(["none", "none", "skipped"], Repairs(h).Order(StringComparer.Ordinal).ToList());
        Assert.Equal(2, h.Talker.Requests.Count(r => r.Purpose == ChatRequest.PurposeType.BoardRepair));
    }

    // MARK: - Timing

    /// The voice is never held for a trial: the sentence goes to speech while the trial is out; the drawing waits after its word
    /// for the trial, and never past its deadline.
    [Fact]
    public async Task TheVoiceIsNeverHeldAndADrawingWaitsOnlyUntilItsDeadline()
    {
        var gate = new Gate();
        var page = new TrialPage(cues => cues.Select(TrialPage.Ok).ToList(), gate: gate);
        var h = await Lesson(page, mode: IOMode.TextInVoiceOut);
        var output = h.Output!;
        h.Talker.Enqueue("Here is the idea. [BOARD note \"first try\"] Look at it.");
        await h.Engine.CandidateTyped("Show me.");
        await Fakes.Eventually("the sentence is spoken while the trial is out", () => output.Lines is [_, { FeedFinished: true }]);
        // The trial goes to the page from a task of its own, so it can land a moment after the sentence.
        await Fakes.Eventually("one trial", () => page.Trials.Count == 1);
        output.Progress(output.Lines[1].Id, "Here is the idea. Look");
        await Fakes.Eventually(async () => await h.Read(e => e.HeldDrawings.Count) == 1);
        await Fakes.Settle(30);  // quiet: its word came; it waits for the trial
        Assert.True((await h.Cues()).Count == 0, "its word came; it waits for the trial");
        await h.Advance(InterviewEngine.PreflightHold + 0.05);
        await Fakes.Eventually(async () => await CuesAre(h, "note \"first try\""));
        Assert.Equal(["late"], Verdicts(h));
        gate.Open();
        output.Complete(output.Lines[1].Id);
    }

    [Fact]
    public async Task ADrawingWhoseTrialAnswersInTimeGoesOnItsWord()
    {
        var gate = new Gate();
        var page = new TrialPage(cues => cues.Select(TrialPage.Ok).ToList(), gate: gate);
        var h = await Lesson(page, mode: IOMode.TextInVoiceOut);
        var output = h.Output!;
        h.Talker.Enqueue("Here is the idea. [BOARD note \"first try\"] Look at it.");
        await h.Engine.CandidateTyped("Show me.");
        await Fakes.Eventually(() => output.Lines is [_, { FeedFinished: true }]);
        output.Progress(output.Lines[1].Id, "Here is the idea. Look");
        await Fakes.Eventually(async () => await h.Read(e => e.HeldDrawings.Count) == 1);
        gate.Open();
        await Fakes.Eventually(async () => await CuesAre(h, "note \"first try\""));
        Assert.Equal(["ok"], Verdicts(h));
        output.Complete(output.Lines[1].Id);
    }

    /// A repair lands after its word: the word is heard, the repair is still out, and the repaired tag goes when it answers.
    [Fact]
    public async Task ARepairedDrawingLandsAfterItsWord()
    {
        var gate = new Gate();
        var page = new TrialPage(cues => cues.Select(c =>
            c == "note \"first try\"" ? TrialPage.Refused(c, "bad-body", "made up for the test") : TrialPage.Ok(c)).ToList());
        var h = await Lesson(page, mode: IOMode.TextInVoiceOut);
        var output = h.Output!;
        h.Talker.Enqueue("Here is the idea. [BOARD note \"first try\"] Look at it.");
        h.Talker.Enqueue(ScriptedChatModel.Reply.Text("[BOARD note \"mended\"]", gate: gate));
        await h.Engine.CandidateTyped("Show me.");
        await Fakes.Eventually(() => output.Lines is [_, { FeedFinished: true }]);
        output.Complete(output.Lines[1].Id);
        await Fakes.Eventually(async () => await h.Read(e => e.Utterance) is null);
        await Fakes.Settle(30);  // quiet: its word has passed; the repair is out
        Assert.True((await h.Cues()).Count == 0, "its word has passed; the repair is out");
        gate.Open();
        await Fakes.Eventually(async () => await CuesAre(h, "note \"mended\""));
        var drew = (await h.Engine.CurrentSnapshot()).BoardDrawings.Last();
        var said = await h.Read(e => e.Transcript.Last(t => t.Speaker == Speaker.Interviewer));
        Assert.True(drew.At >= said.Start, "drawn after the line began");
    }

    // MARK: - The trial request

    [Fact]
    public async Task ATrialListsWhatIsNotDrawnYetWithTheSeqsSent()
    {
        var page = new TrialPage(cues => cues.Select(TrialPage.Ok).ToList());
        var h = await Lesson(page);
        await Reply(h, "First. [BOARD note \"aa\"] Then.");
        await Fakes.Eventually(async () => await CuesAre(h, "note \"aa\""));
        // Drawn as seq 1 and not yet reported by the page: the next trial lists it with its seq.
        await Reply(h, "Second. [BOARD note \"bb\"] Then.");
        await Fakes.Eventually(() => page.Trials.Count == 2);
        var second = page.Trials[1];
        Assert.True(second["seqs"] == JSONValue.Parse("[1]"), second.CompactText);
        Assert.Equal(1, second["tags"]?.ArrayValue?.Count);
    }

    // MARK: - Typed effects

    [Fact]
    public async Task AReplacedFigureIsToldWithTheCueThatKeepsBoth()
    {
        var (facts, _) = CueTimingTests.WorkedLines(BoardRoom.Lesson, count: 1);
        var h = new CueHarness(facts, SessionPurpose.Learn, mode: IOMode.Text);
        await h.StartThroughIntro();
        var replaced = new BoardEffect(kind: "replaced", figure: "nums", parts: 4, fix: new BoardFix("put nums = 6 5 named nums-2", false));
        var aged = new BoardEffect(kind: "took-off", figure: "nums", id: "p1", reason: "aged");
        var answer = new BoardResponse
        {
            V = 1, Id = "t", Ok = true,
            Results = [new BoardResult("put nums = 6 5", ok: true, did: "replaced nums", effects: [new BoardEffect(kind: "made", figure: "nums"), replaced])],
        };
        await BoardPageAnswer.Applied(answer, 1, new CueTag("[BOARD put nums = 6 5]", [new Cue("put", "put nums = 6 5")]), h.Engine);
        await BoardPageAnswer.Replied(new BoardResponse { V = 1, Id = "t", Ok = true, Effects = [aged] }, h.Engine);
        await h.Typed("Okay.", "Go on.");
        var state = h.State(1);
        Assert.True(state.Contains("put nums = 6 5: nums was drawn again in place of the figure of that id; the 4 values it held are off the board; to keep both, write put nums = 6 5 named nums-2"), state);
        Assert.True(state.Contains("p1 on nums went off the board: no cue had touched it for a few replies"), state);
    }

    [Fact]
    public void AnInterviewIsToldOnlyOfAReplacedInput()
    {
        var gone = new BoardEffect(kind: "took-off", figure: "nums", id: "p1", reason: "most");
        Assert.Null(InterviewEngine.EffectLine("point nums:1", gone, interview: true));
        Assert.Equal("point nums:1: p1 on nums went off the board: a figure holds only so many marks, and a newer one came",
            InterviewEngine.EffectLine("point nums:1", gone, interview: false));
        var replaced = new BoardEffect(kind: "replaced", figure: "nums", parts: 1);
        Assert.Equal("see nums: nums was drawn again in place of the figure of that id; the 1 value it held are off the board",
            InterviewEngine.EffectLine("see nums", replaced, interview: true));
    }

    [Fact]
    public async Task APageRefusalAfterItsWordIsCountedAndToldWithItsFix()
    {
        var (facts, _) = CueTimingTests.WorkedLines(BoardRoom.Lesson, count: 1);
        var h = new CueHarness(facts, SessionPurpose.Learn, mode: IOMode.Text);
        await h.StartThroughIntro();
        var refused = new BoardResult("point zz", ok: false, code: "bad-target", hint: "no zz", fix: new BoardFix("point a", true));
        await BoardPageAnswer.Applied(new BoardResponse { V = 1, Id = "t", Ok = true, Results = [refused] }, 4,
            new CueTag("[BOARD point zz]", [new Cue("point", "point zz")]), h.Engine);
        Assert.Equal(new DrawingProblem("point zz", "bad-target", "no zz", new BoardFix("point a", true), 4), await h.Read(e => e.DrawingTrouble.LastOrDefault()));
        Assert.Equal("point zz: bad-target: no zz (this draws: point a)", (await h.Read(e => e.DrawingProblems)).LastOrDefault());
        Assert.Contains(Events(h), k => k is SessionEvent.KindType.BoardRefused { Cue: "point zz", Reason: "bad-target: no zz" });
    }

    [Fact]
    public async Task EachModelKeepsEightProblems()
    {
        var (facts, _) = CueTimingTests.WorkedLines(BoardRoom.Lesson, count: 1);
        var h = new CueHarness(facts, SessionPurpose.Learn, mode: IOMode.Text);
        await h.StartThroughIntro();
        for (var i = 0; i < 10; i++) await h.Engine.DrawingFailed($"point x{i}", $"bad-target: no x{i}");
        Assert.Equal(8, await h.Read(e => e.DrawingTrouble.Count));
        Assert.Equal(8, await h.Read(e => e.ThinkerTrouble.Count));
        Assert.Equal("point x2: bad-target: no x2", (await h.Read(e => e.DrawingProblems)).First());
    }
}

/// A scripted talker answer for a repair: a text, or a reply with a gate.
internal sealed class ChatModelReplyBox
{
    public readonly ScriptedChatModel.Reply Reply;
    public ChatModelReplyBox(string text) { Reply = ScriptedChatModel.Reply.Text(text); }
    public ChatModelReplyBox(ScriptedChatModel.Reply reply) { Reply = reply; }
}
