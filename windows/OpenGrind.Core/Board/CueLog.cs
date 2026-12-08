using System.Globalization;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace OpenGrind.Core;

/// Every cue of a session as the new board saw it, one entry a cue in the order the reader read them: when, the
/// sentence it sits in, the reader's verdict, when its word was said, and what the page did with it. `opengrind simulate` writes
/// these as `cues.jsonl`, and the board replay tool puts a picture beside each.
public sealed record CueLogEntry
{
    [JsonConverter(typeof(RawEnum<VerdictType>))]
    public enum VerdictType { Accepted, Refused }

    /// What the page did with an accepted cue.
    public sealed record PageType
    {
        [JsonRequired] public bool Ok { get; set; }
        /// What it did, when it did it.
        public string? Did { get; set; }
        /// Why not, as the page or the call put it: a refusal code of `formats/figure.json`, or a whole-call failure.
        public string? Code { get; set; }
        public string? Hint { get; set; }
        /// For a run or a step, the board's run line after its tag (`formats/board.schema.json` report.run): what the teacher's
        /// next turn is told this step did and the next will do.
        public string? Run { get; set; }

        public PageType(bool ok, string? did = null, string? code = null, string? hint = null, string? run = null)
        {
            Ok = ok; Did = did; Code = code; Hint = hint; Run = run;
        }
    }

    /// 1, 2, … in the order read.
    [JsonRequired] public int Order { get; set; }
    /// Session seconds when the reader read the tag.
    [JsonRequired] public double T { get; set; }
    /// The tag as the reply held it.
    [JsonRequired] public string Tag { get; set; }
    /// The cue's text; empty when the whole tag could not be read.
    [JsonRequired] public string Cue { get; set; }
    public string? Verb { get; set; }
    [JsonRequired] public VerdictType Reader { get; set; }
    /// The reader's drop code and hint, for a refused cue.
    public string? Code { get; set; }
    public string? Hint { get; set; }
    /// The sentence of the reply the tag belongs to (the one it sits in, or opens), tags taken out.
    public string? Sentence { get; set; }
    /// The whole line that was said, as heard.
    public string? Line { get; set; }
    /// The learner's last message before the reply.
    public string? Learner { get; set; }
    /// The drawing seq it was sent to the page as, once its word was said; nil for a cue never drawn (refused, or its line cut
    /// off before its word).
    public int? Seq { get; set; }
    /// Session seconds when its word was said.
    public double? DrawnAt { get; set; }
    /// Nil when it never reached the page, or the session ran with no page.
    public PageType? Page { get; set; }
    /// What the page's trial said before its sentence was spoken: the tag's verdict (ok, fixed, repair, dropped,
    /// none, stale, late), and for a cue it refused, "refused CODE, " before it; a repair's outcome after it. Nil with no trial.
    public string? Preflight { get; set; }
    /// For a cue of a tag drawn in place of another: "fix of TAG", "repair of TAG" or "left of TAG".
    public string? From { get; set; }

    public CueLogEntry(int order, double t, string tag, string cue, VerdictType reader, string? verb = null, string? code = null,
                       string? hint = null, string? sentence = null, string? line = null, string? learner = null, int? seq = null,
                       double? drawnAt = null, PageType? page = null, string? preflight = null, string? from = null)
    {
        Order = order; T = t; Tag = tag; Cue = cue; Verb = verb; Reader = reader; Code = code; Hint = hint; Sentence = sentence;
        Line = line; Learner = learner; Seq = seq; DrawnAt = drawnAt; Page = page; Preflight = preflight; From = from;
    }

    [JsonConstructor] internal CueLogEntry() { Tag = Cue = ""; }

    /// Whether the page refused it after its word was said: what the pre-flight is there to make rare.
    [JsonIgnore] public bool RefusedLate => Page?.Ok == false && DrawnAt is not null;
}

/// What the page answered for one tag of cues, by seq.
public abstract record CuePageOutcome
{
    private CuePageOutcome() { }

    /// run is the report's run line after the tag, when a run is on the board.
    public sealed record Performed(List<BoardResult> Results, string? Run = null) : CuePageOutcome;
    /// The call failed or the page refused the whole tag: "<code>: <hint>".
    public sealed record Whole(string Reason) : CuePageOutcome;
}

public static class CueLog
{
    /// The entries of a session from its events (the reader's `cuesRead`, the talker's replies, the transcript), the drawings it
    /// published and the page's answers by seq.
    public static List<CueLogEntry> Entries(List<SessionEvent> events, List<InterviewerDrawing> drawings, Dictionary<int, CuePageOutcome>? page = null)
    {
        page ??= [];
        var output = new List<CueLogEntry>();
        string? learner = null;
        // The reads whose kept cues are still to be matched to a published drawing, with their entries' places in `out`.
        var reads = new List<(string Tag, List<string> Kept, (int Start, int End) Entries)>();
        // Each tag's latest entries, and the tags drawn in place of another, with where they came from.
        var latest = new Dictionary<string, (int Start, int End)>();
        var derived = new Dictionary<string, (string From, string Original)>();
        var replies = events.Select(e => e.Kind is SessionEvent.KindType.TalkerReply r ? ((double T, TalkerReplyRecord Record)?)(e.T, r.Record) : null)
            .OfType<(double T, TalkerReplyRecord Record)>().ToList();
        foreach (var e in events)
        {
            switch (e.Kind)
            {
                case SessionEvent.KindType.Transcript { Entry: { Speaker: Speaker.Candidate } entry } when entry.Text.Length > 0:
                    learner = entry.Text;
                    break;
                case SessionEvent.KindType.CuesRead read:
                    {
                        var tag = read.Tag;
                        var reply = replies.Where(r => r.T >= e.T - 1e-9 && r.Record.Raw.Contains(tag, StringComparison.Ordinal))
                            .Select(r => r.Record).FirstOrDefault();
                        var sentence = reply is null ? null : SentenceAround(tag, reply.Raw);
                        CueLogEntry Entry(string cue, CueLogEntry.VerdictType verdict, Drop? drop) =>
                            new(output.Count + 1, e.T, tag, cue, verdict, verb: VerbOf(cue), code: drop is null ? null : RawEnum.Of(drop.Code), hint: drop?.Hint,
                                sentence: sentence, line: reply?.Spoken, learner: learner);
                        // In the order the tag wrote them: kept cues and drops are each in written order, so interleave by position.
                        var positions = read.Kept.Select(cue => (Cue: cue, Drop: (Drop?)null)).Concat(read.Drops.Select(d => (Cue: d.Cue, Drop: (Drop?)d)))
                            .OrderBy(p => p.Cue.Length == 0 || tag.IndexOf(p.Cue, StringComparison.Ordinal) < 0 ? tag.Length : tag.IndexOf(p.Cue, StringComparison.Ordinal))
                            .ToList();
                        var first = output.Count;
                        foreach (var (cue, drop) in positions) output.Add(Entry(cue, drop is null ? CueLogEntry.VerdictType.Accepted : CueLogEntry.VerdictType.Refused, drop));
                        if (derived.TryGetValue(tag, out var d))
                        {
                            CueLogEntry? original = latest.TryGetValue(d.Original, out var originalRange) && originalRange.Start < originalRange.End
                                ? output[originalRange.Start] : null;
                            for (var i = first; i < output.Count; i++)
                            {
                                output[i].From = d.From;
                                output[i].Sentence ??= original?.Sentence;
                                output[i].Line ??= original?.Line;
                                output[i].Learner = original?.Learner ?? output[i].Learner;
                            }
                        }
                        latest[tag] = (first, output.Count);
                        if (read.Kept.Count > 0) reads.Add((tag, read.Kept, (first, output.Count)));
                        break;
                    }
                case SessionEvent.KindType.BoardTrial trial:
                    {
                        if (trial.Into is { } into && !derived.ContainsKey(into))
                            derived[into] = (trial.Verdict == "fixed" ? $"fix of {trial.Tag}" : $"left of {trial.Tag}", trial.Tag);
                        if (!latest.TryGetValue(trial.Tag, out var range)) break;
                        for (var i = range.Start; i < range.End; i++)
                        {
                            if (output[i].Reader != CueLogEntry.VerdictType.Accepted || output[i].Preflight is not null) continue;
                            var prefix = output[i].Cue + ": ";
                            var refused = trial.Refused.FirstOrDefault(r => r.StartsWith(prefix, StringComparison.Ordinal));
                            var code = refused?[(output[i].Cue.Length + 2)..];
                            output[i].Preflight = code is null ? trial.Verdict : $"refused {code}, {trial.Verdict}";
                        }
                        break;
                    }
                case SessionEvent.KindType.BoardSwap swap:
                    derived[swap.Into] = ($"fix of {swap.Tag}", swap.Tag);
                    break;
                case SessionEvent.KindType.BoardRepair repair:
                    {
                        if (latest.TryGetValue(repair.Tag, out var range))
                        {
                            for (var i = range.Start; i < range.End; i++)
                            {
                                if (output[i].Reader == CueLogEntry.VerdictType.Accepted) output[i].Preflight = (output[i].Preflight ?? "repair") + ": " + repair.Result;
                            }
                        }
                        if (repair.Into is { } into && !derived.ContainsKey(into))
                            derived[into] = (repair.Result == "drawn" ? $"repair of {repair.Tag}" : $"left of {repair.Tag}", repair.Tag);
                        break;
                    }
                default:
                    break;
            }
        }
        foreach (var drawing in drawings.OrderBy(d => d.Id))
        {
            if (drawing.Drawing is not BoardDrawing.CuesCase { Tag: var tag }) continue;
            var texts = tag.Cues.Select(c => c.Text).ToList();
            var k = reads.FindIndex(r => r.Tag == tag.Text && r.Kept.SequenceEqual(texts));
            if (k < 0) continue;
            var read = reads[k];
            reads.RemoveAt(k);
            for (var i = read.Entries.Start; i < read.Entries.End; i++)
            {
                if (output[i].Reader != CueLogEntry.VerdictType.Accepted) continue;
                output[i].Seq = drawing.Id;
                output[i].DrawnAt = drawing.At;
                output[i].Page = PageEntry(page.GetValueOrDefault(drawing.Id), output[i].Cue);
            }
        }
        return output;
    }

    private static CueLogEntry.PageType? PageEntry(CuePageOutcome? outcome, string cue)
    {
        switch (outcome)
        {
            case null:
                return null;
            case CuePageOutcome.Whole whole:
                {
                    var (code, hint) = Split(whole.Reason);
                    return new CueLogEntry.PageType(ok: false, code: code, hint: hint);
                }
            case CuePageOutcome.Performed performed:
                {
                    if (performed.Results.FirstOrDefault(r => r.Cue == cue) is not { } result) return null;
                    var walks = new[] { "run", "step" }.Contains(VerbOf(cue) ?? "");
                    return new CueLogEntry.PageType(ok: result.Ok, did: result.Did, code: result.Code, hint: result.Hint, run: walks ? performed.Run : null);
                }
            default:
                throw new InvalidOperationException();
        }
    }

    private static (string, string?) Split(string reason)
    {
        var colon = reason.IndexOf(": ", StringComparison.Ordinal);
        return colon < 0 ? (reason, null) : (reason[..colon], reason[(colon + 2)..]);
    }

    internal static string? VerbOf(string cue) => cue.Split(' ', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault();

    /// The sentence of `raw` a tag belongs to: the one it sits in, or the one it opens. A tag after the reply's last sentence
    /// belongs to that sentence. Every `[…]` tag is taken out of the result.
    public static string? SentenceAround(string tag, string @in)
    {
        var raw = @in;
        var at = raw.IndexOf(tag, StringComparison.Ordinal);
        if (at < 0 || tag.Length == 0) return null;
        var before = raw[..at];
        var after = raw[(at + tag.Length)..];
        var start = LastBoundary(before) is { } b ? b + 1 : 0;
        var end = FirstBoundary(raw, at + tag.Length) is { } f ? f + 1 : raw.Length;
        var sentence = Clean(raw[start..end]);
        if (sentence.Length > 0) return sentence;
        // Nothing after the tag: the sentence before it.
        var earlier = Clean(before);
        if (earlier.Length == 0) return null;
        var head = earlier[..^1];
        var from = LastBoundary(head) is { } h ? h + 1 : 0;
        return Clean(earlier[from..]);
    }

    private static bool IsBoundary(string text, int at, char? next)
    {
        var c = text[at];
        // "\r\n" is one Character in Swift, and no "\n" of its own.
        if (c == '\n') return !(at > 0 && text[at - 1] == '\r');
        if (c != '.' && c != '?' && c != '!') return false;
        return next is null || char.IsWhiteSpace(next.Value) || next == '[';
    }

    private static int? LastBoundary(string text)
    {
        var i = text.Length;
        while (i > 0)
        {
            var j = i - 1;
            char? next = i < text.Length ? text[i] : null;
            if (IsBoundary(text, j, next)) return j;
            i = j;
        }
        return null;
    }

    /// The first boundary of `text` from `from` on, as an index in `text`.
    private static int? FirstBoundary(string text, int from)
    {
        var i = from;
        while (i < text.Length)
        {
            var n = i + 1;
            if (IsBoundary(text, i, n < text.Length ? text[n] : null)) return i;
            i = n;
        }
        return null;
    }

    private static readonly Regex Bracketed = Rx.Make("\\[[^\\]]*\\]");
    private static readonly Regex Spaces = Rx.Make("\\s+");

    private static string Clean(string text)
    {
        var collapsed = Spaces.Replace(Bracketed.Replace(text, ""), " ");
        // `trimmingCharacters(in: .whitespaces)`: spaces and tabs, not line ends.
        return collapsed.Trim(collapsed.Where(c => c == '\t' || char.GetUnicodeCategory(c) == UnicodeCategory.SpaceSeparator).Distinct().ToArray());
    }
}
