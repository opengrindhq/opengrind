using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Xilium.CefGlue.Avalonia;

namespace OpenGrind.App;

/// A diagram opened in its modal over the app.
public sealed record ExpandedFigure(string Svg, string Caption)
{
    public string Id => Svg;
}

/// Embedded CEF OSR view for a System Design, Build, Codebase, or Approach solution HTML page,
/// with live theme/appearance syncing, code-language/copy/expandFigure JS bridge, and headless fallback.
public sealed partial class SystemDesignPageView : Grid
{
    public const string CodeScript = """
        document.querySelectorAll('.codeblock').forEach((block) => {
          block.querySelectorAll('.langs button').forEach((button) => {
            button.addEventListener('click', () => {
              const lang = button.dataset.lang;
              document.querySelectorAll('.codeblock').forEach((other) => {
                const lacks = other.querySelector('.lacks');
                if (!other.querySelector('pre.sol[data-lang="' + lang + '"]')) {
                  const shown = other.querySelector('.langs button.on, .one');
                  if (lacks && shown) {
                    lacks.textContent = 'No ' + button.textContent + ' version; shown in ' + shown.textContent;
                    lacks.hidden = false;
                  }
                  return;
                }
                if (lacks) { lacks.hidden = true; }
                other.querySelectorAll('pre.sol, .langs button').forEach((el) => el.classList.toggle('on', el.dataset.lang === lang));
              });
              window.webkit.messageHandlers.codeLanguage.postMessage(lang);
            });
          });
          const copy = block.querySelector('.copy');
          if (!copy) { return; }
          copy.addEventListener('click', () => {
            const shown = block.querySelector('pre.sol.on');
            if (!shown) { return; }
            window.webkit.messageHandlers.copyCode.postMessage(shown.innerText);
            copy.textContent = 'Copied';
            setTimeout(() => { copy.textContent = 'Copy'; }, 1500);
          });
        });
        """;

    public const string ExpandScript = """
        document.querySelectorAll('figure').forEach((figure) => {
          const svg = figure.querySelector('svg.sd');
          if (!svg) { return; }
          const button = document.createElement('button');
          button.className = 'expand';
          button.textContent = 'Expand';
          button.addEventListener('click', () => {
            const caption = figure.querySelector('figcaption');
            window.webkit.messageHandlers.expandFigure.postMessage({ svg: svg.outerHTML, caption: caption ? caption.textContent : '' });
          });
          figure.appendChild(button);
        });
        """;

    private readonly string pageId = $"solution-{Guid.NewGuid():N}.html";
    private readonly WebPage.Rebuilds rebuilds = new();
    private readonly PageThemeFollower follower = new();
    private readonly WebPage.Leaving leaving = new();
    private readonly Action<ExpandedFigure> onExpand;
    private readonly Action<string> onLanguage;
    private AvaloniaCefBrowser? browser;
    private bool starting;
    private string html;
    private string? loadedHtml;
    private bool loadedDark;
    private int loadVersion;
    private double zoom;
    private bool counted;

    public string CurrentHtml => html;

    public SystemDesignPageView(string html, Action<ExpandedFigure>? onExpand = null, Action<string>? onLanguage = null, double zoom = 1)
    {
        this.html = html;
        this.onExpand = onExpand ?? (_ => { });
        this.onLanguage = onLanguage ?? (_ => { });
        this.zoom = zoom;

        AttachedToVisualTree += (_, _) =>
        {
            leaving.Cancel();
            Start();
        };
        DetachedFromVisualTree += (_, _) =>
        {
            Palette.Changed -= Restyle;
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
            if (!WebPage.Prepare(made, "Solution page", Received, onRenderProcessTerminated: Rebuild))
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
                Dispatcher.UIThread.Post(() => _ = OnLoadEndAsync(made));
            };

            Load();
        }
        catch (Exception ex)
        {
            Log.Error($"Solution page CEF creation failed: {ex.Message}");
            ReleaseBrowser();
            Done();
            ShowFallback();
        }
        finally
        {
            starting = false;
        }
    }

    private async Task OnLoadEndAsync(AvaloniaCefBrowser made)
    {
        if (!ReferenceEquals(browser, made)) return;
        follower.IsLoading = false;
        try
        {
            made.ExecuteJavaScript(WebPage.Shim);
            if (ScrollBars.WebScript is { } sb) made.ExecuteJavaScript(sb);
            await WebPage.FontsReady(made);
            if (!ReferenceEquals(browser, made)) return;
            made.ExecuteJavaScript(ExpandScript);
            made.ExecuteJavaScript(CodeScript);
            if (Math.Abs(zoom - 1) > 0.001) ApplyZoom(zoom);
        }
        catch (Exception ex) { Log.Error($"Solution page scripts failed: {ex.Message}"); }
        if (!ReferenceEquals(browser, made)) return;
        follower.Sync(made, SystemDesignChapter.ThemeCSS);
        Done();
    }

    private void ReleaseBrowser()
    {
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
            Log.Error("Solution page's browser keeps ending; leaving as-is");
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

    public double Zoom
    {
        set
        {
            zoom = value;
            ApplyZoom(value);
        }
    }

    private void ApplyZoom(double value)
    {
        if (browser is null) return;
        try { browser.ExecuteJavaScript($"document.documentElement.style.zoom = '{value.ToString(CultureInfo.InvariantCulture)}';"); }
        catch { }
    }

    private void Load()
    {
        if (browser is null) return;
        if (loadedHtml == html && loadedDark == Palette.IsDark)
        {
            follower.Follow(ColorTheme.Current, browser, SystemDesignChapter.ThemeCSS);
            return;
        }
        loadedHtml = html;
        loadedDark = Palette.IsDark;
        follower.Loaded(ColorTheme.Current);
        follower.IsLoading = true;
        var rendered = WebPage.ForScheme(PageTheme.Fill(html, SystemDesignChapter.ThemeCSS(ColorTheme.Current)), loadedDark);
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
            case "codeLanguage":
                if (body.ValueKind == JsonValueKind.String) onLanguage(body.GetString() ?? "");
                break;
            case "copyCode":
                if (body.ValueKind != JsonValueKind.String) return;
                var text = body.GetString() ?? "";
                if (TopLevel.GetTopLevel(this)?.Clipboard is { } clip) _ = CopyCodeSafe(clip, text);
                break;
            case "expandFigure":
                if (body.ValueKind != JsonValueKind.Object || !body.TryGetProperty("svg", out var svg) || svg.GetString() is not { } svgText) return;
                var caption = body.TryGetProperty("caption", out var c) ? c.GetString() ?? "" : "";
                onExpand(new ExpandedFigure(svgText, caption));
                break;
        }
    }

    private static async Task CopyCodeSafe(Avalonia.Input.Platform.IClipboard clipboard, string text)
    {
        try { await clipboard.SetTextAsync(text); }
        catch (Exception ex) { Log.Error($"Copy solution code failed: {ex.Message}"); }
    }

    private void ShowFallback()
    {
        Children.Clear();
        var plain = WebPage.ExtractFallbackText(html);
        if (plain.Length > 4000) plain = plain[..4000];
        var text = Ui.Text(plain, 14, Palette.Label);
        text.TextWrapping = TextWrapping.Wrap;
        text.Margin = new Thickness(26, 20, 26, 26);
        Children.Add(new ScrollViewer { Content = text });
    }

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

/// The diagram in a modal over the dimmed app: scaled to fit, with - and +, Esc or click outside closes it.
public sealed class ExpandedFigureView : Grid
{
    private readonly SystemDesignPageView page;
    private readonly TextBlock percent;
    private double zoom = 1;

    public ExpandedFigureView(ExpandedFigure figure, Action close)
    {
        Focusable = true;
        var dim = new Border { Background = new SolidColorBrush(Palette.Rgba(0, 0, 0, 0.45)) };
        dim.PointerPressed += (_, _) => close();
        Children.Add(dim);

        var caption = Ui.Text(figure.Caption, 13, Palette.Label, FontWeight.SemiBold);
        caption.MaxLines = 1;
        caption.TextTrimming = TextTrimming.CharacterEllipsis;
        caption.VerticalAlignment = VerticalAlignment.Center;
        percent = Ui.Text("100%", 12, Palette.Label2, FontWeight.Medium);
        percent.Width = 44;
        percent.TextAlignment = TextAlignment.Center;
        var fit = new PlainButton { Content = percent, Width = 44, HorizontalAlignment = HorizontalAlignment.Center };
        fit.Click += (_, _) => SetZoom(1);
        fit.Help("Fit (Ctrl+0)");
        var minus = new IconButton("minus", "Zoom out", () => SetZoom(zoom / 1.25), "Zoom out (Ctrl+\u2212)");
        var plus = new IconButton("plus", "Zoom in", () => SetZoom(zoom * 1.25), "Zoom in (Ctrl++)");
        var shut = new IconButton("xmark", "Close", close, "Close (Esc)") { Margin = new Thickness(8, 0, 0, 0) };
        var head = new Grid { Height = 46, Margin = new Thickness(18, 0, 10, 0) };
        head.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        head.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        head.Children.Add(caption);
        var tools = Ui.Row(6, minus, fit, plus, shut);
        tools.VerticalAlignment = VerticalAlignment.Center;
        SetColumn(tools, 1);
        head.Children.Add(tools);
        page = new SystemDesignPageView(SystemDesignChapter.FigurePage(figure.Svg), zoom: 1);
        var body = new Grid();
        body.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        body.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        body.RowDefinitions.Add(new RowDefinition(1, GridUnitType.Star));
        body.Children.Add(head);
        var rule = Hairline.Make();
        SetRow(rule, 1);
        body.Children.Add(rule);
        SetRow(page, 2);
        body.Children.Add(page);
        var panel = PanelLook.Panel(body);
        panel.Margin = new Thickness(56, 44, 56, 44);
        Children.Add(panel);

        AttachedToVisualTree += (_, _) => Dispatcher.UIThread.Post(() => Focus());
        KeyDown += (_, e) =>
        {
            if (e.Key == Key.Escape) { close(); e.Handled = true; }
            else if (e.KeyModifiers == KeyModifiers.Control && e.Key is Key.OemMinus or Key.Subtract) { SetZoom(zoom / 1.25); e.Handled = true; }
            else if (e.KeyModifiers == KeyModifiers.Control && e.Key is Key.OemPlus or Key.Add) { SetZoom(zoom * 1.25); e.Handled = true; }
            else if (e.KeyModifiers == KeyModifiers.Control && e.Key is Key.D0 or Key.NumPad0) { SetZoom(1); e.Handled = true; }
        };
    }

    private void SetZoom(double value)
    {
        zoom = Math.Min(Math.Max(value, 0.5), 5);
        percent.Text = $"{(int)Math.Round(zoom * 100)}%";
        page.Zoom = zoom;
    }
}
