using OpenGrind.Session;
#if !OG_PURE
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
#endif

namespace OpenGrind.App;

/// A post in the feed, always the same shape: the company and level, the month, rounds and who; how it went; up to three of the questions and how
/// many more; the tip's first line; how many found it helpful, and "Practise these". A question's chip opens it, a new question's chip is plain.
/// Round notes stay on the post's own page. Share's review shows the same card.
public sealed partial class FeedCard
{
    public const int ChipsShown = 3;

    /// A question as its chip shows it: a catalog one by id, a new one by its words.
    public sealed record ChipItem(string? Id, string Title);

    /// Every question once, in round order.
    public static List<ChipItem> ChipItems(Experience experience, Func<string, string> title)
    {
        var items = new List<ChipItem>();
        foreach (var reference in experience.Rounds.OrderBy(r => r.Position).SelectMany(r => r.Questions))
        {
            ChipItem item;
            if (reference.Id is { } id) item = new ChipItem(id, title(id));
            else if ((reference.Title ?? reference.Description) is { Length: > 0 } words) item = new ChipItem(null, words);
            else continue;
            if (!items.Contains(item)) items.Add(item);
        }
        return items;
    }

    /// "Acme · Software engineer L4": the role and the level, either alone, or the company only.
    public static string Headline(Experience experience, string company)
    {
        var role = experience.Role?.Trim(' ', '\t') ?? "";
        var level = experience.Level?.Trim(' ', '\t') ?? "";
        // A ladder's level often names the role already ("Software Engineer III"): then it's said once.
        var saysRole = role.Length > 0 && level.Contains(role, StringComparison.CurrentCultureIgnoreCase);
        var rank = string.Join(" ", (saysRole ? new[] { level } : [role, level]).Where(t => t.Length > 0));
        return rank.Length == 0 ? company : $"{company} · {rank}";
    }

    /// The tip's first line.
    public static string? Tip(string? notes) =>
        notes?.Split('\n', '\r').Select(l => l.Trim(' ', '\t')).FirstOrDefault(l => l.Length > 0);

    /// How it went, as its tag says it.
    public static (string Title, string Tone)? OutcomeOf(string? raw) => raw switch
    {
        "offer" => ("Offer", "positive"),
        "rejected" => ("No offer", "neutral"),
        "waiting" => ("Waiting", "warning"),
        "withdrew" => ("Withdrew", "neutral"),
        _ => null,
    };
}

#if !OG_PURE
public sealed partial class FeedCard : UserControl
{
    private readonly AppModel app;
    private readonly Experience experience;
    private readonly bool preview;

    /// `preview` is Share's: the card as it will look, with nothing to click.
    public FeedCard(AppModel app, Experience experience, bool preview = false, Action? open = null)
    {
        this.app = app;
        this.experience = experience;
        this.preview = preview;
        var company = app.CompanyName(experience.Company);

        var head = new Grid { ColumnSpacing = 11 };
        head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        head.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        head.Children.Add(new CompanyTile(company, 30) { VerticalAlignment = VerticalAlignment.Center });
        var headline = Ui.Text(Headline(experience, company), 13.5, Palette.Label, FontWeights.SemiBold);
        headline.MaxLines = 1;
        headline.TextTrimming = TextTrimming.CharacterEllipsis;
        var meta = Ui.Text(Meta(experience), 12, Palette.Label3);
        meta.MaxLines = 1;
        meta.TextTrimming = TextTrimming.CharacterEllipsis;
        var words = new StackPanel { Spacing = 2, VerticalAlignment = VerticalAlignment.Center };
        words.Children.Add(headline);
        words.Children.Add(meta);
        Grid.SetColumn(words, 1);
        head.Children.Add(words);
        var tags = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6, VerticalAlignment = VerticalAlignment.Center };
        if (!preview && app.IsMine(experience.Id)) tags.Children.Add(new Tag("Yours"));
        if (OutcomeOf(experience.Outcome) is { } outcome)
        {
            var tone = outcome.Tone switch { "positive" => OpenGrind.App.Tag.ToneKind.Positive, "warning" => OpenGrind.App.Tag.ToneKind.Warning, _ => OpenGrind.App.Tag.ToneKind.Neutral };
            tags.Children.Add(new Tag(outcome.Title, tone));
        }
        Grid.SetColumn(tags, 2);
        head.Children.Add(tags);

        var body = new StackPanel { Spacing = 8, Margin = new Thickness(41, 0, 0, 0) };
        if (Chips() is { } chips) body.Children.Add(chips);
        if (Tip(experience.Notes) is { } tip)
        {
            var quote = Ui.Text($"“{tip}”", 12.5, Palette.Label2);
            quote.FontStyle = Windows.UI.Text.FontStyle.Italic;
            quote.MaxLines = 2;
            quote.TextWrapping = TextWrapping.Wrap;
            quote.TextTrimming = TextTrimming.CharacterEllipsis;
            body.Children.Add(quote);
        }
        if (Footer() is { } footer) body.Children.Add(footer);

        var column = new StackPanel { Spacing = 9 };
        column.Children.Add(head);
        if (body.Children.Count > 0) column.Children.Add(body);
        var face = new Border
        {
            Padding = new Thickness(14, 12, 14, 12), CornerRadius = new CornerRadius(11), Background = Palette.Raised, BorderBrush = Palette.Line,
            BorderThickness = new Thickness(1), Child = column,
        };
        if (preview)
        {
            Content = face;
        }
        else
        {
            // The whole card opens the post; its chips and Practise are their own buttons on top.
            face.PointerEntered += (_, _) => { face.Background = Palette.Raised2; face.BorderBrush = Palette.Line2; };
            face.PointerExited += (_, _) => { face.Background = Palette.Raised; face.BorderBrush = Palette.Line; };
            face.Tapped += (_, e) => { if (!e.Handled) open?.Invoke(); };
            AutomationProperties.SetName(face, Headline(experience, company));
            Content = face;
        }
        IsTabStop = false;
    }

    /// "Dec 2026 · 3 rounds · Anonymous".
    public static string Meta(Experience experience) =>
        string.Join(" · ", Ago.Dated(experience.Date, "month"), experience.RoundCountText(), experience.Name ?? "Anonymous");

    // The questions

    private FrameworkElement? Chips()
    {
        var all = ChipItems(experience, id => app.Entry(id)?.Title ?? id);
        if (all.Count == 0) return null;
        var row = new WrappingRow(6);
        foreach (var item in all.Take(ChipsShown)) row.Children.Add(new QuestionChip(item, preview, () => { if (item.Id is { } id) app.OpenQuestion(id); }));
        if (all.Count > ChipsShown)
        {
            var more = Ui.Text($"+{all.Count - ChipsShown}", 12, Palette.Label3, FontWeights.Medium);
            more.VerticalAlignment = VerticalAlignment.Center;
            var pill = new Border
            {
                Height = 24, Padding = new Thickness(9, 0, 9, 0), CornerRadius = new CornerRadius(12), BorderBrush = Palette.Line2, BorderThickness = new Thickness(1), Child = more,
            };
            pill.Help(string.Join(", ", all.Skip(ChipsShown).Select(i => i.Title)));
            row.Children.Add(pill);
        }
        return row;
    }

    // The foot

    private int PractiseCount => experience.QuestionIDs.Where(id => app.Entry(id) is not null).Distinct().Count();

    private FrameworkElement? Footer()
    {
        var helpful = experience.Helpful;
        var practise = PractiseCount;
        if (helpful == 0 && practise == 0) return null;
        var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6 };
        if (helpful > 0)
        {
            var thumb = Ui.Image("hand.thumbsup", 10.5, Palette.Label3);
            var count = Ui.Text($"{helpful} helpful", 12, Palette.Label3);
            count.VerticalAlignment = VerticalAlignment.Center;
            row.Children.Add(Ui.Row(4, thumb, count));
        }
        if (helpful > 0 && practise > 0)
        {
            var dot = Ui.Text("·", 12, Palette.Glyph3);
            dot.VerticalAlignment = VerticalAlignment.Center;
            row.Children.Add(dot);
        }
        if (practise > 0)
        {
            var words = Ui.Text($"Practise {(practise == 1 ? "this one" : $"these {practise}")}", 12, Palette.AccentText);
            words.VerticalAlignment = VerticalAlignment.Center;
            // Nothing to press in the preview, but drawn as it will look.
            if (preview) { row.Children.Add(words); return row; }
            var button = new PlainButton { Content = words, HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Center };
            button.Click += (_, _) => app.Practise(experience);
            button.Tapped += (_, e) => e.Handled = true;
            row.Children.Add(button);
        }
        return row;
    }
}

/// A question on a card: a catalog one opens its page; a new one is plain.
internal sealed partial class QuestionChip : UserControl
{
    public QuestionChip(FeedCard.ChipItem item, bool preview, Action action)
    {
        var isNew = item.Id is null;
        var words = Ui.Text(item.Title, 12, isNew ? Palette.Label2 : Palette.Label, FontWeights.Medium);
        words.MaxLines = 1;
        words.TextTrimming = TextTrimming.CharacterEllipsis;
        words.MaxWidth = 200;
        words.VerticalAlignment = VerticalAlignment.Center;
        var face = new Border
        {
            Height = 24, Padding = new Thickness(10, 0, 10, 0), CornerRadius = new CornerRadius(12), Background = Palette.Panel, Child = words,
            BorderBrush = isNew ? null : Palette.Line2, BorderThickness = new Thickness(isNew ? 0 : 1),
        };
        var layers = new Grid();
        layers.Children.Add(face);
        if (isNew) layers.Children.Add(ShareUi.Dashed(12, Palette.Line2, 3, 2.5));
        if (isNew || preview)
        {
            Content = layers;
        }
        else
        {
            var button = new PlainButton { Content = layers, HorizontalAlignment = HorizontalAlignment.Left };
            button.Click += (_, _) => action();
            button.Tapped += (_, e) => e.Handled = true;
            Hover.Track(button, (hovering, _) =>
            {
                words.Foreground = hovering ? Palette.AccentText : Palette.Label;
                face.Background = hovering ? Palette.AccentTint : Palette.Panel;
                face.BorderBrush = hovering ? Palette.AccentRing : Palette.Line2;
            });
            button.Help($"Open {item.Title}");
            AutomationProperties.SetName(button, item.Title);
            Content = button;
        }
        IsTabStop = false;
    }
}
#endif
