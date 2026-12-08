import Foundation
import OpenGrindCore
import OpenGrindRunner
@testable import OpenGrindDossier

/// Two small but complete dossiers: a function problem (closest pair sum) and a design
/// problem (a tally counter). Expected values are computed by Swift twins of the Python
/// references, so the fixture itself can't contain a wrong answer.
enum Fixtures {
    // MARK: - Closest pair sum

    static let optimalPython = """
        def closest_pair_sum(nums, target):
            nums = sorted(nums)
            i, j = 0, len(nums) - 1
            best = abs(nums[0] + nums[1] - target)
            while i < j:
                s = nums[i] + nums[j]
                best = min(best, abs(s - target))
                if s < target:
                    i += 1
                elif s > target:
                    j -= 1
                else:
                    return 0
            return best
        """

    static let brutePython = """
        def closest_pair_sum(nums, target):
            best = None
            for i in range(len(nums)):
                for j in range(i + 1, len(nums)):
                    d = abs(nums[i] + nums[j] - target)
                    best = d if best is None else min(best, d)
            return best
        """

    static let adjacentPython = """
        def closest_pair_sum(nums, target):
            nums = sorted(nums)
            return min(abs(a + b - target) for a, b in zip(nums, nums[1:]))
        """

    static let halfPython = """
        def closest_pair_sum(nums, target):
            near = sorted(nums, key=lambda x: abs(2 * x - target))
            return abs(near[0] + near[1] - target)
        """

    /// Swift twin of `optimalPython`.
    static func closestPairSum(_ nums: [Int64], _ target: Int64) -> Int64 {
        let sorted = nums.sorted()
        var (i, j) = (0, sorted.count - 1)
        var best = Int64.max
        while i < j {
            let sum = sorted[i] + sorted[j]
            best = min(best, abs(sum - target))
            if sum < target { i += 1 } else if sum > target { j -= 1 } else { return 0 }
        }
        return best
    }

    /// Swift twin of `adjacentPython`, the wrong idea of only pairing neighbours after sorting.
    static func adjacentOnly(_ nums: [Int64], _ target: Int64) -> Int64 {
        let sorted = nums.sorted()
        return zip(sorted, sorted.dropFirst()).map { abs($0 + $1 - target) }.min() ?? 0
    }

    /// Swift twin of `halfPython`, the wrong idea of taking the two values nearest target/2.
    static func nearestToHalf(_ nums: [Int64], _ target: Int64) -> Int64 {
        let near = nums.enumerated().sorted { (abs(2 * $0.element - target), $0.offset) < (abs(2 * $1.element - target), $1.offset) }
        return abs(near[0].element + near[1].element - target)
    }

    static func arguments(_ args: [JSONValue]) -> ([Int64], Int64) {
        (args[0].arrayValue!.map { $0.intValue! }, args[1].intValue!)
    }

    static let closestPairTests: [TestCase] = {
        let rows: [(String, [Int64], Int64, TestCase.Category, Bool, String?)] = [
            ("example-1", [2, 7, 11, 15], 20, .basic, true, nil),
            ("example-2", [-1, 4, 6], 3, .basic, true, nil),
            ("two-equal", [5, 5], 10, .edge, false, "smallest input, exact hit"),
            ("two-far", [1, 2], 100, .edge, false, "smallest input, far from target"),
            ("all-negative", [-5, -3, -1], -9, .edge, false, nil),
            ("all-equal", [4, 4, 4, 4], 7, .edge, false, nil),
            ("extremes", [1_000_000_000, -1_000_000_000], 0, .edge, false, "values at the limits"),
            ("adjacent-trap", [1, 3, 8, 9], 10, .edge, false, "breaks pairing neighbours only"),
            ("half-trap", [1, 5, 9], 10, .edge, false, "breaks nearest-to-half"),
            ("exact-hit", [1, 2, 3, 4, 5], 8, .basic, false, nil),
            ("mixed-1", [10, 22, 28, 29, 30, 40], 54, .basic, false, nil),
            ("mixed-2", [-10, -4, 0, 3, 9, 12], 1, .basic, false, nil),
            ("mixed-3", [7, 1, 5, 3], 100, .basic, false, nil),
            ("zeros", [0, 0, 0], 1, .edge, false, nil),
            ("unsorted", [9, -2, 14, 3, 6, -7], 5, .basic, false, nil),
            ("duplicates", [2, 2, 3, 3], 5, .edge, false, nil),
            ("below-all", [3, 4, 5], 0, .edge, false, nil),
        ]
        return rows.map { id, nums, target, category, visible, note in
            TestCase(
                id: id, args: [.array(nums.map { .int($0) }), .int(target)], expected: .int(closestPairSum(nums, target)),
                category: category, visible: visible, note: note
            )
        }
    }()

    static let closestPair = ProblemDossier(
        id: "closest-pair-sum",
        title: "Closest Pair Sum",
        difficulty: .medium,
        topics: ["arrays", "sorting"],
        statement: """
            You are given an array of integers `nums` and an integer `target`. Choose two elements at different \
            positions and add them. Return the smallest possible absolute difference between that sum and `target`.
            """,
        examples: [
            Example(input: "nums = [2, 7, 11, 15], target = 20", output: "2", explanation: "7 + 15 = 22 and 7 + 11 = 18 are both 2 away."),
            Example(input: "nums = [-1, 4, 6], target = 3", output: "0", explanation: nil),
        ],
        constraints: ["2 <= nums.length <= 10^5", "-10^9 <= nums[i], target <= 10^9"],
        signature: .function(FunctionSignature(
            name: "closest_pair_sum",
            params: [Param(name: "nums", type: .list(.int)), Param(name: "target", type: .int)],
            returns: .long
        )),
        compare: .exact,
        clarifications: [
            Clarification(question: "Can I use the same element twice?", answer: "No, two different positions.", volunteer: true),
            Clarification(question: "Can values be negative?", answer: "Yes."),
            Clarification(question: "Are there always at least two elements?", answer: "Yes."),
            Clarification(question: "Can there be duplicates?", answer: "Yes."),
            Clarification(question: "Do I return the pair?", answer: "No, just the smallest difference."),
            Clarification(question: "Can the sum overflow?", answer: "Sums fit in 64 bits."),
        ],
        solutionLadder: [
            SolutionStep(
                id: "brute_force", name: "Try every pair", idea: "Check every pair of positions and keep the best difference.",
                timeComplexity: "O(n^2)", spaceComplexity: "O(1)", optimal: false, keyInsight: "Every pair is a candidate.",
                referencePython: brutePython, commonBugs: ["Pairing an element with itself."]
            ),
            SolutionStep(
                id: "sort_two_pointers", name: "Sort, then walk inward from both ends",
                idea: "Sort, put one index at each end, and move the one that brings the sum toward the target.",
                timeComplexity: "O(n log n)", spaceComplexity: "O(1)", optimal: true,
                keyInsight: "In sorted order, a sum that is too small can only grow by moving the left index.",
                referencePython: optimalPython, commonBugs: ["Stopping one step early.", "Not returning early on an exact hit."]
            ),
        ],
        wrongApproaches: [
            WrongApproach(
                id: "adjacent_after_sort", idea: "Sort and only look at neighbours.",
                whyWrong: "The best pair can be far apart in sorted order.",
                counterexample: "Try 1, 3, 8, 9 with target 10.", probe: "Does the best pair have to be next to each other?"
            ),
            WrongApproach(
                id: "nearest_to_half", idea: "Take the two values closest to half the target.",
                whyWrong: "Two values far from half can balance each other.",
                counterexample: "Try 1, 5, 9 with target 10.", probe: "Could two numbers far from half still add up exactly?"
            ),
        ],
        hints: [
            Hint(level: 1, text: "What would sorting the numbers let you say about sums?", when: "stuck on brute force for 5 minutes"),
            Hint(level: 2, text: "Look at the smallest and the largest together. What if their sum is too small?", when: "sorted but stuck"),
            Hint(level: 3, text: "If the sum is too small, nothing paired with the smallest value can do better than the largest.", when: "close, missing why"),
        ],
        tests: closestPairTests,
        followUps: [
            FollowUp(question: "What if the array were already sorted?", goodAnswer: "Then it's linear time and constant space."),
            FollowUp(question: "What about three numbers?", goodAnswer: "Fix one and run the same scan on the rest: quadratic."),
        ],
        timePlan: .standard45,
        rubric: RubricDimension.dimensions(for: .coding).map { RubricItem(dimension: $0, strong: "Clear and correct.", weak: "Vague or wrong.") },
        neverReveal: ["two pointers", "sort the array first"],
        vocabulary: ["nums", "target", "closest pair sum", "sort", "pointer"],
        interviewerNotes: "Most candidates start with all pairs. Push for the sorted scan.",
        provenance: "test fixture"
    )

    static let closestPairDraft = DossierDraft(
        dossier: closestPair,
        largeTests: [],
        wrongApproachChecks: [
            WrongApproachCheck(wrongApproachId: "adjacent_after_sort", counterexampleTestId: "adjacent-trap", naivePython: adjacentPython),
            WrongApproachCheck(wrongApproachId: "nearest_to_half", counterexampleTestId: "half-trap", naivePython: halfPython),
        ]
    )

    /// The fake runner's view of every Python program above.
    static func closestPairPrograms() -> [(String, FakeCodeRunner.Program)] {
        [
            (optimalPython, .function { let (n, t) = arguments($0); return .int(closestPairSum(n, t)) }),
            (brutePython, .function { let (n, t) = arguments($0); return .int(closestPairSum(n, t)) }),
            (adjacentPython, .function { let (n, t) = arguments($0); return .int(adjacentOnly(n, t)) }),
            (halfPython, .function { let (n, t) = arguments($0); return .int(nearestToHalf(n, t)) }),
        ]
    }

    // MARK: - Tally (design)

    static let tallyPython = """
        class Tally:
            def __init__(self):
                self.counts = {}
            def add(self, x):
                self.counts[x] = self.counts.get(x, 0) + 1
            def count(self, x):
                return self.counts.get(x, 0)
        """

    static let tally = ProblemDossier(
        id: "tally",
        title: "Tally",
        difficulty: .easy,
        topics: ["design", "hashing"],
        statement: "Implement a class `Tally` that records numbers with `add(x)` and reports with `count(x)` how many times `x` was added.",
        examples: [
            Example(input: "add(5), add(5), count(5)", output: "2"),
            Example(input: "count(1)", output: "0"),
        ],
        constraints: ["-10^9 <= x <= 10^9", "At most 10^5 calls."],
        signature: .design(DesignSignature(
            className: "Tally",
            constructor: [],
            methods: [
                DesignSignature.Method(name: "add", params: [Param(name: "x", type: .int)], returns: .void),
                DesignSignature.Method(name: "count", params: [Param(name: "x", type: .int)], returns: .int),
            ]
        )),
        compare: .exact,
        clarifications: (1...6).map { Clarification(question: "Question \($0)?", answer: "Answer \($0).") },
        solutionLadder: [
            SolutionStep(id: "scan_list", name: "Keep a list", idea: "Append and count by scanning.", timeComplexity: "O(n) per count",
                         spaceComplexity: "O(n)", optimal: false, keyInsight: "Store everything."),
            SolutionStep(id: "hash_map", name: "Count in a map", idea: "Keep a count per value.", timeComplexity: "O(1)",
                         spaceComplexity: "O(distinct)", optimal: true, keyInsight: "Only counts matter.", referencePython: tallyPython),
        ],
        wrongApproaches: [],
        hints: [
            Hint(level: 1, text: "What do you actually need to remember?", when: "storing everything"),
            Hint(level: 2, text: "Could you keep one number per distinct value?", when: "still scanning"),
            Hint(level: 3, text: "Map each value to how many times you've seen it.", when: "running out of time"),
        ],
        tests: [
            TestCase(id: "example-1", args: [["Tally", "add", "add", "count"], [[], [5], [5], [5]]], expected: [nil, nil, nil, 2], visible: true),
            TestCase(id: "example-2", args: [["Tally", "count"], [[], [1]]], expected: [nil, 0], visible: true),
        ],
        followUps: [FollowUp(question: "What if values arrive from many threads?", goodAnswer: "Lock or shard the map.")],
        timePlan: .standard45,
        rubric: RubricDimension.dimensions(for: .coding).map { RubricItem(dimension: $0, strong: "Good.", weak: "Bad.") },
        neverReveal: ["hash map of counts"],
        vocabulary: ["tally", "add", "count"],
        interviewerNotes: "Short warm-up problem.",
        provenance: "test fixture"
    )

    // MARK: - Model output

    /// What Claude returns for the tally problem under the draft schema: every property
    /// present, nulls for absent optionals, keys alphabetical (the schema is serialised
    /// with sorted keys), and one enum in the wrong case, which structured outputs allow.
    static let generatedTallyJSON = """
        {"dossier":{"clarifications":[{"answer":"Yes.","question":"Can x be negative?","volunteer":false},\
        {"answer":"Zero.","question":"What does count return for a value never added?","volunteer":true}],\
        "compare":{"mode":"exact"},"constraints":["-10^9 <= x <= 10^9"],"difficulty":"Easy","figures":[],\
        "examples":[{"explanation":null,"input":"add(5), add(5), count(5)","output":"2"},\
        {"explanation":"Nothing was added.","input":"count(1)","output":"0"}],\
        "followUps":[{"goodAnswer":"Lock or shard the map.","question":"What about many threads?"}],\
        "hints":[{"level":1,"text":"What do you need to remember?","when":"storing everything"}],\
        "id":"tally","interviewerNotes":"Warm-up.","neverReveal":["hash map of counts"],"provenance":"generated",\
        "rubric":[{"dimension":"coding","strong":"Clean.","weak":"Messy."}],"schemaVersion":1,\
        "signature":{"design":{"className":"Tally","constructor":[],"methods":[\
        {"name":"add","params":[{"name":"x","type":"int"}],"returns":"void"},\
        {"name":"count","params":[{"name":"x","type":"int"}],"returns":"int"}]},"kind":"design"},\
        "solutionLadder":[{"commonBugs":[],"id":"hash_map","idea":"Count per value.","keyInsight":"Only counts matter.",\
        "name":"Count in a map","optimal":true,"referencePython":"class Tally:\\n    pass","spaceComplexity":"O(k)",\
        "timeComplexity":"O(1)"},{"commonBugs":["Off by one."],"id":"scan","idea":"Scan a list.","keyInsight":"Store all.",\
        "name":"Keep a list","optimal":false,"referencePython":null,"spaceComplexity":"O(n)","timeComplexity":"O(n)"}],\
        "statement":"Implement `Tally`.",\
        "teaching":{"intuition":"Store every value, then count on demand.","prerequisites":["hash maps"]},\
        "tests":[{"args":[["Tally","add","add","count"],[[],[5],[5],[5]]],\
        "category":"basic","expected":[null,null,null,2],"id":"example-1","note":null,"visible":true},\
        {"args":[["Tally","count"],[[],[1]]],"category":"edge","expected":[null,0],"id":"example-2",\
        "note":"never added","visible":true}],\
        "timePlan":{"approach":9,"clarify":4,"coding":18,"followUps":4,"intro":2,"testing":6,"wrapUp":2},\
        "title":"Tally","topics":["design"],"vocabulary":["tally"],"wrongApproaches":[]},\
        "largeTests":[{"generatorPython":"def generate():\\n    return [['Tally'], [[]]]","id":"many-adds","note":"10^4 adds"}],\
        "wrongApproachChecks":[]}
        """
}

extension LocalCodeRunner.Configuration {
    /// The runner for a test that expects code to pass: limits far above what the code needs, so a busy Mac never turns a correct
    /// run into a timeout (the runner target's `.forTests` does the same). A test about a limit makes a runner with the app's own.
    static func forTests() -> Self {
        .init(perTestTimeout: .seconds(120), totalTimeout: .seconds(600), compileTimeout: .seconds(600),
              workDirectory: TestCaches.runs, cacheDirectory: TestCaches.cppRuntime)
    }
}

/// The runner's caches (the C++ runtime, the Java recorder) for this test process alone, removed when it ends. A folder shared by
/// every test run on the Mac was shared by two runs at once: one run's Java recorder, built from other harness files, cleared the
/// other's out from under it ("No class named Solution", 28 Nov).
enum TestCaches {
    static let directory: URL = {
        let url = FileManager.default.temporaryDirectory.appendingPathComponent("opengrind-test-caches-\(UUID().uuidString)", isDirectory: true)
        try? FileManager.default.createDirectory(at: url, withIntermediateDirectories: true)
        atexit { try? FileManager.default.removeItem(at: TestCaches.directory) }
        return url
    }()

    /// Where one run's work folders go: this process's own.
    static let runs: URL = directory.appendingPathComponent("runs", isDirectory: true)
    static let cppRuntime: URL = directory.appendingPathComponent("cpp-runtime", isDirectory: true)
}
