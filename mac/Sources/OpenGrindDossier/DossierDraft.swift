import Foundation
import OpenGrindCore

/// A dossier plus material that exists only to verify it (`opengrind dossier verify`).
///
/// The extra material never ships in the dossier. Large inputs would bloat the prompt
/// prefix the talker and thinker read, so they arrive as generator snippets the verifier
/// runs; implementations of the wrong approaches are only needed to prove that each
/// counterexample really breaks its approach. See docs/mac/modules/dossier.md.
public struct DossierDraft: Codable, Sendable, Hashable {
    public var dossier: ProblemDossier
    /// Big inputs described as code. The verifier runs each generator and takes the
    /// expected value from the optimal reference.
    public var largeTests: [LargeTestSpec]
    /// One per wrong approach: a faithful implementation of the wrong idea and the test
    /// that is supposed to break it.
    public var wrongApproachChecks: [WrongApproachCheck]

    public init(dossier: ProblemDossier, largeTests: [LargeTestSpec] = [], wrongApproachChecks: [WrongApproachCheck] = []) {
        self.dossier = dossier
        self.largeTests = largeTests
        self.wrongApproachChecks = wrongApproachChecks
    }
}

/// A large test written as a Python generator instead of literal arguments.
public struct LargeTestSpec: Codable, Sendable, Hashable, Identifiable {
    public var id: String
    public var note: String
    /// Python defining `generate()`, which returns the positional arguments in JSON form
    /// (for design problems, `[ops, opArgs]`). Must be deterministic (seeded).
    public var generatorPython: String

    public init(id: String, note: String, generatorPython: String) {
        self.id = id
        self.note = note
        self.generatorPython = generatorPython
    }
}

/// Evidence that a wrong approach is really wrong: `naivePython` must fail the test
/// `counterexampleTestId`, whose arguments are the spoken counterexample.
public struct WrongApproachCheck: Codable, Sendable, Hashable {
    public var wrongApproachId: String
    public var counterexampleTestId: String
    /// The wrong idea implemented with the dossier signature and harness conventions.
    public var naivePython: String

    public init(wrongApproachId: String, counterexampleTestId: String, naivePython: String) {
        self.wrongApproachId = wrongApproachId
        self.counterexampleTestId = counterexampleTestId
        self.naivePython = naivePython
    }
}
