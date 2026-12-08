using OpenGrind.App;

namespace OpenGrind.App.Tests;

/// A system design drawing on disk.
public class DrawingFileTests
{
    [Fact]
    public void ADrawingIsKeptWholeInItsFolderAndReplacedByTheNext()
    {
        using var temp = new TemporaryFolder();
        var file = System.IO.Path.Combine(temp.Path, "system-design", "hld-sketch.excalidraw");
        Assert.Null(DrawingFile.Save("first", file));
        Assert.Equal("first", File.ReadAllText(file));
        Assert.Null(DrawingFile.Save("second, longer", file));
        Assert.Equal("second, longer", File.ReadAllText(file));
        var beside = Directory.GetFiles(System.IO.Path.GetDirectoryName(file)!).Select(System.IO.Path.GetFileName);
        Assert.Equal(["hld-sketch.excalidraw"], beside);
    }

    [Fact]
    public void ADrawingThatCannotBeKeptSaysSo()
    {
        using var temp = new TemporaryFolder();
        // A file where the drawings' folder should be: nothing can be written under it.
        var blocked = System.IO.Path.Combine(temp.Path, "blocked");
        File.WriteAllBytes(blocked, []);
        var words = DrawingFile.Save("scene", System.IO.Path.Combine(blocked, "system-design", "hld-sketch.excalidraw"));
        Assert.NotNull(words);
        Assert.Contains("couldn't be saved", words);
    }
}
