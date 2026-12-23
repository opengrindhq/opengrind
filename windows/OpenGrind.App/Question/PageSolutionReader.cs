// Ported whole. Under OG_PURE (OpenGrind.App.Tests) only `SolutionPlace` is compiled.
#if !OG_PURE
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using OpenGrind.Core;
using OpenGrind.Dossier;
using OpenGrind.Session;
using Windows.System;
#endif

namespace OpenGrind.App;

#if !OG_PURE
/// A question's solution, read a step at a time across the whole window: opened from its page's Solution tile, or from a practice room.
/// `Category` is what it is the solution of: "Coding", "SQL", "System design", "Low-level design", "AI-assisted rounds".
public sealed record PageSolution(string Title, string Category, PageSolution.Kind KindValue, SolutionPlace Place)
{
    public abstract record Kind
    {
        /// A DSA or SQL solution, with the question as its page shows it (its first step) and its hints.
        public sealed record Approaches(ApproachSolution Solution, StatementContent? Question, List<string> Hints) : Kind;
        public sealed record SystemDesign(SystemDesignChapterHTML Chapter, SystemDesignQuestion Question) : Kind;
        /// A design question written as a story: its sections, each read beside the growing map.
        public sealed record Story(SystemDesignStory StoryValue, SystemDesignQuestion Question) : Kind;
        public sealed record Build(CatalogEntry Entry, CatalogQuestion Question, BuildChapter Chapter) : Kind;
        /// A Codebase question's chapter and reference, from what it holds back.
        public sealed record Codebase(CatalogEntry Entry, CodebaseHeldBack HeldBack) : Kind;
        /// A Build room's chapter, or its story where the question is written as one: the room's format, in the room's code language.
        public sealed record BuildRoom(global::OpenGrind.App.BuildRoom Room, CodeLanguage Language, SystemDesignStory? StoryValue) : Kind;
    }

    /// The format picked on the question's page, which its place is kept with; null in a room, whose format stays.
    public string? Format(AppModel app) => KindValue switch
    {
        Kind.Build build => app.SolutionFormat(build.Entry),
        Kind.Codebase codebase => app.SolutionFormat(codebase.Entry),
        _ => null,
    };

    /// What Back says, where it isn't the question's page ("Back to your code").
    public string? Back { get; init; }
    /// Starts Practice on the question, as the page's Practice tile does. Null where there is no Practice to start.
    public Action? Practice { get; init; }

    /// The steps and pages, in the reader's code language. `pageLanguage` is a DSA or SQL page's, from its first look: switched in the
    /// page, the page isn't written again. Null where there is no solution to read.
    public SolutionBook? Book(AppModel app, string language, string pageLanguage, SolutionPageCache pages, bool thinking = false)
    {
        switch (KindValue)
        {
            case Kind.Story story:
            {
                var still = app.ReducesAnimations;
                return new SolutionBook(SystemDesignStoryPage.Steps(story.StoryValue), step => pages.Page(
                    $"story/{thinking}/{still}/{(step is { } n ? n.ToString(System.Globalization.CultureInfo.InvariantCulture) : "all")}",
                    () => SystemDesignStoryPage.Page(story.StoryValue, story.Question.Title, story.Question.Statement, step, thinking, still)))
                {
                    Question = 0, Sections = SystemDesignStoryPage.Followed(story.StoryValue), PageOfSection = SystemDesignStoryPage.PageNumbers(story.StoryValue), ThinksFirst = true,
                };
            }
            case Kind.Approaches a:
            {
                var steps = ApproachSteps.Steps(a.Solution, a.Hints.Count, a.Question is not null);
                return new SolutionBook([.. steps.Select(s => s.ChapterStep())],
                    step => pages.Page($"{pageLanguage}/{(step is { } n ? n.ToString(System.Globalization.CultureInfo.InvariantCulture) : "all")}",
                        () => ApproachPage.Page(a.Solution, steps, step, a.Question, a.Hints, pageLanguage)))
                {
                    Question = a.Question is null ? null : 0,
                    Sections = [.. steps.Where(s => s.KindValue is not ApproachSteps.Kind.Question).Select((_, i) => new PageSection("section.step", i))],
                };
            }
            case Kind.SystemDesign sd:
            {
                List<ChapterStep> steps = [new ChapterStep(0, "The question", "The question"), .. sd.Chapter.ReaderSteps];
                return new SolutionBook(steps, step => pages.Page(step is { } n ? n.ToString(System.Globalization.CultureInfo.InvariantCulture) : "all",
                    () => step == 0 ? SystemDesignChapter.QuestionStep(sd.Question) : SystemDesignChapter.SolutionPage(sd.Chapter, step, wide: true)))
                {
                    Question = 0,
                    Sections = [.. sd.Chapter.Steps.Select((_, i) => new PageSection("article > section", i))],
                };
            }
            case Kind.Build build:
            {
                var picked = app.BuildFormatFor(build.Entry.Id, build.Entry.Formats);
                if (build.Chapter.Format(picked) is not { } shown) return null;
                var approach = build.Question.Solutions?.Approaches.FirstOrDefault();
                var book = Solution(build.Chapter.Parts(shown), approach?.Files ?? [], approach?.Code ?? [], language);
                if (build.Question.BuildStory is { Sections.Count: > 0 } story)
                {
                    return Book(story, build.Entry.Title, build.Question.Statement ?? "", shown, book, language, Languages(approach?.Files ?? []), pages, thinking,
                        app.ReducesAnimations);
                }
                return new SolutionBook([.. book.Steps.Select(s => new ChapterStep(s.Number, s.Title, s.Title))],
                    step => pages.Page($"{shown.Id}/{book.Language}/{step ?? 0}", () => book.Page(step)))
                {
                    Format = shown.Title, Languages = Languages(approach?.Files ?? []), Language = book.Language,
                    Lacks = BuildSolution.LacksNote(language, book.Language), Sections = book.Sections,
                };
            }
            case Kind.Codebase codebase:
            {
                static List<BuildChapter.Part> PartsOf(CodebaseHeldBack held, CodebaseFormat format) =>
                    held.Chapter?.Formats.GetValueOrDefault(RawEnum.Of(format))?.Parts ?? [];
                var entry = codebase.Entry;
                var heldBack = codebase.HeldBack;
                var picked = app.CodebaseFormatFor(entry.Id, entry.CodebaseFormats);
                List<CodebaseFormat> candidates = picked is { } p ? [p, .. entry.CodebaseFormats] : [.. entry.CodebaseFormats];
                CodebaseFormat? first = candidates.Where(f => PartsOf(heldBack, f).Count > 0).Select(f => (CodebaseFormat?)f).FirstOrDefault();
                if (first is not { } shown) return null;
                var unfilled = PartsOf(heldBack, shown);
                // The chapter names files and methods: it is read with the names of the language it is shown in.
                var shownLanguage = Solution(unfilled, heldBack.Reference.Files, heldBack.Reference.Code, language).Language;
                var rendered = PartsOf(heldBack.Rendered(RawEnum.Parse<CodeLanguage>(shownLanguage) ?? CodeLanguage.Python), shown);
                var book = Solution(rendered.Count > 0 ? rendered : unfilled, heldBack.Reference.Files, heldBack.Reference.Code, language);
                return new SolutionBook([.. book.Steps.Select(s => new ChapterStep(s.Number, s.Title, s.Title))],
                    step => pages.Page($"{RawEnum.Of(shown)}/{book.Language}/{step ?? 0}", () => book.Page(step)))
                {
                    Format = shown.Title, Languages = Languages(heldBack.Reference.Files), Language = book.Language, Sections = book.Sections,
                };
            }
            case Kind.BuildRoom room:
            {
                var build = room.Room;
                if (!build.HasSolution) return null;
                var book = build.Solution(room.Language);
                if (room.StoryValue is { Sections.Count: > 0 } story)
                {
                    return Book(story, build.Problem.Title, build.Problem.Statement, build.Format, book, RawEnum.Of(room.Language), [], pages, thinking,
                        app.ReducesAnimations);
                }
                return new SolutionBook([.. book.Steps.Select(s => new ChapterStep(s.Number, s.Title, s.Title))], step => build.SolutionPage(room.Language, step))
                {
                    Format = build.Format.Title, Language = book.Language, Lacks = BuildSolution.LacksNote(RawEnum.Of(room.Language), book.Language),
                    Sections = book.Sections,
                };
            }
            default:
                return null;
        }
    }

    /// A Build question's story as one of its formats shows it, read as a design question's is, with the code in `solution`'s language and
    /// its reference project the last page.
    public static SolutionBook Book(SystemDesignStory whole, string title, string statement, BuildFormat format, BuildSolution solution, string reader,
        List<string> languages, SolutionPageCache pages, bool thinking, bool still)
    {
        var story = whole.Shown(format.Id);
        var code = new SystemDesignStoryPage.Code(solution.Language, solution.Reference ?? [], solution.Entry);
        return new SolutionBook(SystemDesignStoryPage.Steps(story, code), step => pages.Page(
            $"story/{format.Id}/{code.Language}/{thinking}/{still}/{(step is { } n ? n.ToString(System.Globalization.CultureInfo.InvariantCulture) : "all")}",
            () => SystemDesignStoryPage.Page(story, title, statement, step, thinking, still, code)))
        {
            Question = 0, Format = format.Title, Languages = languages, Language = code.Language, Lacks = BuildSolution.LacksNote(reader, code.Language),
            Sections = SystemDesignStoryPage.Followed(story, code), PageOfSection = SystemDesignStoryPage.PageNumbers(story), ThinksFirst = true,
        };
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

public sealed partial class AppModel
{
    /// The format a question's solution opens in now, as far as it is the page's choice: null for a question with one solution for all.
    public string? SolutionFormat(CatalogEntry entry)
    {
        if (entry.IsBuild) return BuildFormatFor(entry.Id, entry.Formats)?.Id;
        if (entry.IsCodebase) return CodebaseFormatFor(entry.Id, entry.CodebaseFormats) is { } format ? RawEnum.Of(format) : null;
        return null;
    }
}

#endif
/// Where a solution is being read: a step, or all of them. A question's page keeps it in its memo, so Back and Forward and the Solution
/// tile find it as it was. A practice room's lives as long as the room.
public sealed class SolutionPlace
{
    public const string StepKey = "solutionStep";
    public const string AllKey = "solutionAll";
    public const string ResumesKey = "solutionResumes";
    public const string FormatKey = "solutionFormat";

    /// The step read last; null for the first.
    public int? Step { get; set; }
    public bool ShowsAll { get; set; }
    /// What the Solution tile offers to continue at: the mark of the step read last, once it is past the first; "" for a page that has no
    /// number. Null at the start, or with every step shown. The reader says it, since only it knows every kind's steps.
    public string? ResumesAt { get; private set; }
    /// The format picked when it was read (`AppModel.SolutionFormat`): the step is a step of that format's chapter. Null for a solution with
    /// one.
    public string? Format { get; private set; }
    /// A section to open at, by its id (a story's step or deep dive), set before the reader opens; the reader turns it into its step
    /// and clears it. Null: the step kept.
    public string? Section { get; set; }
    /// Kept in the page's memo.
    private readonly bool kept;

    /// The place the page last kept.
    public SolutionPlace(AppModel app)
    {
        Step = int.TryParse(app.Memo(StepKey), out var step) ? step : null;
        ShowsAll = app.Memo(AllKey) == "1";
        ResumesAt = app.Memo(ResumesKey);
        Format = app.Memo(FormatKey);
        kept = true;
    }

    /// The start, kept nowhere.
    public SolutionPlace() { }

    public void Keep(AppModel app, List<ChapterStep> steps, string? format = null)
    {
        ResumesAt = Resume(steps);
        Format = format;
        if (!kept) return;
        app.SetMemo(ResumesKey, ResumesAt);
        app.SetMemo(FormatKey, format);
        app.SetMemo(StepKey, Step?.ToString(System.Globalization.CultureInfo.InvariantCulture));
        app.SetMemo(AllKey, ShowsAll ? "1" : null);
    }

    private string? Resume(List<ChapterStep> steps)
    {
        if (ShowsAll || Step is not { } step || steps.Count == 0 || step == steps[0].Number) return null;
        return steps.FirstOrDefault(s => s.Number == step)?.Mark;
    }

    /// What the tile offers to continue at in this format: nothing where the solution was read in another, whose steps aren't these.
    public string? Resumes(string? format) => format == Format ? ResumesAt : null;

    /// Opening in another format than it was read in: the step kept is none of this one's, so it opens at its first.
    public void StartAgain(string? format)
    {
        if (Format is { } read && read != format) Step = null;
    }

    /// The step on screen: the one kept, or the first when the kept one isn't there (a switch of format or language took it away).
    public int? Shown(List<ChapterStep> steps)
    {
        if (Step is { } step && steps.Any(s => s.Number == step)) return step;
        return steps.FirstOrDefault()?.Number;
    }
}
#if !OG_PURE

/// What the reader shows of a solution: its steps, each step's page, and what its top row says.
public sealed record SolutionBook(List<ChapterStep> Steps, Func<int?, string> Page)
{
    /// The question's step, which Show all leaves out.
    public int? Question { get; init; }
    /// The format it is read in (a Build or Codebase chapter).
    public string? Format { get; init; }
    /// The code languages the top row switches between: none where the page has its own buttons (DSA and SQL).
    public List<string> Languages { get; init; } = [];
    public string Language { get; init; } = "python";
    /// "No C++ version; shown in Python".
    public string? Lacks { get; init; }
    /// Where each step but the question's starts on the page of them all, in order, so the reader can follow its scroll.
    public List<PageSection> Sections { get; init; } = [];
    /// A step's page by the id of its section, where a place can name one (a story's).
    public Dictionary<string, int> PageOfSection { get; init; } = [];
    /// The page asks a question before each step's answer, which Think first holds back (a story's).
    public bool ThinksFirst { get; init; }
}

public static class ApproachStepChapter
{
    public static ChapterStep ChapterStep(this ApproachSteps.Step step) => new(step.Number, step.Title, step.Title, step.Detail);
}

/// A solution across the whole window, a step at a time: the steps listed on the left, one step's page (or all of them) on the right, the
/// step before and after at its foot. The sidebar, the page's Back row, its title and its tabs step aside, as a room's do; a practice room's
/// code and clock wait underneath. Back or Esc brings back what was under it, with the place kept.
///
/// Made once: the top row's switches, the page and the rail's frame stay, and each new place is shown in them (`Show`).
public sealed partial class FullSolutionWindow : UserControl
{
    private readonly AppModel app;
    private readonly PageSolution solution;
    private readonly SolutionPageCache pages = new();
    /// A DSA or SQL page's language, from its first look.
    private readonly string pageLanguage;
    private readonly ContentPresenter over = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch, VerticalContentAlignment = VerticalAlignment.Stretch };
    private readonly ContentPresenter body = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch, VerticalContentAlignment = VerticalAlignment.Stretch };
    private readonly ContentPresenter rail = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch, VerticalContentAlignment = VerticalAlignment.Stretch };
    private readonly ContentPresenter foot = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch };
    private readonly ColumnDefinition progressDone = new();
    private readonly ColumnDefinition progressLeft = new();
    private readonly TextBlock format = Ui.Text("", 12.5, Palette.Label2, FontWeights.Medium);
    private readonly TextBlock lacks = Ui.Text("", 12, Palette.Label3);
    private readonly ContentPresenter languageTrack = new();
    private readonly ChoiceTrack allTrack;
    private readonly ThinkFirstToggle thinkToggle;
    private SystemDesignPageView? view;
    private Grid? reader;
    private SolutionBook? book;
    /// With every step shown, where the page has been scrolled to; reset as Show all is switched.
    private PageScroll scroll = new(0, 0);
    private bool? lastShowsAll;
    private readonly Action close;
    /// The step before and after the one shown (← and → in the page); null with every step shown.
    private (int? Before, int? After) neighbours;
    /// When Esc or a step key last acted: a key the page hands on and the window's own accelerator may both see one press.
    private long lastEscape;
    private long lastMove;

    public FullSolutionWindow(AppModel app, PageSolution solution, Action close)
    {
        this.app = app;
        this.solution = solution;
        this.close = close;
        pageLanguage = app.Defaults.SolutionLanguage;
        FrameworkElement back;
        if (solution.Back is { } words)
        {
            var chevron = Ui.Image("chevron.left", 11, Palette.Label2);
            chevron.FontWeight = FontWeights.Bold;
            chevron.ClearValue(TextBlock.ForegroundProperty);
            var button = new OpenGrindButton(Ui.Row(5, chevron, OpenGrindButton.Words(words, OpenGrindButton.Kind.Ghost)), OpenGrindButton.Kind.Ghost);
            button.Click += (_, _) => close();
            button.Help($"{words} (Esc)");
            AutomationProperties.SetName(button, words);
            button.Margin = new Thickness(-OpenGrindButton.Inset(OpenGrindButton.Size.Regular), 0, 0, 0);
            TopRow.Register(button);
            back = button;
        }
        else
        {
            back = new BackLink(solution.Title, "Esc", close, compresses: true);
        }
        var escapeHint = new KeyHint("Esc") { VerticalAlignment = VerticalAlignment.Center };
        var leading = Ui.Row(8, back, escapeHint);

        allTrack = ChoiceTrack.Make([false, true], solution.Place.ShowsAll, all =>
        {
            solution.Place.ShowsAll = all;
            Show();
        }, all => all ? "Show all" : "One at a time", compact: true);
        thinkToggle = new ThinkFirstToggle(app.Defaults.ThinkFirst, on =>
        {
            app.Defaults.ThinkFirst = on;
            if (!app.Options.IsTour) app.Defaults.Save();
            Show();
        });
        lacks.MaxLines = 1;
        lacks.TextTrimming = TextTrimming.CharacterEllipsis;
        var theme = new ThemeSwitchButton(app);
        TopRow.Register(theme);
        var trailing = Ui.Row(10, theme, format, languageTrack, lacks, allTrack, thinkToggle);
        if (solution.Practice is { } practice)
        {
            var keys = KeyHint.Windows("⌘↩");
            var label = Ui.Row(7, OpenGrindButton.Words("Practice", OpenGrindButton.Kind.Primary, OpenGrindButton.Size.Small), new KeyHint(keys, KeyHint.StyleKind.OnAccent));
            foreach (FrameworkElement part in label.Children) part.VerticalAlignment = VerticalAlignment.Center;
            var start = new OpenGrindButton(label, OpenGrindButton.Kind.Primary, OpenGrindButton.Size.Small);
            start.Click += (_, _) => practice();
            start.Help($"Practice this question ({keys})");
            start.KeyboardAccelerators.Add(new KeyboardAccelerator { Key = VirtualKey.Enter, Modifiers = VirtualKeyModifiers.Control });
            trailing.Children.Add(start);
        }
        foreach (FrameworkElement child in trailing.Children) child.VerticalAlignment = VerticalAlignment.Center;
        var top = new RoomTopRow(leading, null, trailing, leadingToggle: false);

        var panel = PanelLook.Panel(body);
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
        var escape = new KeyboardAccelerator { Key = VirtualKey.Escape };
        escape.Invoked += (_, e) =>
        {
            e.Handled = true;
            Escape();
        };
        KeyboardAccelerators.Add(escape);
        KeyboardAcceleratorPlacementMode = KeyboardAcceleratorPlacementMode.Hidden;
        AutomationProperties.SetName(this, solution.Title);
        Content = layout;
        HorizontalContentAlignment = HorizontalAlignment.Stretch;
        VerticalContentAlignment = VerticalAlignment.Stretch;
        IsTabStop = false;
        // A section asked for by its id opens at its page.
        if (solution.Place.Section is { } section)
        {
            solution.Place.Section = null;
            if (solution.Book(app, Language, pageLanguage, pages)?.PageOfSection.TryGetValue(section, out var at) == true)
            {
                solution.Place.ShowsAll = false;
                solution.Place.Step = at;
            }
        }
        Show();
    }

    private string Language => app.Defaults.SolutionLanguage;

    /// The same choice every solution keeps; a language the reference lacks reads as Python.
    private void Choose(string language)
    {
        app.Defaults.SolutionLanguage = language;
        if (!app.Options.IsTour) app.Defaults.Save();
    }

    /// The place as it stands: the top row's words, the rail, the bar, the page and the foot.
    private void Show()
    {
        var previous = book;
        book = solution.Book(app, Language, pageLanguage, pages, app.Defaults.ThinkFirst);
        thinkToggle.Visibility = book?.ThinksFirst == true ? Visibility.Visible : Visibility.Collapsed;
        format.Text = book?.Format ?? "";
        format.Visibility = book?.Format is null ? Visibility.Collapsed : Visibility.Visible;
        lacks.Text = book?.Lacks ?? "";
        lacks.Visibility = book?.Lacks is null ? Visibility.Collapsed : Visibility.Visible;
        allTrack.Visibility = book is null ? Visibility.Collapsed : Visibility.Visible;
        if (book is { Languages.Count: > 1 } b)
        {
            if (languageTrack.Content is ChoiceTrack track && previous?.Languages.SequenceEqual(b.Languages) == true) track.Select(b.Language);
            else languageTrack.Content = ChoiceTrack.Make(b.Languages, b.Language, chosen =>
            {
                Choose(chosen);
                Show();
            }, ApproachSolution.Title, compact: true);
        }
        else
        {
            languageTrack.Content = null;
        }
        if (book is null || book.Steps.Count == 0)
        {
            body.Content = NoSolutionYet.Make();
            reader = null;
            view = null;
            return;
        }
        var place = solution.Place;
        // Every change of place comes through here, the one it opens at (a section, a tour's step) too.
        place.Keep(app, book.Steps, solution.Format(app));
        var showsAll = place.ShowsAll;
        var shown = place.Shown(book.Steps) ?? 0;
        var listed = showsAll ? book.Steps.Where(s => s.Number != book.Question).ToList() : book.Steps;
        var index = Math.Max(0, book.Steps.FindIndex(s => s.Number == shown));
        var html = book.Page(showsAll ? null : shown);
        if (reader is null || view is null)
        {
            view = new SystemDesignPageView(html, onExpand: figure => Figure(figure), onLanguage: language =>
            {
                Choose(language);
                // A DSA or SQL page switched its own blocks; any other is written again in the new language.
                if (solution.KindValue is not PageSolution.Kind.Approaches) Show();
            });
            view.OnScroll = now =>
            {
                var moved = now.Section != scroll.Section;
                scroll = now;
                // The bar alone follows each step of the scroll; the list is drawn again only when another step is read.
                if (moved || !solution.Place.ShowsAll) Show();
                else
                {
                    progressDone.Width = new GridLength(now.Fraction, GridUnitType.Star);
                    progressLeft.Width = new GridLength(1 - now.Fraction, GridUnitType.Star);
                }
            };
            view.TakesFocus = true;
            view.OnKey = Key;
            reader = Reader(view);
            body.Content = reader;
        }
        else
        {
            view.Show(html);
        }
        allTrack.Select(showsAll);
        if (lastShowsAll != showsAll) scroll = new PageScroll(0, 0);
        lastShowsAll = showsAll;
        // With every step shown, the list and the bar follow the page's scroll, and a step in the list scrolls the page to it.
        var following = showsAll && book.Sections.Count == listed.Count;
        view.Follow(following ? book.Sections : []);
        int? read = following ? listed[Math.Clamp(scroll.Section, 0, listed.Count - 1)].Number : null;
        rail.Content = new SolutionRail(solution.Category, solution.Title, listed, book.Question, showsAll ? read : shown, showsAll ? "On this page" : null, number =>
        {
            if (following && listed.FindIndex(s => s.Number == number) is var at and >= 0)
            {
                view?.Go(at);
                return;
            }
            place.ShowsAll = false;
            place.Step = number;
            Show();
        });
        var filled = showsAll ? (following ? scroll.Fraction : 1) : (index + 1.0) / book.Steps.Count;
        progressDone.Width = new GridLength(filled, GridUnitType.Star);
        progressLeft.Width = new GridLength(1 - filled, GridUnitType.Star);
        neighbours = showsAll ? (null, null) : (index > 0 ? book.Steps[index - 1].Number : null, index + 1 < book.Steps.Count ? book.Steps[index + 1].Number : null);
        foot.Content = showsAll ? null : new SolutionFoot(index > 0 ? book.Steps[index - 1] : null, index + 1 < book.Steps.Count ? book.Steps[index + 1] : null, Move);
    }

    /// Goes to a step: from the foot, its arrow keys, or the page's.
    private void Move(int number)
    {
        if (Repeated(ref lastMove)) return;
        solution.Place.Step = number;
        Show();
    }

    /// Closes the figure if one is open, else the reader.
    private void Escape()
    {
        if (Repeated(ref lastEscape)) return;
        if (over.Content is null) close(); else Figure(null);
    }

    /// True for a second report of a press acted on under 150 ms ago.
    private static bool Repeated(ref long last)
    {
        var now = Environment.TickCount64;
        if (now - last < 150) return true;
        last = now;
        return false;
    }

    /// A key the page handed on (its WebView2 has the keyboard).
    private void Key(string key)
    {
        switch (key)
        {
            case "Escape":
                Escape();
                break;
            case "ArrowLeft" when over.Content is null && neighbours.Before is { } before:
                Move(before);
                break;
            case "ArrowRight" when over.Content is null && neighbours.After is { } after:
                Move(after);
                break;
        }
    }

    /// Opens a figure over the reader, or (null) closes it and gives the page the keyboard back.
    private void Figure(ExpandedFigure? figure)
    {
        if (figure is not null)
        {
            if (view is not null) view.TakesFocus = false;
            over.Content = new ExpandedFigureView(figure, () => Figure(null));
            return;
        }
        over.Content = null;
        if (view is null) return;
        view.TakesFocus = true;
        _ = view.TakeFocus();
    }

    /// The rail, a rule, and the bar, the page and the foot beside them.
    private Grid Reader(SystemDesignPageView page)
    {
        var grid = new Grid();
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(264) });
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        grid.Children.Add(rail);
        var rule = Hairline.Make(vertical: true);
        Grid.SetColumn(rule, 1);
        grid.Children.Add(rule);
        var progress = new Grid { Height = 2, Background = Palette.Raised2 };
        progress.ColumnDefinitions.Add(progressDone);
        progress.ColumnDefinitions.Add(progressLeft);
        progress.Children.Add(new Border { Background = Palette.AccentColor });
        var right = new Grid();
        right.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        right.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        right.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        right.Children.Add(progress);
        Grid.SetRow(page, 1);
        right.Children.Add(page);
        Grid.SetRow(foot, 2);
        right.Children.Add(foot);
        Grid.SetColumn(right, 2);
        grid.Children.Add(right);
        return grid;
    }
}

/// Think first, in the reader's top row: on, each step of a story shows its question and keeps its answer, and what it adds to the map,
/// until Show the answer.
public sealed partial class ThinkFirstToggle : UserControl
{
    public ThinkFirstToggle(bool isOn, Action<bool> changed)
    {
        var on = isOn;
        var bulb = Ui.Image(on ? "lightbulb.fill" : "lightbulb", 11.5, on ? Palette.AccentText : Palette.Label2);
        var kind = on ? OpenGrindButton.Kind.Secondary : OpenGrindButton.Kind.Ghost;
        var words = OpenGrindButton.Words("Think first", kind, OpenGrindButton.Size.Small);
        words.Foreground = on ? Palette.AccentText : Palette.Label2;
        var button = new OpenGrindButton(Ui.Row(6, bulb, words), kind, OpenGrindButton.Size.Small) { VerticalAlignment = VerticalAlignment.Center };
        button.Click += (_, _) => changed(!on);
        button.Help("Each step asks its question first; its answer opens on a tap");
        AutomationProperties.SetName(button, "Think first");
        if (on) AutomationProperties.SetItemStatus(button, "Selected");
        Content = button;
        IsTabStop = false;
    }
}

/// The steps down the left of the whole window: what it is the solution of, the question's title, and a row per step, the one read now lit
/// and those before it ticked. A click goes to that step.
public sealed partial class SolutionRail : UserControl
{
    public SolutionRail(string category, string title, List<ChapterStep> steps, int? question, int? current, string? heading, Action<int> go)
    {
        var currentIndex = current is { } c ? steps.FindIndex(s => s.Number == c) : -1;
        var column = new StackPanel { Padding = new Thickness(14, 18, 14, 18) };
        column.Children.Add(new SectionLabel($"Solution · {category}"));
        var name = Ui.Text(title, 15, Palette.Label, FontWeights.SemiBold);
        name.TextWrapping = TextWrapping.Wrap;
        name.Margin = new Thickness(0, 6, 0, 0);
        column.Children.Add(name);
        if (heading is not null) column.Children.Add(new SectionLabel(heading) { Margin = new Thickness(0, 18, 0, 0) });
        var rows = new StackPanel { Spacing = 2, Margin = new Thickness(0, heading is null ? 16 : 8, 0, 0) };
        for (var i = 0; i < steps.Count; i++)
        {
            var step = steps[i];
            var mark = step.Number == current ? SolutionRailRow.Mark.Current : currentIndex >= 0 && i < currentIndex ? SolutionRailRow.Mark.Done : SolutionRailRow.Mark.Ahead;
            var number = step.Number;
            if (step.Heading is { } part) rows.Children.Add(new SectionLabel(part) { Margin = new Thickness(8, 14, 0, 4) });
            rows.Children.Add(new SolutionRailRow(step, step.Number == question ? "Q" : step.Mark, mark, () => go(number)));
        }
        column.Children.Add(rows);
        Content = new ScrollViewer
        {
            Content = column, Background = Palette.Sunken, HorizontalScrollMode = ScrollMode.Disabled,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled, VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
        };
        HorizontalContentAlignment = HorizontalAlignment.Stretch;
        VerticalContentAlignment = VerticalAlignment.Stretch;
        IsTabStop = false;
    }
}

public sealed partial class SolutionRailRow : UserControl
{
    public enum Mark { Done, Current, Ahead }

    public SolutionRailRow(ChapterStep step, string badge, Mark mark, Action action)
    {
        FrameworkElement face;
        var shape = new CornerRadius(6);
        switch (mark)
        {
            case Mark.Current:
                var digit = Ui.Text(badge.Length == 0 ? "•" : badge, 11, Palette.OnAccent, FontWeights.SemiBold, mono: true);
                digit.HorizontalAlignment = HorizontalAlignment.Center;
                digit.VerticalAlignment = VerticalAlignment.Center;
                face = new Border { Width = 20, Height = 20, CornerRadius = shape, Background = Palette.AccentColor, Child = digit };
                break;
            case Mark.Done:
                var tick = Ui.Image("checkmark", 9.5, Palette.Positive);
                tick.FontWeight = FontWeights.Bold;
                tick.HorizontalAlignment = HorizontalAlignment.Center;
                tick.VerticalAlignment = VerticalAlignment.Center;
                face = new Border { Width = 20, Height = 20, CornerRadius = shape, Background = Palette.PositiveFill, Child = tick };
                break;
            case Mark.Ahead when badge.Length == 0:
                // A section that isn't a step: a dot where a step has its number.
                face = new Border { Width = 20, Height = 20, Child = new Microsoft.UI.Xaml.Shapes.Ellipse { Width = 6, Height = 6, Fill = Palette.Line2 } };
                break;
            default:
                var ahead = Ui.Text(badge, 11, Palette.Label2, FontWeights.Medium, mono: true);
                ahead.HorizontalAlignment = HorizontalAlignment.Center;
                ahead.VerticalAlignment = VerticalAlignment.Center;
                face = new Border
                {
                    Width = 20, Height = 20, CornerRadius = shape, Background = Palette.Panel, BorderBrush = Palette.Line2, BorderThickness = new Thickness(1),
                    Child = ahead,
                };
                break;
        }
        face.VerticalAlignment = VerticalAlignment.Top;
        var name = Ui.Text(step.Title, 13, mark == Mark.Ahead ? Palette.Label2 : Palette.Label, mark == Mark.Current ? FontWeights.SemiBold : FontWeights.Normal);
        name.TextWrapping = TextWrapping.Wrap;
        var words = Ui.Column(2, name);
        if (step.Detail is { } detail)
        {
            var small = Ui.Text(detail, 11.5, Palette.Label3, mono: true);
            small.MaxLines = 1;
            small.TextTrimming = TextTrimming.CharacterEllipsis;
            words.Children.Add(small);
        }
        words.Margin = new Thickness(0, 1, 0, 0);
        var line = new Grid { ColumnSpacing = 10 };
        line.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        line.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        line.Children.Add(face);
        Grid.SetColumn(words, 1);
        line.Children.Add(words);
        var back = new Border { Padding = new Thickness(8, 7, 8, 7), CornerRadius = new CornerRadius(7), Child = line };
        if (mark == Mark.Current) back.Background = Palette.AccentTint;
        var button = new PlainButton { Content = back, HorizontalAlignment = HorizontalAlignment.Stretch, HorizontalContentAlignment = HorizontalAlignment.Stretch };
        if (mark != Mark.Current) Hover.Track(button, (hovering, _) => back.Background = hovering ? Palette.Fill : null);
        button.Click += (_, _) => action();
        AutomationProperties.SetName(button, step.Detail is { } d ? $"{step.Title}, {d}" : step.Title);
        if (mark == Mark.Current) AutomationProperties.SetItemStatus(button, "Selected");
        Content = button;
        HorizontalContentAlignment = HorizontalAlignment.Stretch;
        IsTabStop = false;
    }
}

/// The foot of a step's page: the step before, how the arrow keys move, the step after. ← and → move too.
public sealed partial class SolutionFoot : StackPanel
{
    public SolutionFoot(ChapterStep? previous, ChapterStep? next, Action<int> go)
    {
        Children.Add(Hairline.Make());
        var row = new Grid { Height = 50, Padding = new Thickness(20, 0, 20, 0) };
        var middle = Ui.Row(6, new KeyHint("←"), new KeyHint("→"), Ui.Text("move between steps", 12, Palette.Label3));
        foreach (FrameworkElement child in middle.Children) child.VerticalAlignment = VerticalAlignment.Center;
        middle.HorizontalAlignment = HorizontalAlignment.Center;
        middle.VerticalAlignment = VerticalAlignment.Center;
        row.Children.Add(middle);
        if (previous is not null)
        {
            var chevron = Ui.Image("chevron.left", 10, Palette.Label2);
            chevron.FontWeight = FontWeights.Bold;
            var words = OpenGrindButton.Words(previous.Title, OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small);
            words.MaxLines = 1;
            words.TextTrimming = TextTrimming.CharacterEllipsis;
            var back = new OpenGrindButton(Ui.Row(5, chevron, words), OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small)
            {
                HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Center, MaxWidth = 260,
            };
            back.Click += (_, _) => go(previous.Number);
            back.Help($"{previous.Title} (←)");
            back.KeyboardAccelerators.Add(new KeyboardAccelerator { Key = VirtualKey.Left });
            row.Children.Add(back);
        }
        if (next is not null)
        {
            var chevron = Ui.Image("chevron.right", 10, Palette.AccentText);
            chevron.FontWeight = FontWeights.Bold;
            var words = OpenGrindButton.Words(next.Title, OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small);
            words.Foreground = Palette.AccentText;
            words.MaxLines = 1;
            words.TextTrimming = TextTrimming.CharacterEllipsis;
            var forward = new OpenGrindButton(Ui.Row(5, words, chevron), OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small)
            {
                HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Center, MaxWidth = 260,
            };
            forward.Click += (_, _) => go(next.Number);
            forward.Help($"{next.Title} (→)");
            forward.KeyboardAccelerators.Add(new KeyboardAccelerator { Key = VirtualKey.Right });
            row.Children.Add(forward);
        }
        Children.Add(row);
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
#endif
