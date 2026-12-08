using System.Diagnostics;
using System.Globalization;

namespace OpenGrind.Core;

/// A draw cue's call to the drawer, from its reading until its figure is up or given up.
internal sealed record PendingDraw
{
    internal abstract record StateType
    {
        private StateType() { }

        /// A call to the drawer is out.
        public sealed record Asking : StateType;
        /// Its reply is with the page: tried before the cue's word, put up after.
        public sealed record Trying : StateType;
        /// Its reply passed the page's trial and waits for the draw cue to be drawn.
        public sealed record Ready(JSONValue Value) : StateType;
    }

    /// Cues read after the draw that reach its figure, by the tag each was read in: drawn once the figure is up.
    internal sealed record WaitingType
    {
        public string Tag { get; set; }
        public List<Cue> Cues { get; set; }

        public WaitingType(string tag, List<Cue> cues)
        {
            Tag = tag; Cues = cues;
        }
    }

    public int Number { get; set; }
    /// The draw cue's text as the reader kept it.
    public string Cue { get; set; }
    public string Request { get; set; }
    public string? Named { get; set; }
    public Dictionary<string, double> Said { get; set; }
    public string System { get; set; }
    public StateType State { get; set; }
    public double Deadline { get; set; }
    /// Swift's `ContinuousClock.Instant`: a `Stopwatch` timestamp.
    public long Started { get; set; }
    public bool Retried { get; set; }
    /// The drawer's last reply, for the one retry's conversation.
    public string? Reply { get; set; }
    public Usage Usage { get; set; } = new();
    public double? Cost { get; set; } = 0;
    public List<WaitingType> Waiting { get; set; } = [];
    /// Its placeholder card went up at the cue's word (`formats/sheet.json` session.sketching): the figure takes its place, or
    /// it is taken off when none comes.
    public bool Placeholder { get; set; }

    public PendingDraw(int number, string cue, string request, string? named, Dictionary<string, double> said, string system, StateType state,
                       double deadline, long started)
    {
        Number = number; Cue = cue; Request = request; Named = named; Said = said; System = system; State = state; Deadline = deadline;
        Started = started;
    }

    public bool IsReady => State is StateType.Ready;
}

/// The drawer: a draw cue the reader keeps starts one call to the drawer's model at
/// once, while its sentence is still to be spoken. Its reply is tried on the page before the cue's word and put up after it,
/// asked again once with the page's hint when refused. Nothing waits for it: the voice goes on, and so do the drawings on other
/// figures. Cues on its figure wait for it, up to its deadline. The teacher is told on its next turn that the sketch is up, or why
/// not. One draw at a time, a few a session, never in an interview.
public sealed partial class InterviewEngine
{
    // MARK: - Admitting a draw

    /// The draw cues of a tag's kept cues, held to the budget: one at a time, `DrawerSettings.perSession` a session, and only where
    /// the room may ask the drawer. Each admitted draw is asked at once; each over the budget is dropped.
    internal (List<Cue> Kept, List<Drop> Drops) AdmitDraws(List<Cue> cues)
    {
        if (!cues.Any(c => c.Verb == "draw")) return (cues, []);
        List<Cue> kept = [];
        List<Drop> drops = [];
        foreach (var each in cues)
        {
            var cue = each;
            if (cue.Verb != "draw") { kept.Add(cue); continue; }
            // Rights already refuse a draw in an interview, and in help before the solution; the call is guarded all the same.
            if (!(BoardRoom != BoardRoom.Interview && Config.DrawingPolicy.IsTeaching && VerbsNow([]).Contains("draw")))
            {
                drops.Add(new Drop(cue.Text, Drop.CodeType.NoRight, "the drawer is not asked here"));
                continue;
            }
            if (Draws.FirstOrDefault() is { } busy)
            {
                drops.Add(new Drop(cue.Text, Drop.CodeType.TooMany, $"one sketch is drawn at a time, and {busy.Named ?? "the last one"} is still on its way; ask again once it is up"));
                LogDrawOver(cue.Text);
                continue;
            }
            if (!(DrawsAsked < Settings.Drawer.PerSession))
            {
                drops.Add(new Drop(cue.Text, Drop.CodeType.TooMany, $"this session has had its {Settings.Drawer.PerSession} sketches; show it with values, a view or a note"));
                LogDrawOver(cue.Text);
                continue;
            }
            // A draw with no named takes a sketch id of the formats', so its placeholder and its figure share one id.
            if (CueFigures.DrawNamed(cue.Text) is null && DrawPlaceholder.FreeID(FiguresKnown()) is { } id)
            {
                cue = cue with { Text = cue.Text + $" named {id}" };
            }
            if (!StartDraw(cue))
            {
                drops.Add(new Drop(cue.Text, Drop.CodeType.NoRight, "the drawer can't be asked in this session"));
                continue;
            }
            kept.Add(cue);
        }
        return (kept, drops);
    }

    /// The ids on the board by the page's last report, the figures of tags not drawn yet, and the sketches on their way.
    internal HashSet<string> FiguresKnown()
    {
        var ids = (BoardReportLatest?.Figures ?? []).SelectMany(f => new[] { f.Id }.Concat(f.Members ?? [])).ToHashSet();
        foreach (var pending in TagsNotDrawn())
        {
            foreach (var cue in pending.Tag.Cues) { if (CueFigures.Made(cue) is { } id) ids.Add(id); }
        }
        foreach (var draw in Draws) { if (draw.Named is { } id) ids.Add(id); }
        return ids;
    }

    private void LogDrawOver(string cue)
    {
        Log(new SessionEvent.KindType.BoardDraw(cue, "over", 0, 0, 0, 0, false, null));
    }

    /// The learner's numbers in a draw's request (`formats/figure.json` numbers.said): each number written in the request that the
    /// learner said, by a name of its own, which the drawer binds as a given value.
    internal Dictionary<string, double> DrawSaid(string request)
    {
        var given = CueReader.GivenValues(LearnerTexts());
        var output = new Dictionary<string, double>();
        var values = new List<double>();
        foreach (var number in CueReader.NumberValues(request))
        {
            double? said = null;
            foreach (var v in number.Values)
            {
                if (given.Values.Any(g => CueReader.Same(v, g))) { said = v; break; }
            }
            said ??= given.Literals.Contains(number.Literal.Replace(",", "")) ? number.Base : null;
            if (said is not { } value || values.Any(x => CueReader.Same(x, value))) continue;
            values.Add(value);
            output[$"said_{values.Count}"] = value;
        }
        return output;
    }

    /// The SAID line of the drawer's prompt: each name with its number, or none.
    internal static string SaidLine(Dictionary<string, double> said)
    {
        if (said.Count == 0) return "none";
        // `localizedStandardCompare`: the names are all said_<n>, so the shorter number comes first.
        return string.Join(", ", said.OrderBy(pair => pair.Key.Length).ThenBy(pair => pair.Key, StringComparer.Ordinal).Select(pair =>
        {
            var value = pair.Value;
            var whole = Math.Round(value, MidpointRounding.AwayFromZero) == value && Math.Abs(value) < 1e15;
            return $"{pair.Key} = {(whole ? ((long)value).ToString(CultureInfo.InvariantCulture) : SwiftDouble.Description(value))}";
        }));
    }

    /// Asks the drawer for a draw cue's figure; false when its prompt can't be made.
    internal bool StartDraw(Cue cue)
    {
        if (Config.Board is not { } board) return false;
        var request = CueFigures.DrawRequest(cue.Text);
        var said = DrawSaid(request);
        string system;
        try
        {
            system = DrawerPrompt.Text(new SheetFacts(board.Facts), BoardRoom, request, SaidLine(said));
        }
        catch (Exception error)
        {
            LogGuard($"no drawer prompt for {cue.Text}: {error.Message}");
            return false;
        }
        DrawsAsked += 1;
        DrawNumber += 1;
        var draw = new PendingDraw(DrawNumber, cue.Text, request, CueFigures.DrawNamed(cue.Text), said, system, new PendingDraw.StateType.Asking(),
                                   Now + Settings.Drawer.Deadline, Stopwatch.GetTimestamp());
        Draws.Add(draw);
        LogGuard($"asked the drawer for {cue.Text}");
        CallDrawer(draw, [ChatMessage.User($"Draw: {request}")]);
        var clock = Deps.Clock;
        var number = draw.Number;
        var deadline = draw.Deadline;
        Actor.Spawn(async ct =>
        {
            try { await clock.Sleep(deadline, ct); } catch (OperationCanceledException) { }
            DrawDeadline(number);
        });
        return true;
    }

    /// One call to the drawer's model: plain output, the prompt as a cached system block, low effort, thinking off (13 Nov).
    private void CallDrawer(PendingDraw draw, List<ChatMessage> messages)
    {
        var request = new ChatRequest(Settings.DrawerModelInUse, [new SystemBlock(draw.System, cache: true)], messages,
                                      Settings.Drawer.MaxTokens, ChatRequest.PurposeType.Drawer, thinking: ThinkingMode.Disabled,
                                      effort: Settings.DrawerEffort ?? Effort.Low);
        var model = Deps.Drawer ?? Deps.Thinker;
        var number = draw.Number;
        Actor.Spawn(async () =>
        {
            (ChatCompletion? Completion, Exception? Error) result;
            try { result = (await model.Complete(request), null); } catch (Exception error) { result = (null, error); }
            DrawerReplied(number, result);
        });
    }

    internal int? DrawIndex(int number)
    {
        var i = Draws.FindIndex(d => d.Number == number);
        return i < 0 ? null : i;
    }

    // MARK: - The drawer's reply

    /// The drawer answered: its first JSON object goes to the page, tried while the cue's word is still to come.
    /// `result` is Swift's `Result<ChatCompletion, Error>`: the completion, or the error.
    internal void DrawerReplied(int number, (ChatCompletion? Completion, Exception? Error) result)
    {
        if (result.Completion is { } done)
        {
            Usage.Record(done.Usage, done.Model, ChatRequest.PurposeType.Drawer);
            Log(new SessionEvent.KindType.ModelCall(ChatRequest.PurposeType.Drawer, done.Model, done.Usage, done.StopReason,
                                                    done.TimeToFirstToken, done.TotalTime));
        }
        if (Ended || DrawIndex(number) is not { } i || Draws[i].State is not PendingDraw.StateType.Asking) return;
        if (result.Completion is not { } completion)
        {
            FinishDraw(i, "error", $"not drawn: the drawer's call failed ({result.Error?.Message})");
            return;
        }
        Draws[i].Usage = Draws[i].Usage + completion.Usage;
        if (Pricing.Cost(completion.Usage, completion.Model) is { } cost && Draws[i].Cost is { } sum) Draws[i].Cost = sum + cost; else Draws[i].Cost = null;
        Draws[i].Reply = completion.Text;
        if (FirstJSONObject(completion.Text) is not { } figure)
        {
            Refused(i, new BoardResult(Draws[i].Cue, ok: false, code: "bad-format", at: "",
                                       hint: "the reply held no JSON object: answer with one JSON object and nothing else"));
            return;
        }
        PutDrawn(i, figure);
    }

    /// Whether a draw's cue has been drawn, or will never be: it is no longer among the tags waiting for their word.
    internal bool DrawCueGone(PendingDraw draw) =>
        !TagsNotDrawn().Any(t => t.Seq is null && t.Tag.Cues.Any(c => c.Text == draw.Cue));

    /// The drawer's figure to the page: tried while its cue's word is still to come, put up once it has been drawn.
    private void PutDrawn(int i, JSONValue figure)
    {
        if (BoardPage is not { } page)
        {
            FinishDraw(i, "error", "not drawn: the board can't take a sketch now");
            return;
        }
        var draw = Draws[i];
        var trial = !DrawCueGone(draw);
        Draws[i].State = new PendingDraw.StateType.Trying();
        var call = new DrawerFigure(draw.Cue, figure, draw.Named, draw.Said, trial);
        var number = draw.Number;
        Actor.Spawn(async () =>
        {
            var response = await page(new BoardRequest.OpType.Figure(call));
            FigureAnswered(number, figure, trial, response);
        });
    }

    /// The page's answer to a figure call.
    internal void FigureAnswered(int number, JSONValue figure, bool trial, BoardResponse? response)
    {
        if (Ended || DrawIndex(number) is not { } i || Draws[i].State is not PendingDraw.StateType.Trying) return;
        if (response?.Drawn is not { } drawn)
        {
            FinishDraw(i, "error", "not drawn: the board did not answer for the sketch");
            return;
        }
        if (!drawn.Ok) { Refused(i, drawn); return; }
        if (trial)
        {
            Draws[i].State = new PendingDraw.StateType.Ready(figure);
            SendReadyDraws();
            return;
        }
        Landed(i, drawn, response.Report);
    }

    /// A refused figure: needs-run is the drawer's own answer, told and never retried; any other refusal is asked again once with
    /// the page's refusal appended, as measured; a second refusal is told.
    private void Refused(int i, BoardResult result)
    {
        var code = result.Code ?? "refused";
        if (code == "needs-run")
        {
            var verbs = VerbsNow([]);
            var ways = new[] { "run", "step", "try" }.Where(verbs.Contains).ToList();
            var how = ways.Count == 0 ? "say it in words, or put the values you have" : $"show it by code: {string.Join(", ", ways)}";
            FinishDraw(i, "needs-run", $"needs-run: the drawer says this follows from other parts, which code works out; {how}");
            return;
        }
        if (Draws[i].Retried || Draws[i].Reply is not { } reply)
        {
            FinishDraw(i, Draws[i].Retried ? "refused" : "unreadable", $"{code}: the sketch was refused twice ({result.Hint ?? ""}); draw it with values, a view or a note");
            return;
        }
        Draws[i].Retried = true;
        Draws[i].State = new PendingDraw.StateType.Asking();
        var refusal = new Dictionary<string, JSONValue>
        {
            ["code"] = new JSONValue.String(code), ["at"] = new JSONValue.String(result.At ?? ""), ["hint"] = new JSONValue.String(result.Hint ?? ""),
        };
        if (refusal["hint"].Equals(new JSONValue.String(""))) refusal.Remove("hint");
        LogGuard($"asked the drawer again for {Draws[i].Cue}: {code} at {result.At ?? ""}: {result.Hint ?? ""}");
        CallDrawer(Draws[i], [ChatMessage.User($"Draw: {Draws[i].Request}"), ChatMessage.Assistant(reply), ChatMessage.User(new JSONValue.Object(refusal).CompactText)]);
    }

    /// Draws whose figure passed the trial go up once their cue has been drawn. Asked whenever a drawing goes and a reply starts.
    internal void SendReadyDraws()
    {
        // Swift walks a copy of `draws`: a draw finished on the way doesn't change the walk.
        foreach (var draw in Draws.ToList())
        {
            if (draw.State is not PendingDraw.StateType.Ready ready || !DrawCueGone(draw) || DrawIndex(draw.Number) is not { } i) continue;
            PutDrawn(i, ready.Value);
        }
    }

    /// The figure is up: the page's report and effects are taken, the teacher is told, and the cues that waited for it follow.
    private void Landed(int i, BoardResult drawn, BoardReport? report)
    {
        var draw = Draws[i];
        var id = drawn.Effects?.FirstOrDefault(e => new[] { "made", "replaced", "shown" }.Contains(e.Kind))?.Figure ?? draw.Named ?? "the sketch";
        if (report is not null) BoardReport(report);
        // The placeholder card it took the place of is no figure the teacher drew: its replacement is not told.
        if (drawn.Effects?.Where(e => !(draw.Placeholder && e.Kind == "replaced" && e.Figure == draw.Named)).ToList() is { } effects)
        {
            BoardEffects(draw.Cue, effects);
        }
        NoteBoardNews($"the sketch you asked for with {draw.Cue} is up now, as {id}; name it as {id} to mark or point at it");
        foreach (var w in draw.Waiting)
        {
            var tag = new CueTag(w.Tag, w.Cues);
            Log(new SessionEvent.KindType.CuesRead(w.Tag, w.Cues.Select(c => c.Text).ToList(), []));
            InterviewerDrawings.Add(new InterviewerDrawing(InterviewerDrawings.Count + 1, Elapsed, new BoardDrawing.CuesCase(tag)));
            Log(new SessionEvent.KindType.InterviewerDrew(tag.Text));
        }
        Draws[i].Waiting = [];
        FinishDraw(i, "drawn", null, figure: id);
    }

    /// The deadline passed: a draw not up yet is given up, unless the page is putting it up now.
    internal void DrawDeadline(int number)
    {
        if (Ended || DrawIndex(number) is not { } i) return;
        if (Draws[i].State is PendingDraw.StateType.Trying && DrawCueGone(Draws[i])) return;
        FinishDraw(i, "timeout", "not drawn: the sketch did not come in time; draw it with values, a view or a note");
    }

    /// A draw ends: logged with its cost, told when it drew nothing, and the cues that waited for it dropped and told.
    private void FinishDraw(int i, string result, string? tell, string? figure = null)
    {
        var draw = Draws[i];
        Draws.RemoveAt(i);
        var ms = Milliseconds(draw.Started);
        Log(new SessionEvent.KindType.BoardDraw(draw.Cue, result, ms, draw.Usage.InputTokens + draw.Usage.CacheReadTokens + draw.Usage.CacheWriteTokens,
                                                draw.Usage.OutputTokens, draw.Cost, draw.Retried, figure));
        if (tell is not null)
        {
            LogGuard($"the drawer drew nothing for {draw.Cue} ({result})");
            // They saw the sketching card go up and come off: the teacher is told so, as it is told what else the board did.
            NoteDrawingProblem(draw.Cue, draw.Placeholder ? $"{tell}; they saw its sketching card, which has come off" : tell);
            if (draw.Placeholder && draw.Named is { } named) TakeOffPlaceholder(named);
            foreach (var w in draw.Waiting)
            {
                var drops = w.Cues.Select(c => new Drop(c.Text, Drop.CodeType.NotShown, $"it waited for the sketch {draw.Named ?? ""}, which never went up")).ToList();
                foreach (var drop in drops)
                {
                    LogGuard($"dropped a cue ({RawEnum.Of(drop.Code)}: {drop.Hint}): {drop.Cue}");
                    NoteDrawingProblem(drop.Cue, $"{RawEnum.Of(drop.Code)}: {drop.Hint}");
                }
                Log(new SessionEvent.KindType.CuesRead(w.Tag, [], drops));
            }
        }
        Publish();
    }

    /// A placeholder whose figure never came is taken off the board by a clear of its id, as a drawing of its own.
    private void TakeOffPlaceholder(string id)
    {
        var text = $"clear {id}";
        var cue = new Cue("clear", text, CueReader.Args("clear", text));
        var tag = new CueTag(TagText([cue]), [cue]);
        LogGuard($"the placeholder {id} comes off: its sketch never came");
        Log(new SessionEvent.KindType.CuesRead(tag.Text, [text], []));
        InterviewerDrawings.Add(new InterviewerDrawing(InterviewerDrawings.Count + 1, Elapsed, new BoardDrawing.CuesCase(tag)));
        Log(new SessionEvent.KindType.InterviewerDrew(tag.Text));
    }

    // MARK: - Cues on a figure still being drawn

    /// The drawings whose cues reach the figure of a draw not up yet: those cues wait for it, apart, and the rest go on. A draw
    /// whose figure has not come by its word goes with its placeholder card before it (`formats/sheet.json` session.sketching).
    /// Nil when nothing is left to go now.
    internal BoardDrawing? HoldForDraws(BoardDrawing drawing)
    {
        if (drawing is not BoardDrawing.CuesCase c || Draws.Count == 0) return drawing;
        var tag = c.Tag;
        var rest = new List<Cue>();
        var placed = false;
        foreach (var cue in tag.Cues)
        {
            if (cue.Verb == "draw" && Draws.FindIndex(d => d.Cue == cue.Text) is var i && i >= 0 && Draws[i].Named is { } named && !Draws[i].IsReady)
            {
                rest.Add(DrawPlaceholder.Note(Draws[i].Request, named));
                Draws[i].Placeholder = true;
                placed = true;
                LogGuard($"the placeholder for {cue.Text} goes up as {named}");
            }
            if (cue.Verb != "draw")
            {
                var k = Draws.FindIndex(d => d.Named is { } n && CueFigures.Addressed(cue).Contains(n));
                if (k >= 0)
                {
                    var w = Draws[k].Waiting.FindIndex(x => x.Tag == tag.Text);
                    if (w >= 0) Draws[k].Waiting[w].Cues.Add(cue); else Draws[k].Waiting.Add(new PendingDraw.WaitingType(tag.Text, [cue]));
                    LogGuard($"{cue.Text} waits for the sketch {Draws[k].Named ?? ""}");
                    continue;
                }
            }
            rest.Add(cue);
        }
        if (!(rest.Count != tag.Cues.Count || placed)) return drawing;
        if (rest.Count == 0) return null;
        var left = new CueTag(TagText(rest), rest);
        Log(new SessionEvent.KindType.CuesRead(left.Text, rest.Select(r => r.Text).ToList(), []));
        return new BoardDrawing.CuesCase(left);
    }

    /// Whether a tag reaches the figure of a draw whose figure has not passed the page's trial yet: it is not tried before then,
    /// since the page can't know the figure.
    internal bool ReachesUnknownSketch(CueTag tag) => Draws.Any(d =>
    {
        if (d.Named is not { } named) return false;
        if (d.State is PendingDraw.StateType.Ready) return false;
        return tag.Cues.Any(c => c.Verb != "draw" && CueFigures.Addressed(c).Contains(named));
    });

    /// The drawer's figures that passed and are not up yet, for a trial: the page puts them up on its copy first.
    internal List<DrawerFigure> DrawerFiguresForTrial() =>
        Draws.Where(d => d.State is PendingDraw.StateType.Ready)
             .Select(d => new DrawerFigure(d.Cue, ((PendingDraw.StateType.Ready)d.State).Value, d.Named, d.Said))
             .ToList();

    // MARK: - Reading the reply

    /// The first JSON object in a text: from its first `{` to the brace that closes it, strings read whole.
    internal static JSONValue? FirstJSONObject(string text)
    {
        var scalars = CueScalars.Of(text);
        int? start = Array.IndexOf(scalars, '{') is var first && first >= 0 ? first : null;
        while (start is { } s)
        {
            int depth = 0;
            bool inString = false, escaped = false;
            int? end = null;
            for (var k = s; k < scalars.Length; k++)
            {
                var c = scalars[k];
                if (inString)
                {
                    if (escaped) escaped = false; else if (c == '\\') escaped = true; else if (c == '"') inString = false;
                    continue;
                }
                if (c == '"') inString = true;
                else if (c == '{') depth += 1;
                else if (c == '}')
                {
                    depth -= 1;
                    if (depth == 0) { end = k; break; }
                }
            }
            var next = Array.IndexOf(scalars, '{', s + 1);
            if (end is not { } e)
            {
                start = next >= 0 ? next : null;
                continue;
            }
            try
            {
                if (JSONValue.Parse(CueScalars.String(scalars, s, e + 1)) is JSONValue.Object value) return value;
            }
            catch (Exception) { }
            start = next >= 0 ? next : null;
        }
        return null;
    }
}
