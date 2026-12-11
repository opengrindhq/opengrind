namespace OpenGrind.Speech;

/// How fast this computer makes each voice's speech, learned from the sentences it has made. The speech stack keeps one across
/// sessions, so a session's first line starts from what the last one learned. `LocalSpeechOutput` sizes the cushion a sentence
/// starts with from it: a voice made while it plays breaks up if the speaker catches up with it. The Mac's `SynthesisSpeed`.
public sealed class SynthesisSpeed
{
    /// A piece of a sentence's audio as it came from the engine: when, and how many seconds of speech.
    public readonly record struct Arrival(double At, double Seconds);

    public sealed record Estimate
    {
        /// Seconds of speech made per second once a sentence's first audio is out. Null until a sentence has measured it.
        public double? Rate { get; set; }
        /// The longest wait between two pieces of one sentence, in seconds.
        public double? LongestWait { get; set; }
        /// Seconds of speech per character of text, silence included: how long a sentence will be before it is made.
        public double SecondsPerCharacter { get; set; }
    }

    private sealed class Measured
    {
        public double? Rate;
        public double? LongestWait;
        public double SecondsPerCharacter = HeardText.SecondsPerCharacter;
    }

    /// How much each new sentence moves the estimates.
    internal const double Weight = 0.3;

    private readonly Lock gate = new();
    private readonly Dictionary<string, Measured> measured = [];

    public Estimate EstimateFor(string engine)
    {
        lock (gate)
        {
            var known = measured.GetValueOrDefault(engine) ?? new Measured();
            return new Estimate { Rate = known.Rate, LongestWait = known.LongestWait, SecondsPerCharacter = known.SecondsPerCharacter };
        }
    }

    /// A sentence the engine made, whole: its pieces as they arrived, and its text's length.
    public void Record(string engine, IReadOnlyList<Arrival> arrivals, int characters)
    {
        var rate = RateOf(arrivals);
        var wait = LongestWaitOf(arrivals);
        var total = arrivals.Sum(a => a.Seconds);
        lock (gate)
        {
            var known = measured.GetValueOrDefault(engine) ?? new Measured();
            if (rate is { } r) known.Rate = known.Rate is { } old ? old + Weight * (r - old) : r;
            if (wait is { } w) known.LongestWait = known.LongestWait is { } before ? before + Weight * (w - before) : w;
            // A few words say little about the pace.
            if (characters >= 20 && total > 0) known.SecondsPerCharacter += Weight * (total / characters - known.SecondsPerCharacter);
            measured[engine] = known;
        }
    }

    /// Seconds of speech made per second after the first piece. Null with fewer than two pieces.
    public static double? RateOf(IReadOnlyList<Arrival> arrivals)
    {
        if (arrivals.Count < 2 || arrivals[^1].At - arrivals[0].At <= 0.001) return null;
        return arrivals.Skip(1).Sum(a => a.Seconds) / (arrivals[^1].At - arrivals[0].At);
    }

    /// The longest wait between two pieces. Null with fewer than two pieces.
    public static double? LongestWaitOf(IReadOnlyList<Arrival> arrivals)
    {
        if (arrivals.Count < 2) return null;
        var longest = 0.0;
        for (var i = 1; i < arrivals.Count; i++) longest = Math.Max(longest, arrivals[i].At - arrivals[i - 1].At);
        return longest;
    }
}
