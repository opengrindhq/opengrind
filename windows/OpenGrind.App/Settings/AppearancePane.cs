// Ported in full, apart from the app icon: Windows keeps the original icon (`AppIcon` is the Mac's Dock plug-in), and the row says so.
using System.ComponentModel;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Shapes;
using OpenGrind.Session;
using Windows.Foundation;
using Windows.UI;

namespace OpenGrind.App;

/// Settings → Appearance: the app's theme, its colour, the app icon's colour, and the editor's theme (which matches the app unless
/// pinned). All apply at once, to every window and to an interview in progress.
public sealed class AppearanceSettingsView : SettingsPaneBody
{
    public AppearanceSettingsView(AppModel app) : base(app)
    {
        app.PropertyChanged += Changed;
    }

    public override void Release() => App.PropertyChanged -= Changed;

    private void Changed(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(AppModel.Appearance) or nameof(AppModel.ColorTheme)) Rebuild();
    }

    public override IEnumerable<SettingsSection> Sections()
    {
        yield return new SettingsSection("Theme", new ThemeTiles(App.Appearance, value => App.Appearance = value));
        yield return new SettingsSection("Colour", new ColorSwatches(App.ColorTheme, theme => App.ColorTheme = theme));
        // The Dock and the app switcher are the Mac's; here the taskbar and the window's title bar take the icon (`AppIcon`).
        yield return new SettingsSection("App icon", SettingsRows.Toggle("Icon matches the colour", "In the taskbar and the title bar. The installed app's icon keeps the original.",
            App.Settings.AppIconMatchesAccent, on => App.UpdateSettings(p => p.AppIconMatchesAccent = on)));
        var track = ChoiceTrack.Make(Enum.GetValues<EditorTheme>(), App.Settings.Editor.Theme, t => App.UpdateSettings(p => p.Editor.Theme = t), t => t.Title, compact: true);
        yield return new SettingsSection("Editor",
            SettingsRows.Labeled(SettingsRows.Label("Editor theme", "Matches the app unless you pin it, say to keep code dark in a light app."), track));
        // On by default on a low-end PC (`LowEndMachine`); Windows' own animation effects still everything either way.
        yield return new SettingsSection("Motion", SettingsRows.Toggle("Reduce animations", ReduceAnimationsWords.Detail,
            App.ReducesAnimations, on => App.UpdateSettings(p => p.ReduceAnimations = on)));
    }
}

public static class ReduceAnimationsWords
{
    // The Mac's words, and the graphics card, which every Mac has (`GraphicsAdapter`).
    public const string Detail = "Keeps Home's drawings and other effects still, which spares a slower computer. It starts on for one with four cores, less than 6 GB of memory or no graphics card in use.";
}

public static class EditorThemeWords
{
    extension(EditorTheme theme)
    {
        public string Title => theme switch
        {
            EditorTheme.System => "Match the app",
            EditorTheme.Light => "Light",
            _ => "Dark",
        };
    }
}

public static class AppAppearanceWords
{
    extension(AppAppearance appearance)
    {
        public string Title => appearance switch
        {
            AppAppearance.System => "Match the system",
            AppAppearance.Light => "Light",
            _ => "Dark",
        };
    }
}

/// Three tiles with a small picture of the app in each appearance; "Match the system" is half and half.
public sealed partial class ThemeTiles : UserControl
{
    public ThemeTiles(AppAppearance selection, Action<AppAppearance> choose)
    {
        var row = new Grid { ColumnSpacing = 14, Margin = new Thickness(0, 6, 0, 6) };
        var options = Enum.GetValues<AppAppearance>();
        for (var i = 0; i < options.Length; i++)
        {
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            var option = options[i];
            var tile = new ThemeTile(option, option == selection, () => choose(option));
            Grid.SetColumn(tile, i);
            row.Children.Add(tile);
        }
        Content = row;
        IsTabStop = false;
    }

    private sealed partial class ThemeTile : PlainButton
    {
        public ThemeTile(AppAppearance option, bool selected, Action action)
        {
            var preview = new Grid { Height = 86 };
            preview.Children.Add(option switch
            {
                AppAppearance.Light => new MiniWindow(dark: false),
                AppAppearance.Dark => new MiniWindow(dark: true),
                _ => new HalfAndHalf(),
            });
            var clip = new Border { CornerRadius = new CornerRadius(9), Child = preview, Height = 86 };
            // The edge of the picture: the choice's accent when chosen, a quiet line otherwise. The halo behind it is the accent tint.
            var rim = new Border
            {
                CornerRadius = new CornerRadius(9), BorderBrush = selected ? Palette.AccentColor : Palette.Line2, BorderThickness = new Thickness(selected ? 2 : 1), IsHitTestVisible = false,
            };
            var halo = new Border { CornerRadius = new CornerRadius(12), Margin = new Thickness(-3), Background = selected ? Palette.AccentTint : null };
            var picture = new Grid();
            picture.Children.Add(halo);
            picture.Children.Add(clip);
            picture.Children.Add(rim);
            var radio = new Border
            {
                Width = 14, Height = 14, CornerRadius = new CornerRadius(7), BorderBrush = selected ? Palette.AccentColor : Palette.Line2,
                BorderThickness = new Thickness(selected ? 4 : 1),
            };
            var name = Ui.Text(option.Title, 12.5, Palette.Label, FontWeights.Medium);
            name.VerticalAlignment = VerticalAlignment.Center;
            var label = Ui.Row(7, radio, name);
            label.HorizontalAlignment = HorizontalAlignment.Center;
            var column = new StackPanel { Spacing = 10 };
            column.Children.Add(picture);
            column.Children.Add(label);
            Content = column;
            Click += (_, _) => action();
            AutomationProperties.SetName(this, $"Appearance: {option.Title}");
            Hover.Track(this, (hovering, _) => { if (!selected) rim.BorderBrush = hovering ? Palette.Glyph3 : Palette.Line2; });
        }
    }

    /// "Match the system": the light picture with the dark one over its right part, the edge between them slanted as the Mac's is (from 55% of the width at the
    /// top to 45% at the bottom). WinUI clips only to rectangles, so the dark picture is shown through thin bands, each starting a little further left than the
    /// one above.
    private sealed partial class HalfAndHalf : Grid
    {
        private const double Band = 3;
        private readonly Canvas bands = new();

        public HalfAndHalf()
        {
            Children.Add(new MiniWindow(dark: false));
            Children.Add(bands);
            SizeChanged += (_, _) => Fit();
        }

        private void Fit()
        {
            double w = ActualWidth, h = ActualHeight;
            bands.Children.Clear();
            if (w <= 0 || h <= 0) return;
            for (var y = 0.0; y < h; y += Band)
            {
                var height = Math.Min(Band, h - y);
                var edge = w * (0.55 - 0.1 * (y + height / 2) / h);
                var strip = new Grid { Width = w, Height = height, Clip = new RectangleGeometry { Rect = new Rect(edge, 0, w - edge, height) } };
                strip.Children.Add(new MiniWindow(dark: true) { Width = w, Height = h, VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(0, -y, 0, 0) });
                Canvas.SetTop(strip, y);
                bands.Children.Add(strip);
            }
        }
    }
}

/// One swatch per colour theme, in the theme file's order: the theme's accent into its partner, its name beneath, a ring round the chosen one. A
/// theme added to the file shows here as it is.
public sealed partial class ColorSwatches : UserControl
{
    public ColorSwatches(ColorTheme selection, Action<ColorTheme> choose)
    {
        var row = new Grid { ColumnSpacing = 6, Margin = new Thickness(0, 4, 0, 4), VerticalAlignment = VerticalAlignment.Top };
        var themes = ColorTheme.All;
        for (var i = 0; i < themes.Count; i++)
        {
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            var theme = themes[i];
            var swatch = new Swatch(theme, theme.Id == selection.Id, () => choose(theme));
            Grid.SetColumn(swatch, i);
            row.Children.Add(swatch);
        }
        Content = row;
        IsTabStop = false;
    }

    private sealed partial class Swatch : PlainButton
    {
        public Swatch(ColorTheme theme, bool selected, Action action)
        {
            var fill = new LinearGradientBrush { StartPoint = new Point(0, 0), EndPoint = new Point(1, 1) };
            fill.GradientStops.Add(new GradientStop { Color = theme.Light.Accent.Color, Offset = 0 });
            fill.GradientStops.Add(new GradientStop { Color = theme.Light.Accent2.Color, Offset = 1 });
            var disc = new Grid { Width = 30, Height = 30 };
            disc.Children.Add(new Ellipse { Fill = fill, Stroke = new SolidColorBrush(Palette.Rgba(0, 0, 0, 0.12)), StrokeThickness = 1 });
            if (selected) disc.Children.Add(new Ellipse { Width = 12, Height = 12, Fill = new SolidColorBrush(Palette.Rgba(255, 255, 255, 0.95)) });
            var ring = new Border
            {
                Padding = new Thickness(4), CornerRadius = new CornerRadius(19), BorderThickness = new Thickness(2), Child = disc, HorizontalAlignment = HorizontalAlignment.Center,
                BorderBrush = selected ? Palette.AccentColor : new SolidColorBrush(Microsoft.UI.Colors.Transparent),
            };
            var name = Ui.Text(theme.Name, 11.5, selected ? Palette.Label : Palette.Label2, selected ? FontWeights.SemiBold : FontWeights.Normal);
            name.HorizontalAlignment = HorizontalAlignment.Center;
            var column = new StackPanel { Spacing = 6, Padding = new Thickness(0, 4, 0, 4) };
            column.Children.Add(ring);
            column.Children.Add(name);
            Content = column;
            Click += (_, _) => action();
            AutomationProperties.SetName(this, $"Colour: {theme.Name}");
            Hover.Track(this, (hovering, _) => { if (!selected) ring.BorderBrush = hovering ? Palette.Line2 : new SolidColorBrush(Microsoft.UI.Colors.Transparent); });
        }
    }
}

/// The app in miniature, in its appearance's fixed colours (it shows an appearance, not the current one) and the colour theme's gradient.
public sealed partial class MiniWindow : Grid
{
    public MiniWindow(bool dark)
    {
        var tones = ColorTheme.Current.ToneSet(dark);
        Color accent = tones.Accent.Color, accent2 = tones.Accent2.Color;
        LinearGradientBrush Brand(Point from, Point to)
        {
            var brush = new LinearGradientBrush { StartPoint = from, EndPoint = to };
            brush.GradientStops.Add(new GradientStop { Color = accent, Offset = 0 });
            brush.GradientStops.Add(new GradientStop { Color = accent2, Offset = 1 });
            return brush;
        }
        var bar = new SolidColorBrush(dark ? Palette.Rgba(255, 255, 255, 0.12) : Palette.Rgba(0, 0, 0, 0.09));
        Background = new SolidColorBrush(dark ? Color.FromArgb(255, 11, 12, 16) : Color.FromArgb(255, 237, 238, 243));
        ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(44) });
        ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

        var side = new StackPanel { Spacing = 4, Padding = new Thickness(8), VerticalAlignment = VerticalAlignment.Top };
        side.Children.Add(new Ellipse { Width = 7, Height = 7, Fill = Brand(new Point(0, 0), new Point(1, 1)), Margin = new Thickness(0, 0, 0, 3), HorizontalAlignment = HorizontalAlignment.Left });
        for (var index = 0; index < 3; index++)
        {
            side.Children.Add(new Rectangle { RadiusX = 1.5, RadiusY = 1.5, Fill = bar, Width = index == 0 ? 22 : 18, Height = 3, HorizontalAlignment = HorizontalAlignment.Left });
        }
        Children.Add(side);

        var lines = new StackPanel { Spacing = 5, Padding = new Thickness(9) };
        lines.Children.Add(new Rectangle { RadiusX = 2, RadiusY = 2, Fill = Brand(new Point(0, 0), new Point(1, 0)), Width = 34, Height = 4, HorizontalAlignment = HorizontalAlignment.Left });
        lines.Children.Add(new Rectangle { RadiusX = 2, RadiusY = 2, Fill = bar, Height = 4 });
        lines.Children.Add(new Rectangle { RadiusX = 2, RadiusY = 2, Fill = bar, Width = 52, Height = 4, HorizontalAlignment = HorizontalAlignment.Left });
        var panel = new Border
        {
            Margin = new Thickness(0, 6, 6, 6), CornerRadius = new CornerRadius(5), Child = lines,
            Background = new SolidColorBrush(dark ? Color.FromArgb(255, 19, 20, 25) : Microsoft.UI.Colors.White),
            BorderBrush = new SolidColorBrush(dark ? Palette.Rgba(255, 255, 255, 0.07) : Palette.Rgba(0, 0, 0, 0.07)), BorderThickness = new Thickness(0.5),
        };
        SetColumn(panel, 1);
        Children.Add(panel);
        IsHitTestVisible = false;
    }
}
