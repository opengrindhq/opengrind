using OpenGrind.Core;
using OpenGrind.Runner;

namespace OpenGrind.Dossier.Tests;

/// The bundled dossiers against the output filter, the code guarantee that a `neverReveal`
/// phrase stays unsaid until the hint ladder reaches it.
/// The builder scripts in tools/problems check their own text with a mirror of the filter's
/// matching; these run the real filter, on the starter code the runner adds too. The rules
/// themselves are `CatalogSafety`'s, which `opengrind check-questions` runs from source.
public class NeverRevealTests
{
    /// One question alone: reading the whole bundle for each made this suite take most of an hour on a full catalog.
    internal static ProblemDossier Dossier(string id) => BuiltCatalog.Library().Load(id);

    /// Records each of `rule`'s issues in every bundled dossier, read one at a time. Only the invariants read hidden tests.
    internal static void ExpectNoIssues(CatalogSafety.Rule rule)
    {
        var found = BuiltCatalog.EachDossier(rule == CatalogSafety.Rule.Invariants,
            dossier => CatalogSafety.Issues(dossier, rule).Select(issue => $"{dossier.Id}: {issue}").ToList()).SelectMany(i => i).ToList();
        Assert.True(found.Count == 0, string.Join("\n", found));
    }

    /// Agent note 2a: a `ListNode` starter says "Definition for singly-linked list." in every
    /// language, which unlocked "linked list" while the editor counted whole.
    [Fact]
    public void ListNodeStarterUnlocksNothing()
    {
        BuiltCatalog.Need();
        var dossier = Dossier("coin-change") with
        {
            Signature = new Signature.Function(new FunctionSignature("reverse_list", [new Param("head", new Core.ValueType.ListNode())], new Core.ValueType.ListNode())),
            NeverReveal = ["linked list"],
        };
        var filter = new OutputFilter(dossier);
        foreach (var language in CodeLanguage.Programming)
        {
            var starter = LocalCodeRunner.StarterCode(dossier, language);
            Assert.False(filter.Leaks("Is it a linked list?", new OutputFilter.Context(Phase.Coding, candidateText: starter)));
            // Every session passes its starter, so only their own line counts.
            var own = OutputFilter.OwnCode(starter + "prev = None\n", starter);
            Assert.True(filter.Leaks("Is it a linked list?", new OutputFilter.Context(Phase.Coding, candidateText: own)), RawEnum.Of(language));
        }
    }

    [Fact]
    public void SpokenLinesSayNoLockedPhrase()
    {
        BuiltCatalog.Need();
        ExpectNoIssues(CatalogSafety.Rule.SpokenLines);
    }

    [Fact]
    public void CandidateFacingTextHasNoPhrase()
    {
        BuiltCatalog.Need();
        ExpectNoIssues(CatalogSafety.Rule.CandidateText);
    }

    /// The usual spoken forms of each problem's key insight, from the review (findings
    /// cc2-loop-order-not-blocked, kth-top-k-unlocked-at-level-0, coin-change-dp-memo-bfs-unlocked),
    /// with the hint level that may say them; null for words only the candidate can unlock.
    internal static readonly (string Id, string Line, int? Level)[] Paraphrases =
    [
        ("coin-change-ii", "Think about your loop order.", 3),
        ("coin-change-ii", "Does the order of your loops matter?", 3),
        ("coin-change-ii", "What happens if you swap the loops?", 3),
        ("coin-change-ii", "Have you tried swapping your loops?", 3),
        ("coin-change-ii", "Try putting the coins outside.", 3),
        ("coin-change-ii", "This is a DP problem, so what would you store?", null),
        ("kth-largest-element-in-a-stream", "What if you only kept the top k values?", 2),
        ("kth-largest-element-in-a-stream", "Could you keep just the k largest values?", 2),
        ("kth-largest-element-in-a-stream", "What if you kept the k largest values seen so far?", 2),
        ("kth-largest-element-in-a-stream", "JavaScript gives you a MinPriorityQueue.", 4),
        ("coin-change", "This looks like a DP problem.", 3),
        ("coin-change", "Could you memoize the remainders?", 3),
        ("coin-change", "What about memoisation?", 3),
        ("coin-change", "Have you thought about a breadth-first search over amounts?", null),
        ("coin-change", "What about BFS over the amounts?", null),
        ("trapping-rain-water", "Could you precompute the prefix maxima?", 3),
        ("trapping-rain-water", "What about a two-pointer approach?", 4),
        ("trapping-rain-water", "Put pointers at each end.", 4),
    ];

    [Fact]
    public void ParaphrasesAreLocked()
    {
        BuiltCatalog.Need();
        foreach (var (id, line, level) in Paraphrases)
        {
            var filter = new OutputFilter(Dossier(id));
            var below = (level ?? 5) - 1;
            Assert.True(filter.Leaks(line, new OutputFilter.Context(Phase.Approach, hintLevelReached: below)), $"{id} at {below}: {line}");
            if (level is { } reached)
                Assert.False(filter.Leaks(line, new OutputFilter.Context(Phase.Approach, hintLevelReached: reached)), $"{id} at {reached}: {line}");
        }
        // The statement's own words stay sayable.
        var kth = new OutputFilter(Dossier("kth-largest-element-in-a-stream"));
        Assert.False(kth.Leaks("You're returning the k-th largest after each add.", new OutputFilter.Context(Phase.Approach)));
        Assert.False(kth.Leaks("Is the top key unique?", new OutputFilter.Context(Phase.Approach)));
    }

    [Fact]
    public void PaceIsRelative()
    {
        BuiltCatalog.Need();
        ExpectNoIssues(CatalogSafety.Rule.Pace);
    }
}
