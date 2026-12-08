import OpenGrindCore
import SwiftUI

/// How a custom test's row reads: running, not run yet, its input to fix, no expected answer, or the outcome against the reference's.
struct CustomRowState {
    var isRunning = false
    var icon = "circle"
    var tint = Palette.label3
    var words = "not run yet"
    var wordsTint = Palette.label3
    /// The first message of a field that doesn't read, with the field's name.
    var problem: String?

    @MainActor
    init(bench: CustomTestBench, test: CustomTest) {
        let parsed = bench.parsed(test)
        if !parsed.isValid {
            icon = "exclamationmark.triangle.fill"
            tint = Palette.warning
            words = "fix its input to run it"
            wordsTint = Palette.warning
            problem = Self.firstProblem(parsed, fields: bench.fields)
        } else if bench.running.contains(test.id) {
            isRunning = true
            words = "running…"
        } else if let result = bench.results[test.id] {
            let ran = result.result.status
            if let _ = result.noExpected, ran == .passed {
                icon = "minus"
                words = "no expected answer"
            } else if result.isJudged, ran == .passed {
                icon = "checkmark"
                tint = Palette.positive
                words = ResultsStrip.outcome(result.result)
            } else {
                icon = ran == .notRun ? "minus" : "xmark"
                tint = ran == .notRun ? Palette.label3 : Palette.negative
                words = ResultsStrip.outcome(result.result)
                wordsTint = ran == .notRun ? Palette.label3 : Palette.negative
            }
        }
    }

    /// "nums: Expected a list…", the first field that doesn't read.
    static func firstProblem(_ parsed: CustomTests.Parsed, fields: [CustomTests.Field]) -> String? {
        for (index, error) in parsed.errors.enumerated() {
            if let error { return index < fields.count ? "\(fields[index].name): \(error)" : error }
        }
        return nil
    }
}

/// The results panel's Tests tab: a chip per case, the question's examples first ("Case 1"), then the person's own, and + to copy
/// the case on screen into a new one of their own; under them the selected case's input, a labelled box per field. With custom
/// tests (Practice and the online assessment on a coding question) every box can be typed in: an example's first change keeps an
/// edited copy, marked by a dot on its chip, with Restore example to put it back; a test of the person's own says under a field why
/// it doesn't read, and Run leaves it out until it does. Elsewhere the boxes show the examples' input; a SQL example shows its tables.
struct TestsTab: View {
    let cases: [TestCaseInput]
    let bench: CustomTestBench?
    @Binding var selected: CaseKey?
    @FocusState private var focused: Int?

    /// How many examples there are: the bench's, which can be typed in, else the room's.
    private var exampleCount: Int { bench.map { max($0.examples.count, cases.count) } ?? cases.count }

    private var shown: CaseKey? {
        switch selected {
        case .example(let index)? where index < exampleCount: return selected
        case .custom(let id)? where bench?.ownTests.contains(where: { $0.id == id }) == true: return selected
        default: return exampleCount > 0 ? .example(0) : bench?.ownTests.first.map { .custom($0.id) }
        }
    }

    var body: some View {
        VStack(alignment: .leading, spacing: 14) {
            chips
            if let shown { caseFields(shown) }
        }
        .padding(.horizontal, 16)
        .padding(.top, 14)
        .padding(.bottom, 16)
        .frame(maxWidth: .infinity, alignment: .leading)
    }

    private var chips: some View {
        HStack(alignment: .center, spacing: 8) {
            ChipFlow(spacing: 6) {
                ForEach(0..<exampleCount, id: \.self) { index in
                    CaseChip(title: "Case \(index + 1)", edited: bench?.edited(example: index) != nil, on: shown == .example(index)) {
                        select(.example(index))
                    }
                }
                if let bench {
                    ForEach(Array(bench.ownTests.enumerated()), id: \.element.id) { offset, test in
                        let invalid = !bench.parsed(test).isValid
                        CaseChip(title: "Case \(exampleCount + offset + 1)", mark: invalid ? .unjudged : nil, on: shown == .custom(test.id),
                                 remove: { remove(test.id) }) { select(.custom(test.id)) }
                            .help(invalid ? "Run leaves this test out until each field reads" : "Your own test, checked against the reference solution. Not counted.")
                    }
                    Button { copy() } label: {
                        Image(systemName: "plus")
                            .font(.ui(10.5, .semibold))
                            .foregroundStyle(Palette.label2)
                            .frame(width: 26, height: 26)
                            .contentShape(Rectangle())
                    }
                    .buttonStyle(.plain)
                    .help("Copy this case into a test of your own")
                    .accessibilityLabel("Add a test")
                }
            }
            Spacer(minLength: 0)
            if case .example(let index)? = shown, let bench, bench.edited(example: index) != nil {
                Button {
                    withAnimation(.easeOut(duration: 0.15)) { bench.restoreExample(index) }
                } label: {
                    Label("Restore example", systemImage: "arrow.uturn.backward")
                        .font(.ui(12, .medium))
                        .foregroundStyle(Palette.accentText)
                }
                .buttonStyle(.plain)
                .help("Put Case \(index + 1) back to the question's own example")
            }
        }
    }

    @ViewBuilder private func caseFields(_ key: CaseKey) -> some View {
        if let bench {
            switch key {
            case .example(let index):
                editableFields(values: bench.fields(ofExample: index), errors: [], label: "Case \(index + 1)") { field, text in
                    bench.setExampleField(index, field: field, text: text)
                }
                .id(key)
            case .custom(let id):
                if let test = bench.tests.first(where: { $0.id == id }) {
                    editableFields(values: test.fields, errors: bench.parsed(test).errors, label: "Case \(exampleCount + bench.number(of: id))") { field, text in
                        bench.setField(id, index: field, text: text)
                    }
                    .id(key)
                }
            case .hidden:
                EmptyView()
            }
        } else if case .example(let index) = key, cases.indices.contains(index) {
            readOnly(cases[index])
        }
    }

    private func editableFields(values: [String], errors: [String?], label: String, set: @escaping (Int, String) -> Void) -> some View {
        VStack(alignment: .leading, spacing: 6) {
            ForEach(Array((bench?.fields ?? []).enumerated()), id: \.offset) { index, field in
                let error = errors.indices.contains(index) ? errors[index] : nil
                FieldName(field.name).padding(.top, index == 0 ? 0 : 6)
                ValueBox(stroke: error != nil ? Palette.warning.opacity(0.7) : focused == index ? Palette.accentStroke : Palette.line2) {
                    PromptedField(field.name, text: Binding(get: { values.indices.contains(index) ? values[index] : "" }, set: { set(index, $0) }),
                                  prompt: field.name, axis: .vertical, well: false)
                        .font(.mono(12.5))
                        .foregroundStyle(Palette.label)
                        .lineLimit(1...6)
                        .focused($focused, equals: index)
                        .accessibilityLabel("\(field.name), \(label)")
                }
                if let error {
                    Text(error)
                        .font(.ui(11.5))
                        .foregroundStyle(Palette.warning)
                        .fixedSize(horizontal: false, vertical: true)
                }
            }
        }
    }

    private func readOnly(_ input: TestCaseInput) -> some View {
        VStack(alignment: .leading, spacing: 6) {
            ForEach(Array(input.fields.enumerated()), id: \.offset) { index, field in
                if let name = field.name { FieldName(name).padding(.top, index == 0 ? 0 : 6) }
                ValueBox {
                    Text(field.value)
                        .font(.mono(12.5))
                        .foregroundStyle(Palette.label)
                        .textSelection(.enabled)
                        .fixedSize(horizontal: false, vertical: true)
                        .frame(maxWidth: .infinity, alignment: .leading)
                }
            }
            if !input.tables.isEmpty {
                ChipFlow(spacing: 20) {
                    ForEach(Array(input.tables.enumerated()), id: \.offset) { _, table in
                        ResultTableView(title: table.name ?? "table", table: ResultTable(plain: table), rows: ResultsStrip.tableRows, named: true)
                    }
                }
            }
        }
    }

    private func select(_ key: CaseKey) {
        focused = nil
        withAnimation(.easeOut(duration: 0.12)) { selected = key }
    }

    /// +: the case on screen, copied into a new test of the person's own, selected.
    private func copy() {
        guard let bench else { return }
        let values: [String] = switch shown {
        case .example(let index)?: bench.fields(ofExample: index)
        case .custom(let id)?: bench.tests.first { $0.id == id }?.fields ?? []
        default: []
        }
        let id = bench.add(copying: values)
        select(.custom(id))
    }

    private func remove(_ id: String) {
        guard let bench else { return }
        let own = bench.ownTests
        let at = own.firstIndex { $0.id == id } ?? 0
        withAnimation(.easeOut(duration: 0.15)) {
            bench.remove(id)
            let left = bench.ownTests
            selected = left.isEmpty ? (exampleCount > 0 ? .example(exampleCount - 1) : nil) : .custom(left[min(at, left.count - 1)].id)
        }
    }
}

extension ResultTable {
    /// A table as given, nothing marked: a SQL example's input.
    init(plain rows: SQLRows) {
        self.init(columns: rows.columns, columnDiffers: rows.columns.map { _ in false },
                  rows: rows.rows.map { Row(cells: $0.map { TableDiff.cell($0, differs: false) }, mark: .same) })
    }
}
