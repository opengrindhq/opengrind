import AppKit
import Foundation
import OpenGrindCore
import OpenGrindSession

/// `--start-sheet-tour --snapshots=<dir> --data-root=<a new folder>`: the start sheet over its question's page for
/// a coding question in Practice, Learn and Interview (aloud and typed), a SQL question, a Build question in each format and in an
/// Interview, a system design question in Interview and Learn, and a random interview, then the app quits. Nothing is started: each sheet is closed.
/// `--build-tour-question=<id>` picks the Build question. Without `--demo` the sheets show what a fresh Mac is missing.
@MainActor
enum StartSheetTour {
    static func run(_ app: AppModel) async {
        try? await Task.sleep(for: .seconds(1.5))
        guard let directory = app.options.snapshotDirectory else { return NSApp.terminate(nil) }
        func snap(_ name: String, wait: Double = 1.2) async {
            try? await Task.sleep(for: .seconds(wait))
            await WindowSnapshot.saveAll(name, into: directory)
        }
        func note(_ line: String) {
            let file = directory.appending(path: "tour.txt")
            let old = (try? String(contentsOf: file, encoding: .utf8)) ?? ""
            try? (old + line + "\n").write(to: file, atomically: true, encoding: .utf8)
        }
        // A sheet takes a moment to go; the next opens once it has.
        func closed() async {
            app.closeStartSheet()
            for _ in 0..<20 where app.hasWindowSheet { try? await Task.sleep(for: .milliseconds(150)) }
        }
        if app.isOnboardingPresented {
            app.isOnboardingPresented = false
            app.onboardingDismissed()
        }
        for _ in 0..<60 where app.repo == nil { try? await Task.sleep(for: .milliseconds(500)) }
        if let window = app.libraryWindow { note("window \(Int(window.frame.width)) × \(Int(window.frame.height))") }

        let entries = app.allEntries()
        if let coding = entries.first(where: { $0.isPlayable && $0.domain == "dsa" && $0.supports(.interview) && $0.supports(.learn) }) {
            app.go(.explore)
            app.open(.question(coding.id))
            await snap("question-page-coding", wait: 2)
            app.startSession(on: coding.id, kind: .practice)
            await snap("start-sheet-coding-practice")
            if let sheet = app.setup {
                sheet.kind = .learn
                await snap("start-sheet-coding-learn")
                sheet.kind = .interview
                sheet.mode = .voice
                await snap("start-sheet-coding-interview")
                sheet.mode = .text
                await snap("start-sheet-coding-interview-typed")
                // A fix that asks for a sheet of its own (sign in for the plan) opens over the start sheet, not behind it.
                app.requestSignIn("to use your plan")
                await snap("start-sheet-sign-in-over", wait: 1.6)
                note("sign-in over the start sheet: presented \(app.isSignInPresented), window sheets \(app.libraryWindow?.attachedSheet?.attachedSheet != nil)")
                app.isSignInPresented = false
                try? await Task.sleep(for: .seconds(1))
                // At the window's smallest, 680 pt: the middle scrolls, Cancel and Start stay in view.
                sheet.mode = .voice
                if let window = app.libraryWindow {
                    let kept = window.frame
                    window.setFrame(NSRect(x: kept.minX, y: kept.maxY - 680, width: 1100, height: 680), display: true)
                    await snap("start-sheet-coding-interview-680", wait: 1.6)
                    note("at 680: sheet \(Int(window.attachedSheet?.frame.height ?? 0)) pt tall")
                    window.setFrame(kept, display: true)
                    try? await Task.sleep(for: .seconds(1))
                }
                note("coding \(coding.id): kinds \(sheet.kinds), readiness \(sheet.readiness(in: app).items.map(\.id))")
            }
            await closed()
        } else {
            note("no coding question")
        }

        if let sql = entries.first(where: { $0.isPlayable && $0.isSQL }) {
            app.open(.question(sql.id))
            app.startSession(on: sql.id, kind: .practice)
            await snap("start-sheet-sql-practice")
            await closed()
        }

        let buildID = app.options.buildTourQuestion ?? "lld-parking-lot"
        if let build = app.entry(buildID) ?? entries.first(where: { $0.isPlayable && $0.isBuild }), build.isBuild {
            app.open(.question(build.id))
            await snap("question-page-build", wait: 2)
            app.startSession(on: build.id, kind: .practice)
            if let sheet = app.setup {
                for format in build.formats {
                    sheet.choose(format)
                    await snap("start-sheet-build-practice-\(format.rawValue)")
                }
                if build.supports(.interview) {
                    sheet.kind = .interview
                    await snap("start-sheet-build-interview")
                }
                note("build \(build.id): formats \(build.formats.map(\.rawValue)), kinds \(sheet.kinds)")
            }
            await closed()
        } else {
            note("no Build question listed")
        }

        if app.systemDesign.listing("hld-url-shortener")?.hasRooms == true {
            app.openQuestion("hld-url-shortener")
            await snap("question-page-design", wait: 2)
            app.startSystemDesignSession("hld-url-shortener", kind: .interview)
            await snap("start-sheet-design-interview", wait: 1.6)
            // Learn on a system design question has the Teaching row, Walkthrough or Socratic.
            if let sheet = app.setup {
                sheet.kind = .learn
                await snap("start-sheet-design-learn")
                note("design learn: teaching row \(sheet.offersTeachingStyle), \(sheet.teaching.rawValue)")
            }
            await closed()
        }

        app.go(.explore)
        app.startRandomInterview()
        await snap("start-sheet-random")
        await closed()
        try? await Task.sleep(for: .seconds(1))
        NSApp.terminate(nil)
    }
}
