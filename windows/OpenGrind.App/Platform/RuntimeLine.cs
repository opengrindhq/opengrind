using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Shapes;
using OpenGrind.Core;
using OpenGrind.Runner;

namespace OpenGrind.App;

/// Where a language's runtime stands, in one quiet line under the start sheet's language and in the room while a run waits for it:
/// nothing when it can run, its size when it would download on the first run, a bar while it downloads, and the reason when it couldn't.
/// The Mac never downloads a runtime, so this has no twin; it reads as the voice download's line does.
public sealed partial class RuntimeLine : UserControl
{
    private readonly AppModel app;
    private readonly CodeLanguage language;
    private readonly Microsoft.UI.Dispatching.DispatcherQueue? ui = Microsoft.UI.Dispatching.DispatcherQueue.GetForCurrentThread();
    private readonly Action<CodeLanguage, RuntimeState> heard;

    public RuntimeLine(AppModel app, CodeLanguage language)
    {
        this.app = app;
        this.language = language;
        heard = (changed, _) => { if (changed == language) ui?.TryEnqueue(Show); };
        Loaded += (_, _) => { RuntimeStore.Shared.Changed -= heard; RuntimeStore.Shared.Changed += heard; Show(); };
        Unloaded += (_, _) => RuntimeStore.Shared.Changed -= heard;
        IsTabStop = false;
        Show();
    }

    /// Whether there is anything to say about the language now.
    public static bool HasNews(AppModel app, CodeLanguage language) => Words(app, language, RuntimeStore.Shared.State(language)) is not null;

    /// The words for the state, or null when the language can run with nothing to wait for.
    public static (string Text, bool IsProblem, double? Fraction)? Words(AppModel app, CodeLanguage language, RuntimeState state)
    {
        if (language == CodeLanguage.Sql) return null;
        // Something installed on this PC runs it: no download at all.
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
            Visibility = Visibility.Collapsed;
            return;
        }
        Visibility = Visibility.Visible;
        var glyph = Ui.Image(words.IsProblem ? "exclamationmark.triangle.fill" : state is RuntimeState.Downloading ? "arrow.down.circle" : "info.circle", 12,
            words.IsProblem ? Palette.Warning : Palette.Label3);
        glyph.VerticalAlignment = VerticalAlignment.Top;
        glyph.Margin = new Thickness(0, 1, 0, 0);
        var text = Ui.Text(words.Text, 12, words.IsProblem ? Palette.Label : Palette.Label2);
        text.TextWrapping = TextWrapping.Wrap;
        var column = Ui.Column(6, text);
        if (words.Fraction is { } fraction)
        {
            var track = new Grid { Height = 4, MaxWidth = 280, HorizontalAlignment = HorizontalAlignment.Left, Width = 280 };
            track.Children.Add(new Rectangle { RadiusX = 2, RadiusY = 2, Fill = Palette.FillStrong });
            track.Children.Add(new Rectangle { RadiusX = 2, RadiusY = 2, Fill = Palette.AccentColor, HorizontalAlignment = HorizontalAlignment.Left, Width = 280 * fraction });
            column.Children.Add(track);
        }
        if (state is RuntimeState.Missing or RuntimeState.Failed)
        {
            var button = new OpenGrindButton(OpenGrindButton.Words(state is RuntimeState.Failed ? "Try again" : "Download now", OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small),
                OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small) { HorizontalAlignment = HorizontalAlignment.Left };
            button.Click += async (_, _) =>
            {
                await RuntimeStore.Shared.Provide(language);
                await app.DetectToolchains();
            };
            column.Children.Add(button);
        }
        var row = new Grid { ColumnSpacing = 7 };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        row.Children.Add(glyph);
        Grid.SetColumn(column, 1);
        row.Children.Add(column);
        Content = row;
    }
}
