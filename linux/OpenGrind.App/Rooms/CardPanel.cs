using System.ComponentModel;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using OpenGrind.Session;

namespace OpenGrind.App;

/// The card in the panel: read once when it opens, with its answer hidden until revealed.
public sealed class CardPanelModel : Observable
{
    public OpenGrind.Session.Card? Card { get; private set; }
    public bool IsMissing { get; private set; }

    private bool isRevealed;
    public bool IsRevealed
    {
        get => isRevealed;
        private set => Set(ref isRevealed, value);
    }

    public string Answer { get; set; } = "";

    private bool isTyping;
    public bool IsTyping
    {
        get => isTyping;
        set => Set(ref isTyping, value);
    }

    public CardPass Pass { get; private set; } = new();

    private KnewStripState? knewStrip;
    public KnewStripState? KnewStrip
    {
        get => knewStrip;
        private set => Set(ref knewStrip, value);
    }

    private CardSetEnd? ending;
    public CardSetEnd? Ending
    {
        get => ending;
        private set => Set(ref ending, value);
    }

    public bool EndingDrawn { get; set; }

    public sealed record KnewStripState(CardSetCount Count, int Id);

    public void Show(string? id, RoomsModel rooms, bool revealed = false)
    {
        IsRevealed = revealed;
        Answer = "";
        IsTyping = false;
        Help = null;
        Ending = null;
        if (id is null)
        {
            Card = null;
            IsMissing = false;
            StartPass();
            return;
        }
        Card = rooms.Card(id);
        IsMissing = Card is null;
    }

    public CardHelp? Help { get; private set; }

    public void AskForHelp(AppModel app)
    {
        if (Card is not { } card) return;
        var help = new CardHelp(card, IsRevealed, app);
        Help = help;
        app.AskForHelp(help);
    }

    public void ToggleReveal(bool pointer = false)
    {
        if (Card is null || (pointer && RowClick.IsSecond())) return;
        IsRevealed = !IsRevealed;
        if (IsRevealed) IsTyping = false;
    }

    public void Reveal()
    {
        if (Card is null || IsRevealed) return;
        IsRevealed = true;
        IsTyping = false;
    }

    public bool BareKeysAct => !IsTyping;

    public bool Mark(CardMark mark, string card, RoomsModel rooms)
    {
        if (!IsRevealed || Ending is not null || Card?.Id != card || !rooms.Mark(mark, card)) return false;
        Pass.Note(mark, card);
        return true;
    }

    public void NoteStep(CardMark mark, CardSetCount count) =>
        KnewStrip = mark == CardMark.Knew ? new KnewStripState(count, (KnewStrip?.Id ?? 0) + 1) : null;

    public void FoldStrip(int id)
    {
        if (KnewStrip?.Id == id) KnewStrip = null;
    }

    public void End(CardSetEnd end)
    {
        EndingDrawn = false;
        KnewStrip = null;
        IsRevealed = false;
        IsTyping = false;
        Ending = end;
    }

    public void StartPass()
    {
        Pass = new CardPass();
        KnewStrip = null;
        Ending = null;
    }
}

public sealed class CardTourRequest : Observable
{
    public static CardTourRequest Shared { get; } = new();

    private bool reveals;
    public bool Reveals
    {
        get => reveals;
        set => Set(ref reveals, value);
    }
}

public sealed partial class AppModel
{
    public string? CardEyebrowOf(CatalogEntry? entry, CardEyebrow eyebrow)
    {
        if (entry is null || entry.Topics.Count == 0 || Repo is not { } repo) return null;
        var topic = entry.Topics[0];
        return eyebrow == CardEyebrow.Subject ? repo.TopicGroupName(topic) : repo.TopicName(topic);
    }

    public void MarkCard(CardMark mark, CardPanelModel panel, CardSetNaming? set = null, bool pointer = false)
    {
        if (pointer && RowClick.IsSecond()) return;
        if (OpenCardID is not { } id || !panel.Mark(mark, id, Rooms)) return;
        var deck = Deck(id, openCard?.Deck);
        var ids = deck.Ids.Count > 0 ? deck.Ids : [id];
        var known = ids.Count(cid => Rooms.Marks.GetValueOrDefault(cid)?.Mark == CardMark.Knew);
        var count = new CardSetCount(known, ids.Count);
        if (deck.After(id) is { } next)
        {
            panel.NoteStep(mark, count);
            SetMemo(OpenCardKey, next);
        }
        else if (known == ids.Count)
        {
            var marksMap = Rooms.Marks.ToDictionary(kv => kv.Key, kv => kv.Value.Mark);
            panel.End(new CardSetEnd.Done(new SetDone(set?.Name, count, panel.Pass.SecondLooks(ids, marksMap), panel.Pass.FirstTime(ids), set?.Next?.Name)));
        }
        else
        {
            panel.End(new CardSetEnd.Partly(count));
        }
    }
}

/// A list and, beside it, the card opened from it. Up and Down step, Space reveals, 1 2 3 mark, Enter and Esc close.
public sealed class CardPanelSplit : UserControl
{
    private readonly AppModel app;
    private readonly ResizableSplit split;
    private readonly Border side = new() { Background = Palette.Panel };
    private readonly CardPanelModel panel = new();
    private readonly bool ruleAboveCard;
    private readonly CardEyebrow eyebrow;
    private readonly Func<CardSetNaming> cardSet;
    private readonly Action<string?>? changed;
    private bool keysEnabled = true;
    private string? shown;
    private bool built;

    public double PageWidth { get; private set; }
    public double WidthBesidePanel => app.OpenCardID is null ? 0 : PageWidth;
    public event Action? Beside;

    public CardPanelSplit(AppModel app, Control main, bool keysEnabled = true, bool ruleAboveCard = true, CardEyebrow eyebrow = CardEyebrow.Topic,
        Func<CardSetNaming>? cardSet = null, Action<string?>? changed = null)
    {
        this.app = app;
        this.keysEnabled = keysEnabled;
        this.ruleAboveCard = ruleAboveCard;
        this.eyebrow = eyebrow;
        this.cardSet = cardSet ?? (() => new CardSetNaming());
        this.changed = changed;
        split = new ResizableSplit(SidePanelWidth.CardPanel, main, side, () => app.Defaults.CardPanelWidth, width =>
        {
            app.Defaults.CardPanelWidth = width;
            if (!app.Options.IsTour) app.Defaults.Save();
        }, name: "the card", trailing: true, hairline: true);
        split.ShowsSide = false;
        Content = split;
        Focusable = false;

        SizeChanged += (_, e) =>
        {
            PageWidth = e.NewSize.Width;
            Beside?.Invoke();
        };
        KeyDown += OnKeyDown;
        AttachedToVisualTree += (_, _) =>
        {
            app.PropertyChanged += AppChanged;
            CardTourRequest.Shared.PropertyChanged += Toured;
            Sync();
        };
        DetachedFromVisualTree += (_, _) =>
        {
            app.PropertyChanged -= AppChanged;
            CardTourRequest.Shared.PropertyChanged -= Toured;
        };
    }

    public bool KeysEnabled
    {
        get => keysEnabled;
        set => keysEnabled = value;
    }

    private void AppChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(AppModel.OpenCardID)) Sync();
    }

    private void Toured(object? sender, PropertyChangedEventArgs e)
    {
        if (CardTourRequest.Shared.Reveals && !panel.IsRevealed) panel.ToggleReveal();
    }

    private void OnKeyDown(object? sender, KeyEventArgs e)
    {
        if (app.OpenCardID is null || !keysEnabled || !panel.BareKeysAct || app.ListSheet is not null || app.SearchBox is not null) return;
        if (e.KeyModifiers != KeyModifiers.None) return;
        if (TopLevel.GetTopLevel(this)?.FocusManager?.GetFocusedElement() is TextBox) return;
        switch (e.Key)
        {
            case Key.Up: app.StepCard(-1); e.Handled = true; break;
            case Key.Down: app.StepCard(1); e.Handled = true; break;
            case Key.Space: panel.ToggleReveal(); e.Handled = true; break;
            case Key.Enter or Key.Escape: app.CloseCard(); e.Handled = true; break;
            case Key.D1 or Key.NumPad1 when panel.IsRevealed: app.MarkCard(CardMark.Not, panel, cardSet()); e.Handled = true; break;
            case Key.D2 or Key.NumPad2 when panel.IsRevealed: app.MarkCard(CardMark.Partly, panel, cardSet()); e.Handled = true; break;
            case Key.D3 or Key.NumPad3 when panel.IsRevealed: app.MarkCard(CardMark.Knew, panel, cardSet()); e.Handled = true; break;
        }
    }

    private void Sync()
    {
        var open = app.OpenCardID;
        if (built && open == shown) return;
        built = true;
        var was = shown;
        shown = open;
        split.ShowsSide = open is not null;
        if (open is null)
        {
            side.Child = null;
        }
        else
        {
            if (was is null || was != open) panel.Show(open, app.Rooms);
            var column = new Grid();
            column.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
            column.RowDefinitions.Add(new RowDefinition(1, GridUnitType.Star));
            if (ruleAboveCard) column.Children.Add(Hairline.Make());
            var card = new CardPanel(app, open, panel, eyebrow, mark => app.MarkCard(mark, panel, cardSet(), pointer: true), NextSet);
            Grid.SetRow(card, 1);
            column.Children.Add(card);
            side.Child = column;
        }
        Beside?.Invoke();
        changed?.Invoke(open);
    }

    private void NextSet()
    {
        if (cardSet().Next is not { } next) return;
        panel.StartPass();
        next.Open();
    }
}

/// A Fundamentals card inside `CardPanelSplit`: header, question, reveal/answer, key points, and marks.
public sealed class CardPanel : UserControl
{
    private readonly AppModel app;
    private readonly string id;
    private readonly CardPanelModel model;
    private readonly CardEyebrow eyebrow;
    private readonly Action<CardMark> mark;
    private readonly Action nextSet;
    private readonly Grid layout = new();
    private IDisposable? foldTimer;

    public CardPanel(AppModel app, string id, CardPanelModel model, CardEyebrow eyebrow, Action<CardMark> mark, Action nextSet)
    {
        this.app = app;
        this.id = id;
        this.model = model;
        this.eyebrow = eyebrow;
        this.mark = mark;
        this.nextSet = nextSet;
        Focusable = false;
        Content = layout;
        Build();

        AttachedToVisualTree += (_, _) =>
        {
            model.PropertyChanged += Changed;
            app.Rooms.PropertyChanged += Changed;
        };
        DetachedFromVisualTree += (_, _) =>
        {
            model.PropertyChanged -= Changed;
            app.Rooms.PropertyChanged -= Changed;
            foldTimer?.Dispose();
            foldTimer = null;
        };
    }

    private void Changed(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is not (nameof(CardPanelModel.IsRevealed) or nameof(CardPanelModel.KnewStrip) or nameof(CardPanelModel.Ending)
            or nameof(RoomsModel.Marks) or nameof(RoomsModel.Problem))) return;
        Build();
    }

    private void Build()
    {
        layout.Children.Clear();
        layout.RowDefinitions.Clear();
        var entry = app.Entry(id);
        var rows = 0;
        void Row(Control element, bool fill = false)
        {
            layout.RowDefinitions.Add(new RowDefinition(fill ? new GridLength(1, GridUnitType.Star) : GridLength.Auto));
            Grid.SetRow(element, rows++);
            layout.Children.Add(element);
        }

        Row(TopBar());
        Row(Hairline.Make());

        if (model.IsMissing)
        {
            Row(new EmptyNote("questionmark.square.dashed", "This card isn't here", "It may have been renamed or removed since this page was opened.")
            {
                Margin = new Thickness(0, 40, 0, 0),
                VerticalAlignment = VerticalAlignment.Top,
            }, fill: true);
            return;
        }
        if (model.Ending is { } ending)
        {
            var title = ending is CardSetEnd.Done done ? $"All {done.Card.Count.Total} known" : "End of this set";
            var sub = ending is CardSetEnd.Done d ? d.Card.Count.Line : ((CardSetEnd.Partly)ending).Count.Line;
            var close = new OpenGrindButton(OpenGrindButton.Words("Close"), OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small);
            close.Click += (_, _) => app.CloseCard();
            var col = Ui.Column(10, Ui.Text(title, 18, Palette.Label, FontWeight.Bold), Ui.Text(sub, 13.5, Palette.Label2), close);
            col.Margin = new Thickness(20, 32, 20, 20);
            col.HorizontalAlignment = HorizontalAlignment.Left;
            if (ending is CardSetEnd.Done { Card.Next: not null })
            {
                var next = new OpenGrindButton(OpenGrindButton.Words("Next set", OpenGrindButton.Kind.Primary, OpenGrindButton.Size.Small), OpenGrindButton.Kind.Primary, OpenGrindButton.Size.Small);
                next.Click += (_, _) => nextSet();
                col.Children.Add(next);
            }
            Row(col, fill: true);
            return;
        }
        if (model.Card is not { } card || card.Id != id)
        {
            layout.RowDefinitions.Add(new RowDefinition(1, GridUnitType.Star));
            return;
        }

        if (model.KnewStrip is { } strip)
        {
            var stripBar = new Border
            {
                Background = Palette.PositiveFill,
                Padding = new Thickness(16, 8, 16, 8),
                Child = Ui.Row(8, Ui.Text("Knew it", 12.5, Palette.Positive, FontWeight.SemiBold), Ui.Text(strip.Count.Line, 12.5, Palette.Label2)),
            };
            Row(stripBar);
            foldTimer?.Dispose();
            var stripId = strip.Id;
            foldTimer = DispatcherTimer.RunOnce(() => model.FoldStrip(stripId), TimeSpan.FromSeconds(3));
        }

        var body = new StackPanel { Spacing = 14, Margin = new Thickness(16) };
        if (app.CardEyebrowOf(entry, eyebrow) is { } label) body.Children.Add(new SectionLabel(label));
        body.Children.Add(new CardTextView(card.Statement, 20, FontWeight.Bold, spacing: 8, lineSpacing: 2, tracking: -0.4));
        if (model.IsRevealed)
        {
            if (model.Answer.Length > 0)
            {
                var mine = Ui.Text(model.Answer, 13.5, Palette.Label2);
                mine.TextWrapping = TextWrapping.Wrap;
                var box = new Border
                {
                    Padding = new Thickness(10),
                    Background = Palette.Sunken,
                    BorderBrush = Palette.Line2,
                    BorderThickness = new Thickness(1),
                    CornerRadius = new CornerRadius(8),
                    Child = mine,
                };
                body.Children.Add(Ui.Column(6, new SectionLabel("Your answer"), box, new SectionLabel("The answer") { Margin = new Thickness(0, 6, 0, 0) }));
            }
            body.Children.Add(new CardTextView(card.Answer));
            body.Children.Add(new CardKeyPoints(card.Points));
        }
        else
        {
            var hint = Ui.Text("Answer it in your own words first, out loud or in your head. Then reveal and check.", 13, Palette.Label3);
            hint.TextWrapping = TextWrapping.Wrap;
            body.Children.Add(hint);
            var field = new PromptedField("Your answer", "Or type it here, then reveal to compare (Ctrl+Enter). It isn't saved.");
            field.Box.Text = model.Answer;
            field.Box.AcceptsReturn = true;
            field.Box.TextWrapping = TextWrapping.Wrap;
            field.Box.MinHeight = 52;
            field.Box.TextChanged += (_, _) => model.Answer = field.Box.Text ?? "";
            field.Box.GotFocus += (_, _) => model.IsTyping = true;
            field.Box.LostFocus += (_, _) => model.IsTyping = false;
            field.Box.KeyDown += (_, e) =>
            {
                if (e.Key == Key.Enter && e.KeyModifiers.HasFlag(KeyModifiers.Control))
                {
                    model.Reveal();
                    e.Handled = true;
                }
            };
            body.Children.Add(field);
        }

        Row(new ScrollViewer
        {
            Content = body,
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
        }, fill: true);

        if (app.Rooms.Problem is { } problem)
            Row(new NoticeBar(NoticeBar.ToneKind.Warning, problem) { Margin = new Thickness(16, 8, 16, 8) });

        Row(Hairline.Make());
        Row(Footer(card));
    }

    private Control TopBar()
    {
        var bar = new Grid { Height = 44, Margin = new Thickness(12, 0, 12, 0) };
        bar.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        bar.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        bar.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));

        var prev = new IconButton("chevron.up", "Previous card", () => app.StepCard(-1), help: "Previous card (Up)");
        var next = new IconButton("chevron.down", "Next card", () => app.StepCard(1), help: "Next card (Down)");
        var close = new IconButton("xmark", "Close", app.CloseCard, help: "Close (Esc)");
        var nav = Ui.Row(4, prev, next);
        bar.Children.Add(nav);
        Grid.SetColumn(close, 2);
        bar.Children.Add(close);
        CaptionArea.KeepClear(bar);
        return bar;
    }

    private Control Footer(OpenGrind.Session.Card card)
    {
        if (model.IsRevealed)
        {
            var line = new Grid { ColumnSpacing = 8, MinHeight = 28 };
            line.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
            line.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
            var asks = Ui.Text("How well did you know it?", 12.5, Palette.Label3);
            asks.VerticalAlignment = VerticalAlignment.Center;
            line.Children.Add(asks);
            var ask = new AskTeacherButton(() => model.AskForHelp(app), app.OffersHelp(card.Id), OpenGrindButton.Size.Small);
            Grid.SetColumn(ask, 1);
            line.Children.Add(ask);
            var marks = new CardMarkRow(app.Rooms.Marks.GetValueOrDefault(card.Id)?.Mark, mark);
            return new Border { Padding = new Thickness(16, 12, 16, 16), Child = Ui.Column(10, line, marks) };
        }
        var row = new Grid { ColumnSpacing = 8, MinHeight = 36 };
        row.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        var reveal = new OpenGrindButton(OpenGrindButton.Label("eye", "Reveal the answer", OpenGrindButton.Kind.Primary, OpenGrindButton.Size.Medium),
            OpenGrindButton.Kind.Primary, OpenGrindButton.Size.Medium) { HorizontalAlignment = HorizontalAlignment.Left };
        reveal.Click += (_, _) => model.ToggleReveal(pointer: true);
        row.Children.Add(Ui.Row(10, reveal, new KeyHint("Space") { VerticalAlignment = VerticalAlignment.Center }));
        var askSam = new AskTeacherButton(() => model.AskForHelp(app), app.OffersHelp(card.Id));
        Grid.SetColumn(askSam, 1);
        row.Children.Add(askSam);
        return new Border { Padding = new Thickness(16), Child = row };
    }
}

/// Knew it, Partly, Didn't know, filling the row. The one chosen last time is ringed.
public sealed class CardMarkRow : UserControl
{
    public CardMarkRow(CardMark? last, Action<CardMark> mark, bool showsKeys = true)
    {
        var row = new Grid { ColumnSpacing = 8 };
        var all = Enum.GetValues<CardMark>();
        for (var i = 0; i < all.Length; i++)
        {
            var choice = all[i];
            var ink = RoomStateInk.Of(choice);
            row.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
            var words = Ui.Text(choice.Title, 13, ink, FontWeight.SemiBold);
            words.MaxLines = 1;
            var label = Ui.Row(6, words);
            if (showsKeys) label.Children.Add(new KeyHint((i + 1).ToString(), KeyHint.StyleKind.Plain, Palette.Faded(ink, 0.7)));
            label.HorizontalAlignment = HorizontalAlignment.Center;
            label.VerticalAlignment = VerticalAlignment.Center;
            var face = new Border
            {
                Height = 36,
                CornerRadius = new CornerRadius(9),
                Background = RoomStateInk.Fill(choice),
                BorderBrush = last == choice ? Palette.Faded(ink, 0.55) : null,
                BorderThickness = new Thickness(last == choice ? 1.5 : 0),
                Child = label,
            };
            var button = new PlainButton
            {
                Content = face,
                HorizontalAlignment = HorizontalAlignment.Stretch,
                HorizontalContentAlignment = HorizontalAlignment.Stretch,
            };
            button.Click += (_, _) => mark(choice);
            var keyed = showsKeys ? $"{choice.Title} ({i + 1})" : choice.Title;
            button.Help(last == choice ? $"{keyed}, as last time" : keyed);
            AutomationProperties.SetName(button, choice.Title);
            Grid.SetColumn(button, i);
            row.Children.Add(button);
        }
        Content = row;
        Focusable = false;
    }
}

/// A card's key points, under its answer.
public sealed class CardKeyPoints : UserControl
{
    public CardKeyPoints(List<string> points)
    {
        Focusable = false;
        if (points.Count == 0) return;
        var column = new StackPanel { Spacing = 8, Margin = new Thickness(0, 4, 0, 0) };
        column.Children.Add(new SectionLabel("Key points"));
        foreach (var point in points)
        {
            var row = new Grid { ColumnSpacing = 8 };
            row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
            row.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
            var dot = new Avalonia.Controls.Shapes.Ellipse { Width = 4, Height = 4, Fill = Palette.Label3, VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(0, 8, 0, 0) };
            var words = new SelectableTextBlock { TextWrapping = TextWrapping.Wrap, Foreground = Palette.Label2 };
            Font.Ui(words, 13.5);
            foreach (var inline in InlineMarkdown.Runs(point.StartsWith("- ", StringComparison.Ordinal) ? point[2..] : point))
                words.Inlines?.Add(inline);
            Grid.SetColumn(words, 1);
            row.Children.Add(dot);
            row.Children.Add(words);
            column.Children.Add(row);
        }
        Content = column;
    }
}

/// A row's background where a card can be open beside the list: the open row is lit, and while any card is open it is the only one.
public static class CardRowLight
{
    public static IBrush? Tint(AppModel app, string id, bool isUpNext, IBrush? hover)
    {
        var open = app.OpenCardID;
        return open == id || (isUpNext && open is null) ? Palette.AccentTint : hover;
    }
}

/// What sits above a list's rows in a `CardPanelSplit`. It stays as tall as it is with the panel shut, so opening a card moves no row under the pointer.
public sealed class KeepsHeightBesidePanel : Panel
{
    public double Page { get; set; }

    public Control? Child
    {
        get => Children.Count > 0 ? Children[0] : null;
        set
        {
            Children.Clear();
            if (value is not null) Children.Add(value);
        }
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        if (Child is not { } view) return new Size(0, 0);
        view.Measure(availableSize);
        var size = view.DesiredSize;
        if (Page > 0 && Page > availableSize.Width)
        {
            view.Measure(new Size(Page, availableSize.Height));
            var height = view.DesiredSize.Height;
            view.Measure(availableSize);
            return new Size(size.Width, height);
        }
        return size;
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        Child?.Arrange(new Rect(0, 0, finalSize.Width, finalSize.Height));
        return finalSize;
    }
}

