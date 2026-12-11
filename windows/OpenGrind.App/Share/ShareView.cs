using OpenGrind.Session;
#if !OG_PURE
using System.ComponentModel;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Documents;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Windows.System;
#endif

namespace OpenGrind.App;

public static partial class ShareFlow
{
    /// The post as it will be sent and shown: text trimmed, empty rounds dropped, no lengths, Rather not say as no outcome. The location and the
    /// exact day are only what More details set.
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

#if !OG_PURE
/// Share your interview, in three short steps: the interview, what they asked, review. Signed out, the sign-in sheet comes first; an account that
/// can't share yet says so before anything is typed. The draft is `Progress.Draft`, saved as you go, step included. After Share, the done screen
/// says what the post adds.
public sealed partial class ShareView : UserControl
{
    private readonly AppModel app;
    /// Step 2's box, kept here so the footer knows whether something is being typed.
    private ShareMatcher? matcher;
    /// Why Continue or Share didn't go on, in the footer, until the draft changes.
    private string? message;
    private ShareDraft? lastDraft;
    private string? lastSession;
    /// What the page was drawn as: the done screen, the gate or the form.
    private string? shownAs;

    private readonly ContentPresenter root = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch, VerticalContentAlignment = VerticalAlignment.Stretch };
    private readonly ContentPresenter startOverHost = new();
    private readonly ContentPresenter barHost = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch };
    private readonly ContentPresenter stepHost = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch };
    private readonly ContentPresenter footerHost = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch };
    private ScrollViewer? scroller;
    private FrameworkElement? form;
    private FrameworkElement? stepView;

    /// Steps lay out at this width at most, at the page's left margin, as every library page does.
    public const double StepsWidth = 640;

    public ShareView(AppModel app)
    {
        this.app = app;
        IsTabStop = false;
        Content = root;
        Appear();
        lastDraft = app.Progress.Draft;
        lastSession = app.Account?.Session;
        Render();
        WhileShown.Attach(this, app, Changed);
        WhileShown.Attach(this, ShareSearchRequest.Shared, (_, _) => ApplySearchRequest());
        KeyDown += Key;
        PreviewKeyDown += PreviewKey;
        // Leaving Share ends the done screen. Share drawn again in its place keeps it: this view's Unloaded comes after the new one is up.
        Unloaded += (_, _) => { if (app.ShareDone is not null && app.CurrentSection != AppModel.Section.Share) app.ShareDone = null; };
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
            var repo = app.Repo;
            matcher = new ShareMatcher(
                text => repo?.MatchCandidates(text, 12) ?? [],
                text => repo?.MatchCandidates(text, CommunityClient.MatchRequest.ShortlistLimit, everyWordOptional: true) ?? [],
                app.MatcherCall);
            matcher.PropertyChanged += (_, e) =>
            {
                if (e.PropertyName == nameof(ShareMatcher.Text)) RenderFooter();
            };
        }
        ApplySearchRequest();
    }

    /// The screens tour opens step 2 with words in its box, to photograph what they find.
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
                    // Put there by something else (starting over, a post put back in the form, a way in from a company): drawn from it again.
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

    /// The done screen, the gate, or the form; the form's step drawn again with `force`.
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
                // Built once: its hosts are kept, and an element has one parent.
                root.Content = form ??= BuildForm();
                RenderForm();
                break;
        }
    }

    // The form

    private FrameworkElement BuildForm()
    {
        var title = new ScreenTitle("Share your interview") { HorizontalAlignment = HorizontalAlignment.Left };
        var head = new Grid();
        head.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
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
        var pad = new Grid { Padding = new Thickness(Metrics.PageMargin, Metrics.PageTop, Metrics.PageMargin, 28) };
        pad.Children.Add(column);
        // The steps take the width they are given, up to `StepsWidth`.
        pad.SizeChanged += (_, e) => column.Width = Math.Max(0, Math.Min(StepsWidth, e.NewSize.Width - 2 * Metrics.PageMargin));
        scroller = new ScrollViewer { Content = pad, VerticalScrollBarVisibility = ScrollBarVisibility.Auto, HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled, HorizontalScrollMode = ScrollMode.Disabled };
        var footer = new Grid { Padding = new Thickness(Metrics.PageMargin, 12, Metrics.PageMargin, 12) };
        footerHost.MaxWidth = StepsWidth;
        footerHost.HorizontalAlignment = HorizontalAlignment.Left;
        footer.SizeChanged += (_, e) => footerHost.Width = Math.Max(0, Math.Min(StepsWidth, e.NewSize.Width - 2 * Metrics.PageMargin));
        footer.Children.Add(footerHost);
        var page = new Grid();
        page.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        page.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        page.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        var line = Hairline.Make();
        Grid.SetRow(line, 1);
        Grid.SetRow(footer, 2);
        page.Children.Add(scroller);
        page.Children.Add(line);
        // Outside the scroll, so Continue and Share are always in reach.
        page.Children.Add(footer);
        return page;
    }

    /// The step bar, the step and the footer, as the draft is now.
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

    /// Changes a copy of the draft and gives it back to the app. `redraw` draws the step again; a field being typed in leaves it, so the caret stays.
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
        else if (startOverHost.Content is null == !copy.IsEmpty) startOverHost.Content = copy.IsEmpty ? null : StartOverButton();
        RenderFooter();
    }

    private FrameworkElement StartOverButton()
    {
        var button = ShareUi.Button("Start over", OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small, () => _ = ConfirmStartOver());
        TopRow.Register(button);
        return button;
    }

    private async Task ConfirmStartOver()
    {
        if (XamlRoot is not { } root) return;
        var dialog = new ContentDialog
        {
            XamlRoot = root, Title = "Start over?", Content = "Everything in this post goes. This can't be undone.",
            PrimaryButtonText = "Start over", CloseButtonText = "Keep draft", DefaultButton = ContentDialogButton.Close,
            RequestedTheme = Palette.IsDark ? ElementTheme.Dark : ElementTheme.Light,
        };
        if (await dialog.ShowAsync() != ContentDialogResult.Primary) return;
        matcher?.Clear();
        app.StartBlankDraft();
    }

    // The footer

    /// Typing in step 2's box: Enter belongs to the box, so Continue waits until it's empty.
    private bool IsTyping => Step == ShareStep.Asked && (matcher?.Text.Trim().Length ?? 0) > 0;

    private void RenderFooter()
    {
        if (shownAs != "form") return;
        var step = Step;
        var row = new Grid { ColumnSpacing = 10, MinHeight = 32 };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        var caption = Caption(step);
        caption.VerticalAlignment = VerticalAlignment.Center;
        row.Children.Add(caption);
        var buttons = new List<FrameworkElement>();
        if (step > ShareStep.Interview)
            buttons.Add(ShareUi.Button("Back", OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Medium, () => Go(step - 1)));
        switch (step)
        {
            case ShareStep.Interview:
                buttons.Add(ContinueButton());
                break;
            case ShareStep.Asked:
                buttons.Add(IsTyping ? ShareUi.Button("Done adding", OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Medium, () => matcher?.Clear()) : ContinueButton());
                break;
            default:
                var label = Ui.Row(8, OpenGrindButton.Words("Share", OpenGrindButton.Kind.Primary, OpenGrindButton.Size.Medium), new KeyHint(KeyHint.Windows("⌘↩"), KeyHint.StyleKind.OnAccent));
                var share = new OpenGrindButton(label, OpenGrindButton.Kind.Primary, OpenGrindButton.Size.Medium) { HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Center };
                share.Click += (_, _) => Post();
                buttons.Add(share);
                break;
        }
        foreach (var button in buttons)
        {
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            Grid.SetColumn(button, row.ColumnDefinitions.Count - 1);
            button.VerticalAlignment = VerticalAlignment.Center;
            row.Children.Add(button);
        }
        footerHost.Content = row;
    }

    private FrameworkElement ContinueButton()
    {
        var label = Ui.Row(8, OpenGrindButton.Words("Continue", OpenGrindButton.Kind.Primary, OpenGrindButton.Size.Medium), new KeyHint(KeyHint.Windows("↩"), KeyHint.StyleKind.OnAccent));
        var button = new OpenGrindButton(label, OpenGrindButton.Kind.Primary, OpenGrindButton.Size.Medium) { HorizontalAlignment = HorizontalAlignment.Left };
        button.Click += (_, _) => Go(Step + 1);
        return button;
    }

    private FrameworkElement Caption(ShareStep step)
    {
        if (message is { } text)
        {
            var icon = Ui.Image("exclamationmark.circle.fill", 12.5, Palette.Negative);
            icon.VerticalAlignment = VerticalAlignment.Top;
            icon.Margin = new Thickness(0, 1, 0, 0);
            var words = Ui.Text(text, 12.5, Palette.Label);
            words.TextWrapping = TextWrapping.Wrap;
            var line = new Grid { ColumnSpacing = 6 };
            line.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            line.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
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
        _ => "Only your own interview, nothing you agreed to keep private. Once checked, it shows in the app and on opengrind.dev",
    };

    private void Key(object sender, KeyRoutedEventArgs e)
    {
        if (shownAs != "form" || e.Key != VirtualKey.Enter || ShareUi.CtrlDown) return;
        if (Step == ShareStep.Review || IsTyping) return;
        e.Handled = true;
        Go(Step + 1);
    }

    /// Ctrl+Enter shares from anywhere on the page, a field included, as the Mac's ⌘↩ does.
    private void PreviewKey(object sender, KeyRoutedEventArgs e)
    {
        if (shownAs != "form" || e.Key != VirtualKey.Enter || !ShareUi.CtrlDown || Step != ShareStep.Review) return;
        e.Handled = true;
        Post();
    }

    // Moving between steps

    /// Back is always open. Forward checks each step on the way, and stops at the first that isn't ready, saying why.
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
            scroller?.ChangeView(null, 0, null, true);
        }
        else RenderFooter();
    }

    // Sharing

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
        // Saved first, with its client id, then sent from the outbox: with no connection it waits, and it is never sent twice.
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
            message = "The post couldn't be saved on this PC, so nothing was lost: your draft is kept. Try again.";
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
        var button = new OpenGrindButton(OpenGrindButton.Words(title, kind, size), kind, size) { HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Center };
        button.Click += (_, _) => action();
        return button;
    }

    public static bool CtrlDown =>
        Microsoft.UI.Input.InputKeyboardSource.GetKeyStateForCurrentThread(VirtualKey.Control).HasFlag(Windows.UI.Core.CoreVirtualKeyStates.Down);

    /// A text field that gives its words to `set` as they are typed.
    public static PromptedField Field(string prompt, string text, Action<string> set, bool well = true)
    {
        var field = new PromptedField(prompt, prompt, well);
        field.Box.Text = text;
        field.Box.TextChanged += (_, _) => { if (field.Box.Text != text) { text = field.Box.Text; set(text); } };
        return field;
    }

    /// A dashed outline over a box: a question the catalog doesn't have yet.
    public static Microsoft.UI.Xaml.Shapes.Rectangle Dashed(double radius, Brush stroke, double dash = 4, double gap = 3) => new()
    {
        RadiusX = radius, RadiusY = radius, Stroke = stroke, StrokeThickness = 1, StrokeDashArray = [dash, gap], IsHitTestVisible = false,
    };
}

/// "1 The interview  2 What they asked  3 Review": a line over each, green once done, the accent on the one you're on. A step done opens again
/// with a click.
public sealed partial class ShareStepBar : UserControl
{
    public ShareStepBar(ShareStep current, Action<ShareStep> go)
    {
        var row = new Grid { ColumnSpacing = 8 };
        foreach (var step in Enum.GetValues<ShareStep>())
        {
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            var tab = StepTab(step, current, () => go(step));
            Grid.SetColumn(tab, (int)step);
            row.Children.Add(tab);
        }
        Content = row;
        IsTabStop = false;
    }

    private static FrameworkElement StepTab(ShareStep step, ShareStep current, Action action)
    {
        var done = step < current;
        var here = step == current;
        var color = done ? Palette.Positive : here ? Palette.AccentText : Palette.Label3;
        var line = new Border { Height = 2.5, CornerRadius = new CornerRadius(1.25), Background = done ? Palette.Positive : here ? Palette.AccentColor : Palette.Line2 };
        var words = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 5 };
        if (done)
        {
            var tick = Ui.Image("checkmark", 9.5, color);
            tick.FontWeight = FontWeights.Bold;
            words.Children.Add(tick);
        }
        else
        {
            var number = Ui.Text($"{(int)step + 1}", 11, color, FontWeights.SemiBold, mono: true);
            number.VerticalAlignment = VerticalAlignment.Center;
            words.Children.Add(number);
        }
        var title = Ui.Text(step.Title, 12, color, here ? FontWeights.SemiBold : FontWeights.Medium);
        title.VerticalAlignment = VerticalAlignment.Center;
        words.Children.Add(title);
        var column = new StackPanel { Spacing = 7, Background = new SolidColorBrush(Microsoft.UI.Colors.Transparent) };
        column.Children.Add(line);
        column.Children.Add(words);
        var button = new PlainButton { Content = column, IsEnabled = done, HorizontalAlignment = HorizontalAlignment.Stretch };
        button.Click += (_, _) => action();
        Hover.Track(button, (hovering, _) => title.TextDecorations = done && hovering ? Windows.UI.Text.TextDecorations.Underline : Windows.UI.Text.TextDecorations.None);
        AutomationProperties.SetName(button, step.Title);
        if (here) AutomationProperties.SetItemStatus(button, "Selected");
        return button;
    }
}

/// A question's label: what it asks, "optional" after it when it is.
public sealed partial class ShareLabel : UserControl
{
    public ShareLabel(string text, bool optional = false)
    {
        var words = new TextBlock();
        Font.Ui(words, 12, FontWeights.SemiBold);
        words.Inlines.Add(new Run { Text = text, Foreground = Palette.Label2 });
        if (optional) words.Inlines.Add(new Run { Text = "  optional", Foreground = Palette.Label3, FontWeight = FontWeights.Normal });
        Content = words;
        IsTabStop = false;
    }
}

/// One tap of an answer: a pill, tinted when it's the one chosen.
public sealed partial class ShareChip : UserControl
{
    public ShareChip(string title, bool isOn, Action action, string? systemImage = null)
    {
        var color = isOn ? Palette.AccentText : Palette.Label2;
        var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 5, VerticalAlignment = VerticalAlignment.Center };
        if (systemImage is not null)
        {
            var icon = Ui.Image(systemImage, 10, color);
            icon.FontWeight = FontWeights.SemiBold;
            row.Children.Add(icon);
        }
        var words = Ui.Text(title, 12.5, color, isOn ? FontWeights.SemiBold : FontWeights.Medium);
        words.VerticalAlignment = VerticalAlignment.Center;
        words.MaxLines = 1;
        row.Children.Add(words);
        var face = new Border
        {
            Height = 28, Padding = new Thickness(12, 0, 12, 0), CornerRadius = new CornerRadius(14), Child = row,
            Background = isOn ? Palette.AccentTint : new SolidColorBrush(Microsoft.UI.Colors.Transparent),
            BorderBrush = isOn ? Palette.AccentRing : Palette.Line2, BorderThickness = new Thickness(1),
        };
        var button = new PlainButton { Content = face, HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Center };
        button.Click += (_, _) => action();
        if (!isOn) Hover.Track(button, (hovering, _) => face.Background = hovering ? Palette.Fill : new SolidColorBrush(Microsoft.UI.Colors.Transparent));
        AutomationProperties.SetName(button, title);
        if (isOn) AutomationProperties.SetItemStatus(button, "Selected");
        Content = button;
        IsTabStop = false;
    }
}

/// Signed out, or an account that can't share yet: what to do, before any of the form.
internal sealed partial class ShareGate : UserControl
{
    public ShareGate(AppModel app, string? waitReason)
    {
        var tile = new Border
        {
            Width = 48, Height = 48, CornerRadius = new CornerRadius(12), Background = Palette.Raised, BorderBrush = Palette.Line, BorderThickness = new Thickness(1),
            Child = Ui.Image(waitReason is null ? "person.badge.shield.checkmark" : "clock", 22, Palette.Label2), HorizontalAlignment = HorizontalAlignment.Center,
        };
        var title = Ui.Text(waitReason is null ? "Sign in to share" : "You can't share yet", 17, Palette.Label, FontWeights.SemiBold);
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
        var grid = new Grid { Padding = new Thickness(Metrics.PageMargin, 0, Metrics.PageMargin, 0) };
        grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(2, GridUnitType.Star) });
        Grid.SetRow(column, 1);
        grid.Children.Add(column);
        Content = grid;
        IsTabStop = false;
    }
}
#endif
