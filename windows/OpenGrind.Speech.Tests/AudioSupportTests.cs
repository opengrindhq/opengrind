using OpenGrind.Session;
using OpenGrind.Speech;
using static OpenGrind.Speech.Tests.Audio;

namespace OpenGrind.Speech.Tests;

/// The pieces of the audio layer that are plain arithmetic: the resampler, what a line's heard text is, the phrase cache, the voice
/// level, WAV files. Twins of the Mac's `SupportTests`, `SpeechOutputTests` (the `HeardText` ones) and `VoiceLevelMeterTests`.
public class AudioSupportTests
{
    [Fact]
    public void AStreamIsResampledTheSameInBlocksAsWhole()
    {
        var input = Tone(1.0, 0.5f, 440, 48_000);
        var whole = StreamingResampler.Resample(input, 48_000, 16_000);
        var resampler = new StreamingResampler(48_000, 16_000);
        var pieces = new List<float>();
        for (var at = 0; at < input.Length; at += 1_000) pieces.AddRange(resampler.Process(input.AsSpan(at, Math.Min(1_000, input.Length - at))));
        pieces.AddRange(resampler.Flush());
        Assert.Equal(whole.Length, pieces.Count);
        for (var i = 0; i < whole.Length; i++) Assert.True(Math.Abs(whole[i] - pieces[i]) < 1e-5, $"sample {i}");
        Assert.InRange(whole.Length, 15_990, 16_010);
    }

    [Theory]
    [InlineData(48_000, 16_000)]
    [InlineData(44_100, 16_000)]
    [InlineData(24_000, 48_000)]
    [InlineData(22_050, 24_000)]
    [InlineData(16_000, 24_000)]
    public void ASineKeepsItsPitchAndLevel(int from, int to)
    {
        var input = Tone(1.0, 0.5f, 1000, from);
        var output = StreamingResampler.Resample(input, from, to);
        Assert.InRange(output.Length, to - 20, to + 20);
        // The middle of the signal, away from the filter's ends.
        double Rms(float[] x, int a, int b) => Math.Sqrt(x.Skip(a).Take(b - a).Sum(v => (double)v * v) / (b - a));
        Assert.InRange(Rms(output, to / 4, to * 3 / 4), 0.5 / Math.Sqrt(2) * 0.97, 0.5 / Math.Sqrt(2) * 1.03);
        // A 1 kHz tone has about 1000 zero crossings upward in a second, whatever the rate.
        var crossings = 0;
        for (var i = to / 4; i < to * 3 / 4; i++) if (output[i - 1] < 0 && output[i] >= 0) crossings++;
        Assert.InRange(crossings, 495, 505);
    }

    [Fact]
    public void ARateAboveTheTargetsNyquistIsFilteredOut()
    {
        var output = StreamingResampler.Resample(Tone(1.0, 0.5f, 12_000, 48_000), 48_000, 16_000);
        double Rms(float[] x) => Math.Sqrt(x.Skip(2000).Take(12_000).Sum(v => (double)v * v) / 12_000);
        Assert.True(Rms(output) < 0.02, $"a 12 kHz tone leaked at {Rms(output)}");
    }

    [Fact]
    public void WordsCountAsHeardOncePlaybackIsPastTheirMiddle()
    {
        // 3 words of equal weight over samples 0…3000: the middles are at 500, 1500 and 2500.
        HeardText.Chunk Chunk(int heard, bool complete = true) => new("one two six", 0, 3000, heard, complete, 24_000);
        Assert.Equal("", HeardText.Estimate([Chunk(0)]));
        Assert.Equal("one", HeardText.Estimate([Chunk(600)]));
        Assert.Equal("one two", HeardText.Estimate([Chunk(1600)]));
        Assert.Equal("one two six", HeardText.Estimate([Chunk(3000)]));
    }

    [Fact]
    public void AnUnfinishedChunkIsGuessedFromItsLength()
    {
        var chunk = new HeardText.Chunk("a b c d", 0, 100, 5, false, 24_000);
        // 7 characters at 65 ms each is far longer than the 100 samples heard: nothing is claimed.
        Assert.Equal("", HeardText.Estimate([chunk]));
    }

    [Fact]
    public void AnUnfinishedChunkPlayedSlowerIsEstimatedLonger()
    {
        // At 0.85 the 31 200 samples become 36 706: the second word's middle moves from 11 700 to 13 765.
        var normal = new HeardText.Chunk("aaaa bbbb cccc dddd.", 0, 9_600, 12_000, false, 24_000);
        Assert.Equal("aaaa bbbb", HeardText.Estimate([normal]));
        Assert.Equal("aaaa", HeardText.Estimate([normal with { Speed = 0.85 }]));
    }

    [Fact]
    public void ASilentChunkIsSkippedNotTreatedAsTheEnd()
    {
        var silent = new HeardText.Chunk("hello there", 0, 0, 0, true, 24_000, Audible: false);
        var next = new HeardText.Chunk("and then", 0, 1000, 1000, true, 24_000);
        Assert.Equal("and then", HeardText.Estimate([silent, next]));
    }

    [Fact]
    public void ThePlaybackTimelineMapsThePlayedPositionBackToTheChunk()
    {
        var timeline = new PlaybackTimeline(100);
        var first = timeline.Reserve(500, 0, renderPosition: 0, lead: 10);
        var second = timeline.Reserve(300, 1, renderPosition: 0, lead: 10);
        Assert.Equal(100, first);
        Assert.Equal(600, second);
        Assert.Equal(250, timeline.Heard(0, 350));
        Assert.Equal(0, timeline.Heard(1, 350));
        Assert.Equal(100, timeline.Heard(1, 700));
        Assert.Equal(650, timeline.PositionOf(50, 1));
        // A buffer can't be scheduled in the past: it starts a lead past the render position.
        Assert.Equal(5010, timeline.Reserve(10, 1, renderPosition: 5000, lead: 10));
        Assert.Equal(5020, timeline.EndSample);
    }

    [Fact]
    public void APauseOpensBeforeALaterChunkOnly()
    {
        var timeline = new PlaybackTimeline(0);
        var a = timeline.Reserve(500, 0, renderPosition: 0, lead: 100, gap: 400);  // the line's first sound: no pause
        var b = timeline.Reserve(500, 0, renderPosition: 0, lead: 100, gap: 400);  // the same sentence goes on
        var c = timeline.Reserve(300, 1, renderPosition: 0, lead: 100, gap: 400);  // the next sentence waits
        var d = timeline.Reserve(300, 1, renderPosition: 0, lead: 100, gap: 400);
        Assert.Equal([100L, 600, 1_500, 1_800], [a, b, c, d]);
        // The pause is silence on the timeline: nothing of either chunk plays in it.
        Assert.Equal(1_000, timeline.Heard(0, 1_400));
        Assert.Equal(0, timeline.Heard(1, 1_400));
        Assert.Equal(100, timeline.Heard(1, 1_600));
        Assert.Equal(1_500, timeline.PositionOf(0, 1));
    }

    [Fact]
    public void TrimmingKeepsTheSpeechAndAMargin()
    {
        var audio = new TtsAudio(Concat(Silence(0.5, 24_000), Tone(0.3, 0.3f, 300, 24_000), Silence(0.5, 24_000)), 24_000);
        var trimmed = SpeechTrimmer.Trim(audio);
        Assert.InRange(trimmed.Duration, 0.3, 0.3 + 2 * 0.03 + 0.02);
        var silent = new TtsAudio(Silence(1, 24_000), 24_000);
        Assert.Same(silent, SpeechTrimmer.Trim(silent));
    }

    [Fact]
    public void PhraseKeysIgnoreSpacingAndFollowEngineVoiceAndWeights()
    {
        Assert.Equal("Okay. Go on.", PhraseCache.Normalize("  Okay.   Go\non. "));
        var a = PhraseCache.Key("pocket", "eve", "pack-1", "Okay.");
        Assert.Equal(a, PhraseCache.Key("pocket", "eve", "pack-1", "  Okay. "));
        Assert.NotEqual(a, PhraseCache.Key("pocket", "eve", "pack-2", "Okay."));
        Assert.NotEqual(a, PhraseCache.Key("pocket", "jane", "pack-1", "Okay."));
        Assert.NotEqual(a, PhraseCache.Key("system", "eve", "pack-1", "Okay."));
        Assert.NotEqual(a, PhraseCache.Key("pocket", "eve", "pack-1", "Okay?"));
    }

    [Fact]
    public async Task APhraseIsRenderedOnceKeptOnDiskAndFoundAgainByANewCache()
    {
        var folder = Path.Combine(Path.GetTempPath(), "og-phrases-" + Guid.NewGuid());
        try
        {
            var engine = new ToneTts();
            var cache = new PhraseCache(folder);
            Assert.Equal(2, await cache.Prepare(["Okay.", "Go on.", "Okay."], engine));
            Assert.Equal(0, await cache.Prepare(["Okay."], engine));
            Assert.Equal(2, engine.Said.Count);
            var again = new PhraseCache(folder).Audio("Okay.", engine);
            Assert.NotNull(again);
            Assert.Equal(24_000, again.SampleRate);
            Assert.InRange(again.Duration, 0.25, 0.4);   // 5 characters at 60 ms, trimmed
            Assert.Null(new PhraseCache(folder).Audio("Okay.", new ToneTts(voiceID: "other")));
        }
        finally { try { Directory.Delete(folder, true); } catch { } }
    }

    [Fact]
    public void TheEnvelopeFollowsWhatIsPlayedNotWhatWasScheduled()
    {
        var envelope = new OutputEnvelope(24_000, automaticTicks: false);
        // 0.5 s of silence, then 0.5 s of tone, recorded at once.
        envelope.Record(Concat(Silence(0.5, 24_000), Tone(0.5, 0.3f, 300, 24_000)), 0);
        double position = 0;
        envelope.SetPositionSource(_ => position);
        position = 0.25 * 24_000;
        Assert.Equal(0, envelope.RawLevel(position));
        Assert.True(envelope.RawLevel(0.75 * 24_000) > 0.5);
        var quiet = envelope.Tick(1.0);
        Assert.True(quiet.Level < 0.05);
        Assert.True(quiet.Playing);
        position = 0.75 * 24_000;
        OutputEnvelope.Reading loud = default;
        for (var i = 0; i < 20; i++) loud = envelope.Tick(1.0 + 0.02 * (i + 1));
        Assert.True(loud.Level > 0.5, $"level {loud.Level}");
        position = 1.5 * 24_000;
        OutputEnvelope.Reading after = default;
        for (var i = 0; i < 60; i++) after = envelope.Tick(2.0 + 0.02 * (i + 1));
        Assert.Equal(0, after.Level);
        Assert.False(after.Playing);
    }

    [Fact]
    public void TheOrbReadsTheLevelAnticipationAndPlayingFromTheSessionsMeter()
    {
        var meter = new VoiceLevelMeter();
        var envelope = new OutputEnvelope(24_000, meter, automaticTicks: false);
        envelope.Record(Concat(Silence(0.5, 24_000), Tone(0.5, 0.3f, 300, 24_000)), 0);
        double position = 0.45 * 24_000;
        envelope.SetPositionSource(_ => position);
        // Just before the sound after silence: the breath the orb leans into.
        for (var i = 0; i < 10; i++) envelope.Tick(1.0 + 0.02 * i);
        Assert.True(meter.Reading.Anticipation > 0.1f, $"anticipation {meter.Reading.Anticipation}");
        Assert.True(meter.Reading.Playing);
        position = 0.8 * 24_000;
        for (var i = 0; i < 30; i++) envelope.Tick(2.0 + 0.02 * i);
        Assert.True(meter.Reading.Level > 0.5f);
        Assert.Equal(meter.Level, meter.Reading.Level);
        position = 2 * 24_000;
        for (var i = 0; i < 80; i++) envelope.Tick(3.0 + 0.02 * i);
        Assert.Equal(VoiceLevelMeter.ReadingType.Silent, meter.Reading);
    }

    [Fact]
    public void TheEnvelopeScalePutsSpeechInTheMiddle()
    {
        var tuning = new OutputEnvelope.Tuning();
        Assert.Equal(0, OutputEnvelope.Normalized(0, tuning));
        Assert.Equal(0, OutputEnvelope.Normalized(MathF.Pow(10, -4.5f), tuning));   // −45 dB
        Assert.InRange(OutputEnvelope.Normalized(MathF.Pow(10, -2.7f), tuning), 0.49, 0.51);   // −27 dB, half way
        Assert.Equal(1, OutputEnvelope.Normalized(1, tuning));
    }

    [Fact]
    public void ASileroWindowScoresAsTheSecondHighestOfItsEight()
    {
        Assert.Equal(0.1f, SileroVoiceModel.SecondHighest([0.1f, 0.1f, 0.9f, 0.1f, 0.1f, 0.1f, 0.1f, 0.1f]));
        Assert.Equal(0.9f, SileroVoiceModel.SecondHighest([0.1f, 0.9f, 0.95f, 0.1f]));
        Assert.Equal(0.7f, SileroVoiceModel.SecondHighest([0.7f]));
    }

    [Fact]
    public void AWavFileKeepsItsSamplesAndRate()
    {
        var path = Path.Combine(Path.GetTempPath(), "og-" + Guid.NewGuid() + ".wav");
        try
        {
            var tone = Tone(0.2, 0.4f, 300, 24_000);
            WavFile.Write(path, tone, 24_000);
            var (samples, rate) = WavFile.Read(path);
            Assert.Equal(24_000, rate);
            Assert.Equal(tone, samples);
        }
        finally { File.Delete(path); }
    }

    [Fact]
    public void TheEmbeddingOfACloneFollowsItsRecordingAndThePack()
    {
        var folder = Path.Combine(Path.GetTempPath(), "og-clone-" + Guid.NewGuid());
        try
        {
            var files = new ClonedVoiceFiles(new AudioPaths(folder));
            var id = Guid.NewGuid();
            files.Write(Tone(0.5, 0.3f, 200, 24_000), id);
            var clip = files.Clip(id);
            var embedding = ClonedVoiceFiles.EmbeddingFile(clip, files.Paths);
            Assert.EndsWith($"-{ClonedVoiceFiles.Pack}.bin", embedding);
            Assert.StartsWith("clone-", Path.GetFileName(embedding));
            File.WriteAllBytes(embedding, [1, 2, 3, 4]);
            files.Delete(id);
            Assert.False(File.Exists(clip));
            Assert.False(File.Exists(embedding));
            // A different recording is a different voice.
            files.Write(Tone(0.5, 0.3f, 250, 24_000), id);
            Assert.NotEqual(embedding, ClonedVoiceFiles.EmbeddingFile(files.Clip(id), files.Paths));
        }
        finally { try { Directory.Delete(folder, true); } catch { } }
    }

    [Fact]
    public void TheMicrophoneSwitchReadsAsAuthorizedWhereThereIsNone()
    {
        // Off Windows there is no switch (and on a Windows with none set, the microphone is allowed).
        if (!OperatingSystem.IsWindows()) Assert.Equal(MicrophoneAuthorization.Authorized, MicrophonePrivacy.Read());
    }
}
