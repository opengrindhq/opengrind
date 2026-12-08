import AppKit
import Foundation
import OpenGrindCore
import OpenGrindSession

/// `--design-tour --demo --snapshots=<dir> --catalog-dir=<dir>`: System Design's Interview and
/// Learn with the scripted models, from the question through the setup and the room to the report
/// and History, then the app quits. Nothing calls a provider.
@MainActor
enum DesignRoomTour {
    static let question = "hld-url-shortener"

    /// OPENGRIND_TOUR_QUESTIONS=<id>,<id>: a Learn lesson on each, with a learner's plain replies that fit any question, its board
    /// saved after every turn. Run on a real provider (not `--demo`) to see the question's own lesson.
    static let chosen = ProcessInfo.processInfo.environment["OPENGRIND_TOUR_QUESTIONS"]?.split(separator: ",").map(String.init)

    static func run(_ app: AppModel) async {
        try? await Task.sleep(for: .seconds(1.5))
        guard let directory = app.options.snapshotDirectory else { return }
        if let chosen {
            for id in chosen { await lesson(id, app: app, directory: directory) }
            NSApp.terminate(nil)
            return
        }
        app.settings.reportAfterInterview = .always
        func snap(_ name: String, wait: Double = 1.2) async {
            try? await Task.sleep(for: .seconds(wait))
            await WindowSnapshot.saveAll(name, into: directory)
        }
        func note(_ line: String) {
            let file = directory.appending(path: "tour.txt")
            let old = (try? String(contentsOf: file, encoding: .utf8)) ?? ""
            try? (old + line + "\n").write(to: file, atomically: true, encoding: .utf8)
        }
        await snap("design-explore")
        note("listing has rooms: \(app.systemDesign.listing(question)?.hasRooms == true)")
        app.openSystemDesign(question)
        _ = await waitFor { app.systemDesignPractice?.question != nil }
        await snap("design-question-with-rooms", wait: 1.5)
        for kind in [SessionKind.interview, .learn] {
            let name = kind == .learn ? "learn" : "interview"
            app.startSystemDesignSession(question, kind: kind)
            _ = await waitFor { app.setup != nil && app.systemDesignPractice == nil }
            await snap("design-setup-\(name)", wait: 1.5)
            guard let setup = app.setup else { note("no setup"); continue }
            setup.mode = .text
            Task { await setup.start() }
            guard await waitFor(timeout: 60, { app.interview != nil }), let room = app.interview else {
                note("\(name): no room: \(String(describing: setup.stage))")
                continue
            }
            _ = await waitFor(timeout: 30) { room.snapshot.problemRevealed }
            await snap("design-room-\(name)-start", wait: 2)
            let answers = [
                "How many links are made a day, and how often is each opened?",
                "So reads outnumber writes by a lot. That's about twelve hundred creates a second and a hundred and twenty thousand opens.",
                "I'd have a load balancer, a create service and a redirect service, a cache in front of the link store, and a queue for clicks.",
                "A counter handed out in blocks, so it can't repeat, and I'd scramble it.",
                "Servers keep issuing from the block they hold, so creates carry on for a while.",
                "We gave up exact live counts. The store goes first when the cache is cold.",
                "No questions, thanks.",
                "Thanks.",
            ]
            for (index, answer) in answers.enumerated() {
                guard room.isLive else { break }
                room.draft = answer
                room.send()
                try? await Task.sleep(for: .seconds(4))
                note("\(name) \(index): phase \(room.snapshot.phase.rawValue)")
                if index == 2 {
                    // What the page holds from the scripted voice's cues: the interviewer's one-line note, the mentor's figures.
                    let report = await room.board.engineCall(.report)?.report
                    note("\(name) board: \(report?.text.replacingOccurrences(of: "\n", with: " ") ?? "no report")")
                    await snap("design-room-\(name)-design", wait: 2.5)
                }
                if index == 3 { await snap("design-room-\(name)-deep", wait: 1) }
                if kind == .learn, index >= 3 {
                    await snap("design-room-learn-board-\(index)", wait: 1)
                    note("board \(index): " + room.snapshot.boardDrawings.suffix(3).map(\.drawing.tag).joined(separator: ", "))
                }
            }
            if room.isLive { room.end() }
            _ = await waitFor(timeout: 60) { room.reportDocument?.report != nil || room.reportDocument?.summary != nil }
            await snap("design-\(kind == .learn ? "summary" : "report")", wait: 2.5)
            note("\(name): report \(room.reportDocument?.report != nil), summary \(room.reportDocument?.summary != nil), format \(room.reportDocument?.format.rawValue ?? "?")")
            app.leaveRoom()
            _ = await waitFor { app.interview == nil }
            try? await Task.sleep(for: .seconds(1.5))
            app.historyPath = []
            await snap("design-history-after-\(name)")
            app.openSystemDesign(question)
            _ = await waitFor { app.systemDesignPractice?.question != nil }
        }
        app.appearance = .dark
        await snap("design-question-dark")
        try? await Task.sleep(for: .seconds(1))
        await app.closeSystemDesign()
        app.go(.history)
        await snap("dsa-history-without-design")
        NSApp.terminate(nil)
    }

    private static func lesson(_ id: String, app: AppModel, directory: URL) async {
        func snap(_ name: String, wait: Double = 1.2) async {
            try? await Task.sleep(for: .seconds(wait))
            await WindowSnapshot.saveAll("\(id)-\(name)", into: directory)
        }
        func note(_ line: String) {
            let file = directory.appending(path: "lessons.txt")
            let old = (try? String(contentsOf: file, encoding: .utf8)) ?? ""
            try? (old + "\(id) " + line + "\n").write(to: file, atomically: true, encoding: .utf8)
        }
        app.startSystemDesignSession(id, kind: .learn)
        _ = await waitFor { app.setup != nil }
        guard let setup = app.setup else { note("no setup"); return }
        setup.mode = .text
        Task { await setup.start() }
        guard await waitFor(timeout: 120, { app.interview != nil }), let room = app.interview else {
            note("no room: \(String(describing: setup.stage))"); return
        }
        _ = await waitFor(timeout: 90) { room.snapshot.problemRevealed }
        await snap("lesson-0", wait: 20)
        let replies = [
            "I'm not sure where to start. Can you walk me through what the system has to do first?",
            "Okay. Can you show me the whole design on the board?",
            "How much load are we talking about? Can you show the numbers?",
            "What's the hardest part of this design? Can you draw it?",
            "What goes wrong when part of it fails?",
            "Thanks, that's enough for today.",
        ]
        for (index, reply) in replies.enumerated() {
            guard room.isLive else { break }
            room.draft = reply
            room.send()
            // A turn on the subscription server takes a while: wait until the teacher has spoken and gone quiet.
            let said = room.snapshot.transcript.count
            _ = await waitFor(timeout: 150) { room.snapshot.transcript.count > said + 1 }
            try? await Task.sleep(for: .seconds(12))
            note("turn \(index + 1): phase \(room.snapshot.phase.rawValue), board " + room.snapshot.boardDrawings.suffix(3).map(\.drawing.tag).joined(separator: ", "))
            await snap("lesson-\(index + 1)", wait: 1)
        }
        let lines = room.snapshot.transcript.map { "\($0.speaker): \($0.text)" }.joined(separator: "\n")
        try? lines.write(to: directory.appending(path: "\(id)-transcript.txt"), atomically: true, encoding: .utf8)
        if room.isLive { room.end() }
        _ = await waitFor(timeout: 120) { room.reportDocument?.summary != nil || room.reportDocument?.report != nil }
        await snap("summary", wait: 2)
        app.leaveRoom()
        _ = await waitFor { app.interview == nil }
        try? await Task.sleep(for: .seconds(1.5))
    }

    private static func waitFor(timeout: Double = 20, _ condition: () -> Bool) async -> Bool {
        let deadline = Date().addingTimeInterval(timeout)
        while !condition() {
            if Date() > deadline { return false }
            try? await Task.sleep(for: .milliseconds(100))
        }
        return true
    }
}
