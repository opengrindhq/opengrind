using OpenGrind.Speech;

namespace OpenGrind.Speech.Tests;

/// Twin of the Mac's `VoiceActivityTrackerTests`: drives the tracker with a synthetic timeline of per-frame energies plus Silero-like
/// windows that score high when at least ~70 ms of them is "voice" (the behaviour measured on the real model).
public class VoiceActivityTrackerTests
{
    private sealed class Timeline
    {
        public readonly List<float> Energy = [];
        public readonly List<bool> Voiced = [];
        public const int Frame = 320, Window = 4096, Hop = 1024;

        public void Add(double seconds, float energyDB, bool voiced)
        {
            var n = (int)Math.Round(seconds / 0.02);
            for (var i = 0; i < n; i++)
            {
                Energy.Add(energyDB);
                Voiced.Add(voiced);
            }
        }

        /// Single loud frames (keyboard clicks) every `period` seconds.
        public void AddClicks(double seconds, double period, int clickFrames = 1, float background = -70)
        {
            var n = (int)Math.Round(seconds / 0.02);
            var every = (int)Math.Round(period / 0.02);
            for (var i = 0; i < n; i++)
            {
                Energy.Add(i % every < clickFrames ? -20 : background);
                Voiced.Add(false);
            }
        }

        public float VadProbability(int start, int end)
        {
            int first = Math.Max(0, start / Frame), last = Math.Min(Voiced.Count, end / Frame);
            if (first >= last) return 0.1f;
            var voicedFrames = Voiced.Skip(first).Take(last - first).Count(v => v);
            return voicedFrames * Frame >= 1120 ? 1.0f : 0.1f;
        }

        /// Runs everything in sample order and returns transitions with the sample at which each was emitted.
        public List<(VoiceActivityTracker.Transition Transition, int EmittedAt)> Run(VoiceActivityTracker tracker, bool interviewerSpeaking = false)
        {
            tracker.InterviewerSpeaking = interviewerSpeaking;
            var output = new List<(VoiceActivityTracker.Transition, int)>();
            var total = Energy.Count * Frame;
            var nextWindowEnd = Window;
            for (var f = 0; f < Energy.Count; f++)
            {
                var end = (f + 1) * Frame;
                foreach (var t in tracker.IngestFrame(Energy[f], end)) output.Add((t, end));
                while (nextWindowEnd <= end && nextWindowEnd <= total)
                {
                    var p = VadProbability(nextWindowEnd - Window, nextWindowEnd);
                    foreach (var t in tracker.IngestVAD(p, nextWindowEnd - Window, nextWindowEnd)) output.Add((t, nextWindowEnd));
                    nextWindowEnd += Hop;
                }
            }
            return output;
        }
    }

    private static double Seconds(int sample) => sample / 16_000.0;

    [Fact]
    public void SpeechIsConfirmedQuicklyAndTimedByTheEnergyGate()
    {
        var timeline = new Timeline();
        timeline.Add(1.0, -70, false);
        timeline.Add(1.5, -25, true);
        timeline.Add(1.0, -70, false);
        var events = timeline.Run(new VoiceActivityTracker());

        Assert.Equal(2, events.Count);
        Assert.Equal(new VoiceActivityTracker.Transition.SpeechStarted(16_000), events[0].Transition);
        // Confirmed by the first window holding ≥70 ms of speech: within 70 ms + one 64 ms hop.
        Assert.True(Seconds(events[0].EmittedAt) - 1.0 <= 0.07 + 0.064 + 1e-9);
        Assert.Equal(new VoiceActivityTracker.Transition.Paused(40_000), events[1].Transition);
        // Emitted after exactly the minimum pause (200 ms) of quiet, not after Silero lets go (~300 ms).
        Assert.True(Math.Abs(Seconds(events[1].EmittedAt) - 2.7) < 0.021);
    }

    [Fact]
    public void KeyboardClicksNeverStartSpeech()
    {
        var timeline = new Timeline();
        timeline.Add(0.5, -70, false);
        timeline.AddClicks(3, 0.12);
        timeline.AddClicks(2, 0.1, clickFrames: 3);  // even slow, heavy keys
        var tracker = new VoiceActivityTracker();
        Assert.Empty(timeline.Run(tracker));
        Assert.Equal(VoiceActivityTracker.StateType.Idle, tracker.State);
    }

    [Fact]
    public void ANoiseBurstSileroRejectsIsDropped()
    {
        var timeline = new Timeline();
        timeline.Add(0.5, -70, false);
        timeline.Add(0.3, -20, false);  // door slam, chair scrape
        timeline.Add(1.0, -70, false);
        Assert.Empty(timeline.Run(new VoiceActivityTracker()));
    }

    [Fact]
    public void SpeechAfterAPauseResumesTheTurn()
    {
        var timeline = new Timeline();
        timeline.Add(0.5, -70, false);
        timeline.Add(1.0, -25, true);
        timeline.Add(0.4, -70, false);
        timeline.Add(0.8, -25, true);
        timeline.Add(0.6, -70, false);
        var kinds = timeline.Run(new VoiceActivityTracker()).Select(e => e.Transition).ToList();
        Assert.Equal<VoiceActivityTracker.Transition>(
        [
            new VoiceActivityTracker.Transition.SpeechStarted(8_000), new VoiceActivityTracker.Transition.Paused(24_000),
            new VoiceActivityTracker.Transition.Resumed(30_400), new VoiceActivityTracker.Transition.Paused(43_200),
        ], kinds);
    }

    [Fact]
    public void ABreathShorterThanTheMinimumPauseIsNotAPause()
    {
        var timeline = new Timeline();
        timeline.Add(0.5, -70, false);
        timeline.Add(0.8, -25, true);
        timeline.Add(0.14, -70, true);
        timeline.Add(0.8, -25, true);
        timeline.Add(0.5, -70, false);
        Assert.Equal<VoiceActivityTracker.Transition>(
            [new VoiceActivityTracker.Transition.SpeechStarted(8_000), new VoiceActivityTracker.Transition.Paused(35_840)],
            timeline.Run(new VoiceActivityTracker()).Select(e => e.Transition).ToList());
    }

    [Fact]
    public void TypingAfterSpeechEndsTheTurnThroughSilero()
    {
        var timeline = new Timeline();
        timeline.Add(0.5, -70, false);
        timeline.Add(1.0, -25, true);
        // Clicks long enough to look like speech evidence to the energy gate.
        timeline.AddClicks(2, 0.1, clickFrames: 3);
        var events = timeline.Run(new VoiceActivityTracker());
        Assert.Equal(2, events.Count);
        var paused = Assert.IsType<VoiceActivityTracker.Transition.Paused>(events[1].Transition);
        // Silero's first silent window starts near the end of speech: it may still hold the last few tens of milliseconds of it.
        Assert.InRange(Seconds(paused.Sample), 1.5 - 0.07, 1.5 + 0.064);
        Assert.True(Seconds(events[1].EmittedAt) <= 1.5 + 0.064 + 0.6 + 0.064);
    }

    [Fact]
    public void QuietSpeechBelowTheEnergyGateIsCaughtBySilero()
    {
        var timeline = new Timeline();
        timeline.Add(0.5, -70, false);
        timeline.Add(1.5, -60, true);  // below the −55 dBFS absolute floor
        timeline.Add(1.5, -70, false);
        var events = timeline.Run(new VoiceActivityTracker());
        Assert.Equal(2, events.Count);
        var start = Assert.IsType<VoiceActivityTracker.Transition.SpeechStarted>(events[0].Transition);
        var end = Assert.IsType<VoiceActivityTracker.Transition.Paused>(events[1].Transition);
        Assert.True(Math.Abs(Seconds(start.Sample) - 0.5) < 0.1);
        Assert.True(Math.Abs(Seconds(end.Sample) - 2.0) < 0.1);
    }

    [Fact]
    public void EchoLevelSpeechIsIgnoredWhileTheInterviewerTalks()
    {
        var timeline = new Timeline();
        timeline.Add(5.0, -62, false);  // establish the floor
        timeline.Add(1.0, -46, false);  // residual echo: 16 dB up, Silero unsure
        timeline.Add(1.0, -62, false);
        Assert.Empty(timeline.Run(new VoiceActivityTracker(), interviewerSpeaking: true));

        // Real speech over the interviewer still gets through.
        var barge = new Timeline();
        barge.Add(5.0, -62, false);
        barge.Add(1.0, -25, true);
        barge.Add(0.5, -62, false);
        var events = barge.Run(new VoiceActivityTracker(), interviewerSpeaking: true);
        Assert.Equal(new VoiceActivityTracker.Transition.SpeechStarted(80_000), events.First().Transition);
    }

    [Fact]
    public void SteadyNoiseRaisesTheFloorButNotTheTurn()
    {
        var timeline = new Timeline();
        timeline.Add(1.0, -70, false);
        // A fan comes on. The floor follows after the 5 s minimum window and a 3 dB/s rise; until then the noise reads as loud, but Silero never confirms it.
        timeline.Add(16.0, -40, false);
        timeline.Add(1.0, -20, true);
        timeline.Add(1.0, -40, false);
        var tracker = new VoiceActivityTracker();
        var events = timeline.Run(tracker);
        Assert.True(tracker.NoiseFloorDB > -42 && tracker.NoiseFloorDB <= -40);
        Assert.Equal<VoiceActivityTracker.Transition>(
            [new VoiceActivityTracker.Transition.SpeechStarted(17 * 16_000), new VoiceActivityTracker.Transition.Paused(18 * 16_000)],
            events.Select(e => e.Transition).ToList());
    }

    [Fact]
    public void TheTailOfThePreviousSpeechCannotConfirmANoise()
    {
        var timeline = new Timeline();
        timeline.Add(0.5, -70, false);
        timeline.Add(1.0, -25, true);
        timeline.Add(0.24, -70, false);
        timeline.Add(0.08, -20, false);  // a bump right after the pause
        timeline.Add(1.0, -70, false);
        Assert.Equal<VoiceActivityTracker.Transition>(
            [new VoiceActivityTracker.Transition.SpeechStarted(8_000), new VoiceActivityTracker.Transition.Paused(24_000)],
            timeline.Run(new VoiceActivityTracker()).Select(e => e.Transition).ToList());
    }
}
