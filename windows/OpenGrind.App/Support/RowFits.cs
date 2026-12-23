using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Windows.Foundation;

namespace OpenGrind.App;

/// Views side by side with the first giving way: the others take what they need and the first takes the rest, so a long title is cut and its
/// tags stay beside it.
public sealed partial class AdjacentRow : Panel
{
    public double Spacing { get; set; } = 10;

    protected override Size MeasureOverride(Size availableSize)
    {
        double others = 0, height = 0;
        for (var i = 1; i < Children.Count; i++)
        {
            Children[i].Measure(new Size(double.PositiveInfinity, availableSize.Height));
            others += Children[i].DesiredSize.Width + Spacing;
            height = Math.Max(height, Children[i].DesiredSize.Height);
        }
        if (Children.Count > 0)
        {
            Children[0].Measure(new Size(Math.Max(0, availableSize.Width - others), availableSize.Height));
            others += Children[0].DesiredSize.Width;
            height = Math.Max(height, Children[0].DesiredSize.Height);
        }
        return new Size(Math.Min(availableSize.Width, others), height);
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        double x = 0;
        foreach (var child in Children)
        {
            var size = child.DesiredSize;
            child.Arrange(new Rect(x, (finalSize.Height - size.Height) / 2, size.Width, size.Height));
            x += size.Width + Spacing;
        }
        return finalSize;
    }
}

/// SwiftUI's `ViewThatFits`: the first of its children whose natural width fits is drawn, the last if none does. The others take no place and
/// are never seen or clicked.
public sealed partial class OneOfFits : Panel
{
    private int chosen;

    protected override Size MeasureOverride(Size availableSize)
    {
        var infinite = new Size(double.PositiveInfinity, availableSize.Height);
        if (Children.Count == 0) return new Size(0, 0);
        foreach (var child in Children) child.Measure(infinite);
        // The first that fits, else the last.
        chosen = Children.Count - 1;
        for (var i = 0; i < Children.Count; i++)
        {
            if (Children[i].DesiredSize.Width <= availableSize.Width + 0.5) { chosen = i; break; }
        }
        Children[chosen].Measure(new Size(availableSize.Width, availableSize.Height));
        // With no width on offer (in a row that sizes to its content) it is as wide as what it chose.
        return new Size(double.IsInfinity(availableSize.Width) ? Children[chosen].DesiredSize.Width : availableSize.Width, Children[chosen].DesiredSize.Height);
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        for (var i = 0; i < Children.Count; i++)
        {
            var on = i == chosen;
            Children[i].Opacity = on ? 1 : 0;
            Children[i].IsHitTestVisible = on;
            Children[i].Arrange(on ? new Rect(0, 0, finalSize.Width, finalSize.Height) : new Rect(0, 0, 0, 0));
        }
        return finalSize;
    }
}
