namespace OpenGrind.Core;

/// Decides when the candidate has finished a turn.
///
/// End of turn is a combination of the turn score at the pause (Smart Turn: intonation,
/// filled pauses), how long the silence has lasted, what the text ends with, and the phase.
/// A pure value type: the engine feeds it observations and asks questions, so every
/// threshold is unit-tested without audio.
public sealed record TurnPolicy
{
    /// Score at or above which the turn is very likely over.
    public double HighScore { get; set; }
    public double HighScoreSilence { get; set; }
    /// Score at or above which the turn is probably over.
    public double MidScore { get; set; }
    public double MidScoreSilence { get; set; }
    /// Silence needed when the score is low (or unknown) in discussion phases.
    public double LowScoreSilence { get; set; }
    /// Silence needed when the score is low in phases where speech is mostly thinking aloud.
    public double LowScoreSilenceThinkingAloud { get; set; }
    /// Phases where the candidate mostly thinks aloud: coding, and tracing during testing.
    public HashSet<Phase> ThinkingAloudPhases { get; set; }
    /// Extra silence when the text ends with a continuation word or a dangling clause.
    public double ContinuationPenalty { get; set; }
    /// Silence needed when the text stops mid-thought ("then we", "so", "because", "I'd keep…"):
    /// someone who stops there is working out the rest, and a reply at once takes the thought
    /// away from them.
    public double MidThoughtSilence { get; set; }
    /// Score at the pause from which the talker request starts before end of turn.
    public double SpeculativeScore { get; set; }
    /// Words that, at the end of a turn, mean the candidate isn't done.
    public HashSet<string> ContinuationWords { get; set; }
    /// Multi-word endings with the same meaning.
    public List<string> ContinuationPhrases { get; set; }
    /// The continuation words after which a sentence can't be over: these wait
    /// `midThoughtSilence`. The others ("is", "of", "that", "would") also end finished
    /// sentences ("I know what it is."), so they only add `continuationPenalty`.
    public HashSet<string> MidThoughtWords { get; set; }
    /// Phrases asking for time to think; the engine pauses its silence timers.
    public List<string> ThinkingTimePhrases { get; set; }
    /// A full stop isn't a hand-off: at a high score, text ending a statement ("." or "!")
    /// still waits `midScoreSilence`, and only a question (or unpunctuated text) ends after
    /// `highScoreSilence`. Smart Turn scores sentence ends high whether or not more is coming
    /// (median 0.97 on synthesised speech), and replaying a simulated session's 69 pauses, this
    /// cut premature ends of turn from 29 to 5 (`TurnPolicyReplayTests`, on tools/turn-replay/).
    /// The talker request still starts at the pause, so the reply is rarely ready sooner than
    /// this anyway (docs/mac/modules/core.md § Turn-taking).
    public bool StatementsWaitForMidScoreSilence { get; set; }

    public TurnPolicy(
        double highScore = 0.85, double highScoreSilence = 0.2,
        double midScore = 0.5, double midScoreSilence = 0.7,
        double lowScoreSilence = 1.6, double lowScoreSilenceThinkingAloud = 2.5,
        HashSet<Phase>? thinkingAloudPhases = null,
        double continuationPenalty = 0.8, double midThoughtSilence = 12,
        double speculativeScore = 0.6,
        HashSet<string>? continuationWords = null,
        List<string>? continuationPhrases = null,
        HashSet<string>? midThoughtWords = null,
        List<string>? thinkingTimePhrases = null,
        bool statementsWaitForMidScoreSilence = true)
    {
        HighScore = highScore; HighScoreSilence = highScoreSilence;
        MidScore = midScore; MidScoreSilence = midScoreSilence;
        LowScoreSilence = lowScoreSilence; LowScoreSilenceThinkingAloud = lowScoreSilenceThinkingAloud;
        ThinkingAloudPhases = thinkingAloudPhases ?? [Phase.Coding, Phase.Testing]; ContinuationPenalty = continuationPenalty;
        MidThoughtSilence = midThoughtSilence; MidThoughtWords = midThoughtWords ?? [.. DefaultMidThoughtWords];
        SpeculativeScore = speculativeScore; ContinuationWords = continuationWords ?? [.. DefaultContinuationWords];
        ContinuationPhrases = continuationPhrases ?? [.. DefaultContinuationPhrases];
        ThinkingTimePhrases = thinkingTimePhrases ?? [.. DefaultThinkingTimePhrases];
        StatementsWaitForMidScoreSilence = statementsWaitForMidScoreSilence;
    }

    /// Conjunctions and fillers from the spec, plus articles, prepositions and copulas that
    /// leave a clause dangling ("so we take the").
    public static readonly HashSet<string> DefaultContinuationWords =
    [
        "and", "so", "but", "um", "uh", "erm", "er", "hmm", "like", "because", "cause", "or", "then", "if",
        "the", "a", "an", "to", "of", "with", "for", "in", "on", "at", "from", "into", "by", "is", "are", "was",
        "that", "which", "where", "when", "while", "since", "until", "also", "plus", "minus", "times",
        "basically", "actually", "maybe", "would", "will", "can", "could", "should", "my", "our", "this", "these",
        "we", "i", "i'd", "i'll", "i'm", "we'd", "we'll", "we're", "let's",
    ];
    /// Conjunctions that open a clause, fillers, articles and a subject with no verb yet
    /// ("Then we", a practice interview). Recognition writes "I'd" with either apostrophe.
    public static readonly HashSet<string> DefaultMidThoughtWords =
    [
        "and", "so", "but", "or", "because", "cause", "then", "if", "while", "whereas",
        "um", "uh", "erm", "er", "hmm", "the", "a", "an", "basically",
        "we", "i", "i'd", "i'll", "i'm", "we'd", "we'll", "we're", "let's",
    ];
    public static readonly List<string> DefaultContinuationPhrases =
    [
        "let me think", "let me see", "you know", "kind of", "sort of", "i guess", "i mean", "and then", "so then",
    ];
    /// The last words of a turn an ask for time to think must fall in.
    internal const int ThinkingAskTailWords = 12;

    public static readonly List<string> DefaultThinkingTimePhrases =
    [
        "let me think", "give me a minute", "give me a second", "give me a moment", "give me a sec",
        "one second", "one sec", "just a second", "just a sec", "hold on", "bear with me", "let me take a moment",
        "need a minute", "need a moment", "need a second", "take a minute", "take a moment", "take a second",
        "time to think",
    ];

    /// How much silence after the pause ends the turn.
    public double RequiredSilence(double? score, string text, Phase phase)
    {
        double silence;
        if (score is { } high && high >= HighScore)
        {
            silence = StatementsWaitForMidScoreSilence && EndsStatement(text)
                ? Math.Max(HighScoreSilence, MidScoreSilence) : HighScoreSilence;
        }
        else if (score is { } mid && mid >= MidScore)
        {
            silence = MidScoreSilence;
        }
        else
        {
            silence = ThinkingAloudPhases.Contains(phase) ? LowScoreSilenceThinkingAloud : LowScoreSilence;
        }
        if (EndsWithContinuation(text)) silence += ContinuationPenalty;
        // Before the opening there is nothing to work out: a lone "Hmm." held the floor 12 s and the opening came that late.
        if (EndsMidThought(text) && phase != Phase.Intro) silence = Math.Max(silence, MidThoughtSilence);
        return silence;
    }

    public bool IsEndOfTurn(double silence, double? score, string text, Phase phase) =>
        silence >= RequiredSilence(score, text, phase);

    /// Whether to send the talker request at the pause, before end of turn is declared.
    public bool ShouldStartSpeculatively(double? score, string text, Phase phase)
    {
        if (score is not { } s || s < SpeculativeScore) return false;
        return text.Trimmed.Length > 0 && !EndsWithContinuation(text);
    }

    /// True if the text ends mid-thought: a continuation word or phrase, a trailing comma,
    /// dash or ellipsis. A question mark always ends the thought.
    public bool EndsWithContinuation(string text)
    {
        var t = text.Trimmed;
        if (t.Length == 0) return false;
        var last = t[^1];
        if (last == '?') return false;
        if (last == ',' || last == '-' || last == '—' || last == '–' || t.EndsWith("...", StringComparison.Ordinal) || last == '…') return true;
        var words = t.ToLowerInvariant().Replace("’", "'").SpokenWords;
        if (words.Count == 0) return false;
        if (ContinuationWords.Contains(words[^1])) return true;
        var tail = string.Join(" ", words.TakeLast(4));
        return ContinuationPhrases.Any(p => tail.EndsWith(p, StringComparison.Ordinal));
    }

    /// True if the text stops where no sentence ends: a mid-thought word, a trailing comma,
    /// dash or ellipsis. Narrower than `endsWithContinuation`; a question mark still ends it.
    public bool EndsMidThought(string text)
    {
        var t = text.Trimmed;
        if (t.Length == 0 || t[^1] == '?') return false;
        var last = t[^1];
        if (last == ',' || last == '-' || last == '—' || last == '–' || t.EndsWith("...", StringComparison.Ordinal) || last == '…') return true;
        var words = t.ToLowerInvariant().Replace("’", "'").SpokenWords;
        return words.Count > 0 && MidThoughtWords.Contains(words[^1]);
    }

    /// True if the text ends a statement: a full stop or an exclamation mark (not an ellipsis,
    /// which is a continuation).
    public bool EndsStatement(string text)
    {
        var t = text.Trimmed;
        if (t.Length == 0 || (t[^1] != '.' && t[^1] != '!')) return false;
        return !t.EndsWith("...", StringComparison.Ordinal);
    }

    /// True if the candidate asked for time to think ("let me think", "give me a minute") at the end of their turn. A "let me
    /// think" followed by a whole answer asked for nothing, and "Sure, take your time." answered it (13 Dec).
    public bool AsksForThinkingTime(string text)
    {
        var key = string.Join(" ", text.ToLowerInvariant().SpokenWords.TakeLast(ThinkingAskTailWords));
        return ThinkingTimePhrases.Any(p => OutputFilter.ContainsPhrase(key, p));
    }

    /// Swift's synthesized `==`: the word lists and phases by content.
    public bool Equals(TurnPolicy? other) =>
        other is not null && HighScore == other.HighScore && HighScoreSilence == other.HighScoreSilence && MidScore == other.MidScore
        && MidScoreSilence == other.MidScoreSilence && LowScoreSilence == other.LowScoreSilence
        && LowScoreSilenceThinkingAloud == other.LowScoreSilenceThinkingAloud && ThinkingAloudPhases.SetEquals(other.ThinkingAloudPhases)
        && ContinuationPenalty == other.ContinuationPenalty && MidThoughtSilence == other.MidThoughtSilence
        && SpeculativeScore == other.SpeculativeScore && ContinuationWords.SetEquals(other.ContinuationWords)
        && ContinuationPhrases.SequenceEqual(other.ContinuationPhrases) && MidThoughtWords.SetEquals(other.MidThoughtWords)
        && ThinkingTimePhrases.SequenceEqual(other.ThinkingTimePhrases)
        && StatementsWaitForMidScoreSilence == other.StatementsWaitForMidScoreSilence;

    public override int GetHashCode() => HashCode.Combine(HighScore, HighScoreSilence, MidScore, MidScoreSilence, LowScoreSilence, SpeculativeScore);
}
