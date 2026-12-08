using System.Diagnostics;

namespace OpenGrind.Core;

/// A drawing that didn't reach the board, typed: the cue, the refusal's code and hint, the page's fix when it
/// gave one, and the drawing it was refused in. Told once to each model that writes tags.
public sealed record DrawingProblem
{
    public string Cue { get; set; }
    public string Code { get; set; }
    public string Hint { get; set; }
    public BoardFix? Fix { get; set; }
    public int? Seq { get; set; }

    public DrawingProblem(string cue, string code, string hint, BoardFix? fix = null, int? seq = null)
    {
        Cue = cue; Code = code; Hint = hint; Fix = fix; Seq = seq;
    }

    /// From a reason written "<code>: <hint>"; a reason with no code is all hint, under "not drawn".
    internal static DrawingProblem Of(string cue, string reason, BoardFix? fix, int? seq)
    {
        var colon = reason.IndexOf(": ", StringComparison.Ordinal);
        if (colon >= 0 && !reason[..colon].Contains(' '))
            return new DrawingProblem(cue, reason[..colon], reason[(colon + 2)..], fix, seq);
        return new DrawingProblem(cue, "not drawn", reason.StartsWith("not drawn: ", StringComparison.Ordinal) ? reason[11..] : reason, fix, seq);
    }

    /// The line a model is told: the cue, why, and the cue that would have drawn.
    public string Line
    {
        get
        {
            var text = $"{Cue}: {Code}: {Hint}";
            if (Fix is { } fix) text += fix.Sure ? $" (this draws: {fix.Cue})" : $" (this may draw: {fix.Cue})";
            return text;
        }
    }
}

/// What the page's trial said of a kept tag before its sentence was spoken, and what is to be drawn for it.
internal sealed record Preflight
{
    internal abstract record StateType
    {
        private StateType() { }

        /// The trial is out; `through` is the page's last report's seq when it was asked.
        public sealed record Asking(int Through) : StateType;
        /// Draw this when the word comes: the tag as read, its fix, its repair, or what is left of it (nil: nothing).
        public sealed record Ready(CueTag? Value) : StateType;
        /// A repair call is out until `until`; `fallback` is drawn if it brings nothing that passes.
        public sealed record Repairing(double Until, CueTag? Fallback, List<Preflight.Refused> Refused) : StateType;
    }

    internal sealed record Refused
    {
        public string Cue { get; set; }
        public BoardResult Result { get; set; }
        /// Dropped by the cue reader (bad-format or too-long), not refused by the page: told as the reader's drops are.
        public bool Reader { get; set; }

        public Refused(string cue, BoardResult result, bool reader = false)
        {
            Cue = cue; Result = result; Reader = reader;
        }
    }

    /// The tag as the reader kept it, which its drawing holds. It may hold no cue when the reader dropped every one and some of
    /// them are to be repaired.
    public CueTag Asked { get; set; }
    public string Sentence { get; set; }
    public StateType State { get; set; }
    /// The figure-making cues the reader dropped from this tag, which go to its repair with the page's refusals.
    public List<Refused> ReaderDrops { get; set; }

    public Preflight(CueTag asked, string sentence, StateType state, List<Refused>? readerDrops = null)
    {
        Asked = asked; Sentence = sentence; State = state; ReaderDrops = readerDrops ?? [];
    }
}

/// The pre-flight: every kept tag is tried on the page before its sentence is spoken. Its drawing waits for the
/// answer, or a short deadline, when its word comes; the voice never does. A refused cue is drawn as the page's sure fix, or
/// repaired by one short call to the talker's model, or dropped and told on the next turn.
public sealed partial class InterviewEngine
{
    /// How long a drawing whose trial is still out waits after its word: the trial takes a fraction of a millisecond in the page.
    internal const double PreflightHold = 0.25;
    /// How long a drawing waits for its repair call.
    internal const double RepairWait = 2.5;
    internal const int RepairsPerReply = 2;
    internal const int RepairsPerSession = 20;
    /// A repair answers one tag: the reply stops at the tag's closing bracket, which is added back, with thinking off and a small
    /// cap. A tag never holds a bracket of its own (`formats/cues.json` tag), so the stop can't cut one short.
    internal const int RepairMaxTokens = 200;
    internal const string RepairStop = "]";
    /// How many drawing problems each model keeps until told.
    internal const int DrawingProblemsKept = 8;
    /// The verbs whose cue puts a figure up: refused with no sure fix, the tag is repaired rather than trimmed.
    internal static readonly HashSet<string> FigureVerbs = ["put", "see", "show", "add", "note", "picture", "draw", "run"];
    /// The reader's drops a repair may mend: the cue was written wrong, not withheld by a right, a count or the room.
    internal static readonly HashSet<Drop.CodeType> RepairableDrops = [Drop.CodeType.BadFormat, Drop.CodeType.TooLong];

    /// The reader's drops of `read` that go to a repair: a figure-making cue of a verb the room may use now, written wrong.
    internal List<Preflight.Refused> RepairableReaderDrops(List<Drop> drops, List<string> held)
    {
        var verbs = VerbsNow(held);
        var output = new List<Preflight.Refused>();
        foreach (var drop in drops)
        {
            var space = drop.Cue.IndexOf(' ');
            var verb = space < 0 ? drop.Cue : drop.Cue[..space];
            if (!RepairableDrops.Contains(drop.Code) || !FigureVerbs.Contains(verb) || !verbs.Contains(verb)) continue;
            output.Add(new Preflight.Refused(drop.Cue, new BoardResult(drop.Cue, ok: false, code: RawEnum.Of(drop.Code), hint: drop.Hint), reader: true));
        }
        return output;
    }

    /// The tags sent or kept and not drawn yet, in the order they will be drawn, each with the seq it was published as (nil before).
    internal List<(int? Seq, CueTag Tag)> TagsNotDrawn(CueTag? excluding = null)
    {
        var through = BoardReportLatest?.Through ?? 0;
        var output = new List<(int? Seq, CueTag Tag)>();
        foreach (var d in InterviewerDrawings)
        {
            if (d.Id > through && !CueSeqsFailed.Contains(d.Id) && d.Drawing is BoardDrawing.CuesCase c) output.Add((d.Id, c.Tag));
        }
        var waiting = HeldDrawings.Select(h => h.Drawing).ToList();
        if (Utterance is { } u)
        {
            foreach (var chunk in u.Chunks) waiting.AddRange(chunk.Drawings.Skip(chunk.DrawingsShown).Select(p => p.Drawing));
        }
        waiting.AddRange(Run?.Drawings.Select(p => p.Drawing) ?? []);
        foreach (var drawing in waiting)
        {
            if (drawing is BoardDrawing.CuesCase c && c.Tag.Cues.Count > 0) output.Add((null, c.Tag));
        }
        if (excluding is not null) output.RemoveAll(o => o.Seq is null && SameTag(o.Tag, excluding));
        return output;
    }

    /// Asks the page what `tag` would do after every tag not drawn yet. Nothing is asked with no page, or around a try, whose run
    /// the page may not hold yet. `readerDrops` are cues the reader dropped from the tag that go to its repair; true when the
    /// pre-flight took them, so they are not told now. A tag of no cue is not tried: its dropped cues go straight to a repair.
    internal bool StartTrial(CueTag tag, string sentence, List<Preflight.Refused>? readerDrops = null)
    {
        readerDrops ??= [];
        if (BoardPage is not { } page || !Config.UsesCues || tag.Cues.Any(c => c.Verb == "try")) return false;
        // A cue on a sketch whose figure has not come is not tried: the page can't know it yet, and the cue waits for it.
        if (ReachesUnknownSketch(tag)) return false;
        var pending = TagsNotDrawn();
        if (pending.Any(p => p.Tag.Cues.Any(c => c.Verb == "try"))) return false;
        var p = new Preflight(tag, sentence, new Preflight.StateType.Asking(BoardReportLatest?.Through ?? 0), readerDrops);
        if (tag.Cues.Count == 0)
        {
            if (readerDrops.Count == 0) return false;
            Log(new SessionEvent.KindType.BoardTrial(tag.Text, "repair", null, readerDrops.Select(d => $"{d.Cue}: {d.Result.Code ?? "dropped"}").ToList()));
            RepairOrSettle(p, null, readerDrops);
            return true;
        }
        Preflights[tag.Text] = p;
        var op = new BoardRequest.OpType.Trial(pending.Select(x => x.Tag).ToList(), pending.Select(x => x.Seq ?? 0).ToList(), tag, DrawerFiguresForTrial());
        Actor.Spawn(async () =>
        {
            var started = Stopwatch.GetTimestamp();
            var response = await page(op);
            var ms = Milliseconds(started);
            TrialLanded(tag, response, ms);
        });
        return true;
    }

    /// A repair of `repair` within the limits, with `fallback` drawn if it brings nothing; past the limits, the fallback now.
    /// (Swift's `inout p`: the one `Preflight` is changed and stored.)
    internal void RepairOrSettle(Preflight p, CueTag? fallback, List<Preflight.Refused> repair)
    {
        if (!(RepairsInReply < RepairsPerReply && RepairsInSession < RepairsPerSession))
        {
            LogGuard($"no repair for {p.Asked.Text}: {RepairsInReply} this reply, {RepairsInSession} this session");
            RepairEnded(p, repair, "skipped", null, fallback, null, null);
            p.State = new Preflight.StateType.Ready(fallback);
            Preflights[p.Asked.Text] = p;
            return;
        }
        p.State = new Preflight.StateType.Repairing(Now + RepairWait, fallback, repair);
        Preflights[p.Asked.Text] = p;
        StartRepair(p, repair);
    }

    /// Swift's `ContinuousClock.now - start` in milliseconds; `start` is a `Stopwatch` timestamp.
    internal static double Milliseconds(long since) => Stopwatch.GetElapsedTime(since).TotalMilliseconds;

    /// Until when a held drawing waits for its pre-flight: nil when it waits for none.
    internal double? PreflightWait(CueTag tag, double reachedAt)
    {
        if (!Preflights.TryGetValue(tag.Text, out var p) || !SameTag(p.Asked, tag)) return null;
        return p.State switch
        {
            Preflight.StateType.Asking => reachedAt + PreflightHold,
            Preflight.StateType.Repairing r => r.Until,
            _ => null,
        };
    }

    /// What goes to the page for a drawing whose word came: the tag its pre-flight settled on. A trial still out lets the tag go
    /// as read; a repair still out lets what is left of it go, and its refused cues are told.
    internal BoardDrawing? SettlePreflight(BoardDrawing drawing)
    {
        if (drawing is not BoardDrawing.CuesCase c || !Preflights.TryGetValue(c.Tag.Text, out var p) || !SameTag(p.Asked, c.Tag))
        {
            // A tag the reader left no cue in holds a place only for its repair.
            if (drawing is BoardDrawing.CuesCase empty && empty.Tag.Cues.Count == 0) return null;
            return drawing;
        }
        var tag = c.Tag;
        Preflights.Remove(tag.Text);
        switch (p.State)
        {
            case Preflight.StateType.Asking:
                Log(new SessionEvent.KindType.BoardTrial(tag.Text, "late", null, []));
                LogGuard($"the board's trial of {tag.Text} did not answer in time; drawn as read");
                return drawing;
            case Preflight.StateType.Ready ready:
                return ready.Value is { } settled ? new BoardDrawing.CuesCase(settled) : null;
            case Preflight.StateType.Repairing repairing:
                RepairEnded(p, repairing.Refused, "timeout", null, null, null, null);
                return repairing.Fallback is { } fallback ? new BoardDrawing.CuesCase(fallback) : null;
            default:
                throw new InvalidOperationException();
        }
    }

    /// The page's trial answered. A stale or missing answer leaves the tag as read; the page's apply stays the judge.
    internal void TrialLanded(CueTag tag, BoardResponse? response, double ms)
    {
        if (Ended || !Preflights.TryGetValue(tag.Text, out var p) || !SameTag(p.Asked, tag) || p.State is not Preflight.StateType.Asking asking) return;
        var through = asking.Through;
        try
        {
            // The tag as read, unless the reader dropped a figure from it, which goes to a repair with the tag as its fallback.
            void AsRead(string verdict)
            {
                Log(new SessionEvent.KindType.BoardTrial(tag.Text, p.ReaderDrops.Count == 0 ? verdict : "repair", ms,
                                                         p.ReaderDrops.Select(d => $"{d.Cue}: {d.Result.Code ?? "dropped"}").ToList()));
                if (p.ReaderDrops.Count == 0)
                {
                    p.State = new Preflight.StateType.Ready(tag);
                    Preflights[tag.Text] = p;
                }
                else
                {
                    RepairOrSettle(p, tag, p.ReaderDrops);
                }
            }
            if (response is not { Ok: true } || response.Tried?.LastOrDefault() is not { } results || results.Count != tag.Cues.Count)
            {
                AsRead("none");
                return;
            }
            if (response.Through is { } answered && answered < through)
            {
                LogGuard($"ignored a stale trial of {tag.Text}: the page tried it through {answered}, its report was through {through}");
                AsRead("stale");
                return;
            }
            var refused = tag.Cues.Zip(results).Where(x => !x.Second.Ok).ToList();
            if (refused.Count == 0)
            {
                AsRead("ok");
                return;
            }
            // Each refused cue: swapped for the page's sure fix, kept for a repair when it puts a figure up, or dropped. A remover held
            // because a maker would be refused (engine.atomic) stands or falls with the makers.
            List<Cue> cues = [], held = [];
            List<Preflight.Refused> dropped = [];
            List<Preflight.Refused> repair = [.. p.ReaderDrops];
            var swaps = new List<(Cue Cue, BoardResult Result, List<Cue> Into)>();
            foreach (var (cue, result) in tag.Cues.Zip(results))
            {
                if (result.Ok) { cues.Add(cue); continue; }
                if (result.Code == "held") { held.Add(cue); cues.Add(cue); continue; }
                if (result.Fix is { Sure: true } fix && ReadFix(fix.Cue, p.Sentence) is { } fixedCues)
                {
                    cues.AddRange(fixedCues);
                    swaps.Add((cue, result, fixedCues));
                    continue;
                }
                var one = new Preflight.Refused(cue.Text, result);
                if (FigureVerbs.Contains(cue.Verb)) repair.Add(one); else dropped.Add(one);
            }
            var verdict = repair.Count > 0 ? "repair" : swaps.Count > 0 ? "fixed" : "dropped";
            // Without a repair, every cue that was not refused stands, the held removers with the fixed makers.
            var standing = cues.Where(cue => !dropped.Any(d => d.Cue == cue.Text)).ToList();
            var swapped = SameCues(standing, tag.Cues) ? tag : new CueTag(TagText(standing), standing);
            Log(new SessionEvent.KindType.BoardTrial(tag.Text, verdict, ms, refused.Select(x => $"{x.First.Text}: {x.Second.Code ?? "refused"}").ToList(),
                                                     repair.Count == 0 && standing.Count > 0 && !SameTag(swapped, tag) ? swapped.Text : null));
            foreach (var one in dropped) TellRefused(one);
            foreach (var swap in swaps)
            {
                var into = string.Join("; ", swap.Into.Select(c => c.Text));
                Log(new SessionEvent.KindType.BoardSwap(tag.Text, swap.Cue.Text, into, swapped.Text));
                NoteBoardNews($"{swap.Cue.Text} was refused ({swap.Result.Code ?? "refused"}: {swap.Result.Hint ?? ""}), so the board drew {into} in its place; write it that way");
            }
            if (repair.Count == 0)
            {
                if (standing.Count > 0 && !SameTag(swapped, tag)) Log(new SessionEvent.KindType.CuesRead(swapped.Text, standing.Select(c => c.Text).ToList(), []));
                p.State = new Preflight.StateType.Ready(standing.Count == 0 ? null : swapped);
                Preflights[tag.Text] = p;
                return;
            }
            // What is left if the repair brings nothing: the cues that passed, less the removers held for the refused makers.
            var left = standing.Where(cue => !repair.Any(r => r.Cue == cue.Text) && !held.Any(h => SameCue(h, cue))).ToList();
            var fallback = left.Count == 0 ? null : new CueTag(TagText(left), left);
            RepairOrSettle(p, fallback, repair);
        }
        finally
        {
            ReleaseHeldDrawings();
        }
    }

    /// "[BOARD a; b]" for cues as a tag holds them.
    internal static string TagText(List<Cue> cues) => "[BOARD " + string.Join("; ", cues.Select(c => c.Text)) + "]";

    /// A fix's cues read by the reader with the room's rights, as a tag of the sentence would be: nil when it drops any.
    internal List<Cue>? ReadFix(string text, string sentence)
    {
        var read = ReadCues("BOARD " + text, sentence, new CueCounts());
        if (read.Drops.Count > 0 || read.Tag?.Cues is not { Count: > 0 } cues)
        {
            LogGuard($"the page's fix {text} was not read: {string.Join("; ", read.Drops.Select(d => $"{RawEnum.Of(d.Code)}: {d.Hint}"))}");
            return null;
        }
        return cues;
    }

    /// A refused cue that is not drawn, told on the next turn with the page's fix when it gave one.
    internal void TellRefused(Preflight.Refused one)
    {
        var reason = one.Result.Failure ?? "refused";
        if (one.Reader)
        {
            NoteDrawingProblem(one.Cue, reason);
            return;
        }
        ForgetPointNeverDrawn([one.Cue]);
        LogGuard($"the board's trial refused a drawing ({reason}): {one.Cue}");
        NoteDrawingProblem(one.Cue, CueRefusal(one.Cue, reason), fix: one.Result.Fix);
    }

    /// A line of what the board did with a tag beyond what it asked, told once to each model.
    internal void NoteBoardNews(string line)
    {
        if (!Config.UsesCues) return;
        BoardNews = BoardNews.Append(line).TakeLast(DrawingProblemsKept).ToList();
        ThinkerBoardNews = ThinkerBoardNews.Append(line).TakeLast(DrawingProblemsKept).ToList();
    }

    // MARK: - The repair call

    /// One short call to the talker's model, with its own frozen system prompt so the cache holds: the sentence, the tag, the
    /// refusals and the board as it is, asking for one corrected tag for that sentence or none.
    internal void StartRepair(Preflight p, List<Preflight.Refused> refused)
    {
        RepairsInReply += 1;
        RepairsInSession += 1;
        var refusals = string.Join("\n", refused.Select(one =>
        {
            var line = $"{one.Cue}: {one.Result.Code ?? "refused"}: {one.Result.Hint ?? ""}";
            if (one.Result.Fix is { } fix) line += $" (it may draw as: {fix.Cue})";
            return line;
        }));
        var report = BoardReportLatest is { } latest
            ? string.Join("\n", new[] { latest.Text }.Concat(latest.Run is { } run ? [Clamped(run.Text, RunMost)] : []))
            : ReportUnchanged;
        string message;
        try
        {
            message = PromptLibrary.Part("board-repair", new Dictionary<string, string>
            {
                ["SENTENCE"] = p.Sentence.Length == 0 ? "(the end of your reply)" : p.Sentence, ["TAG"] = p.Asked.Text, ["REFUSED"] = refusals, ["BOARD"] = report,
            });
        }
        catch (Exception)
        {
            RepairLanded(p.Asked, (null, new ChatModelError.NoCompletion()), 0);
            return;
        }
        // A repair is one short tag; a talker that reasons anyway would spend that small cap thinking.
        var cap = Settings.RepairMaxTokens ?? RepairMaxTokens;
        var system = TalkerPrompt.Request([], Settings.TalkerModel, cap, Settings.TalkerEffort, Settings.TalkerThinking).System;
        var request = new ChatRequest(Settings.TalkerModel, system, [ChatMessage.User(message)], cap, ChatRequest.PurposeType.BoardRepair,
                                      thinking: ThinkingMode.Disabled, effort: Settings.TalkerEffort, stopSequences: [RepairStop]);
        var model = Deps.Talker;
        var asked = p.Asked;
        LogGuard($"asked for a repair of {asked.Text}");
        Actor.Spawn(async () =>
        {
            var started = Stopwatch.GetTimestamp();
            (ChatCompletion? Completion, Exception? Error) result;
            try { result = (await model.Complete(request), null); } catch (Exception error) { result = (null, error); }
            RepairLanded(asked, result, Milliseconds(started));
        });
    }

    /// The repair answered: its tag is read with the room's rights and tried on the page; it is drawn only when every cue passes.
    /// `result` is Swift's `Result<ChatCompletion, Error>`: the completion, or the error.
    internal void RepairLanded(CueTag asked, (ChatCompletion? Completion, Exception? Error) result, double ms)
    {
        if (Ended) return;
        Usage? usage = null;
        if (result.Completion is { } done)
        {
            usage = done.Usage;
            this.Usage.Record(done.Usage, done.Model, ChatRequest.PurposeType.BoardRepair);
            Log(new SessionEvent.KindType.ModelCall(ChatRequest.PurposeType.BoardRepair, done.Model, done.Usage, done.StopReason,
                                                    done.TimeToFirstToken, done.TotalTime));
        }
        if (!Preflights.TryGetValue(asked.Text, out var p) || !SameTag(p.Asked, asked) || p.State is not Preflight.StateType.Repairing repairing)
        {
            Log(new SessionEvent.KindType.BoardRepair(asked.Text, "late", result.Completion?.Text, null, ms,
                                                      usage?.InputTokens ?? 0, usage?.OutputTokens ?? 0));
            return;
        }
        var fallback = repairing.Fallback;
        var refused = repairing.Refused;
        void Give(string outcome, string? answer)
        {
            RepairEnded(p, refused, outcome, answer, fallback, ms, usage);
            p.State = new Preflight.StateType.Ready(fallback);
            Preflights[asked.Text] = p;
            ReleaseHeldDrawings();
        }
        if (result.Completion is not { } completion) { Give("error", null); return; }
        var answer = ClosedTag(completion.Text.Trim());
        if (RepairedTag(answer) is not { } inner) { Give(answer.Contains("[NONE]", StringComparison.Ordinal) ? "none" : "unreadable", answer); return; }
        var read = ReadCues(inner, p.Sentence, new CueCounts());
        if (read.Drops.Count > 0 || read.Tag is not { } tag)
        {
            Give("dropped by the reader: " + string.Join(", ", read.Drops.Select(d => RawEnum.Of(d.Code))), answer);
            return;
        }
        if (BoardPage is not { } page) { Give("no page", answer); return; }
        var pending = TagsNotDrawn(asked);
        var op = new BoardRequest.OpType.Trial(pending.Select(x => x.Tag).ToList(), pending.Select(x => x.Seq ?? 0).ToList(), tag, DrawerFiguresForTrial());
        Actor.Spawn(async () =>
        {
            var response = await page(op);
            RepairTried(asked, tag, response, answer, ms, usage);
        });
    }

    /// The repaired tag's trial: drawn when every cue passes, else what was left of the first tag.
    internal void RepairTried(CueTag asked, CueTag tag, BoardResponse? response, string answer, double ms, Usage? usage)
    {
        if (Ended || !Preflights.TryGetValue(asked.Text, out var p) || !SameTag(p.Asked, asked) || p.State is not Preflight.StateType.Repairing repairing)
        {
            Log(new SessionEvent.KindType.BoardRepair(asked.Text, "late", answer, tag.Text, ms, usage?.InputTokens ?? 0, usage?.OutputTokens ?? 0));
            return;
        }
        var fallback = repairing.Fallback;
        var refused = repairing.Refused;
        try
        {
            if (response?.Tried?.LastOrDefault() is not { } results || results.Count != tag.Cues.Count || !results.All(r => r.Ok))
            {
                var codes = (response?.Tried?.LastOrDefault() ?? []).Where(r => !r.Ok).Select(r => r.Code).OfType<string>().ToList();
                RepairEnded(p, refused, "refused by the board" + (codes.Count == 0 ? "" : ": " + string.Join(", ", codes)), answer, fallback, ms, usage);
                p.State = new Preflight.StateType.Ready(fallback);
                Preflights[asked.Text] = p;
                return;
            }
            // The repaired tag holds what passed of the first one too, as the model wrote it whole.
            Log(new SessionEvent.KindType.BoardRepair(asked.Text, "drawn", answer, tag.Text, ms, usage?.InputTokens ?? 0, usage?.OutputTokens ?? 0));
            Log(new SessionEvent.KindType.CuesRead(tag.Text, tag.Cues.Select(c => c.Text).ToList(), []));
            LogGuard($"repaired {asked.Text} as {tag.Text}");
            var first = refused.FirstOrDefault();
            NoteBoardNews($"{asked.Text} was refused ({first?.Result.Code ?? "refused"}: {first?.Result.Hint ?? ""}), so the board drew {tag.Text} in its place, after its words; write it that way");
            p.State = new Preflight.StateType.Ready(tag);
            Preflights[asked.Text] = p;
        }
        finally
        {
            ReleaseHeldDrawings();
        }
    }

    /// A repair that drew nothing: its refused cues are told, and the outcome logged.
    internal void RepairEnded(Preflight p, List<Preflight.Refused> refused, string result, string? answer, CueTag? into, double? ms, Usage? usage)
    {
        Log(new SessionEvent.KindType.BoardRepair(p.Asked.Text, result, answer, into?.Text, ms ?? 0, usage?.InputTokens ?? 0, usage?.OutputTokens ?? 0));
        if (into is not null && !SameTag(into, p.Asked)) Log(new SessionEvent.KindType.CuesRead(into.Text, into.Cues.Select(c => c.Text).ToList(), []));
        foreach (var one in refused) TellRefused(one);
    }

    /// The inner text of the first `[BOARD …]` tag of a repair's answer.
    /// A repair's answer with the closing bracket its stop sequence took off put back: added when the last `[` has none after it.
    internal static string ClosedTag(string answer)
    {
        var open = answer.LastIndexOf('[');
        if (open < 0 || answer.IndexOf(']', open) >= 0) return answer;
        return answer + RepairStop;
    }

    internal static string? RepairedTag(string answer)
    {
        var open = answer.IndexOf("[BOARD ", StringComparison.Ordinal);
        if (open < 0) return null;
        var close = answer.IndexOf(']', open + "[BOARD ".Length);
        if (close < 0) return null;
        var inner = answer[(open + 1)..close];
        return inner.Contains('[') ? null : inner;
    }

    /// At the start of a reply: pre-flights of drawings that never went (their line was cut) are forgotten, and the reply's
    /// repair count starts again.
    internal void ForgetPreflightsNotHeld()
    {
        RepairsInReply = 0;
        SendReadyDraws();
        var waiting = TagsNotDrawn().Select(t => t.Tag.Text).ToHashSet();
        Preflights = Preflights.Where(pair => waiting.Contains(pair.Key)).ToDictionary(pair => pair.Key, pair => pair.Value);
    }

    // MARK: - Swift's == on tags (C# only)

    /// Swift's `==` on two tags: the same text and the same cues. A C# record compares its lists by reference.
    internal static bool SameTag(CueTag? a, CueTag? b) =>
        ReferenceEquals(a, b) || (a is not null && b is not null && a.Text == b.Text && SameCues(a.Cues, b.Cues));

    /// Swift's `==` on two lists of cues.
    internal static bool SameCues(List<Cue> a, List<Cue> b) => a.Count == b.Count && a.Zip(b).All(x => SameCue(x.First, x.Second));

    /// Swift's `==` on two cues: verb, text and args by value.
    internal static bool SameCue(Cue a, Cue b) =>
        ReferenceEquals(a, b) || (a.Verb == b.Verb && a.Text == b.Text && new JSONValue.Object(a.Args).Equals(new JSONValue.Object(b.Args)));
}
