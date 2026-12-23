import AppKit
import Foundation
import OpenGrindCore
import OpenGrindSession
import SwiftUI
import WebKit

/// `--tour=<tour.json> --snapshots=<dir> --data-root=<a new folder>`: the stops of `shared/tour.json`, the file the Windows app runs too
/// so the two can be put side by side. Each stop is opened through the app's real navigation, drawn once per appearance by
/// `WindowSnapshot` as `<id>-<appearance>.png`, and then the app quits. Nothing is started, sent or called.
@MainActor
enum SharedTour {
    struct File: Decodable {
        struct Size: Decodable { let width: Double, height: Double }
        struct Stop: Decodable {
            let id: String
            let open: String
            var theme: String?
            var appearance: [String]?
        }
        let window: Size
        let stops: [Stop]
    }

    static func run(_ app: AppModel) async {
        guard let url = app.options.sharedTour, let directory = app.options.snapshotDirectory else {
            FileHandle.standardError.write(Data("--tour needs --snapshots=<dir> as well.\n".utf8))
            return NSApp.terminate(nil)
        }
        guard let data = try? Data(contentsOf: url), let file = try? JSONDecoder().decode(File.self, from: data) else {
            FileHandle.standardError.write(Data("--tour: \(url.path) is not a readable tour file.\n".utf8))
            return NSApp.terminate(nil)
        }
        try? FileManager.default.createDirectory(at: directory, withIntermediateDirectories: true)
        var notes: [String] = []
        for _ in 0..<120 where app.repo == nil { try? await Task.sleep(for: .milliseconds(500)) }
        for _ in 0..<40 where app.libraryWindow == nil { try? await Task.sleep(for: .milliseconds(250)) }
        if app.isOnboardingPresented { app.isOnboardingPresented = false }
        await ClickWindow.enableAccessibility()
        let window = app.libraryWindow
        window?.setContentSize(NSSize(width: file.window.width, height: file.window.height))
        try? await Task.sleep(for: .seconds(2))
        if let window { notes.append("window \(Int(window.frame.width)) x \(Int(window.frame.height)), content \(Int(window.contentLayoutRect.width)) x \(Int(window.contentLayoutRect.height))") }
        let kept = (theme: app.colorTheme, appearance: app.appearance)

        for stop in file.stops {
            app.colorTheme = ColorTheme.all.first { $0.id == stop.theme } ?? .default
            for name in stop.appearance ?? ["light", "dark"] {
                app.appearance = name == "dark" ? .dark : .light
                let before = (progress: app.progress, preparing: app.settings.preparing)
                let opened = await open(stop.open, app)
                if !opened { notes.append("\(stop.id): could not open \(stop.open)") }
                await settle(app.libraryWindow)
                // For a check that acts on the window from outside the app (a real click), the stop stays this long before its picture.
                if let hold = ProcessInfo.processInfo.environment["OG_TOUR_HOLD"].flatMap(Double.init) { try? await Task.sleep(for: .seconds(hold)) }
                await WindowSnapshot.saveAll("\(stop.id)-\(name)", into: directory, exact: true)
                app.loadingHold = nil
                if app.isOnboardingPresented {
                    app.isOnboardingPresented = false
                    try? await Task.sleep(for: .seconds(1))
                }
                await leaveRoom(app)
                HomeTourRequest.shared.box = nil
                HomeTourRequest.shared.preparing = nil
                app.settings.preparing = before.preparing
                if ["weeks:", "own:", "goal:"].contains(where: stop.open.hasPrefix) { app.progress = before.progress }
            }
        }
        app.colorTheme = kept.theme
        app.appearance = kept.appearance
        try? (notes.joined(separator: "\n") + "\n").write(to: directory.appending(path: "tour.txt"), atomically: true, encoding: .utf8)
        try? await Task.sleep(for: .seconds(1))
        NSApp.terminate(nil)
    }

    /// The sample sessions of the report-look tour, saved once under the tour's data root by the first stop that needs History.
    private static var samples: [String: String]?

    static func ensureSamples(_ app: AppModel) async {
        guard samples == nil else { return }
        samples = ReportLookTour.saveAllSamples(app.store)
        await app.reloadHistory()
    }

    /// `practice-autocomplete:<id>`: the Practice room with the Autocomplete switch on and its
    /// list open over a word typed from the code above it.
    private static func tourAutocomplete(_ practice: PracticeModel, _ app: AppModel) async {
        app.settings.editor.autocomplete = true
        let code = "def top_k_frequent(nums, k):\n    frequency = {}\n    for number in nums:\n        frequency[number] = frequency.get(number, 0) + 1\n    ranked = sorted(frequency, key=frequency.get, reverse=True)\n    return ranked[:k] + freq"
        await practice.editor.setCode(code)
        practice.noteCodeOnScreen(code)
        // One more letter is typed, as a candidate types it, since only typing opens the list.
        await practice.editor.tourTypeAtEnd("u")
        try? await Task.sleep(for: .milliseconds(600))
    }

    /// One stop's `open`: `<screen>` or `<screen>:<argument>`. The screens are the sidebar's (`home`, `explore`, `lists`, `companies`,
    /// `feed`, `history`), `share`, `report:<sample>` (a sample session's report in History: `coding`, `design`, `learn`, `codebase-review`
    /// and the other names `ReportLookTour.saveAllSamples` gives, `progress` and `assessment-run` among them for Your progress and an
    /// online assessment's page; the first stop of History or a report saves the samples), `list:<id>`, `company:<id>`, `question:<id>` (any category; `question:<id>:<tab>`
    /// opens it on that tab, `question:<id>:window` with its solution across the whole window), `search:<text>`, `settings:<pane>`, `goal`
    /// (a goal on the Essential 150 list is set first), `onboarding` (`onboarding:<who>` with its two questions answered), `home:<who>…`,
    /// `lists:<who>`, `random:<id>` and the samples of use `weeks:`, `own:` and `goal:` before another open (SharedTour+Home), and Practice: `start:<id>` (the start sheet over the question's page,
    /// Practice chosen), `practice:<id>` (the room in Python 3), `practice-run:<id>` (after Run on the starter code) and
    /// `practice-passed:<id>` (after Run on the reference solution). A room runs the examples on this machine and nothing else. The rooms:
    /// `interview:<id>`, `interview-voice:<id>` (the same room drawn as a voice interview), `learn:<id>`, `failure:<id>` (with the demo's scripted models) and `help:<id>` (help's start sheet over a practice), and the
    /// whiteboard's: `design:<id>` (a system design Learn session in the Socratic style, the teacher drawing the design on the board,
    /// after three exchanges), `learn-walkthrough:<id>` (a system design walkthrough a few steps in, after a question), `learn-code-step:<id>`
    /// (a DSA or SQL walkthrough led to its code step, the solution read only in the editor) and
    /// `learn-board:<id>` (a Learn session after three exchanges with the code and the board stacked, one above the other).
    /// A Codebase question has its own rooms: `codebase:<id>` (On your own, after Run on its starting project),
    /// `codebase-ai:<id>` (Inherited project with the demo's scripted assistant, one question asked, then Run, then the lines its reply cited last opened) and `codebase-help:<id>` (help's
    /// start sheet over the On your own room; the teacher's notes are the one thing it reads from the files host). `codebase-help-on:<id>` is
    /// for the checks of our own (not in shared/tour.json): help started on the demo's scripted models, and the teacher's first line;
    /// `codebase-reading:<id>` is Code reading on its first phase, the explain questions, with the scripted assistant. `codebase-changes:<id>`
    /// is the On your own room after a few changes (`makeTourChanges`), the tree marking them; `codebase-diff:<id>` the same with the
    /// Changes view and the changed file's diff.
    /// `codebase-interview:<id>` is an Interview in Inherited project on the demo's scripted models, drawn as a voice one (`openCodebaseInterview`).
    /// An online assessment's stops are `assessment-…:<coding id>+<app task id>` (`openAssessment`).
    /// `loading:<another open>` holds that screen as it is while the catalog opens, `loading-page:<another open>` while the page reads
    /// what fills it, and `loading:first-launch` shows Home while the question library is made.
    private static func open(_ target: String, _ app: AppModel) async -> Bool {
        let parts = target.split(separator: ":", maxSplits: 1).map(String.init)
        let argument = parts.count > 1 ? parts[1] : ""
        if app.searchBox != nil { app.closeSearch() }
        // Only a stop that names a question page's tab picks one; every other page keeps its own choice.
        QuestionTabRequest.current = nil
        QuestionTabRequest.shared.opensSolution = false
        QuestionTabRequest.shared.scrollsAllTo = nil
        // A solution left open goes with its stop, the next one on the same question too.
        // At once: the page changes in the same moment, which cuts a fade short and leaves the reader in every picture after.
        var plain = Transaction()
        plain.disablesAnimations = true
        withTransaction(plain) { app.fullSolution = nil }
        // Every stop starts from a clean trail, so a Back row names the stop's own parent and never the stop before it.
        app.go(parts[0] == "history" ? .home : .history)
        if parts[0] != "account" { SampleAccount.clear(app) }
        // Nor does Explore's list carry the stop before's category (the card stop leaves it on Fundamentals): every stop starts on DSA, All.
        app.exploreScreenModel().show(category: "dsa")
        if parts[0] == "history" || parts[0] == "report" { await ensureSamples(app) }
        switch parts[0] {
        case "loading", "loading-page":
            // The screen held as a slow machine shows it: while the catalog opens, or (`loading-page`) while the page reads what fills
            // it. `loading:first-launch` is the question library being made.
            if argument == "first-launch" {
                app.loadingHold = .firstLaunch
                app.go(.home)
            } else {
                app.loadingHold = parts[0] == "loading" ? .pages : .content
                guard await open(argument, app) else { return false }
            }
        case "report":
            guard let id = samples?[argument], !id.isEmpty else { return false }
            app.go(.history)
            // Your progress and an online assessment's page are History's own pages, not a session's.
            if let page = HistoryPage(token: id) { app.openHistoryPage(page) } else { app.openReport(id) }
        case "home" where !argument.isEmpty, "lists" where !argument.isEmpty:
            guard openHome(parts[0], argument, app) else { return false }
        case "random":
            guard openRandom(argument, app) else { return false }
        case "weeks", "own":
            addSampleUse(parts[0], app)
            guard await open(argument, app) else { return false }
        case "goal" where !argument.isEmpty:
            addSampleUse("goal", app)
            guard await open(argument, app) else { return false }
        case "home", "explore", "lists", "companies", "feed", "history", "share":
            guard let section = AppModel.Section(rawValue: parts[0]) else { return false }
            app.go(section)
        case "list":
            app.go(.lists)
            // A sample list of your own is found by its name: its id is made with it.
            let own = sampleLists[argument].flatMap { name in app.progress.myLists.first { $0.name == name }?.id }
            app.open(.list(own ?? argument))
        case "company":
            app.go(.companies)
            app.openCompany(argument)
        case "question":
            // `question:<id>:<tab>` opens the page on that tab; `question:<id>:window`, and `solutions`, which was a tab once, open its
            // solution across the whole window, as the Solution tile does, and `question:<id>:all` opens it on every step, scrolled part
            // way down.
            let question = argument.split(separator: ":", maxSplits: 1).map(String.init)
            let id = question.first ?? ""
            guard app.entry(id) != nil || app.systemDesign.listing(id) != nil else { return false }
            if question.count > 1 {
                let reads = ["window", "solutions", "all"].contains(question[1])
                let tab = QuestionTabRequest.Tab(rawValue: question[1])
                guard reads || tab != nil else { return false }
                QuestionTabRequest.current = tab
                QuestionTabRequest.shared.opensSolution = reads
                QuestionTabRequest.shared.scrollsAllTo = question[1] == "all" ? 0.45 : nil
            }
            app.go(.explore)
            app.openQuestion(id)
        case "search":
            app.go(.explore)
            app.openSearch()
            guard let box = app.searchBox else { return false }
            box.text = argument
        case "settings":
            guard let pane = SettingsPane(rawValue: argument) else { return false }
            app.showSettings(pane)
        case "account":
            // A stop of our own (not in shared/tour.json): Account with a sample account and plan, held in memory only.
            guard SampleAccount.show(argument, app) else { return false }
        case "goal":
            if app.progress.goal == nil { app.setGoal(on: "dsa-essential-150", title: "Interview prep", isFirstList: true) }
            app.goToGoal()
        case "onboarding":
            if !argument.isEmpty {
                guard let who = preparing(argument[...]) else { return false }
                HomeTourRequest.shared.preparing = who
            }
            app.go(.home)
            app.isOnboardingPresented = true
        case "start":
            guard app.entry(argument) != nil else { return false }
            app.go(.explore)
            app.openQuestion(argument)
            app.startSession(on: argument, kind: .practice)
            app.setup?.kind = .practice
        case "practice", "practice-run", "practice-passed", "practice-autocomplete", "practice-ask", "practice-solution":
            guard app.entry(argument) != nil else { return false }
            app.go(.explore)
            app.openQuestion(argument)
            // The page's own copy: hidden tests are never fetched by a tour, so a run checks the examples.
            guard let dossier = try? await app.loadDossier(id: argument, fetch: false) else { return false }
            // A SQL question is practised in SQL; every other one in Python 3.
            app.enterPractice(problem: dossier, language: dossier.sql != nil ? .sql : .python, isRandom: false)
            guard let practice = app.practice else { return false }
            for _ in 0..<60 where !practice.editor.isReady { try? await Task.sleep(for: .milliseconds(250)) }
            if parts[0] == "practice-passed", let reference = practice.solution?.referencePython {
                await practice.editor.setCode(reference)
                practice.noteCodeOnScreen(reference)
            }
            if parts[0] == "practice-autocomplete" {
                await tourAutocomplete(practice, app)
            } else if parts[0] == "practice-ask" {
                practice.asksBeforeSolution = true
            } else if parts[0] == "practice-solution" {
                practice.openSolution()
            } else if parts[0] != "practice" {
                practice.run()
                for _ in 0..<240 where practice.runs == 0 || practice.isRunningCode { try? await Task.sleep(for: .milliseconds(250)) }
            }
        case "design-solution":
            // A system design question's practice room, its solution open over the room.
            guard app.systemDesign.listing(argument)?.hasSolution == true else { return false }
            app.go(.explore)
            app.openSystemDesign(argument)
            for _ in 0..<80 where app.systemDesignPractice?.question == nil { try? await Task.sleep(for: .milliseconds(150)) }
            guard let practice = app.systemDesignPractice, practice.chapter != nil else { return false }
            practice.solutionOpen = true
        case "interview", "interview-voice", "learn", "failure", "design", "learn-board", "learn-walkthrough", "learn-code-step":
            guard await openRoom(parts[0], id: argument, app) else { return false }
        case "codebase", "codebase-ai", "codebase-reading", "codebase-help", "codebase-help-on", "codebase-search", "codebase-goto",
             "codebase-readme", "codebase-context", "codebase-usages", "codebase-definition", "codebase-changes", "codebase-diff",
             "codebase-output", "codebase-console":
            guard await openCodebase(parts[0], id: argument, app) else { return false }
        case "codebase-interview":
            guard await openCodebaseInterview(id: argument, app) else { return false }
        case "codebase-resume-start", "codebase-resumed":
            guard await openKeptCodebase(parts[0], id: argument, app) else { return false }
        case "assessment-start", "assessment-ready", "assessment-part1", "assessment-late", "assessment-hand-in", "assessment-between",
             "assessment-part2", "assessment-history":
            guard await openAssessment(parts[0], argument, app) else { return false }
        case "share-step", "share-done":
            guard await openShare(parts[0] == "share-done" ? "done" : argument, app) else { return false }
        case "share-prompt":
            guard await openSharePrompt(app) else { return false }
        case "share-notices":
            guard await openShareNotices(app) else { return false }
        case "help":
            // Help's start sheet over a practice room (Ask Sam), taken once the room is up.
            guard app.entry(argument) != nil else { return false }
            app.go(.explore)
            app.openQuestion(argument)
            guard let dossier = try? await app.loadDossier(id: argument, fetch: false) else { return false }
            app.enterPractice(problem: dossier, language: .python, isRandom: false)
            guard let practice = app.practice else { return false }
            for _ in 0..<60 where !practice.editor.isReady { try? await Task.sleep(for: .milliseconds(250)) }
            app.askForHelp(practice)
            guard app.helpStart != nil else { return false }
        default:
            return false
        }
        app.trail.clear()
        return true
    }

    /// A few changes of the person's own, made through the room as typing and the tree make them: in the file the room opened on, a line
    /// changed and one added; a file made beside it; and another file beside it deleted. Returns the changed file, shown.
    private static func makeTourChanges(_ practice: PracticeModel, _ codebase: CodebaseRoom) -> String {
        let changed = codebase.files.activeFile
        let comment = codebase.session.language == .python ? "#" : "//"
        var lines = (codebase.files.project.files[changed] ?? "").components(separatedBy: "\n")
        let at = min(2, lines.count - 1)
        lines[at] += "  \(comment) checked"
        lines.insert("\(comment) Two visits can't share a time.", at: min(at + 4, lines.count))
        let text = lines.joined(separator: "\n")
        practice.editor.setFileText(path: changed, code: text)
        practice.handleEditorEvent(.fileChange(path: changed, code: text))
        let folder = changed.split(separator: "/").dropLast().joined(separator: "/")
        // Another file in its folder, else in a folder below it.
        let inFolder = codebase.files.project.files.keys.sorted().filter {
            $0 != changed && $0 != codebase.files.entry && !codebase.session.readOnly.contains($0) && (folder.isEmpty || $0.hasPrefix(folder + "/"))
        }.sorted { a, b in (a.split(separator: "/").count, a) < (b.split(separator: "/").count, b) }
        _ = practice.createFile(name: "Notes", in: folder.isEmpty ? nil : folder)
        if let gone = inFolder.first { _ = practice.deleteItem(gone) }
        practice.showFile(changed)
        return changed
    }

    /// A practice kept to resume: the With AI room as `codebase-ai` leaves it (one question asked, then Run), kept and left as Back's
    /// Leave keeps it. `codebase-resume-start` is then the question's start sheet, offering Resume practice; `codebase-resumed` the room
    /// opened again from it, as it was left.
    private static func openKeptCodebase(_ screen: String, id: String, _ app: AppModel) async -> Bool {
        guard await openCodebase("codebase-ai", id: id, app), let practice = app.practice else { return false }
        await practice.syncCodebaseFromPage()
        guard practice.keepCodebaseNow(), practice.keptDirectory != nil else { return false }
        practice.close()
        app.clearPractice()
        await app.reloadHistory()
        guard let kept = await app.keptCodebase(for: id) else { return false }
        if screen == "codebase-resume-start" {
            app.go(.explore)
            app.openQuestion(id)
            app.startSession(on: id, kind: .practice)
            app.setup?.kind = .practice
            for _ in 0..<80 where app.setup?.codebase?.kept == nil { try? await Task.sleep(for: .milliseconds(100)) }
            return app.setup?.codebase?.kept != nil
        }
        guard let question = try? await app.loadCodebaseQuestion(id: id, fetch: false) else { return false }
        let factories = app.factories
        let isApp = question.isApp
        app.factories.codebaseAssistant = { _, format in CodebaseDemoAssistant.make(for: format, pacing: .instant, app: isApp) }
        defer { app.factories = factories }
        do { try await app.enterCodebase(question, format: kept.format, model: .fast, kept: kept) } catch { return false }
        guard let resumed = app.practice else { return false }
        for _ in 0..<60 where !resumed.editor.isReady { try? await Task.sleep(for: .milliseconds(250)) }
        try? await Task.sleep(for: .milliseconds(600))
        return true
    }

    /// A Codebase room on the project it starts from, the hidden tests never fetched (a run checks the examples). With AI is the scripted
    /// assistant's, for this stop only: nothing calls a provider.
    private static func openCodebase(_ screen: String, id: String, _ app: AppModel) async -> Bool {
        guard let entry = app.entry(id), entry.isCodebase else { return false }
        let withAI = screen == "codebase-ai" || screen == "codebase-context"
        let format: CodebaseFormat = withAI ? .inheritedProject : screen == "codebase-reading" ? .codeReading : .onYourOwn
        guard entry.codebaseFormats.contains(format) else { return false }
        app.go(.explore)
        app.openQuestion(id)
        guard let question = try? await app.loadCodebaseQuestion(id: id, fetch: false) else { return false }
        let factories = app.factories
        let isApp = question.isApp
        app.factories.codebaseAssistant = { _, format in CodebaseDemoAssistant.make(for: format, pacing: .instant, app: isApp) }
        defer { app.factories = factories }
        do { try await app.enterCodebase(question, format: format, model: .fast) } catch { return false }
        guard let practice = app.practice, let codebase = practice.codebase else { return false }
        // These stops show the room at work; the plan that opens a fresh room would cover the code.
        codebase.showsKickoff = false
        for _ in 0..<60 where !practice.editor.isReady { try? await Task.sleep(for: .milliseconds(250)) }
        if withAI {
            codebase.prompt = question.isApp ? "Where does a booking request start?" : "What does set do when a cell changes?"
            practice.askAssistant()
            for _ in 0..<200 where codebase.session.chat.last?.state != .done { try? await Task.sleep(for: .milliseconds(100)) }
        }
        // Code reading opens on its explain questions, which have nothing to run; Search, Go to file, the README, Find usages, Go to
        // definition and the changes show the files, not a run.
        if screen == "codebase-output" || screen == "codebase-console" {
            // A print added where a booking checks the doctor's diary, then a run: what it printed, under a failing test or in the
            // Console.
            guard let edit = Self.printEdit(codebase.session.language), let text = codebase.session.project.files[edit.file],
                  let at = text.range(of: edit.after) else { return false }
            var printed = text
            printed.insert(contentsOf: edit.line, at: at.upperBound)
            practice.startCodebaseRun(path: edit.file, code: printed)
            for _ in 0..<1200 where practice.runs == 0 || practice.isRunningCode { try? await Task.sleep(for: .milliseconds(250)) }
            guard let report = codebase.session.lastRun?.report, let run = codebase.session.lastRun else { return false }
            if screen == "codebase-console" {
                codebase.showsConsole = true
            } else if let first = CodebaseAppRun.output(report, tests: run.dossier.tests.filter(\.visible), language: codebase.session.language)
                .first(where: { $0.output != nil }) {
                codebase.openOutputs = [first.title]
            }
            try? await Task.sleep(for: .milliseconds(400))
        } else if !["codebase-reading", "codebase-search", "codebase-goto", "codebase-readme", "codebase-usages", "codebase-definition",
                     "codebase-changes", "codebase-diff"].contains(screen) {
            practice.run()
            for _ in 0..<1200 where practice.runs == 0 || practice.isRunningCode { try? await Task.sleep(for: .milliseconds(250)) }
        }
        if withAI, let reply = codebase.session.chat.last?.reply.text,
           let cited = CodebaseCitation.find(in: reply, files: Array(codebase.session.project.files.keys)).last(where: { $0.first != nil }) {
            // The reply's last cited lines, opened as a click on the citation opens them.
            practice.openAssistantCitation(cited)
            try? await Task.sleep(for: .milliseconds(400))
        }
        if screen == "codebase-context" {
            // A failing test's Ask, a file attached with @ and another @ typed: the chips over the field, and the picker open.
            if let note = Self.firstFailure(codebase) { practice.askAboutFailure(note) }
            let paths = codebase.session.project.files.keys.sorted()
            if let file = codebase.context.picks("controller", paths: paths).first { codebase.context.add(file) }
            codebase.prompt += (codebase.prompt.isEmpty ? "" : " ") + "@repo"
            try? await Task.sleep(for: .milliseconds(600))
        }
        if screen == "codebase-reading", let first = codebase.questionIDs.first {
            // The questions rather than the brief, the first answer typed and not submitted, the second card open: the banner, the cards
            // and Submit's footer in one picture.
            codebase.chooseTab(.questions)
            codebase.setDraft(first, "Typed here, not submitted yet.")
            if codebase.questionIDs.count > 1 { codebase.openCard(codebase.questionIDs[1]) }
            try? await Task.sleep(for: .milliseconds(300))
        }
        if screen == "codebase-search" {
            // The Search view with a word typed, and its first hit opened in the editor.
            practice.showProjectSearch()
            practice.finder.query = "overlap"
            await practice.searchProject()
            if let file = practice.finder.results.files.first, let match = file.matches.first {
                practice.finder.opened = "\(file.path):\(match.line)"
                practice.openMatch(file.path, match)
            }
            try? await Task.sleep(for: .milliseconds(600))
        }
        if screen == "codebase-readme" {
            // The README on screen, read as formatted text as the room opens it.
            practice.showFile(codebase.files.entry)
            try? await Task.sleep(for: .milliseconds(800))
        }
        if screen == "codebase-goto" {
            // Go to file with a few letters typed.
            practice.showQuickOpen()
            practice.finder.quickQuery = "appser"
            try? await Task.sleep(for: .milliseconds(600))
        }
        if screen == "codebase-usages" || screen == "codebase-definition" {
            // Find usages of the time range's `overlaps`, with the count lines over the file's methods; or Go to definition from the
            // booking service's overlap check to the query it calls. Both go through the editor's page as F12 and Shift+F12 do.
            let files = codebase.session.project.files
            let usages = screen == "codebase-usages"
            guard let place = usages ? firstName(in: files, pathHas: ["time_range", "timerange", "time-range"], pattern: #"\b(overlaps)\("#)
                    : firstName(in: files, pathHas: ["services/appointments", "service/appointmentservice"], pattern: #"\.(\w*[oO]verlaps)\("#)
            else { return false }
            practice.showFile(place.path)
            practice.editor.selectMatch(path: place.path, line: place.line, column: place.column, length: 0)
            try? await Task.sleep(for: .milliseconds(600))
            if usages {
                practice.editor.findUsages()
                for _ in 0..<40 where practice.finder.usagesOf == nil { try? await Task.sleep(for: .milliseconds(100)) }
            } else {
                practice.editor.goToDefinition()
                for _ in 0..<40 where codebase.files.activeFile == place.path { try? await Task.sleep(for: .milliseconds(100)) }
            }
            try? await Task.sleep(for: .milliseconds(900))
        }
        if screen == "codebase-changes" || screen == "codebase-diff" {
            let changed = makeTourChanges(practice, codebase)
            if screen == "codebase-diff" {
                practice.showChanges()
                practice.openDiff(changed)
            }
            try? await Task.sleep(for: .milliseconds(800))
        }
        if screen == "codebase-help" || screen == "codebase-help-on" {
            // Ask Sam is offered once the teacher's notes are read, from the files host.
            for _ in 0..<200 where codebase.helpRound == nil { try? await Task.sleep(for: .milliseconds(100)) }
            app.askForHelp(practice)
            guard app.helpStart != nil else { return false }
        }
        if screen == "codebase-help-on" {
            guard let sheet = app.helpStart else { return false }
            app.factories.sessionServices = { app, setup in
                SessionServices(
                    models: .provided(DemoFailures.models(for: setup.problem, language: setup.language, learn: setup.isLearn, board: setup.board, walkthrough: setup.walks)),
                    runner: app.runner, store: app.store, baseEngineSettings: DemoInterview.engineSettings,
                    modelCheck: DemoFailures.modelCheck, modelSwitch: DemoFailures.modelSwitch(for: setup.problem, language: setup.language, board: setup.board))
            }
            sheet.mode = .text
            Task { await sheet.start() }
            for _ in 0..<600 where practice.codebaseHelp == nil {
                try? await Task.sleep(for: .milliseconds(100))
                if case .ready = sheet.stage { Task { await sheet.startAnyway() } }
            }
            guard let help = practice.codebaseHelp else { return false }
            for _ in 0..<300 where help.lines.isEmpty { try? await Task.sleep(for: .milliseconds(100)) }
            help.draft = "I can't see why the cell keeps its old value."
            help.send()
            for _ in 0..<300 where help.lines.count < 3 { try? await Task.sleep(for: .milliseconds(100)) }
            try? await Task.sleep(for: .milliseconds(1500))
        }
        Log.notice("Tour: \(screen):\(id): run \(practice.runs), \(codebase.session.chat.count) turns")
        return true
    }

    /// The last run's first failing test, as its Ask attaches it: an app task's from the framework's report, a project's from the output's rows.
    @MainActor private static func firstFailure(_ codebase: CodebaseRoom) -> CodebaseFailureNote? {
        guard let run = codebase.session.lastRun else { return nil }
        if let report = run.report {
            return CodebaseAppRun.output(report, tests: run.dossier.tests.filter(\.visible), language: codebase.session.language)
                .first { $0.kind == .failed }.map(CodebaseFailureNote.init)
        }
        return CodebaseRoom.rows(of: run, question: codebase.question, language: codebase.session.language)
            .lazy.flatMap(CodebaseOutput.failing).first.map(CodebaseRoom.failureNote)
    }

    /// The print the output stops add to the clinic app, in each framework: the file, the line it goes after, and the line.
    static func printEdit(_ language: CodeLanguage) -> (file: String, after: String, line: String)? {
        switch language {
        case .python:
            ("clinic/queries/appointments.py", "\"\"\"The doctor's visits that aren't cancelled and share some time with [start, end).\"\"\"\n",
             "    print(f\"doctor_overlaps(doctor={doctor_id}, start={start}, end={end})\")\n")
        case .javascript:
            ("src/repositories/appointments.js", "  async doctorOverlaps(doctorId, start, end) {\n",
             "    console.log('doctorOverlaps', { doctorId, start, end });\n")
        case .java:
            ("src/main/java/com/example/clinic/service/AppointmentService.java", "        Doctor doctor = doctorService.find(request.doctorId());\n",
             "        System.out.println(\"book: doctor \" + doctor.getId() + \" at \" + request.startsAt());\n")
        default:
            nil
        }
    }

    /// `codebase-interview:<id>`: a Codebase Interview in Inherited project, on the demo's scripted models and assistant (nothing calls a
    /// provider), after one exchange, drawn as a voice interview would be (the session stays text: no microphone, no audio). The
    /// interviewer's notes are read from the files host, as help's are.
    /// The first match of `pattern`'s group in the first file (path order) whose path, lowercased, has one of `pathHas`: where a stop
    /// puts the editor's cursor.
    static func firstName(in files: [String: String], pathHas: [String], pattern: String) -> CodePlace? {
        guard let regex = try? NSRegularExpression(pattern: pattern) else { return nil }
        for path in files.keys.sorted() where pathHas.contains(where: { path.lowercased().contains($0) }) {
            for (index, line) in CodebaseLookup.lines(of: files[path] ?? "").enumerated() {
                if let match = regex.firstMatch(in: line, range: NSRange(location: 0, length: (line as NSString).length)) {
                    return CodePlace(path: path, line: index + 1, column: match.range(at: 1).location)
                }
            }
        }
        return nil
    }

    private static func openCodebaseInterview(id: String, _ app: AppModel) async -> Bool {
        guard let entry = app.entry(id), entry.isCodebase, entry.codebaseFormats.contains(.inheritedProject) else { return false }
        app.go(.explore)
        app.openQuestion(id)
        let factories = app.factories
        let isApp = entry.topics.first?.hasPrefix("apps/") == true
        app.factories.codebaseAssistant = { _, format in CodebaseDemoAssistant.make(for: format, pacing: .instant, app: isApp) }
        app.factories.sessionServices = { app, setup in
            SessionServices(
                models: .provided(DemoFailures.models(for: setup.problem, language: setup.language, learn: setup.isLearn, board: setup.board, walkthrough: setup.walks)),
                runner: app.runner, store: app.store, baseEngineSettings: DemoInterview.engineSettings,
                modelCheck: DemoFailures.modelCheck, modelSwitch: DemoFailures.modelSwitch(for: setup.problem, language: setup.language, board: setup.board))
        }
        defer { app.factories = factories }
        app.startSession(on: id, kind: .interview)
        guard let setup = app.setup, let sheet = app.codebaseStart else { return false }
        setup.kind = .interview
        sheet.kind = .interview
        sheet.format = .inheritedProject
        sheet.mode = .text
        // Start as the sheet's own button does once Before you start is clear; the scripted models need no key.
        app.startCodebaseInterviewFromSheet(sheet)
        for _ in 0..<600 where app.practice?.codebaseInterview == nil && sheet.failure == nil { try? await Task.sleep(for: .milliseconds(100)) }
        guard let practice = app.practice, let link = practice.codebaseInterview else {
            Log.notice("Tour: codebase-interview:\(id): \(sheet.failure ?? "no room")")
            return false
        }
        for _ in 0..<60 where !practice.editor.isReady { try? await Task.sleep(for: .milliseconds(250)) }
        func said() -> Int { link.lines.filter { $0.speaker == .interviewer }.count }
        for _ in 0..<300 where said() == 0 { try? await Task.sleep(for: .milliseconds(100)) }
        let before = said()
        link.draft = "I'll read the brief, then the file it names."
        link.send()
        for _ in 0..<300 where said() <= before { try? await Task.sleep(for: .milliseconds(100)) }
        link.previewMode = .voice
        try? await Task.sleep(for: .milliseconds(1500))
        Log.notice("Tour: codebase-interview:\(id): \(link.lines.count) lines, \(link.plan?.stepLine ?? "no plan")")
        return true
    }

    /// The room as it looks mid-conversation, with the demo's scripted models (nothing calls a provider): `interview:<id>` a typed interview
    /// after two exchanges, `interview-voice:<id>` the same drawn as a voice interview would be (the session stays text: no microphone, no
    /// audio), `learn:<id>` a Learn session after three, `failure:<id>` an interview paused on the interviewer's model failing.
    private static func openRoom(_ screen: String, id: String, _ app: AppModel) async -> Bool {
        // A system design question has no catalog entry of a coding question's kind: its room starts from its listing.
        let design = screen == "design" || screen == "learn-walkthrough"
        guard design ? app.systemDesign.listing(id)?.hasRooms == true : app.entry(id) != nil else { return false }
        let kind: SessionKind = screen == "learn" || screen == "learn-board" || screen == "learn-code-step" || design ? .learn : .interview
        app.go(.explore)
        app.openQuestion(id)
        // The scripted models in place of the person's keys, for this stop only.
        let factories = app.factories
        app.factories.sessionServices = { app, setup in
            SessionServices(
                models: .provided(DemoFailures.models(for: setup.problem, language: setup.language, learn: setup.isLearn, board: setup.board, walkthrough: setup.walks)),
                runner: app.runner, store: app.store, baseEngineSettings: DemoInterview.engineSettings,
                modelCheck: DemoFailures.modelCheck, modelSwitch: DemoFailures.modelSwitch(for: setup.problem, language: setup.language, board: setup.board))
        }
        defer { app.factories = factories }
        DemoFailures.scenario.withLock { $0 = screen == "failure" ? .failingInterview : .none }
        if design {
            app.startSystemDesignSession(id, kind: kind)
            for _ in 0..<50 where app.setup == nil { try? await Task.sleep(for: .milliseconds(100)) }
        } else {
            app.startSession(on: id, kind: kind)
        }
        guard let setup = app.setup else { return false }
        setup.kind = kind
        setup.mode = .text
        // The Learn and board stops keep the Socratic lesson they show; the walkthroughs have their own.
        setup.teaching = screen == "learn-walkthrough" || screen == "learn-code-step" ? .walkthrough : .socratic
        Task { await setup.start() }
        for _ in 0..<600 where app.interview == nil {
            try? await Task.sleep(for: .milliseconds(100))
            // Warnings (a toolchain still being checked) only wait for Start anyway.
            if case .ready = setup.stage { Task { await setup.startAnyway() } }
        }
        guard let room = app.interview else { return false }
        for _ in 0..<300 where !room.snapshot.problemRevealed { try? await Task.sleep(for: .milliseconds(100)) }
        for _ in 0..<240 where !room.editor.isReady && room.editor.loadProblem == nil { try? await Task.sleep(for: .milliseconds(250)) }
        try? await Task.sleep(for: .milliseconds(1500))
        func lines() -> Int { room.snapshot.transcript.filter { $0.speaker == .interviewer && $0.end != nil }.count }
        func say(_ text: String) async {
            let before = lines()
            room.draft = text
            room.send()
            for _ in 0..<600 where lines() <= before && room.isLive && room.talkerFailure == nil { try? await Task.sleep(for: .milliseconds(100)) }
        }
        switch screen {
        case "interview", "interview-voice":
            await say("Can the array have duplicates?")
            await say("I'd keep a map from each value to its index and look up the complement in one pass.")
            if screen == "interview-voice" { room.previewMode = .voice }
        case "learn", "learn-board":
            await say("It wants two numbers that add up to the target.")
            await say("I'd try every pair of numbers and check their sum.")
            await say("That's n squared pairs, and I keep looking at the same numbers.")
            // The code and the board in one panel, the board above the code: what the layout setting stacked draws.
            if screen == "learn-board" { EditorPanelCommands.setLayout(.stacked) }
        case "learn-walkthrough":
            await DemoLearnTour.walkThrough(room)
        case "learn-code-step":
            await DemoLearnTour.walkToCode(room)
        case "design":
            await say("It wants a short link for any long address.")
            await say("I'd store each link under a short code in a key value store.")
            await say("Most of the traffic is people opening links, so reads dominate.")
        default:
            await say("Can the input be empty?")
            for _ in 0..<200 where room.thinkerFailure == nil { try? await Task.sleep(for: .milliseconds(100)) }
            room.draft = "I'd keep a running best and extend it in one pass."
            room.send()
            for _ in 0..<200 where room.talkerFailure == nil { try? await Task.sleep(for: .milliseconds(100)) }
        }
        try? await Task.sleep(for: .milliseconds(2500))
        Log.notice("Tour: \(screen):\(id): \(room.snapshot.transcript.count) lines, phase \(room.snapshot.phase)")
        return true
    }

    /// After a stop: a start sheet closed and a practice room left without saving, so the next stop opens on the library.
    private static func leaveRoom(_ app: AppModel) async {
        DemoFailures.scenario.withLock { $0 = .none }
        leaveShare(app)
        await SampleAccount.dismiss(app)
        await leaveAssessment(app)
        // The layout a stop chose is put back, so the next room opens as it would for a new person.
        UserDefaults.standard.removeObject(forKey: EditorPanelDefaults.layoutKey)
        if app.helpStart != nil {
            await app.closeHelpStart()
            try? await Task.sleep(for: .milliseconds(600))
        }
        if let room = app.interview {
            room.isLeaving = true
            // Discarded, not just cancelled: a cancelled interview is saved, and the tour's History would list every room it opened.
            await room.session.discard()
            room.close()
            app.clearInterview()
            try? await Task.sleep(for: .milliseconds(600))
        }
        if app.setup != nil {
            app.closeStartSheet()
            try? await Task.sleep(for: .milliseconds(600))
        }
        if let practice = app.practice {
            if practice.codebaseHelp != nil { await app.turnOffCodebaseHelp(practice) }
            // A Codebase Interview's own session saves nothing (the room keeps the record), and ends with the room.
            if let link = practice.codebaseInterview { await link.interview.cancel() }
            practice.close()
            app.clearPractice()
            try? await Task.sleep(for: .milliseconds(600))
        }
    }

    /// Until the window's accessibility tree has held still for three looks and no web page in it is still loading.
    private static func settle(_ window: NSWindow?) async {
        try? await Task.sleep(for: .milliseconds(500))
        guard let window else { return }
        var last = ClickWindow.elements(of: window).compactMap(\.line)
        var still = 0
        for _ in 0..<80 {
            try? await Task.sleep(for: .milliseconds(200))
            let loading = (window.contentView?.superview).map(webViews(in:))?.contains { $0.isLoading } ?? false
            let now = ClickWindow.elements(of: window).compactMap(\.line)
            still = now == last && !loading ? still + 1 : 0
            last = now
            if still >= 3 { break }
        }
        try? await Task.sleep(for: .milliseconds(300))
    }

    private static func webViews(in view: NSView) -> [WKWebView] {
        (view as? WKWebView).map { [$0] } ?? view.subviews.flatMap(webViews(in:))
    }
}
