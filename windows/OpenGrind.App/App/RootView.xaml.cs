// Ported in part: the library window (sidebar and panel), the practice room and the start sheet over it, the sidebar, its rows, the goal tile and
// the pinned lists, its footer and the appearance switch, EmptyDetail and the full-window solution. Missing: the other rooms, recovery, importing and update screens, the problem
// banners, the other sheets and dialogs, the search box, the pinned companies and the notices over the panel.
using System.ComponentModel;
using System.Numerics;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Shapes;
using OpenGrind.Session;

namespace OpenGrind.App;

/// The main window's content: the library (the sidebar on the window's base, and the section in one inset panel beside it).
public sealed partial class RootView : UserControl
{
    public AppModel App { get; }
    /// Where the sidebar's row and the top row are, for the title bar's caption and pass-through regions (`WindowChrome`).
    public LibraryScreen Screen { get; }

    public RootView(AppModel app)
    {
        App = app;
        InitializeComponent();
        Screen = new LibraryScreen(app);
        Library.Content = Screen;
        SecondClick.Guard(Library);
        TopRowItem.Content = Screen.SidebarToggle;
        Root.GotFocus += (_, e) => { if (e.OriginalSource is DependencyObject on) Screen.KeyboardMoved(on); };
        if (app.IsRecovery) ShowRecovery(); else if (app.IsOnboardingPresented) ShowRoom();
        app.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(AppModel.Appearance)) ApplyAppearance();
            if (e.PropertyName == nameof(AppModel.SearchBox)) ShowSearch();
            if (e.PropertyName == nameof(AppModel.FullSolution)) ShowFullSolution();
            // Anywhere else, by search, the sidebar's menu or a room, leaves the solution with the page it was read on.
            if (e.PropertyName is nameof(AppModel.CurrentSection) or nameof(AppModel.Path) && App.FullSolution is not null) App.FullSolution = null;
            if (e.PropertyName == nameof(AppModel.TourShowsRecovery)) { if (App.IsRecovery) ShowRecovery(); else ShowRoom(); }
            if (e.PropertyName is nameof(AppModel.Practice) or nameof(AppModel.Interview) or nameof(AppModel.SystemDesignPractice) or nameof(AppModel.UpdateStatus)
                or nameof(AppModel.IsOnboardingPresented)) ShowRoom();
            if (e.PropertyName == nameof(AppModel.Setup)) _ = ShowStartSheet();
            if (e.PropertyName == nameof(AppModel.HelpStart)) _ = ShowHelpStartSheet();
        };
        Root.ActualThemeChanged += (_, _) => { if (App.Appearance == AppAppearance.System) Palette.Apply(Root.ActualTheme == ElementTheme.Dark); };
        ApplyAppearance();
    }

    /// The recovery screen alone in the window: three launches in a row stopped before the first screen.
    private void ShowRecovery()
    {
        Room.Content = new RecoveryView(App);
        Library.Visibility = Visibility.Collapsed;
        TopRowItem.Visibility = Visibility.Collapsed;
    }

    /// How much black a sheet's dimming lays over the window: WinUI's own smoke layer under a `ContentDialog`, which covers the web views too
    /// (measured on screen: 30% black on the statement pane and on the panels around it alike), and the Mac's sheet dimming, about the same.
    public const double SheetDim = 0.3;

    /// A grey veil over the library, as a sheet's own dimming is on the Mac: for the tour's picture of the window under a sheet, which
    /// XAML's picture doesn't take from the dialog's popup. The web views' places in that picture are dimmed by the same amount
    /// (`WindowSnapshot.Save(dim:)`).
    public void Dim(bool on) => SearchLayer.Content = on ? new Border { Background = new SolidColorBrush(Palette.Rgba(0, 0, 0, SheetDim)), IsHitTestVisible = false } : null;

    /// Windows' caption buttons drawn in XAML, for the tour's pictures of the window: they show what sits under the real ones.
    public void ShowCaptionButtons(bool on) => CaptionLayer.Content = on ? CaptionArea.StandIn() : null;

    /// The practice room over the library, or none. The library stays as it was under it, so leaving the room lands where it was.
    private void ShowRoom()
    {
        if (App.IsRecovery) return;
        // The one blocking screen: this version is too old to read the questions (never in the middle of a session).
        if (App.ShowsRequiredUpdate)
        {
            Room.Content = new RequiredUpdateView(App);
            Library.Visibility = Visibility.Collapsed;
            TopRowItem.Visibility = Visibility.Collapsed;
            return;
        }
        if (App.IsOnboardingPresented)
        {
            // Its answers stay as they are when something else behind it changes.
            if (Room.Content is not FirstLaunchView) Room.Content = new FirstLaunchView(App);
            Library.Visibility = Visibility.Collapsed;
            TopRowItem.Visibility = Visibility.Collapsed;
            return;
        }
        // A help room is over its attempt, which waits off screen under it (`AppModel.ShowHelpRoom`).
        UIElement? room;
        try
        {
            room = App.Interview is { } interview ? new InterviewScreen(interview, App)
                : App.Practice is { } practice ? new PracticeScreen(practice, App)
                : App.SystemDesignPractice is { } design ? new SystemDesignScreen(design, App) : null;
        }
        catch (Exception error)
        {
            // Thrown from a property's change, nothing above would see it: the room's session would run on with nothing on screen.
            Room.Content = null;
            App.RoomCouldNotBeDrawn(error);
            return;
        }
        // The page the room was over has the keyboard once it has gone, or the one a waiting link opens then.
        if (room is null && Room.Content is not null) DispatcherQueue.TryEnqueue(Screen.GiveKeyboardToPage);
        Room.Content = room;
        var inRoom = App.Interview is not null || App.Practice is not null || App.SystemDesignPractice is not null;
        if (inRoom) App.FullSolution = null;
        Library.Visibility = inRoom ? Visibility.Collapsed : Visibility.Visible;
        TopRowItem.Visibility = inRoom ? Visibility.Collapsed : Visibility.Visible;
    }

    /// A question page's solution across the window, or none. Under it the page stays as it was, out of reach; across the window the
    /// solution's row is a room's, with no sidebar to toggle.
    private void ShowFullSolution()
    {
        var solution = App.FullSolution;
        if (solution is null)
        {
            SolutionLayer.Content = null;
        }
        else
        {
            var window = new FullSolutionWindow(App, solution, () => App.FullSolution = null) { Opacity = 0 };
            SolutionLayer.Content = window;
            Motion.Ease(window, TimeSpan.FromMilliseconds(150));
            window.Opacity = 1;
        }
        Library.IsHitTestVisible = solution is null;
        AutomationProperties.SetAccessibilityView(Library, solution is null ? Microsoft.UI.Xaml.Automation.Peers.AccessibilityView.Content : Microsoft.UI.Xaml.Automation.Peers.AccessibilityView.Raw);
        var inRoom = App.Interview is not null || App.Practice is not null || App.SystemDesignPractice is not null;
        TopRowItem.Visibility = solution is null && !inRoom ? Visibility.Visible : Visibility.Collapsed;
    }

    private SheetDialog? startSheet;

    /// The start sheet on screen, for the tour's picture of it.
    public FrameworkElement? StartSheetContent => startSheet?.Dialog.Content as FrameworkElement;

    /// The start sheet over the window while `App.Setup` is set.
    private async Task ShowStartSheet()
    {
        if (App.Setup is not { } setup)
        {
            startSheet?.Hide();
            startSheet = null;
            return;
        }
        if (XamlRoot is null) return;
        var dialog = new SheetDialog(XamlRoot);
        dialog.Present(new StartSheet(setup, App));
        startSheet?.Hide();
        startSheet = dialog;
        // Sign-in, buying and the plan's sheets open over it while it is up (`AccountSheets`).
        if (!setup.IsHelp) AccountSheets.StartSheet = dialog;
        await dialog.ShowAsync();
        if (AccountSheets.StartSheet == dialog) AccountSheets.StartSheet = null;
        // An alert asked for while it was up (a sign-in that belongs to another account) waited for the window.
        if (XamlRoot is { } root) _ = AccountSheets.ShowPending(App, root);
        // Closed by Esc or by Start opening the room: the sheet is gone either way.
        if (startSheet == dialog)
        {
            startSheet = null;
            if (App.Setup == setup) App.CloseStartSheet();
        }
    }

    private SheetDialog? helpSheet;

    /// Help's start sheet on screen, for the tour's picture of it.
    public FrameworkElement? HelpSheetContent => helpSheet?.Dialog.Content as FrameworkElement;

    /// Help's start sheet over the place it was asked from, while `App.HelpStart` is set.
    private async Task ShowHelpStartSheet()
    {
        if (App.HelpStart is not { } setup)
        {
            helpSheet?.Hide();
            helpSheet = null;
            return;
        }
        if (XamlRoot is null) return;
        var dialog = new SheetDialog(XamlRoot);
        dialog.Present(new HelpStartSheet(setup, App));
        helpSheet?.Hide();
        helpSheet = dialog;
        await dialog.ShowAsync();
        // Closed by Esc or by Start putting the room over the place: the sheet is gone either way.
        if (helpSheet == dialog)
        {
            helpSheet = null;
            if (App.HelpStart == setup) await App.CloseHelpStart();
        }
    }

    /// The search box over the library, or none.
    private void ShowSearch()
    {
        SearchLayer.Content = App.SearchBox is { } box ? new SearchBox(App, box) : null;
        if (App.SearchBox is not null) return;
        // Closed, the field's focus goes to the first control in the window, the sidebar's Search, which would answer Space and Enter itself. The
        // page takes it instead: the one under the box now, and the one its row opens, which comes after the box has gone.
        Screen.GiveKeyboardToPage();
        DispatcherQueue.TryEnqueue(Screen.GiveKeyboardToPage);
    }

    /// The appearance on screen: WinUI's own controls follow `RequestedTheme`, the app's colours follow the palette.
    public void ApplyAppearance()
    {
        Root.RequestedTheme = App.Appearance switch { AppAppearance.Light => ElementTheme.Light, AppAppearance.Dark => ElementTheme.Dark, _ => ElementTheme.Default };
        Palette.Apply(Root.ActualTheme == ElementTheme.Dark);
    }
}

/// The library window: the sidebar on the window's base, and the section in one inset panel beside it (Linear's and Arc's layout).
public sealed partial class LibraryScreen : Grid
{
    private readonly AppModel app;
    private readonly ResizableSplit split;
    private readonly Grid panelArea = new();
    private readonly Border panel;
    private readonly StackPanel notices = new() { Spacing = 8 };
    private readonly ContentPresenter section = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch, VerticalContentAlignment = VerticalAlignment.Stretch };
    private readonly PageKeyboard keyboard;
    public IconButton SidebarToggle { get; }
    public AppSidebar Sidebar { get; }

    public LibraryScreen(AppModel app)
    {
        this.app = app;
        Sidebar = new AppSidebar(app);
        // The rim is drawn over the page, as SwiftUI's strokeBorder overlay is, so it takes no width from the page's margins.
        var page = new CardPopoverHost();
        page.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        page.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        // The notices that concern the whole app (your progress file) stand over the page.
        Grid.SetRow(notices, 0);
        keyboard = new PageKeyboard(section);
        Grid.SetRow(keyboard, 1);
        page.Children.Add(notices);
        page.Children.Add(keyboard);
        var rim = new Border
        {
            BorderBrush = Palette.Line, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(Metrics.PanelRadius), IsHitTestVisible = false,
        };
        Grid.SetRowSpan(rim, 2);
        page.Children.Add(rim);
        // Sharing's own notices: a post live, one change asked, the goal's interview passed. A full solution covers the panel, and them.
        var shareNotices = new ShareNoticeStack(app);
        Grid.SetRowSpan(shareNotices, 2);
        page.Children.Add(shareNotices);
        panel = new Border { Background = Palette.Panel, CornerRadius = new CornerRadius(Metrics.PanelRadius), Child = page };
        // The panel's soft drop, drawn by the compositor under a shape of the panel's size.
        var shadowShape = new Rectangle { RadiusX = Metrics.PanelRadius, RadiusY = Metrics.PanelRadius, Fill = Palette.Panel };
        var shadowHost = new Grid();
        panelArea.Children.Add(shadowHost);
        panelArea.Children.Add(shadowShape);
        panelArea.Children.Add(panel);
        Motion.Shadow(shadowHost, shadowShape, () => Palette.PanelShadow.Color, 28, 6);
        split = new ResizableSplit(SidePanelWidth.Sidebar, panelArea, Sidebar, () => app.Defaults.SidebarWidth, width =>
        {
            app.Defaults.SidebarWidth = width;
            if (!app.Options.IsTour) app.Defaults.Save();
        }, stripTop: Metrics.ToolbarHeight);
        Children.Add(split);
        SidebarToggle = new IconButton("sidebar.left", "Hide the sidebar", ToggleSidebar, help: "Hide the sidebar (Ctrl+Shift+S)");
        ShowSidebar(app.Defaults.ShowSidebar);
        app.PropertyChanged += Changed;
        app.PropertyChanged += Dialogs;
        SheetDialog.Showing += () => pageUnderSheet = section.Content;
        SheetDialog.Gone += SheetGone;
        // What was asked for before the window was there (the welcome at a first launch) comes up now.
        Loaded += async (_, _) =>
        {
            if (XamlRoot is not { } root) return;
            app.XamlRoot = root;
            // The window would start on its first control, the sidebar's Search, which Space and Enter press.
            DispatcherQueue.TryEnqueue(GiveKeyboardToPage);
            await AccountSheets.ShowPending(app, root);
        };
        ShowSection();
        ShowNotices();
    }

    private void Changed(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(AppModel.Place))
        {
            ShowSection();
            keyboard.Rename(app.PageTitle);
        }
        // The catalog opened, or a tour's stop holds the page loading: the page, or its skeleton, in its place.
        if (e.PropertyName is nameof(AppModel.CatalogWait) && (section.Content is CatalogWaitView || app.CatalogWait is not null && WaitingShape() is not null)) ShowSection();
        if (e.PropertyName is nameof(AppModel.UserNotice) or nameof(AppModel.UpdateStatus) or nameof(AppModel.UpdateBannerDismissed) or nameof(AppModel.LinkNote)) ShowNotices();
        // A goal that appears or goes changes what Home is: the page shows it again.
        if (e.PropertyName is nameof(AppModel.Progress) && app.CurrentSection == AppModel.Section.Home && !app.ShowsHome) app.SettleHome();
    }

    private void ToggleSidebar()
    {
        app.Defaults.ShowSidebar = !app.Defaults.ShowSidebar;
        if (!app.Options.IsTour) app.Defaults.Save();
        ShowSidebar(app.Defaults.ShowSidebar);
    }

    private void ShowSidebar(bool shows)
    {
        split.ShowsSide = shows;
        // With the sidebar hidden the top row sits over the panel's corner: the panel starts below that row instead.
        panelArea.Margin = new Thickness(shows ? 0 : Metrics.Gutter, shows ? Metrics.Gutter : Metrics.ToolbarHeight, Metrics.Gutter, Metrics.Gutter);
        PlaceNotices();
        AutomationProperties.SetName(SidebarToggle, shows ? "Hide the sidebar" : "Show the sidebar");
        ToolTipService.SetToolTip(SidebarToggle, shows ? "Hide the sidebar (Ctrl+Shift+S)" : "Show the sidebar (Ctrl+Shift+S)");
    }

    public void ToggleSidebarFromKeyboard() => ToggleSidebar();

    /// The keyboard to the page on screen, when nothing is over it.
    public void GiveKeyboardToPage()
    {
        if (app.IsPageCovered || app.FullSolution is not null || !app.CanStartSomethingNew) return;
        keyboard.Take(app.OpenCardID is { } card && !app.IsOnQuestionPage && app.Entry(card) is { } entry ? entry.Title : app.PageTitle);
    }

    /// The page a dialog came up over.
    private object? pageUnderSheet;

    /// A sheet that opens a page, New list's or Delete's, leaves the button it came from behind: closing, it would hand the keyboard to the
    /// window's first control, a sidebar button. The page it opened has it instead, once the dialog has let go.
    private void SheetGone()
    {
        if (!ReferenceEquals(section.Content, pageUnderSheet)) DispatcherQueue.TryEnqueue(GiveKeyboardToPage);
    }

    /// The control that has the keyboard changed. One that went with a row or a page leaves it to the page.
    public void KeyboardMoved(DependencyObject to) { if (keyboard.WasLeft(to)) GiveKeyboardToPage(); }

    /// The notices that concern the whole app: your progress file, and a newer version.
    private void ShowNotices()
    {
        notices.Children.Clear();
        if (app.LinkNote is { } note)
        {
            var ok = new OpenGrindButton(OpenGrindButton.Words("OK", OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small), OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small);
            ok.Click += (_, _) => app.LinkNote = null;
            notices.Children.Add(new NoticeBar(NoticeBar.ToneKind.Quiet, note, ok));
        }
        if (app.UserNotice is { } notice)
        {
            var actions = new List<UIElement>();
            if (!app.ProgressIsReadOnly)
            {
                var ok = new OpenGrindButton(OpenGrindButton.Words("OK", OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small), OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small);
                ok.Click += (_, _) => app.UserNotice = null;
                actions.Add(ok);
            }
            else if (app.Updater.CanUpdate)
            {
                var update = new OpenGrindButton(OpenGrindButton.Words("Update", OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small), OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small);
                update.Click += (_, _) => app.Updater.CheckNow();
                actions.Add(update);
            }
            notices.Children.Add(new NoticeBar(NoticeBar.ToneKind.Warning, notice, [.. actions]));
        }
        if (UpdateBanner.Shows(app)) notices.Children.Add(new UpdateBanner(app));
        PlaceNotices();
    }

    /// With the sidebar shown the panel's top is in the window's top row, where Windows' caption buttons sit at the right end: the notices keep
    /// clear of them, so a banner's buttons are never one slip from minimize.
    private void PlaceNotices()
    {
        var right = split.ShowsSide ? Math.Max(24, RoomTopRow.CaptionReserve - Metrics.Gutter) : 24;
        notices.Margin = notices.Children.Count > 0 ? new Thickness(24, 16, right, 0) : new Thickness(0);
    }

    /// The section's page, or the page pushed on it, in place of the last one with no transition.
    private void ShowSection()
    {
        if (app.CatalogWait is { } wait && WaitingShape() is { } shape)
        {
            section.Content = new CatalogWaitView(wait, shape);
            return;
        }
        section.Content = app.Path.Count > 0 ? RoutePage(app.Path[^1]) : app.CurrentSection switch
        {
            // With a goal Home is gone: `SettleHome` moves to the Goal page as soon as the goal appears.
            AppModel.Section.Home => app.ShowsHome ? new HomeScreen(app) : new Grid(),
            AppModel.Section.Explore => new ExploreScreen(app),
            AppModel.Section.Lists => new ListsView(app),
            AppModel.Section.Companies => new CompaniesView(app),
            AppModel.Section.Feed => new FeedView(app),
            AppModel.Section.History => new HistoryStack(app),
            AppModel.Section.Share => new ShareView(app),
            AppModel.Section.Settings => new SettingsScreen(app),
            var other => Pending(other.Title(), other.SystemImage()),
        };
    }

    /// The skeleton a page shows while the catalog opens, shaped like the page; null for a page that doesn't read the catalog, and for Home,
    /// which stands as it will be with its rows still coming.
    private LoadingSkeleton.ShapeType? WaitingShape()
    {
        if (app.Path.Count > 0)
        {
            return app.Path[^1] switch
            {
                AppModel.Route.List or AppModel.Route.Company => LoadingSkeleton.ShapeType.Rows,
                _ => LoadingSkeleton.ShapeType.Page,
            };
        }
        return app.CurrentSection switch
        {
            AppModel.Section.Lists => LoadingSkeleton.ShapeType.Cards,
            AppModel.Section.Explore => LoadingSkeleton.ShapeType.Table,
            AppModel.Section.Companies or AppModel.Section.Feed => LoadingSkeleton.ShapeType.Rows,
            _ => null,
        };
    }

    /// A page pushed on a section. Pages not ported yet say so, under a way back, and never fail.
    private UIElement RoutePage(AppModel.Route route) => route switch
    {
        AppModel.Route.Company c => new CompanyScreen(app, c.Id),
        AppModel.Route.Experience e => new ExperienceView(app, e.Id),
        AppModel.Route.Question q => new QuestionView(app, q.Id),
        AppModel.Route.SystemDesignQuestion s => new SystemDesignQuestionView(app, s.Id),
        AppModel.Route.Story s => new StoryPage(app, s.Id),
        AppModel.Route.List l => new ListDetailView(app, l.Id),
        _ => Pending("This page", "doc", withBack: true),
    };

    private UIElement Pending(string title, string systemImage, bool withBack = false)
    {
        var empty = new EmptyDetail(title, systemImage, "This page isn't on Windows yet. It comes with the next part of the port.");
        if (!withBack) return empty;
        var grid = new Grid();
        grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        grid.Children.Add(new PageHeader(app));
        Grid.SetRow(empty, 1);
        grid.Children.Add(empty);
        return grid;
    }

    /// What the list and goal flows ask a dialog for: shown over the window, one at a time.
    private async void Dialogs(object? sender, PropertyChangedEventArgs e)
    {
        if (XamlRoot is not { } root) return;
        app.XamlRoot = root;
        if (e.PropertyName is nameof(AppModel.IsSignInPresented) or nameof(AppModel.PlanSheet) or nameof(AppModel.IsKeySheetPresented) or nameof(AppModel.AddVoice)
            or nameof(AppModel.PlanBuy) or nameof(AppModel.IsSignOutConfirmPresented) or nameof(AppModel.LinkConflict))
            await AccountSheets.ShowPending(app, root);
        else if (e.PropertyName == nameof(AppModel.ListSheet) && app.ListSheet is not null) await ListSheetHost.Show(app, root);
        else if (e.PropertyName == nameof(AppModel.AsksToClearGoal) && app.AsksToClearGoal) await ClearGoalDialog.Show(app, root);
    }
}

/// What "Sign out on this computer?" says: the plan isn't cancelled, and who to sign in as to use it again.
public static class SignOutWords
{
    public static string Message(AppModel app)
    {
        if (!app.OffersPlan || app.Account is not { } account)
            return "Your progress stays on this PC. Anything waiting to send is sent when you sign in again.";
        var name = AccountWords.LoginName(account, AccountWords.SignedInWith(account)) ?? AccountWords.Name(account);
        return $"Your plan isn't cancelled. Sign in as {name} on any computer to use it.";
    }
}

/// "Use my own key" over a room, which holds Settings: Keys as a sheet, as a paused room's Open Keys does.
public sealed partial class KeySheetView : UserControl, ISheetView
{
    private readonly Action close;

    public KeySheetView(AppModel app, Action close)
    {
        this.close = close;
        var pane = new SettingsPaneView(app, SettingsPane.Keys);
        var note = Ui.Text("Your own keys are used from the next session.", 12, Palette.Label3);
        note.VerticalAlignment = VerticalAlignment.Center;
        var done = new OpenGrindButton(OpenGrindButton.Words("Done", OpenGrindButton.Kind.Primary, OpenGrindButton.Size.Medium), OpenGrindButton.Kind.Primary, OpenGrindButton.Size.Medium);
        done.Click += (_, _) => close();
        var foot = new Grid { Padding = new Thickness(14) };
        foot.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        foot.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        Grid.SetColumn(done, 1);
        foot.Children.Add(note);
        foot.Children.Add(done);
        var grid = new Grid { Width = 720, Height = 600, Background = Palette.Panel };
        grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        var bottom = new StackPanel();
        bottom.Children.Add(Hairline.Make());
        bottom.Children.Add(foot);
        Grid.SetRow(bottom, 1);
        grid.Children.Add(pane);
        grid.Children.Add(bottom);
        Content = grid;
        IsTabStop = false;
    }

    public void Cancel() => close();
    public void Confirm() { }
    public void Opened() { }
}

/// The brand, Share your interview, the places, Settings, and where the catalog stands.
public sealed partial class AppSidebar : Grid
{
    private readonly AppModel app;
    private readonly StackPanel rows = new() { Spacing = 2 };
    private readonly Dictionary<AppModel.Section, SidebarRow> byPlace = [];
    private readonly SidebarRow settings;
    /// The voice download's line, above the footer, while there is something to say about it.
    private readonly ContentPresenter voiceLine = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch };

    /// The sidebar's buttons and fields, for the title bar: the rest of it is empty space that moves the window.
    public List<FrameworkElement> Interactive { get; } = [];

    public AppSidebar(AppModel app)
    {
        this.app = app;
        Padding = new Thickness(12, 0, 12, 0);
        RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

        var open = Ui.Text("Open", 15, Palette.Label, FontWeights.SemiBold);
        var grind = new Microsoft.UI.Xaml.Documents.Run { Text = "Grind", Foreground = Palette.Label3 };
        open.Inlines.Add(grind);
        open.CharacterSpacing = Font.Tracking(-0.3, 15);
        open.VerticalAlignment = VerticalAlignment.Center;
        var brand = Ui.Row(10, new BrandMark(22), open);
        brand.Margin = new Thickness(10, Metrics.ToolbarHeight + 10, 0, 14);
        AutomationProperties.SetName(brand, "OpenGrind");
        Add(brand, 0);

        var search = new SidebarSearchRow(app.OpenSearch) { Margin = new Thickness(2, 0, 2, 8) };
        Add(search, 1);
        Interactive.Add(search);

        var share = new ShareButton(() => app.Go(AppModel.Section.Share)) { Margin = new Thickness(2, 0, 2, 12) };
        Add(share, 2);
        Interactive.Add(share);

        // With a goal its tile stands where Home was, and the rows move down under it.
        rows.Children.Add(goalHost);
        foreach (var place in SectionWords.Navigation)
        {
            var row = new SidebarRow(place.Title(), place.SystemImage(), null, () => app.Go(place));
            byPlace[place] = row;
            rows.Children.Add(row);
            Interactive.Add(row);
        }
        rows.Children.Add(pinnedHost);
        var scroller = new ScrollViewer { Content = rows, VerticalScrollBarVisibility = ScrollBarVisibility.Hidden, VerticalAlignment = VerticalAlignment.Top };
        Add(scroller, 3);

        settings = new SidebarRow("Settings", "gearshape", null, () => app.Go(AppModel.Section.Settings));
        byPlace[AppModel.Section.Settings] = settings;
        var foot = new StackPanel();
        foot.Children.Add(settings);
        var account = new SidebarAccountRow(app) { Margin = new Thickness(0, 4, 0, 0) };
        foot.Children.Add(account);
        Interactive.Add(account);
        foot.Children.Add(voiceLine);
        Add(foot, 4);
        Interactive.Add(settings);

        var footer = new SidebarFooter(app) { Margin = new Thickness(2, 14, 2, 14) };
        Add(footer, 5);
        Interactive.AddRange(footer.Interactive);

        app.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName is nameof(AppModel.SidebarLit)) { Light(); LightGoal(); }
            if (e.PropertyName is nameof(AppModel.SpeechDownloads)) VoiceDownload();
            if (e.PropertyName is nameof(AppModel.CatalogRevision)) Count();
            if (e.PropertyName is nameof(AppModel.CatalogRevision) or nameof(AppModel.Progress)) { Count(); GoalAndPinned(); }
        };
        Light();
        Count();
        GoalAndPinned();
    }

    private readonly ContentPresenter goalHost = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch };
    private readonly StackPanel pinnedHost = new() { Spacing = 2 };
    private readonly Dictionary<string, PinnedListRow> pinnedRows = [];
    private SidebarGoal? goalTile;
    private readonly List<FrameworkElement> dynamicInteractive = [];

    /// The goal's tile where Home was, Home only while there is no goal, and what you pinned under the places.
    private void GoalAndPinned()
    {
        foreach (var element in dynamicInteractive) Interactive.Remove(element);
        dynamicInteractive.Clear();
        if (app.Progress.Goal is { } goal)
        {
            goalTile = new SidebarGoal(app, goal) { Margin = new Thickness(0, 0, 0, 10) };
            goalHost.Content = goalTile;
            goalHost.Visibility = Visibility.Visible;
            dynamicInteractive.Add(goalTile);
        }
        else
        {
            goalTile = null;
            goalHost.Content = null;
            // Collapsed, so the rows' spacing doesn't put 2 points above Home that the Mac's list doesn't have.
            goalHost.Visibility = Visibility.Collapsed;
        }
        if (byPlace.TryGetValue(AppModel.Section.Home, out var home)) home.Visibility = app.ShowsHome ? Visibility.Visible : Visibility.Collapsed;
        pinnedHost.Children.Clear();
        pinnedRows.Clear();
        var pinned = app.SidebarPinnedLists;
        if (pinned.Count > 0)
        {
            var label = new SectionLabel("Pinned") { Margin = new Thickness(10, 22, 0, 8) };
            pinnedHost.Children.Add(label);
            foreach (var list in pinned)
            {
                var (solved, total) = app.CatalogProgress(list);
                var row = new PinnedListRow(app.ShortName(list), solved, total, app.LitPinnedList == list.Id, () => app.GoPinned(new AppModel.Route.List(list.Id), AppModel.Section.Lists));
                var menu = new MenuFlyout();
                var open = new MenuFlyoutItem { Text = "Open" };
                open.Click += (_, _) => app.GoPinned(new AppModel.Route.List(list.Id), AppModel.Section.Lists);
                var unpin = new MenuFlyoutItem { Text = "Unpin" };
                unpin.Click += (_, _) => app.TogglePinnedList(list.Id);
                menu.Items.Add(open);
                menu.Items.Add(unpin);
                if (list.IsMine)
                {
                    menu.Items.Add(new MenuFlyoutSeparator());
                    var rename = new MenuFlyoutItem { Text = "Rename…", IsEnabled = !app.ProgressIsReadOnly };
                    rename.Click += (_, _) => app.ListSheet = new ListSheet.Rename(list.Id);
                    menu.Items.Add(rename);
                }
                row.ContextFlyout = menu;
                pinnedRows[list.Id] = row;
                pinnedHost.Children.Add(row);
                dynamicInteractive.Add(row);
            }
        }
        pinnedHost.Visibility = pinnedHost.Children.Count > 0 ? Visibility.Visible : Visibility.Collapsed;
        Interactive.AddRange(dynamicInteractive);
        LightGoal();
    }

    private void LightGoal()
    {
        if (goalTile is not null) goalTile.Selected = app.LitGoal;
    }

    /// The line shows from the first moment the voice download has something to say, and goes when it has not (`SpeechDownloads.Voice` is `Idle`).
    private void VoiceDownload()
    {
        var shows = app.SpeechDownloadsIfMade is { } downloads && downloads.Voice is not SpeechDownloads.VoiceState.Idle;
        if (shows && voiceLine.Content is null)
        {
            var line = new VoiceDownloadLine(app.SpeechDownloadsIfMade!, () => app.ShowSettings(SettingsPane.Voice));
            voiceLine.Content = line;
            Interactive.Add(line);
        }
        else if (!shows && voiceLine.Content is VoiceDownloadLine gone)
        {
            voiceLine.Content = null;
            Interactive.Remove(gone);
        }
    }

    private void Add(FrameworkElement element, int row)
    {
        SetRow(element, row);
        Children.Add(element);
    }

    private void Light()
    {
        foreach (var (place, row) in byPlace) row.Selected = app.SidebarLit == place;
        foreach (var (list, row) in pinnedRows) row.Selected = app.LitPinnedList == list;
    }

    /// A section's count, or none: a zero says nothing a person needs.
    private void Count()
    {
        foreach (var (place, row) in byPlace)
        {
            int? count = place switch
            {
                AppModel.Section.Explore => app.Repo?.QuestionCount,
                AppModel.Section.Lists => app.AllLists.Count,
                AppModel.Section.Companies => app.CompaniesWithQuestions.Count,
                AppModel.Section.History => app.History.Count(e => e.HasOwnRow),
                _ => null,
            };
            row.Count = count is > 0 ? count : null;
        }
    }
}

/// A pinned list in the sidebar: a ring of how far along it is, its name and the percent. It opens the list.
public sealed partial class PinnedListRow : PlainButton
{
    private readonly Border face;
    private readonly TextBlock name;
    private bool selected, hovering;

    public bool Selected
    {
        set { if (selected == value) return; selected = value; Paint(); }
    }

    public PinnedListRow(string title, int solved, int total, bool selected, Action action)
    {
        this.selected = selected;
        var fraction = total == 0 ? 0 : (double)solved / total;
        var ring = new Grid { Width = 18, Height = 18, Margin = new Thickness(1, 0, 1, 0) };
        ListRing.Add(ring, 18, 2.4, Palette.Faded(Palette.Glyph3, 0.55), fraction > 0 ? Math.Max(0.06, fraction) : 0);
        name = Ui.Text(title, 12.5, Palette.Label2, FontWeights.Medium);
        name.MaxLines = 1;
        name.TextTrimming = TextTrimming.CharacterEllipsis;
        name.VerticalAlignment = VerticalAlignment.Center;
        name.Help(title);
        var row = new Grid { ColumnSpacing = 9 };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        Grid.SetColumn(name, 1);
        row.Children.Add(ring);
        row.Children.Add(name);
        if (total > 0)
        {
            var percent = Ui.Text($"{(int)Math.Round(fraction * 100)}%", 10.5, Palette.Label3, FontWeights.Medium, mono: true);
            percent.VerticalAlignment = VerticalAlignment.Center;
            Grid.SetColumn(percent, 2);
            row.Children.Add(percent);
        }
        face = new Border { Height = 30, Padding = new Thickness(10, 0, 10, 0), CornerRadius = new CornerRadius(8), BorderThickness = new Thickness(1), Child = row };
        Content = face;
        Click += (_, _) => action();
        AutomationProperties.SetName(this, title);
        Hover.Track(this, (h, _) => { hovering = h; Paint(); });
        Paint();
    }

    private void Paint()
    {
        name.Foreground = selected || hovering ? Palette.Label : Palette.Label2;
        face.Background = selected ? Palette.Panel : hovering ? Palette.Fill : null;
        face.BorderBrush = selected ? Palette.Line : null;
    }
}

/// "+ Share your interview" at the top of the sidebar: a secondary button with only its plus in the accent, so the page's own filled button
/// stays the one accent on screen.
public sealed partial class ShareButton : UserControl
{
    public ShareButton(Action action)
    {
        var plus = Ui.Image("plus", 11.5, Palette.AccentText);
        plus.FontWeight = FontWeights.Bold;
        var words = OpenGrindButton.Words("Share your interview", OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Medium);
        var button = new OpenGrindButton(Ui.Row(7, plus, words), OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Medium) { HorizontalAlignment = HorizontalAlignment.Stretch };
        button.Click += (_, _) => action();
        button.Help("Share the questions you were asked");
        Content = button;
        IsTabStop = false;
    }
}

/// A navigation row: 32 tall, icon and label, a mono count on the right. Selected, it is a raised tile with a hairline, the way the panel
/// beside it is.
public sealed partial class SidebarRow : PlainButton
{
    private readonly Border tile;
    private readonly TextBlock icon;
    private readonly TextBlock title;
    private readonly TextBlock count;
    private readonly bool onBase;
    private readonly Microsoft.UI.Xaml.Shapes.Rectangle? shadowShape;
    private readonly Grid? shadowHost;
    private bool selected, hovering;

    public SidebarRow(string title, string systemImage, int? count, Action action, bool onBase = true)
    {
        this.onBase = onBase;
        icon = Ui.Image(systemImage, 14, Palette.Label2);
        icon.Width = 20;
        this.title = Ui.Text(title, 13, Palette.Label2, FontWeights.Medium);
        this.title.VerticalAlignment = VerticalAlignment.Center;
        this.count = Ui.Text("", 11, Palette.Label3, FontWeights.Medium, mono: true);
        this.count.VerticalAlignment = VerticalAlignment.Center;
        var row = new Grid { ColumnSpacing = 10 };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        Grid.SetColumn(this.title, 1);
        Grid.SetColumn(this.count, 2);
        row.Children.Add(icon);
        row.Children.Add(this.title);
        row.Children.Add(this.count);
        tile = new Border { Height = 32, CornerRadius = new CornerRadius(8), Padding = new Thickness(10, 0, 10, 0), Child = row, BorderThickness = new Thickness(1) };
        // On the base the lit row has the panel's faint lift under it (2 points of blur, 1 down).
        var stack = new Grid();
        if (onBase)
        {
            shadowShape = new Microsoft.UI.Xaml.Shapes.Rectangle { RadiusX = 8, RadiusY = 8, Fill = Palette.Panel, Opacity = 0 };
            shadowHost = new Grid { Opacity = 0 };
            stack.Children.Add(shadowHost);
            stack.Children.Add(shadowShape);
            Motion.Shadow(shadowHost, shadowShape, () => Palette.PanelShadow.Color, 4, 1);
        }
        stack.Children.Add(tile);
        Content = stack;
        Count = count;
        Click += (_, _) => action();
        AutomationProperties.SetName(this, title);
        Hover.Track(this, (h, _) => { hovering = h; Paint(); });
        Paint();
    }

    public int? Count
    {
        set => count.Text = value is { } n ? n.ToString("N0", System.Globalization.CultureInfo.InvariantCulture) : "";
    }

    public bool Selected
    {
        get => selected;
        set { selected = value; Paint(); }
    }

    private void Paint()
    {
        icon.Foreground = selected ? Palette.Label : Palette.Label2;
        title.Foreground = selected || hovering ? Palette.Label : Palette.Label2;
        tile.Background = selected ? (onBase ? Palette.Panel : Palette.Raised) : hovering ? Palette.Fill : null;
        tile.BorderBrush = selected ? Palette.Line : null;
        if (shadowHost is not null) shadowHost.Opacity = selected ? 1 : 0;
    }
}

/// Whether the catalog is current, with a dot, and the appearance switch. The dot and its words are a button that checks again.
public sealed partial class SidebarFooter : Grid
{
    private readonly AppModel app;
    private readonly ContentPresenter dot = new() { Width = 12 };
    private readonly TextBlock words;
    private readonly PlainButton check = new();
    public List<FrameworkElement> Interactive { get; } = [];

    public SidebarFooter(AppModel app)
    {
        this.app = app;
        ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        words = Ui.Text("", 11.5, Palette.Label3, FontWeights.Medium);
        words.VerticalAlignment = VerticalAlignment.Center;
        words.TextTrimming = TextTrimming.CharacterEllipsis;
        var row = Ui.Row(6, dot, words);
        row.Padding = new Thickness(0, 4, 4, 4);
        check.Content = row;
        check.HorizontalAlignment = HorizontalAlignment.Left;
        check.Click += async (_, _) => await app.SyncCatalog();
        Children.Add(check);
        var appearance = new AppearanceSwitch(app) { VerticalAlignment = VerticalAlignment.Center };
        SetColumn(appearance, 1);
        Children.Add(appearance);
        Interactive.Add(check);
        Interactive.Add(appearance);
        app.PropertyChanged += (_, e) => { if (e.PropertyName == nameof(AppModel.CatalogSync)) Show(); };
        Show();
    }

    private void Show()
    {
        var state = app.CatalogSync;
        words.Text = state.FooterText(app.SyncsCatalog);
        var color = state switch
        {
            CatalogSyncState.UpToDate => Palette.Positive,
            CatalogSyncState.Offline or CatalogSyncState.Failed => Palette.Warning,
            _ => Palette.Label3,
        };
        dot.Content = StatusDot.Make(color, 6, ringed: state is not CatalogSyncState.Syncing);
        check.IsEnabled = app.SyncsCatalog && state is not CatalogSyncState.Syncing;
        check.Opacity = 1;
        var help = state.FooterHelp(app.SyncsCatalog);
        ToolTipService.SetToolTip(check, help);
        AutomationProperties.SetName(check, $"Question updates: {words.Text}");
    }
}

/// Three icons in a small track: match the system, light, dark. The thumb slides between them on a spring.
public sealed partial class AppearanceSwitch : UserControl
{
    private static readonly (AppAppearance Value, string Title, string Image)[] options =
        [(AppAppearance.System, "Match the system", "desktopcomputer"), (AppAppearance.Light, "Light", "sun.max"), (AppAppearance.Dark, "Dark", "moon")];
    private readonly AppModel app;
    private readonly Border thumb = ThumbShape.Make(5);
    private readonly List<(PlainButton Button, TextBlock Glyph)> segments = [];
    public List<FrameworkElement> Buttons { get; } = [];

    public AppearanceSwitch(AppModel app)
    {
        this.app = app;
        thumb.Width = 22;
        thumb.Height = 20;
        thumb.HorizontalAlignment = HorizontalAlignment.Left;
        var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 1 };
        foreach (var option in options)
        {
            var glyph = Ui.Image(option.Image, 11, Palette.Label3);
            var button = new PlainButton { Width = 22, Height = 20, Content = glyph };
            button.Click += (_, _) => app.Appearance = option.Value;
            button.Help(option.Title);
            AutomationProperties.SetName(button, $"Appearance: {option.Title}");
            segments.Add((button, glyph));
            row.Children.Add(button);
        }
        var inner = new Grid();
        inner.Children.Add(thumb);
        inner.Children.Add(row);
        Content = new Border
        {
            Padding = new Thickness(2), Background = Palette.Sunken, BorderBrush = Palette.Line, BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(7), Child = inner,
        };
        IsTabStop = false;
        app.PropertyChanged += (_, e) => { if (e.PropertyName == nameof(AppModel.Appearance)) Show(animated: true); };
        Show(animated: false);
    }

    private void Show(bool animated)
    {
        var index = Array.FindIndex(options, o => o.Value == app.Appearance);
        for (var i = 0; i < segments.Count; i++) segments[i].Glyph.Foreground = i == index ? Palette.Label : Palette.Label3;
        var offset = new Vector3(index * 23, 0, 0);
        if (animated) Motion.SpringTranslate(thumb, offset);
        else Motion.Place(thumb, offset);
    }
}

/// A calm empty state for a detail column: a glyph on a soft tile, a title, one line.
/// A library page while the catalog isn't open yet: the orb while the question library is made, once, at a first launch; otherwise the page's
/// skeleton, after a moment.
public sealed partial class CatalogWaitView : UserControl
{
    public CatalogWaitView(CatalogWait wait, LoadingSkeleton.ShapeType shape)
    {
        Content = wait == CatalogWait.Building
            ? new LoadingOrb("Building your question library…", "This happens once and takes a few seconds.")
            : new LoadingSkeleton(shape);
    }
}

public sealed partial class EmptyDetail : UserControl
{
    public EmptyDetail(string title, string systemImage, string message)
    {
        var tile = new Border
        {
            Width = 52, Height = 52, CornerRadius = new CornerRadius(14), Background = Palette.Raised, BorderBrush = Palette.Line,
            BorderThickness = new Thickness(1), Child = Ui.Image(systemImage, 22, Palette.Label2), HorizontalAlignment = HorizontalAlignment.Center,
        };
        var head = Ui.Text(title, 16, Palette.Label, FontWeights.SemiBold);
        head.CharacterSpacing = Font.Tracking(-0.2, 16);
        var line = Ui.Text(message, 13, Palette.Label2);
        line.TextAlignment = TextAlignment.Center;
        line.TextWrapping = TextWrapping.Wrap;
        line.MaxWidth = 320;
        head.HorizontalAlignment = line.HorizontalAlignment = HorizontalAlignment.Center;
        var column = Ui.Column(12, tile, head, line);
        column.HorizontalAlignment = HorizontalAlignment.Center;
        column.VerticalAlignment = VerticalAlignment.Center;
        Content = column;
        IsTabStop = false;
    }
}
