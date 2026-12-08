using System.Text.Json.Serialization;
using OpenGrind.Core;

namespace OpenGrind.Dossier;

/// A dossier plus material that exists only to verify it (`opengrind dossier verify`).
///
/// The extra material never ships in the dossier. Large inputs would bloat the prompt
/// prefix the talker and thinker read, so they arrive as generator snippets the verifier
/// runs; implementations of the wrong approaches are only needed to prove that each
/// counterexample really breaks its approach. See docs/mac/modules/dossier.md.
public sealed record DossierDraft
{
    [JsonRequired] public ProblemDossier Dossier { get; set; }
    /// Big inputs described as code. The verifier runs each generator and takes the
    /// expected value from the optimal reference.
    [JsonRequired] public List<LargeTestSpec> LargeTests { get; set; }
    /// One per wrong approach: a faithful implementation of the wrong idea and the test
    /// that is supposed to break it.
    [JsonRequired] public List<WrongApproachCheck> WrongApproachChecks { get; set; }

    public DossierDraft(ProblemDossier dossier, List<LargeTestSpec>? largeTests = null, List<WrongApproachCheck>? wrongApproachChecks = null)
    {
        Dossier = dossier;
        LargeTests = largeTests ?? [];
        WrongApproachChecks = wrongApproachChecks ?? [];
    }

    [JsonConstructor] internal DossierDraft() { Dossier = null!; LargeTests = []; WrongApproachChecks = []; }
}

/// A large test written as a Python generator instead of literal arguments.
public sealed record LargeTestSpec
{
    [JsonRequired] public string Id { get; set; } = "";
    [JsonRequired] public string Note { get; set; } = "";
    /// Python defining `generate()`, which returns the positional arguments in JSON form
    /// (for design problems, `[ops, opArgs]`). Must be deterministic (seeded).
    [JsonRequired] public string GeneratorPython { get; set; } = "";

    public LargeTestSpec(string id, string note, string generatorPython)
    {
        Id = id;
        Note = note;
        GeneratorPython = generatorPython;
    }

    [JsonConstructor] internal LargeTestSpec() { }
}

/// Evidence that a wrong approach is really wrong: `naivePython` must fail the test
/// `counterexampleTestId`, whose arguments are the spoken counterexample.
public sealed record WrongApproachCheck
{
    [JsonRequired] public string WrongApproachId { get; set; } = "";
    [JsonRequired] public string CounterexampleTestId { get; set; } = "";
    /// The wrong idea implemented with the dossier signature and harness conventions.
    [JsonRequired] public string NaivePython { get; set; } = "";

    public WrongApproachCheck(string wrongApproachId, string counterexampleTestId, string naivePython)
    {
        WrongApproachId = wrongApproachId;
        CounterexampleTestId = counterexampleTestId;
        NaivePython = naivePython;
    }

    [JsonConstructor] internal WrongApproachCheck() { }
}
