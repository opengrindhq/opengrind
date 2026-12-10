using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Layout;
using Avalonia.Media;
using OpenGrind.Session;

namespace OpenGrind.App;

/// A post in the feed or on a company's Posts tab.
public sealed class FeedRow : UserControl
{
    public const double Inset = 12;

    public FeedRow(AppModel app, Experience experience, bool selected = false, string? time = null, bool showsCompany = true, Action? action = null)
    {
        var face = new Border
        {
            Padding = new Thickness(Inset, 11, Inset, 11),
            CornerRadius = new CornerRadius(10),
            Child = new FeedRowContent(app, experience, time, showsCompany),
        };
        var ring = new Border
        {
            CornerRadius = new CornerRadius(10),
            BorderBrush = Palette.AccentRing,
            BorderThickness = new Thickness(1),
            IsHitTestVisible = false,
            IsVisible = selected,
        };
        var layers = new Grid();
        layers.Children.Add(face);
        layers.Children.Add(ring);
        var button = new PlainButton { Content = layers };
        var hovering = false;
        Hover.Track(button, (h, _) => { hovering = h; RowBackground.Paint(face, selected, hovering); face.BorderBrush = null; face.BorderThickness = new Thickness(0); });
        button.Click += (_, _) => action?.Invoke();
        RowBackground.Paint(face, selected, false);
        face.BorderBrush = null;
        face.BorderThickness = new Thickness(0);
        Content = button;
        Focusable = false;
        if (selected) AutomationProperties.SetName(button, $"{app.CompanyName(experience.Company)}, selected");
    }
}

/// The two lines of a feed row, without the row's button and background.
public sealed class FeedRowContent : UserControl
{
    private readonly AppModel app;
    private readonly Experience experience;
    private readonly bool wraps;
    private readonly ContentControl summaryHost = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch };
    private List<Control> fits = [];

    public FeedRowContent(AppModel app, Experience experience, string? time = null, bool showsCompany = true, bool wraps = false)
    {
        this.app = app;
        this.experience = experience;
        this.wraps = wraps;
        var first = new Grid { ColumnSpacing = 10 };
        var left = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 10 };
        if (showsCompany)
        {
            var name = app.CompanyName(experience.Company);
            left.Children.Add(new CompanyTile(name, 26));
            var company = Ui.Text(name, 13, Palette.Label, FontWeight.SemiBold);
            company.MaxLines = 1;
            company.TextTrimming = TextTrimming.CharacterEllipsis;
            company.VerticalAlignment = VerticalAlignment.Center;
            company.Help(name);
            left.Children.Add(company);
            if (experience.Rank() is { } rank)
            {
                var words = Ui.Text(rank, 12, Palette.Label3);
                words.MaxLines = 1;
                words.TextTrimming = TextTrimming.CharacterEllipsis;
                words.VerticalAlignment = VerticalAlignment.Center;
                words.Help(rank);
                left.Children.Add(words);
            }
        }
        else
        {
            var rank = experience.Rank() ?? "Interview";
            var words = Ui.Text(rank, 13, Palette.Label, FontWeight.SemiBold);
            words.MaxLines = 1;
            words.VerticalAlignment = VerticalAlignment.Center;
            words.Help(rank);
            left.Children.Add(words);
        }
        first.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        first.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        left.VerticalAlignment = VerticalAlignment.Center;
        first.Children.Add(left);
        var right = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 10, VerticalAlignment = VerticalAlignment.Center };
        if (app.IsMine(experience.Id)) right.Children.Add(new Tag("Yours"));
        var ago = Ui.Text(time ?? Ago.Day(experience.PostedAt), 11.5, Palette.Label3);
        ago.Help(Format.DateTime(experience.PostedAt));
        right.Children.Add(ago);
        Grid.SetColumn(right, 1);
        first.Children.Add(right);

        summaryHost.Margin = new Thickness(showsCompany ? 36 : 0, 0, 0, 0);
        var column = new StackPanel { Spacing = 5 };
        column.Children.Add(first);
        column.Children.Add(summaryHost);
        Content = column;
        Focusable = false;
        Summary();
        if (!wraps) summaryHost.SizeChanged += (_, e) => Fit(e.NewSize.Width);
    }

    private static Run Dot() => new("  ·  ") { Foreground = Palette.Glyph3 };
    private static Run Part(string text, IBrush color) => new(text) { Foreground = color };

    private void Summary()
    {
        var titles = QuestionTitles();
        var added = experience.NewQuestionCount();
        if (wraps)
        {
            var stack = new StackPanel { Spacing = 1 };
            var shown = titles.Take(3).ToList();
            foreach (var title in shown) stack.Children.Add(Line(title, Palette.Label2, title));
            if (titles.Count > shown.Count) stack.Children.Add(Line($"and {titles.Count - shown.Count} more", Palette.Label3, null));
            var tail = new TextBlock { MaxLines = 1 };
            Font.Ui(tail, 12);
            if (added > 0) { tail.Inlines?.Add(Part($"{added} new", Palette.AccentText)); tail.Inlines?.Add(Dot()); }
            tail.Inlines?.Add(Part(experience.RoundCountText(), Palette.Label3));
            if (added > 0) tail.Help(NewHelp(added));
            stack.Children.Add(tail);
            summaryHost.Content = stack;
            return;
        }
        fits = [];
        foreach (var shown in NamesShown(titles.Count))
        {
            var block = new TextBlock { MaxLines = 1 };
            Font.Ui(block, 12);
            if (titles.Count > 0)
            {
                for (var i = 0; i < shown; i++)
                {
                    if (i > 0) block.Inlines?.Add(Dot());
                    block.Inlines?.Add(Part(titles[i], Palette.Label2));
                }
            }
            if (titles.Count > shown) { block.Inlines?.Add(Dot()); block.Inlines?.Add(Part($"and {titles.Count - shown} more", Palette.Label3)); }
            NewAndRounds(block, added, afterSomething: titles.Count > 0);
            if (shown == 1) block.TextTrimming = TextTrimming.CharacterEllipsis;
            block.Help(string.Join(", ", titles));
            fits.Add(block);
        }
        if (CountInsteadOfNames(titles, experience.QuestionIDs) is { } countWords)
        {
            var block = new TextBlock { MaxLines = 1 };
            Font.Ui(block, 12);
            block.Inlines?.Add(Part(countWords, Palette.Label2));
            NewAndRounds(block, added, afterSomething: true);
            block.Help(string.Join(", ", titles));
            fits.Add(block);
        }
        summaryHost.Content = fits[0];
    }

    private static TextBlock Line(string text, IBrush color, string? help)
    {
        var block = Ui.Text(text, 12, color);
        block.MaxLines = 1;
        block.TextTrimming = TextTrimming.CharacterEllipsis;
        if (help is not null) block.Help(help);
        return block;
    }

    private void NewAndRounds(TextBlock block, int added, bool afterSomething)
    {
        if (added > 0)
        {
            if (afterSomething) block.Inlines?.Add(Dot());
            block.Inlines?.Add(Part($"{added} new", Palette.AccentText));
        }
        block.Inlines?.Add(Dot());
        block.Inlines?.Add(Part(experience.RoundCountText(), Palette.Label3));
    }

    private void Fit(double width)
    {
        if (fits.Count == 0 || width <= 0) return;
        foreach (var candidate in fits)
        {
            candidate.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
            if (candidate.DesiredSize.Width <= width) { if (!ReferenceEquals(summaryHost.Content, candidate)) summaryHost.Content = candidate; return; }
        }
        summaryHost.Content = fits[^1];
    }

    public static string? CountInsteadOfNames(List<string> titles, List<string> questionIDs) =>
        titles.Count == 0 || questionIDs.Count == 0 ? null : Format.Count(titles.Count, "question");

    public static string NewHelp(int count) => count == 1 ? "1 question here isn't in Explore yet" : $"{count} questions here aren't in Explore yet";

    public static List<int> NamesShown(int count) => [.. Enumerable.Range(0, Math.Max(count, 1)).Select(i => Math.Max(count, 1) - i)];

    private List<string> QuestionTitles()
    {
        var titles = new List<string>();
        foreach (var id in experience.QuestionIDs)
        {
            var title = app.Entry(id)?.Title ?? app.CompanyName(id);
            if (!titles.Contains(title)) titles.Add(title);
        }
        if (titles.Count == 0 && experience.NewQuestionCount() == 0) titles.Add(experience.Rounds.Count > 0 ? RoundWords.Title(experience.Rounds[0]) : "Interview");
        return titles;
    }
}

public static class ExperienceWords
{
    public static string? OutcomeTitle(string? raw) => raw switch { "offer" => "Offer", "rejected" => "Rejected", "waiting" => "Waiting", _ => null };

    public static string? Rank(this Experience post) =>
        new[] { post.Level, post.Role }.Select(t => t?.Trim(' ', '\t')).FirstOrDefault(t => !string.IsNullOrEmpty(t));

    public static string Headline(this Experience post, string companyName) => post.Rank() is { } rank ? $"{companyName} · {rank}" : companyName;

    public static string RoundCountText(this Experience post) => post.Rounds.Count == 1 ? "1 round" : $"{post.Rounds.Count} rounds";

    public static List<string> MetaParts(this Experience post)
    {
        var parts = new List<string>();
        if (!string.IsNullOrEmpty(post.Role) && !string.IsNullOrEmpty(post.Level)) parts.Add(post.Role);
        parts.Add(post.Shape is { } shape ? $"{shape}, {post.RoundCountText()}" : post.RoundCountText());
        if (!string.IsNullOrEmpty(post.Location)) parts.Add(post.Location);
        parts.Add($"Interviewed {Ago.At(post.Date, post.Precision).ToLowerInvariant()}");
        if (OutcomeTitle(post.Outcome) is { } outcome) parts.Add(outcome);
        return parts;
    }

    public static int NewQuestionCount(this Experience post) => post.Rounds.SelectMany(r => r.Questions).Count(q => q.Id is null);
}
