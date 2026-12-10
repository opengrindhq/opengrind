using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;

namespace OpenGrind.App;

/// A room's top row: Back on the left, optional center control, trailing action on the right keeping clear of CSD caption buttons.
public sealed class RoomTopRow : Grid
{
    public static double CaptionReserve => CaptionArea.ButtonsWidth > 0 ? CaptionArea.ButtonsWidth + CaptionArea.Gap : 14;
    public const double LeadingPastToggle = 52;
    public const double Leading = 24;
    private const double SideMinimum = LeadingPastToggle + 14 + 140;

    public RoomTopRow(Control back, Control? centre, Control trailing, bool leadingToggle = true)
    {
        Height = Metrics.ToolbarHeight;
        ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star) { MinWidth = SideMinimum });
        ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star) { MinWidth = SideMinimum });

        var left = new Border { Padding = new Thickness(leadingToggle ? LeadingPastToggle : Leading, 0, 14, 0), VerticalAlignment = VerticalAlignment.Center, Child = back };
        back.HorizontalAlignment = HorizontalAlignment.Left;
        Children.Add(left);

        if (centre is not null)
        {
            centre.VerticalAlignment = VerticalAlignment.Center;
            SetColumn(centre, 1);
            Children.Add(centre);
        }

        var right = new Border { Padding = new Thickness(14, 0, CaptionReserve, 0), VerticalAlignment = VerticalAlignment.Center, Child = trailing };
        trailing.HorizontalAlignment = HorizontalAlignment.Right;
        SetColumn(right, 2);
        Children.Add(right);
    }
}

public sealed class RoomProblemToggle : UserControl
{
    public RoomProblemToggle(bool showStatement, Action toggle)
    {
        var button = new IconButton("sidebar.left", showStatement ? "Hide the problem" : "Show the problem", toggle,
            help: showStatement ? "Hide the problem (Ctrl+Shift+S)" : "Show the problem (Ctrl+Shift+S)", isOn: showStatement);
        TopRow.Register(button);
        Content = button;
        Focusable = false;
    }
}
