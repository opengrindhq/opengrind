using System.ComponentModel;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using OpenGrind.Session;

namespace OpenGrind.App;

/// Settings -> Appearance: the app's theme, its colour, the app icon's colour, the editor's theme, and motion.
public sealed class AppearanceSettingsView : SettingsPaneBody
{
    public AppearanceSettingsView(AppModel app) : base(app) { }

    public override void Attach()
    {
        App.PropertyChanged -= Changed;
        App.PropertyChanged += Changed;
    }

    public override void Release() => App.PropertyChanged -= Changed;

    private void Changed(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is not (nameof(AppModel.Appearance) or nameof(AppModel.ColorTheme))) return;
        if (Dispatcher.UIThread.CheckAccess()) Rebuild();
        else Dispatcher.UIThread.Post(Rebuild);
    }

    public override IEnumerable<SettingsSection> Sections()
    {
        yield return new SettingsSection("Theme", new ThemeTiles(App.Appearance, value => App.Appearance = value));
        yield return new SettingsSection("Colour", new ColorSwatches(App.ColorTheme, theme => App.ColorTheme = theme));
        yield return new SettingsSection("App icon", SettingsRows.Toggle("Icon matches the colour", "In the taskbar and the window icon. The installed app's launcher icon keeps the original.",
            App.Settings.AppIconMatchesAccent, on => App.UpdateSettings(p => p.AppIconMatchesAccent = on)));
        var track = ChoiceTrack.Make(Enum.GetValues<EditorTheme>(), App.Settings.Editor.Theme, t => App.UpdateSettings(p => p.Editor.Theme = t), t => t.Title, compact: true);
        yield return new SettingsSection("Editor",
            SettingsRows.Labeled(SettingsRows.Label("Editor theme", "Matches the app unless you pin it, say to keep code dark in a light app."), track));
        yield return new SettingsSection("Motion", SettingsRows.Toggle("Reduce animations", ReduceAnimationsWords.Detail,
            App.ReducesAnimations, on => App.UpdateSettings(p => p.ReduceAnimations = on)));
    }
}

public static class ReduceAnimationsWords
{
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

/// Three tiles with a small picture of the app in each appearance; "Match the system" is half and half with a slanted seam.
public sealed class ThemeTiles : UserControl
{
    public ThemeTiles(AppAppearance selection, Action<AppAppearance> choose)
    {
        var row = new Grid { ColumnSpacing = 14, Margin = new Thickness(0, 6, 0, 6) };
        var options = Enum.GetValues<AppAppearance>();
        for (var i = 0; i < options.Length; i++)
        {
            row.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
            var option = options[i];
            var tile = new ThemeTile(option, option == selection, () => choose(option));
            Grid.SetColumn(tile, i);
            row.Children.Add(tile);
        }
        Content = row;
        Focusable = false;
    }

    private sealed class ThemeTile : PlainButton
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
            var clip = new Border { CornerRadius = new CornerRadius(9), ClipToBounds = true, Child = preview, Height = 86 };
            var rim = new Border
            {
                CornerRadius = new CornerRadius(9),
                BorderBrush = selected ? Palette.AccentColor : Palette.Line2,
                BorderThickness = new Thickness(selected ? 2 : 1),
                IsHitTestVisible = false,
            };
            var halo = new Border { CornerRadius = new CornerRadius(12), Margin = new Thickness(-3), Background = selected ? Palette.AccentTint : null };
            var picture = new Grid();
            picture.Children.Add(halo);
            picture.Children.Add(clip);
            picture.Children.Add(rim);
            var radio = new Border
            {
                Width = 14,
                Height = 14,
                CornerRadius = new CornerRadius(7),
                BorderBrush = selected ? Palette.AccentColor : Palette.Line2,
                BorderThickness = new Thickness(selected ? 4 : 1),
            };
            var name = Ui.Text(option.Title, 12.5, Palette.Label, FontWeight.Medium);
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

    /// "Match the system": light on the left, dark on the right, clipped along the exact slanted seam (55% top -> 45% bottom).
    private sealed class HalfAndHalf : Grid
    {
        private readonly MiniWindow dark = new(dark: true);

        public HalfAndHalf()
        {
            Children.Add(new MiniWindow(dark: false));
            Children.Add(dark);
            SizeChanged += (_, _) => ClipDark();
        }

        private void ClipDark()
        {
            double w = Bounds.Width, h = Bounds.Height;
            if (w <= 0 || h <= 0) return;
            var figure = new PathFigure
            {
                StartPoint = new Point(w * 0.55, 0),
                IsClosed = true,
                Segments =
                [
                    new LineSegment { Point = new Point(w, 0) },
                    new LineSegment { Point = new Point(w, h) },
                    new LineSegment { Point = new Point(w * 0.45, h) },
                ],
            };
            dark.Clip = new PathGeometry { Figures = [figure] };
        }
    }
}

/// One swatch per colour theme, in the theme file's order.
public sealed class ColorSwatches : UserControl
{
    public ColorSwatches(ColorTheme selection, Action<ColorTheme> choose)
    {
        var row = new Grid { ColumnSpacing = 6, Margin = new Thickness(0, 4, 0, 4), VerticalAlignment = VerticalAlignment.Top };
        var themes = ColorTheme.All;
        for (var i = 0; i < themes.Count; i++)
        {
            row.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
            var theme = themes[i];
            var swatch = new Swatch(theme, theme.Id == selection.Id, () => choose(theme));
            Grid.SetColumn(swatch, i);
            row.Children.Add(swatch);
        }
        Content = row;
        Focusable = false;
    }

    private sealed class Swatch : PlainButton
    {
        public Swatch(ColorTheme theme, bool selected, Action action)
        {
            var fill = new LinearGradientBrush
            {
                StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
                EndPoint = new RelativePoint(1, 1, RelativeUnit.Relative),
                GradientStops =
                [
                    new GradientStop { Color = theme.Light.Accent.Color, Offset = 0 },
                    new GradientStop { Color = theme.Light.Accent2.Color, Offset = 1 },
                ],
            };
            var disc = new Grid { Width = 30, Height = 30 };
            disc.Children.Add(new Ellipse { Fill = fill, Stroke = new SolidColorBrush(Palette.Rgba(0, 0, 0, 0.12)), StrokeThickness = 1 });
            if (selected) disc.Children.Add(new Ellipse { Width = 12, Height = 12, Fill = new SolidColorBrush(Palette.Rgba(255, 255, 255, 0.95)) });
            var ring = new Border
            {
                Padding = new Thickness(4),
                CornerRadius = new CornerRadius(19),
                BorderThickness = new Thickness(2),
                Child = disc,
                HorizontalAlignment = HorizontalAlignment.Center,
                BorderBrush = selected ? Palette.AccentColor : Brushes.Transparent,
            };
            var name = Ui.Text(theme.Name, 11.5, selected ? Palette.Label : Palette.Label2, selected ? FontWeight.SemiBold : FontWeight.Normal);
            name.HorizontalAlignment = HorizontalAlignment.Center;
            var column = new StackPanel { Spacing = 6, Margin = new Thickness(0, 4, 0, 4) };
            column.Children.Add(ring);
            column.Children.Add(name);
            Content = column;
            Click += (_, _) => action();
            AutomationProperties.SetName(this, $"Colour: {theme.Name}");
            Hover.Track(this, (hovering, _) => { if (!selected) ring.BorderBrush = hovering ? Palette.Line2 : Brushes.Transparent; });
        }
    }
}

/// The app in miniature, in its appearance's fixed colours and the colour theme's gradient.
public sealed class MiniWindow : Grid
{
    public MiniWindow(bool dark)
    {
        var tones = ColorTheme.Current.ToneSet(dark);
        Color accent = tones.Accent.Color, accent2 = tones.Accent2.Color;
        LinearGradientBrush Brand(RelativePoint from, RelativePoint to) => new()
        {
            StartPoint = from,
            EndPoint = to,
            GradientStops =
            [
                new GradientStop { Color = accent, Offset = 0 },
                new GradientStop { Color = accent2, Offset = 1 },
            ],
        };
        var bar = new SolidColorBrush(dark ? Palette.Rgba(255, 255, 255, 0.12) : Palette.Rgba(0, 0, 0, 0.09));
        Background = new SolidColorBrush(dark ? Color.FromArgb(255, 11, 12, 16) : Color.FromArgb(255, 237, 238, 243));
        ColumnDefinitions.Add(new ColumnDefinition(44, GridUnitType.Pixel));
        ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));

        var side = new StackPanel { Spacing = 4, Margin = new Thickness(8), VerticalAlignment = VerticalAlignment.Top };
        side.Children.Add(new Ellipse
        {
            Width = 7,
            Height = 7,
            Fill = Brand(new RelativePoint(0, 0, RelativeUnit.Relative), new RelativePoint(1, 1, RelativeUnit.Relative)),
            Margin = new Thickness(0, 0, 0, 3),
            HorizontalAlignment = HorizontalAlignment.Left,
        });
        for (var index = 0; index < 3; index++)
        {
            side.Children.Add(new Rectangle { RadiusX = 1.5, RadiusY = 1.5, Fill = bar, Width = index == 0 ? 22 : 18, Height = 3, HorizontalAlignment = HorizontalAlignment.Left });
        }
        Children.Add(side);

        var lines = new StackPanel { Spacing = 5, Margin = new Thickness(9) };
        lines.Children.Add(new Rectangle
        {
            RadiusX = 2,
            RadiusY = 2,
            Fill = Brand(new RelativePoint(0, 0, RelativeUnit.Relative), new RelativePoint(1, 0, RelativeUnit.Relative)),
            Width = 34,
            Height = 4,
            HorizontalAlignment = HorizontalAlignment.Left,
        });
        lines.Children.Add(new Rectangle { RadiusX = 2, RadiusY = 2, Fill = bar, Height = 4 });
        lines.Children.Add(new Rectangle { RadiusX = 2, RadiusY = 2, Fill = bar, Width = 52, Height = 4, HorizontalAlignment = HorizontalAlignment.Left });
        var panel = new Border
        {
            Margin = new Thickness(0, 6, 6, 6),
            CornerRadius = new CornerRadius(5),
            Child = lines,
            Background = new SolidColorBrush(dark ? Color.FromArgb(255, 19, 20, 25) : Colors.White),
            BorderBrush = new SolidColorBrush(dark ? Palette.Rgba(255, 255, 255, 0.07) : Palette.Rgba(0, 0, 0, 0.07)),
            BorderThickness = new Thickness(0.5),
        };
        SetColumn(panel, 1);
        Children.Add(panel);
        IsHitTestVisible = false;
    }
}
