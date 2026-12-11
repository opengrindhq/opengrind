using OpenGrind.Core;

namespace OpenGrind.Speech;

/// The interviewer's mouth: sentence chunks in, audio out through `AudioIO`'s player, with `PlaybackEvent`s that say when the line was
/// heard and how much of it. The Mac's `LocalSpeechOutput`.
///
/// - Each chunk is played from the phrase cache if it's there, otherwise synthesised with the engine and scheduled piece by piece as
///   audio arrives.
/// - Lines play one after another; `Speak` returns as soon as the line is queued.
/// - Audio is stretched to the pace and scheduled only `AheadSeconds` ahead of the speaker, so a new pace (`SetPace`) is heard within
///   that, mid-sentence, as in a video player. Only the monitor's own thread, at high priority, stretches and schedules once a line has
///   begun: on a busy PC a thread-pool tick ran 0.2 s late and a preempted producer held the lock for 0.6 s, and the speaker ran dry.
/// - A sentence's first audio waits until its cushion is enough: what is already scheduled ahead of it and the sound already made must
///   outlast the longest wait between its pieces, plus what the speaker would gain on the engine over the rest of it at the pace
///   (`SynthesisSpeed`). A fast PC starts at once. A slow one starts a line a little later rather than break up inside it, and one that
///   makes speech more slowly than the pace plays each sentence once it is all made: pauses between sentences, never breaks inside one.
/// - Every buffer is scheduled at an explicit sample time (`PlaybackTimeline`), so the player's position says exactly which chunk and
///   which part of it is coming out of the speaker. A 20 ms monitor turns that into `Started` (first audible sample), `Progress` (heard
///   text, word by word) and `Finished`.
/// - `Stop` reports what was heard first (the engine is waiting on it to answer a barge-in), then fades the player out over 50 ms.
/// - A sentence the engine fails to synthesise is spoken again, whole, by the fallback voice. A line ends `Completed` only if every
///   sentence made a sound; otherwise its heard text is what actually played.
public sealed class LocalSpeechOutput : ISpeechOutput, IDisposable
{
    public sealed record Configuration
    {
        public double FadeSeconds { get; init; } = 0.05;
        /// How often playback position is checked.
        public double TickSeconds { get; init; } = 0.02;
        /// Scheduling margin past the render position.
        public double LeadSeconds { get; init; } = 0.03;
        /// How far ahead of the render position audio is stretched and scheduled: how soon a new pace is heard. The rest waits as the
        /// engine made it. Ten ticks: a late tick never runs the player dry.
        public double AheadSeconds { get; init; } = 0.3;
        /// Keep live-synthesised sentences in the memory cache (the talker repeats itself).
        public bool CacheLiveSentences { get; init; } = true;
        /// Silence kept before the first sound of a line. At the start of a line all of an engine's padding is latency.
        public double LineLeadIn { get; init; } = 0.03;
        /// Silence kept before the first sound of each later sentence: a natural gap, not a stall.
        public double SentenceLeadIn { get; init; } = 0.15;
        /// The pace speech starts at, as a multiple of the engine's own: 0.85 is slower (`SetPace` changes it mid-sentence). The pitch stays (`TimeStretcher`, on every engine's
        /// audio and on cached phrases alike), and heard text, the level meter and barge-in follow the stretched audio, since that is what
        /// is scheduled.
        public double SpeakingRate { get; init; } = 1.0;
        /// Extra silence before each later sentence of a line, on top of `SentenceLeadIn`: a gap on the timeline, so a pause in a lesson
        /// is a real pause.
        public double SentencePause { get; init; } = 0.0;
        /// A line whose audio is waiting while the player's position hasn't moved for this long is ended: the device isn't rendering.
        public double StallSeconds { get; init; } = 1.0;
        /// The longest wait between a sentence's pieces, before any sentence has measured it: a generous guess, so a session's first line
        /// on a slow PC doesn't break before its own pieces say how fast they come.
        public double FirstWaitGuess { get; init; } = 0.15;
        /// Whether a sentence waits for its cushion. Off only to measure what the cushion saves.
        public bool Cushioned { get; init; } = true;
    }

    /// Where the voice's own log lines go: the app's log. Nothing by default.
    public static Action<string>? Diagnostics { get; set; }

    private sealed class ChunkState(string text)
    {
        public string Text { get; } = text;
        /// Silence received before the chunk's first sound, held back until we know how much to keep; null once the sound has started.
        public List<float>? Leading { get; set; } = [];
        public int Samples { get; set; }
        public int? SpeechStart { get; set; }
        public int SpeechEnd { get; set; }
        /// Every sample of the sentence is scheduled: synthesis finished and nothing waits.
        public bool Complete { get; set; }
        /// Synthesis finished, the fallback's too if it spoke.
        public bool Synthesized { get; set; }
        /// Synthesis failed, the fallback's too.
        public bool Failed { get; set; }
        /// The engine's audio at `SourceRate`; what is before `Taken` is stretched and scheduled, the rest waits.
        public List<float> Waiting { get; set; } = [];
        public int Taken { get; set; }
        public bool HasWaiting => Taken < Waiting.Count;
        public double? SourceRate { get; set; }
        /// Null while the sentence plays at the engine's own pace; made, changeable, the first time it doesn't.
        public TimeStretcher? Stretcher { get; set; }
        public StreamingResampler? Resampler { get; set; }
        /// The engine's pieces as they arrived (its own voice only, not the fallback's or the cache's): how fast it makes them now.
        public List<SynthesisSpeed.Arrival> Arrivals { get; } = [];
        /// When the first audio came, and whether the cushion has let the sentence start.
        public double? FirstAudioAt { get; set; }
        public bool Opened { get; set; }
        /// Where the sound starts in `Waiting`, once there is one.
        public int? Onset { get; set; }
    }

    private sealed class Line(Guid id, int epoch, double openedAt, PlaybackTimeline timeline)
    {
        public Guid Id { get; } = id;
        public int Epoch { get; } = epoch;
        public double OpenedAt { get; } = openedAt;
        public PlaybackTimeline Timeline { get; } = timeline;
        public List<ChunkState> Chunks { get; } = [];
        public bool TextDone { get; set; }
        public bool Started { get; set; }
        public string LastProgress { get; set; } = "";
        public CancellationTokenSource Producer { get; } = new();
        /// What went wrong for the speaker: silences inside a sentence where the voice ran dry, and sentences that started later than
        /// their pause; and how long the line's first sound waited for its cushion. Logged when the line ends.
        public List<double> Breaks { get; } = [];
        public List<double> LateStarts { get; } = [];
        public double Held { get; set; }
    }

    private abstract record Synthesis
    {
        public sealed record Spoke(float[] Samples) : Synthesis;
        public sealed record SpokeByFallback : Synthesis;
        public sealed record Cancelled : Synthesis;
        public sealed record Failed(Exception Error) : Synthesis;
    }

    private readonly EventStream<PlaybackEvent> stream = new();
    public IAsyncEnumerable<PlaybackEvent> Events => stream.Stream;
    private readonly AudioIO audio;
    private readonly ISpeechEngine engine;
    private readonly ISpeechEngine? fallback;
    private readonly PhraseCache cache;
    private readonly IInterviewClock clock;
    private readonly Configuration config;
    /// How fast the engine makes speech on this PC: the stack's, kept across sessions.
    private readonly SynthesisSpeed speed;
    /// The pace audio is stretched to as it is scheduled: the configuration's, until `SetPace`. Under the lock.
    private (double Rate, double Pause) pace;
    private readonly Lock gate = new();

    private readonly List<(Guid Id, IAsyncEnumerable<string> Chunks)> pending = [];
    private Line? current;
    private bool monitorRunning;
    private bool stopping;
    private (int Epoch, long Sample) lastEnd = (-1, 0);
    private (long? Position, double MovedAt) render = (null, 0);
    private readonly HashSet<string> reportedFailures = [];

    /// `fallback`: the voice for a sentence `engine` fails on, the system voice by default (it needs no download and doesn't throw).
    /// `speed`: how fast this PC makes speech, kept by the caller across sessions; a fresh one learns from nothing.
    public LocalSpeechOutput(AudioIO audio, ISpeechEngine engine, PhraseCache cache, IInterviewClock clock, Configuration? configuration = null,
        ISpeechEngine? fallback = null, SynthesisSpeed? speed = null)
    {
        this.audio = audio;
        this.engine = engine;
        this.fallback = fallback is { } f && f.EngineID == engine.EngineID ? null : fallback;
        this.cache = cache;
        this.clock = clock;
        config = configuration ?? new Configuration();
        this.speed = speed ?? new SynthesisSpeed();
        pace = (config.SpeakingRate, config.SentencePause);
    }

    public void Dispose() => stream.Finish();

    // ISpeechOutput

    public async Task Prepare(List<string> phrases)
    {
        try { await engine.Prepare().ConfigureAwait(false); }
        catch { return; }
        await cache.Prepare(phrases, engine).ConfigureAwait(false);
    }

    public Task Speak(Guid id, IAsyncEnumerable<string> chunks)
    {
        lock (gate) pending.Add((id, chunks));
        StartNextLine();
        return Task.CompletedTask;
    }

    /// The pace from the audio not yet scheduled on: heard within `AheadSeconds`, mid-sentence. What is already scheduled plays as it
    /// is. The pause is the next one between sentences.
    public Task SetPace(double rate, double sentencePause)
    {
        if (rate > 0) lock (gate) pace = (rate, Math.Max(0, sentencePause));
        return Task.CompletedTask;
    }

    /// Stops the current line (`id` null or the current line's id) and, for null, discards queued lines too: after a barge-in nothing the
    /// interviewer had lined up should still play. A queued line's id removes just that line.
    public async Task Stop(Guid? id)
    {
        Line line;
        lock (gate)
        {
            if (id is { } given && given != current?.Id)
            {
                var index = pending.FindIndex(p => p.Id == given);
                if (index >= 0)
                {
                    pending.RemoveAt(index);
                    stream.Yield(new PlaybackEvent.Finished(given, "", false, clock.Now));
                }
                return;
            }
            if (id is null)
            {
                foreach (var queued in pending) stream.Yield(new PlaybackEvent.Finished(queued.Id, "", false, clock.Now));
                pending.Clear();
            }
            if (current is not { } active) return;
            line = active;
            line.Producer.Cancel();
            current = null;
            // Half the fade is roughly audible; count the words that land in it.
            var position = PlayedPosition() + (long)(config.FadeSeconds / 2 * Rate);
            stream.Yield(new PlaybackEvent.Finished(line.Id, HeardTextOf(line, position), false, clock.Now));
            LogBreaks(line);
            stopping = true;
        }
        var epoch = await audio.StopPlayback(config.FadeSeconds).ConfigureAwait(false);
        lock (gate)
        {
            lastEnd = (epoch, 0);
            stopping = false;
        }
        StartNextLine();
    }

    // Lines

    private double Rate => audio.Config.PlaybackSampleRate;

    private void StartNextLine()
    {
        Line line;
        IAsyncEnumerable<string> chunks;
        bool startMonitor;
        lock (gate)
        {
            if (current is not null || stopping || pending.Count == 0) return;
            var next = pending[0];
            pending.RemoveAt(0);
            var epoch = audio.PlaybackEpoch;
            var after = lastEnd.Epoch == epoch ? lastEnd.Sample : 0;
            line = current = new Line(next.Id, epoch, clock.Now, new PlaybackTimeline(after));
            chunks = next.Chunks;
            startMonitor = !monitorRunning;
            monitorRunning = true;
        }
        if (startMonitor) new Thread(MonitorLoop) { Name = "OpenGrind voice", IsBackground = true, Priority = ThreadPriority.Highest }.Start();
        _ = Task.Run(() => Produce(line, chunks));
    }

    private bool IsCurrent(Line line) => ReferenceEquals(current, line);

    private async Task Produce(Line line, IAsyncEnumerable<string> chunks)
    {
        // A short sentence the engine would say badly waits for the next one and is said with it. One already in the phrase cache plays
        // alone: its audio is ready, and waiting would only make the line start later.
        string? held = null;
        try
        {
            await foreach (var text in chunks.WithCancellation(line.Producer.Token).ConfigureAwait(false))
            {
                lock (gate) if (!IsCurrent(line)) return;
                var clean = PhraseCache.Normalize(text);
                if (clean.Length == 0) continue;
                var joined = held is null ? clean : $"{held} {clean}";
                held = null;
                if (WordCount(joined) < engine.ShortestSentenceWords && !cache.Contains(joined, engine))
                {
                    held = joined;
                    continue;
                }
                await SpeakChunk(joined, line).ConfigureAwait(false);
            }
            lock (gate) if (!IsCurrent(line)) return;
            if (held is not null) await SpeakChunk(held, line).ConfigureAwait(false);
        }
        catch (OperationCanceledException) { return; }
        lock (gate)
        {
            if (IsCurrent(line)) line.TextDone = true;
        }
    }

    private static int WordCount(string text) => text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries).Length;

    private async Task SpeakChunk(string text, Line line)
    {
        int index;
        lock (gate)
        {
            if (!IsCurrent(line)) return;
            line.Chunks.Add(new ChunkState(text));
            index = line.Chunks.Count - 1;
        }
        if (cache.Audio(text, engine) is { } cached)
        {
            Schedule(cached.Samples, cached.SampleRate, index, line);
            FinishChunk(index, line);
            return;
        }
        var outcome = await Synthesize(text, engine, index, line).ConfigureAwait(false);
        if (outcome is Synthesis.Failed failed)
        {
            if (fallback is not null)
            {
                // The whole sentence again: if the engine failed partway, a few repeated words are better than a sentence that stops, or
                // one the transcript says was said.
                lock (gate)
                {
                    if (IsCurrent(line))
                    {
                        Drain(index, line);
                        line.Chunks[index].Opened = true;
                        line.Chunks[index].SourceRate = null;
                        line.Chunks[index].Stretcher = null;
                        line.Chunks[index].Resampler = null;
                    }
                }
                Report("The interviewer's voice failed on a sentence, so the system voice said it.");
                outcome = await Synthesize(text, fallback, index, line).ConfigureAwait(false);
                if (outcome is Synthesis.Spoke) outcome = new Synthesis.SpokeByFallback();
            }
            else outcome = failed;
        }
        switch (outcome)
        {
            case Synthesis.Cancelled:
                return;
            case Synthesis.Failed:
                lock (gate)
                {
                    if (!IsCurrent(line)) return;
                    line.Chunks[index].Failed = true;
                }
                Report("The interviewer's voice failed, and a sentence couldn't be spoken.");
                FinishChunk(index, line);
                break;
            case Synthesis.SpokeByFallback:
                FinishChunk(index, line);
                break;
            case Synthesis.Spoke spoke:
                FinishChunk(index, line);
                LearnSpeed(index, text, line);
                bool stillCurrent;
                lock (gate) stillCurrent = IsCurrent(line);
                if (config.CacheLiveSentences && spoke.Samples.Length > 0 && stillCurrent)
                    cache.Store(new TtsAudio(spoke.Samples, engine.SampleRate), text, engine, persist: false);
                break;
        }
    }

    /// Schedules `tts`'s audio for the sentence as it arrives.
    private async Task<Synthesis> Synthesize(string text, ISpeechEngine tts, int index, Line line)
    {
        var collected = new List<float>();
        try
        {
            await foreach (var piece in tts.Synthesize(text, line.Producer.Token).ConfigureAwait(false))
            {
                lock (gate)
                {
                    if (!IsCurrent(line)) return new Synthesis.Cancelled();
                    if (tts.EngineID == engine.EngineID && piece.Length > 0)
                        line.Chunks[index].Arrivals.Add(new SynthesisSpeed.Arrival(clock.Now, piece.Length / tts.SampleRate));
                }
                Schedule(piece, tts.SampleRate, index, line);
                if (config.CacheLiveSentences) collected.AddRange(piece);
            }
        }
        catch (OperationCanceledException) { return new Synthesis.Cancelled(); }
        catch (Exception error)
        {
            lock (gate) if (!IsCurrent(line)) return new Synthesis.Cancelled();
            return new Synthesis.Failed(error);
        }
        lock (gate) if (!IsCurrent(line)) return new Synthesis.Cancelled();
        return new Synthesis.Spoke([.. collected]);
    }

    /// Folds a sentence the engine made into what this PC's speed is known to be, and says once when the voice is made more slowly
    /// than it plays: the pauses between sentences then are the voice catching up.
    private void LearnSpeed(int index, string text, Line line)
    {
        bool tooSlow;
        lock (gate)
        {
            if (!IsCurrent(line)) return;
            speed.Record(engine.EngineID, [.. line.Chunks[index].Arrivals], text.Length);
            tooSlow = speed.EstimateFor(engine.EngineID).Rate is { } made && made < pace.Rate * 0.95;
        }
        if (tooSlow) Report(TooSlow);
    }

    internal const string TooSlow = "This computer makes the voice more slowly than it plays at this speed, so it pauses between sentences. "
        + "A slower speed plays without the pauses.";

    /// Once per kind of failure. Goes out as one of `AudioIO`'s problems, which the ears forward to the engine as a notice.
    private void Report(string message)
    {
        bool isNew;
        lock (gate) isNew = reportedFailures.Add(message);
        if (isNew) audio.ReportProblem(message);
    }

    /// Takes `tts`'s audio for the sentence: it waits, and the monitor's `Feed` schedules it as the speaker nears it. A line's first
    /// audio is scheduled at once, so the line starts without waiting for a tick.
    private void Schedule(float[] samples, double sourceRate, int index, Line line)
    {
        if (samples.Length == 0) return;
        lock (gate)
        {
            if (!IsCurrent(line)) return;
            var chunk = line.Chunks[index];
            chunk.FirstAudioAt ??= clock.Now;
            chunk.SourceRate = sourceRate;
            chunk.Waiting.AddRange(samples);
            if (line.Timeline.EndSample is null) Feed();
        }
    }

    /// Stretches and schedules waiting audio, sentence after sentence, until it reaches `AheadSeconds` past the render position; a
    /// sentence with nothing waiting and its synthesis done is closed. Runs on every tick, and for a line's first audio. Under the lock.
    private void Feed()
    {
        if (current is not { } line) return;
        var horizon = (audio.PlaybackSampleTime ?? 0) + (long)(config.AheadSeconds * Rate);
        while (line.Chunks.FindIndex(c => !c.Complete) is var index and >= 0)
        {
            var chunk = line.Chunks[index];
            if (!chunk.Opened)
            {
                if (config.Cushioned && !MayStart(index, line)) return;
                chunk.Opened = true;
                if (index == 0 && chunk.FirstAudioAt is { } first) line.Held = clock.Now - first;
            }
            while (chunk.HasWaiting && line.Timeline.NextFree < horizon)
            {
                // 20 ms of the engine's audio at a time: the pace is read for each piece.
                var end = Math.Min(chunk.Waiting.Count, chunk.Taken + Math.Max(1, (int)((chunk.SourceRate ?? Rate) * 0.02)));
                var piece = chunk.Waiting.GetRange(chunk.Taken, end - chunk.Taken).ToArray();
                chunk.Taken = end;
                Convert(piece, index, line);
            }
            if (chunk.HasWaiting || !chunk.Synthesized) return;
            chunk.Waiting = [];
            chunk.Taken = 0;
            FlushConversion(index, line);
            chunk.Complete = true;
        }
    }

    /// Whether a sentence's first audio may be scheduled: once it is all made, or once its cushion (what is scheduled ahead of it, its
    /// lead-in and pause, and the sound already made, at the pace) covers the longest wait between pieces plus what the speaker would gain
    /// on the engine over the rest of the sentence. A tick's lateness and the scheduling lead are added on top. Under the lock.
    private bool MayStart(int index, Line line)
    {
        var chunk = line.Chunks[index];
        if (chunk.Synthesized) return true;
        if (chunk.SourceRate is not { } sourceRate || chunk.Waiting.Count == 0) return false;
        chunk.Onset ??= SpeechTrimmer.SpeechSpan(System.Runtime.InteropServices.CollectionsMarshal.AsSpan(chunk.Waiting), sourceRate)?.Start;
        // Still silence: nothing to play yet, and how much of it is kept is decided when the sound starts.
        if (chunk.Onset is not { } onset) return false;
        var estimate = CushionEstimate(chunk);
        var timeline = line.Timeline;
        var cushion = Math.Max(0, timeline.NextFree - (audio.PlaybackSampleTime ?? 0)) / Rate;
        cushion += index == 0 ? config.LineLeadIn : config.SentenceLeadIn;
        if (index > 0 && timeline.EndSample is not null) cushion += pace.Pause;
        cushion += (chunk.Waiting.Count - onset) / sourceRate / pace.Rate;
        var made = chunk.Waiting.Count / sourceRate;
        var left = Math.Max(0, chunk.Text.Length * estimate.SecondsPerCharacter * 1.1 - made);
        var falling = estimate.Rate is { } r ? Math.Max(0, left * (1 / r - 1 / pace.Rate)) : 0;
        var needed = (estimate.LongestWait ?? config.FirstWaitGuess) + config.LeadSeconds + 2 * config.TickSeconds + falling;
        return cushion >= needed;
    }

    /// What this PC's speed is known to be, made more careful by what the sentence's own pieces say: a PC that is busy now makes speech
    /// more slowly than it did.
    private SynthesisSpeed.Estimate CushionEstimate(ChunkState chunk)
    {
        var estimate = speed.EstimateFor(engine.EngineID);
        if (SynthesisSpeed.RateOf(chunk.Arrivals) is { } live) estimate.Rate = Math.Min(estimate.Rate ?? live, live);
        if (SynthesisSpeed.LongestWaitOf(chunk.Arrivals) is { } wait) estimate.LongestWait = Math.Max(estimate.LongestWait ?? wait, wait);
        return estimate;
    }

    /// Schedules all of a sentence's waiting audio now, at the pace now: before another voice says it again. Under the lock.
    private void Drain(int index, Line line)
    {
        var chunk = line.Chunks[index];
        Convert(chunk.Waiting.GetRange(chunk.Taken, chunk.Waiting.Count - chunk.Taken).ToArray(), index, line);
        chunk.Waiting = [];
        chunk.Taken = 0;
        FlushConversion(index, line);
    }

    /// Stretches a piece of the engine's audio to the pace and schedules it. Under the lock.
    private void Convert(float[] samples, int index, Line line)
    {
        var chunk = line.Chunks[index];
        if (samples.Length == 0 || chunk.SourceRate is not { } sourceRate) return;
        var converted = samples;
        // Stretched at the engine's rate (fewer samples to search), then resampled for the player. A sentence at the engine's own pace
        // passes through until the pace changes; from then its stretcher follows every change.
        if (chunk.Stretcher is { } stretcher) stretcher.SetSpeed(pace.Rate);
        else if (pace.Rate != 1) chunk.Stretcher = new TimeStretcher(pace.Rate, sourceRate, changeable: true);
        if (chunk.Stretcher is { } active) converted = active.Process(converted);
        if (sourceRate != Rate)
        {
            chunk.Resampler ??= new StreamingResampler(sourceRate, Rate);
            converted = chunk.Resampler.Process(converted);
        }
        ScheduleConverted(converted, index, line);
    }

    /// Schedules what the chunk's stretcher and resampler still hold, in that order. Under the lock.
    private void FlushConversion(int index, Line line)
    {
        var chunk = line.Chunks[index];
        var tail = chunk.Stretcher?.Flush() ?? [];
        if (chunk.Resampler is { } resampler) tail = [.. resampler.Process(tail), .. resampler.Flush()];
        ScheduleConverted(tail, index, line);
    }

    /// Under the lock.
    private void ScheduleConverted(float[] incoming, int index, Line line)
    {
        if (incoming.Length == 0 || !IsCurrent(line)) return;
        var chunk = line.Chunks[index];
        var samples = incoming;
        if (chunk.Leading is { } leading)
        {
            var keep = (int)((index == 0 ? config.LineLeadIn : config.SentenceLeadIn) * Rate);
            var combined = new float[leading.Count + samples.Length];
            leading.CopyTo(combined);
            samples.CopyTo(combined, leading.Count);
            if (SpeechTrimmer.SpeechSpan(combined, Rate) is not { } span)
            {
                // Still silent: hold at most what we'd keep.
                chunk.Leading = [.. combined.Skip(Math.Max(0, combined.Length - keep))];
                return;
            }
            chunk.Leading = null;
            samples = combined[Math.Max(0, span.Start - keep)..];
        }
        var offset = chunk.Samples;
        if (SpeechTrimmer.SpeechSpan(samples, Rate) is { } found)
        {
            chunk.SpeechStart ??= offset + found.Start;
            chunk.SpeechEnd = offset + found.End;
        }
        chunk.Samples += samples.Length;
        var gap = index == 0 ? 0 : (long)(pace.Pause * Rate);
        // Where it goes if the voice kept up: right after what is scheduled, or after the pause for a sentence's first audio.
        long? planned = line.Timeline.EndSample is null ? null : line.Timeline.NextFree + (offset == 0 ? gap : 0);
        var start = line.Timeline.Reserve(samples.Length, index, audio.PlaybackSampleTime ?? 0, (long)(config.LeadSeconds * Rate), gap: gap);
        if (planned is { } due && start > due)
        {
            var late = (start - due) / Rate;
            if (offset == 0) line.LateStarts.Add(late); else line.Breaks.Add(late);
        }
        audio.Schedule(samples, start);
    }

    private void FinishChunk(int index, Line line)
    {
        lock (gate)
        {
            if (!IsCurrent(line)) return;
            line.Chunks[index].Synthesized = true;
        }
    }

    // Monitoring

    /// On its own thread: a pool thread waits behind whatever else is busy.
    private void MonitorLoop()
    {
        while (true)
        {
            lock (gate)
            {
                Tick();
                if (current is null && pending.Count == 0 && !stopping)
                {
                    monitorRunning = false;
                    return;
                }
            }
            Thread.Sleep(TimeSpan.FromSeconds(config.TickSeconds));
        }
    }

    /// Under the lock.
    private long PlayedPosition() => (audio.PlaybackSampleTime ?? 0) - audio.PlaybackLatencySamples;

    /// Under the lock.
    private void Tick()
    {
        Feed();
        if (current is not { } line) return;
        var rendered = audio.PlaybackSampleTime;
        if (rendered != render.Position) render = (rendered, clock.Now);
        var position = (rendered ?? 0) - audio.PlaybackLatencySamples;

        if (audio.PlaybackEpoch != line.Epoch)
        {
            // The device changed under us and the player restarted; what was scheduled is gone.
            line.Producer.Cancel();
            current = null;
            stream.Yield(new PlaybackEvent.Finished(line.Id, line.LastProgress, false, clock.Now));
            LogBreaks(line);
            lastEnd = (audio.PlaybackEpoch, 0);
            _ = Task.Run(StartNextLine);
            return;
        }

        if (!line.Started && AudibleStart(line) is { } audible && position >= audible)
        {
            line.Started = true;
            stream.Yield(new PlaybackEvent.Started(line.Id, clock.Now - (position - audible) / Rate));
        }
        if (line.Started)
        {
            var heard = HeardTextOf(line, position);
            if (heard != line.LastProgress)
            {
                line.LastProgress = heard;
                stream.Yield(new PlaybackEvent.Progress(line.Id, heard, clock.Now));
            }
        }
        // Every sentence made; scheduled too, but for what waits on a player that isn't moving.
        var synthesised = line.TextDone && line.Chunks.All(c => c.Synthesized);
        var scheduled = synthesised && line.Chunks.All(c => c.Complete);
        // Audio is waiting but the player hasn't moved: the device isn't rendering. The line is on screen, so it counts as delivered;
        // reported unheard, it would drop out of the transcript and the talker's history, and so would every line after it.
        var stalled = line.Timeline.EndSample is not null && clock.Now - Math.Max(render.MovedAt, line.OpenedAt) > config.StallSeconds;
        if (synthesised && stalled || scheduled && position >= (line.Timeline.EndSample ?? long.MinValue))
        {
            current = null;
            lastEnd = (line.Epoch, line.Timeline.NextFree);
            // A sentence that made no sound wasn't heard, so neither was the whole line.
            var completed = stalled || line.Chunks.All(c => !c.Failed && c.SpeechStart is not null);
            var text = completed ? string.Join(" ", line.Chunks.Select(c => c.Text)) : HeardTextOf(line, position);
            stream.Yield(new PlaybackEvent.Finished(line.Id, text, completed, clock.Now));
            LogBreaks(line);
            _ = Task.Run(StartNextLine);
        }
    }

    /// One log line for a line the voice broke up in, or whose start waited for its cushion: what a report of a stutter needs.
    private void LogBreaks(Line line)
    {
        var breaks = line.Breaks.Where(b => b > 0.005).ToList();
        var late = line.LateStarts.Where(b => b > 0.005).ToList();
        if (Diagnostics is not { } write || breaks.Count == 0 && late.Count == 0 && line.Held <= 0.05) return;
        var made = speed.EstimateFor(engine.EngineID).Rate is { } r ? r.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture) : "unmeasured";
        write($"Voice line: {breaks.Count} breaks inside sentences ({Ms(breaks.Sum())} ms, longest {Ms(breaks.DefaultIfEmpty(0).Max())} ms), "
            + $"{late.Count} sentences late ({Ms(late.Sum())} ms), first sound held {Ms(line.Held)} ms; voice made at {made}x, speed {pace.Rate}x");
    }

    private static int Ms(double seconds) => (int)Math.Round(seconds * 1000);

    /// Where the line's first audible sample sits on the timeline: in the first sentence that has one.
    private static long? AudibleStart(Line line)
    {
        var index = line.Chunks.FindIndex(c => c.SpeechStart is not null);
        return index < 0 ? null : line.Timeline.PositionOf(line.Chunks[index].SpeechStart!.Value, index);
    }

    private string HeardTextOf(Line line, long position) =>
        HeardText.Estimate([.. line.Chunks.Select((chunk, index) => new HeardText.Chunk(
            chunk.Text, chunk.SpeechStart ?? 0, chunk.SpeechEnd, line.Timeline.Heard(index, position), chunk.Complete, Rate,
            chunk.SpeechStart is not null, chunk.Failed, pace.Rate))]);
}
