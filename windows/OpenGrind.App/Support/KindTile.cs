using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Shapes;

namespace OpenGrind.App;

/// One kind of work in the goal: how many are done and a thin bar. Compact, the count goes under the name. All has no count, because the header
/// just above it has that number: it is only the way back from a filter, the same size as the others.
public sealed partial class KindTile : PlainButton
{
    public KindTile(string title, (int Done, int Total)? count, bool selected, bool compact, Action choose)
    {
        var done = count?.Done ?? 0;
        var total = count?.Total ?? 0;
        FrameworkElement Short()
        {
            var name = Ui.Text(title, 13, Palette.Label, FontWeights.SemiBold);
            name.MaxLines = 1;
            var amount = Ui.Text("", 12.5, Palette.Label2);
            amount.Inlines.Add(new Microsoft.UI.Xaml.Documents.Run { Text = $"{done:N0}", FontWeight = Typefaces.Weight(FontWeights.SemiBold), Foreground = Palette.Label });
            amount.Inlines.Add(new Microsoft.UI.Xaml.Documents.Run { Text = $" of {total:N0}" });
            amount.Margin = new Thickness(0, 2, 0, 0);
            return Ui.Column(0, name, amount);
        }
        FrameworkElement Long()
        {
            var name = Ui.Text(title, 14, Palette.Label, FontWeights.SemiBold);
            name.MaxLines = 1;
            name.VerticalAlignment = VerticalAlignment.Bottom;
            var number = Ui.Text($"{done:N0}", 20, Palette.Label, FontWeights.Bold);
            number.CharacterSpacing = Font.Tracking(-0.4, 20);
            number.VerticalAlignment = VerticalAlignment.Bottom;
            var of = Ui.Text($" of {total:N0}", 13, Palette.Label2);
            of.VerticalAlignment = VerticalAlignment.Bottom;
            of.Margin = new Thickness(0, 0, 0, 2);
            var amount = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Bottom };
            amount.Children.Add(number);
            amount.Children.Add(of);
            var line = new Grid { ColumnSpacing = 8 };
            line.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            line.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            line.Children.Add(name);
            Grid.SetColumn(amount, 1);
            line.Children.Add(amount);
            return line;
        }
        // Both shapes take the taller one's height, so a tile changing shape beside an open card moves nothing under it.
        var shape = new Grid();
        var taller = Long();
        taller.Opacity = 0;
        taller.IsHitTestVisible = false;
        var shorter = Short();
        shorter.Opacity = 0;
        shorter.IsHitTestVisible = false;
        if (compact) { shape.Children.Add(taller); shape.Children.Add(Short()); } else { shape.Children.Add(shorter); shape.Children.Add(Long()); }
        var bar = new Grid { Height = 3, Margin = new Thickness(0, 8, 0, 0) };
        bar.Children.Add(new Border { CornerRadius = new CornerRadius(1.5), Background = Palette.FillStrong });
        var fill = new Border { CornerRadius = new CornerRadius(1.5), Background = Palette.AccentColor, HorizontalAlignment = HorizontalAlignment.Left };
        bar.Children.Add(fill);
        bar.SizeChanged += (_, e) => fill.Width = e.NewSize.Width * HomeProgress.Fraction(done, total);
        var face = Ui.Column(0, shape, bar);
        if (count is null) shape.Opacity = 0;
        var host = new Grid { Padding = new Thickness(compact ? 12 : 14, 11, compact ? 12 : 14, 12) };
        host.Children.Add(face);
        if (count is null)
        {
            var only = Ui.Text(title, compact ? 13 : 14, Palette.Label, FontWeights.SemiBold);
            only.VerticalAlignment = VerticalAlignment.Top;
            only.HorizontalAlignment = HorizontalAlignment.Left;
            host.Children.Add(only);
        }
        var border = new Border { CornerRadius = new CornerRadius(10), BorderThickness = new Thickness(1), Child = host };
        Content = border;
        Click += (_, _) => choose();
        AutomationProperties.SetName(this, count is { } c ? $"{title}, {c.Done} of {c.Total} done" : title);
        var hovering = false;
        void Paint()
        {
            border.Background = selected ? Palette.AccentTint : hovering ? Palette.Raised2 : Palette.Raised;
            border.BorderBrush = selected ? Palette.AccentRing : Palette.Line;
        }
        Hover.Track(this, (h, _) => { hovering = h; Paint(); });
        Paint();
    }
}
