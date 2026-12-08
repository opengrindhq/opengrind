using System.Globalization;
using System.Text.Json.Serialization;

namespace OpenGrind.Core;

/// The session as the report model reads it, with an id on everything it may cite, and the same ids resolved back to the words. The
/// report cites ids and the app copies the words, so every quote is exactly what was
/// said or written: nothing is matched with tolerance, and a citation that names nothing shown is dropped.
///
/// - The candidate's lines: each turn is split into sentences (the system's sentence boundaries, which know no particular
///   language), and a sentence longer than `MaxPiece` characters into pieces at word boundaries. Pieces are numbered T1, T2 …
///   through the whole transcript. The interviewer's lines and events carry no id: they are context, never the candidate's
///   evidence.
/// - Code: each snapshot shown is C1, C2 …, and its lines keep the numbers the listing prints. A citation is `C2:14`, `C2:14-18`,
///   or in a project `C2:<file>:14-18`.
///
/// One structure prints the session and resolves the citations, so the two can't drift apart.
public sealed record SessionIndex
{
    /// One numbered piece of a candidate's turn: its entry, where it sits in the entry's text (UTF-16 offsets, on text elements),
    /// and its run.
    internal sealed record Piece(int Entry, int Start, int End, int Run);

    /// A line of the transcript as shown. (Swift's `Shown`; C# can't name a type and a member alike.)
    internal abstract record ShownType
    {
        private ShownType() { }

        /// Consecutive candidate turns with nothing else shown between them share a run.
        public sealed record Candidate(int Entry, List<int> Pieces) : ShownType;
        public sealed record Other(string Text) : ShownType;
    }

    internal sealed record Snapshot(double At, string Heading, List<ListingLine> Lines);

    internal List<TranscriptEntry> Transcript { get; }
    internal List<ShownType> Shown { get; }
    /// Piece n is id T(n+1).
    internal List<Piece> Pieces { get; }
    /// Snapshot k is id C(k+1).
    internal List<Snapshot> Snapshots { get; }

    /// A sentence longer than this is cut at word boundaries, so one id never stands for a whole unpunctuated minute of speech.
    internal const int MaxPiece = 240;
    /// The most transcript ids and code lines one citation may cover.
    internal const int MaxTranscriptIDs = 4;
    internal const int MaxCodeLines = 8;

    public SessionIndex(ReportInput input)
    {
        Transcript = input.Transcript;
        var clock = DossierRenderer.Clock;
        var shown = new List<ShownType>();
        var pieces = new List<Piece>();
        var run = 0;
        var lastWasCandidate = false;
        for (var index = 0; index < input.Transcript.Count; index++)
        {
            var e = input.Transcript[index];
            if (e.Speaker == Speaker.Interviewer && e.Text.Length == 0) continue;
            switch (e.Speaker)
            {
                case Speaker.Candidate:
                    if (!lastWasCandidate) run += 1;
                    var ids = Split(e.Text).Select(range =>
                    {
                        pieces.Add(new Piece(index, range.Start, range.End, run));
                        return pieces.Count - 1;
                    }).ToList();
                    shown.Add(new ShownType.Candidate(index, ids));
                    lastWasCandidate = true;
                    break;
                case Speaker.Interviewer:
                    shown.Add(new ShownType.Other($"[{clock(e.Start)}] Interviewer{(e.Interrupted ? " (cut off)" : "")}: {e.Text}"));
                    lastWasCandidate = false;
                    break;
                case Speaker.Event:
                    shown.Add(new ShownType.Other($"[{clock(e.Start)}] {e.Text}"));
                    lastWasCandidate = false;
                    break;
            }
        }
        Shown = shown;
        Pieces = pieces;

        var d = input.Config.Dossier;
        if (d.IsDesign)
        {
            Snapshots = [];
            return;
        }
        var switched = (input.LanguageSwitches ?? []).Count > 0;
        var picked = ReportGenerator.SelectSnapshots(input.CodeTimeline, limit: 5, keepLastOfEachLanguage: switched);
        Snapshots = picked.Select((s, i) =>
        {
            var label = i == picked.Count - 1 ? "final code" : "code";
            var language = switched ? $", {s.LanguageStartingWith(input.Config.Language).DisplayName}" : "";
            return new Snapshot(
                s.At, $"### C{i + 1}: {label} at {clock(s.At)}{language}",
                TalkerTurnState.NumberedLines(s.Code, maxLines: 200, maxChars: 12_000));
        }).ToList();
    }

    // MARK: - Splitting a turn

    /// A turn's sentences, each trimmed, a long one cut at word boundaries.
    internal static List<(int Start, int End)> Split(string text)
    {
        var sentences = new List<(int Start, int End)>();
        foreach (var range in SwiftSubstrings.Sentences(text, 0, text.Length))
        {
            if (Trim(range, text) is { } trimmed) sentences.Add(trimmed);
        }
        if (sentences.Count == 0 && Trim((0, text.Length), text) is { } whole) sentences = [whole];
        return sentences.SelectMany(s => Cut(s, text)).ToList();
    }

    internal static (int Start, int End)? Trim((int Start, int End) range, string text)
    {
        var lower = range.Start;
        var upper = range.End;
        while (lower < upper && IsWhitespaceAt(text, lower, forward: true, out var width)) lower += width;
        while (upper > lower && IsWhitespaceAt(text, upper, forward: false, out var width)) upper -= width;
        return lower < upper ? (lower, upper) : null;
    }

    /// Swift's `Character.isWhitespace` of the text element that starts at `at` (forward) or ends at `at` (backward), and how many
    /// UTF-16 units it takes.
    private static bool IsWhitespaceAt(string text, int at, bool forward, out int width)
    {
        if (forward)
        {
            var element = StringInfo.GetNextTextElement(text, at);
            width = element.Length;
            return Characters.IsWhitespace(element);
        }
        // The element that ends at `at`: the last one of the text before it.
        var before = text[..at];
        var starts = StringInfo.ParseCombiningCharacters(before);
        var start = starts[^1];
        width = at - start;
        return Characters.IsWhitespace(before[start..]);
    }

    /// A range longer than `MaxPiece` characters, as pieces that end on word boundaries. A word longer than the limit stays whole.
    internal static List<(int Start, int End)> Cut((int Start, int End) range, string text)
    {
        if (Characters.Count(text[range.Start..range.End]) <= MaxPiece) return [range];
        var words = SwiftSubstrings.Words(text, range.Start, range.End);
        if (words.Count == 0) return [range];
        var pieces = new List<(int Start, int End)>();
        var start = range.Start;
        var end = start;
        foreach (var word in words)
        {
            if (end > start && Characters.Count(text[start..word.End]) > MaxPiece)
            {
                if (Trim((start, end), text) is { } piece) pieces.Add(piece);
                start = word.Start;
            }
            end = word.End;
        }
        if (Trim((start, range.End), text) is { } last) pieces.Add(last);
        return pieces;
    }

    // MARK: - Printing

    /// How to cite, printed before the transcript: the forms `Resolve` accepts and their limits, with one example of each built from
    /// this session's own ids, so the grammar and the caps are stated where they are enforced and no prompt has to repeat them. Only
    /// the kinds this session has: no code lines for a session with no code, and the file form when the code is a project.
    public List<string> CitingLines()
    {
        var lines = new List<string>();
        if (Pieces.Count > 0)
        {
            lines.Add($"- The candidate's lines: T<n> for one, T<n>-T<m> for a stretch of at most {MaxTranscriptIDs} ids "
                + "with no interviewer line or event between them; for example T1.");
        }
        if (Snapshots.Count > 0 && Snapshots[^1].Lines.FirstOrDefault(l => l.Number is not null) is { } example)
        {
            var k = Snapshots.Count;
            if (example.Path is { } path && example.Number is { } n)
            {
                lines.Add($"- Code: C<k>:<file>:<line>, or C<k>:<file>:<first>-<last> for at most {MaxCodeLines} lines "
                    + $"the listing shows, with the file named as its header names it; for example C{k}:{path}:{n}.");
            }
            else if (example.Number is { } number)
            {
                lines.Add($"- Code: C<k>:<line>, or C<k>:<first>-<last> for at most {MaxCodeLines} lines the listing shows; "
                    + $"for example C{k}:{number}.");
            }
        }
        if (lines.Count == 0) return [];
        return ["\n## How to cite", "Each citation is one id in one of these forms. Any other form, or a longer range, names nothing and is removed.", .. lines];
    }

    /// The transcript section's lines.
    public List<string> TranscriptLines()
    {
        var clock = DossierRenderer.Clock;
        return Shown.SelectMany(line =>
        {
            switch (line)
            {
                case ShownType.Other other:
                    return [other.Text];
                case ShownType.Candidate candidate:
                    return new[] { $"[{clock(Transcript[candidate.Entry].Start)}] Candidate:" }
                        .Concat(candidate.Pieces.Select(id => $"T{id + 1} {TextOf(id)}")).ToList();
                default:
                    throw new InvalidOperationException();
            }
        }).ToList();
    }

    /// The code timeline's lines: each snapshot's heading, then its listing.
    public List<string> CodeLines() =>
        Snapshots.SelectMany(s => new[] { s.Heading }.Concat(s.Lines.Select(l => l.Rendered))).ToList();

    internal bool HasCode => Snapshots.Count > 0;

    internal string TextOf(int piece)
    {
        var p = Pieces[piece];
        return Transcript[p.Entry].Text[p.Start..p.End];
    }

    // MARK: - Resolving

    /// The words a citation names and the minute they were said or written; null when it names nothing shown: an unknown id, a
    /// range too long or across speakers' turns, a line left out of the listing, or nothing at all.
    public (string Quote, double Minute)? Resolve(string citation)
    {
        var c = citation.Trimmed;
        if (c.Length == 0) return null;
        switch (c[0])
        {
            case 'T' or 't': return ResolveTranscript(c[1..]);
            case 'C' or 'c': return ResolveCode(c[1..]);
            default: return null;
        }
    }

    /// "14", "14-16" or "14-T16".
    private (string Quote, double Minute)? ResolveTranscript(string rest)
    {
        var ends = rest.Split('-').Select(SwiftSubstrings.TrimmingWhitespaces).ToList();
        if (ends.Count is < 1 or > 2 || ParseInt(ends[0]) is not { } a) return null;
        int b;
        if (ends.Count == 2)
        {
            var second = ends[1].Length > 0 && ends[1][0] is 'T' or 't' ? ends[1][1..] : ends[1];
            if (ParseInt(second) is not { } n) return null;
            b = n;
        }
        else
        {
            b = a;
        }
        if (!(a >= 1 && b >= a && b <= Pieces.Count && b - a + 1 <= MaxTranscriptIDs)) return null;
        var chosen = Pieces.GetRange(a - 1, b - a + 1);
        if (chosen.Select(p => p.Run).Distinct().Count() != 1) return null;
        // Within one turn the words from the first piece to the last, exactly; turns joined by a line break.
        var parts = new List<string>();
        var i = 0;
        while (i < chosen.Count)
        {
            var entry = chosen[i].Entry;
            var j = i;
            while (j + 1 < chosen.Count && chosen[j + 1].Entry == entry) j += 1;
            var text = Transcript[entry].Text;
            parts.Add(text[chosen[i].Start..chosen[j].End]);
            i = j + 1;
        }
        return (string.Join("\n", parts), Transcript[chosen[0].Entry].Start / 60);
    }

    /// "2:14", "2:14-18" or "2:<file>:14-18" (the file is everything between the first colon and the last).
    private (string Quote, double Minute)? ResolveCode(string rest)
    {
        var firstColon = rest.IndexOf(':');
        var lastColon = rest.LastIndexOf(':');
        if (firstColon < 0 || ParseInt(SwiftSubstrings.TrimmingWhitespaces(rest[..firstColon])) is not { } k || !(k - 1 >= 0 && k - 1 < Snapshots.Count)) return null;
        var path = firstColon == lastColon ? null : rest[(firstColon + 1)..lastColon];
        var span = rest[(lastColon + 1)..].Split('-').Select(SwiftSubstrings.TrimmingWhitespaces).ToList();
        if (span.Count is < 1 or > 2 || ParseInt(span[0]) is not { } a) return null;
        var bFound = span.Count == 2 ? ParseInt(span[1]) : a;
        if (bFound is not { } b || !(a >= 1 && b >= a && b - a + 1 <= MaxCodeLines)) return null;
        var snapshot = Snapshots[k - 1];
        var byNumber = new Dictionary<int, ListingLine>();
        foreach (var line in snapshot.Lines)
        {
            if (line.Number is { } number && line.Path == path) byNumber.TryAdd(number, line);
        }
        var texts = new List<string>();
        for (var n = a; n <= b; n++)
        {
            // Left out of the listing, or not there.
            if (!byNumber.TryGetValue(n, out var line)) return null;
            texts.Add(line.Text);
        }
        return (string.Join("\n", texts), snapshot.At / 60);
    }

    /// Swift's `Int(text)`: an optional sign and digits.
    private static int? ParseInt(string text) =>
        int.TryParse(text, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var value) ? value : null;
}

public sealed partial record Report
{
    public sealed partial record DimensionAssessment
    {
        /// The evidence with words to show. A quote is filled whenever it is kept, so this leaves out nothing in practice; it
        /// guards the screens against an empty one.
        public List<EvidenceQuote> ShownEvidence => Evidence.Where(e => e.Quote.Trimmed.Length > 0).ToList();
    }

    public sealed partial record EvidenceQuote
    {
        /// It cites lines of code, which are shown as code.
        public bool IsCode => Cite is { } cite && cite.Trimmed.ToUpperInvariant().StartsWith('C');
    }

    /// What resolving the citations found. Null on a report from before quotes were checked. (Swift's `QuoteCheck`; C# can't name
    /// a type and a property alike.)
    public sealed record QuoteCheckType
    {
        [JsonRequired] public int Checked { get; set; }
        [JsonRequired] public int Dropped { get; set; }
        /// Dimensions left with no quote, whether they had none or lost theirs.
        [JsonRequired] public List<RubricDimension> DimensionsWithoutQuote { get; set; } = [];

        public QuoteCheckType(int @checked, int dropped, List<RubricDimension> dimensionsWithoutQuote)
        {
            Checked = @checked; Dropped = dropped; DimensionsWithoutQuote = dimensionsWithoutQuote;
        }

        [JsonConstructor] internal QuoteCheckType() { }
    }

    /// What the report screen and the exports say under a score that no quote backs.
    public const string NoQuoteLine = "No quote from the session backs this score.";

    /// The dimension had its quotes checked and none is left.
    public bool LacksQuote(DimensionAssessment dimension) => QuoteCheck is not null && dimension.Evidence.Count == 0;

    /// The report with each piece of evidence's words copied from what it cites, and the minute from when they were said or written.
    /// Evidence whose citation names nothing shown, or that cites nothing, is removed and counted.
    public Report Citing(ReportInput input)
    {
        var index = new SessionIndex(input);
        var report = this with { };
        int @checked = 0, dropped = 0;
        report.Dimensions = Dimensions.Select(d =>
        {
            var evidence = new List<EvidenceQuote>();
            foreach (var e in d.Evidence)
            {
                @checked += 1;
                if (e.Cite is not { } cite || index.Resolve(cite) is not { } found)
                {
                    dropped += 1;
                    continue;
                }
                evidence.Add(e with { Quote = found.Quote, Minute = found.Minute });
            }
            return d with { Evidence = evidence };
        }).ToList();
        report.QuoteCheck = new QuoteCheckType(
            @checked, dropped, report.Dimensions.Where(d => d.Evidence.Count == 0).Select(d => d.Dimension).ToList());
        return report;
    }
}
