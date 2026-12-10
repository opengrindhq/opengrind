using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;

namespace OpenGrind.App;

/// The top row of a page in the library: the way back when there is one, the title, and actions on the right.
public sealed class PageHeader : UserControl
{
    public PageHeader(AppModel app, string? title = null, Control? actions = null, IBrush? background = null)
    {
        var row = new Grid
        {
            Margin = new Thickness(Metrics.PageMargin, 0, Metrics.PageMargin, 0),
            Height = Metrics.ToolbarHeight - Metrics.Gutter,
            ColumnSpacing = 10,
        };
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        row.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));

        var lead = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 10, VerticalAlignment = VerticalAlignment.Center };
        if (app.CanGoBack) lead.Children.Add(new BackButton(app));
        if (title is not null)
        {
            var words = Ui.Text(title, 13, Palette.Label, FontWeight.SemiBold);
            words.VerticalAlignment = VerticalAlignment.Center;
            words.IsHitTestVisible = false;
            lead.Children.Add(words);
        }
        row.Children.Add(lead);

        if (actions is not null)
        {
            actions.VerticalAlignment = VerticalAlignment.Center;
            CaptionArea.KeepClear(actions);
            Grid.SetColumn(actions, 2);
            row.Children.Add(actions);
        }

        Content = new Border { Background = background ?? Palette.Panel, Child = row };
        Focusable = false;
        ZIndex = 1;
    }
}

/// "‹ Amazon": Back (Ctrl+[), named for the place it returns to.
public sealed class BackButton : UserControl
{
    public BackButton(AppModel app)
    {
        Content = new BackLink(app.BackTitle, "Ctrl+[", app.Back);
        Focusable = false;
    }
}
