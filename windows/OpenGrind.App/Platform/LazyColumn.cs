using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Windows.Foundation;

namespace OpenGrind.App;

/// SwiftUI's `LazyVStack` for views whose heights are known before they are made: one is made as the page scrolls near it, and kept. The
/// column is as tall as all of them from the start, so nothing moves as they come. No twin.
public sealed partial class LazyColumn : Panel
{
    private sealed record Slot(double Y, double Height, Func<FrameworkElement> Make)
    {
        public FrameworkElement? View { get; set; }
    }

    /// How far beyond the part on screen views are made, so that scrolling and the Tab key find them there.
    private const double Ahead = 800;
    private List<Slot> slots = [];
    private double height;

    public void Show(IEnumerable<(double Height, Func<FrameworkElement> Make)> views)
    {
        Children.Clear();
        slots = [];
        height = 0;
        foreach (var (tall, make) in views)
        {
            slots.Add(new Slot(height, tall, make));
            height += tall;
        }
        InvalidateMeasure();
    }

    /// Makes what `from` to `to` shows, in this column's own points.
    public void Reach(double from, double to)
    {
        foreach (var slot in slots)
        {
            if (slot.View is not null || slot.Y + slot.Height < from - Ahead) continue;
            if (slot.Y > to + Ahead) break;
            slot.View = slot.Make();
            // In the page's order, which is the Tab key's.
            Children.Insert(slots.TakeWhile(s => !ReferenceEquals(s, slot)).Count(s => s.View is not null), slot.View);
        }
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        var width = double.IsFinite(availableSize.Width) ? availableSize.Width : 800;
        foreach (var slot in slots) slot.View?.Measure(new Size(width, slot.Height));
        return new Size(width, height);
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        foreach (var slot in slots) slot.View?.Arrange(new Rect(0, slot.Y, finalSize.Width, slot.Height));
        return finalSize;
    }
}
