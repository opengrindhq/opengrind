using Avalonia.Media;
using OpenGrind.Core;
using OpenGrind.Session;

namespace OpenGrind.App;

public static class ProjectChangesViewExtensions
{
    extension(ProjectChanges.File.StatusType status)
    {
        /// The tree's and the list's one-letter mark: M for a changed file, A for a new one, D for a deleted one.
        public string Letter => status switch
        {
            ProjectChanges.File.StatusType.Changed => "M",
            ProjectChanges.File.StatusType.Added => "A",
            _ => "D",
        };

        public string Word => status switch
        {
            ProjectChanges.File.StatusType.Changed => "changed",
            ProjectChanges.File.StatusType.Added => "new",
            _ => "deleted",
        };

        public IBrush Ink => status switch
        {
            ProjectChanges.File.StatusType.Changed => Palette.Warning,
            ProjectChanges.File.StatusType.Added => Palette.Positive,
            _ => Palette.Negative,
        };
    }
}

/// What Revert asks before it acts, by what happened to the file.
public sealed record RevertQuestion
{
    public string Path { get; set; }
    public string Title { get; set; }
    public string Message { get; set; }
    public string Action { get; set; }

    public RevertQuestion(string path, ProjectChanges.File.StatusType status)
    {
        Path = path;
        var name = path.Split('/')[^1];
        (Title, Message, Action) = status switch
        {
            ProjectChanges.File.StatusType.Changed =>
                ($"Revert {name}?", "Your changes to it go, and it reads as it started. Ctrl+Z in the file brings them back.", "Revert"),
            ProjectChanges.File.StatusType.Added =>
                ($"Delete {name}?", "It wasn't there at the start, so it is deleted and your edits in it are lost. A renamed file counts as new under its new name. This can't be undone.", "Delete"),
            _ => ($"Bring back {name}?", "It comes back as it started.", "Bring Back"),
        };
    }
}
