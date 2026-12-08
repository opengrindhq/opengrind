import Foundation

/// What an online assessment's hand-in needs of the room a part is in (`PracticeModel`): whether it has finished, its run, its judging of
/// every test, and its Finish.
@MainActor
protocol AssessmentHandingIn: AnyObject {
    /// The attempt has ended, and `savedSessionID` is what it saved.
    var isFinished: Bool { get }
    var savedSessionID: String? { get }
    /// A Run or Submit is going.
    var isRunningCode: Bool { get }
    /// The hand-in judges every test itself: a coding room still on screen. A Build or Codebase room judges its own way at Finish.
    var judgesOnHandIn: Bool { get }
    /// Waits for the run going now, if any.
    func waitForRun() async
    /// Every test, hidden ones included, judged on the code as it is now, and kept as a run.
    func judgeEveryTest() async
    /// Ends the attempt and saves it. Idempotent.
    func finish() async -> String?
}

extension AssessmentHandingIn {
    /// An online assessment's part 1 handed in, by Submit part 1 or its clock at 0:00: every test judged, as Run judges them, then
    /// the attempt saved as Finish saves it. A run already going is its judging. Idempotent.
    @discardableResult
    func handInAssessmentPart() async -> String? {
        guard !isFinished else { return savedSessionID }
        // A run going when the clock ends is waited for; then every test is judged on the code as it is now.
        await waitForRun()
        guard !isFinished else { return savedSessionID }
        if !isRunningCode, judgesOnHandIn { await judgeEveryTest() }
        return await finish()
    }
}
