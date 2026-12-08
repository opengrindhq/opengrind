import OpenGrindData
import OpenGrindSession
import SwiftUI

extension AppModel {
    /// The first launch after the update: the old progress files go into a new user.db off the main thread, then user.db is
    /// attached as if it had opened at launch. The window shows `ImportingView` meanwhile, for at least a moment so it doesn't flash.
    func bringInOldProgress() async {
        let paths = paths, guardState = launchGuard
        let started = ContinuousClock.now
        let (user, notes) = await Task.detached(priority: .userInitiated) {
            StartUp.openUser(paths: paths, launchGuard: guardState, importing: true)
        }.value
        attach(user, notes: notes)
        let shown = ContinuousClock.now - started
        if shown < .milliseconds(700) { try? await Task.sleep(for: .milliseconds(700) - shown) }
        withAnimation(.easeOut(duration: 0.3)) { isImportingProgress = false }
    }

    private func attach(_ user: UserStore, notes: [String]) {
        userStore = user
        progressStore = UserProgressStore(user: user)
        questionFlagStore = UserFlagStore(user: user)
        let saved = progressStore?.load() ?? LocalProgress()
        lastSavedProgress = saved
        progress = saved
        let flags = questionFlagStore?.load() ?? []
        questionFlags = flags
        userNotice = user.noticeText(extra: notes)
        rooms = RoomsModel(source: { [weak self] in self?.repo }, store: UserRoomsStorage(user: user))
        rooms.reload()
        rooms.changed = { [weak self] in self?.statusRevision += 1 }
        statusRevision += 1
    }
}

/// Shown once, on the first launch after the update, while the old progress files move into one file.
struct ImportingView: View {
    var body: some View {
        LoadingOrb(status: "Bringing in your progress…",
                   detail: "Your marks, lists and past sessions are moving into one file. This happens once; the old files stay where they are.",
                   delay: 0)
            .frame(maxWidth: 460)
            .frame(maxWidth: .infinity, maxHeight: .infinity)
    }
}
