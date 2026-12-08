namespace OpenGrind.Core;

/// Drops a spoken turn that is the interviewer's own voice coming back through the speakers
///. Echo cancellation leaves a faint tail of the line,
/// and the recogniser turns it into words: in a recorded Learn session, "What is the
/// lowest price so far there?" came back as "Which time so far they have?", and was answered.
///
/// Echo stops when the line stops. Every echo of that session began over the line and ended
/// within 0.2 s of its end; the candidate's own early answer ran 1.8 s past it. So a turn counts
/// as echo only when it began over the line, ended within `endWindow` of the line's end (before
/// or after: a turn that paused well before it, with the line still going, is not a tail), and
/// either the recogniser was unsure of it (the echoes scored 0.44–0.70; real speech 0.84–1.0)
/// or its words are the line's own. Never on headphones, which carry no echo, and never for
/// speech that began after the line: an answer, however short, is untouched.
public sealed record EchoFilter
{
    public bool IsEnabled { get; set; } = true;
    /// The turn's pause came at most this long before or after the line ended.
    public double EndWindow { get; set; } = 0.6;
    /// …and the recogniser's confidence was below this.
    public float MaxConfidence { get; set; } = 0.8f;

    public EchoFilter() { }

    /// Why the turn is echo, for the log; null if it counts.
    public string? EchoReason(
        OutputRoute route, bool beganDuringLine, double endedAfterLine, string text,
        SpeechEvidence? evidence, string line)
    {
        if (!(IsEnabled && route != OutputRoute.Headphones && beganDuringLine && Math.Abs(endedAfterLine) <= EndWindow
              && evidence is { } e && line.Length > 0)) return null;
        var ended = $"began over the line, ended {NoiseFilter.F2(endedAfterLine)} s after it";
        if (e.RecognizerConfidence is { } c && c < MaxConfidence)
        {
            return "echo: " + ended + $", recogniser {NoiseFilter.F2(c)}";
        }
        var lineWords = line.ToLowerInvariant().SpokenWords.ToHashSet();
        var words = text.ToLowerInvariant().SpokenWords;
        if (words.Count > 0 && words.All(w => IsInLine(w, lineWords)))
        {
            return "echo: " + ended + ", only the line's words";
        }
        return null;
    }

    /// Why speech heard over the line is echo, judged while the line still plays; null if it may
    /// be the candidate. On speakers only, for words the live recogniser never heard (no partial)
    /// that the re-decode made out of the sound and is unsure of (below `maxConfidence`, or no
    /// score). Every stop of that kind in the recorded sessions that was echo scored
    /// 0.41–0.76 or had no score; the one sure real answer among them scored 0.82. Once such a
    /// turn has stopped the line it ends with it, so `echoReason` nearly always dropped it then
    /// anyway: this mostly spares the line the stop.
    public string? OverLineReason(OutputRoute route, SpeechEvidence? evidence)
    {
        if (!(IsEnabled && route != OutputRoute.Headphones && evidence is { } e && !e.StreamingHeard)) return null;
        if (e.RecognizerConfidence is { } c && c >= MaxConfidence) return null;
        var score = e.RecognizerConfidence is { } r ? $"recogniser {NoiseFilter.F2(r)}" : "no recogniser score";
        return "echo: over the line, no live words, " + score;
    }

    /// The word is one of the line's, or sounds like one: the recogniser hears an echoed "days"
    /// as "ways". Words of three letters or more within one edit of a line word count.
    public static bool IsInLine(string word, HashSet<string> lineWords)
    {
        if (lineWords.Contains(word)) return true;
        var count = Characters.Count(word);
        if (count < 3) return false;
        return lineWords.Any(w =>
        {
            var n = Characters.Count(w);
            return n >= 3 && Math.Abs(n - count) <= 1 && WithinOneEdit(word, w);
        });
    }

    internal static bool WithinOneEdit(string a, string b)
    {
        var x = Characters.Of(a);
        var y = Characters.Of(b);
        if (x.Count == y.Count)
        {
            var differing = 0;
            for (var k = 0; k < x.Count; k++) if (x[k] != y[k]) differing++;
            return differing <= 1;
        }
        var (shorter, longer) = x.Count < y.Count ? (x, y) : (y, x);
        var i = 0;
        var j = 0;
        var skipped = false;
        while (i < shorter.Count && j < longer.Count)
        {
            if (shorter[i] == longer[j]) { i += 1; j += 1; continue; }
            if (skipped) return false;
            skipped = true;
            j += 1;
        }
        return true;
    }
}
