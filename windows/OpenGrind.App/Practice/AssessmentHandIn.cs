namespace OpenGrind.App;

/// What an online assessment's hand-in needs of the room a part is in (`PracticeModel`): whether it has finished, its run, its judging of every
/// test, and its Finish.
public interface IAssessmentHandingIn
{
    /// The attempt has ended, and `SavedSessionID` is what it saved.
    bool IsFinished { get; }
    string? SavedSessionID { get; }
    /// A Run or Submit is going.
    bool IsRunningCode { get; }
    /// The hand-in judges every test itself: a coding room still on screen. A Build or Codebase room judges its own way at Finish.
    bool JudgesOnHandIn { get; }
    /// Waits for the run going now, if any.
    Task WaitForRun();
    /// Every test, hidden ones included, judged on the code as it is now, and kept as a run.
    Task JudgeEveryTest();
    /// Ends the attempt and saves it. Idempotent.
    Task<string?> Finish();
}

public static class AssessmentHandInExtensions
{
    extension(IAssessmentHandingIn room)
    {
        /// An online assessment's part 1 handed in, by Submit part 1 or its clock at 0:00: every test judged, as Run judges them, then the
        /// attempt saved as Finish saves it. A run already going is its judging. Idempotent.
        public async Task<string?> HandInAssessmentPart()
        {
            if (room.IsFinished) return room.SavedSessionID;
            // A run going when the clock ends is waited for; then every test is judged on the code as it is now.
            await room.WaitForRun();
            if (room.IsFinished) return room.SavedSessionID;
            if (!room.IsRunningCode && room.JudgesOnHandIn) await room.JudgeEveryTest();
            return await room.Finish();
        }
    }
}
