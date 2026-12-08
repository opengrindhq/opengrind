// Ported whole.
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using OpenGrind.Core;
using OpenGrind.Dossier;
using OpenGrind.Session;

namespace OpenGrind.App;

/// A question page's solution, wherever on the page it is read: in the Solutions tab or across the whole window.
public sealed record PageSolution(string Title, PageSolution.Kind KindValue, SolutionPlace Place)
{
    public abstract record Kind
    {
        public sealed record SystemDesign(SystemDesignChapterHTML Chapter) : Kind;
        public sealed record Build(CatalogEntry Entry, CatalogQuestion Question, BuildChapter Chapter) : Kind;
        /// A Codebase question's chapter and reference, from what it holds back.
        public sealed record Codebase(CatalogEntry Entry, CodebaseHeldBack HeldBack) : Kind;
    }
}

/// Where a question page's solution is being read: a step, or all of them. The tab and the whole window share it, so they show the same
/// place. The page keeps it in its memo, so Back finds it as it was.
public sealed class SolutionPlace
{
    public const string StepKey = "solutionStep";
    public const string AllKey = "solutionAll";

    public int Step { get; set; }
    public bool ShowsAll { get; set; }

    /// The place the page last kept.
    public SolutionPlace(AppModel app)
    {
        Step = int.TryParse(app.Memo(StepKey), out var step) ? step : 1;
        ShowsAll = app.Memo(AllKey) == "1";
    }

    public void Keep(AppModel app)
    {
        app.SetMemo(StepKey, Step == 1 ? null : Step.ToString(System.Globalization.CultureInfo.InvariantCulture));
        app.SetMemo(AllKey, ShowsAll ? "1" : null);
    }
}

/// A question page's solution read a step at a time, as a practice room reads it, in the Solutions tab or across the whole window, at the
/// page's place in it.
public sealed partial class PageSolutionReader : UserControl
{
    private readonly AppModel app;
    private readonly PageSolution solution;
    /// Across the whole window, over the library; otherwise in the Solutions tab.
    private readonly bool fullWindow;
    private readonly Action<ExpandedFigure> expand;
    private readonly SolutionPageCache pages = new();

    public PageSolutionReader(AppModel app, PageSolution solution, bool fullWindow, Action<ExpandedFigure> expand)
    {
        this.app = app;
        this.solution = solution;
        this.fullWindow = fullWindow;
        this.expand = expand;
        // The tour picks a step and opens the whole window from the tab.
        if (QuestionTabRequest.Shared.SolutionStep is { } step && !fullWindow) solution.Place.Step = step;
        HorizontalContentAlignment = HorizontalAlignment.Stretch;
        VerticalContentAlignment = VerticalAlignment.Stretch;
        IsTabStop = false;
        Build();
        if (!fullWindow)
        {
            void Requested(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
            {
                if (e.PropertyName == nameof(QuestionTabRequest.OpensFullWindow) && QuestionTabRequest.Shared.OpensFullWindow) app.FullSolution = solution;
            }
            Loaded += (_, _) =>
            {
                QuestionTabRequest.Shared.PropertyChanged += Requested;
                if (QuestionTabRequest.Shared.OpensFullWindow) app.FullSolution = solution;
            };
            Unloaded += (_, _) => QuestionTabRequest.Shared.PropertyChanged -= Requested;
        }
    }

    /// Lines the step bar up with the tabs above it; across the window it sits in its panel as a room's does.
    private double Inset => fullWindow ? 20 : Metrics.PageMargin;

    private void Build()
    {
        switch (solution.KindValue)
        {
            case PageSolution.Kind.SystemDesign sd:
                Content = Reader(sd.Chapter.ReaderSteps, step => pages.Page($"{step ?? 0}", () => SystemDesignChapter.SolutionPage(sd.Chapter, step)), null);
                break;
            case PageSolution.Kind.Build build:
                // Formats are picked on the start sheet, which isn't on Windows yet: the chapter's first.
                if (build.Chapter.Format(null) is not { } shown)
                {
                    Content = NoSolutionYet.Make();
                    break;
                }
                var language = app.Defaults.SolutionLanguage;
                var approach = build.Question.Solutions?.Approaches.FirstOrDefault();
                var book = Solution(build.Chapter.Parts(shown), approach?.Files ?? [], approach?.Code ?? [], language);
                var steps = book.Steps.Select(s => new ChapterStep(s.Number, s.Title, s.Title)).ToList();
                var languages = Languages(approach?.Files ?? []);
                var controls = Ui.Row(10);
                // The page header's switch names the format; say it here when that switch is out of sight.
                if (fullWindow || build.Entry.Formats.Count <= 1)
                {
                    controls.Children.Add(Ui.Text(shown.Title, 12.5, Palette.Label2, FontWeights.Medium));
                }
                if (languages.Count > 1)
                {
                    controls.Children.Add(ChoiceTrack.Make(languages, book.Language, chosen =>
                    {
                        app.Defaults.SolutionLanguage = chosen;
                        if (!app.Options.IsTour) app.Defaults.Save();
                        Build();
                    }, ApproachSolution.Title, compact: true));
                }
                if (BuildSolution.LacksNote(language, book.Language) is { } note)
                {
                    var words = Ui.Text(note, 12, Palette.Label3);
                    words.MaxLines = 1;
                    controls.Children.Add(words);
                }
                foreach (FrameworkElement child in controls.Children) child.VerticalAlignment = VerticalAlignment.Center;
                Content = Reader(steps, step => pages.Page($"{RawEnumWord(shown)}/{book.Language}/{step ?? 0}", () => book.Page(step)), controls);
                break;
            case PageSolution.Kind.Codebase codebase:
                Content = CodebaseReader(codebase.Entry, codebase.HeldBack);
                break;
        }
    }

    private FrameworkElement CodebaseReader(CatalogEntry entry, CodebaseHeldBack heldBack)
    {
        static List<BuildChapter.Part> PartsOf(CodebaseHeldBack held, CodebaseFormat format) =>
            held.Chapter?.Formats.GetValueOrDefault(RawEnum.Of(format))?.Parts ?? [];
        var picked = app.CodebaseFormatFor(entry.Id, entry.CodebaseFormats);
        List<CodebaseFormat> candidates = picked is { } p ? [p, .. entry.CodebaseFormats] : [.. entry.CodebaseFormats];
        CodebaseFormat? shown = candidates.Where(f => PartsOf(heldBack, f).Count > 0).Select(f => (CodebaseFormat?)f).FirstOrDefault();
        if (shown is not { } format) return NoSolutionYet.Make();
        var language = app.Defaults.SolutionLanguage;
        var unfilled = PartsOf(heldBack, format);
        // The chapter names files and methods: it is read with the names of the language it is shown in.
        var shownLanguage = Solution(unfilled, heldBack.Reference.Files, heldBack.Reference.Code, language).Language;
        var rendered = PartsOf(heldBack.Rendered(RawEnum.Parse<CodeLanguage>(shownLanguage) ?? CodeLanguage.Python), format);
        var parts = rendered.Count > 0 ? rendered : unfilled;
        var book = Solution(parts, heldBack.Reference.Files, heldBack.Reference.Code, language);
        var steps = book.Steps.Select(s => new ChapterStep(s.Number, s.Title, s.Title)).ToList();
        var languages = Languages(heldBack.Reference.Files);
        var controls = Ui.Row(10);
        if (fullWindow || entry.CodebaseFormats.Count <= 1 || format != picked)
        {
            controls.Children.Add(Ui.Text(format.Title, 12.5, Palette.Label2, FontWeights.Medium));
        }
        if (languages.Count > 1)
        {
            controls.Children.Add(ChoiceTrack.Make(languages, book.Language, chosen =>
            {
                app.Defaults.SolutionLanguage = chosen;
                if (!app.Options.IsTour) app.Defaults.Save();
                Build();
            }, ApproachSolution.Title, compact: true));
        }
        foreach (FrameworkElement child in controls.Children) child.VerticalAlignment = VerticalAlignment.Center;
        return Reader(steps, step => pages.Page($"{RawEnum.Of(format)}/{book.Language}/{step ?? 0}", () => book.Page(step)), controls);
    }

    private static string RawEnumWord(BuildFormat format) => format.Id;

    private SolutionReader Reader(List<ChapterStep> steps, Func<int?, string> page, UIElement? controls)
    {
        var reader = new SolutionReader(steps, solution.Place.Step, solution.Place.ShowsAll, page, expand, Inset, arrowKeys: fullWindow, controls: controls,
            accessory: WindowSwitch());
        reader.PlaceChanged += (step, all) =>
        {
            solution.Place.Step = step;
            solution.Place.ShowsAll = all;
            solution.Place.Keep(app);
        };
        return reader;
    }

    /// Out to the whole window, and back to the page. The same button in the same place, its arrows turned.
    private IconButton WindowSwitch()
    {
        var button = new IconButton(fullWindow ? "arrow.down.right.and.arrow.up.left" : "arrow.up.left.and.arrow.down.right",
            fullWindow ? "Back to the page" : "Read across the whole window", () => app.FullSolution = fullWindow ? null : solution,
            help: fullWindow ? "Back to the page (Esc)" : null);
        return button;
    }

    /// A Build chapter in the reader's code language, with the reference project the question publishes: language word to path to source,
    /// and each language's entry source (the approach's `code`).
    public static BuildSolution Solution(List<BuildChapter.Part> parts, Dictionary<string, Dictionary<string, string>> reference, Dictionary<string, string> code,
        string language)
    {
        var languages = Languages(reference);
        var wanted = BuildChapter.CodeLanguage(language);
        var shown = languages.Contains(wanted) ? wanted : languages.Contains("python") ? "python" : languages[0];
        // The entry file is the one whose source is the approach's own code.
        var files = reference.GetValueOrDefault(shown);
        var entry = code.TryGetValue(shown, out var source) ? files?.FirstOrDefault(f => f.Value == source).Key : null;
        return new BuildSolution(parts, shown, files, entry);
    }

    /// The chapter's code languages the reference has; both when it says nothing.
    public static List<string> Languages(Dictionary<string, Dictionary<string, string>> reference)
    {
        var have = BuildChapter.CodeLanguages.Where(reference.ContainsKey).ToList();
        return have.Count == 0 ? [.. BuildChapter.CodeLanguages] : have;
    }
}

/// A question's solution across the whole window. The sidebar, the page's Back row, its title and its tabs step aside, as a practice room's
/// board does for its solution. Back, Esc or the same button bring the page back, on the same step.
public sealed partial class FullSolutionWindow : UserControl
{
    private readonly ContentPresenter over = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch, VerticalContentAlignment = VerticalAlignment.Stretch };

    public FullSolutionWindow(AppModel app, PageSolution solution)
    {
        var back = new BackLink(solution.Title, "Esc", () => app.FullSolution = null, compresses: true);
        var top = new RoomTopRow(back, null, new Grid(), leadingToggle: false);
        var reader = new PageSolutionReader(app, solution, fullWindow: true, figure => over.Content = new ExpandedFigureView(figure, () => over.Content = null));
        var panel = PanelLook.Panel(reader);
        panel.Padding = new Thickness(1);
        panel.Margin = new Thickness(Metrics.Gutter, 0, Metrics.Gutter, Metrics.Gutter);
        Grid.SetRow(panel, 1);
        var layout = new Grid { Background = Palette.Base };
        layout.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        layout.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        layout.Children.Add(top);
        layout.Children.Add(panel);
        Grid.SetRowSpan(over, 2);
        layout.Children.Add(over);
        // Esc is the figure's while it is open.
        var escape = new KeyboardAccelerator { Key = Windows.System.VirtualKey.Escape };
        escape.Invoked += (_, e) =>
        {
            e.Handled = true;
            if (over.Content is null) app.FullSolution = null; else over.Content = null;
        };
        KeyboardAccelerators.Add(escape);
        KeyboardAcceleratorPlacementMode = KeyboardAcceleratorPlacementMode.Hidden;
        AutomationProperties.SetName(this, solution.Title);
        Content = layout;
        HorizontalContentAlignment = HorizontalAlignment.Stretch;
        VerticalContentAlignment = VerticalAlignment.Stretch;
        IsTabStop = false;
    }
}

/// Pages already written, so a switch back doesn't write one again.
public sealed class SolutionPageCache
{
    private readonly Dictionary<string, string> pages = [];

    public string Page(string key, Func<string> make)
    {
        if (pages.TryGetValue(key, out var page)) return page;
        page = make();
        pages[key] = page;
        return page;
    }
}
