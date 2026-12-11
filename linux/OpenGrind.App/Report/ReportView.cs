using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;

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

/// Completed interview/lesson handoff shown once `InterviewModel.Result` is ready (replaced by full `ReportView` in M5).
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
