import Foundation
import OpenGrindCore

/// One stage of a lesson as its summary draws it: its time, the board as the stage ended, and
/// the wrong turns made in it. Pure, so which picture each step shows is tested without a window.
struct LearnStep: Equatable, Identifiable {
    enum Board: Equatable {
        /// Nothing had been drawn yet.
        case none
        /// The board was cleared by the end of the step.
        case cleared
        /// The board's picture; `unchanged` when the step drew nothing and this is the one the step before ended with.
        case picture(Data, unchanged: Bool)
    }

    var title: String
    var start: Double
    var end: Double
    var phases: [Phase]
    /// A walkthrough's step: its number in the lesson. Nil for a stage of phases.
    var number: Int? = nil
    var board: Board = .none
    /// The pins of the wrong turns made in the step, by their numbers on the timeline.
    var pins: [SessionTimeline.Pin] = []
    /// The title, or for a walkthrough's step its number and when it began, since a step gone back to comes again.
    var id: String { number.map { "step-\($0)-\(Int(start))" } ?? title }

    /// The pin of the summary's `index`-th wrong turn.
    static func pinID(_ index: Int) -> String { "mistake-\(index)" }

    /// The stage a moment falls in; the last stage holds the end.
    static func stage(at t: Double, in steps: [LearnStep]) -> LearnStep? {
        stageIndex(at: t, in: steps).map { steps[$0] }
    }

    static func stageIndex(at t: Double, in steps: [LearnStep]) -> Int? {
        steps.firstIndex { t >= $0.start && t < $0.end } ?? steps.indices.last.flatMap { t >= steps[$0].start ? $0 : nil }
    }

    /// The stages the session went through, in order, from its phase marks: a learner's stages (Problem holds intro and
    /// clarifying), or a system design lesson's. A phase that never ran, or took no time, has no step.
    static func stages(_ document: ReportDocument) -> [LearnStep] {
        if !document.lessonSteps.isEmpty { return lessonSteps(document) }
        var out: [LearnStep] = []
        for row in document.phaseTimings {
            guard let start = row.start, let actual = row.actual, actual > 0 else { continue }
            let title = document.isDesign ? DesignStage(row.phase).title(document.designRound) : LearnStage(row.phase).title
            if let last = out.last, last.title == title {
                out[out.count - 1].end = start + actual
                out[out.count - 1].phases.append(row.phase)
            } else {
                out.append(LearnStep(title: title, start: start, end: start + actual, phases: [row.phase]))
            }
        }
        return out
    }

    /// A walkthrough's steps, from its lesson-step events: each lasts until the next move or the end, and a repeated move to
    /// the step already open is one step. A step gone back to later shows again, where it came.
    static func lessonSteps(_ document: ReportDocument) -> [LearnStep] {
        let marks = document.lessonSteps.sorted { $0.at < $1.at }
        let end = max(document.outcome?.elapsed ?? 0, marks.last?.at ?? 0)
        var out: [LearnStep] = []
        for mark in marks {
            if let last = out.last, last.number == mark.number { continue }
            if !out.isEmpty { out[out.count - 1].end = mark.at }
            out.append(LearnStep(title: mark.title, start: mark.at, end: end, phases: [], number: mark.number))
        }
        return out.filter { $0.end > $0.start || $0.id == out.last?.id }
    }

    /// The steps with the board each ended with and the wrong turns in each. A step's picture is its last phase's that has one, or
    /// a walkthrough step's own;
    /// a step that drew nothing shows the board as the step before left it. Empty when the session kept no pictures (it was
    /// saved before they were kept, or nobody drew): the summary then leaves the row out.
    static func steps(_ document: ReportDocument, pins: [SessionTimeline.Pin]) -> [LearnStep] {
        var steps = stages(document)
        let walked = !document.lessonSteps.isEmpty
        let pictures = walked ? Array(document.stepBoards.values) : Array(document.stageBoards.values)
        guard pictures.contains(where: { !$0.isEmpty }) else { return [] }
        var last = Board.none
        for index in steps.indices {
            let own: Data?
            if walked {
                own = steps[index].number.flatMap { document.stepBoards[$0] }
            } else {
                own = steps[index].phases.reversed().compactMap { document.stageBoards[$0] }.first
            }
            if let png = own {
                last = png.isEmpty ? .cleared : .picture(png, unchanged: false)
            } else if case .picture(let png, _) = last {
                last = .picture(png, unchanged: true)
            }
            steps[index].board = last
        }
        for pin in pins {
            guard let index = stageIndex(at: pin.at, in: steps) else { continue }
            steps[index].pins.append(pin)
        }
        return steps
    }
}
