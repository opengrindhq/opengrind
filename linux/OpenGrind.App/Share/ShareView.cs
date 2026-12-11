using System.ComponentModel;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Collections;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Shapes;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using OpenGrind.Session;

namespace OpenGrind.App;

public static partial class ShareFlow
{
    /// The post as it will be sent and shown: text trimmed, empty rounds dropped, no lengths, Rather not say as no outcome.
    public static Experience ExperienceFrom(ShareDraft draft, int id, DateTimeOffset? postedAt = null)
    {
        static string? Trim(string? text) => text?.Trim() is { Length: > 0 } t ? t : null;
        var rounds = draft.Rounds.Select(original =>
        {
            var round = original.Copy();
            round.Notes = round.Notes.Trim();
            round.Questions = [.. round.Questions.Select(reference =>
            {
                var question = reference with { Variant = Trim(reference.Variant) };
                if (question.Id is null)
                {
                    question = question with { Title = Trim(question.Title), Description = Trim(question.Description) };
                    if (question.Title is null && question.Description is null) return null;
                }
                return question;
            }).OfType<Experience.QuestionRef>()];
            return round.HasContent ? round : null;
        }).OfType<ShareDraft.DraftRound>().ToList();
        var made = new Experience(
            id, draft.Company, draft.Date, draft.Precision == "day" ? "day" : "month", postedAt ?? DateTimeOffset.UtcNow,
            [.. rounds.Select((round, index) => new Experience.Round(
                index + 1, RoundWords.ImportWord(round.RoundStage, RoundWords.KindForCategory(round.RoundCategory)), null,
                round.Notes.Length > 0 ? round.Notes : null, round.Questions, round.RoundStage, round.RoundCategory))],
            Trim(draft.Role), Trim(draft.Level), Trim(draft.Location), SentOutcome(draft.Outcome), Trim(draft.Notes),
            draft.Anonymous ? null : Trim(draft.ShownName), 0)
        {
            Family = draft.Family,
            Band = draft.Family is null ? null : draft.Band,
        };
        return made;
    }
}

/// Set by the screens tour to put words in step 2's box.
public sealed class ShareSearchRequest : Observable
{
    public static ShareSearchRequest Shared { get; } = new();

    private string? text;
    public string? Text
    {
        get => text;
        set => Set(ref text, value);
    }
}

/// Share your interview, in three short steps: the interview, what they asked, review. Signed out, the sign-in sheet comes first; an account that
/// can't share yet says so before anything is typed. The draft is `Progress.Draft`, saved as you go, step included.
public sealed class ShareView : UserControl
{
    private readonly AppModel app;
    private ShareMatcher? matcher;
    private string? message;
    private ShareDraft? lastDraft;
    private string? lastSession;
    private string? shownAs;

    private readonly ContentControl root = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch, VerticalContentAlignment = VerticalAlignment.Stretch };
    private readonly ContentControl startOverHost = new();
    private readonly ContentControl barHost = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch };
    private readonly ContentControl stepHost = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch };
    private readonly ContentControl footerHost = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch };
    private ScrollViewer? scroller;
    private Control? form;
    private Control? stepView;

    /// Steps lay out at this width at most, at the page's left margin, as every library page does.
    public const double StepsWidth = 640;

    public ShareView(AppModel app)
    {
        this.app = app;
        Focusable = false;
        Content = root;
        Appear();
        lastDraft = app.Progress.Draft;
        lastSession = app.Account?.Session;
        Render();
        WhileShown.Attach(this, app, Changed);
        WhileShown.Attach(this, ShareSearchRequest.Shared, (_, _) => ApplySearchRequest());
        AddHandler(KeyDownEvent, PreviewKey, RoutingStrategies.Tunnel);
        AddHandler(KeyDownEvent, Key, RoutingStrategies.Bubble);
        DetachedFromVisualTree += (_, _) =>
        {
            matcher?.Clear();
            if (app.ShareDone is not null && app.CurrentSection != AppModel.Section.Share) app.ShareDone = null;
        };
    }

    private ShareDraft Draft => app.Progress.Draft ?? new ShareDraft();

    private ShareStep Step => ShareStep.Of(Draft);

    private void Appear()
    {
        if (app.ShareDone is null && app.Account is null && !app.IsSignInPresented) app.RequestSignIn(AppModel.ShareSignInReason);
        if (app.Progress.Draft is null) app.StartBlankDraft();
        if (app.Progress.Draft is { Step: null } old)
        {
            var draft = old.Copy();
            ShareFlow.Migrate(draft);
            app.UpdateProgress(p => p with { Draft = draft });
        }
        if (matcher is null)
        {
            matcher = new ShareMatcher(
                text => app.Repo?.MatchCandidates(text, 12) ?? [],
                text => app.Repo?.MatchCandidates(text, CommunityClient.MatchRequest.ShortlistLimit, everyWordOptional: true) ?? [],
                app.MatcherCall);
            matcher.PropertyChanged += (_, e) =>
            {
                if (e.PropertyName == nameof(ShareMatcher.Text)) RenderFooter();
            };
        }
        ApplySearchRequest();
    }

    private void ApplySearchRequest()
    {
        if (ShareSearchRequest.Shared.Text is { } text) matcher?.Type(text);
    }

    private void Changed(object? sender, PropertyChangedEventArgs e)
    {
        switch (e.PropertyName)
        {
            case nameof(AppModel.Progress):
                if (!ReferenceEquals(app.Progress.Draft, lastDraft))
                {
                    lastDraft = app.Progress.Draft;
                    message = null;
                    if (app.Progress.Draft is null && app.ShareDone is null) app.StartBlankDraft();
                    Render(force: true);
                }
                break;
            case nameof(AppModel.Account):
                if (app.Account?.Session != lastSession)
                {
                    lastSession = app.Account?.Session;
                    if (matcher is not null) matcher.Ask = app.MatcherCall;
                }
                Render();
                break;
            case nameof(AppModel.ShareDone):
                Render();
                break;
        }
    }

    private void Render(bool force = false)
    {
        string kind;
        if (app.ShareDone is not null) kind = "done";
        else if (app.Account is null) kind = "signin";
        else if (app.Account is { CanPost: false }) kind = "wait";
        else kind = "form";
        if (kind == shownAs && !force && kind != "form") return;
        if (kind == shownAs && kind == "form")
        {
            if (force) RenderForm();
            return;
        }
        shownAs = kind;
        switch (kind)
        {
            case "done":
                root.Content = new ShareDoneView(app, app.ShareDone!);
                break;
            case "signin":
                root.Content = new ShareGate(app, null);
                break;
            case "wait":
                root.Content = new ShareGate(app, app.Account?.ShareWaitReason ?? "This account can't share yet.");
                break;
            default:
                root.Content = form ??= BuildForm();
                RenderForm();
                break;
        }
    }

    private Control BuildForm()
    {
        var title = new ScreenTitle("Share your interview") { HorizontalAlignment = HorizontalAlignment.Left };
        var head = new Grid();
        head.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        head.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        startOverHost.VerticalAlignment = VerticalAlignment.Center;
        CaptionArea.KeepClear(startOverHost);
        Grid.SetColumn(startOverHost, 1);
        head.Children.Add(title);
        head.Children.Add(startOverHost);
        barHost.Margin = new Thickness(0, 18, 0, 22);
        var column = new StackPanel { MaxWidth = StepsWidth, HorizontalAlignment = HorizontalAlignment.Left };
        column.Children.Add(head);
        column.Children.Add(barHost);
        column.Children.Add(stepHost);
        var pad = new Border { Padding = new Thickness(Metrics.PageMargin, Metrics.PageTop, Metrics.PageMargin, 28), Child = column };
        pad.SizeChanged += (_, e) => column.Width = Math.Max(0, Math.Min(StepsWidth, e.NewSize.Width - 2 * Metrics.PageMargin));
        scroller = new ScrollViewer
        {
            Content = pad,
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
        };
        var footer = new Border { Padding = new Thickness(Metrics.PageMargin, 12, Metrics.PageMargin, 12), Child = footerHost };
        footerHost.MaxWidth = StepsWidth;
        footerHost.HorizontalAlignment = HorizontalAlignment.Left;
        footer.SizeChanged += (_, e) => footerHost.Width = Math.Max(0, Math.Min(StepsWidth, e.NewSize.Width - 2 * Metrics.PageMargin));
        var page = new Grid();
        page.RowDefinitions.Add(new RowDefinition(1, GridUnitType.Star));
        page.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        page.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        var line = Hairline.Make();
        Grid.SetRow(line, 1);
        Grid.SetRow(footer, 2);
        page.Children.Add(scroller);
        page.Children.Add(line);
        page.Children.Add(footer);
        return page;
    }

    private void RenderForm()
    {
        var draft = Draft;
        startOverHost.Content = draft.IsEmpty ? null : StartOverButton();
        barHost.Content = new ShareStepBar(Step, Go);
        stepView = Step switch
        {
            ShareStep.Interview => new ShareInterviewStep(app, () => Draft, Edit),
            ShareStep.Asked => new ShareAskedStep(app, () => Draft, Edit, matcher!),
            _ => new ShareReviewStep(app, () => Draft, Edit),
        };
        stepHost.Content = stepView;
        RenderFooter();
    }

    private void Edit(Action<ShareDraft> change, bool redraw)
    {
        var copy = Draft.Copy();
        change(copy);
        lastDraft = copy;
        message = null;
        app.UpdateProgress(p => p with { Draft = copy });
        if (redraw)
        {
            startOverHost.Content = copy.IsEmpty ? null : StartOverButton();
            (stepView as IShareStepView)?.Redraw();
        }
        else if (startOverHost.Content is null == !copy.IsEmpty)
        {
            startOverHost.Content = copy.IsEmpty ? null : StartOverButton();
        }
        RenderFooter();
    }

    private Control StartOverButton()
    {
        var button = ShareUi.Button("Start over", OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small, () => _ = ConfirmStartOver());
        TopRow.Register(button);
        return button;
    }

    private async Task ConfirmStartOver()
    {
        if (app.SheetHost is not { } host) return;
        if (!await AccountSheets.ConfirmDialog(host, "Start over?", "Everything in this post goes. This can't be undone.",
            "Start over", "Keep draft", primaryIsDefault: false, danger: true)) return;
        matcher?.Clear();
        app.StartBlankDraft();
    }

    private bool IsTyping => Step == ShareStep.Asked && (matcher?.Text.Trim().Length ?? 0) > 0;

    private void RenderFooter()
    {
        if (shownAs != "form") return;
        var step = Step;
        var row = new Grid { ColumnSpacing = 10, MinHeight = 32 };
        row.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        var caption = Caption(step);
        caption.VerticalAlignment = VerticalAlignment.Center;
        row.Children.Add(caption);
        var buttons = new List<Control>();
        if (step > ShareStep.Interview)
            buttons.Add(ShareUi.Button("Back", OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Medium, () => Go(step - 1)));
        switch (step)
        {
            case ShareStep.Interview:
                buttons.Add(ContinueButton());
                break;
            case ShareStep.Asked:
                buttons.Add(IsTyping
                    ? ShareUi.Button("Done adding", OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Medium, () => matcher?.Clear())
                    : ContinueButton());
                break;
            default:
                var label = Ui.Row(8, OpenGrindButton.Words("Share", OpenGrindButton.Kind.Primary, OpenGrindButton.Size.Medium),
                    new KeyHint(KeyHint.Windows("⌘↩"), KeyHint.StyleKind.OnAccent));
                var share = new OpenGrindButton(label, OpenGrindButton.Kind.Primary, OpenGrindButton.Size.Medium)
                {
                    HorizontalAlignment = HorizontalAlignment.Left,
                    VerticalAlignment = VerticalAlignment.Center,
                };
                share.Click += (_, _) => Post();
                buttons.Add(share);
                break;
        }
        foreach (var button in buttons)
        {
            row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
            Grid.SetColumn(button, row.ColumnDefinitions.Count - 1);
            button.VerticalAlignment = VerticalAlignment.Center;
            row.Children.Add(button);
        }
        footerHost.Content = row;
    }

    private Control ContinueButton()
    {
        var label = Ui.Row(8, OpenGrindButton.Words("Continue", OpenGrindButton.Kind.Primary, OpenGrindButton.Size.Medium),
            new KeyHint(KeyHint.Windows("↩"), KeyHint.StyleKind.OnAccent));
        var button = new OpenGrindButton(label, OpenGrindButton.Kind.Primary, OpenGrindButton.Size.Medium) { HorizontalAlignment = HorizontalAlignment.Left };
        button.Click += (_, _) => Go(Step + 1);
        return button;
    }

    private Control Caption(ShareStep step)
    {
        if (message is { } text)
        {
            var icon = Ui.Image("exclamationmark.circle.fill", 12.5, Palette.Negative);
            icon.VerticalAlignment = VerticalAlignment.Top;
            icon.Margin = new Thickness(0, 1, 0, 0);
            var words = Ui.Text(text, 12.5, Palette.Label);
            words.TextWrapping = TextWrapping.Wrap;
            var line = new Grid { ColumnSpacing = 6 };
            line.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
            line.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
            Grid.SetColumn(words, 1);
            line.Children.Add(icon);
            line.Children.Add(words);
            return line;
        }
        var caption = Ui.Text(CaptionText(step), 12, Palette.Label3);
        caption.TextWrapping = TextWrapping.Wrap;
        return caption;
    }

    private string CaptionText(ShareStep step) => step switch
    {
        ShareStep.Interview => "Everything is saved as you go",
        ShareStep.Asked => ShareFlow.Rows(Draft).Count == 0 ? (IsTyping ? "" : "Add each question you remember, one at a time") : ShareFlow.Tally(Draft),
        _ => "We check posts before they go live, usually within the hour",
    };

    private void Key(object? sender, KeyEventArgs e)
    {
        if (e.Handled || shownAs != "form" || e.Key != Avalonia.Input.Key.Enter || e.KeyModifiers.HasFlag(KeyModifiers.Control)) return;
        if (Step == ShareStep.Review || IsTyping) return;
        e.Handled = true;
        Go(Step + 1);
    }

    /// Ctrl+Enter shares from anywhere on the page, a multiline field included.
    private void PreviewKey(object? sender, KeyEventArgs e)
    {
        if (e.Handled || shownAs != "form" || e.Key != Avalonia.Input.Key.Enter || !e.KeyModifiers.HasFlag(KeyModifiers.Control) || Step != ShareStep.Review) return;
        e.Handled = true;
        Post();
    }

    private void Go(ShareStep target)
    {
        message = null;
        var step = Step;
        var landing = step;
        while (landing < target)
        {
            if (ShareFlow.Problem(landing, Draft) is { } problem)
            {
                message = problem;
                break;
            }
            landing = landing + 1 > ShareStep.Review ? ShareStep.Review : landing + 1;
        }
        if (target < step) landing = target;
        if (landing != step)
        {
            if (step == ShareStep.Asked) matcher?.Clear();
            var copy = Draft.Copy();
            copy.Step = (int)landing;
            lastDraft = copy;
            app.UpdateProgress(p => p with { Draft = copy });
            RenderForm();
            if (scroller is not null) scroller.Offset = new Vector(0, 0);
        }
        else RenderFooter();
    }

    private void Post()
    {
        message = null;
        if (ShareFlow.Problem(ShareStep.Review, Draft) is { } problem)
        {
            message = problem;
            RenderFooter();
            return;
        }
        if (app.Account is { CanPost: false } account)
        {
            message = account.ShareWaitReason ?? "This account can't share yet. Your draft is kept.";
            RenderFooter();
            return;
        }
        var clientID = Guid.NewGuid().ToString().ToLowerInvariant();
        var local = ShareFlow.ExperienceFrom(Draft, OutboxQueue.LocalID(clientID));
        local.PostedAt = DateTimeOffset.UtcNow;
        try { app.SavePost(local, clientID); }
        catch (UserProgressError.SavingPaused)
        {
            message = "Your progress file can't be written right now, so the post can't be saved. Your draft is kept.";
            RenderFooter();
            return;
        }
        catch (Exception)
        {
            message = "The post couldn't be saved on this computer, so nothing was lost: your draft is kept. Try again.";
            RenderFooter();
            return;
        }
        matcher?.Clear();
        lastDraft = app.Progress.Draft;
        app.ShareDone = local;
        _ = app.FlushOutbox();
    }
}

/// A step's view, drawn again when the draft changed by a tap.
internal interface IShareStepView
{
    void Redraw();
}

/// Small pieces the steps share.
internal static class ShareUi
{
    public static OpenGrindButton Button(string title, OpenGrindButton.Kind kind, OpenGrindButton.Size size, Action action)
    {
        var button = new OpenGrindButton(OpenGrindButton.Words(title, kind, size), kind, size)
        {
            HorizontalAlignment = HorizontalAlignment.Left,
            VerticalAlignment = VerticalAlignment.Center,
        };
        button.Click += (_, _) => action();
        return button;
    }

    public static PromptedField Field(string prompt, string text, Action<string> set, bool well = true)
    {
        var field = new PromptedField(prompt, prompt, well);
        field.Box.Text = text;
        field.Box.TextChanged += (_, _) =>
        {
            var current = field.Box.Text ?? "";
            if (current != text) { text = current; set(text); }
        };
        return field;
    }

    public static Rectangle Dashed(double radius, IBrush stroke, double dash = 4, double gap = 3) => new()
    {
        RadiusX = radius,
        RadiusY = radius,
        Stroke = stroke,
        StrokeThickness = 1,
        StrokeDashArray = new AvaloniaList<double> { dash, gap },
        IsHitTestVisible = false,
    };
}

/// "1 The interview  2 What they asked  3 Review": a line over each, green once done, the accent on the one you're on.
public sealed class ShareStepBar : UserControl
{
    public ShareStepBar(ShareStep current, Action<ShareStep> go)
    {
        var row = new Grid { ColumnSpacing = 8 };
        foreach (var step in Enum.GetValues<ShareStep>())
        {
            row.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
            var tab = StepTab(step, current, () => go(step));
            Grid.SetColumn(tab, (int)step);
            row.Children.Add(tab);
        }
        Content = row;
        Focusable = false;
    }

    private static Control StepTab(ShareStep step, ShareStep current, Action action)
    {
        var done = step < current;
        var here = step == current;
        var color = done ? Palette.Positive : here ? Palette.AccentText : Palette.Label3;
        var line = new Border { Height = 2.5, CornerRadius = new CornerRadius(1.25), Background = done ? Palette.Positive : here ? Palette.AccentColor : Palette.Line2 };
        var words = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 5 };
        if (done)
        {
            var tick = Ui.Image("checkmark", 9.5, color);
            tick.FontWeight = FontWeight.Bold;
            words.Children.Add(tick);
        }
        else
        {
            var number = Ui.Text($"{(int)step + 1}", 11, color, FontWeight.SemiBold, mono: true);
            number.VerticalAlignment = VerticalAlignment.Center;
            words.Children.Add(number);
        }
        var title = Ui.Text(step.Title, 12, color, here ? FontWeight.SemiBold : FontWeight.Medium);
        title.VerticalAlignment = VerticalAlignment.Center;
        words.Children.Add(title);
        var column = new StackPanel { Spacing = 7, Background = Brushes.Transparent };
        column.Children.Add(line);
        column.Children.Add(words);
        var button = new PlainButton { Content = column, IsEnabled = done, HorizontalAlignment = HorizontalAlignment.Stretch };
        button.Click += (_, _) => action();
        Hover.Track(button, (hovering, _) => title.TextDecorations = done && hovering ? TextDecorations.Underline : null);
        AutomationProperties.SetName(button, step.Title);
        if (here) AutomationProperties.SetItemStatus(button, "Selected");
        return button;
    }
}

/// A question's label: what it asks, "optional" after it when it is.
public sealed class ShareLabel : UserControl
{
    public ShareLabel(string text, bool optional = false)
    {
        var words = new TextBlock();
        Font.Ui(words, 12, FontWeight.SemiBold);
        words.Inlines?.Add(new Run(text) { Foreground = Palette.Label2 });
        if (optional) words.Inlines?.Add(new Run("  optional") { Foreground = Palette.Label3, FontWeight = FontWeight.Normal });
        Content = words;
        Focusable = false;
    }
}

/// One tap of an answer: a pill, tinted when it's the one chosen.
public sealed class ShareChip : UserControl
{
    public ShareChip(string title, bool isOn, Action action, string? systemImage = null)
    {
        var color = isOn ? Palette.AccentText : Palette.Label2;
        var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 5, VerticalAlignment = VerticalAlignment.Center };
        if (systemImage is not null)
        {
            var icon = Ui.Image(systemImage, 10, color);
            icon.FontWeight = FontWeight.SemiBold;
            row.Children.Add(icon);
        }
        var words = Ui.Text(title, 12.5, color, isOn ? FontWeight.SemiBold : FontWeight.Medium);
        words.VerticalAlignment = VerticalAlignment.Center;
        words.MaxLines = 1;
        row.Children.Add(words);
        var face = new Border
        {
            Height = 28,
            Padding = new Thickness(12, 0, 12, 0),
            CornerRadius = new CornerRadius(14),
            Child = row,
            Background = isOn ? Palette.AccentTint : Brushes.Transparent,
            BorderBrush = isOn ? Palette.AccentRing : Palette.Line2,
            BorderThickness = new Thickness(1),
        };
        var button = new PlainButton { Content = face, HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Center };
        button.Click += (_, _) => action();
        if (!isOn) Hover.Track(button, (hovering, _) => face.Background = hovering ? Palette.Fill : Brushes.Transparent);
        AutomationProperties.SetName(button, title);
        if (isOn) AutomationProperties.SetItemStatus(button, "Selected");
        Content = button;
        Focusable = false;
    }
}

/// Signed out, or an account that can't share yet: what to do, before any of the form.
internal sealed class ShareGate : UserControl
{
    public ShareGate(AppModel app, string? waitReason)
    {
        var tile = new Border
        {
            Width = 48,
            Height = 48,
            CornerRadius = new CornerRadius(12),
            Background = Palette.Raised,
            BorderBrush = Palette.Line,
            BorderThickness = new Thickness(1),
            Child = Ui.Image(waitReason is null ? "person.badge.shield.checkmark" : "clock", 22, Palette.Label2),
            HorizontalAlignment = HorizontalAlignment.Center,
        };
        var title = Ui.Text(waitReason is null ? "Sign in to share" : "You can't share yet", 17, Palette.Label, FontWeight.SemiBold);
        title.HorizontalAlignment = HorizontalAlignment.Center;
        title.Margin = new Thickness(0, 4, 0, 0);
        var line = Ui.Text(waitReason ?? ShareFlow.SignInWords, 13, Palette.Label2);
        line.TextAlignment = TextAlignment.Center;
        line.TextWrapping = TextWrapping.Wrap;
        line.MaxWidth = 380;
        line.HorizontalAlignment = HorizontalAlignment.Center;
        var column = new StackPanel { Spacing = 10, HorizontalAlignment = HorizontalAlignment.Stretch };
        column.Children.Add(tile);
        column.Children.Add(title);
        column.Children.Add(line);
        if (waitReason is null)
        {
            var signIn = ShareUi.Button("Sign in…", OpenGrindButton.Kind.Primary, OpenGrindButton.Size.Medium, () => app.RequestSignIn(AppModel.ShareSignInReason));
            signIn.HorizontalAlignment = HorizontalAlignment.Center;
            signIn.Margin = new Thickness(0, 8, 0, 0);
            column.Children.Add(signIn);
        }
        else
        {
            var kept = Ui.Text("Your draft is kept.", 12, Palette.Label3);
            kept.HorizontalAlignment = HorizontalAlignment.Center;
            kept.Margin = new Thickness(0, 2, 0, 0);
            column.Children.Add(kept);
        }
        var grid = new Grid { Margin = new Thickness(Metrics.PageMargin, 0, Metrics.PageMargin, 0) };
        grid.RowDefinitions.Add(new RowDefinition(1, GridUnitType.Star));
        grid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        grid.RowDefinitions.Add(new RowDefinition(2, GridUnitType.Star));
        Grid.SetRow(column, 1);
        grid.Children.Add(column);
        Content = grid;
        Focusable = false;
    }
}
