using System.Globalization;
using System.Text.Json.Serialization;

namespace OpenGrind.Core;

/// Drops a spoken turn that is probably noise the recogniser turned into words: a chair, a
/// breath, a keyboard thump that got past the voice detector and came back as "Orfend." or
/// "That is".
///
/// All three must hold: a turn of one or two words, little speech by Silero's count, and weak
/// evidence that it was a voice. A plain "Yes." passes on the third: Silero is near-certain
/// about a voice however quiet it is, and the recogniser is sure of the word. The numbers and
/// the measurements behind them are in docs/mac/modules/audio.md § Noise that became words.
///
/// Context softens it. Right after the interviewer asked something,
/// one word is what an answer looks like: in a recorded session a real "Seven." to "which
/// number sits in third place?" scored Silero 0.37 and was dropped. And "weak" is judged against
/// the session's own voice once there is enough of it.
public sealed record NoiseFilter
{
    public bool IsEnabled { get; set; } = true;
    /// Only a turn of at most this many words can be noise.
    public int MaxWords { get; set; } = 2;
    /// …with less Silero-confirmed speech than this.
    public double MinVoicedSeconds { get; set; } = 0.3;
    /// …and either Silero's mean over the turn below this (or below the session's own line,
    /// `calibratedStrongVoice`)…
    public float StrongVoice { get; set; } = 0.8f;
    /// …or the recogniser's mean token confidence below this, unless Silero was all but
    /// certain (`certainVoice`): a soft real word can be an unsure one ("Club." for "Hello?").
    public float MinConfidence { get; set; } = 0.6f;
    public float CertainVoice { get; set; } = 0.9f;

    /// A turn that begins at most this long after an interviewer's line ending in "?" (nothing
    /// said since, and not over a line) may be an answer to it (`FragmentContext.answersQuestion`).
    public double AnswerWindow { get; set; } = 8;
    /// Such a turn counts if both recognisers heard words (the streaming partial wasn't empty)
    /// and the re-decode is at least this sure.
    public float AnswerConfidence { get; set; } = 0.6f;
    /// Short of that, the talker hears it as unclear (`FragmentVerdict.unclear`) if the streaming
    /// recogniser heard words, or if the re-decode is at least this sure: above every
    /// non-speech noise on the bench (0.42–0.73), none of which had a partial. Else it's dropped.
    public float UnclearConfidence { get; set; } = 0.75f;
    /// The session's own voice: once this many turns of more than `maxWords` words have
    /// counted, a short turn's Silero mean is judged against `calibrationFraction` of their
    /// median…
    public int CalibrationTurns { get; set; } = 3;
    public float CalibrationFraction { get; set; } = 0.85f;
    /// …but never below this, and never above `strongVoice`.
    public float CalibrationFloor { get; set; } = 0.45f;

    public NoiseFilter() { }

    /// Why `text` with `evidence` looks like noise, for the log; null if it counts as a turn.
    /// Without evidence (typed input, supplied ears) nothing is noise. Judged without context.
    public string? NoiseReason(string text, SpeechEvidence? evidence) =>
        Verdict(text, evidence) is FragmentVerdict.Noise noise ? noise.Reason : null;

    /// Whether `text` with `evidence` counts as a turn, given what the engine knows around it.
    public FragmentVerdict Verdict(string text, SpeechEvidence? evidence, FragmentContext? context = null)
    {
        context ??= new FragmentContext();
        if (!IsEnabled || evidence is not { } e) return new FragmentVerdict.Turn();
        var words = text.SpokenWords.Count;
        if (!(words <= MaxWords && e.VoicedSeconds < MinVoicedSeconds)) return new FragmentVerdict.Turn();
        var weakVoice = e.MeanVoice < CalibratedStrongVoice(context.SessionVoices);
        var unsure = e.MeanVoice < CertainVoice && (e.RecognizerConfidence is { } rc && rc < MinConfidence);
        if (!(weakVoice || unsure)) return new FragmentVerdict.Turn();
        var parts = new List<string> { $"{words} word{(words == 1 ? "" : "s")}", F2(e.VoicedSeconds) + " s voiced" };
        if (weakVoice) parts.Add("voice " + F2(e.MeanVoice));
        if (unsure && e.RecognizerConfidence is { } c) parts.Add("recogniser " + F2(c));
        var reason = string.Join(", ", parts);
        // Every phantom turn of 30 Oct had no partial: noise rarely gets both recognisers to agree.
        if (!context.AnswersQuestion) return new FragmentVerdict.Noise(reason);
        var confidence = e.RecognizerConfidence ?? 0;
        if (e.StreamingHeard && confidence >= AnswerConfidence) return new FragmentVerdict.Turn();
        if (e.StreamingHeard || confidence >= UnclearConfidence) return new FragmentVerdict.Unclear(reason);
        return new FragmentVerdict.Noise(reason);
    }

    /// The Silero mean below which a short turn's voice is weak: `strongVoice`, or lower on a
    /// microphone where the session's real speech scores lower; never stricter than `strongVoice`.
    public float CalibratedStrongVoice(List<float> sessionVoices)
    {
        if (!(CalibrationTurns > 0 && sessionVoices.Count >= CalibrationTurns)) return StrongVoice;
        var sorted = sessionVoices.Order().ToList();
        var mid = sorted.Count / 2;
        var median = sorted.Count % 2 == 0 ? (sorted[mid - 1] + sorted[mid]) / 2 : sorted[mid];
        return Math.Min(StrongVoice, Math.Max(CalibrationFloor, median * CalibrationFraction));
    }

    /// `String(format: "%.2f", x)`. .NET's "F2" rounds a value that is exactly half way (0.125, 0.375) away from zero; the C library
    /// Swift calls rounds it to the even digit (`0.12`, `0.38`), as `SwiftFormat.Fixed1` does for one digit.
    internal static string F2(double x)
    {
        var text = x.ToString("F2", CultureInfo.InvariantCulture);
        if (double.IsNaN(x) || double.IsInfinity(x)) return text;
        // The exact value, digit by digit (.NET writes a double exactly at any length).
        var exact = x.ToString("F40", CultureInfo.InvariantCulture);
        var point = exact.IndexOf('.');
        if (exact[point + 3] != '5' || exact.AsSpan(point + 4).ContainsAnyExcept('0')) return text;
        var kept = exact[..(point + 3)];
        return (exact[point + 2] - '0') % 2 == 0 ? kept : text;
    }
}

/// What the engine knows around a short turn that its evidence can't say.
public sealed record FragmentContext
{
    /// The interviewer's last line asked something and the turn began within
    /// `NoiseFilter.answerWindow` of it ending, with nothing said since.
    public bool AnswersQuestion { get; set; } = false;
    /// Silero's mean over each turn of more than `NoiseFilter.maxWords` words that counted
    /// this session.
    public List<float> SessionVoices { get; set; } = [];

    public FragmentContext(bool answersQuestion = false, List<float>? sessionVoices = null)
    {
        AnswersQuestion = answersQuestion; SessionVoices = sessionVoices ?? [];
    }
}

/// `NoiseFilter.verdict`: a turn, noise to drop, or a borderline word right after a question,
/// which the talker hears as `[possibly said: "…" (unclear)]` rather than not at all.
public abstract record FragmentVerdict
{
    private FragmentVerdict() { }

    public sealed record Turn() : FragmentVerdict;
    public sealed record Unclear(string Reason) : FragmentVerdict;
    public sealed record Noise(string Reason) : FragmentVerdict;
}

/// A spoken turn the engine dropped as noise, for the debug drawer.
public sealed record DroppedFragment
{
    [JsonRequired, JsonConverter(typeof(SwiftUUID))] public Guid Id { get; set; }
    /// Interview time the speech started.
    [JsonRequired] public double At { get; set; }
    [JsonRequired] public string Text { get; set; }
    [JsonRequired] public string Reason { get; set; }
    [JsonRequired] public SpeechEvidence Evidence { get; set; }

    public DroppedFragment(double at, string text, string reason, SpeechEvidence evidence, Guid? id = null)
    {
        Id = id ?? Guid.NewGuid(); At = at; Text = text; Reason = reason; Evidence = evidence;
    }
}
