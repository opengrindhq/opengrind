namespace OpenGrind.Core;

/// The interviewer draws on the whiteboard: a `[BOARD …]` tag of cues in the talker's reply is read
/// here, travels with the sentence it sits in, and is shown as the voice reaches the word after it (in text mode, when the
/// sentence is shown). The room hands it to the board page's engine. A session whose question has no board data puts nothing up.
public sealed partial class InterviewEngine
{
    /// A board tag from the reply being read, with how many of its sentence's words come before it. Without board data the
    /// session draws nothing: the tag is logged and dropped. It is never spoken.
    internal void AcceptDrawing(string raw, int at = 0, string sentence = "")
    {
        if (Run is null) return;
        if (CodeLines.IsTag(raw))
        {
            AcceptCodeLines(raw, at);
            return;
        }
        if (!Config.UsesCues)
        {
            LogGuard($"dropped a board tag (the question has no board data): [{Characters.Prefix(raw, 120)}]");
            return;
        }
        AcceptCues(raw, at, sentence);
    }

    /// The tags waiting for the sentence they sit in, read now with it: `sentence` is empty for tags after the last sentence.
    internal void AcceptWaitingBoards(string sentence)
    {
        if (Run?.WaitingBoards is not { Count: > 0 } waiting) return;
        Run!.WaitingBoards = [];
        foreach (var (raw, at) in waiting) AcceptDrawing(raw, at, sentence);
    }

    /// A `[CODE …]` tag: in a walkthrough it travels the drawings' queue, so the room marks the lines as the voice reaches them
    /// (the room acts on it only while the code is on screen). Anywhere else, or unreadable, it is logged and dropped.
    internal void AcceptCodeLines(string raw, int at)
    {
        if (Walk is null || CodeLines.Of(raw) is not { } lines)
        {
            LogGuard($"dropped a code tag ({(Walk is null ? "no walkthrough" : "names no file or lines")}): [{Characters.Prefix(raw, 120)}]");
            return;
        }
        Run?.Drawings.Add(new PlacedDrawing(new BoardDrawing.CodeCase(lines), Math.Max(0, at)));
    }

    /// A tag on the new board: read by the cue reader with the session's rights, its policy's hold for this turn
    /// and the reply's counts so far. Each dropped cue is logged and told on the next turn, in a lesson and in an interview. In
    /// an interview a cue whose quoted words name what the candidate hasn't reached is dropped too. What is kept travels the
    /// same queue as any drawing, so word timing, held sentences, the length cap and history treat it alike. A cue's words
    /// may hold the values the learner said, the question states and the tag's own sentence says, in any written form.
    internal void AcceptCues(string raw, int at, string sentence = "")
    {
        ReleaseMapLight(raw);
        if (Run is not { } r || Config.Board is null) return;
        var read = ReadCues(raw, sentence, new CueCounts(r.DrawingCount, r.PointCount, r.StepCount));
        var held = CueRights.Held(Config.DrawingPolicy, BoardClient.Verbs);
        var tagText = "[" + raw + "]";
        var shows = ResolveShows(read.Tag?.Cues ?? [], held);
        var same = DropSamePuts(shows.Kept);
        var (placed, released, gone) = PlaceOnFigures(same.Kept, tagText, held);
        var (repeated, again) = DropRepeatedPoints(placed);
        // A draw is asked of the drawer now, while its sentence is still to come, within the budget.
        var (kept, over) = AdmitDraws(repeated);
        var drops = read.Drops.Concat(shows.Drops).Concat(same.Drops).Concat(gone).Concat(again).Concat(over).ToList();
        var quiet = shows.Quiet.Concat(same.Quiet).ToList();
        // A figure-making cue the reader dropped as written wrong goes to the tag's repair with the page's refusals, before its
        // sentence is spoken; told on the next turn only if the repair draws nothing.
        var tag = new CueTag(tagText, kept);
        var mend = RepairableReaderDrops(read.Drops, held);
        var mending = mend.Count > 0 && StartTrial(tag, sentence, mend);
        foreach (var drop in drops)
        {
            var what = drop.Cue.Length == 0 ? $"[{Characters.Prefix(raw, 160)}]" : drop.Cue;
            LogGuard($"dropped a cue ({RawEnum.Of(drop.Code)}: {drop.Hint}): {what}");
            if (mending && mend.Any(m => m.Cue == drop.Cue)) continue;
            NoteDrawingProblem(what, $"{RawEnum.Of(drop.Code)}: {drop.Hint}");
        }
        foreach (var drop in quiet) LogGuard($"dropped a cue ({RawEnum.Of(drop.Code)}, told once before): {drop.Cue}");
        NoteAimed(drops.Concat(quiet).ToList());
        Log(new SessionEvent.KindType.CuesRead(tagText, kept.Select(c => c.Text).ToList(), drops.Concat(quiet).ToList()));
        Run?.DrawingCount = read.Counts.Cues;
        Run?.PointCount = read.Counts.Points;
        Run?.StepCount = read.Counts.Steps;
        // A try's run is asked for and recorded while the reply is spoken (reading.notRun).
        foreach (var cue in kept.Where(c => c.Verb == "try")) StartTry(cue.Text);
        if (kept.Count > 0 || mending)
        {
            // The page is asked what the tag would do before its sentence is spoken. A tag the reader left no cue
            // in holds its place in the queue for its repair.
            if (!mending) StartTrial(tag, sentence);
            Run?.Drawings.Add(new PlacedDrawing(new BoardDrawing.CuesCase(tag), Math.Max(0, at)));
        }
        // A cue that waited for a figure this tag shows follows it, as a tag of its own, so the log keeps the tag it was read in.
        foreach (var (waited, cues) in released)
        {
            Log(new SessionEvent.KindType.CuesRead(waited, cues.Select(c => c.Text).ToList(), []));
            Run?.Drawings.Add(new PlacedDrawing(new BoardDrawing.CuesCase(new CueTag(waited, cues)), Math.Max(0, at)));
        }
    }

    /// One tag read by the cue reader with the session's rights, its policy's hold for this turn, `counts` and the texts a cue's
    /// words may hold. In an interview a cue whose quoted words name what the candidate hasn't reached is withheld.
    /// `alsoSaid`: texts whose numbers are given too, beyond those (the stretch a fallback note sums up).
    internal CueRead ReadCues(string raw, string sentence, CueCounts counts, List<string>? alsoSaid = null)
    {
        if (Config.Board is not { } board) return new CueRead(null, [], counts);
        var policy = Config.DrawingPolicy;
        var client = BoardClient;
        var said = LearnerTexts().Concat(QuestionTexts()).Concat(RunLineTexts()).Concat(TaughtTexts()).Concat(alsoSaid ?? []).ToList();
        var now = new CueNow(
            room: BoardRoom, has: CueRights.Has(board.Facts), can: client.Verbs,
            held: CueRights.Held(policy, client.Verbs),
            said: said, sentence: sentence.Length == 0 ? null : sentence,
            counts: counts, inputs: CueRights.Inputs(board.Facts),
            turn: LastLearnerTurn());
        // What the voice may not say yet, the board may not show (the output filter's locked phrases): in an interview such a
        // cue is withheld inside the reader, before it is counted, so it takes no place from a later cue. A try in a session that
        // records nothing is withheld too: its run could not be recorded.
        var filter = Run?.Filter.Context ?? FilterContext([]);
        var interview = BoardRoom == BoardRoom.Interview;
        var records = RecordsRuns;
        return CueReader.Read(raw, now, cue =>
        {
            if (!records && cue.StartsWith("try ", StringComparison.Ordinal))
            {
                return "try runs only in a lesson on a function question, on a Mac with Python 3; this session records no run";
            }
            if (HelpWithholds(cue) is { } withheld) return withheld;
            if (!((interview || HelpHoldsBack) && BoardDrawing.QuotedWords(cue).Any(q => OutputFilter.Leaks(q, filter)))) return null;
            return "it names what the candidate hasn't reached";
        });
    }

    /// The question's inputs a see draws, by name and figure id, and the ids of its menu figures.
    internal (List<(string Name, string Figure)> Inputs, HashSet<string> Menu) InputFigures()
    {
        var facts = Config.Board?.Facts;
        var menu = (facts?["figures"]?.ArrayValue ?? []).Select(f => f["id"]?.StringValue).OfType<string>().ToHashSet();
        var all = (facts?["params"]?.ArrayValue ?? []).Where(p => p["passed"]?.BoolValue == true)
            .Concat(facts?["tables"]?.ArrayValue ?? []);
        var inputs = new List<(string Name, string Figure)>();
        foreach (var input in all)
        {
            if (input["name"]?.StringValue is not { } name) continue;
            inputs.Add((name, input["figure"]?.StringValue ?? CueFigures.IdFromName(name)));
        }
        return (inputs, menu);
    }

    /// The verbs this room may use now: its rights, less what its policy holds.
    internal HashSet<string> VerbsNow(List<string> held)
    {
        var facts = Config.Board?.Facts;
        var verbs = CueRights.Verbs(BoardRoom, CueRights.Has(facts ?? JSONValue.NullValue), Config.DrawingPolicy, BoardClient, RecordsRuns).ToHashSet();
        verbs.ExceptWith(held);
        return verbs;
    }

    /// `formats/cues.json` reading.shown: the cue that puts a figure up before a cue on it, as the page's sure fix would
    /// (`formats/figure.json` refusal.fixes see): see of the input whose figure it is, or show of a menu figure. Nil for any other.
    internal Cue? PutUpFirst(string figure, List<string> held)
    {
        var (inputs, menu) = InputFigures();
        var verbs = VerbsNow(held);
        string text;
        if (verbs.Contains("see") && inputs.FirstOrDefault(i => i.Figure == figure || CueFigures.IdFromName(i.Name) == figure) is { Name: not null } input)
        {
            text = $"see {input.Name}";
        }
        else if (verbs.Contains("show") && menu.Contains(figure))
        {
            text = $"show {figure}";
        }
        else
        {
            return null;
        }
        var verb = FirstWord(text);
        return new Cue(verb, text, CueReader.Args(verb, text));
    }

    /// `formats/cues.json` reading.stored and reading.idle, for one tag's kept cues in order (round three, R5 and R6). A show or
    /// an add of a figure that is neither on the menu nor made in this session is no stored figure: when it names an input of
    /// the question and see is a verb here, it is read as see of that input; otherwise it is dropped with not-shown, and the hint
    /// names the cue that would work. A show of the figure in focus, on the board and showing all the cue asks, with nothing
    /// sent since the page's last report and no cue before it in this reply, changes nothing: it is dropped with again, told
    /// the first time and only logged after (`quiet`).
    internal (List<Cue> Kept, List<Drop> Drops, List<Drop> Quiet) ResolveShows(List<Cue> cues, List<string> held)
    {
        var (inputs, menu) = InputFigures();
        var verbs = VerbsNow(held);
        var upFirst = Run?.PutUpFirst ?? [];
        var made = new HashSet<string>(FiguresReported);
        foreach (var drawing in InterviewerDrawings.Select(d => d.Drawing).Concat(Run?.Drawings.Select(p => p.Drawing) ?? []))
        {
            if (drawing is BoardDrawing.CuesCase c) { foreach (var cue in c.Tag.Cues) { if (CueFigures.Made(cue) is { } id) made.Add(id); } }
        }
        if (Utterance is { } u)
        {
            foreach (var chunk in u.Chunks)
            {
                foreach (var drawing in chunk.Drawings.Select(p => p.Drawing))
                {
                    if (drawing is BoardDrawing.CuesCase c) { foreach (var cue in c.Tag.Cues) { if (CueFigures.Made(cue) is { } id) made.Add(id); } }
                }
            }
        }
        List<Cue> kept = [];
        List<Drop> drops = [], quiet = [];
        void Keep(Cue cue)
        {
            kept.Add(cue);
            if (CueFigures.Made(cue) is { } id) made.Add(id);
        }
        foreach (var cue in cues)
        {
            // A plain see or show of what this reply already put up before a cue on it changes nothing (reading.shown).
            if (((cue.Verb == "show" && !cue.Args.ContainsKey("upto")) || (cue.Verb == "see" && !cue.Args.ContainsKey("named") && !cue.Args.ContainsKey("view")))
                && CueFigures.Made(cue) is { } upId && upFirst.Contains(upId))
            {
                quiet.Add(new Drop(cue.Text, Drop.CodeType.Again, $"{upId} went up before the cue on it earlier in this reply"));
                continue;
            }
            if (!(cue.Verb is "show" or "add") || cue.Args.GetValueOrDefault("figure")?.StringValue is not { } figure) { Keep(cue); continue; }
            if (!menu.Contains(figure) && !made.Contains(figure))
            {
                if (inputs.FirstOrDefault(i => i.Figure == figure || CueFigures.IdFromName(i.Name) == figure) is { Name: not null } input && verbs.Contains("see"))
                {
                    var text = $"see {input.Name}";
                    LogGuard($"read {cue.Text} as {text}: {figure} is an input, not a stored figure");
                    Keep(new Cue("see", text, CueReader.Args("see", text)));
                    continue;
                }
                var names = inputs.Select(i => i.Name).ToList();
                var ways = new List<string>();
                if (verbs.Contains("put") && names.Count > 0) ways.Add($"put {names[0]} = values");
                if (verbs.Contains("see") && names.Count > 0) ways.Add($"see {names[0]}");
                if (verbs.Contains("note")) ways.Add("note \"words\"");
                var hint = (menu.Count == 0 ? $"{figure} is no stored figure, and this question's menu is empty" : $"{figure} is not on the menu and was not made in this session")
                    + (ways.Count == 0 ? "" : $"; to put something up, write {string.Join(" or ", ways)}");
                drops.Add(new Drop(cue.Text, Drop.CodeType.NotShown, hint));
                continue;
            }
            // Outside an interview a show of what is up goes to the page, which lights it again or does nothing (figure.json
            // engine.map, engine.showAdd): never a drop the teacher is told of.
            if (cue.Verb == "show" && kept.Count == 0 && BoardRoom == BoardRoom.Interview && Idle(cue, figure))
            {
                var drop = new Drop(cue.Text, Drop.CodeType.Again, $"{figure} is already in view and nothing has changed; name a figure only "
                    + "before a colon, when you mark or point at a part of it");
                if (ToldShowIdle) quiet.Add(drop); else { drops.Add(drop); ToldShowIdle = true; }
                continue;
            }
            Keep(cue);
        }
        return (kept, drops, quiet);
    }

    /// `formats/cues.json` reading.same, for one tag's kept cues in order (round four, C3): a put whose figure is on the board,
    /// made by a put of the same values and view and not cleared or replaced since, changes nothing; nor does a clear of that
    /// figure followed in this tag by such a put. Each is dropped with again, the pair as one drop, told the first time and only
    /// logged after (`quiet`). Before the page's first report what is on the board is unknown, and every put goes.
    internal (List<Cue> Kept, List<Drop> Drops, List<Drop> Quiet) DropSamePuts(List<Cue> cues)
    {
        if (FiguresOnBoard() is not { } on) return (cues, [], []);
        var data = PutValuesOnBoard();
        List<Cue> kept = [];
        List<Drop> drops = [], quiet = [];
        void DropOne(Cue cue, string hint)
        {
            var d = new Drop(cue.Text, Drop.CodeType.Again, hint);
            if (ToldSamePut) quiet.Add(d); else { drops.Add(d); ToldSamePut = true; }
        }
        var skip = new HashSet<int>();
        for (var i = 0; i < cues.Count; i++)
        {
            if (skip.Contains(i)) continue;
            var cue = cues[i];
            if (CueFigures.Cleared(cue) is CueFigures.ClearedType.One { Figure: var clearedId } && on.Contains(clearedId)
                && data.TryGetValue(clearedId, out var clearedValues))
            {
                var j = Enumerable.Range(i + 1, cues.Count - i - 1).Cast<int?>()
                    .FirstOrDefault(k => CueFigures.Made(cues[k!.Value]) == clearedId || CueFigures.Cleared(cues[k!.Value]) is not null);
                if (j is { } jj && cues[jj].Verb == "put" && PutValues(cues[jj]) == clearedValues)
                {
                    skip.Add(jj);
                    DropOne(cues[jj], $"{cue.Text} then {cues[jj].Text} changes nothing: {clearedId} already shows these values; point at it, or put other values");
                    continue;
                }
            }
            if (cue.Verb == "put" && CueFigures.Made(cue) is { } id && on.Contains(id) && data.TryGetValue(id, out var values) && PutValues(cue) == values)
            {
                DropOne(cue, $"{id} already shows these values; point at it, or put other values");
                continue;
            }
            kept.Add(cue);
            switch (CueFigures.Cleared(cue))
            {
                case CueFigures.ClearedType.All: data = []; break;
                case CueFigures.ClearedType.One one: data.Remove(one.Figure); break;
                case null:
                    if (CueFigures.Made(cue) is { } madeId)
                    {
                        if (cue.Verb == "put") data[madeId] = PutValues(cue); else data.Remove(madeId);
                    }
                    break;
            }
        }
        return (kept, drops, quiet);
    }

    /// A put's values and view as one comparable text.
    internal static string PutValues(Cue cue) =>
        new JSONValue.Object(new Dictionary<string, JSONValue>
        {
            ["sets"] = cue.Args.GetValueOrDefault("sets") ?? JSONValue.NullValue, ["view"] = cue.Args.GetValueOrDefault("view") ?? JSONValue.NullValue,
        }).CompactText;

    /// The figures a put made, with its values, as the board will hold them once every cue sent or waiting is drawn: the session's
    /// tags in order, less tags the page never performed and figures whose put it refused; a clear or a figure made otherwise
    /// forgets them.
    internal Dictionary<string, string> PutValuesOnBoard()
    {
        var drawings = InterviewerDrawings.Where(d => !CueSeqsFailed.Contains(d.Id)).Select(d => d.Drawing)
            .Concat(HeldDrawings.Select(h => h.Drawing)).ToList();
        if (Utterance is { } u)
        {
            foreach (var chunk in u.Chunks) drawings.AddRange(chunk.Drawings.Skip(chunk.DrawingsShown).Select(p => p.Drawing));
        }
        drawings.AddRange(Run?.Drawings.Select(p => p.Drawing) ?? []);
        var data = new Dictionary<string, string>();
        foreach (var drawing in drawings)
        {
            if (drawing is not BoardDrawing.CuesCase c) continue;
            foreach (var cue in c.Tag.Cues)
            {
                switch (CueFigures.Cleared(cue))
                {
                    case CueFigures.ClearedType.All: data = []; break;
                    case CueFigures.ClearedType.One one: data.Remove(one.Figure); break;
                    case null:
                        if (CueFigures.Made(cue) is { } id)
                        {
                            if (cue.Verb == "put") data[id] = PutValues(cue); else data.Remove(id);
                        }
                        break;
                }
            }
        }
        foreach (var id in RefusedFigures.Keys) data.Remove(id);
        return data;
    }

    /// Whether a show changes nothing: its figure is in focus on the page's last report, not erased, showing every group the cue
    /// asks for, and nothing has been sent since that report.
    private bool Idle(Cue show, string figure)
    {
        if (BoardReportLatest is not { } report || report.Focus != figure || CuesNotDrawn().Count > 0
            || report.Figures.FirstOrDefault(f => f.Id == figure && f.Gone != true) is not { } shown) return false;
        var groups = shown.Groups;
        var upto = show.Args.GetValueOrDefault("upto")?.StringValue;
        if (upto is null) return groups.FirstOrDefault()?.Shown ?? true;
        if (upto == "all") return groups.All(g => g.Shown);
        var at = groups.FindIndex(x => x.Id == upto);
        if (at < 0) return false;
        return groups.Take(at + 1).All(x => x.Shown);
    }

    /// `formats/cues.json` reading.shown, for one tag's kept cues in order: a cue on a figure named before a colon that is not on
    /// the board waits for a cue of this reply that shows it; a cue on a figure this reply cleared is dropped. Returns the cues
    /// that go now, the waiting cues this tag released (by the tag each was read in), and the drops. With no report from the
    /// page yet, what is on the board is unknown and every cue goes.
    internal (List<Cue> Kept, List<(string, List<Cue>)> Released, List<Drop> Gone) PlaceOnFigures(List<Cue> cues, string tag, List<string>? held = null)
    {
        held ??= [];
        if (FiguresOnBoard() is not { } on) return (cues, [], []);
        List<Cue> kept = [];
        List<(string, List<Cue>)> released = [];
        List<Drop> gone = [];
        // The cues that waited for a figure now up follow it, by the tag each was read in.
        void Release(string made)
        {
            Run?.ClearedFigures.Remove(made);
            var waiting = Run?.WaitingForFigure ?? [];
            Run?.WaitingForFigure = waiting.Where(w => w.Figure != made).ToList();
            foreach (var w in waiting.Where(w => w.Figure == made))
            {
                var i = released.FindIndex(x => x.Item1 == w.Tag);
                if (i >= 0) released[i].Item2.Add(w.Cue); else released.Add((w.Tag, [w.Cue]));
            }
        }
        foreach (var cue in cues)
        {
            if (CueFigures.Named(cue).FirstOrDefault(n => !on.Contains(n)) is { } missing)
            {
                if (Run?.ClearedFigures.Contains(missing) == true)
                {
                    gone.Add(new Drop(cue.Text, Drop.CodeType.NotShown, $"{missing} was cleared earlier in this reply; show it again before marking it"));
                    continue;
                }
                // An input or a menu figure goes up just before the cue on it, as the page's sure fix would put it.
                if (PutUpFirst(missing, held) is not { } first)
                {
                    Run?.WaitingForFigure.Add((missing, cue, tag));
                    continue;
                }
                LogGuard($"put {missing} up first, with {first.Text}, for {cue.Text}");
                kept.Add(first);
                on.Add(missing);
                Run?.PutUpFirst.Add(missing);
                Release(missing);
                if (CueFigures.Named(cue).FirstOrDefault(n => !on.Contains(n)) is { } still)
                {
                    Run?.WaitingForFigure.Add((still, cue, tag));
                    continue;
                }
            }
            switch (CueFigures.Cleared(cue))
            {
                case CueFigures.ClearedType.All when on.Count == 0:
                    gone.Add(new Drop(cue.Text, Drop.CodeType.NotShown, "the board is already clear"));
                    continue;
                case CueFigures.ClearedType.One one when !on.Contains(one.Figure):
                    gone.Add(new Drop(cue.Text, Drop.CodeType.NotShown, $"{one.Figure} is not on the board"));
                    continue;
            }
            kept.Add(cue);
            switch (CueFigures.Cleared(cue))
            {
                case CueFigures.ClearedType.All:
                    Run?.ClearedFigures.UnionWith(on);
                    on = [];
                    break;
                case CueFigures.ClearedType.One one:
                    Run?.ClearedFigures.Add(one.Figure);
                    on.Remove(one.Figure);
                    on.ExceptWith(MembersReported(one.Figure));
                    break;
            }
            foreach (var made in MadeFigures(cue))
            {
                on.Add(made);
                Release(made);
            }
        }
        return (kept, released, gone);
    }

    /// `formats/cues.json` reading.again: a point at the targets of the last point kept is dropped when no other cue was kept
    /// since, that point was in this reply, and the work (code, a run, the learner's board) has not changed: the laser was just
    /// there and its soft mark still is. The line's end fades the mark, so a point in a later reply goes; so does one after a
    /// change of the work (R4).
    internal (List<Cue> Kept, List<Drop> Drops) DropRepeatedPoints(List<Cue> cues)
    {
        List<Cue> kept = [];
        List<Drop> drops = [];
        var reply = TeacherRepliesHeard;
        foreach (var cue in cues)
        {
            if (cue.Verb != "point")
            {
                kept.Add(cue);
                LastPoint = null;
                continue;
            }
            var targets = (cue.Args.GetValueOrDefault("where")?.ArrayValue ?? []).Select(v => v.StringValue).OfType<string>().ToList();
            if (LastPoint is { } last && last.Targets.SequenceEqual(targets) && last.Reply == reply && last.Work == WorkRevision)
            {
                drops.Add(new Drop(cue.Text, Drop.CodeType.Again, "the laser was just there and nothing has changed since"));
            }
            else
            {
                kept.Add(cue);
                LastPoint = (targets, reply, WorkRevision);
            }
        }
        return (kept, drops);
    }

    /// `formats/cues.json` reading.again, round four (C1): a point the page refused, or one of a tag the page never performed, put
    /// no laser anywhere, so the memory of it goes and the next point at those targets is drawn.
    internal void ForgetPointNeverDrawn(List<string> cues)
    {
        if (LastPoint is not { } last) return;
        foreach (var text in cues.Where(t => t.StartsWith("point ", StringComparison.Ordinal)))
        {
            var targets = (CueReader.Args("point", text).GetValueOrDefault("where")?.ArrayValue ?? []).Select(v => v.StringValue).OfType<string>().ToList();
            if (targets.SequenceEqual(last.Targets)) { LastPoint = null; return; }
        }
    }

    /// At the end of a reply, the cues still waiting for a figure it never showed: dropped with not-shown, logged and told.
    internal void DropCuesWaitingForFigures()
    {
        if (Run?.WaitingForFigure is not { Count: > 0 } waiting) return;
        Run!.WaitingForFigure = [];
        foreach (var w in waiting)
        {
            var drop = new Drop(w.Cue.Text, Drop.CodeType.NotShown, $"{w.Figure} is not on the board; show it first, then mark it");
            LogGuard($"dropped a cue ({RawEnum.Of(drop.Code)}: {drop.Hint}): {drop.Cue}");
            NoteDrawingProblem(drop.Cue, $"{RawEnum.Of(drop.Code)}: {drop.Hint}");
            NoteAimed([drop]);
            Log(new SessionEvent.KindType.CuesRead(w.Tag, [], [drop]));
        }
    }

    /// The addresses of the dropped cues that were read to their addresses and dropped after: kept for the reply they belong to, so
    /// the page counts a mark they reach as touched (`formats/figure.json` marks.ageing). A cue that was no cue, or not this room's to
    /// make, was never aimed at anything.
    internal void NoteAimed(List<Drop> drops)
    {
        var addresses = new List<string>();
        foreach (var drop in drops.Where(d => d.AimedAfterReading))
        {
            addresses.AddRange(CueReader.Addresses(drop.Cue));
            // A show dropped as idle would have touched a note it names (`formats/figure.json` engine.note): the figure's own id
            // reaches the figure whole, and touches no mark of a figure that is no note.
            if (drop.Code == Drop.CodeType.Again && drop.Cue.StartsWith("show ", StringComparison.Ordinal)
                && CueReader.Args("show", drop.Cue).GetValueOrDefault("figure")?.StringValue is { } figure)
            {
                addresses.Add(figure);
            }
        }
        if (addresses.Count == 0) return;
        var key = TeacherRepliesHeard + 1;
        if (!TeacherAimed.TryGetValue(key, out var aimed)) TeacherAimed[key] = aimed = [];
        aimed.AddRange(addresses);
    }

    /// The figures on the board as they will be once every cue sent or waiting is drawn: the page's latest report, then the cues
    /// published after it (less tags the page never performed), waiting for their word, and this reply's so far. Nil before
    /// the page's first report.
    internal HashSet<string>? FiguresOnBoard()
    {
        if (BoardReportLatest is not { } report) return null;
        // A scene's members are on the board with it: an address may name one before its colon (`formats/cues.json` reading.shown).
        var on = report.Figures.Where(f => f.Gone != true).SelectMany(f => new[] { f.Id }.Concat(f.Members ?? [])).ToHashSet();
        var drawings = InterviewerDrawings.Where(d => d.Id > report.Through && !CueSeqsFailed.Contains(d.Id)).Select(d => d.Drawing)
            .Concat(HeldDrawings.Select(h => h.Drawing)).ToList();
        if (Utterance is { } u)
        {
            foreach (var chunk in u.Chunks) drawings.AddRange(chunk.Drawings.Skip(chunk.DrawingsShown).Select(p => p.Drawing));
        }
        drawings.AddRange(Run?.Drawings.Select(p => p.Drawing) ?? []);
        foreach (var drawing in drawings)
        {
            if (drawing is not BoardDrawing.CuesCase c) continue;
            foreach (var cue in c.Tag.Cues)
            {
                switch (CueFigures.Cleared(cue))
                {
                    case CueFigures.ClearedType.All: on = []; break;
                    case CueFigures.ClearedType.One one:
                        on.Remove(one.Figure);
                        on.ExceptWith(MembersReported(one.Figure));
                        break;
                }
                on.UnionWith(MadeFigures(cue));
            }
        }
        return on;
    }

    /// The members of a scene on the page's last report: they leave the board with it.
    internal List<string> MembersReported(string of) =>
        BoardReportLatest?.Figures.FirstOrDefault(f => f.Id == of)?.Members ?? [];

    /// The figures a cue puts up that its text and the question's facts name: what it makes (`CueFigures.made`), and for a run the
    /// scene, whose id is the solution's, with the figures the run shows (`formats/board.schema.json` facts.runs shows), so a cue
    /// of the same reply may address a member before the page has reported it. A run the facts don't list puts up nothing here:
    /// the page refuses it and the model is told.
    internal List<string> MadeFigures(Cue cue)
    {
        if (CueFigures.Made(cue) is { } made) return [made];
        if (cue.Verb != "run") return [];
        var words = CueReader.Spaced(cue.Text);
        if (words.Count < 2) return [];
        // Their own run: the one the page holds, on the test it was recorded on when the cue names none.
        if (words[1] == "yours")
        {
            if (YoursHeld is not { } yours || !(words.Count < 4 || words[3] == yours.Test)) return [];
            return [yours.Solution, .. yours.Shows];
        }
        if (Config.Board?.Facts is not { } facts || facts["runs"]?.ArrayValue is not { } runs) return [];
        // With no test named the page runs the test in view, the question's example (formats/cues.json run).
        var solution = words[1];
        var test = words.Count >= 4 ? words[3] : facts["example"]?["id"]?.StringValue;
        if (runs.FirstOrDefault(r => r["solution"]?.StringValue == solution && r["test"]?.StringValue == test) is not { } found) return [];
        return [solution, .. (found["shows"]?.ArrayValue ?? []).Select(v => v.StringValue).OfType<string>()];
    }

    /// The run line of the page's last report, as given: the teacher may say a value it holds, the step's now and its next alike
    /// (`formats/cues.json` tag.checks typed-number).
    internal List<string> RunLineTexts() =>
        BoardReportLatest?.Run is { } run ? [Clamped(run.Text, RunMost)] : [];

    /// The texts the question states values in: its statement, its examples and its stored facts (`formats/cues.json` tag.checks
    /// typed-number, read by reading.forms).
    internal List<string> QuestionTexts()
    {
        var d = Config.Dossier;
        var texts = new List<string> { d.Statement };
        texts.AddRange(d.Examples.SelectMany(e => new[] { e.Input, e.Output, e.Explanation ?? "" }));
        if (Config.Board?.Facts is { } facts) texts.Add(facts.CompactText);
        return texts.Where(t => t.Length > 0).ToList();
    }

    /// The board's room for this session: Learn's is a lesson, the rest interviews.
    /// Help is in a help room until the solution is shown, then in a lesson (`formats/cues.json` rights.rooms.help).
    internal BoardRoom BoardRoom => Config.IsHelp && SolutionIsShown ? BoardRoom.Lesson : CueRights.Room(Config.Purpose);

    /// What the candidate said, each turn a text: a value in any form there is given (`formats/cues.json` tag.checks typed-number).
    /// Outside an interview, what the teacher has taught so far gives values too (`formats/cues.json` tag.checks typed-number):
    /// every line it said, the reply being read, the notes column's lines and what the board shows. A number said once in a lesson
    /// may go up later, in a note of its own. An interview gives only the learner's words and the question's.
    internal List<string> TaughtTexts()
    {
        if (BoardRoom == BoardRoom.Interview) return [];
        var lines = Transcript.Where(e => e.Speaker == Speaker.Interviewer).Select(e => e.Text).ToList();
        // The reply as said, without its tags: a cue's own words give nothing.
        var reply = System.Text.RegularExpressions.Regex.Replace(Run?.Raw ?? "", @"\[[^\[\]]*\]", " ");
        // The lesson's step titles too: a step's title can hold a number its stretch rounds (42.9 MB/s, said as about 43).
        // A written lesson's own words: its numbers are worked out in the lesson ("164 GB on disk"), and a note of one said as
        // "a hundred and sixty-four" was refused, so the sizing stretch put nothing on the board (13 Dec).
        var written = (Walk?.Outline.Steps ?? []).Select(s => s.Story).OfType<StoryStep>()
            .SelectMany(s => new[] { s.Frame }.Concat(s.Beats.SelectMany(b => new[] { b.Say, b.Note ?? "" })));
        return [.. lines, reply, .. LessonNoteLines.Select(l => l.Text), BoardReportLatest?.Text ?? "", .. Walk?.Outline.Steps.Select(s => s.Title) ?? [], .. written];
    }

    internal List<string> LearnerTexts() =>
        Transcript.Where(e => e.Speaker == Speaker.Candidate).Select(e => e.Text).ToList();

    /// A drawing that didn't reach the board: told on the next turn, so it can draw it again, fixed, rather than talk about a
    /// picture nobody can see. An interviewer is told too (round three, R3): its reasons are about the cue's form and the room,
    /// never the question's content.
    /// `thinker` is the reason in words true for the thinker, where the voice's own speak of its reply.
    /// `fix` is the page's working cue, when it gave one; `seq` the drawing the page refused it in. Each model keeps the newest
    /// `drawingProblemsKept`.
    internal void NoteDrawingProblem(string tag, string reason, string? thinker = null, BoardFix? fix = null, int? seq = null)
    {
        if (!Config.UsesCues) return;
        DrawingTrouble = DrawingTrouble.Append(DrawingProblem.Of(tag, reason, fix, seq)).TakeLast(DrawingProblemsKept).ToList();
        ThinkerTrouble = ThinkerTrouble.Append(DrawingProblem.Of(tag, thinker ?? reason, fix, seq)).TakeLast(DrawingProblemsKept).ToList();
    }

    /// The drawing problems the voice is told next, as lines.
    internal List<string> DrawingProblems => DrawingTrouble.Select(p => p.Line).ToList();

    /// The board page refused a drawing the engine let through: the candidate erased what it
    /// marks, say. Told the same way as one refused here.
    public Task DrawingFailed(string tag, string reason) => Actor.Run(() =>
    {
        if (!Started || Ended) return;
        ForgetPointNeverDrawn([tag]);
        LogGuard($"the board refused a drawing ({reason}): {tag}");
        Log(new SessionEvent.KindType.BoardRefused(tag, reason));
        NoteDrawingProblem(tag, CueRefusal(tag, reason));
        Publish();
    });

    /// The page refused a cue after its word was said, with its typed refusal: told with the page's fix, when it gave one. The
    /// pre-flight is there so this is rare; each is logged so it can be counted.
    public Task DrawingRefused(BoardResult result, int seq) => Actor.Run(() =>
    {
        if (!Started || Ended) return;
        var reason = result.Failure ?? "refused";
        ForgetPointNeverDrawn([result.Cue]);
        LogGuard($"the board refused a drawing ({reason}): {result.Cue}");
        Log(new SessionEvent.KindType.BoardRefused(result.Cue, reason));
        NoteDrawingProblem(result.Cue, CueRefusal(result.Cue, reason), fix: result.Fix, seq: seq);
        Publish();
    });

    /// How a cue the page refused is told (`formats/cues.json` reading.shown): a show or put refused is remembered; a later cue on
    /// that figure is told as following it, since the figure never reached the board.
    internal string CueRefusal(string text, string reason)
    {
        var verb = FirstWord(text);
        var cue = new Cue(verb, text, CueReader.Args(verb, text));
        if (CueFigures.Made(cue) is { } made)
        {
            RefusedFigures[made] = reason;
            return reason;
        }
        if (CueFigures.Named(cue).FirstOrDefault(f => RefusedFigures.ContainsKey(f)) is not { } figure || !RefusedFigures.TryGetValue(figure, out var why)) return reason;
        return $"not-shown: {figure} never reached the board, since its show was refused ({why}); show something that fits first";
    }

    /// Drawings tagged after the reply's last sentence. The words they go with are mostly the end
    /// of the reply ("Now another case. A deploy restarts the cache. Where do the opens go?"), so
    /// they go with the start of the third sentence from the end: shown now if it is already
    /// playing. Never before a sentence holding an earlier drawing, so they still appear in the
    /// order written.
    internal void AttachTrailingDrawings(List<PlacedDrawing> drawings)
    {
        if (Utterance is not { } u || u.Chunks.Count == 0) return;
        var last = u.Chunks.FindLastIndex(c => c.Drawings.Count > 0);
        var lastWithDrawing = last < 0 ? 0 : last;
        var k = Math.Max(u.Chunks.Count - 3, lastWithDrawing);
        // After the drawings already in that sentence, which may sit further in.
        var at = u.Chunks[k].Drawings.Count == 0 ? 0 : u.Chunks[k].Drawings.Max(p => p.At);
        u.Chunks[k].Drawings = [.. u.Chunks[k].Drawings, .. drawings.Select(p => new PlacedDrawing(p.Drawing, at))];
        Utterance = u;
        Run?.Drawings = [];
        ShowDueDrawings();
    }

    /// Puts on the board every drawing the voice has reached: all of them without audio output (a line is heard as it is
    /// shown), else by the playback's words heard so far. A drawing whose tag opens a sentence is reached when the sentence
    /// starts (its first word heard; the first sentence's as soon as the line is audible); one tagged after `n` of a sentence's
    /// words, when the `n`th is heard, so it lands as the next word is said. `completed`: the line played to its end.
    internal void ShowDueDrawings(bool completed = false)
    {
        if (Utterance is not { } stored || !stored.Chunks.Any(c => c.DrawingsShown < c.Drawings.Count)) return;
        var silent = Deps.SpeechOutput is null;
        if (!(silent || completed || stored.AudibleAt is not null)) return;
        // Swift works on a copy of the utterance and stores it at the end: what `put` reads meanwhile is the line as it was.
        var u = stored with { Chunks = stored.Chunks.Select(c => c with { }).ToList(), Drawn = [.. stored.Drawn] };
        var heard = u.HeardSpoken.SpokenWords.Count;
        var before = 0;
        for (var k = 0; k < u.Chunks.Count; k++)
        {
            var words = u.Chunks[k].Spoken.SpokenWords.Count;
            var written = WhitespaceWords(u.Chunks[k].Display).Count;
            while (u.Chunks[k].DrawingsShown < u.Chunks[k].Drawings.Count)
            {
                var placed = u.Chunks[k].Drawings[u.Chunks[k].DrawingsShown];
                var reached = silent || completed
                    || Reached(placed.At, written, words, before, heard, k == 0);
                if (!reached) break;
                Put(placed.Drawing);
                if (PutsFigureUp(placed.Drawing)) u.PutFigure = true;
                Walk?.ShownParts.UnionWith(PartsShown(placed.Drawing));
                u.Drawn.Add(new DrawnTag(placed.Drawing.Tag, k, placed.At));
                u.Chunks[k].DrawingsShown += 1;
            }
            before += words;
        }
        Utterance = u;
        // A sketch whose figure came before its word goes up now that its cue is drawn.
        if (Draws.Count > 0) SendReadyDraws();
    }

    /// Whether the voice has reached a tag that sat after `at` of a sentence's `written` words.
    /// The sentence as spoken may have more or fewer words ("O(n)" says "O of n"), so the place
    /// is scaled to it.
    internal static bool Reached(int at, int written, int spoken, int before, int heard, bool first)
    {
        if (!(at > 0 && spoken > 0)) return heard > before || (heard == before && (first || spoken == 0));
        var place = Math.Min(spoken, Math.Max(1, (int)Math.Round((double)at * spoken / Math.Max(written, 1), MidpointRounding.AwayFromZero)));
        return heard >= before + place;
    }

    /// One drawing onto the board: published for the room, and into the log. A drawing with a try whose run the page does not hold
    /// yet waits up to 1.5 seconds for it, and the drawings after it wait behind it, so they reach the page in order
    /// (`formats/cues.json` reading.notRun).
    internal void Put(BoardDrawing drawing)
    {
        HeldDrawings.Add((drawing, Now + RecordHold, Now));
        ReleaseHeldDrawings(publishing: false);
    }

    /// Until when a held drawing still waits: for a try's run, up to its hold; for its pre-flight, a short while after its word,
    /// or the repair's deadline. Nil when it waits for nothing.
    internal double? HoldUntil((BoardDrawing Drawing, double Until, double At) held)
    {
        if (held.Drawing is not BoardDrawing.CuesCase c) return null;
        var tag = c.Tag;
        double? until = null;
        if (tag.Cues.Any(cue => cue.Verb == "try" && Tries.GetValueOrDefault(cue.Text) is TryRun.Asking)) until = held.Until;
        if (PreflightWait(tag, held.At) is { } wait) until = Math.Max(until ?? wait, wait);
        return until;
    }

    /// The drawings held for a try, in order, as far as none waits for a run still being recorded: each try whose run the page
    /// holds goes, and one with no run is dropped with not-run, or told as the page's refusal when the page refused it.
    internal void ReleaseHeldDrawings(bool publishing = true)
    {
        var changed = false;
        while (HeldDrawings.Count > 0)
        {
            var head = HeldDrawings[0];
            if (HoldUntil(head) is { } until && Now < until) break;
            HeldDrawings.RemoveAt(0);
            changed = true;
            // Cues on a sketch still being drawn wait for it, apart: nothing else waits behind them.
            if (SettleTries(head.Drawing) is not { } tried || SettlePreflight(tried) is not { } preflown || HoldForDraws(preflown) is not { } settled) continue;
            InterviewerDrawings.Add(new InterviewerDrawing(InterviewerDrawings.Count + 1, Elapsed, settled));
            // Lines pointed at in the code are no drawing on the board, for the report's timeline.
            if (settled is BoardDrawing.CuesCase) Log(new SessionEvent.KindType.InterviewerDrew(settled.Tag));
            CollectLessonNotes(settled);
        }
        if (HeldDrawings.Count > 0 && HoldUntil(HeldDrawings[0]) is { } wakeAt)
        {
            var clock = Deps.Clock;
            Actor.Spawn(async ct =>
            {
                try { await clock.Sleep(wakeAt, ct); } catch (OperationCanceledException) { }
                ReleaseHeldDrawings();
            });
        }
        if (changed) SendReadyDraws();
        if (changed && publishing) Publish();
    }

    /// A drawing with each try settled: one whose run the page holds stays; one without is dropped and told. Nil when nothing is
    /// left of it.
    private BoardDrawing? SettleTries(BoardDrawing drawing)
    {
        if (drawing is not BoardDrawing.CuesCase c || !c.Tag.Cues.Any(cue => cue.Verb == "try")) return drawing;
        var tag = c.Tag;
        var kept = new List<Cue>();
        foreach (var cue in tag.Cues)
        {
            if (cue.Verb != "try" || !Tries.TryGetValue(cue.Text, out var state)) { kept.Add(cue); continue; }
            string why;
            switch (state)
            {
                case TryRun.Ready:
                    kept.Add(cue);
                    continue;
                case TryRun.Refused refused:
                    LogGuard($"the board refused a drawing ({refused.Value}): {cue.Text}");
                    NoteDrawingProblem(cue.Text, refused.Value);
                    continue;
                case TryRun.Failed failed:
                    why = failed.Value;
                    break;
                case TryRun.Asking:
                    why = "its run was not ready in time";
                    break;
                default:
                    throw new InvalidOperationException();
            }
            var drop = new Drop(cue.Text, Drop.CodeType.NotRun, why);
            LogGuard($"dropped a cue ({RawEnum.Of(drop.Code)}: {drop.Hint}): {drop.Cue}");
            NoteDrawingProblem(drop.Cue, $"{RawEnum.Of(drop.Code)}: {drop.Hint}");
            NoteAimed([drop]);
            Log(new SessionEvent.KindType.CuesRead(tag.Text, [], [drop]));
        }
        return kept.Count == 0 ? null : new BoardDrawing.CuesCase(new CueTag(tag.Text, kept));
    }

    // MARK: - try

    /// The learner's last turn, which a try's numbers must be in (`formats/board.schema.json` now.turn).
    internal string? LastLearnerTurn() => Transcript.LastOrDefault(e => e.Speaker == Speaker.Candidate)?.Text;

    /// The code of the session's last code run and its language: what yours runs (`formats/figure.json` steps.yours).
    internal (string Code, CodeLanguage Language)? LastCodeRun =>
        LastRunRecord is { } record ? (record.Code, record.Result.Language) : null;

    /// Asks the page what a try cue will run, records it unless the page holds it, and sends it by the trace call; when that is
    /// done, a drawing waiting for it goes (`formats/cues.json` reading.notRun).
    internal void StartTry(string text)
    {
        if (BoardPage is not { } page)
        {
            Tries[text] = new TryRun.Failed("the board can't take a recorded run now");
            return;
        }
        Tries[text] = new TryRun.Asking();
        // yours is the code of the run the models were last told of; a newer code run begun since makes it stale, and the
        // try's run of it is then not sent. The try waits its turn behind any recording on its way to the page.
        var dossier = Config.Dossier;
        var recorder = Deps.RunRecorder;
        var yours = LastCodeRun;
        var generation = YoursToldGeneration;
        OnYoursChain(async () =>
        {
            Func<Task<bool>> current = () => Actor.Run(() => YoursGeneration == generation);
            var state = await TryRunOf(text, page, recorder, dossier, yours, current);
            await Actor.Run(() => TryLanded(text, state));
        });
    }

    internal void TryLanded(string text, TryRun state)
    {
        if (Ended) return;
        Tries[text] = state;
        if (state is TryRun.Failed failed) LogGuard($"no run for {text}: {failed.Value}");
        ReleaseHeldDrawings();
    }

    /// One try's run (`formats/figure.json` engine.try): the args call, the recording, and the trace call. Swift's static
    /// `tryRun`; C# can't name a method after the type `TryRun` it returns.
    internal static async Task<TryRun> TryRunOf(string text, BoardPageCall page, IRunRecorder? recorder, ProblemDossier dossier,
                                                (string Code, CodeLanguage Language)? yours, Func<Task<bool>>? isCurrent = null)
    {
        isCurrent ??= () => Task.FromResult(true);
        if (await page(new BoardRequest.OpType.Args(text)) is not { Ok: true, Args: { } answer })
        {
            return new TryRun.Failed("the board did not say what it would run");
        }
        if (answer is not BoardArgs.Will will)
        {
            if (answer is BoardArgs.Refused refusedArgs) return new TryRun.Refused(refusedArgs.Result.Failure ?? "bad-target: the board refused it");
            return new TryRun.Failed("the board did not say what it would run");
        }
        var (solution, test, held, named) = (will.Solution, will.Test, will.Held, will.Args);
        if (held) return new TryRun.Ready();
        if (recorder is null) return new TryRun.Failed("there is no Python 3 on this Mac to record it");
        // A class question's run is one of its tests, the constructor and every call (engine.try): never on given values.
        List<string> names;
        if (dossier.Signature is Signature.Function { Value: var signature }) names = signature.Params.Select(p => p.Name).ToList();
        else if (test == "given") return new TryRun.Failed("a class question is tried on its tests");
        else names = ["calls", "inputs"];
        var approach = dossier.SolutionLadder.FirstOrDefault(s => s.Id == solution);
        string code;
        if (solution == "yours")
        {
            if (yours is not { } own) return new TryRun.Failed("the learner's code has not run yet");
            if (!await recorder.CanRecord(own.Language)) return new TryRun.Failed("their code's language can't be recorded on this Mac");
            code = own.Code;
        }
        else if ((approach?.ReferencePython ?? dossier.WrongApproaches.FirstOrDefault(w => w.Id == solution)?.ReferencePython) is { } python)
        {
            code = python;
        }
        else
        {
            return new TryRun.Failed($"{solution} has no Python to run");
        }
        List<JSONValue> args;
        JSONValue? expected = null;
        if (test == "given")
        {
            var values = names.Select(n => named?.GetValueOrDefault(n)).OfType<JSONValue>().ToList();
            if (values.Count != names.Count) return new TryRun.Failed("the board did not give every argument");
            args = values;
        }
        else
        {
            if (dossier.Tests.FirstOrDefault(t => t.Id == test) is not { } stored) return new TryRun.Failed($"{test} is not one of the question's tests");
            args = stored.Args;
            expected = stored.Expected;
        }
        var language = solution == "yours" ? yours?.Language ?? CodeLanguage.Python : CodeLanguage.Python;
        var requests = new List<RunRecordRequest> { new(code, solution, test, args, stops: solution == "yours", language: language) };
        // On given values, yours or a wrong idea says the right answer beside its own: the first solution's (engine.try).
        var right = test == "given" && approach is null ? dossier.SolutionLadder.FirstOrDefault(s => s.ReferencePython is not null) : null;
        if (right?.ReferencePython is { } rightPython)
        {
            requests.Add(new RunRecordRequest(rightPython, right.Id, test, args, stops: false));
        }
        var outcomes = await recorder.Record(requests, dossier);
        if (outcomes.FirstOrDefault() is not RunRecordOutcome.Recorded { Trace: var trace, Actual: var actual })
        {
            if (outcomes.FirstOrDefault() is RunRecordOutcome.Refused refusedRun) return new TryRun.Failed(NotRunHint(refusedRun.Code, ownSolution: approach is not null));
            return new TryRun.Failed("no run came of it");
        }
        if (test == "given")
        {
            if (approach is not null)
            {
                if (actual is null) return new TryRun.Failed(NotRunHint("error", ownSolution: true));
                expected = actual;
            }
            else
            {
                if (!(outcomes.Count > 1 && outcomes[1] is RunRecordOutcome.Recorded { Actual: { } rightAnswer })) return new TryRun.Failed(NotRunHint("error", ownSolution: true));
                if (actual is not null && await recorder.Accepts(actual, rightAnswer, args, dossier))
                {
                    expected = actual;
                }
                else
                {
                    expected = rightAnswer;
                }
            }
        }
        if (expected is null) return new TryRun.Failed("no run came of it");
        var byName = new Dictionary<string, JSONValue>();
        foreach (var (name, value) in names.Zip(args)) byName.TryAdd(name, value);
        var run = BoardRequest.RecordedRun(solution, test, byName, expected, trace);
        if (solution == "yours" && !await isCurrent()) return new TryRun.Failed("their code changed since the run it would show");
        return (await page(new BoardRequest.OpType.Trace(run)))?.Held switch
        {
            BoardHeld.Holds => new TryRun.Ready(),
            BoardHeld.Refused refusedHeld => new TryRun.Failed($"{refusedHeld.Code}: {refusedHeld.Hint}"),
            _ => new TryRun.Failed("the board did not take the run"),
        };
    }

    /// reading.notRun's plain line for a recorder's refusal: the run is too long, too big or too deep to step; the question's own
    /// solution stops with an error on these values; or what the code holds that a run can't show.
    internal static string NotRunHint(string code, bool ownSolution) => code switch
    {
        "too-long" or "too-big" or "too-deep" or "too-slow" or "ranOut" => "the run is too long, too big or too deep to step",
        "error" => ownSolution ? "the question's own solution stops with an error on these values, so they may be outside what the question allows"
            : "the code could not be loaded to run on these values",
        "unsupported" => "it uses something a run can't show",
        _ => $"no run came of it ({code})",
    };

    /// What the talker remembers saying: the words heard, with each tag it drew where it sat, so its
    /// history shows tags in the middle of sentences, as it is asked to write them. Tags reached
    /// past the last word heard follow it.
    internal static string LineWithTags(List<Chunk> chunks, List<DrawnTag> drawn, int heardWords)
    {
        var output = new List<string>();
        var count = 0;
        var placed = new HashSet<int>();
        void Tags(int chunk, int at, bool orLater = false)
        {
            for (var n = 0; n < drawn.Count; n++)
            {
                var t = drawn[n];
                if (!(t.Chunk == chunk && (t.At == at || (orLater && t.At > at)) && !placed.Contains(n))) continue;
                output.Add(t.Tag);
                placed.Add(n);
            }
        }
        for (var k = 0; k < chunks.Count; k++)
        {
            var words = WhitespaceWords(chunks[k].Display);
            var stop = false;
            for (var i = 0; i < words.Count; i++)
            {
                Tags(k, i);
                if (!(count < heardWords)) { stop = true; break; }
                output.Add(words[i]);
                count += 1;
            }
            if (stop) break;
            Tags(k, words.Count, orLater: true);
        }
        for (var n = 0; n < drawn.Count; n++) { if (!placed.Contains(n)) output.Add(drawn[n].Tag); }
        return string.Join(" ", output);
    }

    // MARK: - C# helpers

    /// `text.prefix { $0 != " " }`: the text up to its first space.
    private static string FirstWord(string text)
    {
        var space = text.IndexOf(' ');
        return space < 0 ? text : text[..space];
    }

    /// `split(whereSeparator: \.isWhitespace)`: the runs of characters that are no whitespace.
    private static List<string> WhitespaceWords(string text)
    {
        var words = new List<string>();
        var current = new System.Text.StringBuilder();
        foreach (var c in Characters.Of(text))
        {
            if (Characters.IsWhitespace(c))
            {
                if (current.Length > 0) words.Add(current.ToString());
                current.Clear();
            }
            else
            {
                current.Append(c);
            }
        }
        if (current.Length > 0) words.Add(current.ToString());
        return words;
    }
}
