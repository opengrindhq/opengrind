using OpenGrind.Speech;

namespace OpenGrind.Speech.Tests;

/// Twin of the Mac's `VoiceClipTests`: what a voice is cloned from: too short, silent, too quiet, a long clip's 10 s window, and the trimming
/// and levelling before it is saved. Its upload reads a WAV file only.
public class VoiceClipTests
{
    private const double Rate = VoiceClip.SampleRate;

    /// Syllables of a voiced buzz at `amplitude`, 0.2 s apart with a pause every fourth.
    public static float[] Speech(double seconds, float amplitude = 0.3f, double rate = Rate) =>
        Enumerable.Range(0, (int)(seconds * rate)).Select(index =>
        {
            var t = index / rate;
            var word = t % 1.0;
            var syllable = word % 0.2;
            if (!(word < 0.8 && syllable < 0.16)) return 0f;
            return amplitude * (float)(Math.Sin(Math.PI * syllable / 0.16) * Math.Sin(2 * Math.PI * 160 * t));
        }).ToArray();

    public static float[] Silence(double seconds, double rate = Rate) => new float[(int)(seconds * rate)];

    [Fact]
    public void AGoodClipHasNoProblem() => Assert.Null(VoiceClip.Problem(Speech(8)));

    [Fact]
    public void UnderThreeSecondsOfSpeechIsTooShort()
    {
        // Long enough as a file, but the speech in it spans two seconds.
        var clip = Silence(2).Concat(Speech(2)).Concat(Silence(3)).ToArray();
        var problem = Assert.IsType<VoiceClip.ProblemType.TooShort>(VoiceClip.Problem(clip));
        Assert.True(Math.Abs(problem.Seconds - 1.8) < 0.1, "the span from the first syllable to the last");
        Assert.Contains("at least 3 seconds", new VoiceClip.ProblemType.TooShort(problem.Seconds).Message);
    }

    [Fact]
    public void SilenceAndFaintNoiseAreSilent()
    {
        Assert.Equal(new VoiceClip.ProblemType.Silent(), VoiceClip.Problem(Silence(8)));
        var random = new Random(7);
        var hiss = Enumerable.Range(0, (int)(8 * Rate)).Select(_ => (float)(random.NextDouble() * 0.001 - 0.0005)).ToArray();
        Assert.Equal(new VoiceClip.ProblemType.Silent(), VoiceClip.Problem(hiss));
        Assert.Equal(new VoiceClip.ProblemType.Silent(), VoiceClip.Problem([]));
    }

    [Fact]
    public void SpeechFarFromTheMicrophoneIsTooQuiet()
    {
        // Above the speech threshold (−45 dBFS), below what carries a voice (−38).
        var clip = Speech(8, 0.014f);
        var analysis = VoiceClip.Analyze(clip);
        Assert.True(analysis.SpeechSeconds > 1);
        Assert.True(analysis.Loudness < -38 && analysis.Loudness > -45);
        Assert.Equal(new VoiceClip.ProblemType.TooQuiet(), VoiceClip.Problem(analysis));
    }

    [Fact]
    public void ALongClipIsCutToTheChosenTenSeconds()
    {
        // 12 s of silence, then 13 s of speech: the first 10 s would be silent.
        var clip = Silence(12).Concat(Speech(13)).ToArray();
        Assert.Equal(15, VoiceClip.LatestStart(25));
        Assert.Equal((15.0, 25.0), VoiceClip.Window(20, 25)); // a start past the end is pulled back
        Assert.Equal((0.0, 10.0), VoiceClip.Window(-3, 25));
        Assert.Equal((0.0, 6.0), VoiceClip.Window(0, 6)); // a short clip is used whole
        Assert.Throws<VoiceClip.ProblemType.Silent>(() => VoiceClip.Prepare(clip, start: 0));
        var prepared = VoiceClip.Prepare(clip, start: 12.5);
        var seconds = prepared.Length / Rate;
        Assert.True(seconds <= VoiceClip.MaximumSeconds);
        Assert.True(seconds > 9.5);
    }

    [Fact]
    public void SilenceIsTrimmedOffTheEnds()
    {
        var clip = Silence(1.5).Concat(Speech(5)).Concat(Silence(2)).ToArray();
        var prepared = VoiceClip.Prepare(clip);
        var seconds = prepared.Length / Rate;
        // The speech spans 0–4.76 s of its 5 s (the last word ends early); 0.15 s kept each side.
        Assert.True(Math.Abs(seconds - (4.76 + 0.3)) < 0.06, $"{seconds} s");
    }

    [Fact]
    public void QuietSpeechIsRaisedAndLoudSpeechLeftAlone()
    {
        static float Peak(float[] x) => x.Max(Math.Abs);
        var quiet = VoiceClip.Prepare(Speech(6, 0.1f));
        Assert.True(Math.Abs(Peak(quiet) - 0.89) < 0.01, "raised to −1 dBFS");
        var faint = VoiceClip.Prepare(Speech(6, 0.025f));
        Assert.True(Math.Abs(Peak(faint) - 0.25) < 0.01, "by 20 dB at most");
        var loud = VoiceClip.Prepare(Speech(6, 0.95f));
        Assert.True(Math.Abs(Peak(loud) - 0.95) < 0.01, "never lowered");
    }

    [Fact]
    public void OtherRatesAreResampledTo24kHz()
    {
        var prepared = VoiceClip.Prepare(Speech(12, rate: 48_000), inputRate: 48_000);
        var seconds = prepared.Length / Rate;
        // The 10 s window at 24 kHz; its last word ends at 9.76 s, 0.15 s kept after it.
        Assert.True(Math.Abs(seconds - 9.91) < 0.03, $"{seconds} s");
    }

    [Fact]
    public void SavesAs24kHzMonoAndReadsBack()
    {
        var directory = Path.Combine(Path.GetTempPath(), $"opengrind-clip-{Guid.NewGuid()}");
        try
        {
            var path = Path.Combine(directory, "clones", "a.wav");
            var clip = VoiceClip.Prepare(Speech(6));
            VoiceClip.Write(clip, path);
            var read = VoiceClip.Read(path);
            Assert.True(read.Length == clip.Length, $"{read.Length} of {clip.Length} frames");
            for (var i = 0; i < clip.Length; i++) Assert.True(Math.Abs(read[i] - clip[i]) < 1e-4);
        }
        finally { try { Directory.Delete(directory, true); } catch { } }
    }

    [Fact]
    public void AFileThatIsNotAWavIsRefused()
    {
        var path = Path.Combine(Path.GetTempPath(), $"opengrind-clip-{Guid.NewGuid()}.mp3");
        File.WriteAllBytes(path, new byte[200]);
        try { Assert.Throws<InvalidDataException>(() => VoiceClip.Read(path)); }
        finally { File.Delete(path); }
    }
}
