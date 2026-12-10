using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Documents;
using Microsoft.UI.Xaml.Media;
using OpenGrind.Session;

namespace OpenGrind.App;

/// One interview experience as its own page (`Route.Experience`, opened from a question page, a company or the feed). The feed's right column
/// shows the same `ExperienceDetail`.
public sealed partial class ExperienceView : UserControl
{
    public ExperienceView(AppModel app, int id)
    {
        var column = new Grid();
        column.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        column.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        column.Children.Add(new PageHeader(app));
        if (app.ExperienceById(id) is { } experience)
        {
            var detail = new ExperienceDetail(app, experience) { Margin = new Thickness(Metrics.PageMargin, 14, Metrics.PageMargin, 40) };
            var scroller = new ScrollViewer { Content = detail, VerticalScrollBarVisibility = ScrollBarVisibility.Auto, HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled, HorizontalScrollMode = ScrollMode.Disabled };
            Grid.SetRow(scroller, 1);
            column.Children.Add(scroller);
        }
        else
        {
            var note = new EmptyNote("text.bubble", "This post isn't here", "It may have been removed, or the feed hasn't caught up with it yet.")
            {
                VerticalAlignment = VerticalAlignment.Center,
            };
            Grid.SetRow(note, 1);
            column.Children.Add(note);
        }
        Content = column;
        IsTabStop = false;
    }
}

/// The post: who, where and when, one card per round with its questions linked to the catalog, the notes, and Helpful, Save, Report (or Delete,
/// for your own).
public sealed partial class ExperienceDetail : UserControl
{
    private readonly AppModel app;
    private readonly Experience experience;
    /// Whether you had marked it helpful when it opened: the published count already holds that vote, so only a change made here moves the number.
    private readonly bool helpfulAtOpen;
    private readonly ContentPresenter actionsHost = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch };
    private readonly ContentPresenter noteHost = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch };
    private bool isSending;

    public static readonly string[] ReportReasons =
        ["Not a real interview", "Spam or advertising", "Names or details about a person", "Rude or abusive", "Something else"];

    private bool IsHelpful => app.Progress.HelpfulExperiences.Contains(experience.Id);
    private bool IsSaved => app.Progress.SavedExperiences.Contains(experience.Id);
    private bool IsReported => app.Progress.ReportedExperiences.Contains(experience.Id);
    private LocalProgress.MyPost? MyPost => app.Progress.MyPosts.FirstOrDefault(p => p.Experience.Id == experience.Id);

    public ExperienceDetail(AppModel app, Experience experience)
    {
        this.app = app;
        this.experience = experience;
        helpfulAtOpen = app.Progress.HelpfulExperiences.Contains(experience.Id);
        var column = new StackPanel { Spacing = 16 };
        column.Children.Add(Header());
        column.Children.Add(noteHost);
        ShowNote();
        var rounds = new PageMasonry(420, 10, 3, Metrics.ReadingWidth);
        foreach (var round in experience.Rounds) rounds.Children.Add(new RoundCard(app, round));
        column.Children.Add(rounds);
        if (experience.Notes?.Trim() is { Length: > 0 } notes)
        {
            var text = Ui.Text(notes, 13, Palette.Label);
            text.TextWrapping = TextWrapping.Wrap;
            text.IsTextSelectionEnabled = true;
            text.LineHeight = 17;
            var block = Ui.Column(8, new SectionLabel("For the next person"), text);
            block.MaxWidth = Metrics.ReadingWidth;
            block.HorizontalAlignment = HorizontalAlignment.Left;
            block.Margin = new Thickness(0, 4, 0, 0);
            column.Children.Add(block);
        }
        var rule = Hairline.Make();
        rule.Margin = new Thickness(0, 2, 0, 0);
        column.Children.Add(rule);
        column.Children.Add(actionsHost);
        ShowActions();
        Content = column;
        IsTabStop = false;
        void Changed(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(AppModel.Progress)) { ShowActions(); ShowNote(); }
            else if (e.PropertyName == nameof(AppModel.Account)) ShowNote();
        }
        app.PropertyChanged += Changed;
        Loaded += (_, _) => { app.PropertyChanged -= Changed; app.PropertyChanged += Changed; };
        Unloaded += (_, _) => app.PropertyChanged -= Changed;
    }

    /// Where your post stands, when it is yours and others can't see it.
    private void ShowNote()
    {
        FrameworkElement? note = null;
        if (MyPost is { } mine)
        {
            if (mine.Status == "held")
                note = Note("clock", Palette.Warning, Palette.WarningFill, "Being checked before it goes live. Only you can see it until then.");
            else if (mine.Status == "unsent") note = UnsentNote();
            else if (mine.Status == "hidden")
            {
                var edit = new OpenGrindButton(OpenGrindButton.Words("Edit and share again", size: OpenGrindButton.Size.Small), OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small);
                edit.Click += async (_, _) =>
                {
                    if (app.Progress.Draft?.IsEmpty == false && !await ConfirmReopen()) return;
                    app.ReopenAsDraft(experience);
                };
                note = Note("exclamationmark.circle", Palette.Negative, Palette.NegativeFill,
                    $"Not published. {mine.Reason ?? "It didn't pass the review."} Your other posts aren't affected.", edit);
            }
        }
        noteHost.Content = note;
        noteHost.Visibility = note is null ? Visibility.Collapsed : Visibility.Visible;
    }

    /// Editing a post that wasn't published would replace a draft already started, so that is asked first.
    private async Task<bool> ConfirmReopen()
    {
        if (XamlRoot is null) return false;
        var dialog = new ContentDialog
        {
            XamlRoot = XamlRoot, RequestedTheme = Palette.IsDark ? ElementTheme.Dark : ElementTheme.Light, Title = "Replace your draft?", Content = "You've started another post. Editing this one takes its place.",
            PrimaryButtonText = "Replace draft", CloseButtonText = "Keep draft", DefaultButton = ContentDialogButton.Close,
        };
        return await dialog.ShowAsync() == ContentDialogResult.Primary;
    }

    // Header

    private FrameworkElement Header()
    {
        var row = new Grid { ColumnSpacing = 14 };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        var tile = new CompanyTile(app.CompanyName(experience.Company), 40) { VerticalAlignment = VerticalAlignment.Top };
        var middle = new StackPanel { Spacing = 6 };
        middle.Children.Add(Headline());
        var meta = new MiddotFlow(experience.MetaParts());
        meta.Help(Ago.Dated(experience.Date, experience.Precision));
        middle.Children.Add(meta);
        Grid.SetColumn(middle, 1);
        var who = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6, HorizontalAlignment = HorizontalAlignment.Right };
        if (MyPost is not null) who.Children.Add(new Tag("Yours"));
        who.Children.Add(Ui.Text(experience.Name ?? "Anonymous", 12.5, Palette.Label2, FontWeights.Medium));
        var posted = Ui.Text($"Posted {Ago.Day(experience.PostedAt).ToLowerInvariant()}", 11.5, Palette.Label3);
        posted.HorizontalAlignment = HorizontalAlignment.Right;
        posted.Help(Format.DateTime(experience.PostedAt));
        var right = Ui.Column(5, who, posted);
        right.Margin = new Thickness(0, 3, 0, 0);
        Grid.SetColumn(right, 2);
        row.Children.Add(tile);
        row.Children.Add(middle);
        row.Children.Add(right);
        return row;
    }

    /// "Amazon · SDE II". The company's name opens its page when the catalog has one for the post's company id.
    private FrameworkElement Headline()
    {
        var name = app.CompanyName(experience.Company);
        var full = experience.Headline(name);
        TextBlock Display(string text)
        {
            var block = new TextBlock { Text = text, Foreground = Palette.Label, MaxLines = 2, TextWrapping = TextWrapping.Wrap };
            Font.Display(block, 22, FontWeights.Bold);
            block.Help(full);
            return block;
        }
        if (!app.HasCompanyPage(experience.Company)) return Display(full);
        var row = new StackPanel { Orientation = Orientation.Horizontal };
        row.Children.Add(new PostCompanyLink(name, () => app.OpenCompany(experience.Company)));
        row.Children.Add(Display(full.Length > name.Length ? full[name.Length..] : ""));
        return row;
    }

    /// Your post is on this PC and nobody else has seen it: say so, and offer what would send it.
    private FrameworkElement UnsentNote()
    {
        if (app.Account is null)
        {
            var signIn = new OpenGrindButton(OpenGrindButton.Words("Sign in", size: OpenGrindButton.Size.Small), OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small);
            signIn.Click += (_, _) => app.RequestSignIn("to send your post");
            return Note("tray.and.arrow.up", Palette.AccentText, Palette.AccentTint, "Saved on this PC, not sent yet. Sign in and it goes out.", signIn);
        }
        var send = new OpenGrindButton(OpenGrindButton.Words(isSending ? "Sending…" : "Send now", size: OpenGrindButton.Size.Small), OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small)
        {
            IsEnabled = !isSending,
        };
        send.Click += async (_, _) =>
        {
            isSending = true;
            ShowNote();
            await app.FlushOutbox();
            isSending = false;
            ShowNote();
        };
        return Note("tray.and.arrow.up", Palette.AccentText, Palette.AccentTint,
            "Saved on this PC, not sent yet. It goes out by itself when OpenGrind can be reached.", send);
    }

    private static FrameworkElement Note(string symbol, Brush tint, Brush fill, string text, UIElement? action = null)
    {
        var icon = Ui.Image(symbol, 12, tint);
        icon.FontWeight = FontWeights.SemiBold;
        icon.VerticalAlignment = VerticalAlignment.Top;
        icon.Margin = new Thickness(0, 2, 0, 0);
        var words = Ui.Text(text, 12.5, Palette.Label);
        words.TextWrapping = TextWrapping.Wrap;
        var row = new Grid { ColumnSpacing = 8 };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        Grid.SetColumn(words, 1);
        row.Children.Add(icon);
        row.Children.Add(words);
        if (action is FrameworkElement a) { Grid.SetColumn(a, 2); row.Children.Add(a); }
        return new Border { Padding = new Thickness(12, 9, 12, 9), CornerRadius = new CornerRadius(9), Background = fill, Child = row };
    }

    // Actions

    private int HelpfulCount
    {
        get
        {
            var delta = (IsHelpful ? 1 : 0) - (helpfulAtOpen ? 1 : 0);
            return Math.Max(0, experience.Helpful + delta);
        }
    }

    private void ShowActions()
    {
        var row = new Grid { ColumnSpacing = 8 };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

        var vote = Ui.Row(6, Ui.Image(IsHelpful ? "arrowtriangle.up.fill" : "arrowtriangle.up", 9, Palette.Label2), Ui.Text("Helpful", 12, Palette.Label2, FontWeights.Medium),
            Ui.Text("·", 12, Palette.Glyph3), Ui.Text(HelpfulCount.ToString(), 11.5, Palette.Label2, FontWeights.Medium, mono: true));
        var helpful = new VoteButton(vote, IsHelpful, () => _ = app.SetHelpful(experience.Id, !IsHelpful));
        helpful.Help(IsHelpful ? "You found this helpful" : "Mark as helpful");
        var save = new VoteButton(Ui.Row(6, Ui.Image(IsSaved ? "bookmark.fill" : "bookmark", 10.5, Palette.Label2), Ui.Text(IsSaved ? "Saved" : "Save", 12, Palette.Label2, FontWeights.Medium)),
            IsSaved, () => app.ToggleSaved(experience.Id));
        save.Help(IsSaved ? "Saved on this PC" : "Keep it to read again");
        Grid.SetColumn(save, 1);
        row.Children.Add(helpful);
        row.Children.Add(save);

        FrameworkElement last;
        if (MyPost is not null)
        {
            last = new DeleteButton(() =>
            {
                if (app.DeleteNeedsAccount(experience.Id)) app.RequestSignIn("to delete your post");
                else ConfirmDelete();
            });
        }
        else if (IsReported)
        {
            var reported = Ui.Row(5, Ui.Image("flag.fill", 10, Palette.Label3), Ui.Text("Reported", 12, Palette.Label3, FontWeights.Medium));
            reported.Help("Thanks. You reported this post.");
            last = reported;
        }
        else
        {
            var items = ReportReasons.Select(r => new DropdownItem(r, r)).ToList();
            last = new Dropdown("Report", items, null, reason => AskReport((string)reason!), listWidth: 240, filterable: false, face: new ReportFace(), chrome: false)
            {
                // Signed out too: `Report` saves the reason first, then asks for sign-in.
                // The words end on the column's edge, as Reported and Delete do; the hover band reaches past it.
                Margin = new Thickness(0, 0, -ReportFace.Inset, 0),
            };
            last.Help("Report this post");
        }
        last.HorizontalAlignment = HorizontalAlignment.Right;
        last.VerticalAlignment = VerticalAlignment.Center;
        Grid.SetColumn(last, 3);
        row.Children.Add(last);
        actionsHost.Content = row;
    }

    private async void AskReport(string reason)
    {
        if (XamlRoot is null) return;
        var dialog = new ContentDialog
        {
            XamlRoot = XamlRoot, RequestedTheme = Palette.IsDark ? ElementTheme.Dark : ElementTheme.Light, Title = "Report this post?", Content = $"Reason: {reason}", PrimaryButtonText = "Report", CloseButtonText = "Cancel", DefaultButton = ContentDialogButton.Close,
        };
        if (await dialog.ShowAsync() == ContentDialogResult.Primary) await app.Report(experience.Id, reason);
    }

    private async void ConfirmDelete()
    {
        if (XamlRoot is null) return;
        var dialog = new ContentDialog
        {
            XamlRoot = XamlRoot, RequestedTheme = Palette.IsDark ? ElementTheme.Dark : ElementTheme.Light, Title = "Delete your post?",
            Content = experience.Id < 0 ? "It was never sent, so nobody has seen it. This can't be undone." : "It leaves the feed for everyone. This can't be undone.",
            PrimaryButtonText = "Delete post", CloseButtonText = "Cancel", DefaultButton = ContentDialogButton.Close,
        };
        if (await dialog.ShowAsync() == ContentDialogResult.Primary) await app.DeletePost(experience.Id);
    }
}

/// "Report" in quiet text with a flag, darker on hover.
public sealed partial class ReportFace : UserControl
{
    /// The hover band's reach past the words.
    public const double Inset = 8;

    public ReportFace()
    {
        var flag = Ui.Image("flag", 10.5, Palette.Label3);
        flag.FontWeight = FontWeights.Medium;
        var words = Ui.Text("Report", 12, Palette.Label3, FontWeights.Medium);
        var row = Ui.Row(5, flag, words);
        row.VerticalAlignment = VerticalAlignment.Center;
        var face = new Border { Height = 26, Padding = new Thickness(Inset, 0, Inset, 0), CornerRadius = new CornerRadius(7), Child = row };
        Hover.Track(face, (hovering, _) =>
        {
            face.Background = hovering ? Palette.Fill : null;
            flag.Foreground = words.Foreground = hovering ? Palette.Label : Palette.Label3;
        });
        Content = face;
        IsTabStop = false;
    }
}

/// Helpful and Save: outlined, tinted with the accent once on.
public sealed partial class VoteButton : PlainButton
{
    public VoteButton(UIElement label, bool on, Action action)
    {
        var face = new Border { Height = 26, Padding = new Thickness(10, 0, 10, 0), CornerRadius = new CornerRadius(7), BorderThickness = new Thickness(1), Child = label };
        if (label is FrameworkElement fe) fe.VerticalAlignment = VerticalAlignment.Center;
        Content = face;
        HorizontalAlignment = HorizontalAlignment.Left;
        Click += (_, _) => action();
        // The glyph and words take the state's colour, as the face does.
        void Recolour(bool hovering)
        {
            var ink = on ? Palette.AccentText : hovering ? Palette.Label : Palette.Label2;
            if (label is Panel panel) foreach (var child in panel.Children.OfType<TextBlock>().Where(t => t.Text != "·")) child.Foreground = ink;
        }
        void Paint(bool hovering, bool pressed)
        {
            face.Background = on ? Palette.AccentTint : hovering ? Palette.Raised2 : Palette.Raised;
            face.BorderBrush = on ? Palette.AccentRing : Palette.Line2;
            Recolour(hovering);
            Motion.SpringScale(this, pressed ? 0.97f : 1f);
        }
        Hover.Track(this, Paint);
        Paint(false, false);
        AutomationProperties.SetItemStatus(this, on ? "On" : "Off");
    }
}

// Rounds

/// "R2": a round's number on an accent tint.
public sealed partial class RoundBadge : UserControl
{
    public RoundBadge(int position)
    {
        var words = Ui.Text($"R{position}", 10.5, Palette.AccentText, FontWeights.SemiBold, mono: true);
        words.VerticalAlignment = VerticalAlignment.Center;
        Content = new Border { Height = 19, Padding = new Thickness(6, 0, 6, 0), CornerRadius = new CornerRadius(5), Background = Palette.AccentTint, Child = words };
        IsTabStop = false;
    }
}

/// A round: its kind and length, the questions as pills, a line for each new one, its notes.
public sealed partial class RoundCard : UserControl
{
    public RoundCard(AppModel app, Experience.Round round)
    {
        var column = new StackPanel { Spacing = 10 };
        var head = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 9 };
        head.Children.Add(new RoundBadge(round.Position));
        var title = Ui.Text(RoundWords.Title(round), 13, Palette.Label, FontWeights.SemiBold);
        title.VerticalAlignment = VerticalAlignment.Center;
        head.Children.Add(title);
        if (round.Minutes is { } minutes)
        {
            var length = Ui.Text($"{minutes} min", 11.5, Palette.Label3, mono: true);
            length.VerticalAlignment = VerticalAlignment.Center;
            head.Children.Add(length);
        }
        column.Children.Add(head);
        if (round.Questions.Count > 0)
        {
            var pills = new WrappingRow(8);
            foreach (var question in round.Questions) pills.Children.Add(new QuestionPill(app, question));
            column.Children.Add(pills);
        }
        foreach (var question in round.Questions.Where(q => q.Id is null && !string.IsNullOrEmpty(q.Description)))
        {
            var line = new TextBlock { TextWrapping = TextWrapping.Wrap };
            Font.Ui(line, 12.5);
            line.LineHeight = 17;
            line.Inlines.Add(new Run { Text = $"{question.Title ?? "New question"}: ", Foreground = Palette.Label, FontWeight = Typefaces.Weight(FontWeights.Medium) });
            line.Inlines.Add(new Run { Text = question.Description ?? "", Foreground = Palette.Label2 });
            column.Children.Add(line);
        }
        if (round.Notes?.Trim() is { Length: > 0 } notes)
        {
            var text = Ui.Text(notes, 12.5, Palette.Label2);
            text.TextWrapping = TextWrapping.Wrap;
            text.IsTextSelectionEnabled = true;
            text.LineHeight = 17;
            column.Children.Add(text);
        }
        var card = Card.Make(column, 14);
        card.HorizontalAlignment = HorizontalAlignment.Stretch;
        Content = card;
        IsTabStop = false;
    }
}

/// A question asked in a round: your status, its title and difficulty, opening its page; a variant as a warning tag. One the catalog doesn't have
/// yet is drawn dashed, as one with no write-up is.
public sealed partial class QuestionPill : UserControl
{
    public QuestionPill(AppModel app, Experience.QuestionRef question)
    {
        var entry = question.Id is { } id ? app.Entry(id) : null;
        var variant = question.Variant?.Trim() is { Length: > 0 } v ? v : null;
        var titleText = entry?.Title ?? question.Title ?? (question.Id is { } known ? app.CompanyName(known) : null) ?? "New question";
        var isNew = question.Id is null;

        var heading = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8 };
        heading.Children.Add(new QuestionGlyph(app, question.Id ?? "", entry?.Domain, isNew ? QuestionStatus.None : null, reported: isNew || entry?.IsPlayable == false, size: 14) { VerticalAlignment = VerticalAlignment.Center });
        var name = Ui.Text(titleText, 12.5, Palette.Label, FontWeights.Medium);
        name.MaxLines = 1;
        name.VerticalAlignment = VerticalAlignment.Center;
        heading.Children.Add(name);
        if (entry is not null)
        {
            FrameworkElement state = app.RoomStateOf(entry.Id, entry.Domain) is { } room ? new RoomStateLabel(room) : new DifficultyPill(entry.Difficulty);
            state.VerticalAlignment = VerticalAlignment.Center;
            heading.Children.Add(state);
        }
        if (isNew) heading.Children.Add(new Tag("New", OpenGrind.App.Tag.ToneKind.OutlineAccent) { VerticalAlignment = VerticalAlignment.Center });

        // One line when it fits. Short of room the variant takes a line of its own, and the name is the only thing that gives up its end.
        FrameworkElement face = heading;
        if (variant is not null)
        {
            var flow = new ChipFlow(5);
            flow.Children.Add(heading);
            flow.Children.Add(new Tag($"Variant · {variant}", OpenGrind.App.Tag.ToneKind.OutlineWarning, truncates: true));
            face = flow;
        }
        var hover = string.Join(". ", new[] { titleText, variant is null ? null : $"Variant: {variant}" }.OfType<string>());
        var chrome = new Border { MinHeight = 32, Padding = new Thickness(10, 6, 10, 6), CornerRadius = new CornerRadius(8), BorderThickness = new Thickness(1), Child = face };
        void Paint(bool hovering)
        {
            chrome.Background = hovering ? Palette.Raised2 : Palette.Panel;
            chrome.BorderBrush = hovering ? Palette.AccentRing : Palette.Line2;
        }
        Paint(false);
        if (entry is not null && question.Id is { } openId)
        {
            var button = new PlainButton { Content = chrome, HorizontalAlignment = HorizontalAlignment.Left };
            button.Click += (_, _) => app.OpenQuestion(openId);
            Hover.Track(button, (hovering, pressed) => { Paint(hovering); Motion.SpringScale(button, pressed ? 0.98f : 1f); });
            button.Help(hover);
            AutomationProperties.SetName(button, hover);
            Content = button;
        }
        else
        {
            chrome.Help(hover);
            Content = chrome;
        }
        IsTabStop = false;
    }
}

/// Lays its children out left to right, wrapping onto new rows as the width needs. A child wider than a whole row is held to the row.
public sealed partial class WrappingRow : ChipFlow
{
    public WrappingRow(double spacing = 8) : base(spacing) { }
}

// How a post reads

public static class ExperienceWords
{
    public static string? OutcomeTitle(string? raw) => raw switch { "offer" => "Offer", "rejected" => "Rejected", "waiting" => "Waiting", _ => null };

    /// The level, or the role when no level was given.
    public static string? Rank(this Experience post) =>
        new[] { post.Level, post.Role }.Select(t => t?.Trim(' ', '\t')).FirstOrDefault(t => !string.IsNullOrEmpty(t));

    /// "Amazon · SDE II", or the company when there is no level or role.
    public static string Headline(this Experience post, string companyName) => post.Rank() is { } rank ? $"{companyName} · {rank}" : companyName;

    public static string RoundCountText(this Experience post) => post.Rounds.Count == 1 ? "1 round" : $"{post.Rounds.Count} rounds";

    /// "Software engineer", "The loop, 4 rounds" or just "4 rounds", "Bengaluru", "Interviewed last month", "Offer". Says "Interviewed" because the page
    /// also has when it was posted, and the two differ.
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

    /// Questions the catalog doesn't have yet.
    public static int NewQuestionCount(this Experience post) => post.Rounds.SelectMany(r => r.Questions).Count(q => q.Id is null);
}

/// A post's company name, as a link that stays quiet until the pointer is on it.
public sealed partial class PostCompanyLink : UserControl
{
    public PostCompanyLink(string name, Action action)
    {
        var words = new TextBlock { Text = name, Foreground = Palette.Label, MaxLines = 1 };
        Font.Display(words, 22, FontWeights.Bold);
        var button = new PlainButton { Content = words };
        button.Click += (_, _) => action();
        Hover.Track(button, (hovering, _) =>
        {
            words.Foreground = hovering ? Palette.AccentText : Palette.Label;
            words.TextDecorations = hovering ? Windows.UI.Text.TextDecorations.Underline : Windows.UI.Text.TextDecorations.None;
        });
        button.Help($"Open {name}");
        Content = button;
        IsTabStop = false;
    }
}
