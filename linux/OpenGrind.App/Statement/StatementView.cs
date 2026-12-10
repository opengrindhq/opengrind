using System.Text.Json;
using System.Text.RegularExpressions;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Xilium.CefGlue.Avalonia;

namespace OpenGrind.App;

/// Problem statement drawn by `StatementHTML` inside an embedded CEF OSR view (or a clean native text fallback
/// when running inside headless unit tests with CEF disabled).
public sealed class StatementView : UserControl
{
    public static readonly AttachedProperty<bool> ReadingProperty =
        AvaloniaProperty.RegisterAttached<StatementView, Control, bool>("Reading", defaultValue: false);

    public static bool GetReading(Control element) => element.GetValue(ReadingProperty);
    public static void SetReading(Control element, bool value) => element.SetValue(ReadingProperty, value);

    private readonly StatementContent content;
    private readonly StatementHTML.Style style;
    private readonly StatementWebView web;

    public string CurrentHtml => web.CurrentHtml;

    public StatementView(StatementContent content, StatementHTML.Style style = StatementHTML.Style.Inline, StatementHTML.Size size = StatementHTML.Size.Regular)
    {
        this.content = content;
        this.style = style;
        var page = StatementHTML.Page(content, style, size);
        web = new StatementWebView(page, fitsContent: style == StatementHTML.Style.Inline, fallbackContent: content);
        if (style == StatementHTML.Style.Inline)
        {
            web.Height = EstimatedHeight;
            web.HeightChanged += height => web.Height = height;
        }
        Content = web;
        Focusable = false;

        if (size == StatementHTML.Size.Regular)
        {
            AttachedToVisualTree += (_, _) =>
            {
                if (SizeAround() == StatementHTML.Size.Reading)
                    web.Show(StatementHTML.Page(content, style, StatementHTML.Size.Reading));
            };
        }
    }

    private StatementHTML.Size SizeAround() => ReadsAround(this) ? StatementHTML.Size.Reading : StatementHTML.Size.Regular;

    public static bool ReadsAround(Control element)
    {
        for (var parent = element.GetVisualParent(); parent is not null; parent = parent.GetVisualParent())
            if (parent is Control control && GetReading(control)) return true;
        return false;
    }

    private double EstimatedHeight
    {
        get
        {
            var lines = content.Markdown.Length / 70.0 + content.Examples.Count * 5 + content.Constraints.Count;
            return lines * 22 + content.Figures.Count * 230 + 20;
        }
    }
}

/// Embedded CEF OSR view for a statement HTML page, with inline auto-height measurement, wheel forwarding,
/// crash-loop recovery, and live appearance/accent updates.
public sealed partial class StatementWebView : Grid
{
    public const string MeasureScript = """
        (() => {
          const doc = document.getElementById('doc');
          if (!doc) { return; }
          const post = () => window.webkit.messageHandlers.statementHeight.postMessage(Math.ceil(doc.getBoundingClientRect().height));
          new ResizeObserver(post).observe(doc);
          post();
        })();
        """;

    public const string WheelScript = """
        window.addEventListener('wheel', (event) => {
          event.preventDefault();
          window.webkit.messageHandlers.scrollWheel.postMessage(event.deltaY);
        }, { passive: false });
        """;

    private readonly string pageId = $"statement-{Guid.NewGuid():N}.html";
    private readonly WebPage.Rebuilds rebuilds = new();
    private readonly PageThemeFollower follower = new();
    private readonly WebPage.Leaving leaving = new();
    private readonly bool fitsContent;
    private readonly StatementContent? fallbackContent;

    private AvaloniaCefBrowser? browser;
    private bool starting;
    private string html;
    private string? loadedHtml;
    private bool loadedDark;
    private int loadVersion;
    private DateTimeOffset? started;
    private bool counted;
    private double height;
    private DispatcherTimer? heightTimeout;

    public event Action<double>? HeightChanged;
    public string CurrentHtml => html;

    public StatementWebView(string html, bool fitsContent, StatementContent? fallbackContent = null)
    {
        this.html = html;
        this.fitsContent = fitsContent;
        this.fallbackContent = fallbackContent;

        AttachedToVisualTree += (_, _) =>
        {
            leaving.Cancel();
            Start();
        };
        DetachedFromVisualTree += (_, _) =>
        {
            Palette.Changed -= Restyle;
            heightTimeout?.Stop();
            heightTimeout = null;
            Done();
            leaving.Begin(this, () => starting, ReleaseBrowser);
        };
    }

    private void Start()
    {
        Palette.Changed -= Restyle;
        Palette.Changed += Restyle;
        if (browser is not null || starting) return;

        if (!WebPage.UseEmbeddedBrowser || !WebPage.EnsureInitialized())
        {
            ShowFallback();
            return;
        }

        Begin();
        starting = true;
        try
        {
            var made = new AvaloniaCefBrowser();
            if (!WebPage.Prepare(made, "Problem statement", Received, onRenderProcessTerminated: Rebuild))
            {
                Done();
                ShowFallback();
                return;
            }
            browser = made;
            Children.Clear();
            Children.Add(made);

            made.LoadEnd += (_, e) =>
            {
                if (!e.Frame.IsMain) return;
                Dispatcher.UIThread.Post(async () =>
                {
                    if (!ReferenceEquals(browser, made)) return;
                    follower.IsLoading = false;
                    if (started is { } at)
                    {
                        Log.Notice($"Statement page drawn in {(int)(DateTimeOffset.Now - at).TotalMilliseconds} ms");
                        started = null;
                    }
                    try
                    {
                        made.ExecuteJavaScript(WebPage.Shim);
                        if (ScrollBars.WebScript is { } sb) made.ExecuteJavaScript(sb);
                        await WebPage.FontsReady(made);
                        if (!ReferenceEquals(browser, made)) return;
                        if (fitsContent)
                        {
                            made.ExecuteJavaScript(MeasureScript);
                            made.ExecuteJavaScript(WheelScript);
                            ArmHeightTimeout();
                        }
                    }
                    catch (Exception ex) { Log.Error($"Statement page scripts failed: {ex.Message}"); }
                    if (!ReferenceEquals(browser, made)) return;
                    follower.Sync(made, StatementHTML.ThemeCSS);
                    if (!fitsContent) Done();
                });
            };

            Load();
        }
        catch (Exception ex)
        {
            Log.Error($"Statement page CEF creation failed: {ex.Message}");
            ReleaseBrowser();
            Done();
            ShowFallback();
        }
        finally
        {
            starting = false;
        }
    }

    private void ArmHeightTimeout()
    {
        heightTimeout?.Stop();
        heightTimeout = new DispatcherTimer { Interval = TimeSpan.FromSeconds(2) };
        heightTimeout.Tick += (_, _) =>
        {
            heightTimeout?.Stop();
            Done();
        };
        heightTimeout.Start();
    }

    private void ReleaseBrowser()
    {
        heightTimeout?.Stop();
        heightTimeout = null;
        WebPage.UnregisterPage(pageId);
        if (browser is null) return;
        var old = browser;
        browser = null;
        loadedHtml = null;
        Children.Remove(old);
        try { old.Dispose(); } catch { }
    }

    private void Rebuild()
    {
        if (!Dispatcher.UIThread.CheckAccess())
        {
            Dispatcher.UIThread.Post(Rebuild);
            return;
        }
        if (!rebuilds.Allowed())
        {
            Log.Error("Statement page's browser keeps ending; leaving as-is");
            Done();
            return;
        }
        Begin();
        DispatcherTimer.RunOnce(() =>
        {
            ReleaseBrowser();
            if (this.IsAttachedToVisualTree()) Start();
            else Done();
        }, TimeSpan.FromMilliseconds(300));
    }

    public void Show(string page)
    {
        html = page;
        if (browser is not null) Load();
        else if (Children.Count > 0) ShowFallback();
    }

    private void Load()
    {
        if (browser is null) return;
        if (loadedHtml == html && loadedDark == Palette.IsDark)
        {
            follower.Follow(ColorTheme.Current, browser, StatementHTML.ThemeCSS);
            return;
        }
        loadedHtml = html;
        loadedDark = Palette.IsDark;
        started = DateTimeOffset.Now;
        follower.Loaded(ColorTheme.Current);
        follower.IsLoading = true;
        var rendered = WebPage.ForScheme(PageTheme.Fill(html, StatementHTML.ThemeCSS(ColorTheme.Current)), loadedDark);
        var url = WebPage.RegisterPage(pageId, rendered);
        browser.Address = $"{url}?v={++loadVersion}";
    }

    private void Restyle()
    {
        if (browser is not null) Load();
    }

    private void Received(string name, JsonElement body)
    {
        switch (name)
        {
            case "statementHeight":
                if (body.ValueKind != JsonValueKind.Number) return;
                var value = body.GetDouble();
                if (value <= 0 || double.IsInfinity(value) || double.IsNaN(value)) return;
                if (Math.Abs(height - value) > 0.5)
                {
                    height = value;
                    HeightChanged?.Invoke(value);
                }
                Done();
                break;
            case "scrollWheel":
                if (body.ValueKind != JsonValueKind.Number) return;
                if (Ancestor<ScrollViewer>() is { } scroller)
                    scroller.Offset = new Vector(scroller.Offset.X, Math.Max(0, scroller.Offset.Y + body.GetDouble()));
                break;
        }
    }

    private T? Ancestor<T>() where T : Visual
    {
        for (var parent = this.GetVisualParent(); parent is not null; parent = parent.GetVisualParent())
            if (parent is T found) return found;
        return null;
    }

    private void ShowFallback()
    {
        Height = double.NaN;
        Children.Clear();
        var column = new StackPanel { Spacing = 10, Margin = fitsContent ? default : new Thickness(20, 12, 20, 24) };
        if (fallbackContent is { } c)
        {
            if (c.Title is { Length: > 0 } title)
                column.Children.Add(Ui.Text(title, 19, Palette.Label, FontWeight.Bold));
            if (c.Overview is { Length: > 0 } overview)
            {
                var box = Ui.Text(overview, 13.5, Palette.Label, FontWeight.Medium);
                box.TextWrapping = TextWrapping.Wrap;
                column.Children.Add(new Border
                {
                    Background = Palette.AccentTint,
                    CornerRadius = new CornerRadius(8),
                    Padding = new Thickness(12, 10, 12, 10),
                    Child = box,
                });
            }
            if (c.Markdown.Length > 0)
                AddMarkdownBlocks(column, c.Markdown);
            for (var i = 0; i < c.Examples.Count; i++)
            {
                var ex = c.Examples[i];
                var body = Ui.Text($"Input: {ex.Input}\nOutput: {ex.Output}", 12, Palette.Label, mono: true);
                body.TextWrapping = TextWrapping.Wrap;
                column.Children.Add(Ui.Column(4, new SectionLabel($"Example {i + 1}"), new Border
                {
                    Background = Palette.Sunken,
                    BorderBrush = Palette.Line,
                    BorderThickness = new Thickness(1),
                    CornerRadius = new CornerRadius(8),
                    Padding = new Thickness(12, 10, 12, 10),
                    Child = body,
                }));
            }
            if (c.Constraints.Count > 0)
            {
                var list = new StackPanel { Spacing = 4 };
                list.Children.Add(new SectionLabel("Constraints"));
                foreach (var constraint in c.Constraints)
                    list.Children.Add(Ui.Text(Format.Constraint(constraint), 11.5, Palette.Label2, mono: true));
                column.Children.Add(list);
            }
        }
        else
        {
            var plain = PlainTextRegex().Replace(html, " ").Trim();
            var text = Ui.Text(plain, 13.5, Palette.Label);
            text.TextWrapping = TextWrapping.Wrap;
            column.Children.Add(text);
        }
        Children.Add(fitsContent ? column : new ScrollViewer { Content = column });
    }

    private static void AddMarkdownBlocks(StackPanel column, string markdown)
    {
        var lines = markdown.Replace("\r\n", "\n", StringComparison.Ordinal).Split('\n');
        var i = 0;
        while (i < lines.Length)
        {
            var line = lines[i].TrimEnd();
            if (line.Length == 0) { i++; continue; }
            if (line.StartsWith("```", StringComparison.Ordinal))
            {
                i++;
                var code = new List<string>();
                while (i < lines.Length && !lines[i].TrimStart().StartsWith("```", StringComparison.Ordinal))
                {
                    code.Add(lines[i]);
                    i++;
                }
                if (i < lines.Length) i++;
                var block = Ui.Text(string.Join("\n", code), 12.5, Palette.Label, mono: true);
                block.TextWrapping = TextWrapping.Wrap;
                column.Children.Add(new Border
                {
                    Background = Palette.Sunken,
                    BorderBrush = Palette.Line,
                    BorderThickness = new Thickness(1),
                    CornerRadius = new CornerRadius(8),
                    Padding = new Thickness(12, 10, 12, 10),
                    Child = block,
                });
            }
            else if (line.StartsWith('#'))
            {
                var heading = line.TrimStart('#').Trim();
                var label = Ui.Text(heading, 14.5, Palette.Label, FontWeight.SemiBold);
                label.TextWrapping = TextWrapping.Wrap;
                label.Margin = new Thickness(0, 6, 0, 0);
                column.Children.Add(label);
                i++;
            }
            else if (line.StartsWith("- ", StringComparison.Ordinal) || line.StartsWith("* ", StringComparison.Ordinal))
            {
                var bullet = Ui.Text("•  " + line[2..].Replace("`", "", StringComparison.Ordinal), 13, Palette.Label2);
                bullet.TextWrapping = TextWrapping.Wrap;
                bullet.Margin = new Thickness(6, 0, 0, 0);
                column.Children.Add(bullet);
                i++;
            }
            else
            {
                var para = new List<string> { line };
                i++;
                while (i < lines.Length && lines[i].Trim().Length > 0 && !lines[i].StartsWith('#') && !lines[i].StartsWith("```", StringComparison.Ordinal) && !lines[i].StartsWith("- ", StringComparison.Ordinal))
                {
                    para.Add(lines[i].TrimEnd());
                    i++;
                }
                var text = Ui.Text(string.Join(" ", para).Replace("`", "", StringComparison.Ordinal), 13.5, Palette.Label);
                text.TextWrapping = TextWrapping.Wrap;
                column.Children.Add(text);
            }
        }
    }

    [GeneratedRegex("<[^>]+>")]
    private static partial Regex PlainTextRegex();

    private void Begin()
    {
        if (counted) return;
        counted = true;
        WebPage.Loading += 1;
    }

    private void Done()
    {
        if (!counted) return;
        counted = false;
        WebPage.Loading -= 1;
    }
}
