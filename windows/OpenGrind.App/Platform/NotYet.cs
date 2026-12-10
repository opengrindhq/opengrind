using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace OpenGrind.App;

/// What a control does that needs a part of the app not on Windows yet: it says so, in a small dialog, and nothing else happens. A control
/// that went nowhere would read as broken.
public static class NotYet
{
    private static bool showing;

    public static async void Tell(XamlRoot? root, string what)
    {
        if (root is null || showing) return;
        showing = true;
        try
        {
            var dialog = new ContentDialog
            {
                XamlRoot = root, RequestedTheme = Palette.IsDark ? ElementTheme.Dark : ElementTheme.Light, Title = what, Content = "This isn't on Windows yet. It comes with the next part of the app.", CloseButtonText = "OK",
                DefaultButton = ContentDialogButton.Close,
            };
            await dialog.ShowAsync();
        }
        catch { }
        finally { showing = false; }
    }
}
