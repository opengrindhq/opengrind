using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;

namespace OpenGrind.App;

/// A plan bar: what is left of the month or a pack, in the brand gradient, amber when low, with a visible track even when empty.
public sealed partial class PlanBar : UserControl
{
    private readonly Border fill;
    private readonly double fraction;

    public PlanBar(double fraction, bool isLow = false, double height = 6)
    {
        this.fraction = fraction;
        Height = height;
        var radius = new CornerRadius(height / 2);
        fill = new Border
        {
            Height = height, CornerRadius = radius, HorizontalAlignment = HorizontalAlignment.Left, Background = isLow ? Palette.Warning : Palette.BrandGradient,
        };
        var grid = new Grid();
        grid.Children.Add(new Border { Height = height, CornerRadius = radius, Background = Palette.Sunken, BorderBrush = Palette.Line, BorderThickness = new Thickness(1) });
        grid.Children.Add(fill);
        Content = grid;
        IsTabStop = false;
        SizeChanged += (_, _) => fill.Width = Math.Max(0, Math.Min(1, this.fraction)) * ActualWidth;
        AutomationProperties.SetName(this, $"{(int)Math.Round(fraction * 100)} percent left");
    }
}

/// The sidebar's use meter: 28 by 4 points, rounded, the accent on a visible track; amber under 15%, and an empty amber track at 0%.
public sealed partial class PlanMeter : UserControl
{
    public PlanMeter(int percentLeft, bool isLow)
    {
        var grid = new Grid { Width = 28, Height = 4 };
        grid.Children.Add(new Border
        {
            CornerRadius = new CornerRadius(2), Background = percentLeft == 0 ? Palette.Faded(Palette.Warning, 0.35) : Palette.Line2,
        });
        grid.Children.Add(new Border
        {
            CornerRadius = new CornerRadius(2), HorizontalAlignment = HorizontalAlignment.Left, Width = 28.0 * Math.Max(0, Math.Min(100, percentLeft)) / 100,
            Background = isLow ? Palette.Warning : Palette.AccentColor,
        });
        Content = grid;
        IsTabStop = false;
        AutomationProperties.SetName(this, $"{percentLeft}% of your plan left");
    }
}
