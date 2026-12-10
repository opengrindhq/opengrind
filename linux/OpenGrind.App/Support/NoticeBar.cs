using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Layout;
using Avalonia.Media;

namespace OpenGrind.App;

/// A quiet or warning banner bar at the top of a library panel with optional trailing action buttons.
public sealed class NoticeBar : UserControl
{
    public enum ToneKind { Quiet, Warning }

    public NoticeBar(ToneKind tone, string text, params Control[] actions)
    {
        Control lead = tone == ToneKind.Quiet
            ? new Ellipse { Width = 7, Height = 7, Fill = Palette.BrandGradient, VerticalAlignment = VerticalAlignment.Center }
            : Ui.Image("exclamationmark.triangle.fill", 12, Palette.Warning);
        var words = Ui.Text(text, 12.5, Palette.Label);
        words.TextWrapping = TextWrapping.Wrap;
        words.VerticalAlignment = VerticalAlignment.Center;
        var row = new Grid { ColumnSpacing = 12 };
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        row.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        Grid.SetColumn(words, 1);
        var buttons = Ui.Row(6, actions);
        Grid.SetColumn(buttons, 2);
        row.Children.Add(lead);
        row.Children.Add(words);
        row.Children.Add(buttons);
        var box = new Border
        {
            Padding = new Thickness(14, 10, 14, 10),
            CornerRadius = new CornerRadius(10),
            Background = tone == ToneKind.Quiet ? Palette.Raised : Palette.WarningFill,
            Child = row,
        };
        if (tone == ToneKind.Quiet)
        {
            box.BorderBrush = Palette.Line;
            box.BorderThickness = new Thickness(1);
        }
        Content = box;
        Focusable = false;
    }
}
