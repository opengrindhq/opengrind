using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Layout;

namespace OpenGrind.App;

public sealed class PlanBar : UserControl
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
            Height = height,
            CornerRadius = radius,
            HorizontalAlignment = HorizontalAlignment.Left,
            Background = isLow ? Palette.Warning : Palette.BrandGradient,
        };
        Content = new Grid
        {
            Children =
            {
                new Border { Height = height, CornerRadius = radius, Background = Palette.Sunken, BorderBrush = Palette.Line, BorderThickness = new Thickness(1) },
                fill,
            },
        };
        Focusable = false;
        SizeChanged += (_, _) => fill.Width = Math.Max(0, Math.Min(1, this.fraction)) * Bounds.Width;
        AutomationProperties.SetName(this, $"{(int)Math.Round(fraction * 100)} percent left");
    }
}

public sealed class PlanMeter : UserControl
{
    public PlanMeter(int percentLeft, bool isLow)
    {
        Content = new Grid
        {
            Width = 28,
            Height = 4,
            Children =
            {
                new Border
                {
                    CornerRadius = new CornerRadius(2),
                    Background = percentLeft == 0 ? Palette.Faded(Palette.Warning, 0.35) : Palette.Line2,
                },
                new Border
                {
                    CornerRadius = new CornerRadius(2),
                    HorizontalAlignment = HorizontalAlignment.Left,
                    Width = 28.0 * Math.Max(0, Math.Min(100, percentLeft)) / 100,
                    Background = isLow ? Palette.Warning : Palette.AccentColor,
                },
            },
        };
        Focusable = false;
        AutomationProperties.SetName(this, $"{percentLeft}% of your plan left");
    }
}
