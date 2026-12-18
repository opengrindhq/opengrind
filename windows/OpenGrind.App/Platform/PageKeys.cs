// The Mac has no twin: there a button never answers ⌘↩, so the tiles' own shortcuts hear ⌘↩ and ⌘R, and a web view passes them on. Under
// OG_PURE (OpenGrind.App.Tests) only the rule and the page's script are compiled.
#if !OG_PURE
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using OpenGrind.Session;
using Windows.System;
#endif

namespace OpenGrind.App;

/// A question's page's own keys, wherever the keyboard is on the page or its sidebar: Ctrl+Enter starts Practice, Ctrl+R reads the solution.
/// Ctrl with =, − or 0 in such a page zooms a room's board (`ZoomMessage`).
/// WinUI's buttons answer Enter whatever is held with it, and before any accelerator is tried, so the window takes Ctrl+Enter on its way down
/// to the button. The Practice tile keeps its accelerator for the rest: a text field, the solution reader, and a window with the keyboard
/// nowhere. Ctrl+R is the window's accelerator (`OpenGrindCommands`). A web view keeps both from the window, so its page hands them on.
public static class PageKeys
{
    /// Whether the window takes a key of the page's. `covered`: the search box or a sheet is over the page. `reading`: the solution reader is.
    public static bool IsTheWindows(bool onQuestionPage, bool roomOpen, bool covered, bool reading, bool inTextField) =>
        onQuestionPage && !roomOpen && !covered && !reading && !inTextField;

    /// What `PageScript` posts, with the key as its body.
    public const string Message = "opengrindPageKey";

    /// The keys a page hands on, always with Ctrl alone, by Windows' virtual-key code: the page's `keyCode` is the same number, so a key is
    /// the window's own whatever the keyboard's letters are.
    public const int Practice = 0x0D, Solution = 0x52;

    /// What `PageScript` posts for a zoom key, with the key as its body: the room's board zooms with it (`ZoomStep`).
    public const string ZoomMessage = "opengrindPageZoomKey";

    /// The board's zoom keys, by virtual-key code, held with Ctrl: = (with Shift too, as +), −, 0, and the keypad's + and −.
    public const int ZoomEquals = 0xBB, ZoomMinus = 0xBD, ZoomZero = 0x30, ZoomAdd = 0x6B, ZoomSubtract = 0x6D;

    /// Which way a zoom key steps: 1 in, −1 out, 0 back to actual size, null for any other key.
    public static int? ZoomStep(int keyCode) => keyCode switch
    {
        ZoomEquals or ZoomAdd => 1,
        ZoomMinus or ZoomSubtract => -1,
        ZoomZero => 0,
        _ => null,
    };

    /// A web view with the keyboard keeps every key from the window, so a page the app draws hands these on. The page still has them: in a
    /// room the window does nothing with them. (Ctrl+R never reloads a page: `WebPage` turns the browser's own keys off.)
    public static readonly string PageScript = $$"""
        (() => {
          if (window.ogPageKeys) { return; }
          window.ogPageKeys = true;
          const keys = [{{Practice}}, {{Solution}}];
          window.addEventListener('keydown', (event) => {
            if (!keys.includes(event.keyCode) || !event.ctrlKey || event.altKey || event.shiftKey || event.metaKey || event.repeat || event.isComposing) { return; }
            window.chrome.webview.postMessage({ name: '{{Message}}', body: event.keyCode });
          }, true);
          const zoomKeys = [{{ZoomEquals}}, {{ZoomMinus}}, {{ZoomZero}}, {{ZoomAdd}}, {{ZoomSubtract}}];
          window.addEventListener('keydown', (event) => {
            if (!zoomKeys.includes(event.keyCode) || !event.ctrlKey || event.altKey || event.metaKey || event.isComposing) { return; }
            if (event.shiftKey && event.keyCode !== {{ZoomEquals}}) { return; }
            window.chrome.webview.postMessage({ name: '{{ZoomMessage}}', body: event.keyCode });
          }, true);
        })();
        """;

#if !OG_PURE
    /// Puts the keys on the window's content. `solutionKey` is what the window's Ctrl+R does.
    public static void Register(UIElement root, AppModel app, Action solutionKey)
    {
        bool Takes(bool inTextField) =>
            IsTheWindows(app.IsOnQuestionPage, !app.CanStartSomethingNew, app.IsPageCovered, app.FullSolution is not null, inTextField);

        root.PreviewKeyDown += (_, e) =>
        {
            if (!IsCtrlEnter(e) || !Takes(e.OriginalSource is TextBox or RichEditBox or PasswordBox)) return;
            e.Handled = true;
            // A key held down starts it once.
            if (!e.KeyStatus.WasKeyDown) app.StartPagePractice();
        };
        WebPage.PageKeyPressed = key =>
        {
            if (!Takes(false)) return;
            if (key == Practice) app.StartPagePractice();
            else if (key == Solution) solutionKey();
        };
    }

    /// Enter with Ctrl alone.
    public static bool IsCtrlEnter(KeyRoutedEventArgs e) =>
        e.Key == VirtualKey.Enter && Held(VirtualKey.Control) && !Held(VirtualKey.Menu) && !Held(VirtualKey.Shift);

    private static bool Held(VirtualKey key) =>
        Microsoft.UI.Input.InputKeyboardSource.GetKeyStateForCurrentThread(key).HasFlag(Windows.UI.Core.CoreVirtualKeyStates.Down);
#endif
}

#if !OG_PURE
public sealed partial class AppModel
{
    /// The page on screen is a question's, with a Practice tile.
    public bool IsOnQuestionPage => Path.LastOrDefault() is Route.Question or Route.SystemDesignQuestion;

    /// What the page's Practice tile does. Nothing while the tile is off: a question not written up, or a room already being opened.
    public void StartPagePractice()
    {
        if (PracticeOpening is not null) return;
        switch (Path.LastOrDefault())
        {
            case Route.Question question: StartSession(question.Id, SessionKind.Practice); break;
            case Route.SystemDesignQuestion question: OpenSystemDesign(question.Id); break;
        }
    }
}
#endif
