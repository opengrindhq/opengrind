namespace OpenGrind.Core;

/// The whiteboard: drawing counts as working, and a settled picture goes to the
/// talker with its next request and to the thinker with its next run, each only if the board
/// changed since that model last saw it. A picture never starts a turn by itself: the interviewer
/// sees it when it next has a reason to speak.
///
/// Swift's `extension InterviewEngine: BoardFeedback {}` is the `IBoardFeedback` here: its members are this file's
/// `BoardReport`, `BoardCuesFailed`, `BoardTookOff` and `BoardEffects`, and Drawing's `DrawingFailed` and `DrawingRefused`.
public sealed partial class InterviewEngine : IBoardFeedback
{
    /// What a model that can't see pictures is told, once, when the candidate first draws.
    internal const string BoardUnseenNote = "[the candidate drew on the whiteboard; you can't see it]";
    /// Stands in for a picture already in history when the model in place now can't see
    /// pictures (the room switched to it mid-interview).
    internal const string PictureUnseen = "[a picture of the whiteboard, which you can't see]";

    /// The candidate is drawing (the page reports the first stroke at once, then at most one
    /// every 5 s). Like typing, it holds off the silence nudges.
    public Task BoardActivity() => Actor.Run(() =>
    {
        if (!Started || Ended) return;
        LastDrewAt = Elapsed;
    });

    /// The whiteboard has been still for a moment after a change, and `snapshot` is its picture.
    ///
    /// Nothing is said because of it: the picture waits for the talker's next request (the newest
    /// replacing an unsent one) and the thinker runs after the quiet a code change waits for. An
    /// empty board before anything was drawn tells nobody anything and is ignored; one after a
    /// drawing is said in words ("cleared"), with no picture.
    ///
    /// A picture whose only change is the interviewer's own drawing (`byCandidate` false) still goes
    /// to the talker, so it sees the board as the candidate does, but it isn't work: no nudge is
    /// held off, no note goes stale, no thinker run is due (the thinker sees it on its next run).
    public Task BoardChanged(BoardSnapshot snapshot) => Actor.Run(() =>
    {
        if (!Started || Ended) return;
        if (Board is { } board && board.Png.AsSpan().SequenceEqual(snapshot.Png) && board.ElementCount == snapshot.ElementCount) return;
        if (snapshot.IsEmpty && (Board?.IsEmpty ?? true)) return;
        Board = snapshot;
        BoardAt = Elapsed;
        BoardRevision += 1;
        Log(new SessionEvent.KindType.BoardChanged(snapshot.Width, snapshot.Height, snapshot.ElementCount, snapshot.Hash,
                                                   snapshot.ByCandidate));
        AttachBoardForTalker();
        if (snapshot.ByCandidate)
        {
            LastDrewAt = Elapsed;
            WorkRevision += 1;
            DropStaleCutIn(because: "the whiteboard changed");
            ScheduleWakeAtElapsed(ThinkerCadence.BoardChanged(at: Elapsed));
        }
        Publish();
    });

    /// Puts the board as it is now at the end of the talker's next user turn, replacing a
    /// picture no committed request has carried.
    internal void AttachBoardForTalker()
    {
        if (Board is not { } board) return;
        var clock = DossierRenderer.Clock(BoardAt);
        if (TalkerSeesImages)
        {
            if (board.IsEmpty)
            {
                // Cleared before the talker saw anything: there is nothing to take back.
                Conversation.Attach(Conversation.HasImages
                    ? new TalkerConversation.AttachmentType(BoardRevision, [new ContentBlock.Text($"[the candidate cleared the whiteboard, {clock}]")])
                    : null);
            }
            else
            {
                Conversation.Attach(new TalkerConversation.AttachmentType(BoardRevision, [
                    new ContentBlock.Text($"[the whiteboard as it is now, {clock}]"), new ContentBlock.Image(board.Png, "image/png"),
                ]));
            }
        }
        else if (!board.IsEmpty && !TalkerToldBoardUnseen)
        {
            TalkerToldBoardUnseen = true;
            Conversation.Attach(new TalkerConversation.AttachmentType(BoardRevision, [new ContentBlock.Text(BoardUnseenNote)]));
        }
    }

    internal bool TalkerSeesImages => Deps.Talker.AcceptsImages(model: Settings.TalkerModel);
    internal bool ThinkerSeesImages => Deps.Thinker.AcceptsImages(model: Settings.ThinkerModel);

    /// The whiteboard news for a thinker run, if the board changed since the thinker was last
    /// told; marks it told.
    internal ThinkerUpdate.BoardType? BoardForThinker()
    {
        if (Board is not { } board || ThinkerBoardRevision == BoardRevision) return null;
        ThinkerBoardRevision = BoardRevision;
        if (ThinkerSeesImages)
        {
            return board.IsEmpty ? new ThinkerUpdate.BoardType.Cleared(BoardAt) : new ThinkerUpdate.BoardType.Picture(board, BoardAt);
        }
        if (board.IsEmpty || ThinkerToldBoardUnseen) return null;
        ThinkerToldBoardUnseen = true;
        return new ThinkerUpdate.BoardType.Unseen(BoardAt);
    }

    /// Learn's board lines for a live state: the page's report of what is on the board, then whether the candidate has drawn
    /// anything. The second line comes from the latest settled picture, so it is left out while they are drawing (it would be
    /// out of date, beside "they're drawing right now") and when the page doesn't count.
    internal string TeachingBoardLine(bool forThinker = false)
    {
        var drawings = CueBoardLine(forThinker: forThinker) ?? "";
        if (DrawingAgo is not null || LearnerMarksLine(Board?.CandidateElements, forThinker: forThinker) is not { } marks) return drawings;
        return drawings.Length == 0 ? marks : drawings + " " + marks;
    }

    /// Whether the learner has drawn anything, from the page's count of marks that aren't the interviewer's: "Their own marks
    /// on the board: none …" for the talker, or from the second mentor's side with `forThinker`. Without it both models guessed
    /// whose a drawing was when the learner spoke of "the diagram". The learner's pen is the accent and the teacher's
    /// the plain pen, so the indigo is theirs. Nil when the page doesn't count.
    public static string? LearnerMarksLine(int? count, bool forThinker = false)
    {
        if (count is not { } n) return null;
        var who = forThinker ? "The learner's" : "Their";
        var mine = forThinker ? "the mentor's" : "yours";
        if (n == 0) return $"{who} own marks on the board: none, so everything on it is {mine}.";
        var apart = forThinker ? "the mentor's are in the plain pen, apart from its highlights and pointers" : "yours are in the plain pen, apart from your highlights and pointers";
        return $"{who} own marks on the board: some (the picture shows them in indigo; {apart}).";
    }

    // MARK: - The new board's report

    /// The page's report after it applied a tag of cues, or after it opened: what is on the board. The newest is kept for the
    /// models' board line.
    public Task BoardReport(BoardReport report) => Actor.Run(() =>
    {
        if (Ended) return;
        BoardReportLatest = report;
        NoteYoursShown(report);
        FiguresReported.UnionWith(report.Figures.Select(f => f.Id));
        foreach (var figure in report.Figures)
        {
            if (figure.Gone != true) RefusedFigures.Remove(figure.Id);
        }
    });

    /// Gives the session another client than the bundled one: for a test of a verb this build does not perform yet.
    internal void UseBoardClient(ClientInfo client) { BoardClient = client; }

    /// The board line when the session uses cues (3.8 of the plan, R20): the report's text if it changed (`BoardReport.told`) since this
    /// model last got it, else `formats/sheet.json` report.unchanged; then the cues accepted but not drawn yet, if any. Nil before
    /// the page has reported and with nothing waiting. The talker's is counted as told only once a reply carrying it is heard
    /// (`talkerReportOffered`), as its state message is kept in history only then.
    internal string? CueBoardLine(bool forThinker)
    {
        if (!Config.UsesCues) return null;
        var lines = new List<string>();
        if (BoardReportLatest is { } report)
        {
            var told = forThinker ? ThinkerReportThrough : TalkerReportThrough;
            if (told == report.Told)
            {
                lines.Add(ReportUnchanged);
            }
            else
            {
                // The run line follows the text on a line of its own, whenever the model gets the report: it is how the teacher
                // learns what the step did and what the next one will do, so it can say true values.
                lines.Add(report.Text);
                if (report.Run is { } run) lines.Add(Clamped(run.Text, to: RunMost));
            }
            if (forThinker) ThinkerReportThrough = report.Told; else TalkerReportOffered = report.Told;
        }
        var waiting = CuesNotDrawn();
        if (waiting.Count > 0) lines.Add(ReportWaiting.Replace("{cues}", string.Join("; ", waiting), StringComparison.Ordinal));
        return lines.Count == 0 ? null : string.Join("\n", lines);
    }

    /// The texts of cues accepted but not drawn yet: published to the room after the report's last seq, or still waiting for
    /// their word.
    internal List<string> CuesNotDrawn()
    {
        var through = BoardReportLatest?.Through ?? 0;
        var drawings = InterviewerDrawings.Where(d => d.Id > through && !CueSeqsFailed.Contains(d.Id)).Select(d => d.Drawing)
            .Concat(HeldDrawings.Select(h => h.Drawing)).ToList();
        if (Utterance is { } u)
        {
            foreach (var chunk in u.Chunks) drawings.AddRange(chunk.Drawings.Skip(chunk.DrawingsShown).Select(p => p.Drawing));
        }
        drawings.AddRange(Run?.Drawings.Select(p => p.Drawing) ?? Enumerable.Empty<BoardDrawing>());
        var texts = drawings.SelectMany(d => d.Cues.Select(c => c.Text)).ToList();
        // A sketch being drawn, and the cues waiting for it.
        foreach (var draw in Draws)
        {
            var add = new List<string> { draw.Cue }.Concat(draw.Waiting.SelectMany(w => w.Cues.Select(c => c.Text)))
                .Where(t => !texts.Contains(t)).ToList();
            texts.AddRange(add);
        }
        return texts;
    }

    /// A published tag of cues the page never performed: its call failed, or the page refused it whole (not open, a newer
    /// format, a bad request). Each cue is told as a refused drawing is, and the tag no longer counts as waiting to be drawn.
    public Task BoardCuesFailed(int seq, List<string> cues, string reason) => Actor.Run(() =>
    {
        if (!Started || Ended) return;
        CueSeqsFailed.Add(seq);
        ForgetPointNeverDrawn(cues);
        foreach (var cue in cues)
        {
            LogGuard($"the board refused a drawing ({reason}): {cue}");
            NoteDrawingProblem(cue, reason);
        }
        Publish();
    });

    /// A cue an older page performed by taking an older mark off to make room (its answer says "took off"): told on the teacher's
    /// next turn, so it doesn't talk about a mark that is gone. Interviews draw inputs only, so nothing is said there.
    public Task BoardTookOff(string cue, string did) => Actor.Run(() =>
    {
        if (!Started || Ended || !Config.DrawingPolicy.IsTeaching) return;
        var i = did.IndexOf("took off", StringComparison.Ordinal);
        var what = i >= 0 ? did[i..] : did;
        LogGuard($"the board {what}, for {cue}");
        NoteBoardNews($"{cue}: {what}");
        Publish();
    });

    /// What a cue did beyond what it asked, typed (`formats/figure.json` engine.effects): told to both models on their next turn
    /// in plain words, a replaced figure with the cue that would have kept both. An interview is told only a replaced figure, which
    /// is what matters to an interviewer: an input it showed is no longer what the candidate sees.
    public Task BoardEffects(string cue, List<BoardEffect> effects) => Actor.Run(() =>
    {
        if (!Started || Ended || !Config.UsesCues) return;
        var interview = !Config.DrawingPolicy.IsTeaching;
        var told = false;
        foreach (var effect in effects)
        {
            if (EffectLine(cue, effect, interview: interview) is not { } line) continue;
            LogGuard($"the board: {line}");
            NoteBoardNews(line);
            told = true;
        }
        if (told) Publish();
    });

    /// One effect in words, or nil when it is not told.
    internal static string? EffectLine(string cue, BoardEffect effect, bool interview)
    {
        var what = effect.Id is { } id ? $"{id} on {effect.Figure}" : effect.Figure;
        var by = cue.Length == 0 ? "" : $"{cue}: ";
        switch (effect.Kind)
        {
            case "replaced":
            {
                var held = effect.Parts is { } parts ? (parts == 1 ? "the 1 value it held" : $"the {parts} values it held") : "what it held";
                var line = $"{by}{effect.Figure} was drawn again in place of the figure of that id; {held} are off the board";
                if (effect.Fix is { } fix) line += $"; to keep both, write {fix.Cue}";
                return line;
            }
            case "took-off" when !interview:
            {
                var why = effect.Reason switch
                {
                    "example" => "another example took the place of the question's",
                    "data-changed" => "its figure was drawn again from other values",
                    "keeps" => "a figure keeps only so many marks of that kind, and a newer one came",
                    "most" => "a figure holds only so many marks, and a newer one came",
                    "run" => "the run put up in its place what it shows",
                    "aged" => "no cue had touched it for a few replies",
                    _ => "the board made room",
                };
                return $"{by}{what} went off the board: {why}";
            }
            case "fallback":
                // A callout or an arrow with no room near its target, drawn otherwise (`formats/figure.json` marks.fallback).
                return effect.Became switch
                {
                    "pointer" => $"{by}no room for it there, so it is a pointer, {what}, its words cut short",
                    "line" => $"{by}no room for its curve, so it is a straight arrow, {what}",
                    _ => $"{by}no room for it on {effect.Figure}, so the laser pointed there and nothing was left",
                };
            default:
                return null;
        }
    }

    /// `formats/sheet.json` report.unchanged, from the bundled copy.
    internal static string ReportUnchanged => SheetReport.Unchanged;

    /// `formats/sheet.json` report.waiting, the line that lists cues not drawn yet in place of {cues}, from the bundled copy.
    internal static string ReportWaiting => SheetReport.Waiting;

    /// `formats/sheet.json` report.runMost: the most code points of a run line. The page builds it within that, cutting its items;
    /// this only holds a line from a page that did not, so a long line never eats the model's room.
    internal static int RunMost => SheetReport.RunMost;

    /// A text of at most `most` code points, cut with an ellipsis as formats/sheet.json report.run.longest cuts a word.
    internal static string Clamped(string text, int to)
    {
        var most = to;
        if (CueScalars.Count(text) <= most) return text;
        return CueScalars.Prefix(text, most - 1) + "…";
    }

    /// Swift's lazy `static let`s read from formats/sheet.json: a nested class, so they are read in this order on first use
    /// (static fields across a partial class's files have no order).
    private static class SheetReport
    {
        public static readonly Dictionary<string, string> Words = LoadWords();
        public static readonly string Unchanged =
            Words.GetValueOrDefault("unchanged") ?? throw new InvalidOperationException("the bundled Formats/sheet.json has no report.unchanged");
        public static readonly string Waiting =
            Words.GetValueOrDefault("waiting") ?? throw new InvalidOperationException("the bundled Formats/sheet.json has no report.waiting");
        public static readonly int RunMost = LoadRunMost();

        private static JSONValue? Report()
        {
            try { return JSONValue.Parse(BoardFormats.Data("sheet"))["report"]; }
            catch (Exception) { return null; }
        }

        private static int LoadRunMost() =>
            Report()?["runMost"]?.IntValue is { } most ? (int)most
                : throw new InvalidOperationException("the bundled Formats/sheet.json has no report.runMost");

        private static Dictionary<string, string> LoadWords()
        {
            if (Report() is not JSONValue.Object report) throw new InvalidOperationException("the bundled Formats/sheet.json has no report");
            return report.Value.Where(p => p.Value is JSONValue.String).ToDictionary(p => p.Key, p => ((JSONValue.String)p.Value).Value);
        }
    }

    /// The candidate drew after the latest picture, a moment ago: a drawing still in progress,
    /// which the talker's live state says not to comment on.
    internal double? DrawingAgo
    {
        get
        {
            if (LastDrewAt is not { } drew || !(Board is null || drew > BoardAt)) return null;
            var ago = Elapsed - drew;
            return ago <= 10 ? ago : null;
        }
    }
}
