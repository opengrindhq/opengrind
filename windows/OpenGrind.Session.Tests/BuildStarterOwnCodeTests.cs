using OpenGrind.Core;

namespace OpenGrind.Session.Tests;

/// A Build round's editor opens with a project text: the starter is nobody's code, read back
/// through the editor's project, and a line typed in any file is one of theirs.
public class BuildStarterOwnCodeTests
{
    public static TheoryData<CodeLanguage> Programming => [.. CodeLanguage.Programming];

    /// Staged and classic project starters count nothing, in every language.
    [Theory]
    [MemberData(nameof(Programming))]
    public void ProjectStarters(CodeLanguage language)
    {
        foreach (var format in new[] { BuildFormat.Implementation, BuildFormat.Classic })
        {
            var dossier = BuildFixtures.Dossier();
            dossier.BuildRound = new BuildRoundNotes(format);
            var starter = ProblemCatalog.BuildRoundStarter(dossier, language);
            // As the editor sends it back: parsed into files, then written as one text again.
            var project = BuildProjectText.Project(starter, language, dossier.Signature);
            Assert.True(OwnCode.Count(BuildProjectText.Text(project), starter) == 0, $"{format} {language}");
            project.Files["notes.txt"] = "first idea\n";
            Assert.Equal(["first idea"], OwnCode.Lines(BuildProjectText.Text(project), starter));
        }
    }
}
