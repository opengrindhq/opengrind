using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using OpenGrind.Session;

namespace OpenGrind.App;

/// Keyboard shortcuts matching macOS/Windows (Ctrl for Command, Alt for Option, Shift for Control).
public static class OpenGrindCommands
{
    public static void Register(Control root, AppModel app, Action toggleSidebar)
    {
        bool RoomOpen() => !app.CanStartSomethingNew;

        root.AddHandler(InputElement.KeyDownEvent, (_, e) =>
        {
            if (e.Handled) return;
            var mods = e.KeyModifiers & (KeyModifiers.Control | KeyModifiers.Shift | KeyModifiers.Alt | KeyModifiers.Meta);

            bool Run(bool enabled, Action action)
            {
                if (!enabled) return false;
                action();
                e.Handled = true;
                return true;
            }

            switch (e.Key)
            {
                case Key.S when mods == (KeyModifiers.Control | KeyModifiers.Shift):
                    Run(app.CanStartSomethingNew, toggleSidebar);
                    break;
                case Key.OemComma when mods == KeyModifiers.Control:
                    Run(!RoomOpen() && !app.IsNavigationHeld && !app.IsSheetUp, () => app.WhenNoSheetIsUp(() => app.ShowSettings(app.SettingsPane)));
                    break;
                case Key.R when mods == (KeyModifiers.Control | KeyModifiers.Shift):
                    Run(!RoomOpen() && app.CanStartRandom(SessionKind.Learn), () => app.StartRandom(SessionKind.Learn));
                    break;
                case Key.R when mods == (KeyModifiers.Control | KeyModifiers.Alt):
                    Run(!RoomOpen() && app.CanStartRandom(SessionKind.Practice), () => app.StartRandom(SessionKind.Practice));
                    break;
                case Key.R when mods == KeyModifiers.Control:
                    Run(!RoomOpen() && app.CanStartRandom(SessionKind.Interview), () => app.StartRandomInterview());
                    break;
                case Key.R when mods == (KeyModifiers.Control | KeyModifiers.Alt | KeyModifiers.Shift):
                    Run(!RoomOpen() && app.CanStartAssessmentRun(), app.StartAssessmentRun);
                    break;
                case Key.P when mods == (KeyModifiers.Control | KeyModifiers.Shift):
                    Run(!RoomOpen() && !app.IsNavigationHeld && !app.IsSheetUp && !app.ProgressIsReadOnly, () => app.WhenNoSheetIsUp(() => app.Show(AppModel.Section.Share)));
                    break;
                case Key.F when mods == KeyModifiers.Control:
                    Run(!RoomOpen() && !app.IsNavigationHeld && !app.IsSheetUp, app.FocusSearch);
                    break;
                case Key.K when mods == KeyModifiers.Control:
                    Run(!RoomOpen(), app.ToggleSearch);
                    break;
                case Key.OemOpenBrackets when mods == KeyModifiers.Control:
                    Run(app.CanGoBackCommand, app.GoBackCommand);
                    break;
                case Key.OemCloseBrackets when mods == KeyModifiers.Control:
                    Run(!RoomOpen() && !app.IsNavigationHeld && app.CanGoForward, () => app.WhenNoSheetIsUp(app.Forward));
                    break;
                case Key.F1 when mods == KeyModifiers.None:
                    Run(!RoomOpen() && !app.IsNavigationHeld && !app.IsSheetUp, app.PresentWelcome);
                    break;
            }
        }, RoutingStrategies.Tunnel);
    }
}
