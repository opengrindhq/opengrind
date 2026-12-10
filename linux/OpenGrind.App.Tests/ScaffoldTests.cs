using OpenGrind.App;
using SkiaSharp;

namespace OpenGrind.App.Tests;

public class ScaffoldTests
{
    [Fact]
    public void EmbeddedThemesAndServerResourcesExist()
    {
        var asm = typeof(Program).Assembly;
        using var themes = asm.GetManifestResourceStream("Themes/themes.json");
        using var server = asm.GetManifestResourceStream("formats/server.json");
        Assert.NotNull(themes);
        Assert.NotNull(server);
        Assert.True(themes.Length > 100);
        Assert.True(server.Length > 50);
    }

    [Theory]
    [InlineData("Inter-Regular.ttf")]
    [InlineData("Inter-Medium.ttf")]
    [InlineData("Inter-SemiBold.ttf")]
    [InlineData("Inter-Bold.ttf")]
    [InlineData("CascadiaMono.ttf")]
    [InlineData("FluentSystemIcons-Regular.ttf")]
    [InlineData("FluentSystemIcons-Filled.ttf")]
    [InlineData("OpenGrindSymbols.ttf")]
    public void BundledFontFilesLoadCleanlyWithSkia(string fontFile)
    {
        var path = Path.Combine(AppContext.BaseDirectory, "Assets", "Fonts", fontFile);
        Assert.True(File.Exists(path), $"missing bundled font: {path}");
        using var typeface = SKTypeface.FromFile(path);
        Assert.NotNull(typeface);
        Assert.True(typeface.GlyphCount > 0, $"empty typeface: {fontFile}");
    }

    [Theory]
    [InlineData(16)]
    [InlineData(24)]
    [InlineData(32)]
    [InlineData(48)]
    [InlineData(64)]
    [InlineData(128)]
    [InlineData(256)]
    [InlineData(512)]
    public void BundledPngIconsExistAtEveryHicolorSize(int size)
    {
        var path = Path.Combine(AppContext.BaseDirectory, "Assets", "Icons", $"opengrind-{size}.png");
        Assert.True(File.Exists(path), $"missing icon: {path}");
        using var bitmap = SKBitmap.Decode(path);
        Assert.NotNull(bitmap);
        Assert.Equal(size, bitmap.Width);
        Assert.Equal(size, bitmap.Height);
    }

    [Fact]
    public void SharedEditorAndBoardWebAssetsAreCopiedToOutput()
    {
        Assert.True(Directory.Exists(Path.Combine(AppContext.BaseDirectory, "Resources", "Editor")));
        Assert.True(Directory.Exists(Path.Combine(AppContext.BaseDirectory, "Resources", "Board")));
    }
}
