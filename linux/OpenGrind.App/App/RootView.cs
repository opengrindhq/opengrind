using System.ComponentModel;
using System.Globalization;
using System.Numerics;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Styling;
using OpenGrind.Session;

namespace OpenGrind.App;

/// The main window's content: the library (sidebar on the window base, section in one inset panel beside it),
/// room/recovery/solution layers, search and modal sheet overlay layers, and top-right CSD caption layer.
public sealed class RootView : UserControl
{
    public const double SheetDim = 0.3;

    public AppModel App { get; }
    public LibraryScreen Screen { get; }

    private readonly Grid root = new() { Background = Palette.Base };
    private readonly ContentControl library = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch, VerticalContentAlignment = VerticalAlignment.Stretch };
    private readonly ContentControl solutionLayer = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch, VerticalContentAlignment = VerticalAlignment.Stretch };
    private readonly ContentControl room = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch, VerticalContentAlignment = VerticalAlignment.Stretch };
    private readonly ContentControl topRowItem = new()
    {
        HorizontalAlignment = HorizontalAlignment.Left,
        VerticalAlignment = VerticalAlignment.Top,
        Margin = new Thickness(Metrics.Gutter + 10, (Metrics.ToolbarHeight - 28) / 2.0, 0, 0),
    };
    private readonly ContentControl searchLayer = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch, VerticalContentAlignment = VerticalAlignment.Stretch };
    private readonly Border dimLayer = new()
    {
        Background = new SolidColorBrush(Palette.Rgba(0, 0, 0, SheetDim)),
        IsHitTestVisible = false,
        IsVisible = false,
    };
    private readonly Grid sheetLayer = new();
    private readonly ContentControl captionLayer = new()
    {
        HorizontalAlignment = HorizontalAlignment.Right,
        VerticalAlignment = VerticalAlignment.Top,
        IsHitTestVisible = false,
    };
    private readonly ContentControl captionChromeLayer = new()
    {
        HorizontalAlignment = HorizontalAlignment.Right,
        VerticalAlignment = VerticalAlignment.Top,
    };

    private SheetDialog? startSheet;
    private SheetDialog? helpSheet;
    private object? mountedRoom;
    private bool mountedRequiredUpdate;

    /// Overlay panel for modal sheets (`SheetDialog` / `AccountSheets`).
    public Panel SheetLayer => sheetLayer;

    /// The start sheet on screen, for tests and tour snapshots.
    public Control? StartSheetContent => startSheet?.Sheet;

    /// Help's start sheet on screen, for tests and tour snapshots.
    public Control? HelpSheetContent => helpSheet?.Sheet;

    /// True when real CSD caption buttons are already mounted in `captionChromeLayer`.
    public bool HasCaptionChrome => captionChromeLayer.Content is not null;

    /// Registered by M4 for InterviewScreen.
    internal static Func<InterviewModel, AppModel, Control>? MakeInterviewRoom { get; set; }

    /// Registered by Task 7 so Ctrl+K opens the real SearchBox overlay.
    internal static Func<AppModel, SearchBoxModel, Control>? MakeSearchBox { get; set; }

    public RootView(AppModel app)
    {
        App = app;
        App.SheetHost = sheetLayer;
        Screen = new LibraryScreen(app);
        library.Content = Screen;
        topRowItem.Content = Screen.SidebarToggle;

        root.Children.Add(library);
        root.Children.Add(solutionLayer);
        root.Children.Add(room);
        root.Children.Add(topRowItem);
        root.Children.Add(searchLayer);
        root.Children.Add(dimLayer);
        root.Children.Add(sheetLayer);
        root.Children.Add(captionLayer);
        root.Children.Add(captionChromeLayer);
        Content = root;

        if (app.IsRecovery) ShowRecovery();
        else ShowRoom();

        app.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(AppModel.Appearance)) ApplyAppearance();
            if (e.PropertyName == nameof(AppModel.SearchBox)) ShowSearch();
            if (e.PropertyName == nameof(AppModel.FullSolution)) ShowFullSolution();
            if (e.PropertyName == nameof(AppModel.Setup)) _ = ShowStartSheet();
            if (e.PropertyName == nameof(AppModel.HelpStart)) _ = ShowHelpStartSheet();
            if (e.PropertyName is nameof(AppModel.CurrentSection) or nameof(AppModel.Path) && App.FullSolution is not null) App.FullSolution = null;
            if (e.PropertyName == nameof(AppModel.TourShowsRecovery))
            {
                if (App.IsRecovery) ShowRecovery();
                else ShowRoom();
            }
            if (e.PropertyName is nameof(AppModel.Practice) or nameof(AppModel.Interview) or nameof(AppModel.SystemDesignPractice) or nameof(AppModel.UpdateStatus)) ShowRoom();
        };

        ActualThemeVariantChanged += (_, _) =>
        {
            if (App.Appearance == AppAppearance.System) ApplyAppearance();
        };
        ApplyAppearance();
        if (App.Setup is not null) _ = ShowStartSheet();
        if (App.HelpStart is not null) _ = ShowHelpStartSheet();
    }

    private async Task ShowStartSheet()
    {
        if (App.Setup is not { } setup)
        {
            startSheet?.Hide();
            startSheet = null;
            return;
        }
        var dialog = new SheetDialog(sheetLayer);
        dialog.Present(new StartSheet(setup, App));
        startSheet?.Hide();
        startSheet = dialog;
        if (!setup.IsHelp) AccountSheets.StartSheet = dialog;
        await dialog.ShowAsync();
        if (AccountSheets.StartSheet == dialog) AccountSheets.StartSheet = null;
        _ = AccountSheets.ShowPending(App, sheetLayer);
        if (startSheet == dialog)
        {
            startSheet = null;
            if (App.Setup == setup) App.CloseStartSheet();
        }
    }

    private async Task ShowHelpStartSheet()
    {
        if (App.HelpStart is not { } setup)
        {
            helpSheet?.Hide();
            helpSheet = null;
            return;
        }
        var dialog = new SheetDialog(sheetLayer);
        dialog.Present(new HelpStartSheet(setup, App));
        helpSheet?.Hide();
        helpSheet = dialog;
        await dialog.ShowAsync();
        if (helpSheet == dialog)
        {
            helpSheet = null;
            if (App.HelpStart == setup) await App.CloseHelpStart();
        }
    }

    /// Mounts the real CSD caption button strip (called by `MainWindow` when floating desktop CSD is active).
    internal void SetCaptionChrome(Control? strip) => captionChromeLayer.Content = strip;

    private void ShowRecovery()
    {
        mountedRoom = null;
        mountedRequiredUpdate = false;
        room.Content = new RecoveryView(App);
        library.IsVisible = false;
        Screen.IsVisible = false;
        topRowItem.IsVisible = false;
    }

    public void Dim(bool on) => dimLayer.IsVisible = on;

    public void ShowCaptionButtons(bool on) =>
        captionLayer.Content = on && !HasCaptionChrome ? CaptionArea.StandIn() : null;

    private void ShowRoom()
    {
        if (App.IsRecovery) return;
        if (App.ShowsRequiredUpdate)
        {
            if (mountedRequiredUpdate && room.Content is RequiredUpdateView) return;
            mountedRequiredUpdate = true;
            mountedRoom = null;
            room.Content = new RequiredUpdateView(App);
            library.IsVisible = false;
            Screen.IsVisible = false;
            topRowItem.IsVisible = false;
            return;
        }
        object? nextModel = App.Interview is { } interview && MakeInterviewRoom is not null ? interview
            : App.Practice is { } practice ? practice
            : App.SystemDesignPractice is { } design ? design
            : null;
        if (!mountedRequiredUpdate && ReferenceEquals(mountedRoom, nextModel))
            return;

        mountedRequiredUpdate = false;
        mountedRoom = nextModel;
        room.Content = nextModel switch
        {
            InterviewModel iv when MakeInterviewRoom is not null => MakeInterviewRoom(iv, App),
            PracticeModel pr => new PracticeScreen(pr, App),
            SystemDesignPractice sd => new SystemDesignScreen(sd, App),
            _ => null,
        };
        var inRoom = room.Content is not null;
        if (inRoom) App.FullSolution = null;
        library.IsVisible = !inRoom;
        Screen.IsVisible = !inRoom;
        topRowItem.IsVisible = !inRoom && App.FullSolution is null;
    }

    private void ShowFullSolution()
    {
        var solution = App.FullSolution;
        solutionLayer.Content = solution is null ? null : new FullSolutionWindow(App, solution);
        library.IsHitTestVisible = solution is null;
        var inRoom = room.Content is not null;
        topRowItem.IsVisible = solution is null && !inRoom && !App.IsRecovery;
    }

    private void ShowSearch() =>
        searchLayer.Content = App.SearchBox is { } box ? (MakeSearchBox?.Invoke(App, box) ?? new SearchBox(App, box)) : null;

    public void ApplyAppearance()
    {
        var variant = App.Appearance switch
        {
            AppAppearance.Light => ThemeVariant.Light,
            AppAppearance.Dark => ThemeVariant.Dark,
            _ => ThemeVariant.Default,
        };
        if (Application.Current is { } avaloniaApp) avaloniaApp.RequestedThemeVariant = variant;
        var isDark = App.Appearance switch
        {
            AppAppearance.Light => false,
            AppAppearance.Dark => true,
            _ => ActualThemeVariant == ThemeVariant.Dark || DesktopSettings.ColorScheme() == DesktopColorScheme.Dark,
        };
        Palette.Apply(isDark);
    }
}

/// The library window: the sidebar on the window's base, and the section in one inset panel beside it.
public sealed class LibraryScreen : Grid
{
    private readonly AppModel app;
    private readonly ResizableSplit split;
    private readonly Grid panelArea = new();
    private readonly Border panel;
    private readonly StackPanel notices = new() { Spacing = 8 };
    private readonly ContentControl section = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch, VerticalContentAlignment = VerticalAlignment.Stretch };

    public IconButton SidebarToggle { get; }
    public AppSidebar Sidebar { get; }

    /// Section and route builders registered by Tasks 6, 7, 8 and M5 as screens land.
    internal static Func<AppModel, Control>? MakeHome { get; set; }
    internal static Func<AppModel, Control>? MakeExplore { get; set; }
    internal static Func<AppModel, Control>? MakeLists { get; set; }
    internal static Func<AppModel, Control>? MakeCompanies { get; set; }
    internal static Func<AppModel, Control>? MakeFeed { get; set; }
    internal static Func<AppModel, Control>? MakeHistory { get; set; }
    internal static Func<AppModel, Control>? MakeShare { get; set; }
    internal static Func<AppModel, Control>? MakeSettings { get; set; }
    internal static Func<AppModel, AppModel.Route, Control?>? MakeRoutePage { get; set; }
    internal static Func<AppModel, Panel, Task>? ShowListSheet { get; set; }
    internal static Func<AppModel, Panel, Task>? ShowClearGoal { get; set; }

    public LibraryScreen(AppModel app)
    {
        this.app = app;
        Sidebar = new AppSidebar(app);

        var page = new Grid();
        page.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        page.RowDefinitions.Add(new RowDefinition(1, GridUnitType.Star));
        Grid.SetRow(notices, 0);
        Grid.SetRow(section, 1);
        page.Children.Add(notices);
        page.Children.Add(section);

        var rim = new Border
        {
            BorderBrush = Palette.Line,
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(Metrics.PanelRadius),
            IsHitTestVisible = false,
        };
        Grid.SetRowSpan(rim, 2);
        page.Children.Add(rim);

        var shareNotices = new ShareNoticeStack(app);
        Grid.SetRowSpan(shareNotices, 2);
        page.Children.Add(shareNotices);

        panel = new Border
        {
            Background = Palette.Panel,
            CornerRadius = new CornerRadius(Metrics.PanelRadius),
            ClipToBounds = true,
            BoxShadow = new BoxShadows(new BoxShadow { Blur = 28, OffsetY = 6, Color = Palette.PanelShadow.Color }),
            Child = page,
        };
        panelArea.Children.Add(panel);

        split = new ResizableSplit(
            SidePanelWidth.Sidebar,
            panelArea,
            Sidebar,
            () => app.Defaults.SidebarWidth,
            width =>
            {
                app.Defaults.SidebarWidth = width;
                if (!app.Options.IsTour) app.Defaults.Save();
            },
            stripTop: Metrics.ToolbarHeight);
        Children.Add(split);

        SidebarToggle = new IconButton("sidebar.left", "Hide the sidebar", ToggleSidebar, help: "Hide the sidebar (Ctrl+Shift+S)");
        ShowSidebar(app.Defaults.ShowSidebar);

        app.PropertyChanged += Changed;
        app.PropertyChanged += Dialogs;

        AttachedToVisualTree += async (_, _) =>
        {
            try { if (app.SheetHost is { } host) await AccountSheets.ShowPending(app, host); }
            catch (Exception e) { Log.Error($"Pending sheet failed: {e.Message}"); }
        };

        ShowSection();
        ShowNotices();
    }

    private void Changed(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(AppModel.Place)) ShowSection();
        if (e.PropertyName is nameof(AppModel.History) && app.CurrentSection == AppModel.Section.History && app.HistoryPath.Count > 0 && section.Content is not PracticeAttemptView) ShowSection();
        if (e.PropertyName is nameof(AppModel.CatalogWait) && (app.CatalogWait is not null || section.Content is CatalogWaitView)) ShowSection();
        if (e.PropertyName is nameof(AppModel.UserNotice) or nameof(AppModel.UpdateStatus) or nameof(AppModel.UpdateBannerDismissed)) ShowNotices();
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
        panelArea.Margin = new Thickness(shows ? 0 : Metrics.Gutter, shows ? Metrics.Gutter : Metrics.ToolbarHeight, Metrics.Gutter, Metrics.Gutter);
        PlaceNotices();
        AutomationProperties.SetName(SidebarToggle, shows ? "Hide the sidebar" : "Show the sidebar");
        SidebarToggle.Help(shows ? "Hide the sidebar (Ctrl+Shift+S)" : "Show the sidebar (Ctrl+Shift+S)");
    }

    public void ToggleSidebarFromKeyboard() => ToggleSidebar();

    private void ShowNotices()
    {
        notices.Children.Clear();
        if (app.UserNotice is { } notice)
        {
            var actions = new List<Control>();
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

    private void PlaceNotices()
    {
        var captionReserve = CaptionArea.ButtonsWidth > 0 ? CaptionArea.ButtonsWidth + CaptionArea.Gap : 0;
        var right = split.ShowsSide ? Math.Max(24, captionReserve - Metrics.Gutter) : 24;
        notices.Margin = notices.Children.Count > 0 ? new Thickness(24, 16, right, 0) : new Thickness(0);
    }

    private void ShowSection()
    {
        if (app.CatalogWait is { } wait && WaitingShape() is { } shape)
        {
            section.Content = new CatalogWaitView(wait, shape);
            return;
        }
        section.Content = app.Path.Count > 0 ? RoutePage(app.Path[^1]) : app.CurrentSection switch
        {
            AppModel.Section.Home => !app.ShowsHome ? new Grid() : MakeHome?.Invoke(app) ?? new HomeScreen(app),
            AppModel.Section.Explore => MakeExplore?.Invoke(app) ?? new ExploreScreen(app),
            AppModel.Section.Lists => MakeLists?.Invoke(app) ?? new ListsView(app),
            AppModel.Section.Companies => MakeCompanies?.Invoke(app) ?? new CompaniesView(app),
            AppModel.Section.Feed => MakeFeed?.Invoke(app) ?? Pending("Interview feed", "waveform.path.ecg"),
            AppModel.Section.History => MakeHistory?.Invoke(app) ?? HistoryView(),
            AppModel.Section.Share => MakeShare?.Invoke(app) ?? Pending("Share your interview", "plus"),
            AppModel.Section.Settings => MakeSettings?.Invoke(app) ?? new SettingsScreen(app),
            var other => Pending(other.Title(), other.SystemImage()),
        };
    }

    private Control HistoryView()
    {
        if (app.HistoryPath.Count == 0) return Pending("History", "clock.arrow.circlepath");
        var id = app.HistoryPath[^1];
        var entry = app.History.FirstOrDefault(e => e.Id == id);
        // Mount PracticeAttemptView immediately when the entry is a practice attempt OR hasn't landed in History yet
        // (FinishPractice calls OpenReport before ReloadHistory's background scan completes).
        return entry is null || entry.IsPractice
            ? new PracticeAttemptView(app, id)
            : Pending("History", "clock.arrow.circlepath");
    }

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
            AppModel.Section.Home or AppModel.Section.Lists => LoadingSkeleton.ShapeType.Cards,
            AppModel.Section.Explore => LoadingSkeleton.ShapeType.Table,
            AppModel.Section.Companies or AppModel.Section.Feed => LoadingSkeleton.ShapeType.Rows,
            _ => null,
        };
    }

    private Control RoutePage(AppModel.Route route)
    {
        if (MakeRoutePage?.Invoke(app, route) is { } custom) return custom;
        return route switch
        {
            AppModel.Route.List list when app.ShowsGoalPage(list.Id) && app.Progress.Goal is { } goal => new GoalPage(app, goal),
            AppModel.Route.List list => new ListDetailView(app, list.Id),
            AppModel.Route.Company company => new CompanyScreen(app, company.Id),
            AppModel.Route.Question question => new QuestionView(app, question.Id),
            AppModel.Route.SystemDesignQuestion sd => new SystemDesignQuestionView(app, sd.Id),
            AppModel.Route.Story story => new StoryPage(app, story.Id),
            _ => Pending("This page", "doc", withBack: true),
        };
    }

    private Control Pending(string title, string systemImage, bool withBack = false)
    {
        var empty = new EmptyDetail(title, systemImage, "This screen arrives in the next milestone of the Linux port.");
        if (!withBack) return empty;
        var grid = new Grid();
        grid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        grid.RowDefinitions.Add(new RowDefinition(1, GridUnitType.Star));
        grid.Children.Add(new PageHeader(app));
        Grid.SetRow(empty, 1);
        grid.Children.Add(empty);
        return grid;
    }

    private async void Dialogs(object? sender, PropertyChangedEventArgs e)
    {
        if (app.SheetHost is not { } host) return;
        try
        {
            if (e.PropertyName is nameof(AppModel.IsOnboardingPresented) or nameof(AppModel.IsSignInPresented) or nameof(AppModel.PlanSheet)
                or nameof(AppModel.IsKeySheetPresented) or nameof(AppModel.AddVoice) or nameof(AppModel.PlanBuy)
                or nameof(AppModel.IsSignOutConfirmPresented) or nameof(AppModel.LinkConflict))
            {
                await AccountSheets.ShowPending(app, host);
            }
            else if (e.PropertyName == nameof(AppModel.ListSheet) && app.ListSheet is not null)
            {
                if (ShowListSheet is not null) await ShowListSheet(app, host);
                else await ListSheetHost.Show(app, host);
            }
            else if (e.PropertyName == nameof(AppModel.AsksToClearGoal) && app.AsksToClearGoal)
            {
                if (ShowClearGoal is not null) await ShowClearGoal(app, host);
                else await ClearGoalDialog.Show(app, host);
            }
        }
        catch (Exception ex)
        {
            Log.Error($"Dialog failed: {ex.Message}");
        }
    }
}

/// "Use my own key" over a room, holding Settings: Keys as a modal sheet.
public sealed class KeySheetView : UserControl, ISheetView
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
        var footRow = new Grid();
        footRow.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        footRow.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        Grid.SetColumn(done, 1);
        footRow.Children.Add(note);
        footRow.Children.Add(done);
        var foot = new Border { Padding = new Thickness(14), Child = footRow };

        var grid = new Grid { Width = 720, Height = 600, Background = Palette.Panel };
        grid.RowDefinitions.Add(new RowDefinition(1, GridUnitType.Star));
        grid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        var bottom = new StackPanel();
        bottom.Children.Add(Hairline.Make());
        bottom.Children.Add(foot);
        Grid.SetRow(bottom, 1);
        grid.Children.Add(pane);
        grid.Children.Add(bottom);
        Content = grid;
        Focusable = false;
    }

    public void Cancel() => close();
    public void Confirm() { }
    public void Opened() { }
}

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

/// The brand, search, Share your interview, navigation places, goal tile, pinned lists, Settings, account, and footer.
public sealed class AppSidebar : Grid
{
    private readonly AppModel app;
    private readonly StackPanel rows = new() { Spacing = 2 };
    private readonly Dictionary<AppModel.Section, SidebarRow> byPlace = [];
    private readonly SidebarRow settings;
    private readonly ContentControl voiceLine = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch };
    private readonly ContentControl goalHost = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch };
    private readonly StackPanel pinnedHost = new() { Spacing = 2 };
    private readonly List<Control> dynamicInteractive = [];
    private SidebarGoal? goalTile;

    public List<Control> Interactive { get; } = [];

    public AppSidebar(AppModel app)
    {
        this.app = app;
        Margin = new Thickness(12, 0, 12, 0);
        RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        RowDefinitions.Add(new RowDefinition(1, GridUnitType.Star));
        RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        RowDefinitions.Add(new RowDefinition(GridLength.Auto));

        var open = new TextBlock
        {
            FontSize = 15,
            FontWeight = FontWeight.SemiBold,
            FontFamily = Typefaces.Ui(15),
            LetterSpacing = -0.3,
            VerticalAlignment = VerticalAlignment.Center,
        };
        open.Inlines?.Add(new Run("Open") { Foreground = Palette.Label });
        open.Inlines?.Add(new Run("Grind") { Foreground = Palette.Label3 });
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

        rows.Children.Add(goalHost);
        foreach (var place in SectionWords.Navigation)
        {
            var row = new SidebarRow(place.Title(), place.SystemImage(), null, () => app.Go(place));
            byPlace[place] = row;
            rows.Children.Add(row);
            Interactive.Add(row);
        }
        rows.Children.Add(pinnedHost);
        var scroller = new ScrollViewer
        {
            Content = rows,
            VerticalScrollBarVisibility = ScrollBarVisibility.Hidden,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
            VerticalAlignment = VerticalAlignment.Top,
        };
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

    private void GoalAndPinned()
    {
        foreach (var element in dynamicInteractive) Interactive.Remove(element);
        dynamicInteractive.Clear();
        if (app.Progress.Goal is { } goal)
        {
            goalTile = new SidebarGoal(app, goal) { Margin = new Thickness(0, 0, 0, 10) };
            goalHost.Content = goalTile;
            goalHost.IsVisible = true;
            dynamicInteractive.Add(goalTile);
        }
        else
        {
            goalTile = null;
            goalHost.Content = null;
            goalHost.IsVisible = false;
        }
        if (byPlace.TryGetValue(AppModel.Section.Home, out var home)) home.IsVisible = app.ShowsHome;

        pinnedHost.Children.Clear();
        var pinned = app.SidebarPinnedLists;
        if (pinned.Count > 0)
        {
            pinnedHost.Children.Add(new SectionLabel("Pinned") { Margin = new Thickness(10, 22, 0, 8) });
            foreach (var list in pinned)
            {
                var (solved, total) = app.CatalogProgress(list);
                var row = new PinnedListRow(app.ShortName(list), solved, total, app.LitPinnedList == list.Id, () => app.GoPinned(new AppModel.Route.List(list.Id), AppModel.Section.Lists));
                var menu = new ContextMenu();
                var openItem = new MenuItem { Header = "Open" };
                openItem.Click += (_, _) => app.GoPinned(new AppModel.Route.List(list.Id), AppModel.Section.Lists);
                var unpinItem = new MenuItem { Header = "Unpin" };
                unpinItem.Click += (_, _) => app.TogglePinnedList(list.Id);
                menu.Items.Add(openItem);
                menu.Items.Add(unpinItem);
                if (list.IsMine)
                {
                    menu.Items.Add(new Separator());
                    var renameItem = new MenuItem { Header = "Rename…", IsEnabled = !app.ProgressIsReadOnly };
                    renameItem.Click += (_, _) => app.ListSheet = new ListSheet.Rename(list.Id);
                    menu.Items.Add(renameItem);
                }
                row.ContextMenu = menu;
                pinnedHost.Children.Add(row);
                dynamicInteractive.Add(row);
            }
        }
        pinnedHost.IsVisible = pinnedHost.Children.Count > 0;
        Interactive.AddRange(dynamicInteractive);
        LightGoal();
    }

    private void LightGoal()
    {
        if (goalTile is not null) goalTile.Selected = app.LitGoal;
    }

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

    private void Add(Control element, int row)
    {
        SetRow(element, row);
        Children.Add(element);
    }

    private void Light()
    {
        foreach (var (place, row) in byPlace) row.Selected = app.SidebarLit == place;
    }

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

public sealed class PinnedListRow : PlainButton
{
    private readonly Border face;
    private readonly TextBlock name;
    private bool selected, hovering;

    public PinnedListRow(string title, int solved, int total, bool selected, Action action)
    {
        this.selected = selected;
        var fraction = total == 0 ? 0 : (double)solved / total;
        var ring = new ProgressRing(fraction) { Width = 20 };
        name = Ui.Text(title, 12.5, Palette.Label2, FontWeight.Medium);
        name.MaxLines = 1;
        name.TextTrimming = TextTrimming.CharacterEllipsis;
        name.VerticalAlignment = VerticalAlignment.Center;
        name.Help(title);

        var row = new Grid { ColumnSpacing = 9 };
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        row.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        Grid.SetColumn(name, 1);
        row.Children.Add(ring);
        row.Children.Add(name);
        if (total > 0)
        {
            var percent = Ui.Text($"{(int)Math.Round(fraction * 100)}%", 10.5, Palette.Label3, FontWeight.Medium, mono: true);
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
        face.Background = selected ? Palette.Panel : hovering ? Palette.Fill : Brushes.Transparent;
        face.BorderBrush = selected ? Palette.Line : Brushes.Transparent;
    }
}

public sealed class ShareButton : UserControl
{
    public ShareButton(Action action)
    {
        var plus = Ui.Image("plus", 11.5, Palette.AccentText);
        plus.FontWeight = FontWeight.Bold;
        var words = OpenGrindButton.Words("Share your interview", OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Medium);
        var button = new OpenGrindButton(Ui.Row(7, plus, words), OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Medium)
        {
            HorizontalAlignment = HorizontalAlignment.Stretch,
        };
        button.Click += (_, _) => action();
        button.Help("Share the questions you were asked");
        Content = button;
        Focusable = false;
    }
}

public sealed class SidebarRow : PlainButton
{
    private readonly Border tile;
    private readonly TextBlock icon;
    private readonly TextBlock title;
    private readonly TextBlock count;
    private readonly bool onBase;
    private bool selected, hovering;

    public SidebarRow(string title, string systemImage, int? count, Action action, bool onBase = true)
    {
        this.onBase = onBase;
        icon = Ui.Image(systemImage, 14, Palette.Label2);
        icon.Width = 20;
        this.title = Ui.Text(title, 13, Palette.Label2, FontWeight.Medium);
        this.title.VerticalAlignment = VerticalAlignment.Center;
        this.count = Ui.Text("", 11, Palette.Label3, FontWeight.Medium, mono: true);
        this.count.VerticalAlignment = VerticalAlignment.Center;

        var row = new Grid { ColumnSpacing = 10 };
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        row.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        Grid.SetColumn(this.title, 1);
        Grid.SetColumn(this.count, 2);
        row.Children.Add(icon);
        row.Children.Add(this.title);
        row.Children.Add(this.count);

        tile = new Border
        {
            Height = 32,
            CornerRadius = new CornerRadius(8),
            Padding = new Thickness(10, 0, 10, 0),
            BorderThickness = new Thickness(1),
            Child = row,
        };
        Content = tile;
        Count = count;
        Click += (_, _) => action();
        AutomationProperties.SetName(this, title);
        Hover.Track(this, (h, _) => { hovering = h; Paint(); });
        Paint();
    }

    public int? Count
    {
        set => count.Text = value is { } n ? n.ToString("N0", CultureInfo.InvariantCulture) : "";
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
        tile.Background = selected ? (onBase ? Palette.Panel : Palette.Raised) : hovering ? Palette.Fill : Brushes.Transparent;
        tile.BorderBrush = selected ? Palette.Line : Brushes.Transparent;
        tile.BoxShadow = selected && onBase
            ? new BoxShadows(new BoxShadow { Blur = 4, OffsetY = 1, Color = Palette.PanelShadow.Color })
            : default;
    }
}

public sealed class SidebarFooter : Grid
{
    private readonly AppModel app;
    private readonly ContentControl dot = new() { Width = 12, VerticalAlignment = VerticalAlignment.Center };
    private readonly TextBlock words;
    private readonly PlainButton check = new();
    public List<Control> Interactive { get; } = [];

    public SidebarFooter(AppModel app)
    {
        this.app = app;
        ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));

        words = Ui.Text("", 11.5, Palette.Label3, FontWeight.Medium);
        words.VerticalAlignment = VerticalAlignment.Center;
        words.TextTrimming = TextTrimming.CharacterEllipsis;
        var row = Ui.Row(6, dot, words);
        row.Margin = new Thickness(0, 4, 4, 4);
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
        check.Help(state.FooterHelp(app.SyncsCatalog));
        AutomationProperties.SetName(check, $"Question updates: {words.Text}");
    }
}

public sealed class AppearanceSwitch : UserControl
{
    private static readonly (AppAppearance Value, string Title, string Image)[] Options =
        [(AppAppearance.System, "Match the system", "desktopcomputer"), (AppAppearance.Light, "Light", "sun.max"), (AppAppearance.Dark, "Dark", "moon")];

    private readonly AppModel app;
    private readonly Border thumb = ThumbShape.Make(5);
    private readonly List<(PlainButton Button, TextBlock Glyph)> segments = [];

    public AppearanceSwitch(AppModel app)
    {
        this.app = app;
        thumb.Width = 22;
        thumb.Height = 20;
        thumb.HorizontalAlignment = HorizontalAlignment.Left;
        var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 1 };
        foreach (var option in Options)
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
            Padding = new Thickness(2),
            Background = Palette.Sunken,
            BorderBrush = Palette.Line,
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(7),
            Child = inner,
        };
        Focusable = false;
        app.PropertyChanged += (_, e) => { if (e.PropertyName == nameof(AppModel.Appearance)) Show(animated: true); };
        Show(animated: false);
    }

    private void Show(bool animated)
    {
        var index = Math.Max(0, Array.FindIndex(Options, o => o.Value == app.Appearance));
        for (var i = 0; i < segments.Count; i++) segments[i].Glyph.Foreground = i == index ? Palette.Label : Palette.Label3;
        var offset = new Vector3(index * 23, 0, 0);
        if (animated) Motion.SpringTranslate(thumb, offset);
        else Motion.Place(thumb, offset);
    }
}

public sealed class CatalogWaitView : UserControl
{
    public CatalogWaitView(CatalogWait wait, LoadingSkeleton.ShapeType shape)
    {
        Content = wait == CatalogWait.Building
            ? new LoadingOrb("Building your question library…", "This happens once and takes a few seconds.")
            : new LoadingSkeleton(shape);
        Focusable = false;
    }
}

public sealed class EmptyDetail : UserControl
{
    public EmptyDetail(string title, string systemImage, string message)
    {
        var tile = new Border
        {
            Width = 52,
            Height = 52,
            CornerRadius = new CornerRadius(14),
            Background = Palette.Raised,
            BorderBrush = Palette.Line,
            BorderThickness = new Thickness(1),
            Child = Ui.Image(systemImage, 22, Palette.Label2),
            HorizontalAlignment = HorizontalAlignment.Center,
        };
        var head = Ui.Text(title, 16, Palette.Label, FontWeight.SemiBold);
        head.LetterSpacing = -0.2;
        head.HorizontalAlignment = HorizontalAlignment.Center;
        var line = Ui.Text(message, 13, Palette.Label2);
        line.TextAlignment = TextAlignment.Center;
        line.TextWrapping = TextWrapping.Wrap;
        line.MaxWidth = 320;
        line.HorizontalAlignment = HorizontalAlignment.Center;

        var column = Ui.Column(12, tile, head, line);
        column.HorizontalAlignment = HorizontalAlignment.Center;
        column.VerticalAlignment = VerticalAlignment.Center;
        Content = column;
        Focusable = false;
    }
}
