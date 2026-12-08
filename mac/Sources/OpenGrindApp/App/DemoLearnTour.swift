import AppKit
import Foundation
import OpenGrindCore
import OpenGrindSession

/// Learn in the tour, with the demo's scripted mentor and summary: the setup
/// with Learn chosen, the room as Learn draws it (the stage track, the mentor panel with and
/// without the timer, the strip and the collapsed chip), the mentor ending the session, the
/// summary, History's filter on Learn with its LEARN row, the summary opened there, the
/// library's marks, and "Practise this" straight into practice. `--learn-tour` plays only this;
/// the main tour plays it after practice. Nothing calls a provider.
@MainActor
enum DemoLearnTour {
    /// Set while the tour opens its own room, so `AppModel.enterRoom` doesn't start the main
    /// autoplay over it.
    static var isRunning = false

    static func run(_ app: AppModel, snap: (String) async -> Void) async {
        isRunning = true
        defer { isRunning = false }
        let kindBefore = app.settings.interview.kind
        let timerBefore = UserDefaults.standard.object(forKey: RoomDefaults.learnTimerKey)
        UserDefaults.standard.set(false, forKey: RoomDefaults.learnTimerKey)

        app.section = .explore
        app.selectedProblemID = app.visibleProblems.first?.id
        await pause(1.5)
        guard let setup = app.setup else { return Log.error("Autoplay: no setup for Learn") }
        setup.kind = .learn
        // This tour shows a Socratic lesson: the walkthrough has its own stops.
        setup.teaching = .socratic
        setup.mode = .text
        step("setup: Learn chosen for \(setup.entry.id)")
        await pause(1.5)
        await snap("setup-learn")
        Task { await setup.start() }
        guard await waitFor("the Learn room", timeout: 20, { app.interview?.isLearn == true }), let room = app.interview else { return }
        guard await waitFor("the problem", { room.snapshot.problemRevealed }) else { return }
        await pause(2.5)
        await snap("learn-room")

        func mentorLines() -> Int { room.snapshot.transcript.filter { $0.speaker == .interviewer && $0.end != nil }.count }
        func say(_ text: String) async {
            let before = mentorLines()
            room.draft = text
            room.send()
            step("sent “\(text)”")
            _ = await waitFor("the mentor's reply") { mentorLines() > before || !room.isLive }
        }
        await say("It wants the most I can make from one buy and one later sell.")
        await say("I'd try every pair of days and keep the best difference.")
        await say("That's n squared pairs, and I keep looking at the same earlier days.")
        await pause(1.5)
        room.showsLearnTimer = true
        step("timer shown: \(room.clockText ?? "none")")
        await pause(1.5)
        await snap("learn-room-idea-timer")
        room.showsLearnTimer = false
        await say("Oh, I only need the cheapest day so far!")
        let reference = room.setup.problem.solutionLadder.first(where: \.optimal)?.referencePython
        if room.setup.language == .python, let reference { await room.editor.setCode(reference) }
        await pause(1)
        room.runCode()
        _ = await waitFor("the run", timeout: 60) { room.snapshot.latestRun != nil && !room.isRunningCode }
        step("run: \(room.runSummary?.headline ?? "no result"); stage \(LearnStage(room.snapshot.phase).title)")
        await pause(1.5)
        await snap("learn-room-code")

        let widthBefore = UserDefaults.standard.object(forKey: RoomDefaults.interviewerWidthKey)
        UserDefaults.standard.set(Double(RoomColumnLayout.stripWidth), forKey: RoomDefaults.interviewerWidthKey)
        await pause(1)
        await snap("learn-room-strip")
        if let widthBefore { UserDefaults.standard.set(widthBefore, forKey: RoomDefaults.interviewerWidthKey) }
        else { UserDefaults.standard.removeObject(forKey: RoomDefaults.interviewerWidthKey) }
        UserDefaults.standard.set(false, forKey: RoomDefaults.showInterviewerKey)
        await pause(1)
        await snap("learn-room-collapsed")
        UserDefaults.standard.set(true, forKey: RoomDefaults.showInterviewerKey)
        await pause(0.5)
        room.isConfirmingEnd = true
        await snap("learn-end-confirmation")
        room.isConfirmingEnd = false

        var turn = 0
        while room.isLive, turn < 8 {
            turn += 1
            await say(turn == 1 ? "I think that's done, it passes." : "Okay.")
            await pause(1)
        }
        step("Learn session over")
        // The summary follows Settings → Interview, which asks by default, as for a report.
        if await waitFor("the end screen", timeout: 60, { room.isAskingForReport || room.result?.summary != nil }), room.isAskingForReport {
            await snap("learn-summary-choice")
            await room.chooseWriteReport()
        }
        guard await waitFor("the summary", timeout: 60, { room.reportDocument?.summary != nil }) else { return }
        await pause(2)
        await snap("learn-summary")
        await DemoAutoplay.scrollFront(to: 700)
        await snap("learn-summary-lower")
        await DemoAutoplay.flipAppearance(app, editor: nil, name: "learn-summary")

        app.leaveRoom()
        _ = await waitFor("History", timeout: 10) { app.section == .history && !app.historyPath.isEmpty }
        await pause(2.5)
        await snap("history-learn-summary")
        app.historyPath = []
        // History keeps its filter with its place: a page made afresh with Learn chosen.
        app.go(.home)
        app.navigate(to: LibraryPlace(section: .history, memo: ["filter": HistoryFilter.learn.rawValue]))
        await pause(2)
        await snap("history-learn-filter")
        app.go(.history)
        await pause(1.5)
        await snap("history-all-kinds")

        app.section = .explore
        app.selectedProblemID = app.visibleProblems.first?.id
        await pause(2)
        await snap("library-learned-marks")

        // "Practise this" from the summary in History: straight into practice, from the starter.
        if let id = app.history.first(where: \.isLearn)?.id {
            app.openReport(id)
            await pause(2)
            app.practiseNow(problemID: app.history.first(where: \.isLearn)!.problem.id, language: setup.language)
            if await waitFor("practice from Learn", timeout: 15, { app.practice != nil }) {
                await pause(2)
                await snap("learn-practise-this")
                app.practice?.close()
                app.clearPractice()
                await pause(1)
            }
        }

        if let timerBefore { UserDefaults.standard.set(timerBefore, forKey: RoomDefaults.learnTimerKey) }
        else { UserDefaults.standard.removeObject(forKey: RoomDefaults.learnTimerKey) }
        app.settings.interview.kind = kindBefore
        step("Learn tour finished")
    }

    /// A walkthrough in the type-and-read mode, a few steps in: Go on after the opening and after each stretch, and one question
    /// typed on the way. The room then shows the step list on the third step, waiting for Go on.
    static func walkThrough(_ room: InterviewModel) async {
        func lines() -> Int { room.snapshot.transcript.filter { $0.speaker == .interviewer && $0.end != nil }.count }
        func next(_ act: () -> Void) async {
            _ = await waitFor("Go on", timeout: 30) { room.canGoOn || !room.isLive }
            let before = lines()
            act()
            _ = await waitFor("the teacher's next stretch", timeout: 60) { lines() > before || !room.isLive }
        }
        await next { room.goOn() }
        await next { room.goOn() }
        await next {
            room.draft = "Why not a plain database for this?"
            room.submitReply()
        }
        await next { room.submitReply() }
        _ = await waitFor("Go on", timeout: 30) { room.canGoOn || !room.isLive }
        step("walkthrough: step \(room.lesson?.current.map { $0 + 1 } ?? 0) of \(room.lesson?.titles.count ?? 0)")
    }

    /// A DSA or SQL walkthrough in the type-and-read mode, led with Go on to its code step: the room then shows the solution in
    /// the editor, read only, with Your turn in the dock.
    static func walkToCode(_ room: InterviewModel) async {
        for _ in 0..<12 where room.solutionShown == nil && room.isLive {
            _ = await waitFor("Go on", timeout: 30) { room.canGoOn || room.solutionShown != nil || !room.isLive }
            if room.solutionShown != nil { break }
            room.goOn()
            await pause(0.3)
        }
        _ = await waitFor("the solution on screen", timeout: 30) { room.solutionShown != nil || !room.isLive }
        _ = await waitFor("the code step's stretch", timeout: 60) { room.canGoOn || !room.isLive }
        step("walkthrough: the code step, step \(room.lesson?.current.map { $0 + 1 } ?? 0) of \(room.lesson?.titles.count ?? 0)")
    }

    private static func step(_ message: String) { Log.notice("Autoplay: \(message)") }
    private static func pause(_ seconds: Double) async { try? await Task.sleep(for: .seconds(seconds)) }

    private static func waitFor(_ what: String, timeout: Double = 30, _ condition: () -> Bool) async -> Bool {
        let deadline = Date().addingTimeInterval(timeout)
        while !condition() {
            if Date() > deadline {
                Log.error("Autoplay: timed out waiting for \(what)")
                return false
            }
            await pause(0.1)
        }
        return true
    }
}

/// The demo's walkthrough teacher on a system design question: it opens as a tutor, then takes the lesson's first steps a
/// stretch at a time, each opened with its step tag and drawn from the question's own figures. It is scripted, so it answers
/// a question with a stock line and carries on. Nothing names a question, so it runs on any.
extension DemoInterview {
    static func designWalkthroughScript(_ cues: DemoCues) -> [String] {
        [
            "Hi, I'm Sam. This is a demo with scripted replies, so I won't really follow what you say. I'll walk you through "
                + "this design one step at a time, and you can stop me whenever you like. The question is on your screen.",
            LessonOutline.tag(1) + " " + cues.tag(cues.note("reads and writes")) + "First, what it has to do. There are two jobs: "
                + "make something new, and look it up again later. The second happens far more often, so it shapes everything.",
            LessonOutline.tag(2) + " " + cues.tag(cues.show(0)) + "Here's the simplest thing that works: one service in front of "
                + "one store. " + cues.tag(cues.line("point")) + "Every request goes through here, so this is where load lands first.",
            "Good question. Scripted answer: a plain database would work at first, and we'll see where it stops being enough. "
                + "Let's carry on.",
            LessonOutline.tag(3) + " " + cues.tag(cues.show(1), cues.line("highlight")) + "Now follow one read through it. "
                + "It asks the store every time, even for the same thing, and that is the part to fix.",
            LessonOutline.tag(4) + " " + cues.tag(cues.show(2)) + "A few items take most of the reads. A cache in front keeps "
                + "them close, so most reads never reach the store.",
            LessonOutline.tag(5) + " " + cues.tag(cues.show(3), cues.line("add"), cues.line("arrow")) + "Two servers can make "
                + "the same new key at the same moment. Handing out ranges of keys from one place stops that.",
            "[END] That's as far as the demo goes. Your summary is on its way.",
        ]
    }
}

/// The demo's walkthrough teacher on a DSA or SQL question: each step of the outline in one stretch, opened with its tag; at
/// the code step it points at the solution on screen and offers Your turn. Its words come from the outline, so it runs on any.
extension DemoInterview {
    static func codingWalkthroughScript(_ outline: LessonOutline) -> [String] {
        let steps = outline.steps.enumerated().map { i, step in
            let tag = LessonOutline.tag(i + 1) + " "
            if step.isCode {
                return tag + "Here's the solution, on your screen now and read only. Each part of it carries one idea from the "
                    + "steps before. When you'd like to write it yourself, press Your turn."
            }
            if step.isRecap {
                return tag + "To sum up: the slow way showed what to avoid, and one insight did the work. Anything you'd like to go "
                    + "over again?"
            }
            return tag + step.title + ". " + (step.goal.isEmpty ? step.ask : step.goal)
        }
        return ["Hi, I'm Sam. This is a demo with scripted replies, so I won't really follow what you say. I'll walk you "
                + "through this one a step at a time, and you can stop me whenever you like. The problem is on your screen."]
            + steps
            + ["It's yours now: the starter code is back and Run is on. I'll stay out of the way.",
               "[END] That's as far as the demo goes. Your summary is on its way."]
    }
}

extension InterviewSetup {
    /// A lesson in the walkthrough style on a question that has its prompts: the demo's teacher for it is a walkthrough script.
    var walks: Bool { kind == .learn && teaching == .walkthrough && PromptName.walks(engineConfig) }
}
