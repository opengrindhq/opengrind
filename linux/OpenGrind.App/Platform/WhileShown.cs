using System.ComponentModel;
using Avalonia.Controls;

namespace OpenGrind.App;

/// A view's subscription to an `INotifyPropertyChanged` model, active only while the view is mounted (`Loaded`..`Unloaded`).
public sealed class WhileShown
{
    private readonly INotifyPropertyChanged source;
    private readonly PropertyChangedEventHandler handler;

    public bool IsListening { get; private set; }

    public WhileShown(INotifyPropertyChanged source, PropertyChangedEventHandler handler)
    {
        this.source = source;
        this.handler = handler;
    }

    public void Shown()
    {
        if (IsListening) return;
        source.PropertyChanged += handler;
        IsListening = true;
    }

    public void Hidden()
    {
        if (!IsListening) return;
        source.PropertyChanged -= handler;
        IsListening = false;
    }

    /// Listens to `source` while `view` is loaded on screen.
    public static WhileShown Attach(Control view, INotifyPropertyChanged source, PropertyChangedEventHandler handler)
    {
        var listening = new WhileShown(source, handler);
        view.Loaded += (_, _) => listening.Shown();
        view.Unloaded += (_, _) => listening.Hidden();
        view.DetachedFromVisualTree += (_, _) => listening.Hidden();
        if (view.IsLoaded) listening.Shown();
        return listening;
    }
}
