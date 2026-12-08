import Foundation
import Observation
import OpenGrindCore

/// The person's own tests on a coding question in Practice and the online assessment: the list, the one open in its editor, and
/// each one's result from the last Run. A test that doesn't read (`CustomTests.parse`) is shown with its messages and left out of
/// Run. Results are only ever shown here: nothing reads them into a verdict, a count, History or a report.
@MainActor @Observable
final class CustomTestBench {
    let problem: ProblemDossier
    let fields: [CustomTests.Field]
    private(set) var tests: [CustomTest]
    /// The test open in its editor.
    private(set) var editing: String?
    /// The rows open, by id; nil until the person opens or closes one, when the first failing one is open.
    var opened: Set<String>?
    /// The last run's results, by id. A test edited since has none.
    private(set) var results: [String: CustomTestResult] = [:]
    /// The tests the run going now has.
    private(set) var running: Set<String> = []
    /// Told after every change to the list or a test's text, so it is kept (`PracticeModel.scheduleCustomTestSave`).
    @ObservationIgnored var changed: (() -> Void)?
    /// The custom run going now, so a test can wait for it.
    @ObservationIgnored var task: Task<Void, Never>?
    @ObservationIgnored private var generation = 0

    init(problem: ProblemDossier, saved: [CustomTest] = []) {
        self.problem = problem
        fields = CustomTests.fields(for: problem)
        tests = saved
    }

    func parsed(_ test: CustomTest) -> CustomTests.Parsed { CustomTests.parse(test.fields, for: problem) }

    func number(of id: String) -> Int { (ownTests.firstIndex { $0.id == id } ?? 0) + 1 }

    // MARK: - The results panel's Tests tab

    /// Each example's input as text, a field to a text, as the Tests tab's boxes start: the question's own, before any edit.
    var examples: [[String]] {
        problem.tests.filter(\.visible).compactMap { test in
            test.args.count == fields.count ? test.args.map(CustomTests.text(of:)) : nil
        }
    }

    /// The tests the person added, without the examples they edited.
    var ownTests: [CustomTest] { tests.filter { Self.exampleIndex(of: $0.id) == nil } }

    /// An edited example is kept as a custom test with this id, so it runs against the reference solution like one, and Restore
    /// example takes it away.
    static func exampleID(_ index: Int) -> String { "\(CustomTests.idPrefix)example-\(index + 1)" }

    static func exampleIndex(of id: String) -> Int? {
        let prefix = "\(CustomTests.idPrefix)example-"
        guard id.hasPrefix(prefix), let number = Int(id.dropFirst(prefix.count)), number > 0 else { return nil }
        return number - 1
    }

    /// The example's edited copy, when the person has changed it.
    func edited(example index: Int) -> CustomTest? { tests.first { $0.id == Self.exampleID(index) } }

    /// What the example's boxes show: the edited copy, else the question's own input.
    func fields(ofExample index: Int) -> [String] {
        edited(example: index)?.fields ?? (examples.indices.contains(index) ? examples[index] : Array(repeating: "", count: fields.count))
    }

    /// Typing in an example's box: the first change keeps an edited copy, and every change after it goes to the copy. Typing it back
    /// to the question's own input leaves the copy until Restore example.
    func setExampleField(_ index: Int, field: Int, text: String) {
        let id = Self.exampleID(index)
        if tests.contains(where: { $0.id == id }) {
            setField(id, index: field, text: text)
            return
        }
        var values = fields(ofExample: index)
        guard values.indices.contains(field), values[field] != text else { return }
        values[field] = text
        tests.append(CustomTest(id: id, fields: values))
        changed?()
    }

    /// Restore example: the edited copy goes, and the example is the question's own again.
    func restoreExample(_ index: Int) { remove(Self.exampleID(index)) }

    /// The + chip: a new test of the person's own, a copy of the case they were looking at.
    @discardableResult
    func add(copying values: [String]) -> String {
        let test = CustomTest(id: CustomTests.nextID(after: tests), fields: values.count == fields.count ? values : CustomTests.prefill(for: problem))
        tests.append(test)
        changed?()
        return test.id
    }

    /// A new test with Example 1's input, open in its editor.
    @discardableResult
    func add() -> String {
        let test = CustomTest(id: CustomTests.nextID(after: tests), fields: CustomTests.prefill(for: problem))
        tests.append(test)
        editing = test.id
        changed?()
        return test.id
    }

    func edit(_ id: String) {
        guard tests.contains(where: { $0.id == id }) else { return }
        editing = id
    }

    func doneEditing() {
        editing = nil
        changed?()
    }

    func setField(_ id: String, index: Int, text: String) {
        guard let row = tests.firstIndex(where: { $0.id == id }), tests[row].fields.indices.contains(index),
              tests[row].fields[index] != text else { return }
        tests[row].fields[index] = text
        results[id] = nil
        changed?()
    }

    func remove(_ id: String) {
        tests.removeAll { $0.id == id }
        results[id] = nil
        running.remove(id)
        if editing == id { editing = nil }
        opened?.remove(id)
        changed?()
    }

    /// The tests that read, with their arguments: what Run takes.
    var runnable: [(id: String, args: [JSONValue])] {
        tests.compactMap { test in parsed(test).args.map { (test.id, $0) } }
    }

    /// A run starts with `ids`: their earlier results go, and later ones of an older run are dropped.
    func beginRun(_ ids: [String]) -> Int {
        generation += 1
        results = [:]
        running = Set(ids)
        opened = nil
        return generation
    }

    func finishRun(_ finished: [CustomTestResult], generation: Int) {
        guard generation == self.generation else { return }
        var byID: [String: CustomTestResult] = [:]
        // A test changed or removed while it ran keeps no result.
        let current = Dictionary(uniqueKeysWithValues: runnable.map { ($0.id, $0.args) })
        for result in finished where current[result.id] == result.result.args { byID[result.id] = result }
        results = byID
        running = []
    }

    func isOpen(_ id: String) -> Bool {
        editing == id || (opened ?? firstOpen).contains(id)
    }

    private var firstOpen: Set<String> {
        tests.first { results[$0.id].map { $0.isJudged && !$0.result.passed } ?? false }.map { [$0.id] } ?? []
    }

    func toggle(_ id: String) {
        var set = opened ?? firstOpen
        if set.contains(id) { set.remove(id) } else { set.insert(id) }
        opened = set
    }
}
