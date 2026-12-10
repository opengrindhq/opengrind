using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using OpenGrind.Core;
using OpenGrind.Runner;

namespace OpenGrind.App;

/// Quiet inline status line showing where a language's runtime stands (download prompt, progress bar, or error).
public sealed class RuntimeLine : UserControl
{
    private readonly AppModel app;
    private readonly CodeLanguage language;
    private readonly Action<CodeLanguage, RuntimeState> heard;

    public RuntimeLine(AppModel app, CodeLanguage language)
    {
        this.app = app;
        this.language = language;
        heard = (changed, _) =>
        {
            if (changed == language) Dispatcher.UIThread.Post(Show);
        };
        AttachedToVisualTree += (_, _) =>
        {
            RuntimeStore.Shared.Changed -= heard;
            RuntimeStore.Shared.Changed += heard;
            Show();
        };
        DetachedFromVisualTree += (_, _) => RuntimeStore.Shared.Changed -= heard;
        Focusable = false;
        Show();
    }

    public static bool HasNews(AppModel app, CodeLanguage language) => Words(app, language, RuntimeStore.Shared.State(language)) is not null;

    public static (string Text, bool IsProblem, double? Fraction)? Words(AppModel app, CodeLanguage language, RuntimeState state)
    {
        if (language == CodeLanguage.Sql) return null;
        if (app.Toolchains?.Rows.FirstOrDefault(r => r.Language == language) is { IsInstalled: true }) return null;
        var name = language.DisplayName;
        return state switch
        {
            RuntimeState.Ready => null,
            RuntimeState.Missing missing => ($"{name} isn't on this PC yet. OpenGrind downloads it once, about {ToolchainReport.Megabytes(missing.Bytes)}, at the first run.", false, null),
            RuntimeState.Downloading d => ($"Downloading {name}… {ToolchainReport.Megabytes(d.Received)} of {ToolchainReport.Megabytes(d.Total)}", false, d.Fraction),
            RuntimeState.Failed failed => ($"{name} couldn't be downloaded: {failed.Reason}", true, null),
            _ => ($"{name} can't run on this PC.", true, null),
        };
    }

    private void Show()
    {
        var state = RuntimeStore.Shared.State(language);
        if (Words(app, language, state) is not { } words)
        {
            Content = null;
            IsVisible = false;
            return;
        }
        IsVisible = true;
        var glyph = Ui.Image(
            words.IsProblem ? "exclamationmark.triangle.fill" : state is RuntimeState.Downloading ? "arrow.down.circle" : "info.circle",
            12,
            words.IsProblem ? Palette.Warning : Palette.Label3);
        glyph.VerticalAlignment = VerticalAlignment.Top;
        glyph.Margin = new Thickness(0, 1, 0, 0);

        var text = Ui.Text(words.Text, 12, words.IsProblem ? Palette.Label : Palette.Label2);
        text.TextWrapping = TextWrapping.Wrap;
        var column = Ui.Column(6, text);

        if (words.Fraction is { } fraction)
        {
            var clamped = Math.Clamp(fraction, 0, 1);
            var track = new Grid { Height = 4, Width = 280, HorizontalAlignment = HorizontalAlignment.Left };
            track.Children.Add(new Rectangle { RadiusX = 2, RadiusY = 2, Fill = Palette.FillStrong });
            track.Children.Add(new Rectangle { RadiusX = 2, RadiusY = 2, Fill = Palette.AccentColor, HorizontalAlignment = HorizontalAlignment.Left, Width = 280 * clamped });
            column.Children.Add(track);
        }
        if (state is RuntimeState.Missing or RuntimeState.Failed)
        {
            var button = new OpenGrindButton(
                OpenGrindButton.Words(state is RuntimeState.Failed ? "Try again" : "Download now", OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small),
                OpenGrindButton.Kind.Secondary,
                OpenGrindButton.Size.Small)
            { HorizontalAlignment = HorizontalAlignment.Left };
            button.Click += async (_, _) =>
            {
                await RuntimeStore.Shared.Provide(language);
                await app.DetectToolchains();
            };
            column.Children.Add(button);
        }

        var row = new Grid { ColumnSpacing = 7 };
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        row.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        row.Children.Add(glyph);
        Grid.SetColumn(column, 1);
        row.Children.Add(column);
        Content = row;
    }
}
