// Ported in part: the library's commands. Windows has no menu bar: a command is a keyboard accelerator on the window's content, with the Mac's key (Ctrl for
// the Command key, Alt for Option, Shift for Control) and the Mac's conditions for when it rests. The Interview menu's keys (run, mute, captions, the
// debug drawer, the panes, the results panel's fold, End, a project's Search in files and Go to file) are the room screens' own (`InterviewScreen`, `PracticeScreen`, `PanelTabKeys`), laid on the room they belong to; a System Design
// board's Finish practice and its finished card's Next question are `SystemDesignScreen`'s. The View menu's zoom of an expanded diagram is its
// modal's own keys (`ExpandedFigureView`).
// `RoomCommandState` has no twin: it carries a room to a SwiftUI menu.
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Input;
using OpenGrind.Session;
using Windows.System;

namespace OpenGrind.App;

/// Menu commands and their shortcuts (docs/mac/ui.md § Shortcuts worth knowing).
///
/// Items that start something new (Random interview, Welcome) are disabled from the app model, not from a room's state: the model knows the sheets.
public static class OpenGrindCommands
{
    private const VirtualKey Comma = (VirtualKey)188;
    private const VirtualKey OpenBracket = (VirtualKey)219;
    private const VirtualKey CloseBracket = (VirtualKey)221;

    /// Puts the library's commands on `root`. `toggleSidebar` is the sidebar's own switch.
    public static void Register(UIElement root, AppModel app, Action toggleSidebar)
    {
        var control = VirtualKeyModifiers.Control;
        var shift = VirtualKeyModifiers.Shift;
        var alt = VirtualKeyModifiers.Menu;

        void Add(VirtualKey key, VirtualKeyModifiers modifiers, Action action, Func<bool>? enabled = null)
        {
            var accelerator = new KeyboardAccelerator { Key = key, Modifiers = modifiers };
            accelerator.Invoked += (_, e) =>
            {
                // A command that rests lets its key through: the editor's indent and the board's bring forward are the same keys.
                if (enabled is not null && !enabled()) return;
                action();
                e.Handled = true;
            };
            root.KeyboardAccelerators.Add(accelerator);
        }

        // Something takes the window: an interview, a practice or a System Design board. The library's commands rest under it.
        bool RoomOpen() => !app.CanStartSomethingNew;

        // Replaces the system's sidebar item, which targets a split view the app doesn't use: the library's sidebar is laid out by hand. In a room the
        // same keys hide the problem panel (the room's own).
        // The first screen has no sidebar, and it isn't a room.
        Add(VirtualKey.S, control | shift, toggleSidebar, () => app.CanStartSomethingNew && !app.IsOnboardingPresented);

        // Settings is a page of the window. With a room open it waits, as Back and Forward do.
        Add(Comma, control, () => app.WhenNoSheetIsUp(() => app.ShowSettings(app.SettingsPane)), () => !RoomOpen() && !app.IsNavigationHeld && !app.IsSheetUp);

        Add(VirtualKey.R, control | alt, () => app.StartRandom(SessionKind.Practice), () => !RoomOpen() && app.CanStartRandom(SessionKind.Practice));
        Add(VirtualKey.R, control | shift, () => app.StartRandom(SessionKind.Learn), () => !RoomOpen() && app.CanStartRandom(SessionKind.Learn));
        // On a question's page Ctrl+R reads its solution, as the Solution tile does. It is answered here: the window's key is found before one
        // on the page, even while it rests.
        bool CanReadOrRandom() => !RoomOpen() && (app.PageReadsSolution || app.CanStartRandom(SessionKind.Interview));
        void ReadOrRandom() { if (app.PageReadsSolution) app.AskForPageSolution(); else app.StartRandomInterview(); }
        Add(VirtualKey.R, control, ReadOrRandom, CanReadOrRandom);
        // Ctrl+Enter there is Practice's. No accelerator: a button with the keyboard would press itself first. Both come from the page's web
        // view too, which keeps them from the window.
        PageKeys.Register(root, app, solutionKey: () => { if (CanReadOrRandom()) ReadOrRandom(); });
        // The Mac's ⇧⌘R. Ctrl+Shift+R is Random learn here (Shift stands for Control), so the run takes Ctrl+Alt+Shift+R.
        Add(VirtualKey.R, control | alt | shift, app.StartAssessmentRun, () => !RoomOpen() && app.CanStartAssessmentRun());
        // View → Show topics: a question page's topics, wherever the keyboard is (the Mac's toggle works in a room too).
        Add(VirtualKey.T, control | alt, app.ToggleShowTopics);
        // View → Switch Light and Dark, wherever the keyboard is, a room included (the editor's page passes it on: `RoomKeys`).
        Add(VirtualKey.L, control | alt, app.SwitchTheme);
        // Like the sidebar's button: a draft can't be kept while nothing saves.
        Add(VirtualKey.P, control | shift, () => app.WhenNoSheetIsUp(() => app.Show(AppModel.Section.Share)),
            () => !RoomOpen() && !app.IsNavigationHeld && !app.IsSheetUp && !app.ProgressIsReadOnly);
        // Explore's search, or Companies' own with Companies on screen.
        Add(VirtualKey.F, control, app.FocusSearch, () => !RoomOpen() && !app.IsNavigationHeld && !app.IsSheetUp);

        // The way back and forward. Back works in a room too, and leaves it. Forward rests in a room, which opens on top
        // of the page you are on, so nothing is ahead.
        Add(VirtualKey.K, control, app.ToggleSearch, () => !RoomOpen());
        void Forward() => app.WhenNoSheetIsUp(app.Forward);
        bool CanGoForward() => !RoomOpen() && !app.IsNavigationHeld && app.CanGoForward;
        Add(OpenBracket, control, app.GoBackCommand, () => app.CanGoBackCommand);
        Add(CloseBracket, control, Forward, CanGoForward);
        // WinUI doesn't try the two brackets as accelerators while a control has the keyboard: the key itself is answered then, once nothing
        // under it (an editor's indent) has taken it.
        root.KeyDown += (_, e) =>
        {
            if (e.Key is not (OpenBracket or CloseBracket) || !Held(VirtualKey.Control) || Held(VirtualKey.Menu) || Held(VirtualKey.Shift)) return;
            var goes = e.Key == OpenBracket ? app.CanGoBackCommand : CanGoForward();
            if (!goes) return;
            e.Handled = true;
            if (e.Key == OpenBracket) app.GoBackCommand(); else Forward();
        };

        // Help → Welcome to OpenGrind…
        Add(VirtualKey.F1, VirtualKeyModifiers.None, app.PresentWelcome, () => !RoomOpen() && !app.IsNavigationHeld && !app.IsSheetUp);

        root.KeyboardAcceleratorPlacementMode = KeyboardAcceleratorPlacementMode.Hidden;
    }

    private static bool Held(VirtualKey key) =>
        Microsoft.UI.Input.InputKeyboardSource.GetKeyStateForCurrentThread(key).HasFlag(Windows.UI.Core.CoreVirtualKeyStates.Down);
}
