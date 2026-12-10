using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;

namespace OpenGrind.App;

/// What every sheet's view answers to: Esc, Return, and the moment it is on screen.
public interface ISheetView
{
    void Cancel();
    void Confirm();
    void Opened();
}

/// Modal overlay sheet hosted inside a root `Panel` (e.g. `RootView`'s overlay layer): renders a Signal card (`Palette.Panel`,
/// `Palette.Line2`, 12 px radius) over a dimmed backdrop, supports swapping the active sheet (`Present`) and stacking a
/// nested sheet (`Over` / `CloseOver`), and routes Esc / Enter to the topmost sheet.
public sealed class SheetDialog
{
    public const double DimAlpha = 0.42;

    private readonly Panel host;
    private readonly Grid overlay;
    private readonly Border card;
    private readonly Grid frame = new();
    private Control? sheet;
    private ISheetView? view;
    private Control? over;
    private Action? overClosed;
    private TaskCompletionSource? closedTcs;
    private bool isOpen;

    public Control? Sheet => sheet;
    public Control? OverSheet => over;
    public bool IsOpen => isOpen;
    public event Action? Closed;

    public SheetDialog(Panel host)
    {
        this.host = host;
        card = new Border
        {
            Background = Palette.Panel,
            BorderBrush = Palette.Line2,
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(12),
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            Margin = new Thickness(24),
            ClipToBounds = true,
            Child = frame,
            BoxShadow = new BoxShadows(new BoxShadow { Blur = 28, OffsetY = 10, Color = Palette.DropShadow.Color }),
        };
        overlay = new Grid
        {
            Background = new SolidColorBrush(Palette.Rgba(0, 0, 0, DimAlpha)),
            Focusable = true,
            Children = { card },
        };
        overlay.AddHandler(InputElement.KeyDownEvent, OnKeyDown, RoutingStrategies.Bubble);
        overlay.DetachedFromVisualTree += (_, _) => Hide();
    }

    public void Present(Control content)
    {
        if (sheet is not null) frame.Children.Remove(sheet);
        sheet = content;
        frame.Children.Insert(0, content);
        view = content as ISheetView;
        if (isOpen && over is null) view?.Opened();
    }

    public void Over(Control content, Action closed)
    {
        CloseOver();
        var nestedCard = new Border
        {
            Child = content,
            Background = Palette.Panel,
            BorderBrush = Palette.Line2,
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(12),
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            Margin = new Thickness(16),
            ClipToBounds = true,
        };
        var layer = new Grid
        {
            Background = new SolidColorBrush(Palette.Rgba(0, 0, 0, DimAlpha)),
            Children = { nestedCard },
        };
        over = layer;
        overClosed = closed;
        frame.Children.Add(layer);
        if (isOpen) (content as ISheetView)?.Opened();
    }

    public void CloseOver()
    {
        if (over is null) return;
        frame.Children.Remove(over);
        over = null;
        var closed = overClosed;
        overClosed = null;
        closed?.Invoke();
    }

    private ISheetView? Front => over is Grid { Children: [Border { Child: ISheetView top }] } ? top : view;

    public void Show()
    {
        if (isOpen) return;
        isOpen = true;
        closedTcs = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        if (!host.Children.Contains(overlay)) host.Children.Add(overlay);
        overlay.Focus();
        Front?.Opened();
    }

    public Task ShowAsync()
    {
        Show();
        return closedTcs?.Task ?? Task.CompletedTask;
    }

    public void Hide()
    {
        if (!isOpen) return;
        isOpen = false;
        CloseOver();
        host.Children.Remove(overlay);
        closedTcs?.TrySetResult();
        closedTcs = null;
        Closed?.Invoke();
    }

    internal void TriggerCancel() => Front?.Cancel();
    internal void TriggerConfirm() => Front?.Confirm();

    private void OnKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Handled) return;
        if (e.Key == Key.Escape)
        {
            e.Handled = true;
            TriggerCancel();
        }
        else if (e.Key == Key.Enter && e.KeyModifiers == KeyModifiers.None)
        {
            if (e.Source is Button || e.Source is TextBox { AcceptsReturn: true })
                return;
            e.Handled = true;
            TriggerConfirm();
        }
    }
}
