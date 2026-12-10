using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;

namespace OpenGrind.App;

/// Shows a small modal notice for any feature that is scheduled for a later milestone, so a control never silently does nothing.
public static class NotYet
{
    private static bool showing;

    public static async void Tell(Window? owner, string what)
    {
        if (owner is null || showing) return;
        showing = true;
        try
        {
            var close = new Button
            {
                Content = "OK",
                HorizontalAlignment = HorizontalAlignment.Right,
                Padding = new Thickness(18, 6),
            };
            var dialog = new Window
            {
                Title = what,
                Width = 380,
                SizeToContent = SizeToContent.Height,
                CanResize = false,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Content = new StackPanel
                {
                    Margin = new Thickness(20),
                    Spacing = 14,
                    Children =
                    {
                        new TextBlock { Text = what, FontSize = 15, FontWeight = Avalonia.Media.FontWeight.SemiBold },
                        new TextBlock
                        {
                            Text = "This isn't on Linux yet. It comes with the next part of the app.",
                            TextWrapping = Avalonia.Media.TextWrapping.Wrap,
                            FontSize = 13,
                        },
                        close,
                    },
                },
            };
            close.Click += (_, _) => dialog.Close();
            await dialog.ShowDialog(owner);
        }
        catch { }
        finally { showing = false; }
    }
}
