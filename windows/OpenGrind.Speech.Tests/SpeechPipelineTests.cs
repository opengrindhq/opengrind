using OpenGrind.Core;
using OpenGrind.Speech;
using static OpenGrind.Speech.Tests.Audio;

namespace OpenGrind.Speech.Tests;

/// Twin of the Mac's `SpeechPipelineTests`: the ears end to end with fake models: event order, timing, fusion, commit and staleness.
public class SpeechPipelineTests
{
    private static FileSpeechInput MakeInput(
        ITurnEndModel? turnEnd = null, bool noTurnEnd = false, ITurnTranscriber? transcriber = null, bool noTranscriber = false,
        IStreamingTranscriber? streaming = null, PipelineConfiguration? configuration = null) =>
        new(new SpeechModels(new FakeVoice(), streaming ?? new FakeStreaming(), noTurnEnd ? null : turnEnd ?? new FixedTurnEnd(0.7),
            noTranscriber ? null : transcriber ?? new FakeTranscriber()), configuration ?? PipelineConfiguration.FileInput);

    private static async Task<List<SpeechInputEvent>> Run(FileSpeechInput input, float[] audio)
    {
        var log = new EventLog<SpeechInputEvent>();
        log.Follow(input.Events);
        await input.Start();
        input.Inject(audio);
        await input.WaitUntilIdle();
        await log.CatchUp(input.EventsSent);
        return log.Events.Where(e => e.Kind() is not "level" and not "evidence").ToList();
    }

    [Fact]
    public async Task OneUtteranceProducesEventsInOrderWithAudioTimes()
    {
        var events = await Run(MakeInput(), Concat(Silence(0.5), Tone(1.5), Silence(1.0)));

        Assert.Equal(["started", "paused", "score", "transcript", "score"], events.Select(e => e.Kind()).Where(k => k != "partial"));
        Assert.Equal(new SpeechInputEvent.SpeechStarted(0.5), events.First());
        Assert.Contains(new SpeechInputEvent.Paused(2.0), events);
        var scores = events.OfType<SpeechInputEvent.TurnScore>().ToList();
        // Smart Turn's 0.7 first, then raised by Parakeet's end-of-utterance: 0.7 + 0.3 · 0.5.
        Assert.Equal([0.7, 0.85], scores.Select(s => s.Probability).Select(p => Math.Round(p, 6)));
        Assert.All(scores, s => Assert.Equal(2.0, s.At));
        // The re-decode saw the turn from 0.3 s of pre-roll before the onset to the pause decision: 0.2 s … 2.2 s.
        Assert.Contains(new SpeechInputEvent.Transcript("audio 32000", 0.5, 2.0), events);

        var partials = events.OfType<SpeechInputEvent.Partial>().Select(p => p.Text).ToList();
        Assert.Equal("word", partials.First());
        Assert.Equal("word word word", partials.Last());
        // All the partials come before "paused".
        var pausedIndex = events.IndexOf(new SpeechInputEvent.Paused(2.0));
        Assert.True(events.FindLastIndex(e => e.Kind() == "partial") < pausedIndex);
    }

    [Fact]
    public async Task SpeechAfterAPauseResumesAndTheNextTranscriptCoversTheWholeTurn()
    {
        var events = await Run(MakeInput(), Concat(Silence(0.5), Tone(1.0), Silence(0.5), Tone(0.8), Silence(1.0)));

        Assert.Equal(["started", "paused", "transcript", "resumed", "paused", "transcript"], events.Select(e => e.Kind()).Where(k => k is not "partial" and not "score"));
        Assert.Contains(new SpeechInputEvent.Resumed(2.0), events);
        var transcripts = events.OfType<SpeechInputEvent.Transcript>().ToList();
        Assert.Equal(2, transcripts.Count);
        Assert.Equal(0.5, transcripts[1].Start);
        Assert.Equal(2.8, transcripts[1].End);
        // Second decode: 0.2 s … 3.0 s, the whole turn so far.
        Assert.Equal("audio 44800", transcripts[1].Text);
        // The streaming text carries across the pause: words from both stretches.
        Assert.Equal("word word word word", events.OfType<SpeechInputEvent.Partial>().Last().Text);
    }

    [Fact]
    public async Task ACaptureGapDoesNotStampLaterSpeechEarly()
    {
        var events = new List<SpeechInputEvent>();
        using var pipeline = new SpeechPipeline(new SpeechModels(new FakeVoice(), null, null, null), PipelineConfiguration.FileInput, e => { lock (events) events.Add(e); });
        // Live delivery: 10 ms blocks, each 5 ms after its last sample was captured.
        void Capture(float[] samples, double start, bool afterGap = false)
        {
            for (var offset = 0; offset < samples.Length; offset += 160)
            {
                var block = samples[offset..Math.Min(samples.Length, offset + 160)];
                var captured = start + (offset + block.Length) / 16_000.0;
                pipeline.Ingest(block, captured + 0.005, afterGap && offset == 0);
            }
        }
        Capture(Silence(2), 0);
        // A device change: no audio for 1.5 s, then capture restarts and the candidate speaks.
        Capture(Concat(Silence(0.5), Tone(1), Silence(1)), 3.5, afterGap: true);
        await pipeline.Drain();

        List<SpeechInputEvent> seen;
        lock (events) seen = [.. events];
        var started = seen.OfType<SpeechInputEvent.SpeechStarted>().Select(e => e.At).ToList();
        var paused = seen.OfType<SpeechInputEvent.Paused>().Select(e => e.At).ToList();
        Assert.True(started.Count == 1 && Math.Abs(started[0] - 4.0) < 0.03, $"started at {string.Join(",", started)}");
        Assert.True(paused.Count == 1 && Math.Abs(paused[0] - 5.0) < 0.03, $"paused at {string.Join(",", paused)}");
    }

    [Fact]
    public async Task CommitStartsANewTurn()
    {
        var input = MakeInput();
        var log = new EventLog<SpeechInputEvent>();
        log.Follow(input.Events);
        await input.Start();
        input.Inject(Concat(Silence(0.5), Tone(1.0), Silence(1.0)));
        await input.WaitUntilIdle();
        await input.CommitTurn();
        input.Inject(Concat(Tone(0.6), Silence(1.0)));
        await input.WaitUntilIdle();
        await log.CatchUp(input.EventsSent);
        var events = log.Events.Where(e => e.Kind() is not ("level" or "partial" or "score" or "evidence")).ToList();

        Assert.Equal(["started", "paused", "transcript", "started", "paused", "transcript"], events.Select(e => e.Kind()));
        Assert.Equal(new SpeechInputEvent.SpeechStarted(2.5), events[3]);
        // The new turn's transcript covers only the new speech (+ pre-roll).
        var transcript = Assert.IsType<SpeechInputEvent.Transcript>(events[5]);
        Assert.Equal("audio 17600", transcript.Text);  // 0.3 s pre-roll + 0.6 s speech + 0.2 s to the pause
        Assert.Equal(2.5, transcript.Start);
        Assert.Equal(3.1, transcript.End);
    }

    [Fact]
    public async Task SpeechAfterTheEndKeepsTheEndedTurnsAnalysis()
    {
        // Muted mid-sentence and still talking: the words before the mute stay that turn's, its
        // analysis isn't thrown away by a resumption, and the new speech is only reported.
        var input = MakeInput();
        var log = new EventLog<SpeechInputEvent>();
        log.Follow(input.Events);
        await input.Start();
        input.Inject(Concat(Silence(0.5), Tone(1.0)));
        await input.WaitUntilIdle();
        await input.EndSpeech();
        input.Inject(Concat(Silence(0.5), Tone(1.0), Silence(1.0)));
        await input.WaitUntilIdle();
        await log.CatchUp(input.EventsSent);
        var events = log.Events.Where(e => e.Kind() is not ("level" or "partial" or "score" or "evidence")).ToList();
        Assert.Equal(["started", "paused", "transcript", "started"], events.Select(e => e.Kind()));
        Assert.Equal(new SpeechInputEvent.Paused(1.5), events[1]);
        Assert.Equal(2.0, ((SpeechInputEvent.SpeechStarted)events[3]).At, 1);

        // The next commit, with the candidate quiet, opens nothing; speech after it is a turn again.
        await input.CommitTurn();
        input.Inject(Concat(Tone(0.6), Silence(1.0)));
        await input.WaitUntilIdle();
        await log.CatchUp(input.EventsSent);
        var after = log.Events.Where(e => e.Kind() is not ("level" or "partial" or "score" or "evidence")).Skip(events.Count);
        Assert.Equal(["started", "paused", "transcript"], after.Select(e => e.Kind()));
    }

    [Fact]
    public async Task APauseThatEndsBeforeItsAnalysisGetsNoScoreOrTranscript()
    {
        var input = MakeInput(turnEnd: new SlowTurnEnd(), configuration: PipelineConfiguration.FileInput with { Analysis = PipelineConfiguration.AnalysisMode.Concurrent });
        var events = await Run(input, Concat(Silence(0.5), Tone(1.0), Silence(0.3), Tone(1.0), Silence(0.5)));

        // The first pause's analysis was still running when the speech resumed: it is dropped.
        Assert.Equal(["started", "paused", "resumed"], events.Select(e => e.Kind()).Where(k => k != "partial").Take(3));
    }

    [Fact]
    public async Task WithoutTurnAndBatchModelsTheStreamingTextStandsIn()
    {
        var events = await Run(MakeInput(noTurnEnd: true, noTranscriber: true), Concat(Silence(0.5), Tone(1.3), Silence(1.0)));
        Assert.Equal([0.5, 0.75], events.OfType<SpeechInputEvent.TurnScore>().Select(s => s.Probability));
        Assert.Contains(new SpeechInputEvent.Transcript("word word word", 0.5, 1.8), events);
    }

    [Fact]
    public async Task LongTurnsReDecodeOnlySinceTheLastPause()
    {
        var transcriber = new FakeTranscriber();
        var input = MakeInput(transcriber: transcriber, configuration: PipelineConfiguration.FileInput with { MaxRedecodeSeconds = 2.0 });
        var events = await Run(input, Concat(Silence(0.5), Tone(1.5), Silence(0.5), Tone(1.5), Silence(1.0)));
        // First pause: the whole 2.0 s turn (0.2…2.2 s). Second: the turn is 4.0 s, so only the 2.0 s since the first decode point
        // (2.2…4.2 s) is decoded and appended to its text.
        Assert.Equal(["audio 32000", "audio 32000 audio 32000"], events.OfType<SpeechInputEvent.Transcript>().Select(t => t.Text));
        Assert.Equal([32_000, 32_000], transcriber.Calls);  // not 64 000: the whole turn
    }

    [Fact]
    public async Task AReDecodeThatComesBackAfterItsPauseStillAnchorsTheNext()
    {
        var transcriber = new GatedTranscriber();
        var events = new List<SpeechInputEvent>();
        using var pipeline = new SpeechPipeline(new SpeechModels(new FakeVoice(), new FakeStreaming(), new FixedTurnEnd(0.7), transcriber),
            PipelineConfiguration.FileInput with { Analysis = PipelineConfiguration.AnalysisMode.Concurrent, MaxRedecodeSeconds = 2.0 },
            e => { lock (events) events.Add(e); });
        // The first pause is decided at 2.2 s, and the speech goes on at 2.5 s while its re-decode still runs.
        pipeline.Ingest(Concat(Silence(0.5), Tone(1.5), Silence(0.5), Tone(1.5)), 4.0);
        await pipeline.Drain();
        await Hang.Eventually("the first re-decode", () => Task.FromResult(transcriber.Calls.Count == 1));
        transcriber.Open();
        await Hang.Eventually("the late text kept as an anchor", async () => (await pipeline.AnchorSamples()).SequenceEqual([35_200]));
        pipeline.Ingest(Silence(1.0), 5.0);
        await Hang.Eventually("the second pause's transcript", () => { lock (events) return Task.FromResult(events.Any(e => e.Kind() == "transcript")); });

        // The turn is 4.0 s at the second pause, past the 2 s window, so only the 2.0 s since the late decode's end (2.2…4.2 s) is decoded and
        // its text follows the late one's. Without the anchor it would be the whole turn, 64 000 samples.
        Assert.Equal([32_000, 32_000], transcriber.Calls);
        lock (events) Assert.Equal(["audio 32000 audio 32000"], events.OfType<SpeechInputEvent.Transcript>().Select(t => t.Text));
    }

    [Fact]
    public async Task AReDecodeStopsWhenItsTurnEnds()
    {
        var transcriber = new GatedTranscriber();
        var events = new List<SpeechInputEvent>();
        using var pipeline = new SpeechPipeline(new SpeechModels(new FakeVoice(), new FakeStreaming(), new FixedTurnEnd(0.7), transcriber),
            PipelineConfiguration.FileInput with { Analysis = PipelineConfiguration.AnalysisMode.Concurrent },
            e => { lock (events) events.Add(e); });
        pipeline.Ingest(Concat(Silence(0.5), Tone(1.0), Silence(1.0)), 2.5);
        await pipeline.Drain();
        await Hang.Eventually("the re-decode", () => Task.FromResult(transcriber.Calls.Count == 1));
        pipeline.CommitTurn();
        await Hang.Eventually("the re-decode stopped", () => Task.FromResult(transcriber.Cancelled == 1));
        await pipeline.Drain();

        lock (events) Assert.DoesNotContain(events, e => e.Kind() == "transcript");
        Assert.Empty(await pipeline.AnchorSamples());
    }

    [Fact]
    public async Task ASlowDecoderShortensTheReDecodeWindow()
    {
        // A decoder taking 0.1 s per second of audio redoes 2 s within a 0.2 s budget.
        async Task<List<int>> SecondDecode(double minimum)
        {
            var transcriber = new SlowTranscriber(0.1);
            await Run(MakeInput(transcriber: transcriber, configuration: PipelineConfiguration.FileInput with { RedecodeBudgetSeconds = 0.2, MinRedecodeSeconds = minimum }),
                Concat(Silence(0.5), Tone(1.5), Silence(0.5), Tone(1.0), Silence(1.0)));
            return transcriber.Calls;
        }
        // The second pause comes 3.5 s into the turn, past the measured 2 s window (the 12 s one would decode it whole): only the 1.5 s since
        // the first pause's decode point is decoded.
        Assert.Equal([32_000, 24_000], await SecondDecode(1.0));
        // The window never goes below its minimum, here 4 s: the whole 3.5 s turn.
        Assert.Equal([32_000, 56_000], await SecondDecode(4.0));
    }

    [Fact]
    public async Task TheWindowsReDecodeWindowIsTwelveSecondsNotThirty()
    {
        // The CPU's re-decode grows with the turn (411 ms at 16 s), so a turn decodes only since its last pause beyond 12 s.
        Assert.Equal(12, new PipelineConfiguration().MaxRedecodeSeconds);
        await Task.CompletedTask;
    }

    [Fact]
    public async Task VocabularyReachesBothRecognisers()
    {
        var transcriber = new FakeTranscriber();
        var streaming = new FakeStreaming();
        var input = MakeInput(transcriber: transcriber, streaming: streaming);
        await input.Start();
        await input.SetVocabulary(["two pointers", "maxProfit"]);
        input.Inject(Silence(0.1));
        await input.WaitUntilIdle();
        Assert.Equal(["two pointers", "maxProfit"], transcriber.Vocabulary);
        Assert.Equal(["two pointers", "maxProfit"], streaming.Vocabulary);
    }

    [Fact]
    public async Task LevelMeterIsThrottledAndTracksLoudness()
    {
        var input = MakeInput();
        var log = new EventLog<SpeechInputEvent>();
        log.Follow(input.Events);
        await input.Start();
        input.Inject(Concat(Silence(1), Tone(1)));
        await input.WaitUntilIdle();
        await log.CatchUp(input.EventsSent);
        var levels = log.Events.OfType<SpeechInputEvent.Level>().Select(l => l.Value).ToList();
        Assert.InRange(levels.Count, 28, 32);  // 15 Hz over 2 s
        Assert.Equal(0, levels.First());
        Assert.True(levels.Last() > 0.6);
    }

    [Fact]
    public async Task TheRoomIsMeasuredBeforeTheFirstSpeech()
    {
        var input = new FileSpeechInput(new SpeechModels(new FakeVoice(), null, null, null),
            PipelineConfiguration.FileInput with { Analysis = PipelineConfiguration.AnalysisMode.Inline, RoomMeasurement = new RoomMeasurementConfiguration() });
        var events = await Run(input, Concat(Silence(3.0), Tone(0.6), Silence(0.6)));
        var room = events.OfType<SpeechInputEvent.RoomMeasured>().Single().Value;
        Assert.Equal(RoomMeasurement.OutcomeType.Measured, room.Outcome);
        Assert.InRange(room.Seconds, 1.9, 2.1);
    }
}
