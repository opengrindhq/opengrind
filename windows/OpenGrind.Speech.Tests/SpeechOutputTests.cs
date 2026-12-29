using OpenGrind.Core;
using OpenGrind.Session;
using OpenGrind.Speech;

namespace OpenGrind.Speech.Tests;

/// Twin of the Mac's `SpeechOutputTests`: the mouth on an offline audio engine, with a driver that renders it in pseudo real time (10 ms
/// every 10 ms), standing in for the sound card so playback timing, positions and fades can be checked without a device. The mouth's
/// clock is the driver's: it moves with what was rendered, so a busy machine that holds the driver back never looks like a device that
/// stopped rendering.
public class SpeechOutputTests
{
    private const int Rate = 24_000;

    private sealed class RenderDriver
    {
        private readonly List<float> output = [];
        private readonly CancellationTokenSource stop = new();
        private Task? task;
        private long rendered;

        /// Seconds of audio rendered so far.
        public IInterviewClock Clock => new RenderClock(this);

        private sealed class RenderClock(RenderDriver driver) : IInterviewClock
        {
            public double Now => Interlocked.Read(ref driver.rendered) / (double)Rate;

            public async Task Sleep(double until, CancellationToken cancellationToken = default)
            {
                while (Now < until) await Task.Delay(5, cancellationToken);
            }
        }

        public void Start(OfflineAudioBackend backend)
        {
            task = Task.Run(async () =>
            {
                var started = System.Diagnostics.Stopwatch.StartNew();
                while (!stop.IsCancellationRequested)
                {
                    var block = backend.Render(Rate / 100);
                    lock (output) output.AddRange(block);
                    var total = Interlocked.Add(ref rendered, block.Length);
                    var wait = total / (double)Rate - started.Elapsed.TotalSeconds;
                    if (wait > 0) await Task.Delay(TimeSpan.FromSeconds(wait));
                }
            });
        }

        public int Count { get { lock (output) return output.Count; } }

        public void Stop()
        {
            stop.Cancel();
            task?.Wait();
        }

        /// The longest run of silence between the first and last sound, in 10 ms windows.
        public double LongestSilence()
        {
            float[] all;
            lock (output) all = [.. output];
            var window = Rate / 100;
            var loud = new List<bool>();
            for (var i = 0; i + window <= all.Length; i += window) loud.Add(all.Skip(i).Take(window).Max(Math.Abs) > 0.01f);
            int first = loud.IndexOf(true), last = loud.LastIndexOf(true);
            if (first < 0) return 0;
            int longest = 0, run = 0;
            for (var i = first; i <= last; i++)
            {
                run = loud[i] ? 0 : run + 1;
                longest = Math.Max(longest, run);
            }
            return longest / 100.0;
        }

        /// Seconds of output louder than −40 dBFS, in 10 ms windows.
        public double AudibleSeconds(double from = 0)
        {
            float[] all;
            lock (output) all = [.. output];
            var window = Rate / 100;
            var count = 0;
            for (var i = (int)(from * Rate); i + window <= all.Length; i += window)
                if (all.Skip(i).Take(window).Max(Math.Abs) > 0.01f) count++;
            return count / 100.0;
        }
    }

    private static async IAsyncEnumerable<string> Chunks(string[] texts, int gapMs = 0)
    {
        foreach (var text in texts)
        {
            if (gapMs > 0) await Task.Delay(gapMs);
            yield return text;
        }
    }

    private static (AudioIO Audio, RenderDriver Driver, LocalSpeechOutput Output, EventLog<PlaybackEvent> Log) SetUp(
        PhraseCache? cache = null, ISpeechEngine? engine = null, ISpeechEngine? fallback = null, LocalSpeechOutput.Configuration? configuration = null)
    {
        var backend = new OfflineAudioBackend();
        var audio = new AudioIO(backend);
        audio.Start();
        var driver = new RenderDriver();
        driver.Start(backend);
        var output = new LocalSpeechOutput(audio, engine ?? new ToneTts(), cache ?? new PhraseCache(null), driver.Clock, configuration, fallback);
        var log = new EventLog<PlaybackEvent>();
        log.Follow(output.Events);
        return (audio, driver, output, log);
    }

    private static bool IsFinished(List<PlaybackEvent> events) => events.Any(e => e is PlaybackEvent.Finished);

    [Fact]
    public async Task ALinePlaysToTheEndAndReportsWhatWasHeard()
    {
        var (_, driver, output, log) = SetUp();
        var id = Guid.NewGuid();
        await output.Speak(id, Chunks(["Okay.", "What happens if it's empty?"], 50));
        var events = await log.WaitFor(IsFinished);
        driver.Stop();

        var started = Assert.IsType<PlaybackEvent.Started>(events.First());
        Assert.Equal(id, started.Id);
        var progress = events.OfType<PlaybackEvent.Progress>().Select(p => p.HeardText).ToList();
        Assert.True(progress.Count >= 3);
        // Progress only ever grows, word by word, and ends on the whole line.
        for (var i = 1; i < progress.Count; i++) Assert.StartsWith(progress[i - 1], progress[i]);
        Assert.Equal("Okay. What happens if it's empty?", progress.Last());
        var finished = Assert.IsType<PlaybackEvent.Finished>(events.Last());
        Assert.Equal("Okay. What happens if it's empty?", finished.HeardText);
        Assert.True(finished.Completed);
        // The tone engine speaks 60 ms per character: 5 + 27 characters ≈ 1.92 s of tone.
        Assert.True(Math.Abs(driver.AudibleSeconds() - 1.92) < 0.08, $"audible {driver.AudibleSeconds()} s");
    }

    [Fact]
    public async Task StopFadesOutAndReportsAPrefix()
    {
        var (_, driver, output, log) = SetUp();
        var id = Guid.NewGuid();
        await output.Speak(id, Chunks(["This is a long line that the candidate is going to interrupt halfway through."]));
        await log.WaitFor(events => events.OfType<PlaybackEvent.Progress>().Any(p => p.HeardText.Split(' ').Length >= 3));
        var before = driver.Count;
        await output.Stop(null);
        var events = await log.WaitFor(IsFinished);
        await Task.Delay(300);
        var heardAfterStop = driver.AudibleSeconds(before / (double)Rate + 0.15);
        driver.Stop();

        var finished = Assert.IsType<PlaybackEvent.Finished>(events.Last());
        Assert.False(finished.Completed);
        Assert.StartsWith("This is", finished.HeardText);
        Assert.True(finished.HeardText.Length < "This is a long line that the candidate is going to interrupt halfway through.".Length);
        Assert.True(heardAfterStop < 0.05, $"sound kept playing after the fade: {heardAfterStop} s");
    }

    [Fact]
    public async Task LinesQueueAndPlayInOrder()
    {
        var (_, driver, output, log) = SetUp();
        Guid a = Guid.NewGuid(), b = Guid.NewGuid();
        await output.Speak(a, Chunks(["First line."]));
        await output.Speak(b, Chunks(["Second line."]));
        var events = await log.WaitFor(e => e.OfType<PlaybackEvent.Finished>().Count() == 2);
        driver.Stop();
        Assert.Equal([a, b], events.OfType<PlaybackEvent.Finished>().Select(f => f.Id));
        Assert.Equal([a, b], events.OfType<PlaybackEvent.Started>().Select(f => f.Id));
        var order = events.Select(e => e is PlaybackEvent.Started s ? $"started {(s.Id == a ? "a" : "b")}" : e is PlaybackEvent.Finished f ? $"finished {(f.Id == a ? "a" : "b")}" : "").Where(x => x != "");
        Assert.Equal(["started a", "finished a", "started b", "finished b"], order);
    }

    [Fact]
    public async Task StoppingAQueuedLineRemovesOnlyIt()
    {
        var (_, driver, output, log) = SetUp();
        Guid a = Guid.NewGuid(), b = Guid.NewGuid();
        await output.Speak(a, Chunks(["The first line is a little longer."]));
        await output.Speak(b, Chunks(["Never said."]));
        await output.Stop(b);
        var events = await log.WaitFor(e => e.OfType<PlaybackEvent.Finished>().Count() == 2);
        driver.Stop();
        var finishedB = events.OfType<PlaybackEvent.Finished>().Single(f => f.Id == b);
        Assert.False(finishedB.Completed);
        Assert.Equal("", finishedB.HeardText);
        Assert.True(events.OfType<PlaybackEvent.Finished>().Single(f => f.Id == a).Completed);
    }

    [Fact]
    public async Task ACachedPhraseStartsSoonerThanSynthesis()
    {
        var cache = new PhraseCache(null);
        var engine = new ToneTts { PieceDelay = TimeSpan.FromMilliseconds(80) };
        await cache.Prepare(["Okay."], engine);
        var (_, driver, output, log) = SetUp(cache, engine);
        engine.Said.Clear();
        await output.Speak(Guid.NewGuid(), Chunks(["Okay."]));
        var events = await log.WaitFor(IsFinished);
        driver.Stop();
        Assert.Empty(engine.Said);   // played from the cache: nothing synthesised
        Assert.True(events.Last() is PlaybackEvent.Finished { Completed: true });
    }

    [Fact]
    public async Task AShortSentenceIsSaidWithTheNextOne()
    {
        var engine = new ToneTts { ShortestSentenceWords = 4 };
        var (_, driver, output, log) = SetUp(engine: engine);
        await output.Speak(Guid.NewGuid(), Chunks(["Hi there.", "The problem is on your screen."]));
        await log.WaitFor(IsFinished);
        driver.Stop();
        Assert.Equal(["Hi there. The problem is on your screen."], engine.Said);
    }

    [Fact]
    public async Task AShortSentenceInThePhraseCachePlaysAlone()
    {
        var cache = new PhraseCache(null);
        var engine = new ToneTts { ShortestSentenceWords = 4 };
        await cache.Prepare(["Okay."], engine);
        var (_, driver, output, log) = SetUp(cache, engine);
        engine.Said.Clear();
        await output.Speak(Guid.NewGuid(), Chunks(["Okay.", "Now tell me what you are thinking about it."]));
        await log.WaitFor(IsFinished);
        driver.Stop();
        Assert.Equal(["Now tell me what you are thinking about it."], engine.Said);
    }

    [Fact]
    public async Task ASentenceTheVoiceFailsOnIsSaidByTheFallback()
    {
        var flaky = new FlakyTts(["Second sentence here."]) { SecondsBeforeFailing = 0.1 };
        var fallback = new ToneTts("system", "fallback");
        var (audio, driver, output, log) = SetUp(engine: flaky, fallback: fallback);
        var problems = new List<string>();
        audio.ObserveEvents(e => { if (e is AudioIO.Event.Problem p) lock (problems) problems.Add(p.Message); });
        await output.Speak(Guid.NewGuid(), Chunks(["First sentence here.", "Second sentence here."]));
        var events = await log.WaitFor(IsFinished);
        driver.Stop();
        Assert.Equal(["Second sentence here."], fallback.Said);
        var finished = Assert.IsType<PlaybackEvent.Finished>(events.Last());
        Assert.True(finished.Completed);
        Assert.Equal("First sentence here. Second sentence here.", finished.HeardText);
        await Task.Delay(100);
        lock (problems) Assert.Contains(problems, p => p.Contains("system voice"));
    }

    // Pace

    private static LocalSpeechOutput.Configuration Paced(double rate, double pause = 0) => new() { SpeakingRate = rate, SentencePause = pause };

    [Fact]
    public async Task ASlowerLineLastsLongerAndIsHeardWhole()
    {
        var (_, driver, output, log) = SetUp(configuration: Paced(0.85));
        var id = Guid.NewGuid();
        await output.Speak(id, Chunks(["Okay.", "What happens if it's empty?"], 50));
        var events = await log.WaitFor(IsFinished);
        driver.Stop();

        var progress = events.OfType<PlaybackEvent.Progress>().Select(p => p.HeardText).ToList();
        for (var i = 1; i < progress.Count; i++) Assert.StartsWith(progress[i - 1], progress[i]);
        var finished = Assert.IsType<PlaybackEvent.Finished>(events.Last());
        Assert.Equal("Okay. What happens if it's empty?", finished.HeardText);
        Assert.True(finished.Completed);
        // 1.92 s of tone at 0.85 is 2.26 s.
        Assert.True(Math.Abs(driver.AudibleSeconds() - 1.92 / 0.85) < 0.08, $"audible {driver.AudibleSeconds()} s");
    }

    [Fact]
    public async Task AStoppedSlowerLineReportsTheWordsThatPlayed()
    {
        var (_, driver, output, log) = SetUp(configuration: Paced(0.85));
        const string line = "aaaa bbbb cccc dddd eeee ffff gggg hhhh iiii jjjj.";
        await output.Speak(Guid.NewGuid(), Chunks([line]));
        await log.WaitFor(events => events.OfType<PlaybackEvent.Progress>().Any(p => p.HeardText.Split(' ').Length >= 4));
        await output.Stop(null);
        var events = await log.WaitFor(IsFinished);
        await Task.Delay(150);
        driver.Stop();

        var finished = Assert.IsType<PlaybackEvent.Finished>(events.Last());
        Assert.False(finished.Completed);
        Assert.StartsWith(finished.HeardText, line);
        // The words heard are the share of the stretched tone that played (50 characters at 60 ms, over 0.85), give or take one.
        var played = driver.AudibleSeconds();
        var expected = played / (line.Length * 0.06 / 0.85) * 10;
        Assert.True(Math.Abs(finished.HeardText.Split(' ').Length - expected) <= 1.2, $"heard \"{finished.HeardText}\" after {played} s");
    }

    [Fact]
    public async Task APaceChangedMidLineReachesTheNextSentence()
    {
        var (_, driver, output, log) = SetUp(configuration: Paced(1));
        var id = Guid.NewGuid();
        // The second sentence comes after the change, as a reply's next sentence would.
        await output.Speak(id, Chunks(["Okay.", "What happens if it's empty?"], 400));
        await log.WaitFor(events => events.Any(e => e is PlaybackEvent.Started));
        await output.SetPace(0.5, 0);
        var events = await log.WaitFor(IsFinished);
        driver.Stop();

        var progress = events.OfType<PlaybackEvent.Progress>().Select(p => p.HeardText).ToList();
        for (var i = 1; i < progress.Count; i++) Assert.StartsWith(progress[i - 1], progress[i]);
        var finished = Assert.IsType<PlaybackEvent.Finished>(events.Last());
        Assert.Equal("Okay. What happens if it's empty?", finished.HeardText);
        Assert.True(finished.Completed);
        // "Okay." at its own pace (0.3 s), the rest at half (1.62 s becomes 3.24 s).
        Assert.True(Math.Abs(driver.AudibleSeconds() - (0.3 + 1.62 / 0.5)) < 0.1, $"audible {driver.AudibleSeconds()} s");
    }

    [Fact]
    public async Task APaceChangedMidSentenceIsHeardWithinAFractionOfASecond()
    {
        var (_, driver, output, log) = SetUp(configuration: Paced(1));
        var id = Guid.NewGuid();
        const string line = "aaaa bbbb cccc dddd eeee ffff gggg hhhh iiii jjjj.";
        await output.Speak(id, Chunks([line]));
        await log.WaitFor(events => events.Any(e => e is PlaybackEvent.Started));
        await output.SetPace(0.5, 0);
        var events = await log.WaitFor(IsFinished);
        driver.Stop();

        var finished = Assert.IsType<PlaybackEvent.Finished>(events.Last());
        Assert.Equal(line, finished.HeardText);
        Assert.True(finished.Completed);
        // 3 s of tone at its own pace. At most the 0.3 s scheduled ahead, and what played before the change, keeps it; the rest plays
        // at half.
        var audible = driver.AudibleSeconds();
        Assert.True(audible > 0.5 + (3 - 0.5) / 0.5 - 0.1 && audible < 3 / 0.5 + 0.1, $"audible {audible} s");
    }

    [Fact]
    public async Task APauseSeparatesTheSentencesOfALine()
    {
        async Task<double> Gap(double pause)
        {
            var (_, driver, output, log) = SetUp(configuration: Paced(1, pause));
            await output.Speak(Guid.NewGuid(), Chunks(["Okay.", "Right."]));
            await log.WaitFor(IsFinished);
            driver.Stop();
            return driver.LongestSilence();
        }
        var without = await Gap(0);
        var with = await Gap(0.4);
        Assert.True(Math.Abs(with - without - 0.4) < 0.03, $"silence between sentences: {without} s, then {with} s");
    }

    [Fact]
    public async Task ALineEndsWhenTheDeviceIsNotRendering()
    {
        // No driver: nothing pulls the playback, as a device that stopped answering.
        var backend = new OfflineAudioBackend();
        var audio = new AudioIO(backend);
        audio.Start();
        var output = new LocalSpeechOutput(audio, new ToneTts(), new PhraseCache(null), new TestClock(), new LocalSpeechOutput.Configuration { StallSeconds = 0.3 });
        var log = new EventLog<PlaybackEvent>();
        log.Follow(output.Events);
        backend.Render(Rate / 100);   // one render, so there is a position, then silence from the device
        await output.Speak(Guid.NewGuid(), Chunks(["Okay then."]));
        var events = await log.WaitFor(IsFinished);
        var finished = Assert.IsType<PlaybackEvent.Finished>(events.Last());
        Assert.True(finished.Completed);
    }

    // Cushion

    [Fact]
    public async Task ALineThatStartsWithAShortPieceDoesNotBreakAfterIt()
    {
        // A first piece of 160 ms (40 of them silence), then 320 ms every 180 ms: made 1.8 times faster than it plays, but the second piece
        // comes after the first has played out, as Pocket TTS's did on a slow PC.
        var engine = new ToneTts { PieceDelay = TimeSpan.FromMilliseconds(180), PieceSeconds = 0.32, FirstPieceSeconds = 0.16 };
        var (_, driver, output, log) = SetUp(engine: engine);
        await output.Speak(Guid.NewGuid(), Chunks(["A sentence of about forty characters ok."]));
        await log.WaitFor(IsFinished);
        driver.Stop();
        Assert.True(driver.LongestSilence() <= 0.01, $"a break of {driver.LongestSilence()} s");
    }

    [Fact]
    public async Task AVoiceSlowerThanThePacePlaysEachSentenceWhole()
    {
        // 80 ms of speech every 100 ms: the speaker would catch up partway through any sentence started early.
        var engine = new ToneTts { PieceDelay = TimeSpan.FromMilliseconds(100) };
        var (audio, driver, output, log) = SetUp(engine: engine);
        var problems = new List<string>();
        audio.ObserveEvents(e => { if (e is AudioIO.Event.Problem p) lock (problems) problems.Add(p.Message); });
        await output.Speak(Guid.NewGuid(), Chunks(["Twenty five characters ok."]));
        await log.WaitFor(IsFinished);
        driver.Stop();
        Assert.True(driver.LongestSilence() <= 0.01, $"a break of {driver.LongestSilence()} s");
        await Hang.Eventually("the too-slow notice", () => { lock (problems) return Task.FromResult(problems.Count > 0); });
        lock (problems) Assert.Equal([LocalSpeechOutput.TooSlow], problems);
    }

    [Fact]
    public async Task AFastVoiceStartsAsSoonAsBefore()
    {
        var (_, driver, output, log) = SetUp();
        var asked = driver.Clock.Now;
        await output.Speak(Guid.NewGuid(), Chunks(["What happens if it's empty?"]));
        var events = await log.WaitFor(e => e.Any(x => x is PlaybackEvent.Started));
        driver.Stop();
        var started = Assert.IsType<PlaybackEvent.Started>(events.First());
        // Three 5 ms pieces make the cushion: the line starts within the lead, a tick and the tone's own 40 ms of silence.
        Budgets.WithinBudget(started.At - asked < 0.15, $"started {started.At - asked} s after speak");
    }

    [Fact]
    public void TheSpeedIsLearnedFromTheSentencesMade()
    {
        var speed = new SynthesisSpeed();
        var unknown = speed.EstimateFor("pocket");
        Assert.Null(unknown.Rate);
        Assert.Null(unknown.LongestWait);
        Assert.Equal(HeardText.SecondsPerCharacter, unknown.SecondsPerCharacter);
        // 0.16 s, then 0.32 s every 0.16 s: twice real time, 0.16 s the longest wait.
        var arrivals = Enumerable.Range(0, 5).Select(i => new SynthesisSpeed.Arrival(1 + i * 0.16, i == 0 ? 0.16 : 0.32)).ToList();
        speed.Record("pocket", arrivals, 25);
        var estimate = speed.EstimateFor("pocket");
        Assert.True(Math.Abs((estimate.Rate ?? 0) - 2) < 1e-9);
        Assert.True(Math.Abs((estimate.LongestWait ?? 0) - 0.16) < 1e-9);
        // 1.44 s over 25 characters moves the guess of 0.065 s a third of the way to 0.0576.
        Assert.True(Math.Abs(estimate.SecondsPerCharacter - (0.065 + 0.3 * (1.44 / 25 - 0.065))) < 1e-9);
        Assert.Null(speed.EstimateFor("system").Rate);
    }

    [Fact]
    public async Task ARouteChangeReachesWhoeverObserves()
    {
        var backend = new OfflineAudioBackend { Route = OutputRoute.Speakers };
        var audio = new AudioIO(backend);
        IAudioIO io = audio;
        var seen = new List<OutputRoute>();
        io.Observe(e => { if (e is AudioIOEvent.RouteChanged changed) lock (seen) seen.Add(changed.Route); });
        Assert.Equal(OutputRoute.Speakers, io.Route);
        backend.ChangeRoute(OutputRoute.Headphones);
        for (var i = 0; i < 100 && seen.Count == 0; i++) await Task.Delay(10);
        Assert.Equal([OutputRoute.Headphones], seen);
        Assert.Equal(OutputRoute.Headphones, io.Route);
    }

    [Fact]
    public async Task TheFirstBlockAfterCaptureStartsIsMarked()
    {
        var backend = new OfflineAudioBackend();
        var audio = new AudioIO(backend);
        var blocks = new List<(int Length, bool After)>();
        audio.StartCapture((block, after) => { lock (blocks) blocks.Add((block.Length, after)); });
        backend.Push(new float[1600]);
        backend.Push(new float[1600]);
        audio.StopCapture();
        audio.StartCapture((block, after) => { lock (blocks) blocks.Add((block.Length, after)); });
        backend.Push(new float[1600]);
        await Task.Delay(10);
        lock (blocks) Assert.Equal([true, false, true], blocks.Select(b => b.After));
    }

    [Fact]
    public async Task ACaptureAtAnotherRateIsConvertedTo16Kilohertz()
    {
        var backend = new OfflineAudioBackend();
        var audio = new AudioIO(backend);
        var total = 0;
        audio.StartCapture((block, _) => Interlocked.Add(ref total, block.Length));
        for (var i = 0; i < 100; i++) backend.Push(new float[480], 48_000);   // one second at 48 kHz
        await Task.Delay(10);
        Assert.InRange(total, 15_900, 16_000);
    }
}
