using System.Globalization;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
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

/// The goal tile at the top of the sidebar's lists: its name, days left, and progress bar.
public sealed class SidebarGoal : PlainButton
{
    private readonly AppModel app;
    private readonly Border face;
    private bool selected, hovering;

    public SidebarGoal(AppModel app, LocalProgress.GoalType goal)
    {
        this.app = app;
        var tally = app.GoalTally;
        var column = new StackPanel();
        column.Children.Add(new SectionLabel("Goal", Palette.AccentText));

        var name = Ui.Text(app.GoalName(goal), 13, Palette.Label, FontWeight.SemiBold);
        name.MaxLines = 1;
        name.TextTrimming = TextTrimming.CharacterEllipsis;
        name.Margin = new Thickness(0, 4, 0, 0);
        column.Children.Add(name);

        var detail = goal.Date is { } date ? GoalDays.Left(date) : app.GoalNeedsAList ? "Choose a list" : null;
        if (detail is not null)
        {
            var line = Ui.Text(detail, 12, Palette.Label2);
            line.MaxLines = 1;
            line.TextTrimming = TextTrimming.CharacterEllipsis;
            line.Margin = new Thickness(0, 1, 0, 0);
            column.Children.Add(line);
        }
        if (tally is not null)
        {
            var bar = new Grid { ColumnSpacing = 8, Margin = new Thickness(0, 6, 0, 0) };
            bar.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
            bar.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
            var fill = new FillBar(tally.Fraction, 3) { VerticalAlignment = VerticalAlignment.Center };
            var percent = Ui.Text($"{(int)Math.Round(tally.Fraction * 100)}%", 11, Palette.Label3, mono: true);
            Grid.SetColumn(percent, 1);
            bar.Children.Add(fill);
            bar.Children.Add(percent);
            column.Children.Add(bar);
        }

        face = new Border
        {
            Padding = new Thickness(12, 10, 12, 10),
            CornerRadius = new CornerRadius(10),
            BorderThickness = new Thickness(1),
            Child = column,
        };
        Content = face;
        Click += (_, _) => app.GoToGoal();
        ContextMenu = Menu(app, goal);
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
        face.Background = selected ? Palette.Panel : hovering ? Palette.Raised2 : Palette.Raised;
        face.BorderBrush = selected ? Palette.AccentRing : Palette.Line;
    }

    private static ContextMenu Menu(AppModel app, LocalProgress.GoalType goal)
    {
        var menu = new ContextMenu();
        MenuItem Item(string text, Action action, bool needsSaving)
        {
            var item = new MenuItem { Header = text, IsEnabled = !needsSaving || !app.ProgressIsReadOnly };
            item.Click += (_, _) => action();
            return item;
        }
        if (goal.List is not null && !app.GoalNeedsAList)
        {
            menu.Items.Add(Item("Open goal", app.GoToGoal, false));
            menu.Items.Add(new Separator());
        }
        menu.Items.Add(Item("Change goal", () => app.ListSheet = new ListSheet.SetGoal(goal.List), true));
        menu.Items.Add(Item("Clear goal", app.AskToClearGoal, true));
        return menu;
    }
}
