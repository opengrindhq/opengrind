// Ported in part: the vocabulary itself and the prompts naming it. Missing: the engine sending it, the config's field and the
// code's identifiers, which come with the interview engine.
namespace OpenGrind.Core.Tests;

public class SpeechVocabularyTests
{
    [Fact]
    public void TheUsersWordsComeFirstThenTheDossierThenGeneralThenCode()
    {
        var terms = SpeechVocabulary.Terms(["Kestrelmoor", "heapq"], ["prices", "O of n"], ["max_profit", "prices"]);
        Assert.Equal(["Kestrelmoor", "heapq", "prices", "O of n"], terms.Take(4));
        Assert.Equal("max_profit", terms[^1]);
        Assert.Single(terms, t => t.ToLowerInvariant() == "o of n"); // deduplicated across sources, case-insensitively
        Assert.Single(terms, t => t == "prices");
        Assert.Contains("O of n log n", terms); // the general interview vocabulary is always there
    }

    [Fact]
    public void TheDictionaryIsParsedFromLinesAndCommas()
    {
        var parsed = SpeechVocabulary.ParseDictionary("Kestrelmoor\n  heapq ,  functools;\n\n heap   push\nHEAPQ\n---\n");
        Assert.Equal(["Kestrelmoor", "heapq", "functools", "heap push"], parsed);
    }

    [Fact]
    public void TheDictionaryDropsOverlongEntriesAndIsCapped()
    {
        var tooLong = new string('x', 41);
        Assert.Equal(["ok"], SpeechVocabulary.CleanDictionary([tooLong, "ok"]));
        var many = Enumerable.Range(0, 150).Select(i => $"word{i}").ToList();
        Assert.Equal(SpeechVocabulary.MaximumDictionaryCount, SpeechVocabulary.CleanDictionary(many).Count);
    }

    [Fact]
    public void TheDictionaryIsNamedInVoicePromptsOnly()
    {
        var config = new InterviewConfig(Fixtures.Dossier, mode: IOMode.Voice, speechDictionary: ["Kestrelmoor", "functools"]);
        var talker = new TalkerPrompt(config).SystemPrompt;
        var thinker = new ThinkerSession(config).SystemPrompt;
        foreach (var prompt in new[] { talker, thinker })
        {
            Assert.Contains("words they use that recognition may get wrong: \"Kestrelmoor\", \"functools\"", prompt, StringComparison.Ordinal);
            Assert.Empty(PromptLibrary.Placeholders(prompt));
        }
        config.Mode = IOMode.Text;
        Assert.DoesNotContain("Kestrelmoor", new TalkerPrompt(config).SystemPrompt, StringComparison.Ordinal);  // typed text isn't misheard
        Assert.DoesNotContain("Kestrelmoor", new ThinkerSession(config).SystemPrompt, StringComparison.Ordinal);
        config.Mode = IOMode.Voice;
        config.SpeechDictionary = [];
        Assert.DoesNotContain("words they use", new TalkerPrompt(config).SystemPrompt, StringComparison.Ordinal);
    }
}
