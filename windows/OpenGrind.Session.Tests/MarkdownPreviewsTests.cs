namespace OpenGrind.Session.Tests;

/// A room's Markdown files read as formatted text: which ones, and when they go back to source.
public class MarkdownPreviewsTests
{
    /// The project's Markdown files open as reading text, and nothing else does.
    [Fact]
    public void OpensMarkdownAsText()
    {
        var previews = new MarkdownPreviews(["README.md", "docs/Notes.MARKDOWN", "src/App.java", "pom.xml", "notes.txt"]);
        Assert.Equal(["README.md", "docs/Notes.MARKDOWN"], previews.Shown.Order(StringComparer.Ordinal));
        Assert.True(previews.IsShown("README.md"));
        Assert.False(previews.IsShown("src/App.java"));
    }

    /// Markdown is told by the file's own extension.
    [Fact]
    public void MarkdownByExtension()
    {
        Assert.True(MarkdownPreviews.IsMarkdown("README.md"));
        Assert.True(MarkdownPreviews.IsMarkdown("a/b/Guide.Md"));
        Assert.False(MarkdownPreviews.IsMarkdown("README"));
        Assert.False(MarkdownPreviews.IsMarkdown(".md"));
        Assert.False(MarkdownPreviews.IsMarkdown("v1.md/README"));
        Assert.False(MarkdownPreviews.IsMarkdown("app.mdx"));
    }

    /// The switch goes between reading text and source; a code file stays source.
    [Fact]
    public void TogglesMarkdownOnly()
    {
        var previews = new MarkdownPreviews(["README.md", "Main.java"]);
        Assert.False(previews.Toggle("README.md"));
        Assert.False(previews.IsShown("README.md"));
        Assert.True(previews.Toggle("README.md"));
        Assert.True(previews.IsShown("README.md"));
        Assert.False(previews.Toggle("Main.java"));
        Assert.False(previews.IsShown("Main.java"));
    }

    /// A file made in the room starts as source.
    [Fact]
    public void NewFileStartsAsSource()
    {
        var previews = new MarkdownPreviews(["README.md"]);
        Assert.False(previews.IsShown("notes.md"));
        previews.Toggle("notes.md");
        Assert.True(previews.IsShown("notes.md"));
    }

    /// A line asked for in a file shows its source, and says whether it was reading text.
    [Fact]
    public void ShowSourceForALine()
    {
        var previews = new MarkdownPreviews(["README.md"]);
        Assert.True(previews.ShowSource("README.md"));
        Assert.False(previews.IsShown("README.md"));
        Assert.False(previews.ShowSource("README.md"));
    }

    /// A rename keeps the choice while the file is still Markdown; a deleted file drops it.
    [Fact]
    public void RenameAndDelete()
    {
        var previews = new MarkdownPreviews(["README.md", "GUIDE.md"]);
        previews.Renamed("README.md", "docs/README.md");
        Assert.Equal(["GUIDE.md", "docs/README.md"], previews.Shown.Order(StringComparer.Ordinal));
        previews.Renamed("docs/README.md", "docs/README.txt");
        Assert.Equal(["GUIDE.md"], previews.Shown);
        previews.Removed("GUIDE.md");
        Assert.Empty(previews.Shown);
    }
}
