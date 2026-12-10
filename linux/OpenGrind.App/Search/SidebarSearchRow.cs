using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;

namespace OpenGrind.App;

/// The sidebar's entry into global search (`Ctrl+K`).
public sealed class SidebarSearchRow : PlainButton
{
    public SidebarSearchRow(Action action)
    {
        var glass = Ui.Image("magnifyingglass", 12.5, Palette.Label3);
        glass.Width = 16;
        var words = Ui.Text("Search", 13, Palette.Label3, FontWeight.Medium);
        words.VerticalAlignment = VerticalAlignment.Center;
        var keys = new KeyHint(KeyHint.Windows("⌘K")) { VerticalAlignment = VerticalAlignment.Center };
        var row = new Grid { ColumnSpacing = 10 };
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        row.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        Grid.SetColumn(words, 1);
        Grid.SetColumn(keys, 2);
        row.Children.Add(glass);
        row.Children.Add(words);
        row.Children.Add(keys);
        var face = new Border
        {
            Height = 32,
            CornerRadius = new CornerRadius(8),
            Padding = new Thickness(10, 0, 8, 0),
            Background = Palette.Fill2,
            Child = row,
        };
        Content = face;
        Click += (_, _) => action();
        this.Help("Search everything (Ctrl+K)");
        AutomationProperties.SetName(this, "Search, Control K");
        Hover.Track(this, (hovering, _) =>
        {
            face.Background = hovering ? Palette.Fill : Palette.Fill2;
            glass.Foreground = words.Foreground = hovering ? Palette.Label2 : Palette.Label3;
        });
    }
}
