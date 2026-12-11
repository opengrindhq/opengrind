using Avalonia.Controls;
using Avalonia.Threading;
using Avalonia.VisualTree;
using OpenGrind.Core;
using OpenGrind.Session;
using SkiaSharp;
using Xunit;

namespace OpenGrind.App.Tests;

[Collection("AvaloniaHeadless")]
public sealed class SamOrbSkslTests
{
    public SamOrbSkslTests(HeadlessFixture _) { }

    [Fact]
    public void SamOrbShader_CompilesInSkiaWithZeroErrors()
    {
        using var compiled = SKRuntimeEffect.Create(SamOrbShader.Source, out var errors);
        Assert.True(compiled is not null, $"SkSL compilation failed: {errors}");
        var renderer = SamOrbRenderer.Shared;
        Assert.NotNull(renderer);

        var inputs = new OrbInputs
        {
            Mood = SamOrb.MoodType.Listening,
            Dark = true,
            Aura = true,
            Radius = 0.54f,
            Colors = new OrbColors(ColorTheme.Default),
        };
        using var shader = renderer!.CreateGpuShader(OrbMotion.Still(inputs), 128, 128);
        Assert.NotNull(shader);
    }

    [Fact]
    public void SamOrbRenderer_RendersDistinctNonEmptyPremultipliedPixelsAcrossMoodsAndSchemes()
    {
        var renderer = SamOrbRenderer.Shared;
        Assert.NotNull(renderer);

        static int OpaqueCount(OrbPicture pic)
        {
            var count = 0;
            for (var i = 3; i < pic.Bgra.Length; i += 4)
                if (pic.Bgra[i] > 20) count++;
            return count;
        }

        var pics = new Dictionary<(bool Dark, SamOrb.MoodType Mood), OrbPicture>();
        foreach (var dark in new[] { false, true })
        {
            foreach (var mood in Enum.GetValues<SamOrb.MoodType>())
            {
                var inputs = new OrbInputs
                {
                    Mood = mood,
                    Microphone = mood == SamOrb.MoodType.Hearing ? 0.65 : 0,
                    Dark = dark,
                    Aura = true,
                    Radius = 0.54f,
                    Colors = new OrbColors(ColorTheme.Default),
                };
                var pic = renderer!.Image(OrbMotion.Still(inputs), 96, 96);
                Assert.NotNull(pic);
                Assert.Equal(96 * 96 * 4, pic!.Bgra.Length);
                Assert.True(OpaqueCount(pic) > 500, $"Expected visible orb pixels for mood={mood} dark={dark}");
                // Corner pixel outside halo fade should be transparent (alpha 0).
                Assert.Equal(0, pic.Bgra[3]);
                pics[(dark, mood)] = pic;
            }
        }

        // Light vs dark and distinct moods should produce measurably different frames.
        Assert.False(pics[(false, SamOrb.MoodType.Listening)].Bgra.SequenceEqual(pics[(true, SamOrb.MoodType.Listening)].Bgra));
        Assert.False(pics[(true, SamOrb.MoodType.Listening)].Bgra.SequenceEqual(pics[(true, SamOrb.MoodType.Thinking)].Bgra));
        Assert.False(pics[(true, SamOrb.MoodType.Thinking)].Bgra.SequenceEqual(pics[(true, SamOrb.MoodType.Speaking)].Bgra));
    }

    [Fact]
    public void SamOrb_LiveAndStillControlsMountUpdateMoodAndVoiceCleanly()
    {
        HeadlessFixture.OnUi(() =>
        {
            var meter = new VoiceLevelMeter();
            var live = new SamOrb(SamOrb.MoodType.Listening, size: 112, showsAura: true, animated: true) { Voice = meter };
            var still = new SamOrb(SamOrb.MoodType.Thinking, size: 28, showsAura: false, animated: false);
            var host = Ui.Row(24, live, still);
            var win = HeadlessFixture.Mount(host, width: 320, height: 220);
            try
            {
                Dispatcher.UIThread.RunJobs();
                host.UpdateLayout();
                Assert.NotNull(live.GetVisualDescendants().OfType<SamOrbLayerView>().FirstOrDefault());
                Assert.NotNull(still.GetVisualDescendants().OfType<Image>().FirstOrDefault()?.Source);

                live.Mood = SamOrb.MoodType.Speaking;
                live.Level = 0.7;
                still.Mood = SamOrb.MoodType.Hearing;
                Dispatcher.UIThread.RunJobs();
                host.UpdateLayout();
                Assert.Equal(SamOrb.MoodType.Speaking, live.Mood);
                Assert.Equal(0.7, live.Level, precision: 3);
            }
            finally { win.Close(); }
        });
    }
}
