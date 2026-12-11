using System.Diagnostics;
using System.Text.Json;
using OpenGrind.Core;
using OpenGrind.Session;
using OpenGrind.Speech;
using static OpenGrind.Speech.Tests.Audio;

namespace OpenGrind.Speech.Tests;

/// The engines on the real model files: skipped, with the reason, where the files aren't. Never downloads. The
/// clips are the bench's (windows/tools/voice-bench/make-clips.py): 24 lines the Mac's speech bench speaks, in two system voices.
public class RealModelTests
{
    private static string? ClipsFolder()
    {
        var configured = Environment.GetEnvironmentVariable("OG_SPEECH_CLIPS");
        var folder = configured is { Length: > 0 } ? configured
            : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "VMs", "opengrind-win11", "voice-clips");
        return File.Exists(Path.Combine(folder, "clips.json")) ? folder : null;
    }

    private static string Clips() => ClipsFolder() ?? SkipClips();

    private static string SkipClips()
    {
        Assert.Skip("the bench's clips aren't on this machine (set OG_SPEECH_CLIPS to a folder made by windows/tools/voice-bench/make-clips.py)");
        return "";
    }

    private sealed record Clip(string File, string Id, string Text);

    private static List<Clip> Load(string voice)
    {
        var folder = Clips();
        using var document = JsonDocument.Parse(File.ReadAllText(Path.Combine(folder, "clips.json")));
        return document.RootElement.GetProperty("clips").EnumerateArray()
            .Where(c => c.GetProperty("voice").GetString() == voice)
            .Select(c => new Clip(Path.Combine(folder, c.GetProperty("file").GetString()!), c.GetProperty("id").GetString()!, c.GetProperty("text").GetString()!))
            .ToList();
    }

    private static float[] Read16k(string path)
    {
        var (samples, rate) = WavFile.Read(path);
        return StreamingResampler.Resample(samples, rate, 16_000);
    }

    private static string[] Words(string text) =>
        new string(text.ToLowerInvariant().Select(c => char.IsLetterOrDigit(c) || c == '\'' ? c : ' ').ToArray()).Split(' ', StringSplitOptions.RemoveEmptyEntries);

    private static (int Errors, int Length) Wer(string reference, string hypothesis)
    {
        var r = Words(reference);
        var h = Words(hypothesis);
        var d = new int[r.Length + 1, h.Length + 1];
        for (var i = 0; i <= r.Length; i++) d[i, 0] = i;
        for (var j = 0; j <= h.Length; j++) d[0, j] = j;
        for (var i = 1; i <= r.Length; i++)
            for (var j = 1; j <= h.Length; j++)
                d[i, j] = Math.Min(Math.Min(d[i - 1, j] + 1, d[i, j - 1] + 1), d[i - 1, j - 1] + (r[i - 1] == h[j - 1] ? 0 : 1));
        return (d[r.Length, h.Length], r.Length);
    }

    /// The Smart Turn fixture's synthetic input (`make_smart_turn_fixture.py`), regenerated sample for sample as the Mac's test does.
    private static float[] FixtureSignal()
    {
        const int n = 32_000;
        var duration = n / 16_000.0;
        ulong state = 12345;
        var output = new float[n];
        for (var i = 0; i < n; i++)
        {
            var t = i / 16_000.0;
            var envelope = Math.Min(1.0, t / 0.02) * Math.Min(1.0, (duration - t) / 0.02);
            var tone = 0.30 * Math.Sin(2 * Math.PI * 150 * t) + 0.20 * Math.Sin(2 * Math.PI * 450 * t + 0.3) + 0.10 * Math.Sin(2 * Math.PI * 1200 * t + 1.1)
                       + 0.05 * Math.Sin(2 * Math.PI * 2500 * t + 2.0) + 0.02 * Math.Sin(2 * Math.PI * 5000 * t);
            state = (state * 1_103_515_245 + 12345) % 2_147_483_648;
            var noise = (state / 2_147_483_648.0 - 0.5) * 0.02;
            output[i] = (float)(envelope * tone + noise);
        }
        return output;
    }

    [Fact]
    public void SmartTurnScoresTheMacsFixtureAsTheMacDoes()
    {
        using var detector = new SmartTurnDetector(Path.Combine(ModelsFolder.Require("smartturn", "smart-turn-v3.2-gpu.onnx"), "smart-turn-v3.2-gpu.onnx"));
        var probability = detector.Predict(FixtureSignal());
        // The fixture's score is ONNX Runtime's on the published file (0.3089932); Core ML matched it to 1e-7 on the Mac.
        Assert.True(Math.Abs(probability - 0.3089932) < 1e-4, $"{probability}");
    }

    [Fact]
    public void SmartTurnRefusesFeaturesOfTheWrongSize()
    {
        using var detector = new SmartTurnDetector(Path.Combine(ModelsFolder.Require("smartturn", "smart-turn-v3.2-gpu.onnx"), "smart-turn-v3.2-gpu.onnx"));
        Assert.Throws<InvalidOperationException>(() => detector.Run(new float[80 * 799]));
    }

    [Fact]
    public async Task SileroSeesSpeechInASpokenLineAndNothingInSilence()
    {
        var folder = ModelsFolder.Require("silero", "silero_vad.onnx");
        using var model = new SileroVoiceModel(Path.Combine(folder, "silero_vad.onnx"));
        var clip = Read16k(Load("samantha")[0].File);
        var silent = await model.Probability(new float[4096], 4096);
        Assert.True(silent < 0.2f, $"silence scored {silent}");
        // As the pipeline asks: a 256 ms window every 64 ms, each scoring only the 64 ms it adds.
        var scores = new List<float>();
        for (var end = 4096; end <= clip.Length; end += 1024) scores.Add(await model.Probability(clip[(end - 4096)..end], end));
        Assert.True(scores.Count(s => s > 0.7f) >= scores.Count / 2, $"speech scored {string.Join(" ", scores.Select(s => s.ToString("F2")))}");
        // A window that doesn't follow on starts the stream again, so silence after the speech still scores low.
        Assert.True(await model.Probability(new float[4096], 4096) < 0.2f);
    }

    [Fact]
    public async Task TheBatchRecogniserReadsTheBenchLinesBackAndSaysHowSureItIs()
    {
        var folder = ModelsFolder.Require("tdt", "encoder-model.int8.onnx");
        using var tdt = new ParakeetTdtTranscriber(folder);
        int errors = 0, length = 0;
        foreach (var clip in Load("samantha").Take(6))
        {
            var turn = await tdt.Recognize(Read16k(clip.File));
            var (e, n) = Wer(clip.Text, turn.Text);
            errors += e;
            length += n;
            Assert.NotNull(turn.Confidence);
            Assert.InRange(turn.Confidence!.Value, 0.3f, 1f);
        }
        Assert.True(errors / (double)length < 0.1, $"word error rate {errors}/{length}");
        // A "yes" shorter than the model's minimum is padded, not refused; silence has no words and no confidence.
        Assert.Null((await tdt.Recognize(new float[16_000])).Confidence);
        _ = await tdt.Recognize(new float[1_000]);
    }

    [Fact]
    public async Task TheStreamingRecogniserGivesPartialsAndTheEndOfTheUtterance()
    {
        var folder = ModelsFolder.Require("eou", "parakeet-eou-encoder.onnx");
        using var eou = new ParakeetEouTranscriber(folder);
        var clip = Load("samantha")[1];
        var audio = Concat(Read16k(clip.File), Silence(1.0));
        StreamingTranscript last = new("", false);
        var partials = new List<string>();
        // As the microphone delivers it: 10 ms blocks.
        for (var at = 0; at < audio.Length; at += 160)
        {
            last = await eou.Append(audio[at..Math.Min(audio.Length, at + 160)]);
            if (last.Text.Length > 0 && (partials.Count == 0 || partials[^1] != last.Text)) partials.Add(last.Text);
        }
        var (errors, length) = Wer(clip.Text, last.Text);
        Assert.True(errors / (double)length <= 0.35, $"heard “{last.Text}” for “{clip.Text}”");
        Assert.True(partials.Count >= 3);
        Assert.True(last.EndOfUtterance);
        await eou.Reset();
        Assert.Equal("", (await eou.Append([])).Text);
    }

    [Fact]
    public async Task PocketTtsSpeaksALineThatTheBatchRecogniserUnderstands()
    {
        var pocketFolder = ModelsFolder.Require("pocket", "flow_lm_main_int8.onnx");
        var tdtFolder = ModelsFolder.Require("tdt", "encoder-model.int8.onnx");
        if (!File.Exists(Path.Combine(pocketFolder, "mimi_encoder.onnx"))) Assert.Skip("the voice encoder isn't on this machine");
        var reference = Path.Combine(Clips(), "reference.wav");
        if (!File.Exists(reference)) Assert.Skip("the bench's reference recording isn't on this machine");

        var root = Path.Combine(Path.GetTempPath(), "og-pocket-" + Guid.NewGuid());
        try
        {
            var paths = new AudioPaths(root);
            var files = new ClonedVoiceFiles(paths);
            var id = Guid.NewGuid();
            Directory.CreateDirectory(paths.ClonedVoices);
            File.Copy(reference, files.Clip(id));
            using var tts = new PocketTts(pocketFolder, seed: 7);
            var engine = new PocketTtsEngine(tts, new PocketTtsEngine.Voice.Cloned(files.Clip(id)), paths);
            Assert.Equal(ClonedVoiceFiles.Pack, engine.WeightsID);
            Assert.StartsWith("clone-", engine.VoiceID);
            await engine.Prepare();
            // The embedding is kept, so the next time the encoder isn't needed.
            Assert.True(File.Exists(ClonedVoiceFiles.EmbeddingFile(files.Clip(id), paths)));

            var pieces = 0;
            var samples = new List<float>();
            await foreach (var piece in engine.Synthesize("Take your time, and tell me what you are thinking."))
            {
                pieces++;
                samples.AddRange(piece);
            }
            Assert.True(pieces >= 2, "audio arrives in pieces, not all at the end");
            Assert.InRange(samples.Count / 24_000.0, 1.5, 8);
            using var tdt = new ParakeetTdtTranscriber(tdtFolder);
            var heard = await tdt.Recognize(StreamingResampler.Resample([.. samples], 24_000, 16_000));
            var (errors, length) = Wer("Take your time, and tell me what you are thinking.", heard.Text);
            Assert.True(errors <= 2, $"spoken back as “{heard.Text}” ({errors} of {length} words wrong)");

            // A cancelled synthesis stops.
            using var cancel = new CancellationTokenSource();
            var count = 0;
            await Assert.ThrowsAnyAsync<OperationCanceledException>(async () =>
            {
                await foreach (var _ in engine.Synthesize("A long sentence that would take a while to say in full, so it is cut off part way through it.", cancel.Token))
                {
                    if (++count == 2) cancel.Cancel();
                }
            });
        }
        finally { try { Directory.Delete(root, true); } catch { } }
    }

    [Fact]
    public async Task EveryBuiltInVoiceFileOnDiskSpeaksALineThatTheBatchRecogniserUnderstands()
    {
        var pocketFolder = ModelsFolder.Require("pocket", "flow_lm_main_int8.onnx");
        var tdtFolder = ModelsFolder.Require("tdt", "encoder-model.int8.onnx");
        var voices = Directory.Exists(Path.Combine(pocketFolder, "voices")) ? Directory.GetFiles(Path.Combine(pocketFolder, "voices"), "*.safetensors") : [];
        if (voices.Length == 0) Assert.Skip("no built-in voice files are on this machine");

        var root = Path.Combine(Path.GetTempPath(), "og-pocket-" + Guid.NewGuid());
        try
        {
            using var tts = new PocketTts(pocketFolder, seed: 7);
            Assert.Equal(ClonedVoiceFiles.Pack, tts.Pack);
            using var tdt = new ParakeetTdtTranscriber(tdtFolder);
            foreach (var file in voices)
            {
                var name = Path.GetFileNameWithoutExtension(file);
                var engine = new PocketTtsEngine(tts, PocketTtsEngine.Named(name), new AudioPaths(root), Path.GetDirectoryName(pocketFolder));
                await engine.Prepare();
                var samples = new List<float>();
                await foreach (var piece in engine.Synthesize("Take your time, and tell me what you are thinking.")) samples.AddRange(piece);
                Assert.InRange(samples.Count / 24_000.0, 1.5, 8);
                var heard = await tdt.Recognize(StreamingResampler.Resample([.. samples], 24_000, 16_000));
                var (errors, length) = Wer("Take your time, and tell me what you are thinking.", heard.Text);
                Assert.True(errors <= 2, $"{name} spoken back as “{heard.Text}” ({errors} of {length} words wrong)");
            }
        }
        finally { try { Directory.Delete(root, true); } catch { } }
    }

    [Fact]
    public async Task SpokenAnswersGoThroughTheWholeEarsWithTheRealModels()
    {
        var root = ModelsFolder.Root ?? SkipModels();
        foreach (var (set, file) in new[] { ("silero", "silero_vad.onnx"), ("smartturn", "smart-turn-v3.2-gpu.onnx"), ("eou", "parakeet-eou-encoder.onnx"), ("tdt", "encoder-model.int8.onnx") })
            ModelsFolder.Require(set, file);
        using var manager = new SpeechModelManager(root);
        var models = new SpeechModels(await manager.VadModel(), await manager.StreamingTranscriber(), await manager.SmartTurnModel(), await manager.TurnTranscriber());
        var input = new FileSpeechInput(models);
        var log = new EventLog<SpeechInputEvent>();
        log.Follow(input.Events);
        await input.Start();
        var clip = Load("samantha")[2];
        input.Inject(Concat(Silence(0.6), Read16k(clip.File), Silence(1.2)));
        await input.WaitUntilIdle();
        await log.CatchUp(input.EventsSent);
        var events = log.Events.Where(e => e.Kind() is not "level").ToList();

        Assert.Equal(["started", "paused"], events.Select(e => e.Kind()).Where(k => k is "started" or "paused").Take(2));
        var transcript = events.OfType<SpeechInputEvent.Transcript>().Last();
        var (errors, length) = Wer(clip.Text, transcript.Text);
        Assert.True(errors / (double)length <= 0.15, $"“{transcript.Text}” for “{clip.Text}”");
        var score = events.OfType<SpeechInputEvent.TurnScore>().Last().Probability;
        Assert.InRange(score, 0, 1);
        Assert.Contains(events, e => e is SpeechInputEvent.Evidence);
        Assert.Contains(events, e => e is SpeechInputEvent.Partial);
    }

    [Fact]
    public async Task AStoppedReDecodeEndsAndTheNextOneReadsAsBefore()
    {
        var folder = ModelsFolder.Require("tdt", "encoder-model.int8.onnx");
        using var tdt = new ParakeetTdtTranscriber(folder);
        var clips = Load("samantha");
        var line = Read16k(clips[0].File);
        var before = await tdt.Recognize(line);
        // About 30 s of the lines in a row: a decode long enough to stop part way.
        var answer = new List<float>();
        foreach (var clip in clips.TakeWhile(_ => answer.Count < 30 * 16_000)) answer.AddRange(Concat(Read16k(clip.File), Silence(0.5)));
        var started = Stopwatch.GetTimestamp();
        _ = await tdt.Recognize([.. answer]);
        var whole = Stopwatch.GetElapsedTime(started);

        using var cancel = new CancellationTokenSource();
        cancel.CancelAfter(whole / 10);
        started = Stopwatch.GetTimestamp();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => tdt.Recognize([.. answer], cancel.Token));
        var stopped = Stopwatch.GetElapsedTime(started);
        Budgets.WithinBudget(stopped < whole / 2, $"stopped after {stopped.TotalMilliseconds:F0} ms of a {whole.TotalMilliseconds:F0} ms decode");
        // The models run again once the stop is over.
        Assert.Equal(before.Text, (await tdt.Recognize(line)).Text);
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => tdt.Recognize(line, cancel.Token));
    }

    /// A slow machine re-decodes a long answer from its last pause in pieces as short as `MinRedecodeSeconds`, where a fast one takes up to
    /// 12 s at once. The pieces must read about as well: within two words in a hundred.
    [Fact]
    public async Task ALongAnswerReDecodedInShortPiecesReadsAsWellAsInLongOnes()
    {
        var root = ModelsFolder.Root ?? SkipModels();
        ModelsFolder.Require("silero", "silero_vad.onnx");
        ModelsFolder.Require("tdt", "encoder-model.int8.onnx");
        using var manager = new SpeechModelManager(root);
        var models = new SpeechModels(await manager.VadModel(), null, null, await manager.TurnTranscriber());
        // One answer: every line in a row, a breath between them.
        var clips = Load("samantha");
        var answer = Concat([Silence(0.5), .. clips.Select(c => Concat(Read16k(c.File), Silence(0.5))), Silence(1.0)]);
        var reference = string.Join(" ", clips.Select(c => c.Text));

        async Task<(int Errors, int Length, string Text)> Heard(double window)
        {
            using var input = new FileSpeechInput(models, PipelineConfiguration.FileInput with { MaxRedecodeSeconds = window });
            var log = new EventLog<SpeechInputEvent>();
            log.Follow(input.Events);
            await input.Start();
            input.Inject(answer);
            await input.WaitUntilIdle();
            await log.CatchUp(input.EventsSent);
            var text = log.Events.OfType<SpeechInputEvent.Transcript>().Last().Text;
            var (errors, length) = Wer(reference, text);
            return (errors, length, text);
        }
        var pieces12 = await Heard(12);
        var pieces3 = await Heard(3);
        Assert.True(pieces12.Errors / (double)pieces12.Length < 0.1, $"12 s pieces: “{pieces12.Text}”");
        Assert.True(pieces3.Errors <= pieces12.Errors + pieces12.Length / 50,
            $"3 s pieces: {pieces3.Errors} of {pieces3.Length} words wrong, 12 s pieces {pieces12.Errors}\n“{pieces3.Text}”");
    }

    /// The ears on four answers at real pace, as in an interview: when each answer's last transcript arrives after its last pause, against
    /// the engine's 0.5 s wait. A measurement for slow machines, run on request: `OG_SPEECH_TIMING` names a file for the results. In the VM,
    /// `start /b /wait /affinity 1` (or `3`) holds it to one core (or two).
    [Fact]
    public async Task LongAnswersAtRealPaceGetTheirLastTranscriptInTime()
    {
        var output = Environment.GetEnvironmentVariable("OG_SPEECH_TIMING");
        if (output is not { Length: > 0 }) Assert.Skip("a measurement run on request: set OG_SPEECH_TIMING to a file for the results");
        var root = ModelsFolder.Root ?? SkipModels();
        foreach (var (set, file) in new[] { ("silero", "silero_vad.onnx"), ("smartturn", "smart-turn-v3.2-gpu.onnx"), ("eou", "parakeet-eou-encoder.onnx"), ("tdt", "encoder-model.int8.onnx") })
            ModelsFolder.Require(set, file);
        using var manager = new SpeechModelManager(root);
        var models = new SpeechModels(await manager.VadModel(), await manager.StreamingTranscriber(), await manager.SmartTurnModel(), await manager.TurnTranscriber());
        var samantha = Load("samantha");
        var rishi = Load("rishi");
        var clips = samantha.Zip(rishi, (a, b) => new[] { a, b }).SelectMany(p => p).ToList();
        // Breaths the speaker goes on after (0.25–0.45 s, shorter than a slow re-decode) and longer pauses, in a fixed order.
        double[] gaps = [0.3, 0.35, 1.0, 0.25, 0.4, 0.3, 1.2, 0.45, 0.3, 0.35, 0.9, 0.25];
        using var input = new FileSpeechInput(models, new PipelineConfiguration { RoomMeasurement = null }, FileSpeechInput.PaceKind.RealTime);
        var wall = Stopwatch.StartNew();
        var arrivals = new List<(double At, SpeechInputEvent Event)>();
        _ = Task.Run(async () =>
        {
            await foreach (var e in input.Events) lock (arrivals) arrivals.Add((wall.Elapsed.TotalSeconds, e));
        });
        await input.Start();
        var rows = new List<string> { $"{Environment.ProcessorCount} cores" };
        int next = 0, gap = 0;
        foreach (var lines in new[] { 3, 4, 8, 16 })
        {
            var parts = new List<float[]>();
            var said = new List<string>();
            for (var i = 0; i < lines; i++, next++)
            {
                var clip = clips[next % clips.Count];
                parts.Add(Read16k(clip.File));
                said.Add(clip.Text);
                if (i < lines - 1) parts.Add(Silence(gaps[gap++ % gaps.Length]));
            }
            var speech = parts.Sum(p => p.Length) / 16_000.0;
            parts.Add(Silence(2.0));
            int from;
            lock (arrivals) from = arrivals.Count;
            input.Inject(Concat([.. parts]));
            await input.WaitUntilIdle();
            List<(double At, SpeechInputEvent Event)> seen;
            (double At, SpeechInputEvent.Paused Event) last;
            var deadline = DateTime.UtcNow + Hang.Limit;
            while (true)
            {
                lock (arrivals) seen = arrivals.Skip(from).ToList();
                last = seen.Where(a => a.Event is SpeechInputEvent.Paused).Select(a => (a.At, (SpeechInputEvent.Paused)a.Event)).Last();
                var pausedAt = last.Event.At;
                if (seen.Any(a => a.Event is SpeechInputEvent.Transcript t && t.End == pausedAt) || DateTime.UtcNow > deadline) break;
                await Task.Delay(20);
            }
            var transcript = seen.First(a => a.Event is SpeechInputEvent.Transcript t && t.End == last.Event.At);
            var pauses = seen.Count(a => a.Event is SpeechInputEvent.Paused);
            var transcripts = seen.Count(a => a.Event is SpeechInputEvent.Transcript);
            var (errors, length) = Wer(string.Join(" ", said), ((SpeechInputEvent.Transcript)transcript.Event).Text);
            rows.Add($"{lines} lines, {speech:F1} s: last transcript {(transcript.At - last.At) * 1000:F0} ms after its pause; " +
                $"{transcripts} of {pauses} pauses got one; {errors} of {length} words wrong");
            await input.CommitTurn();
        }
        File.WriteAllLines(output, rows);
    }

    /// Lessons' lines spoken by Pocket TTS in real time at each speed, with and without the cushion and at both piece sizes: how often
    /// and how long the voice breaks inside a sentence, and how long each line's first sound waits. A measurement for slow machines, run on
    /// request: `OG_VOICE_BREAKS` names a file for the results. In the VM, `start /b /wait /affinity 3` holds it to two cores.
    [Fact]
    public async Task LessonLinesAtEachSpeedPlayWithoutBreaks()
    {
        var output = Environment.GetEnvironmentVariable("OG_VOICE_BREAKS");
        if (output is not { Length: > 0 }) Assert.Skip("a measurement run on request: set OG_VOICE_BREAKS to a file for the results");
        var pocketFolder = ModelsFolder.Require("pocket", "flow_lm_main_int8.onnx");
        var voice = Path.Combine(pocketFolder, "voices", PocketTtsEngine.DefaultVoice + ".safetensors");
        if (!File.Exists(voice)) Assert.Skip("the default voice file isn't on this machine");
        string[][] lines =
        [
            ["Let's start with the brute force idea, because it shows what the problem really asks.", "For every pair of days we check the profit, and we keep the best one we have seen.", "That is two loops, so the time grows with the square of the input."],
            ["Now look at what the inner loop is doing each time.", "It is searching for the smallest price before the current day.", "If we carry that minimum along as we walk, the inner loop disappears.", "So one pass is enough, and we only keep two numbers."],
            ["Before we code it, try a small example on the board.", "Take the prices seven, one, five, three, six and four.", "Walk through them and say what the minimum and the best profit are after each day."],
        ];
        var rows = new List<string> { $"{Environment.ProcessorCount} cores" };
        var root = Path.Combine(Path.GetTempPath(), "og-breaks-" + Guid.NewGuid());
        var logged = new List<string>();
        LocalSpeechOutput.Diagnostics = line => { lock (logged) logged.Add(line); };
        try
        {
            using var tts = new PocketTts(pocketFolder, seed: 7);
            var engine = new PocketTtsEngine(tts, PocketTtsEngine.Named(PocketTtsEngine.DefaultVoice), new AudioPaths(root), Path.GetDirectoryName(pocketFolder));
            await engine.Prepare();
            foreach (var (cushioned, frames) in new[] { (false, 4), (true, 2) })
            foreach (var speed in new[] { 1.0, 1.5, 2.0 })
            {
                tts.FramesPerPiece = frames;
                var backend = new OfflineAudioBackend();
                var audio = new AudioIO(backend);
                audio.Start();
                using var stop = new CancellationTokenSource();
                var rendered = 0L;
                var clock = new RenderedClock(() => Interlocked.Read(ref rendered) / 24_000.0);
                var driver = Task.Run(async () =>
                {
                    var wall = Stopwatch.StartNew();
                    while (!stop.IsCancellationRequested)
                    {
                        backend.Render(240);
                        var total = Interlocked.Add(ref rendered, 240);
                        var wait = total / 24_000.0 - wall.Elapsed.TotalSeconds;
                        if (wait > 0) await Task.Delay(TimeSpan.FromSeconds(wait));
                    }
                });
                var mouth = new LocalSpeechOutput(audio, engine, new PhraseCache(null), clock,
                    new LocalSpeechOutput.Configuration { SpeakingRate = speed, SentencePause = 0.32 / speed, Cushioned = cushioned, CacheLiveSentences = false });
                var log = new EventLog<PlaybackEvent>();
                log.Follow(mouth.Events);
                lock (logged) logged.Clear();
                var starts = new List<double>();
                foreach (var line in lines)
                {
                    var id = Guid.NewGuid();
                    var asked = clock.Now;
                    await mouth.Speak(id, Sentences(line));
                    var events = await log.WaitFor(e => e.Any(x => x is PlaybackEvent.Finished f && f.Id == id));
                    starts.Add(events.OfType<PlaybackEvent.Started>().First(x => x.Id == id).At - asked);
                }
                stop.Cancel();
                await driver;
                audio.Dispose();
                List<string> said;
                lock (logged) said = [.. logged];
                rows.Add($"{(cushioned ? "cushion" : "no cushion")}, {frames} frames a piece, speed {speed}x: first sound after "
                    + string.Join(", ", starts.Select(s => $"{s * 1000:F0}")) + " ms");
                rows.AddRange(said.Select(s => "  " + s));
            }
        }
        finally
        {
            LocalSpeechOutput.Diagnostics = null;
            try { Directory.Delete(root, true); } catch { }
        }
        File.WriteAllLines(output, rows);

        static async IAsyncEnumerable<string> Sentences(string[] line)
        {
            foreach (var sentence in line)
            {
                await Task.Yield();
                yield return sentence;
            }
        }
    }

    private sealed class RenderedClock(Func<double> now) : IInterviewClock
    {
        public double Now => now();

        public async Task Sleep(double until, CancellationToken cancellationToken = default)
        {
            while (Now < until) await Task.Delay(5, cancellationToken);
        }
    }

    private static string SkipModels()
    {
        Assert.Skip("the speech models aren't on this machine (set OG_SPEECH_MODELS)");
        return "";
    }
}
