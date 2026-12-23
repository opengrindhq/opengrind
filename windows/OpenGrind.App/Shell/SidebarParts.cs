// Ported in part: the goal's days and its tile. Missing: the sidebar's fit (`SidebarFitKey`, `reportsSidebarFit`: the sidebar's least width isn't
// measured from its rows on Windows yet).
using System.Globalization;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using OpenGrind.Session;

namespace OpenGrind.App;

/// "12 days left" for a goal's date. Pure, so it is tested without a window.
public static class GoalDays
{
    public static string Left(DateTimeOffset date, DateTimeOffset? from = null)
    {
        var days = (date.ToLocalTime().Date - (from ?? DateTimeOffset.Now).ToLocalTime().Date).Days;
        return days switch
        {
            < 0 => "Date passed",
            0 => "Today",
            1 => "1 day left",
            _ => $"{days.ToString("N0", CultureInfo.CurrentCulture)} days left",
        };
    }
}

/// How much of a list is done: a thin bar that fills in green, as every ring and tick does.
public sealed partial class DoneBar : Grid
{
    private readonly Border fill = new() { HorizontalAlignment = HorizontalAlignment.Left, Background = Palette.Positive, CornerRadius = new CornerRadius(2) };

    public DoneBar(double value)
    {
        Height = 4;
        Children.Add(new Border { Background = ListRing.Track, CornerRadius = new CornerRadius(2) });
        Children.Add(fill);
        SizeChanged += (_, e) => fill.Width = Math.Clamp(value, 0, 1) * e.NewSize.Width;
        AutomationProperties.SetAccessibilityView(this, Microsoft.UI.Xaml.Automation.Peers.AccessibilityView.Raw);
    }
}

/// The goal at the top of the sidebar's lists: its name, the days left, how far along its list is. It opens the Goal page, or Choose a list while
/// the goal has no list at all.
public sealed partial class SidebarGoal : PlainButton
{
    private readonly AppModel app;
    private readonly Border face;
    private bool selected, hovering;

    public SidebarGoal(AppModel app, LocalProgress.GoalType goal)
    {
        this.app = app;
        var tally = app.GoalTally;
        var column = new StackPanel();
        column.Children.Add(Ui.Row(6, Ui.Image("flag.fill", 9.5, Palette.AccentText), Ui.Text("Your goal", 11.5, Palette.AccentText, FontWeights.SemiBold)));
        var name = Ui.Text(app.GoalName(goal), 14, Palette.Label, FontWeights.SemiBold);
        name.CharacterSpacing = Font.Tracking(-0.2, 14);
        name.MaxLines = 1;
        name.TextTrimming = TextTrimming.CharacterEllipsis;
        name.Margin = new Thickness(0, 4, 0, 0);
        column.Children.Add(name);
        // The days left, or what the goal still needs, or with no date how long its list is.
        var detail = goal.Date is { } date ? GoalDays.Left(date) : app.GoalNeedsAList ? "Choose a list" : tally is null ? null : Format.Count(tally.Total, "question");
        if (detail is not null)
        {
            var line = Ui.Text(detail, 12, Palette.Label2);
            line.MaxLines = 1;
            line.TextTrimming = TextTrimming.CharacterEllipsis;
            line.Margin = new Thickness(0, 2, 0, 0);
            column.Children.Add(line);
        }
        if (tally is not null)
        {
            column.Children.Add(new DoneBar(tally.Fraction) { Margin = new Thickness(0, 9, 0, 0) });
            var words = Ui.Text($"{tally.Done:N0} of {tally.Total:N0} done", 11.5, Palette.Label3);
            words.MaxLines = 1;
            words.Margin = new Thickness(0, 6, 0, 0);
            column.Children.Add(words);
        }
        face = new Border
        {
            Padding = new Thickness(11, 10, 11, 10), CornerRadius = new CornerRadius(11), BorderThickness = new Thickness(1), Child = column,
        };
        Content = face;
        Click += (_, _) => app.GoToGoal();
        ContextFlyout = GoalActions.Menu(app, goal);
        this.Help(app.GoalNeedsAList ? "Your goal needs a list: choose one" : app.GoalName(goal));
        AutomationProperties.SetName(this, $"Goal: {app.GoalName(goal)}{(detail is null ? "" : ". " + detail)}");
        Hover.Track(this, (h, _) => { hovering = h; Paint(); });
        Paint();
    }

    public bool Selected
    {
        get => selected;
        set { selected = value; Paint(); }
    }

    private void Paint()
    {
        face.Background = selected ? Palette.Panel : Palette.Raised;
        face.BorderBrush = selected || hovering ? Palette.AccentRing : Palette.Line2;
    }
}

/// What the goal's menu offers, on its tile and on its card. Open goal only when there is a page to open: a goal that needs a list asks for
/// one from Change goal.
public static class GoalActions
{
    public static MenuFlyout Menu(AppModel app, LocalProgress.GoalType goal)
    {
        var menu = new MenuFlyout();
        Add(menu, app, goal);
        return menu;
    }

    public static void Add(MenuFlyout menu, AppModel app, LocalProgress.GoalType goal)
    {
        MenuFlyoutItem Item(string text, Action action, bool needsSaving)
        {
            var item = new MenuFlyoutItem { Text = text, IsEnabled = !needsSaving || !app.ProgressIsReadOnly };
            item.Click += (_, _) => action();
            return item;
        }
        if (goal.List is not null && !app.GoalNeedsAList)
        {
            menu.Items.Add(Item("Open goal", app.GoToGoal, false));
            menu.Items.Add(new MenuFlyoutSeparator());
        }
        menu.Items.Add(Item("Change goal", () => app.ListSheet = new ListSheet.SetGoal(goal.List), true));
        menu.Items.Add(Item("Clear goal", app.AskToClearGoal, true));
    }
}
