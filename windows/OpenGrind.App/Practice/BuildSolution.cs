using OpenGrind.Core;

namespace OpenGrind.App;

/// A Build chapter in one code language, read a step at a time: each step a part (with the checks that come before it), and the reference
/// code last.
public sealed record BuildSolution(List<BuildChapter.Part> Parts, string Language, Dictionary<string, string>? Reference = null, string? Entry = null)
{
    public sealed record Step(int Number, string Title, List<BuildChapter.Part> Parts);

    /// The reader's language has no reference code, so the chapter shows another: "No C++ version; shown in Python", as a DSA solution
    /// says it. Null when the chapter is in the reader's own language.
    public static string? LacksNote(string reader, string shown) =>
        reader == shown || !ApproachSolution.LanguageOrder.Contains(reader) ? null : ApproachPage.LacksNote(reader, shown);

    public List<Step> Steps
    {
        get
        {
            var groups = new List<List<BuildChapter.Part>>();
            var waiting = new List<BuildChapter.Part>();
            foreach (var part in Parts)
            {
                if (part.PartName == "checks") { waiting.Add(part); continue; }
                groups.Add([.. waiting, part]);
                waiting = [];
            }
            if (waiting.Count > 0) groups.Add(waiting);
            var steps = groups.Select((group, index) => new Step(index + 1, (group.LastOrDefault(p => p.PartName != "checks") ?? group[0]).Title, group)).ToList();
            if (Parts.Count > 0 && Reference is { Count: > 0 }) steps.Add(new Step(steps.Count + 1, "Reference code", []));
            return steps;
        }
    }

    /// Where each step starts on the whole chapter's page: its first part's section, the reference code's after every part.
    public List<PageSection> Sections
    {
        get
        {
            var seen = 0;
            var sections = new List<PageSection>();
            foreach (var step in Steps)
            {
                sections.Add(new PageSection("section.part", step.Parts.Count == 0 ? Parts.Count : seen));
                seen += step.Parts.Count;
            }
            return sections;
        }
    }

    /// One step as a page, or the whole chapter with the reference code at its foot.
    public string Page(int? step)
    {
        if (step is { } number && Steps.FirstOrDefault(s => s.Number == number) is { } found)
        {
            return found.Parts.Count == 0
                ? BuildChapterPage.Page([], Language, Reference, Entry)
                : BuildChapterPage.Page(found.Parts, Language);
        }
        return BuildChapterPage.Page(Parts, Language, Reference, Entry);
    }
}
