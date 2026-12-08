import AppKit
import OpenGrindSession
import SwiftUI

/// On the start sheet, signed out with nothing set up: the plan's sign-in, or a Claude key pasted here. Sign-in opens over the sheet
/// and comes back to it; a key saved here switches Learn and Interview to it, and Start can go.
struct PlanOrKeyStartChoice: View {
    let app: AppModel

    var body: some View {
        VStack(alignment: .leading, spacing: 10) {
            HStack(spacing: 10) {
                Image(systemName: "sparkles")
                    .font(.ui(12, .semibold))
                    .foregroundStyle(Palette.accentText)
                Text("Use the OpenGrind plan")
                    .font(.ui(13, .medium))
                    .foregroundStyle(Palette.label)
                Spacer(minLength: 8)
                Button("Sign in") { app.requestSignIn(nil) }
                    .buttonStyle(.opengrind(.primary, .small))
                    .fixedSize()
            }
            HStack(spacing: 10) {
                Rectangle().fill(Palette.line).frame(height: 1)
                Text("OR")
                    .font(.ui(10, .semibold))
                    .tracking(0.6)
                    .foregroundStyle(Palette.label3)
                Rectangle().fill(Palette.line).frame(height: 1)
            }
            APIKeyEntry(controller: app.claudeKey) { app.choosePlan(false) }
        }
        .padding(14)
        .frame(maxWidth: .infinity, alignment: .leading)
        .background(Palette.raised, in: RoundedRectangle(cornerRadius: 12, style: .continuous))
        .overlay(RoundedRectangle(cornerRadius: 12, style: .continuous).strokeBorder(Palette.line, lineWidth: 1))
    }
}

/// On the start sheet, on the plan with nothing left: "This month's plan is used up. It resets on Jan 8.", with Buy a pack, and Use
/// my own key when a key is saved. It looks again when it appears and when the app comes back to the front, so a pack bought in
/// the browser lets Start go at once.
struct PlanUsedUpStartLine: View {
    let app: AppModel

    private var words: String {
        let plan = app.plan
        let when = plan?.hasMonth == true ? plan?.resetsDate.map { " It resets on \(PlanWords.shortDay($0))." } ?? "" : ""
        return PlanWords.usedUpTitle(plan) + "." + when
    }

    var body: some View {
        HStack(spacing: 10) {
            Image(systemName: "exclamationmark.triangle.fill")
                .font(.ui(11.5))
                .foregroundStyle(Palette.warning)
            Text(words)
                .font(.ui(12.5))
                .foregroundStyle(Palette.label)
                .fixedSize(horizontal: false, vertical: true)
            Spacer(minLength: 8)
            if app.ownKeysCanRun {
                Button("Use my own key") { app.useOwnKey() }
                    .buttonStyle(.plain)
                    .font(.ui(12, .medium))
                    .foregroundStyle(Palette.accentText)
                    .fixedSize()
            }
            Button("Buy a pack") { app.openPlanBuy(.pack) }
                .buttonStyle(.opengrind(.secondary, .small))
                .fixedSize()
        }
        .padding(.horizontal, 14)
        .padding(.vertical, 10)
        .frame(maxWidth: .infinity, alignment: .leading)
        .background(Palette.warningFill, in: RoundedRectangle(cornerRadius: 10, style: .continuous))
        .overlay(RoundedRectangle(cornerRadius: 10, style: .continuous).strokeBorder(Palette.warning.opacity(0.35), lineWidth: 1))
        .task { await app.refreshPlan() }
        .onReceive(NotificationCenter.default.publisher(for: NSApplication.didBecomeActiveNotification)) { _ in
            Task { await app.refreshPlan() }
        }
    }
}
