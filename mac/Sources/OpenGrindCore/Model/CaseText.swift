import Foundation

/// A failing test as the second interviewer and the report's fact sheet read it: each value
/// rendered and sized by its type from the question's signature (`ValueShape`), within a budget,
/// rather than JSON cut at a number of bytes. A call sequence on a class shows the first call
/// whose result differs. Built from the question's own signature, so it holds nothing of any one
/// question; a type it doesn't know is shown as plain JSON.
public struct CaseText: Sendable {
    /// One failing case, rendered.
    public struct Rendered: Sendable, Hashable {
        public var input: String
        public var expected: String
        public var got: String
        /// How big the input is, by type: the smallest failing input is the easiest to talk about.
        public var size: Int
    }

    public static let inputBudget = 400
    public static let valueBudget = 160

    enum Form: Sendable {
        case function(params: [(name: String, shape: ValueShape)], answer: ValueShape)
        case calls(DesignSignature)
        case plain
    }

    let form: Form

    /// No signature at hand: every value plain.
    public static let plain = CaseText(form: .plain)

    init(form: Form) { self.form = form }

    public init(_ dossier: ProblemDossier) {
        switch dossier.signature {
        case .design(let design):
            form = .calls(design)
        case .function(let f):
            let params = f.params.map { (name: $0.name, shape: ValueShape($0.type)) }
            let answer: ValueShape
            if dossier.sql != nil {
                answer = .answer
            } else if let index = f.inPlaceArgument, f.params.indices.contains(index) {
                answer = ValueShape(f.params[index].type)
            } else if f.returnsNode == true {
                answer = .text
            } else {
                answer = ValueShape(f.returns)
            }
            // A SQL test's one argument is its dataset: the inserts, as text.
            form = .function(params: dossier.sql != nil ? [(name: "dataset", shape: .text)] : params, answer: answer)
        }
    }

    public func render(_ c: CaseResult) -> Rendered {
        switch form {
        case .calls(let design): return Self.calls(c, design)
        case .function(let params, let answer):
            let share = max(40, Self.inputBudget / max(1, c.args.count))
            var cut = false
            let parts = c.args.enumerated().map { i, value -> String in
                let p = i < params.count ? params[i] : (name: "", shape: .plain("unknown"))
                // A long name never takes the value's whole share.
                let shown = p.shape.render(value, budget: max(share / 2, share - p.name.count - 3))
                if shown != p.shape.render(value, budget: .max) { cut = true }
                return p.name.isEmpty ? shown : "\(p.name) = \(shown)"
            }
            var input = parts.joined(separator: ", ")
            if input.count > Self.inputBudget { input = ValueShape.fit(input, Self.inputBudget); cut = true }
            let size = c.args.enumerated().reduce(0) { $0 + (($1.offset < params.count ? params[$1.offset].shape : .plain("unknown")).measure($1.element)) }
            return Rendered(
                input: Self.withTestID(input, c, cut: cut), expected: answer.render(c.expected, budget: Self.valueBudget),
                got: c.actual.map { answer.render($0, budget: Self.valueBudget) } ?? Self.error(c), size: size)
        case .plain:
            let share = max(40, Self.inputBudget / max(1, c.args.count))
            let input = c.args.map { ValueShape.plain("unknown").render($0, budget: share) }
            return Rendered(
                input: Self.withTestID(ValueShape.fit(input.joined(separator: ", "), Self.inputBudget), c,
                                       cut: c.args.contains { $0.compactText.count > share } || input.joined(separator: ", ").count > Self.inputBudget),
                expected: ValueShape.plain("unknown").render(c.expected, budget: Self.valueBudget),
                got: c.actual.map { ValueShape.plain("unknown").render($0, budget: Self.valueBudget) } ?? Self.error(c),
                size: c.args.reduce(0) { $0 + ValueShape.leaves($1) })
        }
    }

    /// What the code gave instead of a value.
    static func error(_ c: CaseResult) -> String { c.error.map { String($0.prefix(300)) } ?? "nothing" }

    /// An input cut to fit names its test, where the whole of it is.
    static func withTestID(_ text: String, _ c: CaseResult, cut: Bool) -> String {
        cut ? text + " (full input: test \(c.testID))" : text
    }

    // MARK: - Calls on a class

    /// "6 calls; call 4: take() expected 2, got 3", the calls before it in brief. The size is how
    /// many calls it takes to reach the difference.
    static func calls(_ c: CaseResult, _ design: DesignSignature) -> Rendered {
        guard c.args.count >= 2, let ops = c.args[0].arrayValue, let opArgs = c.args[1].arrayValue,
              let expected = c.expected.arrayValue else {
            return CaseText.plain.render(c)
        }
        func method(_ i: Int) -> DesignSignature.Method? {
            ops[i].stringValue.flatMap { name in design.methods.first { $0.name == name } }
        }
        func call(_ i: Int, budget: Int) -> String {
            let name = ops[i].stringValue ?? ops[i].compactText
            let params = i == 0 ? design.constructor : (method(i)?.params ?? [])
            let values = opArgs.indices.contains(i) ? (opArgs[i].arrayValue ?? []) : []
            let share = max(16, budget / max(1, values.count))
            let shown = values.enumerated().map { k, v in
                (k < params.count ? ValueShape(params[k].type) : .plain("unknown")).render(v, budget: share)
            }
            return "\(name)(\(shown.joined(separator: ", ")))"
        }
        func shape(_ i: Int) -> ValueShape { method(i).map { ValueShape($0.returns) } ?? .plain("unknown") }

        let total = ops.count
        let actual = c.actual?.arrayValue
        let step: Int
        var stoppedEarly = false
        if let actual {
            if let k = (0..<min(total, expected.count)).first(where: { $0 >= actual.count || actual[$0] != expected[$0] }) {
                step = k
                stoppedEarly = k >= actual.count
            } else {
                step = total - 1  // no call differs: a compare that isn't exact, or a custom check
            }
        } else {
            // No result at all: nothing to compare.
            let head = "\(total) calls; stopped before any result: \(error(c)). First call: \(call(0, budget: 120))"
            return Rendered(input: withTestID(ValueShape.cut(head, inputBudget), c, cut: total > 1), expected: "", got: error(c), size: total)
        }
        let before = (0..<step).map { call($0, budget: 40) }
        var brief = before.joined(separator: ", ")
        let room = inputBudget / 2
        let briefCut = brief.count > room || (0..<step).contains { call($0, budget: 40) != call($0, budget: .max) }
        if brief.count > room {
            let tail = before.suffix(3).joined(separator: ", ")
            brief = "\(before.first ?? ""), … \(max(0, before.count - 4)) more …, \(tail)"
        }
        let at = call(step, budget: 160)
        var input = "\(total) calls; call \(step + 1): \(at)"
        if !before.isEmpty { input += ", after " + brief }
        let want = expected.indices.contains(step) ? shape(step).render(expected[step], budget: valueBudget) : "nothing"
        let got = stoppedEarly ? "no result: \(error(c))" : (actual.flatMap { $0.indices.contains(step) ? shape(step).render($0[step], budget: valueBudget) : nil } ?? error(c))
        let atCut = at != call(step, budget: .max)
        return Rendered(input: withTestID(ValueShape.cut(input, inputBudget + 40), c, cut: briefCut || atCut || input.count > inputBudget + 40),
                        expected: want, got: got, size: step + 1)
    }
}
