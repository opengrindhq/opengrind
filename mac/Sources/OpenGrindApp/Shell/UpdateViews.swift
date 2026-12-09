import AppKit
import OpenGrindData
import OpenGrindSession
import SwiftUI

extension AppModel {
    /// Explore's model, made the first time Explore or Home asks for it and kept for the launch.
    func exploreScreenModel() -> ExploreModel {
        if let exploreModel { return exploreModel }
        // A launch on a data folder of its own (a test, a tour) keeps its choices to itself.
        let made = ExploreModel(app: self, subjectMemory: .forData(at: paths.root))
        exploreModel = made
        return made
    }

    /// Reads what the signed pointer says about this version. Only from this Mac's files: no network.
    /// A development build never shows the banner or the required screen: its version is a commit, which no pointer can
    /// compare.
    func refreshUpdateStatus() {
        updateStatus = Self.isDevelopmentBuild() ? .current : syncClient?.updateStatus() ?? .current
        if !Self.isDevelopmentBuild() {
            switch updateStatus {
            case .available(let latest, _): updater.pointerChanged(newer: latest)
            case .required(let minimum, _): updater.pointerChanged(newer: minimum)
            case .current: updater.pointerChanged(newer: nil)
            }
        }
    }

    /// The key `scripts/build-app.sh` sets in a build that is not from a release tag.
    nonisolated static let developmentBuildKey = "OpenGrindDevelopmentBuild"

    /// A development build is one the build script marked, or one with no bundle version at all (`swift run`). Anything
    /// else is a release, whatever its version looks like, so a release can never be read as a development build and miss
    /// an update it must take.
    nonisolated static func isDevelopmentBuild(info: [String: Any]? = Bundle.main.infoDictionary) -> Bool {
        guard let info, info["CFBundleShortVersionString"] is String else { return true }
        return info[developmentBuildKey] as? Bool == true
    }

    /// Nothing the person does is saved: user.db was written by a newer version, or couldn't be opened for writing.
    var progressIsReadOnly: Bool { userStore.map { !$0.canWrite } ?? false }

    /// Why nothing saves, in the words of the progress notices: a newer version wrote the file, it couldn't be opened, or
    /// there isn't room to change it.
    var readOnlyReason: String {
        guard let store = userStore else { return "Your progress file isn't open, so nothing you do here saves." }
        if let first = store.notices.first { return UserNoticeText.text(first) }
        return store.mode == .unavailable
            ? "Your progress file couldn't be opened, so nothing saves until the next launch."
            : "Nothing you do here saves right now."
    }

    /// Whether the required-update screen takes the window: never in the middle of a session.
    var showsRequiredUpdate: Bool {
        guard case .required = updateStatus else { return false }
        return interview == nil && practice == nil && systemDesignPractice == nil
    }
}

/// The quiet line at the top of the library when a newer version is out. "Later" hides it until
/// the next launch. Rooms never show it.
struct UpdateBanner: View {
    @Bindable var app: AppModel
    @State private var showsNotes = false

    var body: some View {
        if case .available(let latest, let notes) = app.updateStatus, !app.updateBannerDismissed {
            NoticeBar(tone: .quiet, text: "OpenGrind \(latest) is out.\(app.updater.canUpdate ? "" : " Updates install themselves from the first release on.")") {
                if let notes, !notes.isEmpty {
                    Button("What's new") { showsNotes = true }
                        .buttonStyle(.opengrind(.secondary, .small))
                        .popover(isPresented: $showsNotes, arrowEdge: .bottom) {
                            Text(notes)
                                .font(.ui(12.5))
                                .foregroundStyle(Palette.label)
                                .frame(width: 320, alignment: .leading)
                                .padding(16)
                        }
                }
                if app.updater.canUpdate {
                    Button("Update") { app.updater.checkNow() }
                        .buttonStyle(.opengrind(.primary, .small))
                }
                Button("Later") { withAnimation(.easeOut(duration: 0.2)) { app.updateBannerDismissed = true } }
                    .buttonStyle(.opengrind(.ghost, .small))
            }
            .transition(.move(edge: .top).combined(with: .opacity))
        }
    }
}

/// The one blocking screen: this version is older than the oldest the questions can be read
/// with. Progress stays on the Mac and the update keeps it.
struct RequiredUpdateView: View {
    @Bindable var app: AppModel

    var body: some View {
        BlockCard(eyebrow: "OpenGrind", title: "Update required") {
            Text("This version is too old to read the current questions. Your progress is safe on this Mac, and the update keeps all of it.")
                .blockText()
            FactSheet(rows: [("You have", StartUp.appVersion), ("Oldest that still works", minimum)])
            if case .required(_, let notes?) = app.updateStatus, !notes.isEmpty {
                Text(notes).blockText(small: true)
            }
        } actions: {
            Button("Update now") { app.updater.checkNow() }
                .buttonStyle(.opengrind(.primary, .medium))
                .disabled(!app.updater.canUpdate)
            Button("Quit") { NSApp.terminate(nil) }
                .buttonStyle(.opengrind(.secondary, .medium))
        } footnote: {
            if !app.updater.canUpdate {
                Text("Updates install themselves from the first release on. Until then, download the new version.")
            }
        }
    }

    private var minimum: String {
        if case .required(let minimum, _) = app.updateStatus { return minimum }
        return ""
    }
}

/// A card alone in the window, for the screens that stand in for the app: an update that is
/// required, a launch that keeps failing.
struct BlockCard<Content: View, Actions: View, Footnote: View>: View {
    let eyebrow: String
    let title: String
    @ViewBuilder var content: Content
    @ViewBuilder var actions: Actions
    @ViewBuilder var footnote: Footnote

    var body: some View {
        VStack(alignment: .leading, spacing: 14) {
            BrandMark(size: 26)
            SectionLabel(eyebrow)
            Text(title)
                .font(.ui(24, .semibold))
                .tracking(-0.5)
                .foregroundStyle(Palette.label)
            content
            HStack(spacing: 8) { actions }
                .padding(.top, 4)
            footnote
                .font(.ui(11.5))
                .foregroundStyle(Palette.label3)
                .fixedSize(horizontal: false, vertical: true)
        }
        .padding(.horizontal, 32)
        .padding(.vertical, 30)
        .frame(width: 520, alignment: .leading)
        .background(Palette.panel, in: RoundedRectangle(cornerRadius: 14, style: .continuous))
        .overlay(RoundedRectangle(cornerRadius: 14, style: .continuous).strokeBorder(Palette.line, lineWidth: 1))
        .shadow(color: Palette.panelShadow, radius: 20, y: 8)
        .frame(maxWidth: .infinity, maxHeight: .infinity)
        // Nothing is drawn in the window's top row here: all of it is the title bar. In front of the base, behind the card.
        .background(alignment: .top) { Color.clear.titleBarRow() }
        .background(Palette.base)
    }
}

/// Label and value pairs on a sunken well, values in mono.
struct FactSheet: View {
    let rows: [(String, String)]

    var body: some View {
        Grid(alignment: .leading, horizontalSpacing: 14, verticalSpacing: 5) {
            ForEach(rows.indices, id: \.self) { index in
                GridRow {
                    Text(rows[index].0).foregroundStyle(Palette.label3)
                    Text(rows[index].1).font(.mono(12.5)).foregroundStyle(Palette.label).textSelection(.enabled)
                }
            }
        }
        .font(.ui(12.5))
        .padding(.horizontal, 12)
        .padding(.vertical, 10)
        .frame(maxWidth: .infinity, alignment: .leading)
        .background(Palette.sunken, in: RoundedRectangle(cornerRadius: 8, style: .continuous))
        .overlay(RoundedRectangle(cornerRadius: 8, style: .continuous).strokeBorder(Palette.line, lineWidth: 1))
    }
}

extension Text {
    func blockText(small: Bool = false) -> some View {
        font(.ui(small ? 12 : 13.5))
            .foregroundStyle(small ? Palette.label3 : Palette.label2)
            .fixedSize(horizontal: false, vertical: true)
    }
}
