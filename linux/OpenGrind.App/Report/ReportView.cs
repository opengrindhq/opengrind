using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using OpenGrind.Core;

namespace OpenGrind.App;

/// The text every part of the report and failure cards sets: wrapped, at Signal's line spacing.
internal static class ReportText
{
    public static TextBlock Wrapped(string text, double size, IBrush color, FontWeight? weight = null, double lineSpacing = 0, bool selectable = false, bool mono = false)
    {
        TextBlock block = selectable
            ? new SelectableTextBlock { Text = text, Foreground = color }
            : new TextBlock { Text = text, Foreground = color };
        if (mono) Font.Mono(block, size, weight ?? FontWeight.Normal);
        else Font.Ui(block, size, weight ?? FontWeight.Normal);
        block.TextWrapping = TextWrapping.Wrap;
        if (lineSpacing > 0) block.LineHeight = Math.Round(size * 1.19) + lineSpacing;
        block.HorizontalAlignment = HorizontalAlignment.Left;
        return block;
    }

    /// A display heading: bold, tracked in by 3.5% of its size.
    public static TextBlock Display(string text, double size, IBrush color, bool selectable = false)
    {
        TextBlock block = selectable
            ? new SelectableTextBlock { Text = text, Foreground = color }
            : new TextBlock { Text = text, Foreground = color };
        Font.Display(block, size, FontWeight.Bold);
        return block;
    }

    /// A chevron that turns a quarter when its section is open.
    public static (TextBlock Glyph, RotateTransform Turn) Chevron(double size, IBrush color, FontWeight? weight = null)
    {
        var glyph = Ui.Image("chevron.right", size, color);
        glyph.FontWeight = weight ?? FontWeight.Bold;
        glyph.RenderTransformOrigin = RelativePoint.Center;
        var turn = new RotateTransform();
        glyph.RenderTransform = turn;
        return (glyph, turn);
    }
}

/// The skill picked out on the radar and its row, by hovering either (the Mac's `@Binding var focused`).
internal sealed class SkillFocus
{
    public string? Value { get; private set; }
    public event Action? Changed;

    public void Set(string? value)
    {
        if (Value == value) return;
        Value = value;
        Changed?.Invoke();
    }
}

/// The face of the Export button: a secondary button's, since the list it opens is its own control.
internal sealed class ExportFace : UserControl
{
    public ExportFace()
    {
        var label = OpenGrindButton.Label("square.and.arrow.up", "Export");
        foreach (var child in label.Children.OfType<TextBlock>()) child.Foreground = Palette.Label;
        label.VerticalAlignment = VerticalAlignment.Center;
        var face = new Border
        {
            Height = 30,
            Padding = new Thickness(OpenGrindButton.Inset(OpenGrindButton.Size.Regular), 0, OpenGrindButton.Inset(OpenGrindButton.Size.Regular), 0),
            CornerRadius = new CornerRadius(8),
            Background = Palette.Raised,
            BorderBrush = Palette.Line2,
            BorderThickness = new Thickness(1),
            Child = label,
        };
        Content = face;
        Focusable = false;
        Hover.Track(this, (hovering, _) => face.Background = hovering ? Palette.Raised2 : Palette.Raised);
    }
}

/// A quote, its time (which opens the transcript there) and why it matters.
internal sealed class QuoteLine : UserControl
{
    public QuoteLine(Report.EvidenceQuote quote, Action<double> jump)
    {
        Focusable = false;
        var words = ReportText.Wrapped(quote.IsCode ? quote.Quote : $"“{quote.Quote}”", quote.IsCode ? 12 : 13, Palette.Label, selectable: true, mono: quote.IsCode);
        if (!quote.IsCode) words.FontStyle = FontStyle.Italic;
        var column = Ui.Column(3, words);
        if (quote.Comment.Length > 0) column.Children.Add(ReportText.Wrapped(quote.Comment, 12, Palette.Label3));
        column.MaxWidth = Metrics.ReadingWidth;
        var row = new Grid { ColumnSpacing = 8 };
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        row.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        if (quote.Minute is { } minute)
        {
            var chip = new TimeChip(minute, jump) { VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(0, 1, 0, 0) };
            row.Children.Add(chip);
        }
        Grid.SetColumn(column, 1);
        row.Children.Add(column);
        Content = row;
    }
}

/// A moment in the session; pressing it opens the transcript there.
internal sealed class TimeChip : PlainButton
{
    public TimeChip(double minute, Action<double> jump)
    {
        var play = Ui.Image("play.fill", 7, Palette.AccentText);
        var time = Ui.Text(Format.Clock(minute * 60), 11, Palette.AccentText, FontWeight.SemiBold, mono: true);
        time.VerticalAlignment = VerticalAlignment.Center;
        var face = new Border
        {
            Height = 18,
            Padding = new Thickness(5, 0, 5, 0),
            CornerRadius = new CornerRadius(5),
            Background = Palette.AccentTint,
            Child = Ui.Row(4, play, time),
        };
        Content = face;
        HorizontalAlignment = HorizontalAlignment.Left;
        VerticalAlignment = VerticalAlignment.Center;
        HorizontalContentAlignment = HorizontalAlignment.Left;
        Click += (_, _) => jump(minute);
        AutomationProperties.SetName(this, $"Show {Format.Clock(minute * 60)} in the transcript");
        this.Help("Show this moment in the transcript");
    }
}

/// The whiteboard's last picture, as the models saw it: dark strokes on white in either appearance, on a card with the panel's rim.
public sealed class BoardPicture : UserControl
{
    private Bitmap? decoded;
    private readonly Image image;

    public BoardPicture(byte[] png, string label = "The whiteboard at the end", double maxHeight = 484, bool fills = false)
    {
        Focusable = false;
        HorizontalAlignment = fills ? HorizontalAlignment.Stretch : HorizontalAlignment.Left;
        image = new Image
        {
            Stretch = Stretch.Uniform,
            HorizontalAlignment = fills ? HorizontalAlignment.Center : HorizontalAlignment.Left,
            MaxHeight = Math.Max(1, maxHeight - 24),
        };
        AutomationProperties.SetName(image, label);
        var card = new Border
        {
            Padding = new Thickness(12),
            CornerRadius = new CornerRadius(10),
            Background = Brushes.White,
            BorderBrush = Palette.Line2,
            BorderThickness = new Thickness(1),
            Child = image,
            HorizontalAlignment = fills ? HorizontalAlignment.Stretch : HorizontalAlignment.Left,
        };
        Content = card;

        void Load()
        {
            if (decoded is not null) return;
            try
            {
                using var stream = new MemoryStream(png, writable: false);
                decoded = new Bitmap(stream);
                image.MaxWidth = Math.Min(decoded.PixelSize.Width / 2.0, 820);
                image.Source = decoded;
            }
            catch (Exception error)
            {
                Log.Error($"A board picture couldn't be shown: {error.Message}");
            }
        }
        Load();
        AttachedToVisualTree += (_, _) => Load();
        DetachedFromVisualTree += (_, _) =>
        {
            image.Source = null;
            decoded?.Dispose();
            decoded = null;
        };
    }
}

/// Code on a quiet block, monospaced and selectable, in the editor's colours when its language is known.
public sealed class CodeBlock : UserControl
{
    public CodeBlock(string code, string language = "")
    {
        Focusable = false;
        HorizontalContentAlignment = HorizontalAlignment.Stretch;
        var text = new SelectableTextBlock { Foreground = Palette.Label, TextWrapping = TextWrapping.Wrap, Inlines = new InlineCollection() };
        Font.Mono(text, 13);
        text.LineHeight = Math.Round(13 * 1.19) + 5;
        foreach (var piece in CodeColours.Attributed(Trim(code), language))
        {
            var run = new Run(piece.Text);
            if (CodeTokenBrushes.Of(piece.Kind) is { } brush) run.Foreground = brush;
            if (piece.Bold) run.FontWeight = FontWeight.SemiBold;
            text.Inlines.Add(run);
        }
        Content = new Border
        {
            Padding = new Thickness(18),
            CornerRadius = new CornerRadius(12),
            Background = Palette.Sunken,
            BorderBrush = Palette.Line,
            BorderThickness = new Thickness(1),
            Child = text,
        };
    }

    private static string Trim(string code) => code.Trim('\n', '\r', '\v', '\f', '\u0085', (char)0x2028, (char)0x2029);
}

/// Completed interview/lesson handoff shown once `InterviewModel.Result` is ready (replaced by full `ReportView` in Step 2).
public sealed class FinishedInterviewView : UserControl
{
    private readonly InterviewModel model;
    private readonly AppModel app;
    private readonly ContentControl body = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch, VerticalContentAlignment = VerticalAlignment.Stretch };

    public FinishedInterviewView(InterviewModel model, AppModel app)
    {
        this.model = model;
        this.app = app;
        Focusable = false;
        var title = Ui.Text(model.State.Problem.Title, 12.5, Palette.Label2, FontWeight.Medium);
        title.MaxLines = 1;
        title.TextTrimming = TextTrimming.CharacterEllipsis;
        title.VerticalAlignment = VerticalAlignment.Center;
        var mark = Ui.Row(8, new BrandMark(15) { VerticalAlignment = VerticalAlignment.Center }, title);
        mark.Height = Metrics.ToolbarHeight;
        mark.Margin = new Thickness(18, 0, 0, 0);
        mark.HorizontalAlignment = HorizontalAlignment.Left;
        mark.VerticalAlignment = VerticalAlignment.Top;
        mark.IsHitTestVisible = false;

        var panel = PanelLook.Panel(body);
        panel.Margin = new Thickness(Metrics.Gutter, Metrics.ToolbarHeight, Metrics.Gutter, Metrics.Gutter);
        var root = new Grid { Background = Palette.Base };
        root.Children.Add(panel);
        root.Children.Add(mark);
        Content = root;
        Render();
        AttachedToVisualTree += (_, _) =>
        {
            model.PropertyChanged -= Changed;
            model.PropertyChanged += Changed;
            Render();
        };
        DetachedFromVisualTree += (_, _) => model.PropertyChanged -= Changed;
    }

    private void Changed(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(InterviewModel.SavedDocument) or nameof(InterviewModel.IsRetryingReport)
            or nameof(InterviewModel.ReportLoadProblem) or nameof(InterviewModel.ReportRetryProblem) or nameof(InterviewModel.State))
            Render();
    }

    private void Render()
    {
        var column = new StackPanel { Spacing = 16, MaxWidth = Metrics.ReadingWidth, HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(32, 40, 32, 40) };
        if (model.SavedDocument is { } doc)
        {
            var headline = doc.Report?.Overall.ToString() ?? (model.IsLearn ? "Session summary" : "Session saved");
            column.Children.Add(ReportText.Display(headline, 28, Palette.Label, selectable: true));
            if (doc.Report?.Headline is { Length: > 0 } summary)
                column.Children.Add(ReportText.Wrapped(summary, 14, Palette.Label2, lineSpacing: 4, selectable: true));
            else if (model.ReportFailure is { } failure)
                column.Children.Add(new ModelFailureCard(failure, app.Settings, null, model.IsRetryingReport, () => _ = model.RetryReport(), null, model.ReportRetryProblem, app.Plan));
        }
        else if (model.ReportLoadProblem is { } problem)
        {
            column.Children.Add(ReportText.Display("Couldn't open report", 24, Palette.Label));
            column.Children.Add(ReportText.Wrapped(problem, 13.5, Palette.Label2, selectable: true));
        }
        else
        {
            column.Children.Add(ReportText.Display(model.IsLearn ? "Session complete" : "Interview complete", 26, Palette.Label));
        }
        var done = new OpenGrindButton(OpenGrindButton.Words("Done", OpenGrindButton.Kind.Primary, OpenGrindButton.Size.Medium), OpenGrindButton.Kind.Primary, OpenGrindButton.Size.Medium)
        {
            HorizontalAlignment = HorizontalAlignment.Left,
        };
        done.Click += (_, _) => app.BackFromRoom();
        column.Children.Add(done);
        body.Content = new ScrollViewer { Content = column };
    }
}
