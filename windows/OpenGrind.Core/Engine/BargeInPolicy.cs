namespace OpenGrind.Core;

/// Decides whether candidate speech during an interviewer line should stop the line
///.
///
/// Headphones: no echo risk, so a short burst with one real word is enough. Speakers (and
/// unknown routes): wait longer and require at least two recognised words that are neither
/// backchannels nor words of the interviewer's own line, because residual echo after
/// cancellation tends to come back as fragments of that line, misheard ("all the ways out" for
/// "all the days up to"): a word that sounds like one of the line's counts as the line's
/// (`EchoFilter.isInLine`).
public sealed record BargeInPolicy
{
    public double HeadphonesMinSpeech { get; set; }
    public double SpeakersMinSpeech { get; set; }
    public int HeadphonesMinWords { get; set; }
    public int SpeakersMinWords { get; set; }
    /// Words that, on their own, are listening noises rather than a turn.
    public HashSet<string> BackchannelWords { get; set; }

    public BargeInPolicy(
        double headphonesMinSpeech = 0.25, double speakersMinSpeech = 0.4,
        int headphonesMinWords = 1, int speakersMinWords = 2,
        HashSet<string>? backchannelWords = null)
    {
        HeadphonesMinSpeech = headphonesMinSpeech; SpeakersMinSpeech = speakersMinSpeech;
        HeadphonesMinWords = headphonesMinWords; SpeakersMinWords = speakersMinWords;
        BackchannelWords = backchannelWords ?? [.. DefaultBackchannelWords];
    }

    /// "mm-hm", "yeah", "okay", "right", "sure", "got it" and their recognition variants.
    /// Multi-word ones ("got it", "makes sense", "i see") are covered word by word: a turn
    /// made only of these words is a backchannel, one more word makes it real speech.
    public static readonly HashSet<string> DefaultBackchannelWords =
    [
        "mm", "mhm", "mmhm", "mmm", "hm", "hmm", "uh", "huh", "uhhuh", "ah", "oh", "yeah", "yea", "yes", "yep", "yup",
        "ok", "okay", "right", "sure", "got", "it", "alright", "cool", "i", "see", "makes", "sense", "gotcha", "true",
    ];

    public enum Decision
    {
        /// Not enough evidence yet; keep playing and keep watching.
        KeepListening,
        /// Only listening noises; keep playing.
        Backchannel,
        /// Only words from the interviewer's own line; probably echo. Keep playing.
        Echo,
        /// Real speech: stop the interviewer.
        TakeOver,
    }

    public Decision Decide(OutputRoute route, double speechDuration, string partial, string interviewerLine)
    {
        var words = partial.ToLowerInvariant().SpokenWords;
        if (words.Count == 0) return Decision.KeepListening;
        var content = words.Where(w => !BackchannelWords.Contains(w)).ToList();
        if (content.Count == 0) return Decision.Backchannel;

        if (route == OutputRoute.Headphones)
        {
            return speechDuration >= HeadphonesMinSpeech && content.Count >= HeadphonesMinWords ? Decision.TakeOver : Decision.KeepListening;
        }
        var lineWords = interviewerLine.ToLowerInvariant().SpokenWords.ToHashSet();
        var novel = content.Where(w => !EchoFilter.IsInLine(w, lineWords)).ToList();
        if (novel.Count >= SpeakersMinWords && speechDuration >= SpeakersMinSpeech) return Decision.TakeOver;
        return novel.Count == 0 ? Decision.Echo : Decision.KeepListening;
    }

    /// True if the text is nothing but backchannel words.
    public bool IsBackchannel(string text)
    {
        var words = text.ToLowerInvariant().SpokenWords;
        return words.Count > 0 && words.All(BackchannelWords.Contains);
    }

    /// Swift's synthesized `==`: the word set by content.
    public bool Equals(BargeInPolicy? other) =>
        other is not null && HeadphonesMinSpeech == other.HeadphonesMinSpeech && SpeakersMinSpeech == other.SpeakersMinSpeech
        && HeadphonesMinWords == other.HeadphonesMinWords && SpeakersMinWords == other.SpeakersMinWords
        && BackchannelWords.SetEquals(other.BackchannelWords);

    public override int GetHashCode() => HashCode.Combine(HeadphonesMinSpeech, SpeakersMinSpeech, HeadphonesMinWords, SpeakersMinWords);
}
