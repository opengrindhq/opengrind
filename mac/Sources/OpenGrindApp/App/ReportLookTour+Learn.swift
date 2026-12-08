import AppKit
import Foundation
import OpenGrindCore
import OpenGrindSession

/// The report-look tour's Learn samples: a whole lesson with its stages, talk, board, runs and
/// each stage's board, and a lesson cut short with nothing drawn. Every line, shape and number is made up so the summary can be
/// looked at; none of it is anyone's session.
@MainActor
extension ReportLookTour {
    static func saveLearnSamples(_ store: SessionStore) -> [(name: String, id: String)] {
        var out: [(String, String)] = []
        if let id = lesson(store) { out.append(("learn", id)) }
        if let id = shortLesson(store) { out.append(("learn-short", id)) }
        return out
    }

    private static func learnRecord(started: Date) -> SessionRecord {
        var record = SessionRecord(
            sessionID: UUID(), startedAt: started, problem: SessionProblem(codingDossier), isRandom: false, language: .python,
            durationMinutes: 45, strictness: .standard, mode: .text, interviewerName: "Sam", candidateName: nil,
            settings: OpenGrindSettings(), voiceUsed: nil)
        record.kind = .learn
        return record
    }

    /// Writes a lesson's folder: its input, transcript, events, the boards of the phases given, the summary and the outcome.
    private static func saveLesson(
        _ store: SessionStore, started: Date, elapsed: TimeInterval, marks: [(Phase, TimeInterval)], transcript: [TranscriptEntry],
        code: [TimeInterval], runs: [TestRunRecord], events: [(SessionEvent.Kind, [TimeInterval])], boards: [(Phase, Int)],
        summary: LearnSummary
    ) -> String? {
        guard let directory = try? store.create(learnRecord(started: started)) else { return nil }
        let input = ReportInput(
            config: InterviewConfig(dossier: codingDossier, durationMinutes: 45), transcript: transcript,
            codeTimeline: code.enumerated().map { CodeSnapshot(at: $1, code: "line \($0)") }, testRuns: runs, evidence: [],
            finalNotebook: nil, phaseTimeline: marks.map { PhaseMark(phase: $0.0, at: $0.1) }, hintLevelGiven: 0, endReason: .completed,
            elapsed: elapsed)
        try? directory.writeTranscript(transcript)
        try? directory.writeReportInput(input)
        let lines = events.flatMap { kind, times in times.map { SessionEvent(t: $0, clock: $0, kind: kind) } }
            .sorted { $0.t < $1.t }.compactMap { try? $0.jsonLine() }
        try? Data((lines.joined(separator: "\n") + "\n").utf8).write(to: directory.eventsURL)
        for (step, (phase, shapes)) in boards.enumerated() {
            let png = sampleStepPicture(step: step)
            try? directory.writeStageBoard(
                BoardSnapshot(png: png, width: Int(sampleStepSize.width), height: Int(sampleStepSize.height), elementCount: shapes), phase: phase)
            try? png.write(to: directory.boardImageURL)
        }
        try? directory.writeSummary(summary)
        try? directory.writeOutcome(SessionOutcome(
            endedAt: started.addingTimeInterval(elapsed), endReason: .completed, elapsed: elapsed, lastPhase: marks.last?.0 ?? .intro,
            overall: nil, reportError: nil, lastRun: nil, cost: .empty, latency: .empty))
        return directory.id
    }

    private static func lesson(_ store: SessionStore) -> String? {
        let marks: [(Phase, TimeInterval)] = [(.intro, 0), (.clarify, 40), (.approach, 230), (.coding, 640), (.testing, 1_080), (.followUps, 1_380), (.wrapUp, 1_560)]
        var transcript: [TranscriptEntry] = []
        var at = 4.0
        for index in 0..<34 {
            transcript.append(TranscriptEntry(speaker: .interviewer, text: "Sample explanation \(index).", start: at, end: at + 14))
            at += 18
            transcript.append(TranscriptEntry(speaker: .candidate, text: "Sample answer \(index).", start: at, end: at + 9))
            at += 30
        }
        let runs = zip([905.0, 1_120, 1_290], [(3, 6), (5, 6), (6, 6)]).map { at, counts in
            TestRunRecord(at: at, code: "", result: RunResult(
                status: counts.0 == counts.1 ? .passed : .failed, language: .python,
                cases: (0..<counts.1).map { CaseResult(testID: "t\($0)", passed: $0 < counts.0, visible: true, args: [], expected: .null, actual: .null) },
                wallTimeMs: 30))
        }
        let drawn: SessionEvent.Kind = .boardChanged(width: 900, height: 560, elementCount: 4, hash: "sample", byCandidate: true)
        let teacher: SessionEvent.Kind = .interviewerDrew(tag: "[BOARD sample]")
        let summary = LearnSummary(
            headline: "Sample summary for looking at the screen. You found the one-pass idea after trying every pair, and your first run missed the empty input.",
            pattern: .init(name: "Running minimum", explanation: "Sample explanation of the pattern, long enough to run past two lines so the fold shows: keep the best value seen so far and compare each new item with it, which turns a search over pairs into one pass."),
            keyInsight: "Sample insight: the best day to buy is always the cheapest day before today.",
            howItWorks: "Sample text on how it works. Walk the list once. Keep the smallest value seen so far, and at each item compare the gain against the best gain. Each item is looked at once, so it takes linear time and constant space. This paragraph runs on so that it folds after three lines and the More button shows under it.",
            mistakes: [
                .init(mistake: "Tried every pair of days first", lesson: "Sample lesson: the pairs repeat work, since each later day looks at the same earlier days again.", minute: 5.5),
                .init(mistake: "Reset the minimum inside the loop", lesson: "Sample lesson: the minimum must carry across items, or it forgets the cheap day.", minute: 13),
                .init(mistake: "Returned a negative gain for a falling list", lesson: "Sample lesson: when no gain is possible the answer is zero, so start the best gain at zero.", minute: 19.5),
            ],
            connections: ["Sample connection to another running-best problem.", "Sample connection to a sliding window."],
            nextSteps: [
                .init(kind: .practise, text: "Sample step: solve it again from the starter, without help.", inDays: 1),
                .init(kind: .interview, text: "Sample step: try it as a mock interview.", inDays: 3),
                .init(kind: .variant, text: "Sample step: allow two buys and two sells.", inDays: nil),
                .init(kind: .related, text: "Sample step: a problem with the same pattern.", inDays: nil),
            ],
            solutionCode: "def sample(values):\n    best, low = 0, float('inf')\n    for v in values:\n        low = min(low, v)\n        best = max(best, v - low)\n    return best\n")
        return saveLesson(
            store, started: Date().addingTimeInterval(-10_800), elapsed: 1_680, marks: marks, transcript: transcript,
            code: (0..<12).map { 660 + Double($0) * 34 }, runs: runs,
            events: [(drawn, [120, 310, 420, 1_200]), (teacher, [60, 150, 260, 380, 520, 700, 1_150, 1_420])],
            boards: [(.clarify, 3), (.approach, 7), (.testing, 9), (.followUps, 12)],
            summary: summary)
    }

    /// A lesson ended in its first minutes, before anything was drawn or run.
    private static func shortLesson(_ store: SessionStore) -> String? {
        let transcript = [
            TranscriptEntry(speaker: .interviewer, text: "Sample opening line.", start: 3, end: 12),
            TranscriptEntry(speaker: .candidate, text: "Sample reply.", start: 16, end: 24),
            TranscriptEntry(speaker: .interviewer, text: "Sample question.", start: 27, end: 36),
            TranscriptEntry(speaker: .candidate, text: "Sample answer.", start: 52, end: 70),
        ]
        let summary = LearnSummary(
            headline: "Sample summary of a short session.",
            pattern: .init(name: "Running minimum", explanation: "Sample explanation."),
            keyInsight: "Sample insight.",
            howItWorks: "Sample text on how it works.",
            mistakes: [.init(mistake: "Sample wrong turn", lesson: "Sample lesson.", minute: 1)],
            connections: [],
            nextSteps: [.init(kind: .practise, text: "Sample step.", inDays: nil)],
            solutionCode: nil)
        return saveLesson(
            store, started: Date().addingTimeInterval(-9_000), elapsed: 150, marks: [(.intro, 0), (.clarify, 30), (.approach, 110)],
            transcript: transcript, code: [], runs: [], events: [], boards: [], summary: summary)
    }

    /// The made-up list a lesson's sample boards walk, and for each step the box holding the lowest value so far, the box being
    /// looked at and the line under the row.
    static let sampleStepValues = [7, 1, 5, 3, 6, 4]
    static let sampleSteps: [(low: Int, at: Int, line: String)] = [
        (0, 0, "LOW = 7"), (1, 1, "LOW = 1"), (1, 2, "LOW = 1  BEST = 4"), (1, 4, "LOW = 1  BEST = 5"),
    ]
    /// A step picture's size in points: a row of six numbered boxes and a line under it, big enough to read on a small tile.
    static let sampleStepSize = CGSize(width: 600, height: 280)

    /// Step `step` of the sample lesson as a board picture: the row of numbered boxes, the lowest so far and the one being looked at
    /// in blue, and the running values under them, dark on white as every board picture is, at twice its size in points, as a PNG.
    static func sampleStepPicture(step: Int) -> Data {
        let size = sampleStepSize
        let (low, at, line) = sampleSteps[min(max(step, 0), sampleSteps.count - 1)]
        let bitmap = NSBitmapImageRep(
            bitmapDataPlanes: nil, pixelsWide: Int(size.width * 2), pixelsHigh: Int(size.height * 2), bitsPerSample: 8, samplesPerPixel: 4,
            hasAlpha: true, isPlanar: false, colorSpaceName: .deviceRGB, bytesPerRow: 0, bitsPerPixel: 0)
        guard let bitmap else { return Data() }
        // In points before the context is made, so drawing in points fills all of its pixels.
        bitmap.size = size
        guard let base = NSGraphicsContext(bitmapImageRep: bitmap) else { return Data() }
        // Top down, as a board is laid out, with text the right way up: the drawing is flipped and the context says so.
        let canvas = base.cgContext
        canvas.translateBy(x: 0, y: size.height)
        canvas.scaleBy(x: 1, y: -1)
        NSGraphicsContext.saveGraphicsState()
        NSGraphicsContext.current = NSGraphicsContext(cgContext: canvas, flipped: true)
        NSColor.white.setFill()
        NSRect(origin: .zero, size: size).fill()
        let ink = NSColor(srgbRed: 0.12, green: 0.13, blue: 0.18, alpha: 1)
        let blue = NSColor(srgbRed: 0.27, green: 0.33, blue: 0.85, alpha: 1)
        let wash = NSColor(srgbRed: 0.27, green: 0.33, blue: 0.85, alpha: 0.12)
        func centred(_ text: String, in box: NSRect, size: CGFloat, colour: NSColor) {
            let attributes: [NSAttributedString.Key: Any] = [.font: NSFont.systemFont(ofSize: size, weight: .bold), .foregroundColor: colour]
            let measured = (text as NSString).size(withAttributes: attributes)
            (text as NSString).draw(at: NSPoint(x: box.midX - measured.width / 2, y: box.midY - measured.height / 2), withAttributes: attributes)
        }
        for (index, value) in sampleStepValues.enumerated() {
            let box = NSRect(x: 24 + CGFloat(index) * 94, y: 50, width: 76, height: 76)
            let picked = index == low || index == at
            let path = NSBezierPath(roundedRect: box, xRadius: 8, yRadius: 8)
            if picked { wash.setFill(); path.fill() }
            path.lineWidth = picked ? 4 : 3
            (picked ? blue : ink).setStroke()
            path.stroke()
            centred("\(value)", in: box, size: 36, colour: picked ? blue : ink)
        }
        (line as NSString).draw(at: NSPoint(x: 24, y: 176), withAttributes: [
            .font: NSFont.systemFont(ofSize: 30, weight: .semibold), .foregroundColor: ink,
        ])
        NSGraphicsContext.restoreGraphicsState()
        return bitmap.representation(using: .png, properties: [:]) ?? Data()
    }

    /// A small made-up design as boxes and arrows, in points: a system design's (a client through a load balancer to an API, and on
    /// to a cache, a database and a queue with its workers) or a Build round's classes. Boxes are 56 tall and as wide as their label.
    static func sampleDiagram(build: Bool) -> (size: CGSize, boxes: [(label: String, x: CGFloat, y: CGFloat, blue: Bool)], arrows: [(CGPoint, CGPoint)]) {
        if build {
            return (CGSize(width: 530, height: 236),
                    [("SAMPLE", 20, 20, false), ("STORE", 220, 20, false), ("RULES", 220, 160, true), ("ITEM", 410, 20, false)],
                    [(CGPoint(x: 128, y: 48), CGPoint(x: 220, y: 48)), (CGPoint(x: 128, y: 48), CGPoint(x: 220, y: 188)),
                     (CGPoint(x: 316, y: 48), CGPoint(x: 410, y: 48))])
        }
        return (CGSize(width: 830, height: 336),
                [("CLIENT", 20, 140, false), ("LOAD BALANCER", 168, 140, false), ("API", 400, 140, false), ("CACHE", 550, 20, true),
                 ("DATABASE", 550, 140, false), ("QUEUE", 550, 260, true), ("WORKERS", 690, 260, false)],
                [(CGPoint(x: 128, y: 168), CGPoint(x: 168, y: 168)), (CGPoint(x: 360, y: 168), CGPoint(x: 400, y: 168)),
                 (CGPoint(x: 472, y: 168), CGPoint(x: 550, y: 48)), (CGPoint(x: 472, y: 168), CGPoint(x: 550, y: 168)),
                 (CGPoint(x: 472, y: 168), CGPoint(x: 550, y: 288)), (CGPoint(x: 646, y: 288), CGPoint(x: 690, y: 288))])
    }

    /// A box's width for its label: 12 points a letter and 18 either side.
    static func sampleBoxWidth(_ label: String) -> CGFloat { CGFloat(label.count) * 12 + 36 }

    /// `sampleDiagram` drawn as a board picture: dark strokes on white, at twice its size in points as the board takes its pictures.
    static func sampleDesignPicture(build: Bool) -> Data {
        let diagram = sampleDiagram(build: build)
        let size = NSSize(width: diagram.size.width * 2, height: diagram.size.height * 2)
        let image = NSImage(size: size, flipped: true) { _ in
            NSColor.white.setFill()
            NSRect(origin: .zero, size: size).fill()
            let ink = NSColor(srgbRed: 0.12, green: 0.13, blue: 0.18, alpha: 1)
            let blue = NSColor(srgbRed: 0.27, green: 0.33, blue: 0.85, alpha: 1)
            let transform = NSAffineTransform()
            transform.scale(by: 2)
            transform.concat()
            for (from, to) in diagram.arrows {
                let line = NSBezierPath()
                line.move(to: from)
                line.line(to: to)
                line.lineWidth = 2
                ink.setStroke()
                line.stroke()
                let angle = atan2(to.y - from.y, to.x - from.x)
                let head = NSBezierPath()
                for turn in [-0.45, 0.45] {
                    head.move(to: to)
                    head.line(to: NSPoint(x: to.x - 11 * cos(angle + turn), y: to.y - 11 * sin(angle + turn)))
                }
                head.lineWidth = 2
                head.stroke()
            }
            for box in diagram.boxes {
                let rect = NSRect(x: box.x, y: box.y, width: sampleBoxWidth(box.label), height: 56)
                NSColor.white.setFill()
                NSBezierPath(roundedRect: rect, xRadius: 8, yRadius: 8).fill()
                let path = NSBezierPath(roundedRect: rect, xRadius: 8, yRadius: 8)
                path.lineWidth = 2
                (box.blue ? blue : ink).setStroke()
                path.stroke()
                let text = box.label as NSString
                let attributes: [NSAttributedString.Key: Any] = [.font: NSFont.systemFont(ofSize: 16, weight: .semibold), .foregroundColor: box.blue ? blue : ink]
                let measured = text.size(withAttributes: attributes)
                text.draw(at: NSPoint(x: rect.midX - measured.width / 2, y: rect.midY - measured.height / 2), withAttributes: attributes)
            }
            return true
        }
        guard let tiff = image.tiffRepresentation, let bitmap = NSBitmapImageRep(data: tiff) else { return Data() }
        return bitmap.representation(using: .png, properties: [:]) ?? Data()
    }
}
