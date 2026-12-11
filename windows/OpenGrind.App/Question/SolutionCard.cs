using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace OpenGrind.App;

/// A question's Solutions tab: one card that says what the solution holds, step by step, and opens it. Opening reads it across the whole
/// window, at the place the page kept; where that is past the first step, the card offers to continue from there.
public sealed partial class SolutionCard : UserControl
{
    private readonly List<ChapterStep> steps;
    private readonly SolutionPlace place;

    /// `category`: what it is the solution of ("DSA", "SQL", "System design", "Build", "Codebase"). `steps` is empty where the solution is
    /// loaded only once it is opened (Codebase). `hintsStep` is the hints' step, for Just the hints. `fine` is the small print at the right
    /// of the buttons. `isOpening`: Read was pressed and the solution is still loading. `open` opens the reader at the place, set first.
    public SolutionCard(string category, List<ChapterStep> steps, SolutionPlace place, Action open, int? hintsStep = null, string? fine = null,
        bool isOpening = false)
    {
        this.steps = steps;
        this.place = place;
        var request = QuestionTabRequest.Shared;
        // The tour picks a step and opens the reader from here.
        if (request.SolutionStep is { } step)
        {
            place.Step = step;
            place.ShowsAll = false;
        }
        if (request.ScrollsAllTo is not null) place.ShowsAll = true;

        var column = new StackPanel();
        var book = Ui.Image("book", 10.5, Palette.AccentText);
        book.FontWeight = FontWeights.SemiBold;
        var eyebrow = Ui.Text($"The solution · {category}".ToUpperInvariant(), 10.5, Palette.AccentText, FontWeights.SemiBold);
        eyebrow.CharacterSpacing = Font.Tracking(0.8, 10.5);
        book.VerticalAlignment = VerticalAlignment.Center;
        eyebrow.VerticalAlignment = VerticalAlignment.Center;
        column.Children.Add(Ui.Row(6, book, eyebrow));
        var title = Ui.Text("Read it a step at a time", 19, Palette.Label, FontWeights.SemiBold);
        title.Margin = new Thickness(0, 10, 0, 0);
        column.Children.Add(title);
        var line = Ui.Text("The question first, then the steps in order.", 13, Palette.Label2);
        line.TextWrapping = TextWrapping.Wrap;
        line.Margin = new Thickness(0, 4, 0, 0);
        column.Children.Add(line);

        var stopped = Stopped();
        if (stopped is not null)
        {
            var words = Ui.Text($"You stopped at step {stopped.Number}, {stopped.Title}", 13, Palette.AccentText, FontWeights.Medium);
            words.MaxLines = 1;
            words.TextTrimming = TextTrimming.CharacterEllipsis;
            words.VerticalAlignment = VerticalAlignment.Center;
            var resume = new OpenGrindButton(OpenGrindButton.Words("Continue", OpenGrindButton.Kind.Primary, OpenGrindButton.Size.Small),
                OpenGrindButton.Kind.Primary, OpenGrindButton.Size.Small) { VerticalAlignment = VerticalAlignment.Center };
            resume.Click += (_, _) => open();
            var row = new Grid { ColumnSpacing = 12 };
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            row.Children.Add(words);
            Grid.SetColumn(resume, 1);
            row.Children.Add(resume);
            column.Children.Add(new Border
            {
                Height = 42, Padding = new Thickness(14, 0, 8, 0), Margin = new Thickness(0, 16, 0, 0), CornerRadius = new CornerRadius(9),
                Background = Palette.AccentTint, Child = row,
            });
        }

        if (steps.Count > 0)
        {
            var list = new StackPanel { Margin = new Thickness(0, 18, 0, 0) };
            foreach (var item in steps)
            {
                list.Children.Add(Hairline.Make());
                // A row opens the reader at its step.
                var at = item.Number;
                list.Children.Add(new SolutionCardRow(item, () =>
                {
                    place.Step = at;
                    place.ShowsAll = false;
                    open();
                }) { IsEnabled = !isOpening });
            }
            list.Children.Add(Hairline.Make());
            column.Children.Add(list);
        }

        var buttons = Ui.Row(10);
        var readKind = stopped is null ? OpenGrindButton.Kind.Primary : OpenGrindButton.Kind.Secondary;
        var readWords = OpenGrindButton.Words("Read the solution", readKind, OpenGrindButton.Size.Medium);
        UIElement readLabel = isOpening ? Ui.Row(6, Ui.Spinner(14), readWords) : readWords;
        var read = new OpenGrindButton(readLabel, readKind, OpenGrindButton.Size.Medium) { IsEnabled = !isOpening };
        read.Click += (_, _) =>
        {
            // With a place to continue from, Read starts again from the top.
            if (stopped is not null) place.Step = null;
            open();
        };
        buttons.Children.Add(read);
        if (hintsStep is { } hints)
        {
            var just = new OpenGrindButton(OpenGrindButton.Words("Just the hints", OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Medium),
                OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Medium);
            just.Click += (_, _) =>
            {
                place.Step = hints;
                place.ShowsAll = false;
                open();
            };
            buttons.Children.Add(just);
        }
        var foot = new Grid { ColumnSpacing = 12, Margin = new Thickness(0, 20, 0, 0) };
        foot.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        foot.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        buttons.VerticalAlignment = VerticalAlignment.Center;
        foot.Children.Add(buttons);
        if (fine is not null)
        {
            var small = Ui.Text(fine, 12, Palette.Label3);
            small.TextWrapping = TextWrapping.Wrap;
            small.TextAlignment = TextAlignment.Right;
            small.HorizontalAlignment = HorizontalAlignment.Right;
            small.VerticalAlignment = VerticalAlignment.Center;
            Grid.SetColumn(small, 1);
            foot.Children.Add(small);
        }
        column.Children.Add(foot);

        var card = new Border
        {
            Padding = new Thickness(26, 24, 26, 24), CornerRadius = new CornerRadius(14), Background = Palette.Panel, BorderBrush = Palette.Line2,
            BorderThickness = new Thickness(1), MaxWidth = 640, Margin = new Thickness(26, 28, 26, 32), HorizontalAlignment = HorizontalAlignment.Stretch,
            VerticalAlignment = VerticalAlignment.Top,
            Child = column,
        };
        var holder = new Grid { HorizontalAlignment = HorizontalAlignment.Stretch };
        holder.Children.Add(card);
        Content = new ScrollViewer
        {
            Content = holder, HorizontalScrollMode = ScrollMode.Disabled, HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
        };
        HorizontalContentAlignment = HorizontalAlignment.Stretch;
        VerticalContentAlignment = VerticalAlignment.Stretch;
        IsTabStop = false;

        // A tour opens the reader as the card first shows, and only once: the page draws its tab again as the reader opens, and a card drawn
        // again mustn't open it again. A card still on screen from the stop before isn't asked: it would open the reader and be left.
        Loaded += (_, _) =>
        {
            if (!request.OpensFullWindow) return;
            request.OpensFullWindow = false;
            open();
        };
    }

    /// The kept place, where it is past the first step.
    private ChapterStep? Stopped()
    {
        if (place.ShowsAll || place.Step is not { } kept || steps.Count == 0 || kept == steps[0].Number) return null;
        return steps.FirstOrDefault(s => s.Number == kept);
    }
}

/// One step on the Solutions card: its number, name and detail. Pressed, it opens the reader there.
public sealed partial class SolutionCardRow : UserControl
{
    public SolutionCardRow(ChapterStep step, Action action)
    {
        var number = Ui.Text(step.Number == 0 ? "Q" : step.Number.ToString(System.Globalization.CultureInfo.InvariantCulture), 12, Palette.AccentText,
            FontWeights.SemiBold, mono: true);
        var name = Ui.Text(step.Title, 13.5, Palette.Label);
        name.MaxLines = 1;
        name.TextTrimming = TextTrimming.CharacterEllipsis;
        var row = new Grid { Height = 38, ColumnSpacing = 12 };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(18) });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        number.VerticalAlignment = VerticalAlignment.Center;
        name.VerticalAlignment = VerticalAlignment.Center;
        row.Children.Add(number);
        Grid.SetColumn(name, 1);
        row.Children.Add(name);
        if (step.Detail is { } detail)
        {
            var small = Ui.Text(detail, 11.5, Palette.Label3, mono: true);
            small.MaxLines = 1;
            small.VerticalAlignment = VerticalAlignment.Center;
            Grid.SetColumn(small, 2);
            row.Children.Add(small);
        }
        var back = new Border { Padding = new Thickness(8, 0, 8, 0), CornerRadius = new CornerRadius(7), Child = row };
        var button = new PlainButton
        {
            Content = back, HorizontalAlignment = HorizontalAlignment.Stretch, HorizontalContentAlignment = HorizontalAlignment.Stretch,
            Margin = new Thickness(-8, 0, -8, 0),
        };
        Hover.Track(button, (hovering, _) => back.Background = hovering ? Palette.Fill : null);
        button.Click += (_, _) => action();
        Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(button, step.Detail is { } d ? $"{step.Title}, {d}" : step.Title);
        Content = button;
        HorizontalContentAlignment = HorizontalAlignment.Stretch;
        IsTabStop = false;
    }
}
