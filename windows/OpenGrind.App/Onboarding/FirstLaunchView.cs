// Under OG_PURE (OpenGrind.App.Tests) only `Preparing`'s toggle is compiled.
#if !OG_PURE
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Automation.Peers;
using Microsoft.UI.Xaml.Automation.Provider;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Shapes;
using Windows.Foundation;
using Windows.System;
#endif
using OpenGrind.Session;

namespace OpenGrind.App;

#if !OG_PURE
/// The first screen of a new install, over the whole window: what you are preparing for and how long you have worked, which decide what
/// Home opens on. Nothing else is asked here: a key, the voice and the microphone are asked for by the first session that needs them.
public sealed partial class FirstLaunchView : UserControl
{
    private readonly AppModel app;
    private readonly Preparing chosen;
    private readonly SheetKeyboard keyboard;
    private readonly List<ChoiceCard> cards = [];
    private readonly List<YearsButton> years = [];
    private readonly OpenGrindButton start;
    private readonly OpenGrindButton look;

    public FirstLaunchView(AppModel app)
    {
        this.app = app;
        chosen = (HomeTourRequest.Shared.Preparing ?? app.Settings.Preparing) with { };
        start = Button("Start", OpenGrindButton.Kind.Primary, Start);
        look = Button("Just looking around", OpenGrindButton.Kind.Ghost, () => app.CompleteOnboarding());

        // In the middle of the window, and scrolled only where the window is shorter than it.
        var middle = new Grid { Padding = new Thickness(40), Children = { Column() } };
        var scroller = new ScrollViewer
        {
            Content = middle, VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled, HorizontalScrollMode = ScrollMode.Disabled,
        };
        scroller.SizeChanged += (_, e) => middle.MinHeight = e.NewSize.Height;
        Content = new Grid { Background = Palette.Base, Children = { scroller } };

        UseSystemFocusVisuals = false;
        keyboard = new SheetKeyboard(this, rests: true);
        // Enter and Esc are heard only while the keyboard is in here: from the start, and after a click beside the buttons.
        Loaded += (_, _) => keyboard.Take();
        PointerPressed += (_, _) => keyboard.Take();
        PreviewKeyDown += Keys;
        Paint();
    }

    private FrameworkElement Column()
    {
        // The app's mark, not Sam's orb: the questions are what OpenGrind is, Sam is one feature.
        var mark = new BrandMark(44) { HorizontalAlignment = HorizontalAlignment.Left };
        var title = new TextBlock { Text = "What are you preparing for?", Foreground = Palette.Label, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 22, 0, 0) };
        Font.Display(title, 32, FontWeights.Bold);
        AutomationProperties.SetHeadingLevel(title, AutomationHeadingLevel.Level1);
        var line = Ui.Text("Pick one or more. Home opens on the questions you're likely to get.", 14.5, Palette.Label2);
        line.TextWrapping = TextWrapping.Wrap;
        line.Margin = new Thickness(0, 7.3, 0, 0);

        var kinds = new Grid { ColumnSpacing = 12, RowSpacing = 12, Margin = new Thickness(0, 21.3, 0, 0) };
        for (var i = 0; i < 3; i++) kinds.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        foreach (var choice in HomeFile.Shared.Choices)
        {
            var index = cards.Count;
            if (index % 3 == 0) kinds.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            var card = new ChoiceCard(choice, () => { chosen.Toggle(choice.Id); Paint(); });
            Grid.SetColumn(card, index % 3);
            Grid.SetRow(card, index / 3);
            cards.Add(card);
            kinds.Children.Add(card);
        }

        var ask = Ui.Text("How many years have you worked?", 19, Palette.Label, FontWeights.SemiBold);
        ask.CharacterSpacing = Font.Tracking(-0.47, 19);
        ask.TextWrapping = TextWrapping.Wrap;
        ask.Margin = new Thickness(0, 39.3, 0, 0);
        AutomationProperties.SetHeadingLevel(ask, AutomationHeadingLevel.Level2);

        var row = new Grid { ColumnSpacing = 12, Margin = new Thickness(0, 15.3, 0, 0) };
        foreach (var span in HomeFile.Shared.Years)
        {
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            var button = new YearsButton($"{span.Name} years", span.Id, () => { chosen.Years = span.Id; Paint(); });
            AutomationProperties.SetPositionInSet(button, years.Count + 1);
            AutomationProperties.SetSizeOfSet(button, HomeFile.Shared.Years.Count);
            Grid.SetColumn(button, years.Count);
            years.Add(button);
            row.Children.Add(button);
        }

        var note = Ui.Text("You can change this on Home any time.", 13, Palette.Label2);
        note.TextWrapping = TextWrapping.Wrap;
        note.HorizontalAlignment = HorizontalAlignment.Right;
        note.VerticalAlignment = VerticalAlignment.Center;
        note.Margin = new Thickness(4, 0, 0, 0);
        var foot = new Grid { ColumnSpacing = 8, Margin = new Thickness(0, 38, 0, 0) };
        foot.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        foot.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        foot.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        Grid.SetColumn(look, 1);
        Grid.SetColumn(note, 2);
        foot.Children.Add(start);
        foot.Children.Add(look);
        foot.Children.Add(note);

        // A window short enough to scroll brings any of these into the title bar's row.
        foreach (var control in (FrameworkElement[])[.. cards, .. years, start, look]) TopRow.Register(control);

        var column = Ui.Column(0, mark, title, line, kinds, ask, row, foot);
        column.MaxWidth = 744;
        column.VerticalAlignment = VerticalAlignment.Center;
        // The arrow keys go between the cards and between the years, as they do in Windows' own groups of choices.
        column.XYFocusKeyboardNavigation = XYFocusKeyboardNavigationMode.Enabled;
        return column;
    }

    private static OpenGrindButton Button(string title, OpenGrindButton.Kind kind, Action action)
    {
        var button = new OpenGrindButton(OpenGrindButton.Words(title, kind, OpenGrindButton.Size.Large), kind, OpenGrindButton.Size.Large);
        button.Click += (_, _) => action();
        AutomationProperties.SetName(button, title);
        return button;
    }

    private void Paint()
    {
        foreach (var card in cards) card.IsOn = chosen.Choices.Contains(card.Id);
        foreach (var button in years) button.IsOn = chosen.Years == button.Id;
        start.IsEnabled = chosen.IsComplete;
    }

    private void Start()
    {
        if (chosen.IsComplete) app.CompleteOnboarding(chosen with { });
    }

    /// Enter is Start's and Esc is Just looking around's, wherever the keyboard is. A WinUI button answers Enter itself, so both are taken on
    /// their way down to it: Space picks a card. On Just looking around, Enter presses that.
    private void Keys(object sender, KeyRoutedEventArgs e)
    {
        if (e.Key is not (VirtualKey.Enter or VirtualKey.Escape)) return;
        if (e.Key == VirtualKey.Enter && look.FocusState != FocusState.Unfocused) return;
        e.Handled = true;
        // A key still held from the page before answers nothing here.
        if (e.KeyStatus.WasKeyDown) return;
        if (e.Key == VirtualKey.Enter) Start();
        else app.CompleteOnboarding();
    }
}

/// The border of a chosen card or button on the first screen, with its glow outside it.
internal sealed partial class ChosenBorder : Grid
{
    private readonly Grid shadow = new();
    private readonly Border glow;
    private readonly Border rim;
    private readonly Border chosenRim;

    public ChosenBorder(double radius, UIElement content)
    {
        var surface = new Rectangle { RadiusX = radius, RadiusY = radius, Fill = Palette.Panel };
        glow = new Border { Margin = new Thickness(-4), CornerRadius = new CornerRadius(radius + 4), Background = Palette.AccentTint, IsHitTestVisible = false };
        rim = new Border { CornerRadius = new CornerRadius(radius), BorderThickness = new Thickness(1), IsHitTestVisible = false };
        // Two points of accent, one of them outside the card, so what is in it never moves.
        chosenRim = new Border
        {
            Margin = new Thickness(-1), CornerRadius = new CornerRadius(radius + 1), BorderThickness = new Thickness(2), BorderBrush = Palette.AccentColor,
            IsHitTestVisible = false,
        };
        foreach (var layer in new UIElement[] { shadow, glow, surface, content, rim, chosenRim }) Children.Add(layer);
        // Drawn by an element of its own: WinUI refuses to fade one that already has a composition visual, and the screen wouldn't open.
        var drawn = new Grid();
        shadow.Children.Add(drawn);
        Motion.Shadow(drawn, surface, () => Palette.PanelShadow.Color, 4, 1);
        Paint(isOn: false, hovering: false);
        foreach (var layer in new UIElement[] { shadow, glow, chosenRim }) Motion.Ease(layer, FirstLaunchMotion.Choosing);
    }

    public void Paint(bool isOn, bool hovering)
    {
        rim.BorderBrush = hovering ? Palette.AccentRing : Palette.Line2;
        glow.Opacity = chosenRim.Opacity = isOn ? 1 : 0;
        shadow.Opacity = isOn ? 0 : 1;
    }
}

internal static class FirstLaunchMotion
{
    public static readonly TimeSpan Choosing = TimeSpan.FromMilliseconds(120);
}

internal sealed partial class ChoiceCard : PlainButton
{
    private readonly Action toggle;
    private readonly ChosenBorder border;
    private readonly ChoiceIcon icon;
    private readonly Ellipse ring;
    private readonly Grid tick;
    private bool isOn, hovering;

    public string Id { get; }

    public ChoiceCard(HomeFile.Choice choice, Action toggle)
    {
        this.toggle = toggle;
        Id = choice.Id;
        icon = new ChoiceIcon(choice.Id, Palette.Label2) { HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Top };
        ring = new Ellipse { Stroke = Palette.Glyph3, StrokeThickness = 1.6 };
        var check = new Polyline
        {
            Points = { new Point(6.5, 10.25), new Point(8.75, 12.5), new Point(13.5, 7.75) }, Stroke = Palette.OnAccent, StrokeThickness = 1.6,
            StrokeStartLineCap = PenLineCap.Round, StrokeEndLineCap = PenLineCap.Round, StrokeLineJoin = PenLineJoin.Round,
        };
        tick = new Grid { Opacity = 0, Children = { new Ellipse { Fill = Palette.AccentColor }, new Canvas { Children = { check } } } };
        var mark = new Grid { Width = 20, Height = 20, HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Top, Children = { ring, tick } };

        var name = Ui.Text(choice.Name, 15.5, Palette.Label, FontWeights.SemiBold);
        name.CharacterSpacing = Font.Tracking(-0.28, 15.5);
        var line = Ui.Text(choice.Line, 12.5, Palette.Label2);
        line.Margin = new Thickness(0, 5.5, 0, 0);
        foreach (var text in new[] { name, line })
        {
            text.MaxLines = 1;
            text.TextTrimming = TextTrimming.CharacterEllipsis;
        }
        var words = Ui.Column(0, name, line);
        words.VerticalAlignment = VerticalAlignment.Bottom;
        // Clear of the icon however large Windows' text size makes the words.
        words.Margin = new Thickness(0, 28, 0, 0);

        // The least it is tall, not its height: Windows' text size grows the words.
        border = new ChosenBorder(14, new Grid { Padding = new Thickness(17, 15, 15, 16), MinHeight = 110, Children = { icon, mark, words } });
        Content = border;
        CornerRadius = new CornerRadius(14);
        FocusVisualMargin = new Thickness(-5);
        Click += (_, _) => toggle();
        AutomationProperties.SetName(this, $"{choice.Name}. {choice.Line}");
        Hover.Track(this, (h, _) => { hovering = h; Paint(); });
        Paint();
        Motion.Ease(tick, FirstLaunchMotion.Choosing);
        Motion.Ease(ring, FirstLaunchMotion.Choosing);
    }

    public bool IsOn
    {
        get => isOn;
        set
        {
            if (isOn == value) return;
            isOn = value;
            Paint();
            if (FrameworkElementAutomationPeer.FromElement(this) is { } peer)
                peer.RaisePropertyChangedEvent(TogglePatternIdentifiers.ToggleStateProperty, State(!value), State(value));
        }
    }

    private static ToggleState State(bool on) => on ? ToggleState.On : ToggleState.Off;

    private void Paint()
    {
        icon.Ink = isOn ? Palette.AccentText : Palette.Label2;
        tick.Opacity = isOn ? 1 : 0;
        ring.Opacity = isOn ? 0 : 1;
        border.Paint(isOn, hovering);
    }

    protected override AutomationPeer OnCreateAutomationPeer() => new Peer(this);

    /// A screen reader hears a check box: any number of these can be on.
    private sealed partial class Peer(ChoiceCard card) : ButtonAutomationPeer(card), IToggleProvider
    {
        public ToggleState ToggleState => State(card.IsOn);
        public void Toggle() => card.toggle();
        protected override AutomationControlType GetAutomationControlTypeCore() => AutomationControlType.CheckBox;
        protected override object GetPatternCore(PatternInterface pattern) => pattern == PatternInterface.Toggle ? this : base.GetPatternCore(pattern);
    }
}

internal sealed partial class YearsButton : PlainButton
{
    private readonly Action choose;
    private readonly ChosenBorder border;
    private bool isOn, hovering;

    public string Id { get; }

    public YearsButton(string title, string id, Action choose)
    {
        this.choose = choose;
        Id = id;
        var words = Ui.Text(title, 14.5, Palette.Label, FontWeights.SemiBold);
        words.CharacterSpacing = Font.Tracking(-0.14, 14.5);
        words.HorizontalAlignment = HorizontalAlignment.Center;
        words.VerticalAlignment = VerticalAlignment.Center;
        border = new ChosenBorder(11, new Grid { MinHeight = 46, Children = { words } });
        Content = border;
        CornerRadius = new CornerRadius(11);
        FocusVisualMargin = new Thickness(-5);
        Click += (_, _) => choose();
        AutomationProperties.SetName(this, title);
        Hover.Track(this, (h, _) => { hovering = h; Paint(); });
        Paint();
    }

    public bool IsOn
    {
        get => isOn;
        set
        {
            if (isOn == value) return;
            isOn = value;
            Paint();
            if (value && FrameworkElementAutomationPeer.FromElement(this) is { } peer) peer.RaiseAutomationEvent(AutomationEvents.SelectionItemPatternOnElementSelected);
        }
    }

    private void Paint() => border.Paint(isOn, hovering);

    protected override AutomationPeer OnCreateAutomationPeer() => new Peer(this);

    /// A screen reader hears one of a set, and which is chosen.
    private sealed partial class Peer(YearsButton button) : ButtonAutomationPeer(button), ISelectionItemProvider
    {
        public bool IsSelected => button.IsOn;
        public IRawElementProviderSimple SelectionContainer => null!;
        public void Select() => button.choose();
        public void AddToSelection() => button.choose();
        /// One is always chosen once any is: another takes its place.
        public void RemoveFromSelection() { }
        protected override AutomationControlType GetAutomationControlTypeCore() => AutomationControlType.RadioButton;
        protected override object GetPatternCore(PatternInterface pattern) => pattern == PatternInterface.SelectionItem ? this : base.GetPatternCore(pattern);
    }
}
#endif

public static class PreparingChoices
{
    /// Adds or takes away one of the things you prepare for, kept in the order they are offered.
    public static void Toggle(this Preparing preparing, string id)
    {
        var made = preparing.Choices.ToHashSet();
        if (!made.Remove(id)) made.Add(id);
        preparing.Choices = [.. HomeFile.Shared.Choices.Select(c => c.Id).Where(made.Contains)];
    }
}
