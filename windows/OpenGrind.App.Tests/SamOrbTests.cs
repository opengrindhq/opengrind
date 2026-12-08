using System.Numerics;
using OpenGrind.Session;

namespace OpenGrind.App.Tests;

/// Sam's orb: one form whose parameters ease between states, the voice level driving it while speaking, Windows' animation setting stilling it,
/// and the still pictures the marks and the tour use.
public class SamOrbTests
{
    private const double Frame = 1.0 / 120;

    private static List<OrbUniforms> Run(OrbMotion motion, OrbInputs inputs, double seconds, VoiceLevelMeter.ReadingType? voice = null) =>
        [.. Enumerable.Range(0, (int)(seconds / Frame)).Select(_ => motion.Step(Frame, inputs, voice))];

    /// The largest change of each drawn parameter between two frames.
    private static float LargestStep(List<OrbUniforms> frames) =>
        frames.Zip(frames.Skip(1), (a, b) => new[]
        {
            Math.Abs(a.Scale - b.Scale), Math.Abs(a.Deform - b.Deform), Math.Abs(a.Glow - b.Glow), Math.Abs(a.Hue - b.Hue), Math.Abs(a.Gather - b.Gather),
            Math.Abs(a.Ripple - b.Ripple), Math.Abs(a.Brightness - b.Brightness), Math.Abs(a.Flow - b.Flow), Math.Abs(a.Wobble - b.Wobble),
        }.Max()).DefaultIfEmpty(0).Max();

    [Fact]
    public void EveryChangeOfStateIsAMorphNotACut()
    {
        foreach (var from in OrbMotion.Moods)
        {
            foreach (var to in OrbMotion.Moods.Where(m => m != from))
            {
                // Steady levels throughout: only the state changes.
                var voice = new VoiceLevelMeter.ReadingType(0.6f, 0, true);
                var motion = new OrbMotion(from);
                Run(motion, new OrbInputs { Mood = from, Microphone = 0.5 }, 1, voice);
                var frames = Run(motion, new OrbInputs { Mood = to, Microphone = 0.5 }, 2, voice);
                Assert.True(LargestStep(frames) < 0.03, $"{from} → {to}");
                // And it arrives: two seconds later it looks like the new state.
                var target = OrbMotion.Look(to, 0.6, 0.5);
                Assert.True(Math.Abs((double)frames[^1].Glow - target.Glow * (1 + 4 * target.Breath)) < 0.08 + 4 * target.Breath, $"{from} → {to}");
                Assert.True(Math.Abs((double)frames[^1].Hue - target.Hue) < 0.04, $"{from} → {to}");
            }
        }
    }

    [Fact]
    public void PhasesNeverJumpWhenTheSpeedChanges()
    {
        var motion = new OrbMotion(SamOrb.MoodType.Idle);
        var frames = Run(motion, new OrbInputs { Mood = SamOrb.MoodType.Idle }, 0.5);
        frames.AddRange(Run(motion, new OrbInputs { Mood = SamOrb.MoodType.Speaking }, 1, new VoiceLevelMeter.ReadingType(1, 0, true)));
        // The fastest flow is under 1/s and the fastest wobble under 2/s: per 120 Hz frame, tiny.
        foreach (var (a, b) in frames.Zip(frames.Skip(1)))
        {
            Assert.True(b.Flow >= a.Flow && b.Flow - a.Flow < 0.01);
            Assert.True(b.Wobble >= a.Wobble && b.Wobble - a.Wobble < 0.02);
        }
    }

    [Fact]
    public void SpeakingMovesWithTheVoiceLevel()
    {
        var quiet = new OrbMotion(SamOrb.MoodType.Speaking);
        var loud = new OrbMotion(SamOrb.MoodType.Speaking);
        var silent = Run(quiet, new OrbInputs { Mood = SamOrb.MoodType.Speaking }, 1, new VoiceLevelMeter.ReadingType(0, 0, true));
        var voiced = Run(loud, new OrbInputs { Mood = SamOrb.MoodType.Speaking }, 1, new VoiceLevelMeter.ReadingType(0.9f, 0, true));
        Assert.True(voiced[^1].Scale > silent[^1].Scale + 0.03);
        Assert.True(voiced[^1].Deform > silent[^1].Deform + 0.01);
        Assert.True(voiced[^1].Glow > silent[^1].Glow + 0.2);
        Assert.True(voiced[^1].Level > 0.85);
        // Without a level (a voice the meter got nothing from) speaking still moves, faster than listening.
        var listening = new OrbMotion(SamOrb.MoodType.Listening);
        var calm = Run(listening, new OrbInputs { Mood = SamOrb.MoodType.Listening }, 1);
        var silentFlow = silent[^1].Flow - silent[0].Flow;
        Assert.True(silentFlow > (calm[^1].Flow - calm[0].Flow) * 1.5);
        Assert.Equal(0, silent[^1].Level);
    }

    [Fact]
    public void TheVoiceLevelIsOnlyHeardWhileSpeaking()
    {
        var motion = new OrbMotion(SamOrb.MoodType.Thinking);
        var frames = Run(motion, new OrbInputs { Mood = SamOrb.MoodType.Thinking }, 1, new VoiceLevelMeter.ReadingType(1, 0, true));
        Assert.Equal(0, frames[^1].Level);
    }

    [Fact]
    public void TheLeadInBreathesInBeforeTheFirstSound()
    {
        var waiting = new OrbMotion(SamOrb.MoodType.Speaking);
        var leading = new OrbMotion(SamOrb.MoodType.Speaking);
        var before = Run(waiting, new OrbInputs { Mood = SamOrb.MoodType.Speaking }, 0.5, new VoiceLevelMeter.ReadingType(0, 0, true));
        var lead = Run(leading, new OrbInputs { Mood = SamOrb.MoodType.Speaking }, 0.5, new VoiceLevelMeter.ReadingType(0, 1, true));
        Assert.True(lead[^1].Glow > before[^1].Glow + 0.15);
        Assert.True(lead[^1].Scale < before[^1].Scale);
    }

    [Fact]
    public void HearingRipplesFollowTheMicrophone()
    {
        var soft = new OrbMotion(SamOrb.MoodType.Hearing);
        var loud = new OrbMotion(SamOrb.MoodType.Hearing);
        var a = Run(soft, new OrbInputs { Mood = SamOrb.MoodType.Hearing, Microphone = 0.05 }, 1);
        var b = Run(loud, new OrbInputs { Mood = SamOrb.MoodType.Hearing, Microphone = 0.9 }, 1);
        Assert.True(b[^1].Ripple > a[^1].Ripple + 0.4);
        var listening = new OrbMotion(SamOrb.MoodType.Listening);
        Assert.True(Run(listening, new OrbInputs { Mood = SamOrb.MoodType.Listening, Microphone = 0.9 }, 1)[^1].Ripple == 0,
            "the microphone shows only while the candidate is heard");
    }

    [Fact]
    public void ThinkingGathersLightAndTurns()
    {
        var motion = new OrbMotion(SamOrb.MoodType.Thinking);
        var frames = Run(motion, new OrbInputs { Mood = SamOrb.MoodType.Thinking }, 1);
        Assert.True(frames[^1].Gather > 0.99);
        Assert.NotEqual(frames[0].Swirl, frames[^1].Swirl);
    }

    [Fact]
    public void ReduceMotionStopsTheFlowAndSettles()
    {
        var motion = new OrbMotion(SamOrb.MoodType.Listening);
        var inputs = new OrbInputs { Mood = SamOrb.MoodType.Speaking, ReduceMotion = true };
        var frames = Run(motion, inputs, 3, new VoiceLevelMeter.ReadingType(0.8f, 0, true));
        Assert.True(frames[^1].Flow == frames[0].Flow, "nothing flows");
        Assert.Equal(0, frames[^1].Ripple);
        Assert.True(frames[^1].Deform < 0.01);
        Assert.Equal(0, frames[^1].Level);
        // The state still shows, as light and colour.
        Assert.True(frames[^1].Glow > 0.55);
        Assert.True(Math.Abs(frames[^1].Hue - 0.5) < 0.02);
        var settling = new OrbMotion(SamOrb.MoodType.Listening);
        var still = new OrbInputs { Mood = SamOrb.MoodType.Thinking, ReduceMotion = true };
        Run(settling, still, 4);
        Assert.True(settling.IsSettled(still), "and then stops drawing");
    }

    [Fact]
    public void FullRateOnlyWhileSomethingMovesQuickly()
    {
        var listening = new OrbMotion(SamOrb.MoodType.Listening);
        Run(listening, new OrbInputs { Mood = SamOrb.MoodType.Listening }, 2);
        Assert.False(listening.WantsFullRate);
        var speaking = new OrbMotion(SamOrb.MoodType.Speaking);
        Run(speaking, new OrbInputs { Mood = SamOrb.MoodType.Speaking }, 0.2);
        Assert.True(speaking.WantsFullRate);
        var idle = new OrbMotion(SamOrb.MoodType.Idle);
        Run(idle, new OrbInputs { Mood = SamOrb.MoodType.Speaking }, 0.05);
        Assert.True(idle.WantsFullRate, "a change of state runs at full rate");
    }

    [Fact]
    public void TheUniformsAreTheLayoutTheShaderReads()
    {
        // The shader's cbuffer is a float2, sixteen floats, padding to the next 16 bytes, five float4: 40 floats, which the renderer writes
        // by hand. This is the count of the members it writes.
        var floats = typeof(OrbUniforms).GetProperties().Where(p => p.PropertyType == typeof(float)).Count();
        var vectors = typeof(OrbUniforms).GetProperties().Where(p => p.PropertyType == typeof(Vector4)).Count();
        Assert.Equal(16, floats);
        Assert.Equal(5, vectors);
        Assert.Contains("float4 ice;", SamOrbShader.Source);
    }

    // Pictures: these draw with Direct3D, so they run on Windows (and skip where there is no device).

    private static SamOrbRenderer Renderer()
    {
        Assert.SkipUnless(OperatingSystem.IsWindows(), "the orb draws with Direct3D");
        var renderer = SamOrbRenderer.Shared;
        Assert.SkipWhen(renderer is null, "no Direct3D device here");
        return renderer!;
    }

    [Fact]
    public void TheStillMarkIsTheShadersPictureInBothAppearances()
    {
        var renderer = Renderer();
        var pictures = new Dictionary<bool, OrbPicture>();
        foreach (var dark in new[] { false, true })
        {
            var inputs = new OrbInputs { Mood = SamOrb.MoodType.Speaking, Dark = dark, Aura = false, Radius = 1 / 1.08f };
            var picture = renderer.Image(OrbMotion.Still(inputs), 64, 64)!;
            Assert.Equal(255, picture.Alpha(32, 32));
            Assert.True(picture.Alpha(0, 0) == 0, "no aura: the corners stay clear");
            Assert.True(picture.Blue(32, 32) > picture.Red(32, 32), "indigo, not grey");
            pictures[dark] = picture;
        }
        Assert.NotEqual(pictures[false].Bgra, pictures[true].Bgra);
    }

    [Fact]
    public void TheHaloSpillsOutsideTheSphereOnlyWithTheAura()
    {
        var renderer = Renderer();
        const double size = 100;
        var side = size + 2 * SamOrb.CanvasMargin(size, true);
        var inputs = new OrbInputs { Mood = SamOrb.MoodType.Speaking, Dark = true, Aura = true, Radius = (float)(size / side) };
        var picture = renderer.Image(OrbMotion.Still(inputs), 184, 184)!;
        // Just outside the sphere's edge (radius 50 of 92), the halo.
        Assert.True(picture.Alpha(92 + 56, 92) > 40);
        Assert.True(picture.Alpha(0, 0) == 0, "faded out before the canvas's edge");
    }
}
