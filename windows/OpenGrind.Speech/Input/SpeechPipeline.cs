using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading.Channels;
using OpenGrind.Core;
using OpenGrind.Session;

namespace OpenGrind.Speech;

/// Tunables for the ears. Defaults are the Mac's measured-good values (docs/mac/modules/audio.md), but for `MaxRedecodeSeconds`: the
/// Windows re-decode costs 411 ms at 16 s and 2 s at 65 s on the CPU, so a turn longer than 12 s at most decodes only since its
/// last pause, where the Mac waits for 30 s.
public sealed record PipelineConfiguration
{
    public VoiceActivityConfiguration VoiceActivity { get; init; } = new();
    /// Silero windows per window length: a fresh probability every 64 ms. The Mac runs that many interleaved streams; Windows' Silero
    /// runs one and scores each 32 ms once (`SileroVoiceModel`).
    public int VadStreams { get; init; } = 4;
    /// Audio kept before a confirmed onset and handed to the recognisers, so the first phoneme isn't clipped by the energy gate's 60 ms run.
    public double PrerollSeconds { get; init; } = 0.3;
    /// After a pause the streaming recogniser keeps getting audio this long, so its end-of-utterance head can still speak.
    public double StreamingTailSeconds { get; init; } = 0.6;
    /// Level meter rate (15 Hz).
    public double LevelIntervalSeconds { get; init; } = 1.0 / 15;
    /// Turns longer than this re-decode only since their last pause. Live, a decoder too slow for that much makes the window shorter
    /// (`RedecodeBudgetSeconds`).
    public double MaxRedecodeSeconds { get; init; } = 12;
    /// How long a whole re-decode may take. The engine waits 0.5 s after a pause for its transcript (`EngineSettings.TranscriptWait`)
    /// before it takes the streaming text instead, so the window shrinks until, at the decoder's measured speed, a full re-decode fits in
    /// this. null keeps `MaxRedecodeSeconds` (file input: results don't depend on machine speed).
    public double? RedecodeBudgetSeconds { get; init; } = 0.4;
    /// The shortest the window gets: shorter pieces lose more context than the time they save.
    public double MinRedecodeSeconds { get; init; } = 3;
    /// Audio kept for one turn: a longer one (no commit, no pause to anchor on) keeps only its most recent part.
    public double MaxTurnSeconds { get; init; } = 600;
    /// How much an end-of-utterance token from Parakeet EOU raises the Smart Turn score: p' = p + (1 − p) · weight.
    public double EndOfUtteranceWeight { get; init; } = 0.5;
    /// Score used when Smart Turn isn't available.
    public double FallbackTurnScore { get; init; } = 0.5;
    /// Whether pause analysis runs alongside the audio (live input) or holds the audio until it finishes (file input: results then don't
    /// depend on machine speed).
    public AnalysisMode Analysis { get; init; } = AnalysisMode.Concurrent;
    /// The interviewer's raised thresholds stay this long after their line stops: the room and the echo canceller still carry its tail.
    public double InterviewerTailSeconds { get; init; } = 0.5;
    /// Measure the room's background before the interviewer first speaks; null keeps the fixed defaults (file input).
    public RoomMeasurementConfiguration? RoomMeasurement { get; init; } = new();

    public enum AnalysisMode { Concurrent, Inline }

    /// File input: pause analysis inline and a fixed re-decode window, so a test's events are the same on any machine, and no room
    /// measurement, so the gate is the same in every test.
    public static PipelineConfiguration FileInput => new() { Analysis = AnalysisMode.Inline, RedecodeBudgetSeconds = null, RoomMeasurement = null };

    /// What a room's setting changes, on the measured defaults.
    public static PipelineConfiguration From(SpeechInputConfiguration listening) => new() { VoiceActivity = listening.VoiceActivity };
}

/// How the room is measured when listening begins (docs/mac/modules/audio.md § Measuring the room).
public sealed record RoomMeasurementConfiguration
{
    /// Audio skipped first: the capture path's noise suppression and gain settle in the first few hundred milliseconds.
    public double SettleSeconds { get; init; } = 0.25;
    /// How much is measured, at most.
    public double Seconds { get; init; } = 2.0;
    /// The interviewer may start before `Seconds`; with less than this measured, the defaults stand.
    public double MinimumSeconds { get; init; } = 0.75;
    /// The margin is at least the room's own spread (95th − 10th percentile frame) plus this.
    public float HeadroomDB { get; init; } = 4;
    /// …and at most this, so a very uneven room can't make the gate deaf.
    public float MaximumMarginDB { get; init; } = 20;
}

/// The ears' logic, independent of where audio comes from: 16 kHz mono blocks in, `SpeechInputEvent`s out. `LocalSpeechInput` feeds it
/// from the microphone and `FileSpeechInput` from files or injected samples.
///
/// Every command (audio, commit, settings) goes through one queue and is handled by one loop, so model calls can suspend without another
/// command observing half-updated state. The Mac's `actor SpeechPipeline`, line for line.
public sealed class SpeechPipeline : IDisposable
{
    private abstract record Command
    {
        public sealed record Audio(float[] Samples, double CapturedBy, bool AfterGap) : Command;
        public sealed record Commit : Command;
        public sealed record EndSpeech : Command;
        public sealed record InterviewerSpeaking(bool Speaking) : Command;
        public sealed record Vocabulary(List<string> Terms) : Command;
        public sealed record Scored(int Generation, double? Score) : Command;
        public sealed record Transcribed(int Generation, int Turn, int AnalysedUntil, Recognition? Recognition) : Command;
        public sealed record Barrier(Action Done) : Command;
    }

    /// A pause's transcript, and how long the recogniser took over how many samples when it ran.
    private sealed record Recognition(RecognizedTurn Text, (int Samples, double Seconds)? Timing);

    private readonly SpeechModels models;
    private readonly PipelineConfiguration config;
    private readonly Action<SpeechInputEvent> emit;
    private readonly Channel<Command> commands = Channel.CreateUnbounded<Command>(new UnboundedChannelOptions { SingleReader = true });
    private readonly CancellationTokenSource stop = new();

    private const int Rate = 16_000;
    private readonly SampleClock clock = new();
    private readonly VoiceActivityTracker tracker;

    // All audio since `historyStart`, trimmed to what the turn, the recognisers and pre-roll need.
    private readonly List<float> history = [];
    private int historyStart;
    private int Total => historyStart + history.Count;

    private int nextFrameEnd;
    private int nextWindowEnd;
    private readonly int windowHop;

    // Turn.
    /// Counts turns, so a re-decode that finishes after its turn has ended is known.
    private int turnNumber;
    private int? turnStart;
    private int turnSpeechStart;
    private int stretchStart;
    private readonly List<(int Sample, string Text)> anchors = [];

    // Streaming recogniser.
    private bool streamingActive;
    private int streamingFedUntil;
    private int? streamingStopAt;
    private List<string> finishedSegments = [];
    private string segmentText = "";
    private int? endOfUtteranceAt;
    private string lastPartial = "";

    // Pause analysis.
    private int generation;
    private int? pauseSample;
    private double? pauseScore;
    private bool scoreDelivered;
    private (int AnalysedUntil, RecognizedTurn? Turn)? heldTranscript;
    private bool scoredWithEndOfUtterance;
    /// Stops the re-decodes started in this turn (live input) when it ends: their text is no use to the next turn.
    private CancellationTokenSource turnDecodes = new();
    /// The re-decode's measured speed: seconds taken over seconds of audio, summed over recent decodes with older ones fading, so the
    /// window follows the machine's load.
    private (double AudioSeconds, double Seconds)? decodeSpeed;

    // Evidence.
    private List<(int Start, int? End)> stretches = [];
    private readonly List<(int Start, int End, float Probability)> recentWindows = [];
    private readonly List<(int End, float AboveFloor)> recentFrames = [];

    /// The turn was ended by `EndSpeech` (push-to-talk released, or muted mid-turn): its pause's
    /// analysis still comes, but speech after it isn't part of it. A resumption would have started
    /// a new pause and thrown that analysis away, and the turn's transcript with it. Until the next
    /// commit, an onset only moves `stretchStart` (so a commit mid-speech opens the next turn there)
    /// and is reported as speech started, which opens nothing here: only the microphone gate calls
    /// `EndSpeech`, and it stays shut until it commits, so the report only ever tells a muted gate
    /// that the candidate is talking.
    private bool turnEnded;

    // Room measurement.
    private List<float> roomFrames = [];
    private float roomPeakVoice;
    private bool roomDone;
    private int? interviewerTailEnd;

    // Level meter.
    private float levelPeakDB = -100;
    private int nextLevelAt;
    private readonly HashSet<string> reportedProblems = [];

    public SpeechPipeline(SpeechModels models, PipelineConfiguration configuration, Action<SpeechInputEvent> emit)
    {
        this.models = models;
        config = configuration;
        this.emit = emit;
        tracker = new VoiceActivityTracker(configuration.VoiceActivity, Rate);
        roomDone = configuration.RoomMeasurement is null;
        nextFrameEnd = tracker.FrameLength;
        windowHop = models.Voice.WindowSamples / Math.Max(1, configuration.VadStreams);
        nextWindowEnd = models.Voice.WindowSamples;
        _ = Task.Run(Loop);
    }

    public void Dispose()
    {
        stop.Cancel();
        commands.Writer.TryComplete();
    }

    private async Task Loop()
    {
        try
        {
            await foreach (var command in commands.Reader.ReadAllAsync(stop.Token).ConfigureAwait(false)) await Handle(command).ConfigureAwait(false);
        }
        catch (OperationCanceledException) { }
    }

    /// Where the turn's anchors are, read on the pipeline's loop, for tests.
    internal Task<List<int>> AnchorSamples()
    {
        var done = new TaskCompletionSource<List<int>>(TaskCreationOptions.RunContinuationsAsynchronously);
        commands.Writer.TryWrite(new Command.Barrier(() => done.TrySetResult([.. anchors.Select(a => a.Sample)])));
        return done.Task;
    }

    // Commands (callable from anywhere, applied in order)

    /// `afterGap`: capture restarted before this block.
    public void Ingest(float[] samples, double capturedBy, bool afterGap = false) =>
        commands.Writer.TryWrite(new Command.Audio(samples, capturedBy, afterGap));

    public void CommitTurn() => commands.Writer.TryWrite(new Command.Commit());
    public void EndSpeech() => commands.Writer.TryWrite(new Command.EndSpeech());
    public void SetInterviewerSpeaking(bool speaking) => commands.Writer.TryWrite(new Command.InterviewerSpeaking(speaking));
    public void SetVocabulary(List<string> terms) => commands.Writer.TryWrite(new Command.Vocabulary(terms));

    /// Returns once every command queued before it has been handled (and, in inline mode, analysed).
    public Task Drain()
    {
        var done = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        commands.Writer.TryWrite(new Command.Barrier(() => done.TrySetResult()));
        return done.Task;
    }

    private async Task Handle(Command command)
    {
        switch (command)
        {
            case Command.Audio audio:
                if (audio.AfterGap) clock.Restart();
                await Process(audio.Samples, audio.CapturedBy).ConfigureAwait(false);
                break;
            case Command.Commit:
                await Commit().ConfigureAwait(false);
                break;
            case Command.EndSpeech:
                if (tracker.ForcePause(Total) is { } forced) await Apply(forced, Total).ConfigureAwait(false);
                if (turnStart is not null) turnEnded = true;
                break;
            case Command.InterviewerSpeaking speaking:
                if (speaking.Speaking)
                {
                    tracker.InterviewerSpeaking = true;
                    interviewerTailEnd = null;
                }
                else if (tracker.InterviewerSpeaking) interviewerTailEnd = Total + Samples(config.InterviewerTailSeconds);
                // The interviewer's voice isn't the room: measuring stops at their first line.
                if (speaking.Speaking && !roomDone) FinishRoomMeasurement(false);
                break;
            case Command.Vocabulary vocabulary:
                if (models.Streaming is { } streaming) await streaming.SetVocabulary(vocabulary.Terms).ConfigureAwait(false);
                if (models.Transcriber is { } transcriber) await transcriber.SetVocabulary(vocabulary.Terms).ConfigureAwait(false);
                break;
            case Command.Scored scored:
                DeliverScore(scored.Score, scored.Generation);
                break;
            case Command.Transcribed transcribed:
                Receive(transcribed.Recognition, transcribed.AnalysedUntil, transcribed.Generation, transcribed.Turn);
                break;
            case Command.Barrier barrier:
                barrier.Done();
                break;
        }
    }

    // Audio

    private async Task Process(float[] samples, double capturedBy)
    {
        if (samples.Length == 0) return;
        history.AddRange(samples);
        clock.Observe(Total, capturedBy);

        // Frames and VAD windows in sample order, so transitions come out in time order.
        while (Math.Min(nextFrameEnd, nextWindowEnd) <= Total)
        {
            if (nextFrameEnd <= nextWindowEnd)
            {
                var end = nextFrameEnd;
                nextFrameEnd += tracker.FrameLength;
                if (interviewerTailEnd is { } tail && end > tail)
                {
                    tracker.EndInterviewerTail();
                    interviewerTailEnd = null;
                }
                var energy = EnergyDB(end, tracker.FrameLength);
                Meter(energy, end);
                var transitions = tracker.IngestFrame(energy, end);
                recentFrames.Add((end, energy - tracker.NoiseFloorDB));
                if (!roomDone) MeasureRoom(energy, end);
                foreach (var transition in transitions) await Apply(transition, end).ConfigureAwait(false);
            }
            else
            {
                var end = nextWindowEnd;
                nextWindowEnd += windowHop;
                var window = history.GetRange(end - models.Voice.WindowSamples - historyStart, models.Voice.WindowSamples).ToArray();
                try
                {
                    var probability = await models.Voice.Probability(window, end).ConfigureAwait(false);
                    recentWindows.Add((end - window.Length, end, probability));
                    if (!roomDone && end - window.Length >= Samples(config.RoomMeasurement?.SettleSeconds ?? 0))
                    {
                        roomPeakVoice = Math.Max(roomPeakVoice, probability);
                        if (probability >= tracker.CurrentSpeechThreshold) FinishRoomMeasurement(true);
                    }
                    foreach (var transition in tracker.IngestVAD(probability, end - window.Length, end))
                        await Apply(transition, end).ConfigureAwait(false);
                }
                catch (Exception error)
                {
                    Report($"Voice detection failed: {error.Message}");
                }
            }
        }
        await FeedStreaming(Total).ConfigureAwait(false);
        TrimHistory();
    }

    private async Task Apply(VoiceActivityTracker.Transition transition, int position)
    {
        if (turnEnded)
        {
            switch (transition)
            {
                case VoiceActivityTracker.Transition.SpeechStarted { Sample: var started }:
                    stretchStart = started;
                    emit(new SpeechInputEvent.SpeechStarted(clock.TimeOfSample(started)));
                    break;
                case VoiceActivityTracker.Transition.Resumed { Sample: var resumed }:
                    stretchStart = resumed;
                    emit(new SpeechInputEvent.SpeechStarted(clock.TimeOfSample(resumed)));
                    break;
            }
            return;
        }
        switch (transition)
        {
            case VoiceActivityTracker.Transition.SpeechStarted started:
            {
                var sample = started.Sample;
                generation++;
                EndTurnDecodes();
                pauseSample = null;
                stretchStart = sample;
                turnSpeechStart = sample;
                turnStart = Math.Max(historyStart, sample - Samples(config.PrerollSeconds));
                anchors.Clear();
                stretches = [(sample, null)];
                if (!roomDone) FinishRoomMeasurement(true);
                emit(new SpeechInputEvent.SpeechStarted(clock.TimeOfSample(sample)));
                await RestartStreaming(turnStart.Value, true).ConfigureAwait(false);
                break;
            }
            case VoiceActivityTracker.Transition.Resumed resumed:
            {
                var sample = resumed.Sample;
                generation++;
                pauseSample = null;
                stretchStart = sample;
                if (turnStart is null)
                {
                    turnStart = Math.Max(historyStart, sample - Samples(config.PrerollSeconds));
                    turnSpeechStart = sample;
                    stretches = [];
                }
                stretches.Add((sample, null));
                if (!roomDone) FinishRoomMeasurement(true);
                emit(new SpeechInputEvent.Resumed(clock.TimeOfSample(sample)));
                var from = sample - Samples(config.PrerollSeconds);
                if (streamingStopAt is not null && from <= streamingFedUntil)
                {
                    // The new speech begins inside audio the recogniser has already heard (a short pause): carry on with the same
                    // segment so nothing is skipped or heard twice.
                    streamingActive = models.Streaming is not null;
                    streamingStopAt = null;
                }
                else await RestartStreaming(from, false).ConfigureAwait(false);
                break;
            }
            case VoiceActivityTracker.Transition.Paused paused:
            {
                var sample = paused.Sample;
                generation++;
                pauseSample = sample;
                pauseScore = null;
                scoreDelivered = false;
                heldTranscript = null;
                scoredWithEndOfUtterance = false;
                if (stretches.Count > 0 && stretches[^1].End is null) stretches[^1] = (stretches[^1].Start, sample);
                emit(new SpeechInputEvent.Paused(clock.TimeOfSample(sample)));
                streamingStopAt = position + Samples(config.StreamingTailSeconds);
                // The streaming text is the transcript's fallback, so bring it up to the pause first.
                await FeedStreaming(position).ConfigureAwait(false);
                await AnalysePause(sample, position).ConfigureAwait(false);
                break;
            }
        }
    }

    // Streaming recogniser

    private async Task RestartStreaming(int sample, bool newTurn)
    {
        if (models.Streaming is not { } streaming) return;
        if (newTurn)
        {
            finishedSegments = [];
            lastPartial = "";
        }
        else if (segmentText.Length > 0) finishedSegments.Add(segmentText);
        segmentText = "";
        endOfUtteranceAt = null;
        await streaming.Reset().ConfigureAwait(false);
        streamingActive = true;
        streamingStopAt = null;
        streamingFedUntil = Math.Max(sample, historyStart);
    }

    private async Task FeedStreaming(int limit)
    {
        if (!streamingActive || models.Streaming is not { } streaming) return;
        var end = Math.Min(limit, streamingStopAt ?? limit);
        if (end <= streamingFedUntil) return;
        var chunk = history.GetRange(streamingFedUntil - historyStart, end - streamingFedUntil).ToArray();
        streamingFedUntil = end;
        if (streamingStopAt is { } stopAt && end >= stopAt) streamingActive = false;
        try
        {
            var update = await streaming.Append(chunk).ConfigureAwait(false);
            segmentText = update.Text;
            var partial = CurrentStreamingText;
            if (partial != lastPartial && partial.Length > 0)
            {
                lastPartial = partial;
                emit(new SpeechInputEvent.Partial(partial, clock.TimeOfSample(end)));
            }
            if (update.EndOfUtterance && endOfUtteranceAt is null)
            {
                endOfUtteranceAt = end;
                RescoreForEndOfUtterance();
            }
        }
        catch (Exception error)
        {
            Report($"Speech recognition failed: {error.Message}");
        }
    }

    private string CurrentStreamingText => string.Join(" ", finishedSegments.Append(segmentText).Where(s => s.Length > 0));

    // Pause analysis

    private async Task AnalysePause(int sample, int end)
    {
        if (turnStart is not { } start) return;
        // Smart Turn looks at the last 8 s only; no need to copy a long turn for it.
        var turnAudio = history.GetRange(Math.Max(start, end - SmartTurnDetector.WindowSamples) - historyStart,
            end - Math.Max(start, end - SmartTurnDetector.WindowSamples)).ToArray();
        var (decodeFrom, prefix) = DecodeStart(end);
        var decodeAudio = history.GetRange(decodeFrom - historyStart, end - decodeFrom).ToArray();
        var job = new AnalysisJob(turnAudio, decodeAudio, prefix, CurrentStreamingText, models.TurnEnd, models.Transcriber);
        var current = generation;
        var turn = turnNumber;
        Func<string, Task> report = message => { Report(message); return Task.CompletedTask; };
        switch (config.Analysis)
        {
            case PipelineConfiguration.AnalysisMode.Inline:
            {
                var score = job.Score(report);
                var text = job.Recognized(report, CancellationToken.None);
                DeliverScore(await score.ConfigureAwait(false), current);
                Receive(await text.ConfigureAwait(false), end, current, turn);
                break;
            }
            default:
            {
                // Separate tasks: the score (~10 ms) shouldn't wait for the re-decode (~50–150 ms).
                var queue = commands.Writer;
                var cancel = turnDecodes.Token;
                _ = Task.Run(async () => queue.TryWrite(new Command.Scored(current, await job.Score(report).ConfigureAwait(false))));
                _ = Task.Run(async () => queue.TryWrite(new Command.Transcribed(current, turn, end, await job.Recognized(report, cancel).ConfigureAwait(false))));
                break;
            }
        }
    }

    /// Long turns decode only since the latest pause and reuse the text decoded up to it: pauses are silence, so no word straddles the seam.
    /// So does a turn whose start has left the history, which a window that has since grown back can't reach.
    private (int Sample, string Prefix) DecodeStart(int end)
    {
        if (turnStart is not { } start) return (end, "");
        if (((double)(end - start) / Rate > RedecodeWindowSeconds || start < historyStart) && anchors.Count > 0 && anchors[^1].Sample > start)
            return (anchors[^1].Sample, anchors[^1].Text);
        return (start, "");
    }

    /// The configured window, or less where the decoder measured too slow to re-decode that much within the budget. Until a decode has
    /// finished it can't matter: no anchor exists yet.
    private double RedecodeWindowSeconds =>
        config.RedecodeBudgetSeconds is { } budget && decodeSpeed is { Seconds: > 0 } speed
            ? Math.Min(config.MaxRedecodeSeconds, Math.Max(config.MinRedecodeSeconds, budget * speed.AudioSeconds / speed.Seconds))
            : config.MaxRedecodeSeconds;

    /// Each decode's weight in the speed falls by this at every later one, so a change in load shows within a few pauses.
    private const double DecodeSpeedFade = 0.7;

    /// A re-decode finished. Its text anchors later decodes even if its pause is over (the speaker went on before it came): it covers the
    /// turn up to a pause just as one in time does. Only a pause still going on gets it as its transcript.
    private void Receive(Recognition? recognition, int analysedUntil, int analysed, int turn)
    {
        if (recognition is null) return;
        if (recognition.Timing is { } timing)
            decodeSpeed = ((decodeSpeed?.AudioSeconds ?? 0) * DecodeSpeedFade + (double)timing.Samples / Rate,
                (decodeSpeed?.Seconds ?? 0) * DecodeSpeedFade + timing.Seconds);
        if (turn != turnNumber) return;
        if (turnStart is { } start && analysedUntil > start)
        {
            // Decodes can finish out of order, so the anchors stay in sample order.
            var at = anchors.FindIndex(a => a.Sample > analysedUntil);
            anchors.Insert(at < 0 ? anchors.Count : at, (analysedUntil, recognition.Text.Text));
        }
        DeliverTranscript(recognition.Text, analysedUntil, analysed);
    }

    /// The turn ended (a commit, or speech after one): its re-decodes can't help the next, so they stop, a decode under way included
    /// (`ParakeetTdtTranscriber`).
    private void EndTurnDecodes()
    {
        turnNumber++;
        turnDecodes.Cancel();
        turnDecodes = new CancellationTokenSource();
    }

    private void DeliverScore(double? score, int analysed)
    {
        // A pause that has since ended (resume, commit) gets no score or transcript.
        if (analysed != generation || pauseSample is not { } pause) return;
        pauseScore = score;
        scoreDelivered = true;
        scoredWithEndOfUtterance = EndOfUtteranceCountsForPause;
        emit(new SpeechInputEvent.TurnScore(FusedScore(), clock.TimeOfSample(pause)));
        if (heldTranscript is { } held)
        {
            heldTranscript = null;
            DeliverTranscript(held.Turn, held.AnalysedUntil, analysed);
        }
    }

    private void DeliverTranscript(RecognizedTurn? recognized, int analysedUntil, int analysed)
    {
        if (analysed != generation || turnStart is not { } start || pauseSample is not { } pause) return;
        if (!scoreDelivered)
        {
            heldTranscript = (analysedUntil, recognized);
            return;
        }
        if (recognized is null) return;
        emit(new SpeechInputEvent.Evidence(Evidence(recognized.Confidence)));
        emit(new SpeechInputEvent.Transcript(recognized.Text, clock.TimeOfSample(Math.Max(start, turnSpeechStart)), clock.TimeOfSample(pause)));
    }

    // Evidence

    /// How voice-like the turn's speech so far was. Silero windows count where at least ~70 ms of them overlaps speech (the amount that
    /// makes Silero score a window of speech high), so the windows half-past a short word don't dilute it.
    private SpeechEvidence Evidence(float? confidence)
    {
        var spans = stretches.Select(s => (s.Start, End: s.End ?? pauseSample ?? Total)).ToList();
        var speech = spans.Sum(s => Math.Max(0, s.End - s.Start));
        var overlapNeeded = Samples(0.07);
        var windows = recentWindows.Where(w => spans.Any(s => Math.Min(w.End, s.End) - Math.Max(w.Start, s.Start) >= overlapNeeded)).ToList();
        var threshold = tracker.CurrentSpeechThreshold;
        var high = windows.Count(w => w.Probability >= threshold);
        // A stretch of speech D long is in ≥ 70 ms of the windows ending from 70 ms after it starts to (window − 70 ms) after it stops:
        // n = (D + window − 140 ms) / hop + 1 of them score high, so D ≈ (n − 1)·hop − window + 140 ms.
        var voiced = Math.Max(0, (double)((high - 1) * windowHop - models.Voice.WindowSamples + 2 * overlapNeeded));
        var frames = recentFrames.Where(f => spans.Any(s => f.End > s.Start && f.End <= s.End + tracker.FrameLength)).ToList();
        return new SpeechEvidence(
            speech / (double)Rate, voiced / Rate,
            windows.Count == 0 ? 0 : windows.Max(w => w.Probability),
            windows.Count == 0 ? 0 : windows.Sum(w => w.Probability) / windows.Count,
            frames.Count == 0 ? 0 : frames.Max(f => f.AboveFloor),
            confidence, models.Streaming is null || CurrentStreamingText.Length > 0 || lastPartial.Length > 0);
    }

    // Room measurement

    private void MeasureRoom(float energy, int end)
    {
        if (config.RoomMeasurement is not { } room || end - tracker.FrameLength < Samples(room.SettleSeconds)) return;
        roomFrames.Add(energy);
        if ((double)(roomFrames.Count * tracker.FrameLength) / Rate >= room.Seconds) FinishRoomMeasurement(false);
    }

    /// Stops measuring: speech heard (or the room too briefly heard) leaves the defaults; otherwise the gate starts from the room's floor
    /// with a margin above its own spread.
    private void FinishRoomMeasurement(bool speechHeard)
    {
        if (roomDone || config.RoomMeasurement is not { } room) return;
        roomDone = true;
        var sorted = roomFrames.Order().ToList();
        var measured = (double)(sorted.Count * tracker.FrameLength) / Rate;
        float Percentile(double p) => sorted.Count == 0 ? -100 : sorted[Math.Min(sorted.Count - 1, (int)Math.Round((sorted.Count - 1) * p, MidpointRounding.AwayFromZero))];
        var floor = Percentile(0.10);
        var noise = Percentile(0.95);
        var outcome = speechHeard ? RoomMeasurement.OutcomeType.SpeechHeard
            : measured < room.MinimumSeconds ? RoomMeasurement.OutcomeType.TooShort : RoomMeasurement.OutcomeType.Measured;
        if (outcome == RoomMeasurement.OutcomeType.Measured)
        {
            var baseMargin = config.VoiceActivity.MarginDB;
            var margin = Math.Min(Math.Max(baseMargin, noise - floor + room.HeadroomDB), Math.Max(baseMargin, room.MaximumMarginDB));
            tracker.Calibrate(floor, margin);
        }
        emit(new SpeechInputEvent.RoomMeasured(new RoomMeasurement(
            outcome, measured, floor, noise, roomPeakVoice, tracker.MarginDB, tracker.ThresholdDB)));
        roomFrames = [];
    }

    /// The flag counts only if it was raised after the speech stopped; a flag left over from an earlier gap in the same segment says
    /// nothing about this pause.
    private bool EndOfUtteranceCountsForPause => pauseSample is { } pause && endOfUtteranceAt is { } flagged && flagged >= pause;

    /// End-of-utterance arrived after the pause's score went out: send the raised score.
    private void RescoreForEndOfUtterance()
    {
        if (pauseSample is not { } pause || tracker.State != VoiceActivityTracker.StateType.Paused || !scoreDelivered
            || scoredWithEndOfUtterance || !EndOfUtteranceCountsForPause) return;
        scoredWithEndOfUtterance = true;
        emit(new SpeechInputEvent.TurnScore(FusedScore(), clock.TimeOfSample(pause)));
    }

    private double FusedScore()
    {
        var baseScore = pauseScore ?? config.FallbackTurnScore;
        return EndOfUtteranceCountsForPause ? baseScore + (1 - baseScore) * config.EndOfUtteranceWeight : baseScore;
    }

    // Commit

    private async Task Commit()
    {
        turnEnded = false;
        generation++;
        EndTurnDecodes();
        tracker.CommitTurn();
        anchors.Clear();
        pauseSample = null;
        if (tracker.State == VoiceActivityTracker.StateType.Speaking)
        {
            // The candidate is mid-speech: that stretch opens the new turn.
            turnSpeechStart = stretchStart;
            turnStart = Math.Max(historyStart, stretchStart - Samples(config.PrerollSeconds));
            stretches = [(stretchStart, null)];
            emit(new SpeechInputEvent.SpeechStarted(clock.TimeOfSample(stretchStart)));
            await RestartStreaming(turnStart.Value, true).ConfigureAwait(false);
            await FeedStreaming(Total).ConfigureAwait(false);
        }
        else
        {
            turnStart = null;
            stretches = [];
            finishedSegments = [];
            segmentText = "";
            lastPartial = "";
            streamingActive = false;
            if (models.Streaming is { } streaming) await streaming.Reset().ConfigureAwait(false);
        }
    }

    // Helpers

    private int Samples(double seconds) => (int)Math.Round(seconds * Rate);

    private float EnergyDB(int end, int count) =>
        VoiceActivityTracker.EnergyDB(CollectionsMarshal.AsSpan(history).Slice(end - count - historyStart, count));

    private void Meter(float energyDB, int sample)
    {
        levelPeakDB = Math.Max(levelPeakDB, energyDB);
        if (sample < nextLevelAt) return;
        nextLevelAt = Math.Max(nextLevelAt + Samples(config.LevelIntervalSeconds), sample);
        // −60…−10 dBFS onto 0…1: speech into a laptop mic sits around −35…−20.
        emit(new SpeechInputEvent.Level(Math.Min(1, Math.Max(0, (levelPeakDB + 60) / 50))));
        levelPeakDB = -100;
    }

    private void TrimHistory()
    {
        // Evidence looks back over the turn (and a second before it, for the windows that confirmed its onset).
        var keepFrom = Math.Max(Math.Min(turnStart ?? Total, Total) - Rate, Total - Samples(30));
        if (recentWindows.Count > 0 && recentWindows[0].End < keepFrom - Rate * 5)
        {
            recentWindows.RemoveAll(w => w.End < keepFrom);
            recentFrames.RemoveAll(f => f.End < keepFrom);
        }
        if (turnStart is { } start && Total - start > Samples(config.MaxTurnSeconds))
        {
            turnStart = Total - Samples(config.MaxTurnSeconds);
            anchors.RemoveAll(a => a.Sample <= turnStart);
        }
        var keep = Total - Samples(config.PrerollSeconds + 2);
        keep = Math.Min(keep, Math.Min(nextWindowEnd - models.Voice.WindowSamples, nextFrameEnd - tracker.FrameLength));
        if (turnStart is not null) keep = Math.Min(keep, Math.Min(DecodeStart(Total).Sample, Total - SmartTurnDetector.WindowSamples));
        if (streamingActive) keep = Math.Min(keep, streamingFedUntil);
        var drop = keep - historyStart;
        // Trim in large steps; removing from the front of a list is O(n).
        if (drop <= Rate * 5) return;
        history.RemoveRange(0, drop);
        historyStart += drop;
    }

    private readonly Lock reportGate = new();

    private void Report(string message)
    {
        bool isNew;
        lock (reportGate) isNew = reportedProblems.Add(message);
        if (isNew) emit(new SpeechInputEvent.Problem(message));
    }

    /// One pause's analysis, runnable off the pipeline's loop.
    private sealed record AnalysisJob(
        float[] TurnAudio, float[] DecodeAudio, string Prefix, string StreamingText, ITurnEndModel? TurnEnd, ITurnTranscriber? Transcriber)
    {
        public async Task<double?> Score(Func<string, Task> report)
        {
            if (TurnEnd is null) return null;
            try { return await TurnEnd.Probability(TurnAudio).ConfigureAwait(false); }
            catch (Exception error)
            {
                await report($"Turn detection failed: {error.Message}").ConfigureAwait(false);
                return null;
            }
        }

        /// null when its turn ended first (`cancel`).
        public async Task<Recognition?> Recognized(Func<string, Task> report, CancellationToken cancel)
        {
            if (Transcriber is null) return new Recognition(new RecognizedTurn(StreamingText, null), null);
            if (cancel.IsCancellationRequested) return null;
            var started = Stopwatch.GetTimestamp();
            try
            {
                var decoded = await Transcriber.Recognize(DecodeAudio, cancel).ConfigureAwait(false);
                return new Recognition(new RecognizedTurn(string.Join(" ", new[] { Prefix, decoded.Text }.Where(s => s.Length > 0)), decoded.Confidence),
                    (DecodeAudio.Length, Stopwatch.GetElapsedTime(started).TotalSeconds));
            }
            catch (Exception error)
            {
                if (cancel.IsCancellationRequested) return null;
                await report($"Transcription failed: {error.Message}").ConfigureAwait(false);
                return new Recognition(new RecognizedTurn(StreamingText, null), null);
            }
        }
    }
}
