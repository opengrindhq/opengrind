// The Mac has no twin: there a button never answers ⌘↩, so the Practice tile's own shortcut hears it, and a web view passes it on. Under
// OG_PURE (OpenGrind.App.Tests) only the rule and the page's script are compiled.
#if !OG_PURE
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using OpenGrind.Session;
using Windows.System;
#endif

namespace OpenGrind.App;

/// Ctrl+Enter on a question's page starts Practice, wherever the keyboard is on the page or its sidebar. WinUI's buttons answer Enter whatever
/// is held with it, and before any accelerator is tried, so the window takes the key on its way down to the button. The Practice tile keeps
/// its accelerator for the rest: a text field, the solution reader, and a window with the keyboard nowhere.
public static class PracticeKey
{
    /// Whether the window takes the key. `covered`: the search box or a sheet is over the page. `reading`: the solution reader is.
    public static bool IsTheWindows(bool onQuestionPage, bool roomOpen, bool covered, bool reading, bool inTextField) =>
        onQuestionPage && !roomOpen && !covered && !reading && !inTextField;

    /// What `PageScript` posts.
    public const string Message = "opengrindPracticeKey";

    /// A web view with the keyboard keeps every key from the window, so a page the app draws hands this one on. The page still has it: in a
    /// room the window does nothing with it.
    public const string PageScript = """
        (() => {
          if (window.ogPracticeKey) { return; }
          window.ogPracticeKey = true;
          window.addEventListener('keydown', (event) => {
            if (event.key !== 'Enter' || !event.ctrlKey || event.altKey || event.shiftKey || event.metaKey || event.repeat || event.isComposing) { return; }
            window.chrome.webview.postMessage({ name: 'opengrindPracticeKey' });
          }, true);
        })();
        """;

#if !OG_PURE
    /// Puts the key on the window's content.
    public static void Register(UIElement root, AppModel app)
    {
        bool Takes(bool inTextField) =>
            IsTheWindows(app.IsOnQuestionPage, !app.CanStartSomethingNew, app.IsPageCovered, app.FullSolution is not null, inTextField);

        root.PreviewKeyDown += (_, e) =>
        {
            if (e.Key != VirtualKey.Enter || !Held(VirtualKey.Control) || Held(VirtualKey.Menu) || Held(VirtualKey.Shift)) return;
            if (!Takes(e.OriginalSource is TextBox or RichEditBox or PasswordBox)) return;
            e.Handled = true;
            // A key held down starts it once.
            if (!e.KeyStatus.WasKeyDown) app.StartPagePractice();
        };
        WebPage.PracticeKeyPressed = () => { if (Takes(false)) app.StartPagePractice(); };
    }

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
