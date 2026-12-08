using static OpenGrind.Core.Tests.EngineGuardTests;
using System.Text.Json;

namespace OpenGrind.Core.Tests;

/// A board page for the drawer: a figure call is answered by `judge`, given the drawer's reply; a figure put up
/// is on the board from then on. A trial refuses a cue on a figure neither up nor among the trial's figures, as the page does.
internal sealed class DrawerPage
{
    private readonly Lock gate = new();
    private readonly List<JSONValue> calls = [];
    private readonly HashSet<string> up = [];
    private readonly Func<JSONValue, Dictionary<string, JSONValue>> judge;
    private readonly string effect;

    /// `effect` is the kind a figure put up answers: made, or replaced as over a placeholder card.
    public DrawerPage(string effect = "made", Func<JSONValue, Dictionary<string, JSONValue>>? judge = null)
    {
        this.judge = judge ?? (_ => new() { ["ok"] = true });
        this.effect = effect;
    }

    public List<JSONValue> Ops { get { lock (gate) return [.. calls]; } }
    public List<JSONValue> Figures => Ops.Where(o => o["op"]?.StringValue == "figure").ToList();
    public List<JSONValue> Trials => Ops.Where(o => o["op"]?.StringValue == "trial").ToList();

    /// A drawer's reply the fake page puts up, or refuses with `code`.
    public static string Reply(string what) => $$"""Here it is: {"id": "x", "form": "network", "says": "{{what}}"}""";

    /// A refusal in the judge's shape: `{"ok": false, "code": ..., "at": ..., "hint": ...}`.
    public static Dictionary<string, JSONValue> Refused(string code, string at, string hint) =>
        new() { ["ok"] = false, ["code"] = code, ["at"] = at, ["hint"] = hint };

    private static BoardResponse? Decode(Dictionary<string, JSONValue> body)
    {
        try { return JsonSerializer.Deserialize(new JSONValue.Object(body).CompactText, CoreJson.Default.BoardResponse); }
        catch (JsonException) { return null; }
    }

    public BoardPageCall Call => op =>
    {
        var json = JSONValue.Parse(JsonSerializer.SerializeToUtf8Bytes(new BoardRequest("t", op), CoreJson.Default.BoardRequest));
        lock (gate) calls.Add(json);
        switch (json["op"]?.StringValue)
        {
            case "figure":
            {
                var cue = json["cue"]?.StringValue ?? "";
                var result = new Dictionary<string, JSONValue>(judge(json["figure"] ?? JSONValue.NullValue));
                result["cue"] = cue;
                var named = json["named"]?.StringValue ?? "x";
                var trial = json["trial"]?.BoolValue == true;
                if (result.GetValueOrDefault("ok")?.BoolValue == true)
                {
                    result["did"] = $"drew {named}";
                    result["effects"] = new JSONValue.Array([new JSONValue.Object(new() { ["kind"] = effect, ["figure"] = named, ["parts"] = 1 })]);
                    if (!trial) lock (gate) up.Add(named);
                }
                var body = new Dictionary<string, JSONValue> { ["v"] = 1, ["id"] = "t", ["ok"] = true, ["drawn"] = new JSONValue.Object(result) };
                if (!trial)
                {
                    List<string> ids;
                    lock (gate) ids = up.Order(StringComparer.Ordinal).ToList();
                    var figures = ids.Select(id => (JSONValue)new JSONValue.Object(new()
                    {
                        ["id"] = id, ["form"] = "network", ["title"] = id, ["made"] = "drawer", ["marks"] = new JSONValue.Array([]),
                        ["groups"] = new JSONValue.Array([]),
                    })).ToList();
                    body["report"] = new JSONValue.Object(new() { ["through"] = 0, ["figures"] = new JSONValue.Array(figures), ["text"] = $"up: {figures.Count}" });
                }
                return Task.FromResult(Decode(body));
            }
            case "trial":
            {
                HashSet<string> known;
                lock (gate) known = [.. up];
                known.UnionWith((json["figures"]?.ArrayValue ?? []).Select(f => f["named"]?.StringValue).OfType<string>());
                List<JSONValue> Judged(JSONValue tag) =>
                    (tag["cues"]?.ArrayValue ?? []).Select(cue =>
                    {
                        var text = cue["text"]?.StringValue ?? "";
                        var verb = new string(text.TakeWhile(ch => ch != ' ').ToArray());
                        var c = new Cue(verb, text, CueReader.Args(verb, text));
                        if (verb != "draw" && CueFigures.Addressed(c).FirstOrDefault(a => !known.Contains(a) && a == "flow") is { } missing)
                            return (JSONValue)new JSONValue.Object(new() { ["cue"] = text, ["ok"] = false, ["code"] = "bad-target", ["hint"] = $"no figure {missing}" });
                        return new JSONValue.Object(new() { ["cue"] = text, ["ok"] = true, ["did"] = "done", ["effects"] = new JSONValue.Array([]) });
                    }).ToList();
                var tried = (json["tags"]?.ArrayValue ?? []).Select(t => (JSONValue)new JSONValue.Array(Judged(t))).ToList();
                tried.Add(new JSONValue.Array(Judged(json["tag"] ?? JSONValue.NullValue)));
                var body = new Dictionary<string, JSONValue> { ["v"] = 1, ["id"] = "t", ["ok"] = true, ["tried"] = new JSONValue.Array(tried), ["through"] = 0 };
                return Task.FromResult(Decode(body));
            }
            default:
                return Task.FromResult<BoardResponse?>(null);
        }
    };
}

/// The drawer wired into the app: a draw cue's call, its retry, needs-run, the deadline, the budget, the
/// interview's guard, cues on the drawn figure, and the voice that never waits for it. A scripted drawer, no paid call.
public class DrawerTests
{
    private const string Draw = "draw \"the parts of the service and how they link\" named flow";

    private static async Task<CueHarness> Lesson(DrawerPage page, ScriptedChatModel drawer, SessionPurpose purpose = SessionPurpose.Learn,
                                                 IOMode mode = IOMode.Text, ProblemDossier? dossier = null, Action<EngineSettings>? configure = null)
    {
        var (facts, _) = CueTimingTests.WorkedLines(purpose == SessionPurpose.Interview ? BoardRoom.Interview : BoardRoom.Lesson, count: 1);
        var h = new CueHarness(facts, purpose, mode: mode, dossier: dossier, drawer: drawer, configure: configure);
        await h.Engine.SetBoardPage(page.Call);
        await h.StartThroughIntro();
        await h.Engine.BoardReport(new BoardReport(through: 0, figures: []));
        return h;
    }

    private static async Task Reply(CueHarness h, string text)
    {
        h.Talker.Enqueue(text);
        var before = h.TalkerRequests.Count;
        await h.Engine.CandidateTyped("Can I see how it fits together?");
        await Fakes.Eventually("the reply ends", async () =>
        {
            var (run, line) = await h.Read(e => (e.Run, e.Utterance));
            return h.TalkerRequests.Count > before && run is null && line is null;
        });
    }

    private static List<(string Result, bool Retried, string? Figure)> Draws(CueHarness h) =>
        h.Sink.Events.Select(e => e.Kind as SessionEvent.KindType.BoardDraw).OfType<SessionEvent.KindType.BoardDraw>()
            .Select(d => (d.Result, d.Retried, d.Figure)).ToList();

    [Fact]
    public async Task AValidFigureGoesUpAndTheTeacherIsTold()
    {
        var drawer = new ScriptedChatModel();
        drawer.Enqueue(DrawerPage.Reply("fine"));
        var page = new DrawerPage();
        var h = await Lesson(page, drawer);
        await Reply(h, $"I'm sketching it. [BOARD {Draw}] Here it comes.");
        await Fakes.Eventually(() => Draws(h).Count == 1);
        Assert.Equal("drawn", Draws(h).First().Result);
        Assert.Equal("flow", Draws(h).First().Figure);
        Assert.False(Draws(h).First().Retried);
        var request = drawer.Requests.First();
        Assert.Equal(ChatRequest.PurposeType.Drawer, request.Purpose);
        Assert.Equal(new EngineSettings().Drawer.MaxTokens, request.MaxTokens);
        Assert.True(request.System.First().Text.Contains("REQUEST: the parts of the service and how they link", StringComparison.Ordinal));
        Assert.Equal(["Draw: the parts of the service and how they link"], request.Messages.Select(m => m.Text).ToList());
        var up = page.Figures.Last();
        Assert.Null(up["trial"]);  // the last figure call puts it up
        Assert.Equal("flow", up["named"]?.StringValue);
        Assert.Equal("fine", up["figure"]?["says"]?.StringValue);  // the first JSON object of the reply, as it came
        await h.Typed("Okay.", "Go on.");
        Assert.True(h.State(2).Contains("is up now, as flow"), h.State(2));
        Assert.Contains(h.Sink.Events, e => e.Kind is SessionEvent.KindType.ModelCall { Purpose: ChatRequest.PurposeType.Drawer });
    }

    [Fact]
    public async Task ARefusedFigureIsAskedAgainOnceWithTheHint()
    {
        var drawer = new ScriptedChatModel();
        drawer.Enqueue(DrawerPage.Reply("bad"), DrawerPage.Reply("fine"));
        var page = new DrawerPage(judge: figure =>
            figure["says"]?.StringValue == "bad" ? DrawerPage.Refused("bad-id", "network.edges[0].to", "no part is named db") : new() { ["ok"] = true });
        var h = await Lesson(page, drawer);
        await Reply(h, $"I'm sketching it. [BOARD {Draw}] Here it comes.");
        await Fakes.Eventually(() => Draws(h).Count == 1);
        Assert.Equal("drawn", Draws(h).First().Result);
        Assert.True(Draws(h).First().Retried);
        Assert.Equal(2, drawer.RequestCount);
        var retry = drawer.Requests[1].Messages;
        Assert.Equal(3, retry.Count);
        Assert.True(retry[1].Role == ChatMessage.RoleType.Assistant && retry[1].Text.Contains("\"bad\"", StringComparison.Ordinal));
        var refusal = JSONValue.Parse(retry[2].Text);
        Assert.True(refusal["code"]?.StringValue == "bad-id" && refusal["hint"]?.StringValue == "no part is named db");
    }

    [Fact]
    public async Task AFigureRefusedTwiceIsTold()
    {
        var drawer = new ScriptedChatModel();
        drawer.Enqueue(DrawerPage.Reply("bad"), DrawerPage.Reply("bad"));
        var page = new DrawerPage(judge: _ => DrawerPage.Refused("bad-body", "form", "a network holds nodes"));
        var h = await Lesson(page, drawer);
        await Reply(h, $"I'm sketching it. [BOARD {Draw}] Here it comes.");
        await Fakes.Eventually(() => Draws(h).Count == 1);
        Assert.Equal("refused", Draws(h).First().Result);
        Assert.True(drawer.RequestCount == 2, "one retry, no more");
        await h.Typed("Okay.", "Go on.");
        Assert.True(h.State(2).Contains("did NOT reach") && h.State(2).Contains("bad-body"), h.State(2));
    }

    [Fact]
    public async Task NeedsRunIsToldAndNeverRetried()
    {
        var drawer = new ScriptedChatModel();
        drawer.Enqueue(DrawerPage.Reply("run"));
        var page = new DrawerPage(judge: _ => DrawerPage.Refused("needs-run", "", "code works it out"));
        // A lesson with no outline: a stepped one carries on in stretches and repairs quietly (the test below).
        var h = await Lesson(page, drawer, dossier: Fixtures.SocraticDossier);
        await Reply(h, $"I'm sketching it. [BOARD {Draw}] Here it comes.");
        await Fakes.Eventually(() => Draws(h).Count == 1);
        Assert.Equal("needs-run", Draws(h).First().Result);
        Assert.Equal(1, drawer.RequestCount);
        await h.Typed("Okay.", "Go on.");
        Assert.True(h.State(2).Contains("needs-run: the drawer says this follows from other parts"), h.State(2));
        // The teacher had said it was sketching: it is told to say the sketch didn't come, not to move on in silence (20 Nov).
        Assert.True(h.State(2).Contains("first say in a few words that it didn't come"), h.State(2));
    }

    [Fact]
    public async Task ASteppedLessonRedrawsInItsNextStretch()
    {
        var drawer = new ScriptedChatModel();
        drawer.Enqueue(DrawerPage.Reply("run"));
        var page = new DrawerPage(judge: _ => DrawerPage.Refused("needs-run", "", "code works it out"));
        var h = await Lesson(page, drawer);
        await Reply(h, $"I'm sketching it. [BOARD {Draw}] Here it comes.");
        await Fakes.Eventually(() => Draws(h).Count == 1);
        await h.Typed("Okay.", "Go on.");
        // It carries on by itself, so a spoken repair would cost a stretch: it draws again inside the next one, and says
        // the sketch didn't come when they ask.
        Assert.True(h.State(2).Contains("needs-run: the drawer says this follows from other parts"), h.State(2));
        Assert.True(h.State(2).Contains("inside your next stretch") && h.State(2).Contains("unless they ask where it is"), h.State(2));
    }

    [Fact]
    public async Task AReplyWithNoJSONIsAskedAgain()
    {
        var drawer = new ScriptedChatModel();
        drawer.Enqueue("I can't draw that.", DrawerPage.Reply("fine"));
        var h = await Lesson(new DrawerPage(), drawer);
        await Reply(h, $"I'm sketching it. [BOARD {Draw}] Here it comes.");
        await Fakes.Eventually(() => Draws(h).Count == 1);
        Assert.Equal("drawn", Draws(h).First().Result);
        Assert.True(Draws(h).First().Retried);
    }

    [Fact]
    public async Task ADrawerPastItsDeadlineIsGivenUpAndItsWaitingCuesWithIt()
    {
        var gate = new Gate();
        var drawer = new ScriptedChatModel();
        drawer.Enqueue(ScriptedChatModel.Reply.Text(DrawerPage.Reply("fine"), gate: gate));
        var page = new DrawerPage();
        var h = await Lesson(page, drawer);
        await Reply(h, $"I'm sketching it. [BOARD {Draw}] Then look here. [BOARD point flow:db] This part.");
        Assert.DoesNotContain("point flow:db", await h.Cues());  // the point waits for the sketch
        await h.Advance(new EngineSettings().Drawer.Deadline + 0.5);
        await Fakes.Eventually(() => Draws(h).Count == 1);
        Assert.Equal("timeout", Draws(h).First().Result);
        gate.Open();
        await Fakes.Settle(50);  // quiet: a late reply puts nothing up
        Assert.True(page.Figures.Count == 0, "a late reply puts nothing up");
        Assert.DoesNotContain("point flow:db", await h.Cues());
        Assert.Contains("clear flow", await h.Cues());  // its placeholder card comes off
        await h.Typed("Okay.", "Go on.");
        Assert.True(h.State(2).Contains("did not come in time") && h.State(2).Contains("they saw its sketching card, which has come off"), h.State(2));
        Assert.True(h.State(2).Contains("point flow:db: not-shown"), h.State(2));
    }

    [Fact]
    public async Task APlaceholderStandsUnderTheSketchsIdUntilItsFigureTakesItsPlace()
    {
        var gate = new Gate();
        var drawer = new ScriptedChatModel();
        drawer.Enqueue(ScriptedChatModel.Reply.Text(DrawerPage.Reply("fine"), gate: gate));
        var page = new DrawerPage(effect: "replaced");
        var h = await Lesson(page, drawer);
        await Reply(h, $"I'm sketching it. [BOARD {Draw}] Here it comes.");
        var card = DrawPlaceholder.Note("the parts of the service and how they link", "flow");
        Assert.Equal("flow", card.Args["named"].StringValue);
        Assert.True(card.Args["words"].StringValue?.StartsWith("the parts of the service and how they link\n", StringComparison.Ordinal) == true, card.Text);
        await Fakes.Eventually(async () => (await h.Cues()).Contains(card.Text));
        var order = await h.Cues();
        Assert.True(order.IndexOf(card.Text) < order.IndexOf(Draw), "the card goes up at the draw's word, before it");
        gate.Open();
        await Fakes.Eventually(() => Draws(h).FirstOrDefault().Result == "drawn");
        Assert.Equal("flow", page.Figures.Last()["named"]?.StringValue);  // the figure goes up under the card's id
        Assert.DoesNotContain("clear flow", await h.Cues());
        await h.Typed("Okay.", "Go on.");
        Assert.True(h.State(2).Contains("is up now, as flow"), h.State(2));
        Assert.False(h.State(2).Contains("was drawn again"), $"taking the card's place is not told as a replacement: {h.State(2)}");
    }

    [Fact]
    public async Task ADrawWithNoNameTakesASketchIDForItsCardAndItsFigure()
    {
        var gate = new Gate();
        var drawer = new ScriptedChatModel();
        drawer.Enqueue(ScriptedChatModel.Reply.Text(DrawerPage.Reply("fine"), gate: gate));
        var page = new DrawerPage();
        var h = await Lesson(page, drawer);
        await Reply(h, "I'm sketching it. [BOARD draw \"the parts and their links\"] Here it comes.");
        await Fakes.Eventually(async () => (await h.Cues()).Contains("draw \"the parts and their links\" named sketch"));
        Assert.Contains(DrawPlaceholder.Note("the parts and their links", "sketch").Text, await h.Cues());
        gate.Open();
        await Fakes.Eventually(() => Draws(h).FirstOrDefault().Result == "drawn");
        Assert.Equal("sketch", page.Figures.Last()["named"]?.StringValue);
    }

    [Fact]
    public void ThePlaceholderShowsTheRequestWithoutDigitsCutAtASpace()
    {
        Assert.True(DrawPlaceholder.Shown("a box of 3 parts at level 0") == "", "a number left out beside words leaves no request words");
        Assert.Equal("", DrawPlaceholder.Shown("a 4 by 4 grid, row 2 with a mark"));
        Assert.Equal("a grid with a mark in each row", DrawPlaceholder.Shown("a grid with a mark in each row"));
        var bare = DrawPlaceholder.Note("a grid of 3 rows", "sketch");
        Assert.True(bare.Text == "note \"✎ …\" named sketch", $"only the sketching line: {bare.Text}");
        Assert.Equal("the \\x22front\\x22 door", DrawPlaceholder.Shown("the \"front\" door"));
        var shown = DrawPlaceholder.Shown(string.Concat(Enumerable.Repeat("word ", 40)));
        Assert.True(shown.EndsWith(" …", StringComparison.Ordinal) && Characters.Count(shown) < 90, shown);
        Assert.Equal("sketch-a", DrawPlaceholder.FreeID(["sketch"]));
        var card = DrawPlaceholder.Note("boxes", "sketch");
        Assert.True((card.Args["words"].StringValue ?? "").Split('\n', StringSplitOptions.RemoveEmptyEntries).Length == 2, $"the request, then the mark: {card.Text}");
    }

    [Fact]
    public async Task TheBudgetHoldsOneAtATimeAndAFewASession()
    {
        var gate = new Gate();
        var drawer = new ScriptedChatModel();
        drawer.Enqueue(ScriptedChatModel.Reply.Text(DrawerPage.Reply("fine"), gate: gate));
        var h = await Lesson(new DrawerPage(), drawer, configure: s => s.Drawer = s.Drawer with { PerSession = 1 });
        var second = "draw \"the states and the moves between them\" named states";
        await Reply(h, $"I'm sketching two. [BOARD {Draw}] And [BOARD {second}] that one.");
        // The drawer is asked from a task of its own, so its request can land a moment after the reply.
        await Fakes.Eventually("one in flight", () => drawer.RequestCount == 1);
        await Fakes.Settle();  // quiet: no second drawing is asked for
        Assert.True(drawer.RequestCount == 1, "only one");
        gate.Open();
        await Fakes.Eventually(() => Draws(h).Any(d => d.Result == "drawn"));
        await Reply(h, $"One more sketch. [BOARD {second}] Here.");
        Assert.True(drawer.RequestCount == 1, "the session's one is used");
        Assert.Equal(["over", "drawn", "over"], Draws(h).Select(d => d.Result).ToList());
        await h.Typed("Okay.", "Go on.");
        Assert.True(h.State(3).Contains("too-many: this session has had its 1 sketches"), h.State(3));
    }

    [Fact]
    public async Task AnInterviewNeverCallsTheDrawer()
    {
        var drawer = new ScriptedChatModel();
        drawer.Enqueue(DrawerPage.Reply("fine"));
        var page = new DrawerPage();
        var h = await Lesson(page, drawer, purpose: SessionPurpose.Interview);
        await Reply(h, $"Let me sketch it. [BOARD {Draw}] There.");
        await Fakes.Settle(50);  // quiet: nothing more happens
        Assert.Equal(0, drawer.RequestCount);
        Assert.Empty(page.Figures);
        Assert.Empty(Draws(h));
    }

    [Fact]
    public async Task CuesOnTheSketchWaitForItAndOthersGoAtOnce()
    {
        var gate = new Gate();
        var drawer = new ScriptedChatModel();
        drawer.Enqueue(ScriptedChatModel.Reply.Text(DrawerPage.Reply("fine"), gate: gate));
        var page = new DrawerPage();
        var h = await Lesson(page, drawer);
        await Reply(h, $"I'm sketching it. [BOARD {Draw}] Meanwhile [BOARD note \"the requests come in here\"] see this, and [BOARD point flow:db] this part.");
        // Before it lands: the draw and the note are drawn, the point waits, untried.
        await Fakes.Eventually(async () => (await h.Cues()).Contains("note \"the requests come in here\""));
        Assert.Contains(Draw, await h.Cues());
        Assert.DoesNotContain("point flow:db", await h.Cues());
        Assert.False(page.Trials.Any(t => t["tag"]?["text"]?.StringValue?.Contains("point flow:db", StringComparison.Ordinal) == true), "not tried before its figure is known");
        var held = await h.Read(e => e.HeldDrawings.Count);
        Assert.True(held == 0, "nothing else waits behind it");
        gate.Open();
        await Fakes.Eventually(async () => (await h.Cues()).Contains("point flow:db"));
        Assert.Equal("drawn", Draws(h).First().Result);
        var order = await h.Cues();
        Assert.True(order.IndexOf("note \"the requests come in here\"") < order.IndexOf("point flow:db"));
        // After it lands, a cue on it is tried and drawn like any other.
        await Reply(h, "Now [BOARD highlight flow:db] this part.");
        await Fakes.Eventually(async () => (await h.Cues()).Contains("highlight flow:db"));
        var last = page.Trials.Last();
        Assert.Equal("[BOARD highlight flow:db]", last["tag"]?["text"]?.StringValue);
        Assert.Contains(h.Sink.Events, e => e.Kind is SessionEvent.KindType.BoardTrial { Tag: "[BOARD highlight flow:db]", Verdict: "ok" });
    }

    [Fact]
    public async Task AFigureThatCameBeforeItsWordIsTriedFirst()
    {
        // The reply is spoken: the drawer answers before the voice reaches the draw cue, so its figure is tried first and put up
        // once the cue is drawn.
        var drawer = new ScriptedChatModel();
        drawer.Enqueue(DrawerPage.Reply("fine"));
        var page = new DrawerPage();
        var h = await Lesson(page, drawer, mode: IOMode.TextInVoiceOut);
        var output = h.Output!;
        h.Talker.Enqueue($"First a word. Then I'm sketching it. [BOARD {Draw}] Here it is.");
        await h.Engine.CandidateTyped("Can I see it?");
        await Fakes.Eventually(() => page.Figures.Count >= 1);
        Assert.True(page.Figures.Count == 1, string.Join("|", page.Ops.Select(o => o.CompactText)));
        Assert.True(page.Figures[0]["trial"]?.BoolValue == true, "tried while its word is still to come");
        Assert.DoesNotContain(Draw, await h.Cues());
        // A trial meanwhile carries the figure that came, so a cue on it is tried on it.
        await Fakes.Eventually(async () => await h.Read(e => e.DrawerFiguresForTrial().Count) == 1);
        var point = new Cue("point", "point flow:db", CueReader.Args("point", "point flow:db"));
        await h.Engine.Actor.Run(() => h.Engine.StartTrial(new CueTag("[BOARD point flow:db]", [point]), ""));
        await Fakes.Eventually(() => page.Trials.Any(t => t["tag"]?["text"]?.StringValue == "[BOARD point flow:db]"));
        var trial = page.Trials.Last(t => t["tag"]?["text"]?.StringValue == "[BOARD point flow:db]");
        Assert.Equal("flow", trial["figures"]?.ArrayValue?.First()["named"]?.StringValue);
        Assert.Null(trial["figures"]?.ArrayValue?.First()["trial"]);
        await Fakes.Eventually(() => h.Sink.Events.Any(e => e.Kind is SessionEvent.KindType.BoardTrial { Tag: "[BOARD point flow:db]", Verdict: "ok" }));
        // The voice goes on to the end of the line; the cue is drawn there, and its figure goes up after it.
        await Fakes.Eventually(() => output.Lines.LastOrDefault()?.FeedFinished == true);
        output.Complete(output.Lines.Last().Id);
        await Fakes.Eventually(() => Draws(h).FirstOrDefault().Result == "drawn");
        Assert.Null(page.Figures.Last()["trial"]);  // put up once its cue was drawn
        Assert.False((await h.Cues()).Any(c => c.StartsWith("note ", StringComparison.Ordinal)), "a figure that came before its word needs no placeholder");
    }

    [Fact]
    public async Task TheVoiceNeverWaitsForTheDrawer()
    {
        var gate = new Gate();
        var drawer = new ScriptedChatModel();
        drawer.Enqueue(ScriptedChatModel.Reply.Text(DrawerPage.Reply("fine"), gate: gate));
        var h = await Lesson(new DrawerPage(), drawer, mode: IOMode.TextInVoiceOut);
        await h.Typed("Show me the design.", $"I'm sketching it. [BOARD {Draw}] It shows each part. Then we walk it.");
        // The line was spoken to its end while the drawer has not answered.
        Assert.Empty(Draws(h));
        Assert.Equal(1, drawer.RequestCount);
        await h.Typed("Okay.", "Good.");
        gate.Open();
        await Fakes.Eventually(() => Draws(h).FirstOrDefault().Result == "drawn");
    }

    [Fact]
    public async Task TheSaidNumbersAreTheLearnersNumbersInTheRequest()
    {
        var h = await Lesson(new DrawerPage(), new ScriptedChatModel());
        await h.Typed("Say we take 40 requests a second and 3 servers.", "Good.");
        var said = await h.Read(e => e.DrawSaid("forty is 40 a second over 3 servers, and 7 more"));
        Assert.Equal(new Dictionary<string, double> { ["said_1"] = 40, ["said_2"] = 3 }, said);
        Assert.Equal("said_1 = 40, said_2 = 3", InterviewEngine.SaidLine(said));
        Assert.Equal("none", InterviewEngine.SaidLine([]));
    }

    [Fact]
    public void TheFirstJSONObjectIsRead()
    {
        Assert.Equal(JSONValue.Parse("""{"a": "}{", "b": {"c": 1}}"""), InterviewEngine.FirstJSONObject("""Sure. {"a": "}{", "b": {"c": 1}} and {"d": 2}"""));
        Assert.Null(InterviewEngine.FirstJSONObject("no object here"));
        Assert.Equal(JSONValue.Parse("""{"ok": true}"""), InterviewEngine.FirstJSONObject("""{broken {"ok": true}"""));
    }
}
