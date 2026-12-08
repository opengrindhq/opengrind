import OpenGrindSession
import SwiftUI

/// The quiet row under Settings: signed out, a muted "Sign in"; signed in, the monogram and first name, and on the plan a small meter
/// of the use left. A click opens `AccountPopover`.
struct SidebarAccountRow: View {
    @Bindable var app: AppModel
    @State private var hovering = false

    var body: some View {
        let shape = RoundedRectangle(cornerRadius: 8, style: .continuous)
        Button {
            if app.account == nil { app.requestSignIn(nil) } else { app.isAccountPopoverPresented.toggle() }
        } label: {
            HStack(spacing: 10) {
                if let account = app.account {
                    AccountMonogram(account: account, size: 22)
                    Text(AccountWords.firstName(account))
                        .font(.ui(13, .medium))
                        .foregroundStyle(Palette.label)
                        .lineLimit(1)
                    Spacer(minLength: 4)
                    if let glance = app.planGlance {
                        PlanMeter(percentLeft: glance.percentLeft, isLow: glance.isLow)
                    }
                } else {
                    Image(systemName: "person.crop.circle")
                        .font(.ui(16))
                        .foregroundStyle(Palette.label3)
                        .frame(width: 22)
                    Text("Sign in")
                        .font(.ui(13, .medium))
                        .foregroundStyle(hovering ? Palette.label2 : Palette.label3)
                    Spacer(minLength: 4)
                }
            }
            .padding(.horizontal, 8)
            .frame(height: 34)
            .background {
                if app.isAccountPopoverPresented {
                    shape.fill(Palette.fillStrong)
                } else if hovering {
                    shape.fill(Palette.fill)
                }
            }
            .contentShape(shape)
        }
        .buttonStyle(.plain)
        .onHover { hovering = $0 }
        .help(app.account == nil ? "Sign in to OpenGrind" : "Your account and plan")
        .popover(isPresented: Binding(get: { app.isAccountPopoverPresented && app.account != nil },
                                      set: { app.isAccountPopoverPresented = $0 }), arrowEdge: .top) {
            AccountPopover(app: app)
        }
    }
}

/// Who is signed in, the plan's use with its reset day, and the ways to Account and to sign out.
struct AccountPopover: View {
    @Bindable var app: AppModel

    var body: some View {
        VStack(alignment: .leading, spacing: 0) {
            if let account = app.account {
                HStack(spacing: 12) {
                    AccountMonogram(account: account, size: 36)
                    VStack(alignment: .leading, spacing: 1) {
                        Text(AccountWords.name(account))
                            .font(.ui(13.5, .semibold))
                            .foregroundStyle(Palette.label)
                        Text(AccountWords.handleLine(account))
                            .font(.ui(11.5))
                            .foregroundStyle(Palette.label3)
                    }
                }
                .padding(14)
            }
            if let glance = app.planGlance {
                Hairline()
                VStack(alignment: .leading, spacing: 7) {
                    Text(glance.title)
                        .font(.ui(12.5, .medium))
                        .foregroundStyle(Palette.label)
                    PlanBar(fraction: glance.fraction, isLow: glance.isLow, height: 5)
                    Text(glance.line)
                        .font(.ui(11.5))
                        .foregroundStyle(glance.isLow ? Palette.warning : Palette.label3)
                    if glance.isLow {
                        Button("Buy a pack") {
                            app.isAccountPopoverPresented = false
                            app.openPlanBuy(.pack)
                        }
                        .buttonStyle(.plain)
                        .font(.ui(12, .medium))
                        .foregroundStyle(Palette.accentText)
                    } else if let packLeft = glance.packLeft, let fraction = glance.packFraction {
                        HStack {
                            Text("Pack")
                                .font(.ui(12.5, .medium))
                                .foregroundStyle(Palette.label)
                            Spacer()
                            Text(packLeft)
                                .font(.ui(11.5))
                                .foregroundStyle(Palette.label3)
                        }
                        .padding(.top, 4)
                        PlanBar(fraction: fraction, height: 5)
                    }
                }
                .padding(14)
            }
            Hairline()
            VStack(alignment: .leading, spacing: 2) {
                PopoverItem(title: "Account and plan…") {
                    app.isAccountPopoverPresented = false
                    app.showSettings(.account)
                }
                PopoverItem(title: "Sign out") {
                    app.isAccountPopoverPresented = false
                    app.isSignOutConfirmPresented = true
                }
                .disabled(!app.canSwitchAccount)
            }
            .padding(6)
        }
        .frame(width: 260)
        .background(Palette.menu)
    }

}

/// A menu-like row in the popover: hover lights it.
private struct PopoverItem: View {
    let title: String
    let action: () -> Void
    @State private var hovering = false
    @Environment(\.isEnabled) private var isEnabled

    var body: some View {
        Button(action: action) {
            Text(title)
                .font(.ui(13))
                .foregroundStyle(isEnabled ? Palette.label : Palette.label3)
                .frame(maxWidth: .infinity, minHeight: 28, alignment: .leading)
                .padding(.horizontal, 9)
                .background(hovering && isEnabled ? Palette.fill : .clear, in: RoundedRectangle(cornerRadius: 6, style: .continuous))
                .contentShape(Rectangle())
        }
        .buttonStyle(.plain)
        .onHover { hovering = $0 }
    }
}
