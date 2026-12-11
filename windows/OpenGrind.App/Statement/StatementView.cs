using System.Text.Json;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.Web.WebView2.Core;

namespace OpenGrind.App;

/// The problem statement drawn by `StatementHTML` in a small web view: the room's statement panel (the page scrolls itself), the setup's
/// peek and the dossier sheet (sized to its content inside their own scroll).
public sealed partial class StatementView : UserControl
{
    private readonly StatementContent content;
    private readonly StatementHTML.Style style;
    private readonly StatementWebView web;

    /// How large the statements below an element read (`statementSize` on the Mac): set on the room's statement host or the view's
    /// place, found by walking up from the view. Regular unless a place sets it: the coding rooms never do.
    // A bool, not the Size enum: a custom enum in a dependency property is marshalled by CsWinRT, which trimming can break.
    public static readonly DependencyProperty ReadingProperty = DependencyProperty.RegisterAttached(
        "Reading", typeof(bool), typeof(StatementView), new PropertyMetadata(false));

    public static bool GetReading(DependencyObject element) => (bool)element.GetValue(ReadingProperty);

    public static void SetReading(DependencyObject element, bool value) => element.SetValue(ReadingProperty, value);

    /// The page is on screen, or won't be (`StatementWebView.Drawn`): a place keeps its loading state up until then.
    public event Action? Drawn
    {
        add => web.Drawn += value;
        remove => web.Drawn -= value;
    }

    /// Whether the page has drawn.
    public bool HasDrawn => web.HasDrawn;

    public StatementView(StatementContent content, StatementHTML.Style style = StatementHTML.Style.Inline, StatementHTML.Size size = StatementHTML.Size.Regular)
    {
        this.content = content;
        this.style = style;
        var page = StatementHTML.Page(content, style, size);
        web = new StatementWebView(page, fitsContent: style == StatementHTML.Style.Inline);
        if (style == StatementHTML.Style.Inline)
        {
            web.Height = EstimatedHeight;
            web.HeightChanged += height => web.Height = height;
        }
        Content = web;
        IsTabStop = false;
        // A place that sets the size around the view (a room's statement host) is found once the view is in the tree.
        if (size == StatementHTML.Size.Regular)
        {
            Loaded += (_, _) =>
            {
                if (SizeAround() == StatementHTML.Size.Reading) web.Show(StatementHTML.Page(content, style, StatementHTML.Size.Reading));
            };
        }
    }

    private StatementHTML.Size SizeAround() => ReadsAround(this) ? StatementHTML.Size.Reading : StatementHTML.Size.Regular;

    /// Whether a place above `element` sets the reading size (the room's statement host): its panel's head matches the page's margin.
    public static bool ReadsAround(DependencyObject element)
    {
        for (DependencyObject? parent = VisualTreeHelper.GetParent(element); parent is not null; parent = VisualTreeHelper.GetParent(parent))
        {
            if (GetReading(parent)) return true;
        }
        return false;
    }

    /// Until the page has measured itself: roughly a line per 70 characters and a figure's height, so the first frame is close and the
    /// card doesn't jump far.
    private double EstimatedHeight
    {
        get
        {
            var lines = content.Markdown.Length / 70.0 + content.Examples.Count * 5 + content.Constraints.Count;
            return lines * 22 + content.Figures.Count * 230 + 20;
        }
    }
}

/// A WebView2 for a statement page. When the page fits its content, the wheel over it scrolls the scroll view around it instead of being
/// swallowed (`StatementWKWebView` on the Mac). It follows the appearance and the colour theme in place, without reloading.
///
/// Starting a WebView2 takes a few hundred milliseconds, seconds on a slow PC, so a view whose page has gone isn't closed at once: the
/// last one is kept for the next statement page to take (`Spare`), and closed if none does for a minute.
public sealed partial class StatementWebView : Grid
{
    private WebView2 view = new();
    private readonly WebPage.Rebuilds rebuilds = new();
    private readonly bool fitsContent;
    private readonly PageThemeFollower follower = new();
    private readonly WebPage.Leaving leaving = new();
    private bool starting;
    private string? loadedHTML;
    private bool loadedDark;
    private string html;
    private CoreWebView2? core;
    /// The started view in use, which may have been another page's.
    private Started? held;
    private DateTimeOffset? started;
    private bool counted;
    private double height;
    /// The load this view last started: its completion, and the page's messages from then on, are this page's. Until then a taken view
    /// may still report its last page.
    private bool expectingStart;
    private ulong? navigation;
    private bool pageReady;

    /// The page's height as it measured itself, for a view that fits its content.
    public event Action<double>? HeightChanged;

    /// The page is on screen, or won't be: the view started no browser. Once only.
    public event Action? Drawn;

    /// Whether `Drawn` has been raised.
    public bool HasDrawn { get; private set; }

    /// Measures the page and reports its height. Run by the app, which the page's CSP doesn't reach; the page itself runs no script.
    public const string MeasureScript = """
        (() => {
          const doc = document.getElementById('doc');
          if (!doc) { return; }
          const post = () => window.webkit.messageHandlers.statementHeight.postMessage(Math.ceil(doc.getBoundingClientRect().height));
          new ResizeObserver(post).observe(doc);
          post();
        })();
        """;

    /// The wheel over a page that fits its content goes to the page around it.
    public const string WheelScript = """
        window.addEventListener('wheel', (event) => {
          event.preventDefault();
          window.webkit.messageHandlers.scrollWheel.postMessage(event.deltaY);
        }, { passive: false });
        """;

    public StatementWebView(string html, bool fitsContent)
    {
        this.html = html;
        this.fitsContent = fitsContent;
        Children.Add(view);
        Loaded += async (_, _) =>
        {
            leaving.Cancel();
            await Start();
        };
        Unloaded += (_, _) =>
        {
            Palette.Changed -= Restyle;
            Done();
            // The page's own web view is given up once the view has stayed out of the tree (a question page or room closing), and a view is
            // started or taken again if it returns.
            leaving.Begin(this, () => starting, () =>
            {
                if (core is not null) Renew(keep: true);
            });
        };
    }

    private async Task Start()
    {
        Palette.Changed -= Restyle;
        Palette.Changed += Restyle;
        if (core is not null || starting) return;
        Begin();
        if (Spare.Take() is { } spare)
        {
            // Another page's view, already started: hidden until this page has drawn in it.
            Children.Remove(view);
            view = spare.View;
            view.Opacity = 0;
            Children.Add(view);
            Attach(spare);
            Load();
            return;
        }
        var shown = view;
        var made = new Started(shown) { Owner = this };
        starting = true;
        CoreWebView2? page;
        try { page = await WebPage.Prepare(shown, "Problem statement", made.Received, drawn: made.Shown); }
        finally { starting = false; }
        if (page is null)
        {
            ReportDrawn();
            Done();
            return;
        }
        made.Core = page;
        Attach(made);
        Load();
    }

    /// `taken`'s view becomes this page's: its loads and messages reach this view. Its handlers come off in `Detach`, so they hear only the
    /// view this page holds: an event's sender is a new wrapper of the core, never the same object as `core`, so it can't tell them apart.
    private void Attach(Started taken)
    {
        held = taken;
        taken.Owner = this;
        core = taken.Core;
        core!.NavigationStarting += NavigationStarting;
        core.NavigationCompleted += NavigationCompleted;
        core.ProcessFailed += ProcessFailed;
    }

    /// The view in use is no longer this page's.
    private Started? Detach()
    {
        var was = held;
        held = null;
        if (was?.Core is { } page)
        {
            try
            {
                page.NavigationStarting -= NavigationStarting;
                page.NavigationCompleted -= NavigationCompleted;
                page.ProcessFailed -= ProcessFailed;
            }
            catch (System.Runtime.InteropServices.COMException) { }
        }
        if (was is not null) was.Owner = null;
        return was;
    }

    private void NavigationStarting(CoreWebView2 page, CoreWebView2NavigationStartingEventArgs e)
    {
        if (core is null || !expectingStart) return;
        expectingStart = false;
        navigation = e.NavigationId;
    }

    private async void NavigationCompleted(CoreWebView2 page, CoreWebView2NavigationCompletedEventArgs e)
    {
        if (core is null || expectingStart || e.NavigationId != navigation) return;
        var shown = view;
        pageReady = true;
        // The view was already showing (another page's, or this one in another theme): the page is there once it has loaded.
        if (shown.Opacity >= 1) ReportDrawn();
        follower.IsLoading = false;
        if (started is { } at)
        {
            Log.Notice($"Statement page drawn in {(int)(DateTimeOffset.Now - at).TotalMilliseconds} ms");
            started = null;
        }
        try
        {
            await page.ExecuteScriptAsync(WebPage.Shim);
            await WebPage.FontsReady(page);
            if (fitsContent)
            {
                await page.ExecuteScriptAsync(MeasureScript);
                await page.ExecuteScriptAsync(WheelScript);
            }
        }
        catch (Exception error) { Log.Error($"Statement page's scripts: {error.Message}"); }
        follower.Sync(shown, StatementHTML.ThemeCSS);
        if (!fitsContent) Done();
    }

    private void ProcessFailed(CoreWebView2 page, CoreWebView2ProcessFailedEventArgs e)
    {
        if (core is null) return;
        Log.Error($"Statement page's web process ended ({e.ProcessFailedKind}, {e.Reason}, exit {e.ExitCode}, {e.ProcessDescription})");
        switch (e.ProcessFailedKind)
        {
            // The browser is gone, and this core with it: a new web view starts a new browser.
            case CoreWebView2ProcessFailedKind.BrowserProcessExited:
                Rebuild();
                break;
            // The page's own renderer going takes the page with it, and it is drawn again. A helper process (a utility) leaves it drawn.
            case CoreWebView2ProcessFailedKind.RenderProcessExited:
                loadedHTML = null;
                Load();
                break;
        }
    }

    /// The page has drawn: from `WebPage`, once the view is shown after a load. Only this page's load counts.
    private void Shown()
    {
        if (pageReady) ReportDrawn();
    }

    private void ReportDrawn()
    {
        if (HasDrawn) return;
        HasDrawn = true;
        Drawn?.Invoke();
    }

    /// A web view that hasn't started in place of the one in use. The one in use is kept for the next page (`keep`, when no other is kept)
    /// or closed with its browser's renderer. The page is drawn again when the view next loads (`Start`).
    private void Renew(bool keep)
    {
        var was = Detach();
        core = null;
        loadedHTML = null;
        pageReady = false;
        navigation = null;
        expectingStart = false;
        Children.Remove(view);
        if (!(keep && was is not null && Spare.Keep(was)))
        {
            try { view.Close(); } catch { }
        }
        view = new WebView2();
        Children.Add(view);
    }

    /// A new web view for the page, after the browser behind the old one ended. When the browser keeps ending it is given up on, and the
    /// page is left as it is.
    private void Rebuild()
    {
        Detach();
        core = null;
        if (!rebuilds.Allowed())
        {
            Log.Error("Statement page's browser keeps ending; the page is left");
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
                Renew(keep: false);
                if (IsLoaded) await Start();
                else Done();
            }
            catch (Exception e)
            {
                Log.Error($"Statement page's web view wasn't rebuilt: {e.Message}");
                Done();
            }
        });
    }

    /// Another page in the same view.
    public void Show(string page)
    {
        html = page;
        Load();
    }

    /// The page, in the theme on screen (`PageTheme`). A page is the same page in another theme: only its slot is filled again.
    private void Load()
    {
        if (WebPage.IsGone(core)) return;
        WebPage.Appearance(core, Palette.IsDark);
        if (loadedHTML == html && loadedDark == Palette.IsDark)
        {
            follower.Follow(ColorTheme.Current, view, StatementHTML.ThemeCSS);
            return;
        }
        loadedHTML = html;
        started = DateTimeOffset.Now;
        expectingStart = true;
        pageReady = false;
        follower.Loaded(ColorTheme.Current);
        follower.IsLoading = true;
        loadedDark = Palette.IsDark;
        try { core.NavigateToString(WebPage.ForScheme(PageTheme.Fill(html, StatementHTML.ThemeCSS(ColorTheme.Current)), loadedDark)); }
        catch (System.Runtime.InteropServices.COMException e) { Log.Error($"Statement page didn't load: {e.Message}"); }
    }

    private void Restyle()
    {
        if (WebPage.IsGone(core)) return;
        // Another appearance loads the page again (WebPage.ForScheme); another theme only fills its slot.
        Load();
    }

    private void Received(string name, JsonElement body)
    {
        // A taken view's last page may still post (its height, as it joins the tree) until this page's load has completed.
        if (!pageReady) return;
        switch (name)
        {
            case "statementHeight":
                if (body.ValueKind != JsonValueKind.Number || body.GetDouble() is not (> 0 and var value) || double.IsInfinity(value)) return;
                if (Math.Abs(height - value) > 0.5)
                {
                    height = value;
                    HeightChanged?.Invoke(value);
                }
                Done();
                break;
            case "scrollWheel":
                if (body.ValueKind != JsonValueKind.Number) return;
                if (Ancestor<ScrollViewer>() is { } scroller) scroller.ChangeView(null, scroller.VerticalOffset + body.GetDouble(), null, true);
                break;
        }
    }

    private T? Ancestor<T>() where T : DependencyObject
    {
        for (var parent = VisualTreeHelper.GetParent(this); parent is not null; parent = VisualTreeHelper.GetParent(parent))
        {
            if (parent is T found) return found;
        }
        return null;
    }

    /// A started web view and the statement view it draws for now: `WebPage`'s messages and its drawn page reach whoever holds it.
    private sealed class Started(WebView2 view)
    {
        public WebView2 View { get; } = view;
        public CoreWebView2? Core { get; set; }
        public StatementWebView? Owner { get; set; }

        public void Received(string name, JsonElement body) => Owner?.Received(name, body);

        public void Shown() => Owner?.Shown();
    }

    /// The one started view kept between statement pages. A page's view is kept here once the page has gone, if none is, and taken by the
    /// next page to start (a question opened after another, a room's statement after the question page). Kept views hold their browser's
    /// renderer, so one is closed if nothing takes it within `KeptFor`.
    private static class Spare
    {
        private static readonly TimeSpan KeptFor = TimeSpan.FromSeconds(60);
        private static Started? kept;
        private static DispatcherQueueTimer? expiry;

        /// Keeps `started`, unless a view is already kept or its browser has ended. False when the caller should close it.
        public static bool Keep(Started started)
        {
            if (kept is not null || WebPage.IsGone(started.Core)) return false;
            kept = started;
            if (expiry is null)
            {
                expiry = started.View.DispatcherQueue.CreateTimer();
                expiry.Interval = KeptFor;
                expiry.IsRepeating = false;
                expiry.Tick += (_, _) => Close();
            }
            expiry.Start();
            return true;
        }

        /// The kept view, for a page to use, or null. A view whose browser has ended since is closed instead.
        public static Started? Take()
        {
            var taken = kept;
            kept = null;
            expiry?.Stop();
            if (taken is null) return null;
            if (!WebPage.IsGone(taken.Core)) return taken;
            try { taken.View.Close(); } catch { }
            return null;
        }

        private static void Close()
        {
            if (kept is not { } closing) return;
            kept = null;
            try { closing.View.Close(); } catch { }
        }
    }

    /// The tour waits for every page on screen to have drawn.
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
