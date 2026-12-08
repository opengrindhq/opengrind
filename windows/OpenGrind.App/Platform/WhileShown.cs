using System.ComponentModel;

namespace OpenGrind.App;

/// A view's listening to a model, only while the view is on screen: from Loaded to Unloaded. SwiftUI redraws only the views on screen by
/// itself; a WinUI view that listens from its constructor keeps listening when it is made and replaced before it is ever shown, since a
/// view never loaded is never unloaded, and redraws off screen for as long as the model lives.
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

    /// Loaded: listens, once however often a view is loaded.
    public void Shown()
    {
        if (IsListening) return;
        source.PropertyChanged += handler;
        IsListening = true;
    }

    /// Unloaded: stops.
    public void Hidden()
    {
        if (!IsListening) return;
        source.PropertyChanged -= handler;
        IsListening = false;
    }

#if !OG_PURE
    /// Listens to `source` while `view` is on screen.
    public static WhileShown Attach(Microsoft.UI.Xaml.FrameworkElement view, INotifyPropertyChanged source, PropertyChangedEventHandler handler)
    {
        var listening = new WhileShown(source, handler);
        view.Loaded += (_, _) => listening.Shown();
        view.Unloaded += (_, _) => listening.Hidden();
        if (view.IsLoaded) listening.Shown();
        return listening;
    }
#endif
}
