import Foundation
import OpenGrindCore
import OpenGrindRunner
import Testing
@testable import OpenGrindDossier

/// The editor's language can change mid-interview, so every bundled problem has to run in
/// every language, not only the one its reference solution is written in (Python). Each
/// problem's tests are run here against a correct solution in C++, Java and JavaScript,
/// written against the starter code's signature, and against the dossier's own Python.
/// A language whose toolchain isn't installed is skipped, as in the runner's own tests.
@Suite("Bundled problems in every language", .serialized)
struct BundledLanguagesTests {
    static let runner = LocalCodeRunner(configuration: .forTests())

    /// The hand-made questions have hand-written solutions in every language (`solutions` below). The generated
    /// ones are verified in all four languages by CI (jobs/verify), so here they run in Python only: their reference
    /// solution is in the dossier, and running it through the app's own runner and comparison is what catches a
    /// question the app judges differently from CI.
    static func withSolutionsHere() throws -> [ProblemDossier] {
        let library = BuiltCatalog.library()
        return try library.list().problems.filter { solutions[$0.id] != nil }.map { try library.load(id: $0.id) }
    }

    /// The questions whose Python reference runs here: the hand-made ones, and a fixed sample of the generated ones (every 80th by id,
    /// about 50). All of them, some 3,900 processes, took 41 minutes of a loaded run (28 Nov); jobs/verify runs every one in every
    /// language, and `jobs/local/local.sh check` runs it.
    /// The sample is chosen without the hidden tests; only the questions in it are read whole.
    static func pythonHere() async throws -> [ProblemDossier] {
        let all = try await BuiltCatalog.eachDossier(hiddenTests: false) { (id: $0.id, sql: $0.sql != nil) }
            .filter { !$0.sql }.map(\.id).sorted()
        let library = BuiltCatalog.library()
        return try all.enumerated().filter { solutions[$0.element] != nil || $0.offset % 80 == 0 }.map { try library.load(id: $0.element) }
    }

    @Test("every bundled problem has a solution here for every language", .enabled(if: BuiltCatalog.exists, "run mac/scripts/bundle-catalog.sh first"))
    func everyProblemIsCovered() throws {
        let handMade = try Self.withSolutionsHere()
        #expect(handMade.count == Self.solutions.count, "every hand-made question is in the catalog")
        for dossier in handMade {
            for language in [CodeLanguage.cpp, .java, .javascript] {
                #expect(Self.solutions[dossier.id]?[language] != nil, "\(dossier.id) in \(language.displayName)")
            }
        }
    }

    @Test("every bundled problem's tests pass in", .enabled(if: BuiltCatalog.exists, "run mac/scripts/bundle-catalog.sh first"), arguments: CodeLanguage.programming)
    func testsPass(in language: CodeLanguage) async throws {
        guard TestInputs.need(await Self.runner.availableLanguages().contains(language), language.displayName, run: "an install of \(language.displayName)") else {
            try Test.cancel("\(language.displayName) is not installed on this Mac")
        }
        // A SQL question has no Python reference: its queries run in SQLDossierTests.
        for dossier in try await (language == .python ? Self.pythonHere() : Self.withSolutionsHere()) {
            let code = language == .python
                ? dossier.solutionLadder.first(where: \.optimal)?.referencePython
                : Self.solutions[dossier.id]?[language]
            let solution = try #require(code, "\(dossier.id) has no \(language.displayName) solution")
            let result = await Self.runner.run(code: solution, language: language, dossier: dossier, tests: dossier.tests)
            #expect(result.language == language)
            #expect(result.status == .passed, "\(dossier.id) in \(language.displayName): \(result.summary) \(result.message ?? "")")
            #expect(result.cases.count == dossier.tests.count, "\(dossier.id): every test ran")
        }
    }

    // MARK: - Solutions, against each language's starter code

    static let solutions: [String: [CodeLanguage: String]] = [
        "best-time-to-buy-and-sell-stock": [
            .cpp: """
                class Solution {
                public:
                    int maxProfit(vector<int>& prices) {
                        int best = 0, low = INT_MAX;
                        for (int p : prices) { low = min(low, p); best = max(best, p - low); }
                        return best;
                    }
                };
                """,
            .java: """
                class Solution {
                    public int maxProfit(int[] prices) {
                        int best = 0, low = Integer.MAX_VALUE;
                        for (int p : prices) { low = Math.min(low, p); best = Math.max(best, p - low); }
                        return best;
                    }
                }
                """,
            .javascript: """
                function maxProfit(prices) {
                    let best = 0, low = Infinity;
                    for (const p of prices) { low = Math.min(low, p); best = Math.max(best, p - low); }
                    return best;
                }
                """,
        ],
        "coin-change": [
            .cpp: """
                class Solution {
                public:
                    int coinChange(vector<int>& coins, int amount) {
                        vector<int> best(amount + 1, INT_MAX);
                        best[0] = 0;
                        for (int a = 1; a <= amount; a++)
                            for (int c : coins)
                                if (c <= a && best[a - c] != INT_MAX) best[a] = min(best[a], best[a - c] + 1);
                        return best[amount] == INT_MAX ? -1 : best[amount];
                    }
                };
                """,
            .java: """
                class Solution {
                    public int coinChange(int[] coins, int amount) {
                        int[] best = new int[amount + 1];
                        java.util.Arrays.fill(best, Integer.MAX_VALUE);
                        best[0] = 0;
                        for (int a = 1; a <= amount; a++)
                            for (int c : coins)
                                if (c <= a && best[a - c] != Integer.MAX_VALUE) best[a] = Math.min(best[a], best[a - c] + 1);
                        return best[amount] == Integer.MAX_VALUE ? -1 : best[amount];
                    }
                }
                """,
            .javascript: """
                function coinChange(coins, amount) {
                    const best = new Array(amount + 1).fill(Infinity);
                    best[0] = 0;
                    for (let a = 1; a <= amount; a++)
                        for (const c of coins)
                            if (c <= a) best[a] = Math.min(best[a], best[a - c] + 1);
                    return best[amount] === Infinity ? -1 : best[amount];
                }
                """,
        ],
        "coin-change-ii": [
            .cpp: """
                class Solution {
                public:
                    int change(int amount, vector<int>& coins) {
                        vector<unsigned long long> ways(amount + 1, 0);
                        ways[0] = 1;
                        for (int c : coins)
                            for (int a = c; a <= amount; a++) ways[a] += ways[a - c];
                        return (int)ways[amount];
                    }
                };
                """,
            .java: """
                class Solution {
                    public int change(int amount, int[] coins) {
                        long[] ways = new long[amount + 1];
                        ways[0] = 1;
                        for (int c : coins)
                            for (int a = c; a <= amount; a++) ways[a] += ways[a - c];
                        return (int) ways[amount];
                    }
                }
                """,
            .javascript: """
                function change(amount, coins) {
                    const ways = new Array(amount + 1).fill(0);
                    ways[0] = 1;
                    for (const c of coins)
                        for (let a = c; a <= amount; a++) ways[a] += ways[a - c];
                    return ways[amount];
                }
                """,
        ],
        "kth-largest-element-in-a-stream": [
            .cpp: """
                class KthLargest {
                    int k;
                    std::priority_queue<int, vector<int>, std::greater<int>> heap;
                public:
                    KthLargest(int k, vector<int>& nums) : k(k) {
                        for (int x : nums) add(x);
                    }

                    int add(int val) {
                        heap.push(val);
                        if ((int)heap.size() > k) heap.pop();
                        return heap.top();
                    }
                };
                """,
            .java: """
                class KthLargest {
                    private final int k;
                    private final java.util.PriorityQueue<Integer> heap = new java.util.PriorityQueue<>();

                    public KthLargest(int k, int[] nums) {
                        this.k = k;
                        for (int x : nums) add(x);
                    }

                    public int add(int val) {
                        heap.add(val);
                        if (heap.size() > k) heap.poll();
                        return heap.peek();
                    }
                }
                """,
            .javascript: """
                class KthLargest {
                    constructor(k, nums) {
                        this.k = k;
                        this.heap = new MinPriorityQueue();
                        for (const x of nums) this.add(x);
                    }

                    add(val) {
                        this.heap.enqueue(val);
                        if (this.heap.size() > this.k) this.heap.dequeue();
                        return this.heap.front();
                    }
                }
                """,
        ],
        "trapping-rain-water": [
            .cpp: """
                class Solution {
                public:
                    int trap(vector<int>& height) {
                        int l = 0, r = (int)height.size() - 1, leftMax = 0, rightMax = 0, water = 0;
                        while (l < r) {
                            if (height[l] < height[r]) { leftMax = max(leftMax, height[l]); water += leftMax - height[l]; l++; }
                            else { rightMax = max(rightMax, height[r]); water += rightMax - height[r]; r--; }
                        }
                        return water;
                    }
                };
                """,
            .java: """
                class Solution {
                    public int trap(int[] height) {
                        int l = 0, r = height.length - 1, leftMax = 0, rightMax = 0, water = 0;
                        while (l < r) {
                            if (height[l] < height[r]) { leftMax = Math.max(leftMax, height[l]); water += leftMax - height[l]; l++; }
                            else { rightMax = Math.max(rightMax, height[r]); water += rightMax - height[r]; r--; }
                        }
                        return water;
                    }
                }
                """,
            .javascript: """
                function trap(height) {
                    let l = 0, r = height.length - 1, leftMax = 0, rightMax = 0, water = 0;
                    while (l < r) {
                        if (height[l] < height[r]) { leftMax = Math.max(leftMax, height[l]); water += leftMax - height[l]; l++; }
                        else { rightMax = Math.max(rightMax, height[r]); water += rightMax - height[r]; r--; }
                    }
                    return water;
                }
                """,
        ],
        "container-with-most-water": [
            .cpp: """
                class Solution {
                public:
                    int maxWater(vector<int>& heights) {
                        int l = 0, r = (int)heights.size() - 1, best = 0;
                        while (l < r) {
                            best = max(best, (r - l) * min(heights[l], heights[r]));
                            if (heights[l] <= heights[r]) l++; else r--;
                        }
                        return best;
                    }
                };
                """,
            .java: """
                class Solution {
                    public int maxWater(int[] heights) {
                        int l = 0, r = heights.length - 1, best = 0;
                        while (l < r) {
                            best = Math.max(best, (r - l) * Math.min(heights[l], heights[r]));
                            if (heights[l] <= heights[r]) l++; else r--;
                        }
                        return best;
                    }
                }
                """,
            .javascript: """
                function maxWater(heights) {
                    let l = 0, r = heights.length - 1, best = 0;
                    while (l < r) {
                        best = Math.max(best, (r - l) * Math.min(heights[l], heights[r]));
                        if (heights[l] <= heights[r]) l++; else r--;
                    }
                    return best;
                }
                """,
        ],
    ]
}
