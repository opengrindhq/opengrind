using Avalonia.Controls;
using OpenGrind.Core;
using Xunit;

namespace OpenGrind.App.Tests;

[Collection("AvaloniaHeadless")]
public sealed class WebPageAndStatementTests
{
    [Fact]
    public void Rebuilds_AllowsThreePerMinuteThenBlocksUntilWindowResets()
    {
        var now = new DateTimeOffset(2026, 6, 1, 12, 0, 0, TimeSpan.Zero);
        var rebuilds = new WebPage.Rebuilds(() => now);

        Assert.True(rebuilds.Allowed());
        Assert.True(rebuilds.Allowed());
        Assert.True(rebuilds.Allowed());
        Assert.False(rebuilds.Allowed());

        // Still inside 1 minute -> still blocked
        now = now.AddSeconds(30);
        Assert.False(rebuilds.Allowed());

        // Past 1 minute -> counter resets
        now = now.AddSeconds(61);
        Assert.True(rebuilds.Allowed());
    }

    [Fact]
    public void ForScheme_SwitchesDarkAndLightMediaEmbedsMonoWoff2AndUsesInter()
    {
        HeadlessFixture.OnUi(() =>
        {
            var html = StatementHTML.Page(new StatementContent(
                title: "Two Sum",
                markdown: "Return indices of two numbers that add up to `target`.",
                examples: [new Example("nums = [2,7,11,15], target = 9", "[0,1]")],
                constraints: ["2 <= nums.length <= 10^4"]),
                StatementHTML.Style.Inline);

            Palette.Apply(dark: true);
            var dark = WebPage.ForScheme(html, dark: true);
            Assert.Contains("@media all", dark);
            Assert.DoesNotContain("@media (prefers-color-scheme: dark)", dark);
            Assert.Contains("<meta name=\"color-scheme\" content=\"dark\">", dark);
            Assert.Contains("font-src data:", dark);
            Assert.Contains("data:font/woff2;base64,", dark);
            Assert.Contains("font-family: \"Cascadia Mono\"", dark);
            Assert.Contains("\"Inter\"", dark);
            Assert.Contains($"background: #{Palette.Panel.Color.R:X2}{Palette.Panel.Color.G:X2}{Palette.Panel.Color.B:X2}", dark);

            Palette.Apply(dark: false);
            var light = WebPage.ForScheme(html, dark: false);
            Assert.Contains("@media not all", light);
            Assert.Contains("<meta name=\"color-scheme\" content=\"light\">", light);
            Assert.Contains("data:font/woff2;base64,", light);
        });
    }

    [Fact]
    public void Shim_ProxiesWebkitMessageHandlersAndQueuesEarlyMessages()
    {
        Assert.Contains("window.webkit", WebPage.Shim);
        Assert.Contains("messageHandlers", WebPage.Shim);
        Assert.Contains("new Proxy", WebPage.Shim);
        Assert.Contains("postMessage", WebPage.Shim);
        Assert.Contains("checkObjectBound", WebPage.Shim);
        Assert.Contains("pending.push", WebPage.Shim);
    }

    [Fact]
    public void InjectInitScriptTag_InsertsSameOriginScriptBeforeAppBundle()
    {
        const string html = "<!doctype html><html><head><title>Editor</title></head><body><script src=\"editor.js\"></script></body></html>";
        var injected = WebPage.InjectInitScriptTag(html, "tok-42");
        var initIdx = injected.IndexOf("<script src=\"/__opengrind_init.js?og=tok-42\"></script>", StringComparison.Ordinal);
        var bundleIdx = injected.IndexOf("<script src=\"editor.js\"></script>", StringComparison.Ordinal);
        Assert.True(initIdx >= 0 && bundleIdx > initIdx);
        Assert.Equal("tok-42", WebPage.QueryToken("?foo=1&og=tok-42&bar=2"));
    }

    [Fact]
    public void SystemDesignPageView_ExposesCodeAndExpandScripts()
    {
        Assert.Contains("codeLanguage", SystemDesignPageView.CodeScript);
        Assert.Contains("copyCode", SystemDesignPageView.CodeScript);
        Assert.Contains("expandFigure", SystemDesignPageView.ExpandScript);
    }

    [Fact]
    public void JsString_EscapesSpecialCharactersAndScriptClosingTags()
    {
        var escaped = WebPage.JsString("a\"b\\c\nd\r\t</script>\u2028\u2029");
        Assert.Equal("\"a\\\"b\\\\c\\nd\\r\\t\\u003C/script>\\u2028\\u2029\"", escaped);
    }

    [Fact]
    public void ParseBrowserFlags_AlwaysIncludesSoftwareOsrFlagsAndParsesExtraSwitches()
    {
        var defaults = WebPage.BuildCommandLineFlags(null);
        Assert.Contains(defaults, f => f.Key == "disable-lcd-text");
        Assert.Contains(defaults, f => f.Key == "disable-dev-shm-usage");
        Assert.Contains(defaults, f => f.Key == "disable-gpu");
        Assert.Contains(defaults, f => f.Key == "disable-gpu-compositing");

        var flags = WebPage.BuildCommandLineFlags("--disable-gpu --ozone-platform=wayland");
        Assert.Equal(1, flags.Count(f => f.Key == "disable-gpu"));
        Assert.Contains(flags, f => f.Key == "ozone-platform" && f.Value == "wayland");
    }

    [Fact]
    public void ResolveAssetFile_BlocksPathTraversalAndMapsMimeTypes()
    {
        var tempDir = Path.Combine(Path.GetTempPath(), $"og-web-assets-{Guid.NewGuid():N}");
        Directory.CreateDirectory(Path.Combine(tempDir, "assets"));
        try
        {
            var index = Path.Combine(tempDir, "index.html");
            var bundle = Path.Combine(tempDir, "assets", "app.js");
            File.WriteAllText(index, "<html></html>");
            File.WriteAllText(bundle, "console.log(1);");

            Assert.Equal(Path.GetFullPath(index), WebPage.ResolveAssetFile(tempDir, "/"));
            Assert.Equal(Path.GetFullPath(bundle), WebPage.ResolveAssetFile(tempDir, "/assets/app.js?v=1"));
            Assert.Null(WebPage.ResolveAssetFile(tempDir, "/../etc/passwd"));
            Assert.Null(WebPage.ResolveAssetFile(tempDir, "/%2e%2e/secret.txt"));

            Assert.Equal("text/html", WebPage.MimeTypeFor(".html"));
            Assert.Equal("application/javascript", WebPage.MimeTypeFor(".js"));
            Assert.Equal("text/css", WebPage.MimeTypeFor(".css"));
            Assert.Equal("font/woff2", WebPage.MimeTypeFor(".woff2"));
            Assert.Equal("image/svg+xml", WebPage.MimeTypeFor(".svg"));
            Assert.Equal("application/wasm", WebPage.MimeTypeFor(".wasm"));

            var extracted = WebPage.ExtractFallbackText(
                "<!doctype html><html><head><style>:root { color: red; }</style><script>alert(1)</script></head><body><p>Hello &amp; welcome.</p><p>Second line.</p></body></html>");
            Assert.DoesNotContain(":root", extracted);
            Assert.DoesNotContain("alert", extracted);
            Assert.Equal("Hello & welcome.\n\nSecond line.", extracted);
        }
        finally
        {
            try { Directory.Delete(tempDir, recursive: true); } catch { }
        }
    }

    [Fact]
    public void PageTheme_FillsSlotAndComputesMixedAndRgbaColors()
    {
        var html = $"<head>{PageTheme.Slot}</head>";
        var filled = PageTheme.Fill(html, ":root { --accent: #4E5DF5; }");
        Assert.Equal("<head><style id=\"og-theme\">:root { --accent: #4E5DF5; }</style></head>", filled);

        var accent = CSSColor.Parse("#FFFFFF")!;
        Assert.Equal("#808080", PageTheme.Mixed(accent, "#000000", 0.5));
        Assert.Equal("rgba(255, 255, 255, 0.5)", PageTheme.Rgba(accent, 0.5));
    }

    [Fact]
    public void StatementView_MountsInlineAndPaneAndRespectsReadingAttachedProperty()
    {
        HeadlessFixture.OnUi(() =>
        {
            var content = new StatementContent(
                title: "Merge Intervals",
                overview: "Combine overlapping intervals into disjoint ranges.",
                markdown: "Given an array of `intervals`, merge all overlapping intervals.",
                examples: [new Example("[[1,3],[2,6],[8,10]]", "[[1,6],[8,10]]", "Intervals [1,3] and [2,6] overlap.")],
                constraints: ["1 <= intervals.length <= 10^4"]);

            var inlineView = new StatementView(content, StatementHTML.Style.Inline);
            var paneView = new StatementView(content, StatementHTML.Style.Pane);
            var readingHost = new Grid();
            StatementView.SetReading(readingHost, true);
            var readingChild = new StatementView(content, StatementHTML.Style.Pane);
            readingHost.Children.Add(readingChild);

            var host = new StackPanel { Children = { inlineView, paneView, readingHost } };
            var window = HeadlessFixture.Mount(host, width: 900, height: 700);
            try
            {
                Assert.True(StatementView.ReadsAround(readingChild));
                Assert.False(StatementView.ReadsAround(paneView));
                Assert.Contains("Merge Intervals", inlineView.CurrentHtml);
                Assert.Contains("reading", readingChild.CurrentHtml);
            }
            finally
            {
                window.Close();
            }
        });
    }
}
