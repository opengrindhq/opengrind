using OpenGrind.Session;
#if !OG_PURE
using System.ComponentModel;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Documents;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Windows.Foundation;
using Windows.System;
#endif

namespace OpenGrind.App;

/// The card in the panel: read once when it opens, with its answer hidden until revealed.
public sealed class CardPanelModel : Observable
{
    public OpenGrind.Session.Card? Card { get; private set; }
    /// The card asked for isn't in the catalog.
    public bool IsMissing { get; private set; }
    private bool isRevealed;
    public bool IsRevealed
    {
        get => isRevealed;
        private set => Set(ref isRevealed, value);
    }

    /// What the person typed as their own answer before revealing, to compare with the real one. Kept while this card is open and never
    /// saved: another card, or leaving, forgets it.
    public string Answer { get; set; } = "";

    private bool isTyping;
    /// The answer box has the keyboard.
    public bool IsTyping
    {
        get => isTyping;
        set => Set(ref isTyping, value);
    }

    /// The marks given since the panel opened on this set, for the set's card at its end.
    public CardPass Pass { get; private set; } = new();

    private KnewStripState? knewStrip;
    /// "Knew it · 8 of 20 known in this set" over the next card, for a moment after Knew it. Partly and Didn't know show none.
    public KnewStripState? KnewStrip
    {
        get => knewStrip;
        private set => Set(ref knewStrip, value);
    }

    private CardSetEnd? ending;
    /// The set's last card was marked: its card when every card is known, else the plain count, in place of the card.
    public CardSetEnd? Ending
    {
        get => ending;
        private set => Set(ref ending, value);
    }

    /// The set's card has drawn its moment, so coming back to it doesn't play it again.
    public bool EndingDrawn { get; set; }

    /// The strip's count, and which Knew it it is for, so a later one starts its own few seconds.
    public sealed record KnewStripState(CardSetCount Count, int Id);

    /// `revealed`: the card comes back from a help room where its answer was revealed. With no card the panel has closed, and the pass through
    /// its set ends.
    public void Show(string? id, RoomsModel rooms, bool revealed = false)
    {
        IsRevealed = revealed;
        Answer = "";
        IsTyping = false;
#if !OG_PURE
        Help = null;
#endif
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

    /// Reveal and the marks share a spot, so the second click of a double-click would land on what the first put there. `pointer` is a click
    /// on Reveal; Space isn't one.
    public void ToggleReveal(bool pointer = false)
    {
        if (Card is null || (pointer && RowClick.IsSecond())) return;
        IsRevealed = !IsRevealed;
        if (IsRevealed) IsTyping = false;
    }

    /// Ctrl+Enter: shows the answer, from the answer box or anywhere else. It only ever shows, so pressing it again leaves the answer up.
    public void Reveal()
    {
        if (Card is null || IsRevealed) return;
        IsRevealed = true;
        IsTyping = false;
    }

    /// Whether the bare keys (arrows, Space, Enter, Esc, and 1 2 3 for the marks) do anything. While an answer is being typed they are
    /// letters, not commands.
    public bool BareKeysAct => !IsTyping;

    /// A mark needs the answer seen, and a set that has ended takes none. True when it was saved; the pass notes it.
    public bool Mark(CardMark mark, string card, RoomsModel rooms)
    {
        if (!IsRevealed || Ending is not null || Card?.Id != card || !rooms.Mark(mark, card)) return false;
        Pass.Note(mark, card);
        return true;
    }

    /// After a mark with a card still to come: Knew it puts up the set's count, anything else takes it down.
    public void NoteStep(CardMark mark, CardSetCount count) =>
        KnewStrip = mark == CardMark.Knew ? new KnewStripState(count, (KnewStrip?.Id ?? 0) + 1) : null;

    /// The strip folds away. `id` is the one that asked, so an older one's few seconds don't take down a newer strip.
    public void FoldStrip(int id)
    {
        if (KnewStrip?.Id == id) KnewStrip = null;
    }

    /// The set's last card was marked. The answer hides, so no mark key acts on it again.
    public void End(CardSetEnd end)
    {
        EndingDrawn = false;
        KnewStrip = null;
        IsRevealed = false;
        IsTyping = false;
        Ending = end;
    }

    /// A new pass: the panel closed, or the next set opened.
    public void StartPass()
    {
        Pass = new CardPass();
        KnewStrip = null;
        Ending = null;
    }

#if !OG_PURE
    /// Help on the open card, made when Ask Sam is pressed and kept while its sheet is up.
    public CardHelp? Help { get; private set; }

    /// Ask Sam on the open card: help joins it with the answer as the panel shows it.
    public void AskForHelp(AppModel app)
    {
        if (Card is not { } card) return;
        var help = new CardHelp(card, IsRevealed, app);
        Help = help;
        app.AskForHelp(help);
    }
#endif
}

/// What the set a card panel steps through is called where it was opened, and the set after it, for the set's card. A list's name comes from its
/// deck; Explore names its subject.
public sealed record CardSetNaming(string? Name = null, CardNextSet? Next = null);

/// The set after this one, and how to open it.
public sealed record CardNextSet(string Name, Action Open);

/// What heads an open card.
public enum CardEyebrow
{
    /// Its subject, as Explore's column of subjects names it, so the panel is tied to the row lit there. Explore shows the sub-topic nowhere else.
    Subject,
    /// Its sub-topic. A list's own title already says the subject, and the list doesn't say the sub-topic.
    Topic,
}

#if !OG_PURE
public sealed partial class AppModel
{
    /// The name that heads a card, or null when the catalog doesn't name it: a raw id is never shown.
    public string? CardEyebrowOf(CatalogEntry? entry, CardEyebrow eyebrow)
    {
        if (entry is null || entry.Topics.Count == 0 || Repo is not { } repo) return null;
        var topic = entry.Topics[0];
        return eyebrow == CardEyebrow.Subject ? repo.TopicGroupName(topic) : repo.TopicName(topic);
    }
}

/// A list and, beside it, the card opened from it. The list stays where it is. Opens with no animation: moving the column frame by frame would
/// lay the table out again on every one. Up and Down step, Space shows or hides the answer, 1 2 3 mark, Enter and Esc close.
public sealed partial class CardPanelSplit : UserControl
{
    private readonly AppModel app;
    private readonly ResizableSplit split;
    private readonly Border side = new() { Background = Palette.Panel };
    /// Holds the open card. One for as long as the page is, so the keyboard has somewhere to stay while the card's controls are made anew.
    private readonly UserControl place = new() { IsTabStop = false };
    private readonly SheetKeyboard keyboard;
    /// What the list shows a card by, which has the keyboard once the card is closed.
    private readonly Func<string, Control?>? rowOf;
    private readonly CardPanelModel panel = new();
    private readonly bool ruleAboveCard;
    private readonly CardEyebrow eyebrow;
    /// The set's name and the next set, asked for when a set ends.
    private readonly Func<CardSetNaming> cardSet;
    private readonly Action<string?>? changed;
    private readonly List<KeyboardAccelerator> keys = [];
    private bool keysEnabled = true;
    private bool flagSheetUp;
    private string? shown;
    private bool built;

    /// The whole page's width, and the card's while one is open.
    public double PageWidth { get; private set; }

    /// The page's width when a card is open; 0 with none.
    public double WidthBesidePanel => app.OpenCardID is null ? 0 : PageWidth;

    /// Raised when the page changes size or a card opens or closes, for the rows that lay out by it.
    public event Action? Beside;

    /// `keysEnabled` is off while a field on the page has the keyboard: the bare keys are for typing. `ruleAboveCard` is a rule across the top of the
    /// card; off where the panel starts at the page's own top, with nothing above it to rule off. `changed` is told which card is open, when the page
    /// comes up and whenever that changes. `rowOf` is what the list shows a card by: its row, or a table that is one control.
    public CardPanelSplit(AppModel app, UIElement main, bool keysEnabled = true, bool ruleAboveCard = true, CardEyebrow eyebrow = CardEyebrow.Topic,
        Func<CardSetNaming>? cardSet = null, Action<string?>? changed = null, Func<string, Control?>? rowOf = null)
    {
        this.app = app;
        this.keysEnabled = keysEnabled;
        this.ruleAboveCard = ruleAboveCard;
        this.eyebrow = eyebrow;
        this.cardSet = cardSet ?? (() => new CardSetNaming());
        this.changed = changed;
        this.rowOf = rowOf;
        keyboard = new SheetKeyboard(place, rests: true);
        side.Child = place;
        split = new ResizableSplit(SidePanelWidth.CardPanel, main, side, () => app.Defaults.CardPanelWidth, width =>
        {
            app.Defaults.CardPanelWidth = width;
            if (!app.Options.IsTour) app.Defaults.Save();
        }, name: "the card", trailing: true, hairline: true);
        split.ShowsSide = false;
        Content = split;
        IsTabStop = false;
        // It is one only while the page itself has the keyboard (`GiveToList`).
        LostFocus += (_, _) => { if (!ReferenceEquals(Focused, this)) IsTabStop = false; };
        KeyboardAcceleratorPlacementMode = KeyboardAcceleratorPlacementMode.Hidden;
        SizeChanged += (_, e) =>
        {
            PageWidth = e.NewSize.Width;
            Beside?.Invoke();
        };
        Loaded += (_, _) =>
        {
            app.PropertyChanged += AppChanged;
            panel.PropertyChanged += PanelChanged;
            CardTourRequest.Shared.PropertyChanged += Toured;
            Sync();
        };
        Unloaded += (_, _) =>
        {
            app.PropertyChanged -= AppChanged;
            panel.PropertyChanged -= PanelChanged;
            CardTourRequest.Shared.PropertyChanged -= Toured;
            SetKeys(false, false);
        };
    }

    /// Off while a field on the page has the keyboard.
    public bool KeysEnabled
    {
        get => keysEnabled;
        set
        {
            if (keysEnabled == value) return;
            keysEnabled = value;
            UpdateKeys();
        }
    }

    private void AppChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(AppModel.OpenCardID))
        {
            try { Sync(); }
            catch (Exception error) { Log.Error($"card split: {error}"); throw; }
        }
        else if (e.PropertyName is nameof(AppModel.ListSheet) or nameof(AppModel.SearchBox)) UpdateKeys();
    }

    private void PanelChanged(object? sender, PropertyChangedEventArgs e) => UpdateKeys();

    private void Toured(object? sender, PropertyChangedEventArgs e)
    {
        if (CardTourRequest.Shared.Reveals && !panel.IsRevealed) panel.ToggleReveal();
    }

    /// The card on screen, shown in the panel.
    private void Sync()
    {
        var open = app.OpenCardID;
        if (built && open == shown) return;
        built = true;
        var was = shown;
        shown = open;
        if (open is null)
        {
            // Before the card goes: with it the keyboard would go to the first control of the page, Explore's search field.
            // The page itself has it when the card came from the search box (`LibraryScreen.GiveKeyboardToPage`).
            if (was is not null && (keyboard.HasIt || Focused is PageKeyboard)) GiveToList(was);
            place.Content = null;
            split.ShowsSide = false;
        }
        else
        {
            split.ShowsSide = true;
            if (was is null || was != open) panel.Show(open, app.Rooms);
            var column = new Grid();
            column.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            column.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            if (ruleAboveCard) column.Children.Add(Hairline.Make());
            var card = new CardPanel(app, open, panel, eyebrow, ruleAboveCard, up => { flagSheetUp = up; UpdateKeys(); },
                mark => app.MarkCard(mark, panel, cardSet(), pointer: true), NextSet, keyboard.Redraw);
            Grid.SetRow(card, 1);
            column.Children.Add(card);
            keyboard.Redraw(() => place.Content = column);
            AutomationProperties.SetName(place, app.Entry(open)?.Title ?? "Card");
            // A row or Random, just pressed, would answer Space and Enter itself: the card's keys are the panel's.
            if (!keyboard.HasIt && ButtonOfPageHasIt()) keyboard.Take();
        }
        UpdateKeys();
        Beside?.Invoke();
        changed?.Invoke(open);
    }

    private DependencyObject? Focused => XamlRoot is { } root ? FocusManager.GetFocusedElement(root) as DependencyObject : null;

    private bool ButtonOfPageHasIt()
    {
        if (Focused is not ButtonBase button) return false;
        for (DependencyObject? at = button; at is not null; at = VisualTreeHelper.GetParent(at)) if (ReferenceEquals(at, this)) return true;
        return false;
    }

    /// The closed card's row has the keyboard, or with no row on screen the page itself, where a key does nothing.
    private void GiveToList(string card)
    {
        if (rowOf?.Invoke(card) is { IsLoaded: true } row && row.Focus(FocusState.Programmatic)) return;
        IsTabStop = true;
        Focus(FocusState.Programmatic);
    }

    /// The set's card's Next set: a new pass, on the next set's first card not yet known.
    private void NextSet()
    {
        if (cardSet().Next is not { } next) return;
        panel.StartPass();
        next.Open();
    }

    private void UpdateKeys() =>
        SetKeys(app.OpenCardID is not null && keysEnabled && panel.BareKeysAct && !flagSheetUp && app.ListSheet is null && app.SearchBox is null, panel.IsRevealed);

    private bool TypingOrMenu() =>
        XamlRoot is { } root
        && (Microsoft.UI.Xaml.Input.FocusManager.GetFocusedElement(root) is TextBox or PasswordBox or RichEditBox or AutoSuggestBox or ComboBox
            || Microsoft.UI.Xaml.Media.VisualTreeHelper.GetOpenPopupsForXamlRoot(root).Any(p => p.Child is not ToolTip));

    /// The bare keys. They run before the first responder sees the key.
    private void SetKeys(bool on, bool marks)
    {
        foreach (var key in keys) KeyboardAccelerators.Remove(key);
        keys.Clear();
        if (!on) return;
        void Add(VirtualKey key, Action action)
        {
            var accelerator = new KeyboardAccelerator { Key = key, Modifiers = VirtualKeyModifiers.None };
            accelerator.Invoked += (_, e) =>
            {
                // Away from the pointer and the tree: a field with the keyboard, or a menu open, keeps its keys.
                if (TypingOrMenu()) return;
                e.Handled = true;
                action();
            };
            KeyboardAccelerators.Add(accelerator);
            keys.Add(accelerator);
        }
        Add(VirtualKey.Up, () => app.StepCard(-1));
        Add(VirtualKey.Down, () => app.StepCard(1));
        Add(VirtualKey.Space, () => panel.ToggleReveal());
        Add(VirtualKey.Enter, app.CloseCard);
        Add(VirtualKey.Escape, app.CloseCard);
        if (!marks) return;
        var all = Enum.GetValues<CardMark>();
        for (var i = 0; i < all.Length; i++)
        {
            var mark = all[i];
            Add((VirtualKey)((int)VirtualKey.Number1 + i), () => app.MarkCard(mark, panel, cardSet()));
            Add((VirtualKey)((int)VirtualKey.NumberPad1 + i), () => app.MarkCard(mark, panel, cardSet()));
        }
    }
}

/// A card: where it is in the list, Flag and Add to list, the question, and once revealed the answer. Reveal and the marks sit below the text in a
/// fixed place, so a long answer never pushes them off the window.
public sealed partial class CardPanel : UserControl
{
    private readonly AppModel app;
    private readonly string id;
    private readonly CardPanelModel model;
    private readonly CardEyebrow eyebrow;
    private readonly Action<bool> flagSheet;
    private readonly Action<CardMark> mark;
    /// The set's card's Next set.
    private readonly Action nextSet;
    /// Draws the card again with the keyboard kept in the panel.
    private readonly Action<Action> redraw;
    private KnewStripView? shownStrip;
    private SolveGlow? shownGlow;
    private readonly Grid layout = new();
    private Border askedHost = new();
    private AskedAtRead? askedAt;
    private int foldingStrip;
    private int animatedStrip;

    public CardPanel(AppModel app, string id, CardPanelModel model, CardEyebrow eyebrow, bool ruleAboveCard, Action<bool> flagSheet, Action<CardMark> mark, Action nextSet,
        Action<Action> redraw)
    {
        this.app = app;
        this.id = id;
        this.model = model;
        this.eyebrow = eyebrow;
        this.flagSheet = flagSheet;
        this.mark = mark;
        this.nextSet = nextSet;
        this.redraw = redraw;
        IsTabStop = false;
        Content = layout;
        Build();
        Loaded += async (_, _) =>
        {
            model.PropertyChanged += Changed;
            app.Rooms.PropertyChanged += Changed;
            var read = await app.AskedAt(id);
            if (app.OpenCardID == id)
            {
                askedAt = read;
                askedHost.Child = new AskedAtSection(app, id, read, AskedAtSection.Place.Card) { Margin = new Thickness(0, 4, 0, 0) };
            }
        };
        Unloaded += (_, _) =>
        {
            model.PropertyChanged -= Changed;
            app.Rooms.PropertyChanged -= Changed;
        };
    }

    private void Changed(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is not (nameof(CardPanelModel.IsRevealed) or nameof(CardPanelModel.KnewStrip) or nameof(CardPanelModel.Ending)
            or nameof(RoomsModel.Marks) or nameof(RoomsModel.Problem))) return;
        // The strip folding away leaves the rest as it is: an answer may be being typed under it.
        if (e.PropertyName == nameof(CardPanelModel.KnewStrip) && model.KnewStrip is null)
        {
            if (shownStrip is { } strip) strip.Visibility = Visibility.Collapsed;
            if (shownGlow is { } glow) glow.Visibility = Visibility.Collapsed;
            return;
        }
        try { redraw(Build); }
        catch (Exception error) { Log.Error($"card panel: {error}"); throw; }
    }

    private void Build()
    {
        layout.Children.Clear();
        layout.RowDefinitions.Clear();
        shownStrip = null;
        shownGlow = null;
        var entry = app.Entry(id);
        var subject = app.FlagSubject(id);
        var rows = 0;
        void Row(FrameworkElement element, bool fill = false)
        {
            layout.RowDefinitions.Add(new RowDefinition { Height = fill ? new GridLength(1, GridUnitType.Star) : GridLength.Auto });
            Grid.SetRow(element, rows++);
            layout.Children.Add(element);
        }
        var top = new Grid();
        if (Glow() is { } glow)
        {
            top.Children.Add(glow);
            if (model.KnewStrip is not null) shownGlow = glow;
        }
        top.Children.Add(new CardPanelTopRow(app, id, subject, flagSheet));
        Row(top);
        Row(Hairline.Make());
        if (model.IsMissing)
        {
            var note = new EmptyNote("questionmark.square.dashed", "This card isn't here", "It may have been renamed or removed since this page was opened.") { Margin = new Thickness(0, 40, 0, 0), VerticalAlignment = VerticalAlignment.Top };
            Row(note, fill: true);
        }
        else if (model.Ending is { } ending)
        {
            var animates = Motion.Enabled && !model.EndingDrawn;
            model.EndingDrawn = true;
            Row(new ScrollViewer
            {
                Content = new CardSetEndView(ending, animates, nextSet, app.CloseCard), VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled, HorizontalScrollMode = ScrollMode.Disabled,
            }, fill: true);
        }
        else if (model.Card is { } card && card.Id == id)
        {
            if (model.KnewStrip is { } strip)
            {
                shownStrip = new KnewStripView(strip.Count, Motion.Enabled && animatedStrip != strip.Id);
                Row(shownStrip);
                animatedStrip = strip.Id;
                FoldLater(strip.Id);
            }
            Row(new ScrollViewer
            {
                Content = Question(card, entry, subject), VerticalScrollBarVisibility = ScrollBarVisibility.Auto, HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
                HorizontalScrollMode = ScrollMode.Disabled,
            }, fill: true);
            if (app.Rooms.Problem is { } problem)
                Row(new NoticeBar(NoticeBar.ToneKind.Warning, problem) { Margin = new Thickness(16, 8, 16, 8) });
            Row(Hairline.Make());
            Row(Footer(card));
        }
        else
        {
            layout.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        }
    }

    /// The top row's soft green while a moment shows: the strip after Knew it, or the set's card.
    private SolveGlow? Glow()
    {
        if (model.KnewStrip is { } strip) return new SolveGlow(Motion.Enabled && animatedStrip != strip.Id);
        if (model.Ending is CardSetEnd.Done) return new SolveGlow(Motion.Enabled && !model.EndingDrawn);
        return null;
    }

    /// The strip folds away after about three seconds.
    private async void FoldLater(int strip)
    {
        if (foldingStrip == strip) return;
        foldingStrip = strip;
        await Task.Delay(TimeSpan.FromSeconds(3));
        model.FoldStrip(strip);
    }

    // The question

    private StackPanel Question(OpenGrind.Session.Card card, CatalogEntry? entry, QuestionFlagSubject? subject)
    {
        var column = new StackPanel { Spacing = 14, Padding = new Thickness(16) };
        if (app.CardEyebrowOf(entry, eyebrow) is { } name)
        {
            var label = new SectionLabel(name);
            column.Children.Add(label);
        }
        column.Children.Add(new CardTextView(card.Statement, 20, FontWeights.Bold, spacing: 8, lineSpacing: 2, tracking: -0.4));
        if (subject is not null && QuestionFlagLine.Make(app, subject) is { } line) column.Children.Add(line);
        if (model.IsRevealed)
        {
            // The person's own words stay above the real answer, to compare with it.
            if (model.Answer.Length > 0)
            {
                var mine = Ui.Text(model.Answer, 13.5, Palette.Label2);
                mine.TextWrapping = TextWrapping.Wrap;
                mine.IsTextSelectionEnabled = true;
                var box = new Border
                {
                    Padding = new Thickness(10), Background = Palette.Sunken, BorderBrush = Palette.Line2, BorderThickness = new Thickness(1),
                    CornerRadius = new CornerRadius(8), Child = mine, HorizontalAlignment = HorizontalAlignment.Stretch,
                };
                var real = new SectionLabel("The answer") { Margin = new Thickness(0, 6, 0, 0) };
                column.Children.Add(Ui.Column(6, new SectionLabel("Your answer"), box, real));
            }
            column.Children.Add(new CardTextView(card.Answer));
            column.Children.Add(new CardKeyPoints(card.Points));
        }
        else
        {
            var hint = Ui.Text("Answer it in your own words first, out loud or in your head. Then reveal and check.", 13, Palette.Label3);
            hint.TextWrapping = TextWrapping.Wrap;
            var words = Ui.Column(6, hint);
            if (app.Rooms.Marks.GetValueOrDefault(card.Id) is { } last) words.Children.Add(CardLastMark.Make(last));
            column.Children.Add(words);
            // Typing it is optional: it comes up beside the real answer once revealed, and is not kept.
            var field = new PromptedField("Your answer", "Or type it here, then reveal to compare (Ctrl+Enter). It isn't saved.");
            field.Box.Text = model.Answer;
            field.Box.AcceptsReturn = true;
            field.Box.TextWrapping = TextWrapping.Wrap;
            field.Box.Margin = new Thickness(0, 6, 0, 6);
            field.Box.MinHeight = 17 * 3;
            field.Box.VerticalAlignment = VerticalAlignment.Top;
            field.Box.TextChanged += (_, _) => model.Answer = field.Box.Text;
            // A box of several lines keeps Enter, whatever is held with it, from the button's accelerator: the key is taken before the box has it.
            field.Box.PreviewKeyDown += (_, e) =>
            {
                if (!PageKeys.IsCtrlEnter(e)) return;
                e.Handled = true;
                if (!e.KeyStatus.WasKeyDown) model.Reveal();
            };
            field.Box.GotFocus += (_, _) => model.IsTyping = true;
            field.Box.LostFocus += (_, _) => model.IsTyping = false;
            column.Children.Add(field);
        }
        askedHost = new Border { Child = askedAt?.Question == id ? new AskedAtSection(app, id, askedAt, AskedAtSection.Place.Card) { Margin = new Thickness(0, 4, 0, 0) } : null };
        column.Children.Add(askedHost);
        return column;
    }

    // Footer

    /// Reveal the answer before, with Ask Sam at the row's end; after, the three marks across the whole row under a line that asks how it
    /// went, with Ask Sam at that line's end.
    private FrameworkElement Footer(OpenGrind.Session.Card card)
    {
        FrameworkElement content;
        if (model.IsRevealed)
        {
            var line = new Grid { ColumnSpacing = 8, MinHeight = 28 };
            line.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            line.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            var asks = Ui.Text("How well did you know it?", 12.5, Palette.Label3);
            asks.VerticalAlignment = VerticalAlignment.Center;
            line.Children.Add(asks);
            var ask = new AskTeacherButton(() => model.AskForHelp(app), app.OffersHelp(card.Id), OpenGrindButton.Size.Small);
            Grid.SetColumn(ask, 1);
            line.Children.Add(ask);
            var marks = new CardMarkRow(app.Rooms.Marks.GetValueOrDefault(card.Id)?.Mark, mark);
            content = Ui.Column(10, line, marks);
            return new Border { Padding = new Thickness(16, 12, 16, 16), Child = content };
        }
        var row = new Grid { ColumnSpacing = 8, MinHeight = 36 };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        row.Children.Add(new RevealRow(() => model.ToggleReveal(pointer: true), onCommandReturn: model.Reveal));
        var askSam = new AskTeacherButton(() => model.AskForHelp(app), app.OffersHelp(card.Id));
        Grid.SetColumn(askSam, 1);
        row.Children.Add(askSam);
        return new Border { Padding = new Thickness(16), Child = row };
    }
}

/// "Knew it · 8 of 20 known in this set" over the next card, with the set's bar. It sits above the card's text, so Reveal stays where it is.
public sealed partial class KnewStripView : UserControl
{
    public KnewStripView(CardSetCount count, bool animates)
    {
        var knew = Ui.Text("Knew it", 12.5, Palette.Label, FontWeights.SemiBold);
        knew.VerticalAlignment = VerticalAlignment.Center;
        var line = Ui.Text(count.Line, 12.5, Palette.Label2);
        line.MaxLines = 1;
        line.VerticalAlignment = VerticalAlignment.Center;
        var head = Ui.Row(8, new DrawnCheck(animates, 16) { VerticalAlignment = VerticalAlignment.Center }, knew, line);
        var box = new Border
        {
            Padding = new Thickness(12, 9, 12, 10), CornerRadius = new CornerRadius(10), Background = Palette.Panel,
            BorderBrush = Palette.Faded(Palette.Positive, 0.2), BorderThickness = new Thickness(1), Child = Ui.Column(7, head, new MomentBar(count.Fraction)),
        };
        Content = new Border { Padding = new Thickness(12, 8, 12, 0), Child = box };
        IsTabStop = false;
        AutomationProperties.SetName(this, $"Knew it, {count.Line}");
        if (animates) Motion.AppearOnce(box, TimeSpan.Zero, TimeSpan.FromMilliseconds(250), rise: -4);
    }
}

/// Where the card was, once a set's last card is marked: "Set done" when every card is known, else the plain count.
public sealed partial class CardSetEndView : UserControl
{
    public CardSetEndView(CardSetEnd end, bool animates, Action nextSet, Action back)
    {
        IsTabStop = false;
        if (end is CardSetEnd.Partly partly)
        {
            var line = Ui.Text(partly.Count.Line, 13, Palette.Label2);
            Content = new Border { Padding = new Thickness(16), Child = line };
            return;
        }
        var done = ((CardSetEnd.Done)end).Card;
        var known = Ui.Text(done.Known, 15, Palette.Label, FontWeights.SemiBold);
        known.Margin = new Thickness(0, -4, 0, 0);
        var facts = Ui.Column(7);
        foreach (var fact in done.Facts)
        {
            var tick = Ui.Image("checkmark", 10.5, Palette.Positive);
            tick.VerticalAlignment = VerticalAlignment.Center;
            var words = Ui.Text(fact, 13, Palette.Label2);
            words.VerticalAlignment = VerticalAlignment.Center;
            facts.Children.Add(Ui.Row(7, tick, words));
        }
        if (done.Name is { } name)
        {
            var named = Ui.Text(name, 13, Palette.Label3);
            named.MaxLines = 1;
            facts.Children.Add(named);
        }
        var buttons = Ui.Column(8);
        buttons.Margin = new Thickness(0, 4, 0, 0);
        if (done.Next is { } next)
        {
            var face = new Grid { ColumnSpacing = 10, HorizontalAlignment = HorizontalAlignment.Stretch };
            face.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            face.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            face.Children.Add(OpenGrindButton.Words($"Next set: {next}", OpenGrindButton.Kind.Primary, OpenGrindButton.Size.Medium));
            var hint = new KeyHint(KeyHint.Windows("⌘→"), KeyHint.StyleKind.OnAccent);
            Grid.SetColumn(hint, 1);
            face.Children.Add(hint);
            var go = new OpenGrindButton(face, OpenGrindButton.Kind.Primary, OpenGrindButton.Size.Medium) { HorizontalAlignment = HorizontalAlignment.Stretch };
            go.Click += (_, _) => nextSet();
            go.Help($"Next set: {next} (Ctrl+→)");
            var key = new KeyboardAccelerator { Key = VirtualKey.Right, Modifiers = VirtualKeyModifiers.Control };
            key.Invoked += (_, e) => { e.Handled = true; nextSet(); };
            go.KeyboardAccelerators.Add(key);
            go.KeyboardAcceleratorPlacementMode = KeyboardAcceleratorPlacementMode.Hidden;
            buttons.Children.Add(go);
        }
        var kind = done.Next is null ? OpenGrindButton.Kind.Primary : OpenGrindButton.Kind.Secondary;
        var close = new OpenGrindButton(OpenGrindButton.Words("Back to list", kind, OpenGrindButton.Size.Medium), kind, OpenGrindButton.Size.Medium) { HorizontalAlignment = HorizontalAlignment.Stretch };
        close.Click += (_, _) => back();
        close.Help("Close the card (Esc)");
        buttons.Children.Add(close);
        var card = MomentCard.Wrap(Ui.Column(14, new SolveHeadline(done.Headline, null, animates), known, new MomentBar(done.Count.Fraction, 5), facts, buttons),
            new Thickness(20, 20, 20, 18));
        Content = new Border { Padding = new Thickness(16), Child = card };
        if (animates) MomentCard.Rise(card);
    }
}

/// Knew it, Partly, Didn't know, filling the row. The one chosen last time is ringed. `showsKeys`: their keys 1 2 3, off where the bare keys
/// aren't taken (the help room, where they would type).
public sealed partial class CardMarkRow : UserControl
{
    public CardMarkRow(CardMark? last, Action<CardMark> mark, bool showsKeys = true)
    {
        var row = new Grid { ColumnSpacing = 8 };
        var all = Enum.GetValues<CardMark>();
        for (var i = 0; i < all.Length; i++)
        {
            var choice = all[i];
            var ink = RoomStateInk.Of(choice);
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            var words = Ui.Text(choice.Title, 13, ink, FontWeights.SemiBold);
            words.MaxLines = 1;
            var label = Ui.Row(6, words);
            if (showsKeys) label.Children.Add(new KeyHint((i + 1).ToString(), KeyHint.StyleKind.Plain, Palette.Faded(ink, 0.7)));
            label.HorizontalAlignment = HorizontalAlignment.Center;
            label.VerticalAlignment = VerticalAlignment.Center;
            var face = new Border
            {
                Height = 36, CornerRadius = new CornerRadius(9), Background = RoomStateInk.Fill(choice),
                BorderBrush = last == choice ? Palette.Faded(ink, 0.55) : null, BorderThickness = new Thickness(last == choice ? 1.5 : 0),
                Child = label,
            };
            var button = new PlainButton { Content = face }.Lift();
            button.Click += (_, _) => mark(choice);
            var keyed = showsKeys ? $"{choice.Title} ({i + 1})" : choice.Title;
            button.Help(last == choice ? $"{keyed}, as last time" : keyed);
            AutomationProperties.SetName(button, choice.Title);
            Grid.SetColumn(button, i);
            row.Children.Add(button);
        }
        Content = row;
        IsTabStop = false;
    }
}

/// "Last time: Partly, 3 days ago" under a card marked before, while its answer is hidden. Once revealed, the mark's button is ringed instead.
public static class CardLastMark
{
    public static TextBlock Make(CardMarkRecord record)
    {
        var text = new TextBlock { FontSize = 13, Foreground = Palette.Label3, TextWrapping = TextWrapping.Wrap };
        text.Inlines.Add(new Run { Text = "Last time: " });
        text.Inlines.Add(new Run { Text = record.Mark.Title, Foreground = RoomStateInk.Of(record.Mark), FontWeight = FontWeights.Medium });
        text.Inlines.Add(new Run { Text = $", {Format.KeptAgo(record.At, DateTimeOffset.Now)}" });
        return text;
    }
}

/// The panel's top row: where the card is in the list, Flag, Add to list and Close. Flag and Add to list keep their whole width at the narrowest
/// panel; the count beside the arrows is what gives way.
public sealed partial class CardPanelTopRow : UserControl
{
    public const double Height = 44;

    private readonly AppModel app;

    public CardPanelTopRow(AppModel app, string id, QuestionFlagSubject? subject, Action<bool>? flagSheet = null)
    {
        this.app = app;
        var row = new Grid { Padding = new Thickness(16, 0, 16, 0), Height = Height, ColumnSpacing = 6 };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        if (Position(id) is { } position)
        {
            position.VerticalAlignment = VerticalAlignment.Center;
            position.HorizontalAlignment = HorizontalAlignment.Left;
            row.Children.Add(position);
        }
        var actions = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6, VerticalAlignment = VerticalAlignment.Center };
        if (subject is not null)
        {
            var flag = new QuestionFlagButton(app, subject, flagSheet);
            TopRow.Register(flag);
            actions.Children.Add(flag);
        }
        // The card's bare keys are off while the lists are up, as they are under Flag's sheet: Space ticks a list there and Esc closes them.
        var add = new AddToListMenu(app, id, compact: true, opened: flagSheet);
        TopRow.Register(add);
        actions.Children.Add(add);
        var close = IconStep("xmark", "Close", "Close (Esc)", app.CloseCard);
        actions.Children.Add(close);
        Grid.SetColumn(actions, 1);
        row.Children.Add(actions);
        CaptionArea.KeepClear(actions);
        Content = row;
        IsTabStop = false;
    }

    /// "5 of 25" with arrows, when there is somewhere to step to; just "5" when that is all there is room for. On a numbered list, the number the
    /// card's row shows, out of the list's count.
    private FrameworkElement? Position(string id)
    {
        if (app.OpenCardDeck is not { } deck || deck.Ids.Count <= 1 || deck.Counter(id) is not { } counter) return null;
        var fits = new OneOfFits();
        fits.Children.Add(Counted($"{counter.Place} of {counter.Count}"));
        fits.Children.Add(Counted($"{counter.Place}"));
        var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 2 };
        row.Children.Add(Stepper("chevron.left", "Previous question", deck.Before(id) is not null, -1));
        row.Children.Add(fits);
        row.Children.Add(Stepper("chevron.right", "Next question", deck.After(id) is not null, 1));
        return row;
    }

    private static TextBlock Counted(string text)
    {
        // Words only: a double-click on them goes to the title bar behind.
        var words = Ui.Text(text, 11.5, Palette.Label2, FontWeights.Medium, mono: true);
        words.MaxLines = 1;
        words.IsHitTestVisible = false;
        Typography.SetNumeralAlignment(words, FontNumeralAlignment.Tabular);
        words.VerticalAlignment = VerticalAlignment.Center;
        return words;
    }

    private OpenGrindButton IconStep(string icon, string label, string help, Action action)
    {
        var glyph = Ui.Image(icon, 11, Palette.Label2);
        glyph.ClearValue(TextBlock.ForegroundProperty);
        glyph.FontWeight = FontWeights.Bold;
        glyph.Width = icon == "xmark" ? 14 : 11;
        var button = new OpenGrindButton(glyph, OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small);
        button.Click += (_, _) => action();
        button.Help(help);
        AutomationProperties.SetName(button, label);
        TopRow.Register(button);
        return button;
    }

    private OpenGrindButton Stepper(string icon, string label, bool enabled, int step)
    {
        var button = IconStep(icon, label, $"{label} ({(step < 0 ? "Up" : "Down")})", () => app.StepCard(step));
        button.IsEnabled = enabled;
        return button;
    }
}

/// A card's key points, under its answer.
public sealed partial class CardKeyPoints : UserControl
{
    public CardKeyPoints(List<string> points)
    {
        IsTabStop = false;
        if (points.Count == 0) return;
        var column = new StackPanel { Spacing = 8, Margin = new Thickness(0, 4, 0, 0) };
        column.Children.Add(new SectionLabel("Key points"));
        foreach (var point in points)
        {
            var row = new Grid { ColumnSpacing = 8 };
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            var dot = new Microsoft.UI.Xaml.Shapes.Ellipse { Width = 4, Height = 4, Fill = Palette.Label3, VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(0, 8, 0, 0) };
            var words = new TextBlock { TextWrapping = TextWrapping.Wrap, Foreground = Palette.Label2, IsTextSelectionEnabled = true };
            Font.Ui(words, 13.5);
            foreach (var inline in InlineMarkdown.Runs(point.StartsWith("- ", StringComparison.Ordinal) ? point[2..] : point)) words.Inlines.Add(inline);
            Grid.SetColumn(words, 1);
            row.Children.Add(dot);
            row.Children.Add(words);
            column.Children.Add(row);
        }
        Content = column;
    }
}

/// The panel's main button and its key, never cut.
public sealed partial class RevealRow : UserControl
{
    /// `showsKey` is off where Space does nothing: the help room's card. `onCommandReturn`: Ctrl+Enter does this too, from the answer box or
    /// anywhere: the card's panel, where a box for your own answer comes before it.
    public RevealRow(Action reveal, bool showsKey = true, Action? onCommandReturn = null)
    {
        var button = new OpenGrindButton(OpenGrindButton.Label("eye", "Reveal the answer", OpenGrindButton.Kind.Primary, OpenGrindButton.Size.Medium), OpenGrindButton.Kind.Primary, OpenGrindButton.Size.Medium)
        {
            HorizontalAlignment = HorizontalAlignment.Left,
        };
        button.Click += (_, _) => reveal();
        if (onCommandReturn is not null)
        {
            var accelerator = new KeyboardAccelerator { Key = VirtualKey.Enter, Modifiers = VirtualKeyModifiers.Control };
            accelerator.Invoked += (_, args) =>
            {
                args.Handled = true;
                onCommandReturn();
            };
            button.KeyboardAccelerators.Add(accelerator);
        }
        AutomationProperties.SetName(button, "Reveal the answer");
        Content = new ButtonAndKey(button, showsKey ? new KeyHint("Space") { VerticalAlignment = VerticalAlignment.Center } : null);
        IsTabStop = false;
    }

    /// The button, and its key beside it only while the key fits whole: at the window's least width the card's panel is narrower than the
    /// button, its key and Ask Sam, and a StackPanel cut the key in half.
    private sealed partial class ButtonAndKey : Panel
    {
        private const double Spacing = 10;
        private readonly FrameworkElement button;
        private readonly FrameworkElement? key;

        public ButtonAndKey(FrameworkElement button, FrameworkElement? key)
        {
            this.button = button;
            this.key = key;
            Children.Add(button);
            if (key is not null) Children.Add(key);
        }

        private bool KeyFits(double width) => key is not null && button.DesiredSize.Width + Spacing + key.DesiredSize.Width <= width + 0.5;

        protected override Size MeasureOverride(Size available)
        {
            button.Measure(available);
            key?.Measure(new Size(double.PositiveInfinity, available.Height));
            var width = button.DesiredSize.Width;
            var height = button.DesiredSize.Height;
            if (KeyFits(available.Width))
            {
                width += Spacing + key!.DesiredSize.Width;
                height = Math.Max(height, key.DesiredSize.Height);
            }
            return new Size(width, height);
        }

        protected override Size ArrangeOverride(Size final)
        {
            button.Arrange(new Rect(0, (final.Height - button.DesiredSize.Height) / 2, button.DesiredSize.Width, button.DesiredSize.Height));
            if (key is null) return final;
            if (KeyFits(final.Width))
                key.Arrange(new Rect(button.DesiredSize.Width + Spacing, (final.Height - key.DesiredSize.Height) / 2, key.DesiredSize.Width, key.DesiredSize.Height));
            else
                key.Arrange(new Rect(0, 0, 0, 0));
            return final;
        }
    }
}
#endif

/// A row and the panel's footer act on the first click. The second click of a double-click lands on what the first one did: on a card's row, the
/// row that is now open, where a click would shut it again; on Reveal, the marks that replaced it.
public static class RowClick
{
    private static long lastTicks;

    /// Whether the click being handled is the second of a double-click: it comes within the system's double-click time of the last one this
    /// asked about. A first click is noted as it is asked.
    public static bool IsSecond()
    {
        var now = Environment.TickCount64;
        var second = lastTicks != 0 && now - lastTicks <= DoubleClick.Milliseconds;
        lastTicks = second ? 0 : now;
        return second;
    }

    /// Runs a click's action unless the click is a second one. Anything a double-click can reach needs this: a row that picks would unpick, and on
    /// a page the first click just opened, the second lands on whatever sits under the pointer.
    public static void OnFirst(Action action)
    {
        if (!IsSecond()) action();
    }
}

#if !OG_PURE
/// A row's background where a card can be open beside the list: the open row is lit, and while any card is open it is the only one.
public static class CardRowLight
{
    /// The tint a row takes, or null for none. `hover` is the row's own colour under the pointer.
    public static Brush? Tint(AppModel app, string id, bool isUpNext, Brush? hover)
    {
        var open = app.OpenCardID;
        return open == id || (isUpNext && open is null) ? Palette.AccentTint : hover;
    }
}
#endif

/// The tours' way to show a card's answer for the picture. Nothing else sets it.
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

#if !OG_PURE
/// What sits above a list's rows in a `CardPanelSplit`. It stays as tall as it is with the panel shut, so opening a card moves no row under the
/// pointer. In the narrower column its text gives up lines instead.
public sealed partial class KeepsHeightBesidePanel : Panel
{
    /// The whole page's width while a panel has taken part of it; 0 with no panel open.
    public double Page { get; set; }

    public UIElement? Child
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
#endif
