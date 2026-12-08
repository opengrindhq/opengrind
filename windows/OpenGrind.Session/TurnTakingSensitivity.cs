using System.Text.Json.Serialization;
using OpenGrind.Core;

namespace OpenGrind.Session;

/// How quickly the interviewer takes its turn once the candidate pauses: the Settings slider
/// "patient ↔ snappy".
///
/// `balanced` is exactly the behaviour spec's table, i.e.
/// `TurnPolicy()`'s defaults. The other steps move every end-of-turn silence and the
/// speculative-start threshold together; the table and the reasons for each number are in
/// docs/mac/modules/session.md § Turn-taking sensitivity.
///
/// Only end of turn moves. Barge-in (how easily the candidate can interrupt the interviewer),
/// silence nudges, backchannels and cut-ins keep their defaults: barge-in on speakers guards
/// against the interviewer's own echo, and nudges are interview behaviour, not turn-taking.
[JsonConverter(typeof(RawEnum<TurnTakingSensitivity>))]
public enum TurnTakingSensitivity { Patient, Relaxed, Balanced, Brisk, Snappy }

/// The thresholds a step uses (Swift's nested `TurnTakingSensitivity.Thresholds`: a C# enum can't hold a type).
public sealed record TurnTakingThresholds
{
    /// Silence after a pause scored ≥ `TurnPolicy.highScore` (0.85).
    public double HighScoreSilence { get; set; }
    /// Silence after a pause scored ≥ `TurnPolicy.midScore` (0.5).
    public double MidScoreSilence { get; set; }
    /// Silence after a low or unknown score, in clarify/approach/follow-ups.
    public double LowScoreSilence { get; set; }
    /// Silence after a low score while coding or testing (thinking aloud).
    public double LowScoreSilenceThinkingAloud { get; set; }
    /// Extra silence when the text ends mid-clause ("so we take the").
    public double ContinuationPenalty { get; set; }
    /// Silence after text that stops mid-thought ("then we", "so", "because").
    public double MidThoughtSilence { get; set; }
    /// Turn score at which the talker request starts before end of turn.
    public double SpeculativeScore { get; set; }

    public TurnTakingThresholds(
        double highScoreSilence, double midScoreSilence, double lowScoreSilence, double lowScoreSilenceThinkingAloud,
        double continuationPenalty, double midThoughtSilence, double speculativeScore)
    {
        HighScoreSilence = highScoreSilence; MidScoreSilence = midScoreSilence; LowScoreSilence = lowScoreSilence;
        LowScoreSilenceThinkingAloud = lowScoreSilenceThinkingAloud; ContinuationPenalty = continuationPenalty;
        MidThoughtSilence = midThoughtSilence; SpeculativeScore = speculativeScore;
    }
}

public static class TurnTakingSensitivityExtensions
{
    extension(TurnTakingSensitivity step)
    {
        public string Id => RawEnum.Of(step);

        public string DisplayName => step switch
        {
            TurnTakingSensitivity.Patient => "Patient",
            TurnTakingSensitivity.Relaxed => "Relaxed",
            TurnTakingSensitivity.Balanced => "Balanced",
            TurnTakingSensitivity.Brisk => "Brisk",
            TurnTakingSensitivity.Snappy => "Snappy",
            _ => throw new ArgumentOutOfRangeException(nameof(step)),
        };

        /// What this step feels like, in words. The exact silences are `thresholds`.
        public string PlainDescription => step switch
        {
            TurnTakingSensitivity.Patient => "Waits longest before replying, so you can stop and think.",
            TurnTakingSensitivity.Relaxed => "Gives you room to pause before it replies.",
            TurnTakingSensitivity.Balanced => "Replies soon after you finish, and waits when you seem mid-thought.",
            TurnTakingSensitivity.Brisk => "Replies quickly once you stop.",
            TurnTakingSensitivity.Snappy => "Replies as soon as you stop, so a long pause may get cut in on.",
            _ => throw new ArgumentOutOfRangeException(nameof(step)),
        };

        public TurnTakingThresholds Thresholds => step switch
        {
            TurnTakingSensitivity.Patient => new(0.40, 1.00, 2.20, 3.20, 1.00, 15, 0.70),
            TurnTakingSensitivity.Relaxed => new(0.30, 0.85, 1.90, 2.80, 0.90, 13.5, 0.65),
            TurnTakingSensitivity.Balanced => new(0.20, 0.70, 1.60, 2.50, 0.80, 12, 0.60),
            TurnTakingSensitivity.Brisk => new(0.20, 0.55, 1.35, 2.20, 0.65, 11, 0.55),
            TurnTakingSensitivity.Snappy => new(0.20, 0.45, 1.10, 1.90, 0.50, 10, 0.50),
            _ => throw new ArgumentOutOfRangeException(nameof(step)),
        };

        /// Writes this step's thresholds into `policy` (a new copy, as Swift's `inout` value), leaving its score bands, word lists
        /// and phases alone.
        public void Apply(ref TurnPolicy policy)
        {
            var t = step.Thresholds;
            policy = policy with
            {
                HighScoreSilence = t.HighScoreSilence,
                MidScoreSilence = t.MidScoreSilence,
                LowScoreSilence = t.LowScoreSilence,
                LowScoreSilenceThinkingAloud = t.LowScoreSilenceThinkingAloud,
                ContinuationPenalty = t.ContinuationPenalty,
                MidThoughtSilence = t.MidThoughtSilence,
                SpeculativeScore = t.SpeculativeScore,
            };
        }
    }
}
