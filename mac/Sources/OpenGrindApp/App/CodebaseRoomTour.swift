import AppKit
import Foundation
import OpenGrindCore
import OpenGrindData
import OpenGrindDossier
import OpenGrindSession

/// `--codebase-tour --snapshots=<dir> --catalog-dir=<dir>`: a Codebase question's page and its solution, the On
/// your own room before and after a Run, the tests view, then the With AI start sheet and, when it can start, the room with one
/// question asked, after a Run, and in the designs' other layouts (no brief, the assistant hidden, the strip, a 1100 pt window), then the language menu:
/// the start-over bar, a fresh room in another language, and a switch before any work. With `--demo` the assistant is a scripted stand-in; without it the sheet shows what is missing and the tour
/// stops there. Nothing calls a provider in a demo run, and nothing calls one without a key or plan.
@MainActor
enum CodebaseRoomTour {
    static var question = "spreadsheet-formulas"

    static func run(_ app: AppModel) async {
        if let chosen = app.options.buildTourQuestion { question = chosen }
        try? await Task.sleep(for: .seconds(1.5))
        guard let directory = app.options.snapshotDirectory else { return NSApp.terminate(nil) }
        func snap(_ name: String, wait: Double = 1.4) async {
            try? await Task.sleep(for: .seconds(wait))
            await WindowSnapshot.saveAll(name, into: directory)
        }
        func note(_ line: String) {
            let file = directory.appending(path: "tour.txt")
            let old = (try? String(contentsOf: file, encoding: .utf8)) ?? ""
            try? (old + line + "\n").write(to: file, atomically: true, encoding: .utf8)
        }
        // A fresh data root opens on the first-run sheet; the tour is about the rooms.
        if app.isOnboardingPresented {
            app.isOnboardingPresented = false
            app.onboardingDismissed()
            try? await Task.sleep(for: .seconds(0.5))
        }
        guard listTheQuestion(app), let entry = app.entry(question) else {
            note("can't list \(question)")
            return NSApp.terminate(nil)
        }
        note("\(question): formats \(entry.codebaseFormats.map(\.rawValue)), offers AI \(entry.offersAI)")
        if ProcessInfo.processInfo.environment["OPENGRIND_TOUR_FIXES"] == "1" {
            await fixes(app, entry: entry, snap: snap, note: note)
            return NSApp.terminate(nil)
        }
        // OPENGRIND_TOUR_LANGUAGE=java: the whole tour in that language, to look at a brief filled in with its names.
        let read = try? await app.loadCodebaseQuestion(id: question, fetch: false)
        let isApp = read?.isApp == true
        if isApp, app.options.demo {
            app.factories.codebaseAssistant = { app, format in CodebaseDemoAssistant.make(for: format, pacing: app.demoAssistantPacing, app: true) }
        }
        // An app task opens in the framework last chosen, so the framework of that language is the one remembered.
        if let word = ProcessInfo.processInfo.environment["OPENGRIND_TOUR_LANGUAGE"], let language = CodeLanguage(rawValue: word) {
            app.settings.interview.codebaseLanguage = language
            if let framework = read?.frameworks.first(where: { $0.language == language }) {
                app.settings.interview.codebaseFramework = framework.id
                note("tour framework: \(framework.id)")
            }
            note("tour language: \(language.displayName)")
        }
        app.open(.question(question))
        await snap("codebase-question-page", wait: 2.5)
        QuestionTabRequest.shared.revealsSolutions = true
        QuestionTabRequest.current = .solutions
        await snap("codebase-question-solution", wait: 3)
        QuestionTabRequest.shared.revealsSolutions = false
        QuestionTabRequest.current = .problem
        await snap("codebase-question-page-again", wait: 1)

        // The start sheet in each format, for Practice and then Interview.
        _ = listTheQuestion(app)
        app.startSession(on: question, kind: .practice)
        if let setup = app.setup {
            _ = await waitFor(timeout: 10) { setup.codebase?.languages.isEmpty == false }
            for format in entry.codebaseFormats {
                setup.choose(format)
                await snap("start-sheet-codebase-practice-\(format.rawValue)", wait: 1.2)
            }
            setup.kind = .interview
            await snap("start-sheet-codebase-interview", wait: 1.2)
            note("sheet: kinds \(setup.kinds), interview format \(setup.codebase?.format.rawValue ?? "-"), mode \(setup.codebaseMode)")
            app.closeStartSheet()
        } else {
            note("no start sheet")
        }

        // On your own: the sheet's Start, then a Run with the four planted bugs failing.
        // Outside a demo the catalog may be replaced by a sync meanwhile, so the listing goes in again.
        _ = listTheQuestion(app)
        app.startSession(on: question, kind: .practice)
        if let setup = app.setup {
            setup.kind = .practice
            setup.choose(.onYourOwn)
            await setup.start()
        }
        if let model = await room(app) {
            await snap("codebase-on-your-own-start", wait: 3)
            model.run()
            _ = await waitFor(timeout: 60) { !model.isRunningCode && model.codebase?.session.lastRun != nil }
            let run = model.codebase?.session.lastRun
            let failed = run?.result.testedCases.filter { !$0.passed }.map(\.testID) ?? []
            note("on your own run: \(run?.result.summary ?? "no run"); failing \(failed)")
            await snap("codebase-on-your-own-run", wait: 3)
            note("editor after the run (lines, characters, visibility, height): \(await drawnLines(model))")
            // An app task's tests are files in the tree: it has no tests view.
            if !isApp {
                model.showCodebaseTests(true)
                await snap("codebase-on-your-own-tests", wait: 1.5)
            }
            model.close()
            app.clearPractice()
        } else {
            note("on your own: no room")
        }

        // With AI: the sheet first.
        let format = entry.codebaseFormats.first(where: \.withAI) ?? .inheritedProject
        _ = listTheQuestion(app)
        app.startSession(on: question, kind: .practice)
        app.setup?.kind = .practice
        app.setup?.choose(format)
        guard let sheet = app.codebaseStart else {
            note("with AI: no sheet (listed \(app.entry(question) != nil), free \(app.canStartSomethingNew))")
            return NSApp.terminate(nil)
        }
        let readiness = app.codebaseReadiness(format: format)
        note("with AI sheet (\(format.rawValue)): ready \(readiness.isReady); missing \(readiness.items.map(\.title))")
        await snap("codebase-with-ai-sheet", wait: 2)
        note("with AI sheet languages: \(sheet.languages.map(\.displayName)), picked \(sheet.language?.displayName ?? "none")")
        guard readiness.isReady else { return NSApp.terminate(nil) }
        app.startCodebaseFromSheet(sheet)
        guard let model = await room(app), let codebase = model.codebase else {
            note("with AI: no room \(sheet.failure ?? "")")
            return NSApp.terminate(nil)
        }
        await snap("codebase-with-ai-start", wait: 3)
        note("editor before a run: \(await drawnLines(model))")
        codebase.prompt = isApp ? "Where does a booking request start?" : "What does sheet.py do when a cell is set?"
        model.askAssistant()
        _ = await waitFor(timeout: 20) { codebase.session.chat.last?.state == .done }
        note("with AI: \(codebase.session.chat.count) turn; work log \(codebase.session.log.lines.map(\.action.kind))")
        await snap("codebase-with-ai-room", wait: 3)
        model.run()
        _ = await waitFor(timeout: 60) { !model.isRunningCode && codebase.session.lastRun != nil }
        await snap("codebase-with-ai-run", wait: 3)
        note("editor after the run: \(await drawnLines(model))")
        await layouts(app, model: model, codebase: codebase, snap: snap, note: note)
        await languages(app, model: model, codebase: codebase, snap: snap, note: note)
        // Starting over replaces the room, so the one to close is whichever is open now.
        app.practice?.close()
        app.clearPractice()
        if ProcessInfo.processInfo.environment["OPENGRIND_TOUR_INTERVIEW"] == "1" {
            await interview(app, entry: entry, snap: snap, note: note)
        }
        NSApp.terminate(nil)
    }

    /// `OPENGRIND_TOUR_INTERVIEW=1`: an Interview on the question in text, a few lines to the interviewer, a Run, then Finish and
    /// the report its page writes. Needs a provider for every role, so never in a demo.
    private static func interview(_ app: AppModel, entry: CatalogEntry, snap: (String, Double) async -> Void, note: (String) -> Void) async {
        try? await Task.sleep(for: .seconds(1.5))
        _ = listTheQuestion(app)
        app.startSession(on: question, kind: .interview)
        guard let sheet = app.codebaseStart else { note("interview: no sheet"); return }
        app.setup?.mode = .text
        sheet.mode = .text
        note("interview sheet (\(sheet.format.rawValue)): ready \(app.codebaseInterviewReadiness(format: sheet.format, mode: .text).isReady)")
        await snap("codebase-interview-sheet", 1.5)
        app.startCodebaseInterviewFromSheet(sheet)
        guard await waitFor(timeout: 180, { app.practice?.codebaseInterview != nil }), let model = app.practice,
              let link = model.codebaseInterview, await waitFor({ model.editor.isReady }) else {
            note("interview: no room \(sheet.failure ?? "")")
            return
        }
        _ = await waitFor(timeout: 120) { !link.lines.isEmpty }
        await snap("codebase-interview-start", 3)
        let lines = [
            "Hi. I'll start by reading the project. Which file should I open first?",
            "I ran the tests and some fail. I think the bug is where a value is read back after it changes. Does that sound right?",
            "I'm going to finish here. Thanks.",
        ]
        for (index, line) in lines.enumerated() {
            let said = link.lines.count
            link.draft = line
            link.send()
            _ = await waitFor(timeout: 150) { link.lines.count > said + 1 }
            try? await Task.sleep(for: .seconds(6))
            if index == 0 {
                model.run()
                _ = await waitFor(timeout: 90) { !model.isRunningCode && model.codebase?.session.lastRun != nil }
                note("interview run: \(model.codebase?.session.lastRun?.result.summary ?? "no run")")
            }
            await snap("codebase-interview-\(index + 1)", 1.5)
        }
        try? (link.lines.map { "\($0.speaker): \($0.text)" }.joined(separator: "\n")).write(
            to: (app.options.snapshotDirectory ?? URL(fileURLWithPath: NSTemporaryDirectory())).appending(path: "codebase-interview-transcript.txt"),
            atomically: true, encoding: .utf8)
        guard let id = await model.finish() else { note("interview: finish saved nothing (\(model.saveProblem ?? "no reason"))"); return }
        note("interview saved as \(id)")
        await snap("codebase-interview-finished", 3)
        // The attempt's page writes an Interview's report as it opens; wait for that one rather than write a second.
        _ = await waitFor(timeout: 240) { (try? app.store.load(id: id).directory.readCodebaseReport()) != nil }
        if (try? app.store.load(id: id).directory.readCodebaseReport()) == nil {
            do {
                let report = try await app.writeCodebaseReport(sessionID: id, kind: .interview)
                note("report written by the tour: \(String(describing: report).prefix(300))")
            } catch {
                note("report: \(error.localizedDescription)")
            }
        } else {
            note("report written by the attempt's page")
        }
        if let report = try? app.store.load(id: id).directory.readCodebaseReport() {
            try? String(describing: report).write(
                to: (app.options.snapshotDirectory ?? URL(fileURLWithPath: NSTemporaryDirectory())).appending(path: "codebase-interview-report.txt"),
                atomically: true, encoding: .utf8)
        }
        await snap("codebase-interview-report", 3)
        app.practice?.close()
        app.clearPractice()
    }

    /// The With AI room's layouts from the designs (21 Nov): no brief, the assistant hidden with a reply it hasn't shown, the strip,
    /// and the smallest window. Each choice is put back after its picture.
    private static func layouts(_ app: AppModel, model: PracticeModel, codebase: CodebaseRoom,
                                snap: (String, Double) async -> Void, note: (String) -> Void) async {
        let defaults = UserDefaults.standard
        defaults.set(false, forKey: RoomDefaults.showStatementKey)
        await snap("codebase-with-ai-no-brief", 1.5)
        defaults.set(true, forKey: RoomDefaults.showStatementKey)

        defaults.set(false, forKey: RoomDefaults.showAssistantKey)
        codebase.prompt = "Which file turns a name like AA1 into a column and row?"
        // The room already holds a finished reply, so wait for this question's own turn to finish.
        let asked = codebase.session.chat.count
        model.askAssistant()
        _ = await waitFor(timeout: 20) { codebase.session.chat.count > asked && codebase.session.chat.last?.state == .done }
        note("assistant hidden: unread \(codebase.hasUnread())")
        await snap("codebase-with-ai-assistant-hidden", 1.5)

        // The strip before the column comes back, so the full panel never shows the reply and it stays unread.
        let widthBefore = defaults.object(forKey: RoomDefaults.assistantWidthKey)
        defaults.set(Double(RoomColumnLayout.stripWidth), forKey: RoomDefaults.assistantWidthKey)
        defaults.set(true, forKey: RoomDefaults.showAssistantKey)
        await snap("codebase-with-ai-strip", 1.5)
        note("strip: unread \(codebase.hasUnread())")
        if let widthBefore {
            defaults.set(widthBefore, forKey: RoomDefaults.assistantWidthKey)
        } else {
            defaults.removeObject(forKey: RoomDefaults.assistantWidthKey)
        }

        guard let window = app.libraryWindow ?? NSApp.windows.first(where: \.isVisible), let size = window.contentView?.frame.size else {
            note("no window to narrow")
            return
        }
        window.setContentSize(NSSize(width: 1100, height: size.height))
        await snap("codebase-with-ai-1100", 2)
        note("at 1100 pt, the editor: \(await drawnLines(model))")
        window.setContentSize(size)
    }

    /// The language menu (21 Nov): after work, another language shows the start-over bar; yes saves the attempt and
    /// opens a fresh room in that language; there, before any work, a switch opens at once with no bar. The menu is a popup a
    /// window's picture doesn't hold, so its "Starts over" marks go to tour.txt.
    private static func languages(_ app: AppModel, model: PracticeModel, codebase: CodebaseRoom,
                                  snap: (String, Double) async -> Void, note: (String) -> Void) async {
        let first = model.language
        guard let other = codebase.question.languages.first(where: { $0 != first }) else {
            note("languages: the project comes in \(first.displayName) only")
            return
        }
        note("language menu after work: \(model.offeredLanguages.map(\.displayName)), starts over \(model.languageStartsOver), can switch \(model.canSwitchLanguage)")
        model.requestLanguage(other)
        _ = await waitFor(timeout: 10) { model.drafts.pending == other }
        await snap("codebase-with-ai-start-over-bar", 1.5)
        model.confirmLanguageSwitch()
        guard await waitFor(timeout: 30, { app.practice !== model && app.practice?.codebase != nil }), let fresh = await room(app) else {
            note("start over in \(other.displayName): no new room (\(app.appProblem ?? "no reason given"))")
            return
        }
        note("started over in \(fresh.language.displayName): work \(fresh.hasWork), starts over \(fresh.languageStartsOver)")
        await snap("codebase-with-ai-started-over", 3)
        fresh.requestLanguage(first)
        guard await waitFor(timeout: 30, { app.practice !== fresh && app.practice?.codebase != nil }), let again = await room(app) else {
            note("switch before work to \(first.displayName): no new room")
            return
        }
        note("switched before work to \(again.language.displayName), no bar: \(again.drafts.pending == nil)")
        await snap("codebase-with-ai-switched-before-work", 3)
    }

    /// What the editor's page has drawn: its lines on screen and their text's length. A web view the output has just shrunk comes
    /// out blank in a background window's picture though its page has every line, and this tells the two apart.
    static func drawnLines(_ model: PracticeModel) async -> String {
        let script = "[document.querySelectorAll('.cm-line').length, (document.querySelector('.cm-content')?.innerText ?? '').length, document.visibilityState, innerHeight].join(' ')"
        let value = try? await model.editor.webView.evaluateJavaScript(script)
        return (value as? String) ?? "unknown"
    }

    private static func room(_ app: AppModel) async -> PracticeModel? {
        guard await waitFor(timeout: 20, { app.practice?.codebase != nil }), let model = app.practice,
              await waitFor({ model.editor.isReady }) else { return nil }
        return model
    }

    /// The question page reads the catalog, which a tour doesn't sync, so the question goes in by hand. Its row is replaced, not
    /// kept: a demo's catalog outlives the run, and a row an older tour wrote said every question was easy.
    private static func listTheQuestion(_ app: AppModel) -> Bool {
        guard let file = app.catalogFile?.config.file, let folder = app.options.catalogDirectory,
              let page = try? Data(contentsOf: folder.appending(path: "q/\(question).json")),
              let db = try? SQLiteDatabase(path: file.path),
              let codebase = try? CodebasePage.question(page: page)
        else { return false }
        defer { db.close() }
        let level = level(codebase.difficulty)
        let bits = codebase.formats.reduce(0) { $0 | $1.bit }
        // An app task lists under Apps, as the Publisher lists it: the room and the sheet tell it from a project by its topic.
        let track = codebase.track == "apps" ? "apps" : "projects"
        let topic = track == "apps" ? "apps/backend" : "projects/engines"
        let title = codebase.title.replacingOccurrences(of: "'", with: "''")
        let summary = codebase.summary.replacingOccurrences(of: "'", with: "''")
        do {
            try db.executeScript("""
                INSERT OR IGNORE INTO category VALUES ('debug-review', 'Codebase', 'fix', 7, 1);
                INSERT OR IGNORE INTO track VALUES ('projects', 'debug-review', 'Projects', 1, 1);
                INSERT OR IGNORE INTO track VALUES ('apps', 'debug-review', 'Apps', 2, 1);
                INSERT OR IGNORE INTO topic VALUES ('projects/engines', 'projects', 'Engines and calculators');
                INSERT OR IGNORE INTO topic VALUES ('apps/backend', 'apps', 'Backend services');
                INSERT OR REPLACE INTO question (rid, id, category_id, track_id, topic_id, title, summary, known_as, difficulty, answer, status, modes, formats)
                  VALUES (900101, '\(question)', 'debug-review', '\(track)', '\(topic)', '\(title)', '\(summary)', '', \(level), 'fix', 'verified', 1, \(bits));
                """)
            try db.execute("INSERT OR REPLACE INTO question_page VALUES (900101, ?)", [.blob(page)])
        } catch {
            Log.error("Codebase tour: couldn't list the question: \(error.localizedDescription)")
            return false
        }
        app.catalogRevision += 1
        return app.entry(question) != nil
    }

    /// The catalog's number for a difficulty, as the Publisher writes it (`jobs/publish/model.py`'s DIFFICULTY).
    static func level(_ difficulty: Difficulty) -> Int {
        switch difficulty {
        case .easy: 1
        case .medium: 2
        case .hard: 3
        }
    }

    private static func waitFor(timeout: Double = 15, _ done: () -> Bool) async -> Bool {
        let deadline = Date().addingTimeInterval(timeout)
        while !done() {
            if Date() >= deadline { return false }
            try? await Task.sleep(for: .milliseconds(120))
        }
        return true
    }
}
