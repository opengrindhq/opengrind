using System.Runtime.CompilerServices;
using System.Text.Json;

namespace OpenGrind.Core.Tests;

/// The measurement behind `TurnPolicy.statementsWaitForMidScoreSilence`, kept reproducible: the
/// turn-taking events of the first 12-minute `--audio` simulation (PocketTTS candidate, real
/// ears; tools/turn-replay/) replayed through the real policy, with and without the rule.
///
/// For each pause the candidate spoke again after, end of turn would have come at the required
/// silence, or, when the re-decode covering the pause arrived later, at its arrival (waiting at
/// most `transcriptWait`), as `evaluateTurnEnd` does. A pause followed by more speech within 3 s is
/// a gap inside an answer: ending the turn before it closed is a premature end. Longer gaps were
/// real ends (the interviewer answered).
///
/// The recording is the Mac's own file, `mac/tools/turn-replay/`, read in place: there is one copy.
public class TurnPolicyReplayTests
{
    private static string Run([CallerFilePath] string here = "") =>
        Path.Combine(Path.GetDirectoryName(here)!, "..", "..", "mac", "tools", "turn-replay", "audio-best-time-12min.events.jsonl");

    internal sealed record Pause
    {
        public double At { get; set; }
        public Phase Phase { get; set; }
        public double? Score { get; set; }
        public string Partial { get; set; }
        /// The re-decode covering this pause, and when the engine got it.
        public string? Decoded { get; set; }
        public double? DecodedAt { get; set; }
        /// The candidate's next onset.
        public double? Next { get; set; }
        public double? Gap => Next is { } next ? next - At : null;

        public Pause(double at, Phase phase, string partial)
        {
            At = at; Phase = phase; Partial = partial;
        }
    }

    private static List<Pause> Pauses()
    {
        var settings = new EngineSettings();
        var phase = Phase.NotStarted;
        var partial = "";
        var @out = new List<Pause>();
        foreach (var line in File.ReadAllText(Run()).Split('\n', StringSplitOptions.RemoveEmptyEntries))
        {
            var @event = JsonSerializer.Deserialize(line, CoreJson.Default.SessionEvent)!;
            switch (@event.Kind)
            {
                case SessionEvent.KindType.PhaseChanged changed:
                    phase = changed.To;
                    break;
                case SessionEvent.KindType.SpeechInput { Event: var input }:
                    switch (input)
                    {
                        case SpeechInputEvent.Partial p:
                            partial = p.Text;
                            break;
                        case SpeechInputEvent.Paused p:
                            @out.Add(new Pause(p.At, phase, partial));
                            break;
                        case SpeechInputEvent.TurnScore s when @out.Count > 0 && @out[^1].At == s.At:
                            @out[^1].Score = s.Probability;
                            break;
                        case SpeechInputEvent.Transcript t:
                            if (@out.Count > 0)
                            {
                                var last = @out[^1];
                                if (last.Next is null && t.End >= last.At - settings.TranscriptTolerance)
                                {
                                    last.Decoded = t.Text;
                                    last.DecodedAt = @event.Clock;
                                }
                            }
                            break;
                        case SpeechInputEvent.Resumed or SpeechInputEvent.SpeechStarted:
                            var at = input is SpeechInputEvent.Resumed r ? r.At : ((SpeechInputEvent.SpeechStarted)input).At;
                            foreach (var open in @out.Where(x => x.Next is null && at >= x.At)) open.Next = at;
                            if (input is SpeechInputEvent.SpeechStarted) partial = "";
                            break;
                    }
                    break;
            }
        }
        return @out;
    }

    /// Premature ends of turn under `policy`.
    private static int PrematureEnds(List<Pause> pauses, TurnPolicy policy)
    {
        var wait = new EngineSettings().TranscriptWait;
        return pauses.Count(p =>
        {
            if (!(p.Gap is { } gap && gap <= 3)) return false;
            var required = policy.RequiredSilence(p.Score, p.Decoded ?? p.Partial, p.Phase);
            var transcript = p.DecodedAt is { } decodedAt ? decodedAt - p.At : double.PositiveInfinity;
            return Math.Max(required, Math.Min(transcript, required + wait)) < gap;
        });
    }

    [Fact]
    public void StatementsAtAHighScoreWaitTheMidScoreSilence()
    {
        var pauses = Pauses();
        Assert.Equal(69, pauses.Count);
        var gaps = pauses.Where(p => p.Gap is not null).Select(p => p.Gap!.Value).Where(g => g <= 3).Order().ToList();
        Assert.Equal(62, gaps.Count);
        Assert.True(Math.Abs(gaps[gaps.Count / 2] - 0.32) < 0.01, "median gap inside an answer");
        Assert.True(gaps[(int)(gaps.Count * 0.9)] < 0.6);

        var before = new TurnPolicy { StatementsWaitForMidScoreSilence = false };
        Assert.Equal(29, PrematureEnds(pauses, before));
        Assert.Equal(5, PrematureEnds(pauses, new TurnPolicy()));
    }
}
