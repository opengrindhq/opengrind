using OpenGrind.Core;
using OpenGrind.Runner;
using ValueType = OpenGrind.Core.ValueType;

namespace OpenGrind.Runner.Tests;

/// The `@datastructures-js/priority-queue` globals in harness.js: the API the usual judges'
/// JavaScript has, checked against sorting and on the bundled Kth Largest dossier.
public class JavaScriptPriorityQueueTests
{
    /// `check()` runs JavaScript and returns what it observed, one string per fact.
    private static readonly ProblemDossier probe = Fixtures.MakeDossier("probe", Fixtures.Function("check", [], returns: "list<string>"));

    private static async Task<List<string>> Run(string code)
    {
        await Fixtures.RequireInstalled(CodeLanguage.JavaScript);
        var result = await Fixtures.SharedRunner.Run(code.ReplaceLineEndings("\n"), CodeLanguage.JavaScript, probe, [Fixtures.Test("t", [], new List<JSONValue>())]);
        var actual = result.Cases.FirstOrDefault()?.Actual?.ArrayValue;
        Assert.True(actual is not null, result.DebugText);
        return actual.Select(v => v.StringValue).OfType<string>().ToList();
    }

    /// Random operations come out in the same order as sorting, for every kind of queue.
    [Fact]
    public async Task MatchesSorting()
    {
        var problems = await Run("""
            function check() {
                let state = 7;
                const random = (n) => { state = (state * 1103515245 + 12345) % 2147483648; return state % n; };
                const ascending = (a, b) => a - b;
                const descending = (a, b) => b - a;
                const kinds = [
                    ['min', () => new MinPriorityQueue(), ascending, []],
                    ['max', () => new MaxPriorityQueue(), descending, []],
                    ['compare', () => new PriorityQueue(ascending), ascending, []],
                    ['getter', () => new MinPriorityQueue((x) => -x), descending, []],
                    ['fromArray', () => MaxPriorityQueue.fromArray([5, 3, 9, 1, 1, 7]), descending, [5, 3, 9, 1, 1, 7]],
                    ['strings', () => new MinPriorityQueue(), (a, b) => (a < b ? -1 : a > b ? 1 : 0), []],
                    // Judge solutions often pass a boolean comparator; the package only asks `> 0`.
                    ['boolean', () => new PriorityQueue((a, b) => a > b), ascending, []],
                    ['booleanMax', () => new PriorityQueue((a, b) => a < b), descending, []],
                    ['booleanFromArray', () => PriorityQueue.fromArray([4, 9, 2, 2, 7], (a, b) => a > b), ascending, [4, 9, 2, 2, 7]],
                ];
                const problems = [];
                for (const [name, make, order, initial] of kinds) {
                    const queue = make();
                    const model = initial.slice();
                    const value = () => (name === 'strings' ? 'k' + random(40) : random(60) - 30);
                    for (let step = 0; step < 3000 && problems.length < 5; step++) {
                        model.sort(order);
                        const op = random(10);
                        if (op < 5) {
                            const v = value();
                            if (queue.enqueue(v) !== queue) problems.push(`${name}: enqueue didn't return the queue`);
                            model.push(v);
                        } else if (op < 8) {
                            const got = queue.dequeue();
                            const want = model.length > 0 ? model.shift() : null;
                            if (got !== want) problems.push(`${name} step ${step}: dequeue gave ${got}, want ${want}`);
                        } else if (op < 9) {
                            const front = queue.front();
                            const back = queue.back();
                            const want = model.length > 0 ? [model[0], model[model.length - 1]] : [null, null];
                            if (front !== want[0] || back !== want[1]) problems.push(`${name} step ${step}: front/back ${front}/${back}, want ${want}`);
                        } else {
                            const array = queue.toArray();
                            if (array.join() !== model.join() || queue.size() !== model.length || queue.isEmpty() !== (model.length === 0)) {
                                problems.push(`${name} step ${step}: toArray ${array.length}, size ${queue.size()}, want ${model.length}`);
                            }
                        }
                    }
                }
                return problems;
            }
            """);
        Assert.Empty(problems);
    }

    /// The rest of the API: aliases, empty queues, objects, remove, errors, require.
    [Fact]
    public async Task Api()
    {
        var facts = await Run("""
            const { MinPriorityQueue: Required, MaxPriorityQueue: RequiredMax } = require('@datastructures-js/priority-queue');

            function check() {
                const facts = [];
                const q = new MinPriorityQueue();
                facts.push(`empty: ${q.dequeue()} ${q.front()} ${q.back()} ${q.size()} ${q.isEmpty()}`);
                q.push(3).push(1).push(2);
                facts.push(`pop: ${q.pop()} ${q.pop()} size ${q.size()}`);
                q.clear();
                facts.push(`clear: ${q.size()} ${q.isEmpty()}`);

                const tasks = new MaxPriorityQueue((task) => task.cost);
                tasks.enqueue({ name: 'a', cost: 2 }).enqueue({ name: 'b', cost: 9 }).enqueue({ name: 'c', cost: 5 });
                facts.push(`objects: ${tasks.dequeue().name} ${tasks.front().name} ${tasks.back().name}`);
                facts.push(`contains: ${tasks.contains((t) => t.name === 'a')} ${tasks.contains((t) => t.name === 'b')}`);
                const removed = tasks.remove((t) => t.cost < 5);
                facts.push(`remove: ${removed.map((t) => t.name)} left ${tasks.toArray().map((t) => t.name)}`);

                const pairs = new PriorityQueue((a, b) => a[0] - b[0] || b[1] - a[1]);
                [[2, 1], [1, 1], [2, 5], [1, 3]].forEach((p) => pairs.enqueue(p));
                facts.push(`compare: ${pairs.toArray().map((p) => p.join(':')).join(' ')} size ${pairs.size()}`);
                const fromArray = PriorityQueue.fromArray([4, 8, 1], (a, b) => b - a);
                facts.push(`fromArray: ${fromArray.dequeue()} ${fromArray.dequeue()} ${fromArray.dequeue()} ${fromArray.dequeue()}`);

                for (const make of [() => new PriorityQueue(), () => new MinPriorityQueue({ priority: (x) => x })]) {
                    try { make(); facts.push('no error'); } catch (error) { facts.push(`${error.name}: ${error.message.split(',')[0]}`); }
                }
                facts.push(`require: ${Required === MinPriorityQueue} ${RequiredMax === MaxPriorityQueue}`);
                return facts;
            }
            """);
        Assert.Equal(
        [
            "empty: null null null 0 true",
            "pop: 1 2 size 1",
            "clear: 0 true",
            "objects: b c a",
            "contains: true false",
            "remove: a left c",
            "compare: 1:3 1:1 2:5 2:1 size 4",
            "fromArray: 8 4 1 null",
            "TypeError: PriorityQueue needs a compare function",
            "TypeError: MinPriorityQueue takes a function that returns an element's priority",
            "require: true true",
        ], facts);
    }

    /// What the package does beyond the basics: { compare } options, iteration, fix, O(1) back, tie order.
    [Fact]
    public async Task PackageDetails()
    {
        var facts = await Run("""
            function check() {
                const facts = [];
                // priority-queue 6.4 still takes a version 5 style { compare } object; it is
                // used as given, so a MaxPriorityQueue with an ascending compare is smallest first.
                const legacyMin = new MinPriorityQueue({ compare: (a, b) => a - b }, [5, 1, 4]);
                const legacyMax = new MaxPriorityQueue({ compare: (a, b) => b - a }, [5, 1, 4]);
                const asGiven = new MaxPriorityQueue({ compare: (a, b) => a - b }, [5, 1, 4]);
                facts.push(`compare option: ${legacyMin.toArray()} ${legacyMax.toArray()} ${asGiven.toArray()}`);

                const drained = new MaxPriorityQueue(null, [2, 8, 5]);
                facts.push(`iterate: ${[...drained]} then size ${drained.size()}`);

                const tasks = new MinPriorityQueue((task) => task.cost);
                const a = { name: 'a', cost: 1 }, b = { name: 'b', cost: 2 }, c = { name: 'c', cost: 3 };
                [a, b, c].forEach((task) => tasks.enqueue(task));
                a.cost = 9;
                facts.push(`fix: ${tasks.fix() === tasks} ${tasks.front().name} ${tasks.back().name}`);

                let calls = 0;
                const counted = new PriorityQueue((x, y) => { calls++; return x - y; });
                for (let i = 0; i < 1000; i++) counted.enqueue((i * 7919) % 1000);
                calls = 0;
                for (let i = 0; i < 1000; i++) counted.back();
                facts.push(`back: ${counted.back()} with ${calls} compares`);
                for (let i = 0; i < 999; i++) counted.dequeue();
                facts.push(`back after dequeues: ${counted.back()} ${counted.front()}`);

                // Equal priorities: toArray must list them in the order dequeue gives them.
                const ties = new MinPriorityQueue((task) => task.cost);
                for (let i = 0; i < 12; i++) ties.enqueue({ name: 't' + i, cost: i % 3 });
                const listed = ties.toArray().map((t) => t.name).join(' ');
                const dequeued = [];
                while (!ties.isEmpty()) dequeued.push(ties.dequeue().name);
                facts.push(`ties: ${listed === dequeued.join(' ')}`);

                const mixed = new MinPriorityQueue(null, [6, 1, 4, 3, 2]);
                facts.push(`remove in order: ${mixed.remove((x) => x % 2 === 0)} left ${mixed.toArray()} back ${mixed.back()}`);
                for (const call of [() => mixed.contains(3), () => mixed.remove()]) {
                    try { call(); facts.push('no error'); } catch (error) { facts.push(`${error.name}: ${error.message.split(',')[0]}`); }
                }
                return facts;
            }
            """);
        Assert.Equal(
        [
            "compare option: 1,4,5 5,4,1 1,4,5",
            "iterate: 8,5,2 then size 0",
            "fix: true b a",
            "back: 999 with 0 compares",
            "back after dequeues: 999 999",
            "ties: true",
            "remove in order: 2,4,6 left 1,3 back 3",
            "TypeError: contains takes a function",
            "TypeError: remove takes a function",
        ], facts);
    }

    /// The candidate's own class of the same name wins.
    [Fact]
    public async Task CandidateClassShadowsTheGlobal()
    {
        var facts = await Run("""
            class MinPriorityQueue {
                constructor() { this.items = []; }
                enqueue(x) { this.items.push(x); }
                mine() { return 'mine'; }
            }

            function check() {
                return [new MinPriorityQueue().mine(), String(typeof MaxPriorityQueue)];
            }
            """);
        Assert.Equal(["mine", "function"], facts);
    }

    /// A design problem's class is never taken from the harness.
    [Fact]
    public async Task ProvidedClassIsNotTheCandidates()
    {
        await Fixtures.RequireInstalled(CodeLanguage.JavaScript);
        var design = new Signature.Design(new DesignSignature(
            "PriorityQueue", [],
            [new DesignSignature.Method("size", [], new ValueType.Int())]));
        var dossier = Fixtures.MakeDossier("pq", design);
        List<TestCase> tests =
        [
            new("t", [new List<JSONValue> { "PriorityQueue", "size" }, new List<JSONValue> { new List<JSONValue>(), new List<JSONValue>() }],
                new List<JSONValue> { JSONValue.NullValue, 0 }),
        ];
        var result = await Fixtures.SharedRunner.Run("// nothing yet\n", CodeLanguage.JavaScript, dossier, tests);
        Assert.True(result.Status == RunResult.StatusType.CompileError, result.DebugText);
        Assert.Equal("No class named PriorityQueue is defined.", result.Message);
    }

    // MARK: - Kth Largest

    /// The catalog question's tests, from the build `scripts/bundle-catalog.sh` leaves in `mac/build/catalog`: this target doesn't
    /// depend on the dossier project. A class question's tests are `{calls, inputs}`; the runner takes them as `[calls, inputs]`,
    /// which is what `CatalogQuestion.Dossier()` does too.
    private static string KthLargestFile => Path.Combine(Fixtures.RepoRoot, "mac", "build", "catalog", "q", "kth-largest-element-in-a-stream.json");

    /// Whether `scripts/bundle-catalog.sh` has been run; the test that reads the built question skips, with that reason, when it hasn't.
    private static bool Built => File.Exists(KthLargestFile);

    private static ProblemDossier KthLargest()
    {
        var question = JSONValue.Parse(File.ReadAllBytes(KthLargestFile));
        var tests = question["tests"] ?? throw new InvalidDataException("no tests");
        List<TestCase> Cases(string key, bool visible) =>
            (tests[key]?.ArrayValue ?? throw new InvalidDataException(key)).Select(test =>
            {
                var args = test["args"]!;
                var id = test["id"]!.StringValue!;
                return new TestCase(id, [args["calls"]!, args["inputs"]!], test["expected"]!,
                    category: id.StartsWith("large", StringComparison.Ordinal) ? TestCase.CategoryType.Large : TestCase.CategoryType.Basic, visible: visible);
            }).ToList();
        var design = new Signature.Design(new DesignSignature(
            "KthLargest", [new Param("k", new ValueType.Int()), new Param("nums", new ValueType.List(new ValueType.Int()))],
            [new DesignSignature.Method("add", [new Param("val", new ValueType.Int())], new ValueType.Int())]));
        var dossier = Fixtures.MakeDossier("kth-largest-element-in-a-stream", design);
        dossier.Tests = [.. Cases("examples", visible: true), .. Cases("hidden", visible: false)];
        return dossier;
    }

    public static TheoryData<string> Preambles => new(
    [
        "",
        "const { MinPriorityQueue } = require('@datastructures-js/priority-queue');\n\n",
    ]);

    /// Kth Largest with MinPriorityQueue passes every bundled test.
    [Theory]
    [MemberData(nameof(Preambles))]
    public async Task KthLargestWithAHeap(string preamble)
    {
        if (!TestInputs.Need(Built, "the built catalog", run: "mac/scripts/bundle-catalog.sh")) Assert.Skip("run mac/scripts/bundle-catalog.sh first");
        await Fixtures.RequireInstalled(CodeLanguage.JavaScript);
        var dossier = KthLargest();
        var code = preamble + """
            class KthLargest {
                constructor(k, nums) {
                    this.k = k;
                    this.heap = new MinPriorityQueue();
                    for (const num of nums) this.add(num);
                }

                add(val) {
                    this.heap.enqueue(val);
                    if (this.heap.size() > this.k) this.heap.dequeue();
                    return this.heap.front();
                }
            }
            """.ReplaceLineEndings("\n");
        var result = await Fixtures.SharedRunner.Run(code, CodeLanguage.JavaScript, dossier, dossier.Tests);
        Assert.True(result.Status == RunResult.StatusType.Passed, result.DebugText);
        Assert.Equal(dossier.Tests.Count, result.PassedCount);
        Assert.Equal(23, dossier.Tests.Count);
        Assert.Contains(dossier.Tests, t => t.Category == TestCase.CategoryType.Large);
    }
}
