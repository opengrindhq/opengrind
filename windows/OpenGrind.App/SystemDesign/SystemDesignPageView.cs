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

/// Where a step starts on a page that shows them all: the `Index`th element the CSS `Selector` finds.
public sealed record PageSection(string Selector, int Index);

/// Where the page of every step has been scrolled to: how far down it is, from 0 to 1, and the step read now, an index into its sections.
public sealed record PageScroll(double Fraction, int Section);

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
    /// Where the page of every step has been scrolled to, said when it changes; only while it has sections to follow (`Follow`).
    public Action<PageScroll> OnScroll { get; set; } = _ => { };
    /// Takes the keyboard as each page loads, so ↑ and ↓ scroll it without a click first (the solution reader's).
    public bool TakesFocus { get; set; }
    /// Esc, ← and → pressed in the page: a focused WebView2 keeps keys from the window's accelerators, so the page hands these on.
    public Action<string>? OnKey { get; set; }
    /// The keys the page hands on (`event.key` names); the rest stay the page's own.
    public string[] HandedKeys { get; set; } = ["Escape", "ArrowLeft", "ArrowRight"];
    /// What had the keyboard before the page took it (a practice room's editor under the reader), given it back as the page goes.
    private WeakReference<Control>? before;
    private bool tookFocus;

    /// Puts the keyboard in the page's own scroller: `#doc` scrolls, not the document, so a page whose body has the focus moves only
    /// once a click has picked the scroller. Left alone when something in the page already has it.
    public const string FocusScript = """
        (() => {
          const doc = document.getElementById('doc');
          if (!doc) { return; }
          if (!doc.hasAttribute('tabindex')) {
            doc.setAttribute('tabindex', '-1');
            doc.style.outline = 'none';
          }
          const now = document.activeElement;
          if (!now || now === document.body || now === document.documentElement) { doc.focus({ preventScroll: true }); }
        })();
        """;

    /// Hands the keys named in `ogHanded` (no modifier) to the app, once per page.
    public const string KeyScript = """
        (() => {
          if (window.ogKeys) { return; }
          window.ogKeys = true;
          document.addEventListener('keydown', (event) => {
            if (event.altKey || event.ctrlKey || event.metaKey || event.shiftKey || event.isComposing) { return; }
            if (!(window.ogHanded || []).includes(event.key)) { return; }
            const target = event.target;
            if (target && (target.isContentEditable || /^(INPUT|TEXTAREA|SELECT)$/.test(target.tagName))) { return; }
            event.preventDefault();
            window.webkit.messageHandlers.pageKey.postMessage(event.key);
          }, true);
        })();
        """;
    private List<PageSection> sections = [];

    /// Follows the scroll of a page of every step: how far down it is and which step's section is at the top, said only when either
    /// changes. `ogFollow` is given the sections once the page has loaded; `ogGo` scrolls to one.
    public const string FollowScript = """
        (() => {
          let sections = [];
          let said = '';
          // The page scrolls in its main column where it has one, else as a whole.
          const scroller = () => {
            const doc = document.getElementById('doc');
            return doc && doc.scrollHeight > doc.clientHeight + 1 ? doc : (document.scrollingElement || document.documentElement);
          };
          const report = () => {
            if (sections.length === 0) { return; }
            const page = scroller();
            const room = page.scrollHeight - page.clientHeight;
            const fraction = room > 0 ? Math.min(1, Math.max(0, page.scrollTop / room)) : 1;
            const top = page.id === 'doc' ? page.getBoundingClientRect().top : 0;
            const line = top + Math.min(140, page.clientHeight / 3);
            let section = 0;
            sections.forEach((element, index) => { if (element && element.getBoundingClientRect().top <= line) { section = index; } });
            // At the foot the last step is the one read, even when it is too short to reach the top.
            if (room > 0 && page.scrollTop >= room - 2) { section = sections.length - 1; }
            const now = fraction.toFixed(3) + '/' + section;
            if (now === said) { return; }
            said = now;
            window.webkit.messageHandlers.pageScroll.postMessage({ fraction: fraction, section: section });
          };
          window.ogFollow = (wanted) => {
            sections = wanted.map((one) => document.querySelectorAll(one.selector)[one.index] || null);
            said = '';
            report();
          };
          window.ogScrollTo = (fraction) => {
            const page = scroller();
            page.scrollTop = (page.scrollHeight - page.clientHeight) * fraction;
          };
          window.ogGo = (index) => {
            const element = sections[index];
            if (element) { element.scrollIntoView({ block: 'start', behavior: 'smooth' }); }
          };
          // A scroll anywhere: the main column's doesn't bubble, so it is caught on its way down.
          document.addEventListener('scroll', report, { capture: true, passive: true });
          window.addEventListener('resize', report);
        })();
        """;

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
          const caption = figure.querySelector('figcaption'), words = caption ? caption.textContent : '';
          const button = document.createElement('button');
          button.className = 'expand';
          button.textContent = 'Expand';
          // The drawing as it is now: a stepped picture at the step it shows (story.js keeps it on the drawing, data-at).
          button.addEventListener('click', () => {
            // An id Expand's page sends back with each step taken there, so this drawing follows (story.js, ogFigureStep).
            if (!svg.hasAttribute('data-expanded')) { svg.setAttribute('data-expanded', 'f' + Math.random().toString(36).slice(2, 10)); }
            window.webkit.messageHandlers.expandFigure.postMessage({ svg: svg.outerHTML, caption: words });
          });
          // Off the drawing: at the end of its caption, or on a line of its own under it.
          if (caption) { caption.appendChild(button); return; }
          const row = document.createElement('div');
          row.className = 'expand-row';
          row.appendChild(button);
          figure.appendChild(row);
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
            if (before is not null && before.TryGetTarget(out var earlier) && earlier.IsLoaded) earlier.Focus(FocusState.Programmatic);
            before = null;
            tookFocus = false;
            Palette.Changed -= Restyle;
            FigureStepped -= FollowStep;
            Done();
            // The page's own web view is closed once the view has stayed out of the tree (a page or room closing), and made again if it returns.
            leaving.Begin(this, () => starting, () =>
            {
                if (core is not null) Renew();
            });
        };
    }

    /// A step taken in an expanded figure, by the drawing's id (data-expanded) and the step: every page hears it, and only the page
    /// whose drawing it is moves it (story.js, ogFigureStep).
    public static event Action<string, int>? FigureStepped;

    [System.Text.RegularExpressions.GeneratedRegex("^f[a-z0-9]{1,16}$")]
    private static partial System.Text.RegularExpressions.Regex FigureId();

    private void FollowStep(string id, int at) => _ = Run($"ogFigureStep('{id}', {at.ToString(System.Globalization.CultureInfo.InvariantCulture)})");

    private async Task Start()
    {
        Palette.Changed -= Restyle;
        Palette.Changed += Restyle;
        FigureStepped -= FollowStep;
        FigureStepped += FollowStep;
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
                await page.ExecuteScriptAsync(FollowScript);
                await page.ExecuteScriptAsync(SystemDesignStoryPage.Script);
                await page.ExecuteScriptAsync(FollowCall());
                if (zoom is { } z) await ApplyZoom(z);
                if (OnKey is not null) await page.ExecuteScriptAsync($"window.ogHanded = [{string.Join(",", HandedKeys.Select(k => $"\"{JsonEncodedText.Encode(k)}\""))}];" + KeyScript);
                if (TakesFocus) await TakeFocus();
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

    /// The sections to follow on the page shown; none, for a page of one step, and it says nothing.
    public void Follow(List<PageSection> wanted)
    {
        if (wanted.SequenceEqual(sections)) return;
        sections = wanted;
        if (WebPage.IsGone(core) || follower.IsLoading) return;
        _ = Run(FollowCall());
    }

    /// Scrolls to a step's section.
    /// The keyboard to the page and, in it, to its scroller.
    public async Task TakeFocus()
    {
        if (WebPage.IsGone(core)) return;
        if (!tookFocus && XamlRoot is { } root && FocusManager.GetFocusedElement(root) is Control now && !ReferenceEquals(now, web)) before = new WeakReference<Control>(now);
        tookFocus = true;
        web.Focus(FocusState.Programmatic);
        try { await core.ExecuteScriptAsync(FocusScript); } catch { }
    }

    public void Go(int section) => _ = Run($"ogGo({section.ToString(System.Globalization.CultureInfo.InvariantCulture)})");

    /// Gives the page its sections, and a tour's page of every step its place part way down.
    private string FollowCall() =>
        $"ogFollow([{string.Join(",", sections.Select(s => $"{{\"selector\":\"{JsonEncodedText.Encode(s.Selector)}\",\"index\":{s.Index}}}"))}]);"
        + (sections.Count > 0 && QuestionTabRequest.Shared.ScrollsAllTo is { } fraction
            ? $"ogScrollTo({fraction.ToString(System.Globalization.CultureInfo.InvariantCulture)});" : "");

    private async Task Run(string script)
    {
        if (WebPage.IsGone(core)) return;
        try { await core.ExecuteScriptAsync(script); } catch { }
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
            case "pageScroll":
                if (body.ValueKind != JsonValueKind.Object || !body.TryGetProperty("fraction", out var fraction) || !body.TryGetProperty("section", out var section)) return;
                OnScroll(new PageScroll(fraction.GetDouble(), section.GetInt32()));
                break;
            case "pageKey":
                if (body.ValueKind == JsonValueKind.String && body.GetString() is { } key) OnKey?.Invoke(key);
                break;
            case "figureStep":
                // Only an id ExpandScript made goes into the pages' script.
                if (body.ValueKind != JsonValueKind.Object || !body.TryGetProperty("id", out var id) || id.GetString() is not { } figure
                    || !body.TryGetProperty("at", out var at) || !at.TryGetInt32(out var step) || !FigureId().IsMatch(figure)) return;
                FigureStepped?.Invoke(figure, step);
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
        // Esc once the figure's page has been clicked, which takes the keyboard from the accelerators below.
        // ← → and Space stay the page's, for a picture's stepper.
        page.HandedKeys = ["Escape"];
        page.OnKey = key => { if (key == "Escape") close(); };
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
