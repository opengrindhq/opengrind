import OpenGrindCore

/// A Build chapter read a step at a time, the same in the room and on the question's page: each part a
/// step, the round's checks with the part after them, and the reference code last.
struct BuildSolution {
    struct Step: Equatable {
        var number: Int
        var title: String
        /// None for the reference code.
        var parts: [BuildChapter.Part]
    }

    /// One format's parts, in order.
    let parts: [BuildChapter.Part]
    /// The code language the chapter shows: one of `BuildChapter.codeLanguages`.
    let language: String
    /// The reference project in that language; none when the question has none.
    var reference: [String: String]?
    /// The reference's entry file, set first.
    var entry: String?

    /// The reader's language has no reference code, so the chapter shows another: "No C++ version; shown in Python", as a DSA
    /// solution says it. Nil when the chapter is in the reader's own language.
    static func lacksNote(reader: String, shown: String) -> String? {
        reader == shown || !ApproachSolution.languageOrder.contains(reader) ? nil : ApproachPage.lacksNote(reader, shown: shown)
    }

    var steps: [Step] {
        var groups: [[BuildChapter.Part]] = []
        var waiting: [BuildChapter.Part] = []
        for part in parts {
            if part.part == "checks" { waiting.append(part); continue }
            groups.append(waiting + [part])
            waiting = []
        }
        if !waiting.isEmpty { groups.append(waiting) }
        var steps = groups.enumerated().map { index, group in
            Step(number: index + 1, title: (group.last { $0.part != "checks" } ?? group[0]).title, parts: group)
        }
        if !parts.isEmpty, let reference, !reference.isEmpty {
            steps.append(Step(number: steps.count + 1, title: "Reference code", parts: []))
        }
        return steps
    }

    /// Where each step starts on the whole chapter's page: its first part's section, the reference code's after every part.
    var sections: [PageSection] {
        var seen = 0
        return steps.map { step in
            defer { seen += step.parts.count }
            return PageSection(selector: "section.part", index: step.parts.isEmpty ? parts.count : seen)
        }
    }

    /// One step as a page, or the whole chapter with the reference code at its foot.
    func page(step: Int?) -> String {
        if let step, let found = steps.first(where: { $0.number == step }) {
            return found.parts.isEmpty
                ? BuildChapterPage.page([], language: language, reference: reference, entry: entry)
                : BuildChapterPage.page(found.parts, language: language)
        }
        return BuildChapterPage.page(parts, language: language, reference: reference, entry: entry)
    }
}
