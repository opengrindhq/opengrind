using System.Text.Json;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.Web.WebView2.Core;
using Windows.ApplicationModel.DataTransfer;
using Windows.System;

namespace OpenGrind.App;

/// A diagram opened in a modal.
public sealed record ExpandedFigure(string Svg, string Caption)
{
    public string Id => Svg;
}

/// A chapter page in a web view. The page stays inert like a statement's: content runs no script. Scripts of ours, run by
/// the app, give each diagram an Expand button and tell the app which was pressed, and switch and copy a solution's code.
public sealed partial class SystemDesignPageView : Grid
{
    private WebView2 web = new();
    private readonly WebPage.Rebuilds rebuilds = new();
    private readonly PageThemeFollower follower = new();
    private readonly WebPage.Leaving leaving = new();
    private bool starting;
    private CoreWebView2? core;
    private string html;
    private string? loaded;
    private bool loadedDark;
    private bool counted;
    private double? zoom;

    public Action<ExpandedFigure> OnExpand { get; set; }
    /// A code language picked in the page, which switches every block that has it.
    public Action<string> OnLanguage { get; set; }

    public const string CodeScript = """
        document.querySelectorAll('.codeblock').forEach((block) => {
          block.querySelectorAll('.langs button').forEach((button) => {
            button.addEventListener('click', () => {
              const lang = button.dataset.lang;
              document.querySelectorAll('.codeblock').forEach((other) => {
                const lacks = other.querySelector('.lacks');
                if (!other.querySelector('pre.sol[data-lang="' + lang + '"]')) {
                  // Words as ApproachPage.lacksNote writes them.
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
            // A line is a span (wrapped code), so the text has its line breaks only as laid out.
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

    public SystemDesignPageView(string html, double? zoom = null, Action<ExpandedFigure>? onExpand = null, Action<string>? onLanguage = null)
    {
        this.html = html;
        this.zoom = zoom;
        OnExpand = onExpand ?? (_ => { });
        OnLanguage = onLanguage ?? (_ => { });
        Children.Add(web);
        Loaded += async (_, _) =>
        {
            leaving.Cancel();
            await Start();
        };
        Unloaded += (_, _) =>
        {
            Palette.Changed -= Restyle;
            Done();
            // The page's own web view is closed once the view has stayed out of the tree (a page or room closing), and made again if it returns.
            leaving.Begin(this, () => starting, () =>
            {
                if (core is not null) Renew();
            });
        };
    }

    private async Task Start()
    {
        Palette.Changed -= Restyle;
        Palette.Changed += Restyle;
        if (core is not null || starting) return;
        Begin();
        var shown = web;
        starting = true;
        CoreWebView2? page;
        try { page = await WebPage.Prepare(shown, "System Design page", Received); }
        finally { starting = false; }
        if (page is null) { Done(); return; }
        core = page;
        page.NavigationCompleted += async (_, _) =>
        {
            if (!ReferenceEquals(core, page)) return;
            follower.IsLoading = false;
            try
            {
                await WebPage.FontsReady(page);
                await page.ExecuteScriptAsync(WebPage.Shim);
                await page.ExecuteScriptAsync(ExpandScript);
                await page.ExecuteScriptAsync(CodeScript);
                if (zoom is { } z) await ApplyZoom(z);
            }
            catch (Exception e) { Log.Error($"System Design page's scripts: {e.Message}"); }
            follower.Sync(shown, SystemDesignChapter.ThemeCSS);
            Done();
        };
        page.ProcessFailed += (_, e) =>
        {
            if (!ReferenceEquals(core, page)) return;
            Log.Error($"System Design page's web process ended ({e.ProcessFailedKind}, {e.Reason}, exit {e.ExitCode}, {e.ProcessDescription})");
            switch (e.ProcessFailedKind)
            {
                // The browser is gone, and this core with it: a new web view starts a new browser.
                case CoreWebView2ProcessFailedKind.BrowserProcessExited:
                    Rebuild();
                    break;
                // The page's own renderer going takes the page with it, and it is drawn again. A helper process (a utility) leaves it drawn.
                case CoreWebView2ProcessFailedKind.RenderProcessExited:
                    loaded = null;
                    Load();
                    break;
            }
        };
        Load();
    }

    /// A web view that hasn't started in place of the one in use, which is closed with its browser's renderer. The page is drawn again when
    /// the view next loads (`Start`).
    private void Renew()
    {
        core = null;
        loaded = null;
        Children.Remove(web);
        try { web.Close(); } catch { }
        web = new WebView2();
        Children.Add(web);
    }

    /// A new web view for the page, after the browser behind the old one ended. When the browser keeps ending it is given up on, and the
    /// page is left as it is.
    private void Rebuild()
    {
        core = null;
        if (!rebuilds.Allowed())
        {
            Log.Error("System Design page's browser keeps ending; the page is left");
            Done();
            return;
        }
        // The page is on its way again: the tour waits for it.
        Begin();
        DispatcherQueue.TryEnqueue(async () =>
        {
            try
            {
                await Task.Delay(300);
                Renew();
                if (IsLoaded) await Start();
                else Done();
            }
            catch (Exception e)
            {
                Log.Error($"System Design page's web view wasn't rebuilt: {e.Message}");
                Done();
            }
        });
    }

    /// Another page, or the same one in another theme (which isn't reloaded: its slot is filled again).
    public void Show(string page)
    {
        html = page;
        Load();
    }

    /// The modal's zoom, set by its − and + (WinUI's WebView2 has no zoom factor of its own: the page is scaled with CSS).
    public double Zoom
    {
        set
        {
            zoom = value;
            _ = ApplyZoom(value);
        }
    }

    private async Task ApplyZoom(double value)
    {
        if (WebPage.IsGone(core)) return;
        try { await core.ExecuteScriptAsync($"document.documentElement.style.zoom = '{value.ToString(System.Globalization.CultureInfo.InvariantCulture)}';"); }
        catch { }
    }

    private void Load()
    {
        if (WebPage.IsGone(core)) return;
        WebPage.Appearance(core, Palette.IsDark);
        if (loaded == html && loadedDark == Palette.IsDark)
        {
            follower.Follow(ColorTheme.Current, web, SystemDesignChapter.ThemeCSS);
            return;
        }
        loaded = html;
        follower.Loaded(ColorTheme.Current);
        follower.IsLoading = true;
        loadedDark = Palette.IsDark;
        try { core.NavigateToString(WebPage.ForScheme(PageTheme.Fill(html, SystemDesignChapter.ThemeCSS(ColorTheme.Current)), loadedDark)); }
        catch (System.Runtime.InteropServices.COMException e) { Log.Error($"System Design page didn't load: {e.Message}"); }
    }

    private void Restyle()
    {
        if (WebPage.IsGone(core)) return;
        // Another appearance loads the page again (WebPage.ForScheme); another theme only fills its slot.
        Load();
    }

    private void Received(string name, JsonElement body)
    {
        switch (name)
        {
            case "codeLanguage":
                if (body.ValueKind == JsonValueKind.String) OnLanguage(body.GetString() ?? "");
                break;
            case "copyCode":
                if (body.ValueKind != JsonValueKind.String) return;
                var package = new DataPackage();
                package.SetText(body.GetString() ?? "");
                Clipboard.SetContent(package);
                break;
            case "expandFigure":
                if (body.ValueKind != JsonValueKind.Object || !body.TryGetProperty("svg", out var svg) || svg.GetString() is not { } text) return;
                var caption = body.TryGetProperty("caption", out var c) ? c.GetString() ?? "" : "";
                OnExpand(new ExpandedFigure(text, caption));
                break;
        }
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

/// The diagram in a modal over the dimmed app: scaled to fit, with − and + (or Ctrl+wheel), and a press on the percentage to fit it again.
/// Esc or a click outside closes it.
public sealed partial class ExpandedFigureView : Grid
{
    private readonly SystemDesignPageView page;
    private readonly TextBlock percent;
    private double zoom = 1;

    public ExpandedFigureView(ExpandedFigure figure, Action close)
    {
        var dim = new Border { Background = new SolidColorBrush(Palette.Rgba(0, 0, 0, 0.45)) };
        dim.Tapped += (_, _) => close();
        Children.Add(dim);
        var caption = Ui.Text(figure.Caption, 13, Palette.Label, FontWeights.SemiBold);
        caption.MaxLines = 1;
        caption.TextTrimming = TextTrimming.CharacterEllipsis;
        caption.VerticalAlignment = VerticalAlignment.Center;
        percent = Ui.Text("100%", 12, Palette.Label2, FontWeights.Medium);
        percent.Width = 44;
        percent.TextAlignment = TextAlignment.Center;
        var fit = new PlainButton { Content = percent, Width = 44, HorizontalAlignment = HorizontalAlignment.Center };
        fit.Click += (_, _) => SetZoom(1);
        fit.Help("Fit (Ctrl+0)");
        var minus = new IconButton("minus", "Zoom out", () => SetZoom(zoom / 1.25), "Zoom out (Ctrl+−)");
        var plus = new IconButton("plus", "Zoom in", () => SetZoom(zoom * 1.25), "Zoom in (Ctrl++)");
        var shut = new IconButton("xmark", "Close", close, "Close (Esc)") { Margin = new Thickness(8, 0, 0, 0) };
        var head = new Grid { Height = 46, Padding = new Thickness(18, 0, 10, 0) };
        head.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        head.Children.Add(caption);
        var tools = Ui.Row(6, minus, fit, plus, shut);
        tools.VerticalAlignment = VerticalAlignment.Center;
        SetColumn(tools, 1);
        head.Children.Add(tools);
        page = new SystemDesignPageView(SystemDesignChapter.FigurePage(figure.Svg), zoom: 1);
        var body = new Grid();
        body.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        body.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        body.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        body.Children.Add(head);
        var rule = Hairline.Make();
        SetRow(rule, 1);
        body.Children.Add(rule);
        SetRow(page, 2);
        body.Children.Add(page);
        var panel = PanelLook.Panel(body);
        panel.Margin = new Thickness(56, 44, 56, 44);
        Children.Add(panel);
        void Key(VirtualKey key, VirtualKeyModifiers modifiers, Action action)
        {
            var accelerator = new KeyboardAccelerator { Key = key, Modifiers = modifiers };
            accelerator.Invoked += (_, e) => { e.Handled = true; action(); };
            KeyboardAccelerators.Add(accelerator);
        }
        Key(VirtualKey.Escape, VirtualKeyModifiers.None, close);
        Key((VirtualKey)189, VirtualKeyModifiers.Control, () => SetZoom(zoom / 1.25));
        Key((VirtualKey)187, VirtualKeyModifiers.Control, () => SetZoom(zoom * 1.25));
        Key(VirtualKey.Number0, VirtualKeyModifiers.Control, () => SetZoom(1));
    }

    private void SetZoom(double value)
    {
        zoom = Math.Min(Math.Max(value, 0.5), 5);
        percent.Text = $"{(int)Math.Round(zoom * 100)}%";
        page.Zoom = zoom;
    }
}
