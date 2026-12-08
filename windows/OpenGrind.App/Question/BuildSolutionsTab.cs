using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using OpenGrind.Core;
using OpenGrind.Dossier;
using OpenGrind.Session;

namespace OpenGrind.App;

/// A Build question's Solutions tab, once it has a chapter: the chapter of the format picked, read a step at a time as the
/// room reads it. It fills the tab as a system design solution does; the page scrolls itself.
public sealed partial class BuildSolutionsTab : UserControl
{
    public BuildSolutionsTab(AppModel app, CatalogEntry entry, CatalogQuestion question, BuildChapter chapter, SolutionPlace place, bool revealed, Action reveal,
        Action<ExpandedFigure> expand)
    {
        if (QuestionTabRequest.Shared.RevealsSolutions && !revealed) reveal();
        if (!revealed)
        {
            var show = new OpenGrindButton(OpenGrindButton.Words("Show solution"));
            show.Click += (_, _) => reveal();
            Content = new EmptyNote("eye.slash", "The solution is hidden", "It gives the design away. Practice first, then come back to compare.", show)
            {
                Margin = new Thickness(0, 42, 0, 0), VerticalAlignment = VerticalAlignment.Top,
            };
        }
        else
        {
            Content = new PageSolutionReader(app, new PageSolution(entry.Title, new PageSolution.Kind.Build(entry, question, chapter), place), false, expand);
        }
        HorizontalContentAlignment = HorizontalAlignment.Stretch;
        VerticalContentAlignment = VerticalAlignment.Stretch;
        IsTabStop = false;
    }
}

/// A Codebase question's Solutions tab: the chapter of the format picked in the header, as Build's is read. The chapter is held back with the
/// room's answers, so it is loaded only once Show solution is pressed. The page keeps what was loaded (`load`), since it draws the tab again on
/// each change, where the Mac's view keeps it in its own state.
public sealed partial class CodebaseSolutionsTab : UserControl
{
    private readonly AppModel app;
    private readonly CatalogEntry entry;
    private readonly SolutionPlace place;
    private readonly Action<ExpandedFigure> expand;

    public CodebaseSolutionsTab(AppModel app, CatalogEntry entry, SolutionPlace place, bool revealed, Action reveal, Action<ExpandedFigure> expand,
        Func<Task<CodebaseHeldBack>> load)
    {
        this.app = app;
        this.entry = entry;
        this.place = place;
        this.expand = expand;
        HorizontalContentAlignment = HorizontalAlignment.Stretch;
        VerticalContentAlignment = VerticalAlignment.Stretch;
        IsTabStop = false;
        if (QuestionTabRequest.Shared.RevealsSolutions && !revealed) reveal();
        if (!revealed)
        {
            var show = new OpenGrindButton(OpenGrindButton.Words("Show solution"));
            show.Click += (_, _) => reveal();
            Content = Note(new EmptyNote("eye.slash", "The solution is hidden", "It gives the bugs and the design away. Practice first, then come back to compare.", show));
            return;
        }
        var task = load();
        if (task.IsCompletedSuccessfully)
        {
            Show(task.Result);
            return;
        }
        Content = new LoadingSkeleton(LoadingSkeleton.ShapeType.Text, inset: false) { Margin = new Thickness(26, 22, 26, 0) };
        _ = Await(task);
    }

    private async Task Await(Task<CodebaseHeldBack> task)
    {
        try { Show(await task); }
        catch (Exception error) { Content = Note(new EmptyNote("exclamationmark.triangle", "The solution couldn't be loaded", error.Message)); }
    }

    private void Show(CodebaseHeldBack heldBack) =>
        Content = new PageSolutionReader(app, new PageSolution(entry.Title, new PageSolution.Kind.Codebase(entry, heldBack), place), false, expand);

    private static EmptyNote Note(EmptyNote note)
    {
        note.Margin = new Thickness(0, 42, 0, 0);
        note.VerticalAlignment = VerticalAlignment.Top;
        return note;
    }
}
