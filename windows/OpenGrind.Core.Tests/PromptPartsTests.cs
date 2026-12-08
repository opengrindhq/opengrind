using System.Runtime.CompilerServices;

namespace OpenGrind.Core.Tests;

/// The parts of prompts kept in files of their own: they ship, they fill completely, and no
/// prompt wording is left in the talker's or thinker's code.
public class PromptPartsTests
{
    public static readonly string[] Parts =
    [
        "board-off", "board-runs", "board-runs-thinker", "board-runs-yours", "board-runs-yours-thinker",
        "speech-mishearings", "speech-dictionary", "mode-voice", "mode-typed-voice-out", "mode-voice-text-out", "mode-text",
        "strictness-supportive", "strictness-standard", "strictness-demanding",
        "thinker-speech-voice", "thinker-speech-typed", "thinker-mode-voice", "thinker-mode-typed",
        "prior-problems-none", "name-known", "name-unknown",
    ];

    public static TheoryData<string> PartNames => new(Parts);

    /// Every part ships in the bundle.
    [Theory]
    [MemberData(nameof(PartNames))]
    public void Ships(string name)
    {
        Assert.NotEmpty(PromptLibrary.Template(name).Trimmed);
    }

    /// Every note the code renders leaves no slot unfilled.
    [Fact]
    public void NoSlotLeft()
    {
        var texts = new List<string> { TalkerPrompt.BoardNote(new InterviewConfig(Fixtures.Dossier)) };
        foreach (var mode in RawEnum.AllCases<IOMode>())
        {
            foreach (var dossier in new[] { Fixtures.Dossier, Fixtures.DesignDossier, Fixtures.SqlDossier })
            {
                texts.Add(TalkerPrompt.ModeNote(mode, dossier, dictionary: ["memo"], person: "learner"));
            }
        }
        texts.AddRange(RawEnum.AllCases<Strictness>().Select(TalkerPrompt.StrictnessNote));
        texts.AddRange([TalkerPrompt.PriorProblemsNote([]), TalkerPrompt.NameNote(null, person: "candidate"), TalkerPrompt.NameNote("Ada", person: "learner")]);
        foreach (var text in texts)
        {
            Assert.True(PromptLibrary.Placeholders(text).Count == 0, Characters.Prefix(text, 80));
            Assert.False(text.EndsWith('\n'));
        }
    }

    /// A voice session's speech notes name this question's words and no other's.
    [Fact]
    public void MishearingsAreTheQuestions()
    {
        var dossiers = new[] { Fixtures.Dossier, Fixtures.DesignDossier, Fixtures.MlDossier, Fixtures.SqlDossier };
        foreach (var dossier in dossiers)
        {
            var terms = TalkerPrompt.QuestionTerms(dossier);
            var notes = new[]
            {
                TalkerPrompt.ModeNote(IOMode.Voice, dossier),
                new ThinkerSession(new InterviewConfig(dossier, mode: IOMode.Voice)).SystemPrompt,
            };
            foreach (var note in notes) foreach (var term in terms) Assert.True(note.Contains($"\"{term}\"", StringComparison.Ordinal), $"{dossier.Id}: {term}");
            var others = dossiers.Where(d => d.Id != dossier.Id).SelectMany(TalkerPrompt.QuestionTerms).ToHashSet();
            others.ExceptWith(terms);
            var mode = TalkerPrompt.ModeNote(IOMode.Voice, dossier);
            foreach (var term in others) Assert.False(mode.Contains($"\"{term}\"", StringComparison.Ordinal), $"{dossier.Id} names {term}");
        }
        // A question with no words of its own gets no list, only the rule.
        var bare = Fixtures.DesignDossier;
        bare.Vocabulary = [];
        bare.SolutionLadder = [];
        Assert.Empty(TalkerPrompt.LikelyMishearings(bare));
        Assert.Contains("mishears technical words. Assume", TalkerPrompt.ModeNote(IOMode.Voice, bare), StringComparison.Ordinal);
    }

    /// No C# file of the talker or the thinker holds a drawing tag. (The Mac's reads its Swift files; this reads the twins.)
    [Fact]
    public void NoTagsInSwift()
    {
        var core = System.IO.Path.Combine(System.IO.Path.GetDirectoryName(System.IO.Path.GetDirectoryName(ThisFile()))!, "OpenGrind.Core");
        foreach (var folder in new[] { "Talker", "Thinker" })
        {
            var files = Directory.GetFiles(System.IO.Path.Combine(core, folder), "*.cs");
            Assert.NotEmpty(files);
            foreach (var file in files)
            {
                // Comments may name a tag; code may not hold one.
                var code = File.ReadAllLines(file).Where(line => !line.Trim().StartsWith("//", StringComparison.Ordinal));
                Assert.False(code.Any(line => line.Contains("[BOARD", StringComparison.Ordinal)), $"{folder}/{System.IO.Path.GetFileName(file)}");
            }
        }
    }

    private static string ThisFile([CallerFilePath] string file = "") => file;
}
