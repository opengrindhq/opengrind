// Ported in part: the Mac's StatementRendererTests, its tables. The rest of that suite is still to port.
namespace OpenGrind.App.Tests;

public class StatementRendererTests
{
    [Fact]
    public void TablesPadEmptyCellsAndKeepAlignment()
    {
        var html = MarkdownHTML.Render("| day | price |\n|-----|------:|\n| 0 | 9 |\n| 1 |   |\n");
        Assert.Contains("<thead><tr><th>day</th><th class=\"right\">price</th></tr></thead>", html);
        Assert.Contains("<tr><td>0</td><td class=\"right\">9</td></tr>", html);
        // Markdig keeps the empty cell, with its column's alignment, where the Mac's parser drops it and the row is padded.
        Assert.Contains("<tr><td>1</td><td class=\"right\"></td></tr>", html);
    }

    [Fact]
    public void TablesWithOuterPipesHaveNoExtraColumn()
    {
        var html = MarkdownHTML.Render("| Setting | Default |\n|---|---|\n| `zone` | UTC |\n| `ttl` | |\n");
        Assert.Contains("<thead><tr><th>Setting</th><th>Default</th></tr></thead>", html);
        Assert.Contains("<tr><td><code>zone</code></td><td>UTC</td></tr>", html);
        Assert.Contains("<tr><td><code>ttl</code></td><td></td></tr>", html);
    }
}
