import AppKit
import OpenGrindSession
import SwiftUI

/// "Sign in to OpenGrind": Continue with GitHub (its device flow: the sheet shows a code, opens GitHub's page, and waits while the
/// code is entered there) or with Google (finished in the browser). One account can hold both. Signed in already, the same sheet adds
/// the login not held yet; a login that belongs to another account is said in an alert over the pane (`linkConflict`). On a computer
/// where the account has a plan, it ends with "Your plan is here"; otherwise it just closes. Cancel leaves the screen underneath as
/// it was.
struct SignInSheet: View {
    @Bindable var app: AppModel
    @State private var stage = Stage.intro
    @State private var task: Task<Void, Never>?

    enum Stage: Equatable {
        case intro
        case starting
        case waiting(CommunityClient.DeviceCode)
        case waitingForGoogle
        /// Signed in where the account has a plan: "Welcome back", and the plan's line.
        case welcome(String)
        /// Signing in again came back as another OpenGrind account (its login shown): nothing has changed yet.
        case differentAccount(String)
        case failed(String)
    }

    /// The logins this sheet offers: both when signed out, else the one not held; Google only where this build has a client id.
    private var offered: [CommunityClient.Login] {
        // Signing in again offers the logins the account holds, since its session ran out; adding offers the one it lacks.
        let wanted = app.signInAgain ? (app.account?.logins ?? CommunityClient.Login.allCases)
            : (app.account?.linkable ?? CommunityClient.Login.allCases)
        return wanted.filter(app.canSignIn)
    }

    private var isAdding: Bool { app.account != nil && !app.signInAgain }
    /// Share asked: the sheet says what a shared post is, and that it can be anonymous.
    private var forSharing: Bool { app.signInReason == AppModel.shareSignInReason }

    var body: some View {
        VStack(alignment: .leading, spacing: 0) {
            content
            HStack(spacing: 8) {
                Spacer(minLength: 0)
                if case .welcome = stage {
                    Button("Done") { close() }
                        .buttonStyle(.opengrind(.primary, .medium))
                        .keyboardShortcut(.defaultAction)
                } else {
                    Button("Cancel") { close() }
                        .buttonStyle(.opengrind(.secondary, .medium))
                        .keyboardShortcut(.cancelAction)
                }
            }
            .padding(.top, 18)
        }
        .padding(22)
        .frame(width: 470)
        .fixedSize(horizontal: false, vertical: true)
        .background(Palette.panel)
        .onAppear {
            // A tour's sample opens on the stage it pictures.
            switch SampleAccount.takeStage(app) {
            case "code": if let code = SampleAccount.deviceCode { stage = .waiting(code) }
            case "welcome": if let line = PlanWords.hereLine(app.plan) { stage = .welcome(line) }
            default: break
            }
            // "Add" in Account goes straight to that login.
            if let login = app.signInAutoStart {
                app.signInAutoStart = nil
                begin(login)
            }
        }
        .onDisappear {
            task?.cancel()
            app.keepCurrentAccount()
            app.signInAgain = false
        }
    }

    @ViewBuilder private var content: some View {
        switch stage {
        case .intro:
            intro
        case .starting:
            heading(title: "Enter this code on GitHub", glyph: .github)
            waitingLine("Asking GitHub for a code…")
                .padding(.top, 14)
        case .waiting(let code):
            heading(title: "Enter this code on GitHub", glyph: .github)
            HStack(spacing: 10) {
                Text(code.userCode)
                    .font(.mono(22, .semibold))
                    .tracking(3)
                    .foregroundStyle(Palette.label)
                    .textSelection(.enabled)
                    .padding(.horizontal, 14)
                    .frame(height: 44)
                    .background(Palette.sunken, in: RoundedRectangle(cornerRadius: 9, style: .continuous))
                    .overlay(RoundedRectangle(cornerRadius: 9, style: .continuous).strokeBorder(Palette.line2, lineWidth: 1))
                Button {
                    NSPasteboard.general.clearContents()
                    NSPasteboard.general.setString(code.userCode, forType: .string)
                } label: {
                    Label("Copy", systemImage: "doc.on.doc")
                }
                .buttonStyle(.opengrind(.secondary, .medium))
                .fixedSize()
                Button { NSWorkspace.shared.open(code.verificationURI) } label: {
                    HStack(spacing: 5) {
                        Text("Open GitHub")
                        ExternalArrow()
                    }
                }
                .buttonStyle(.opengrind(.primary, .medium))
                .fixedSize()
            }
            .padding(.top, 16)
            waitingLine("Waiting for GitHub…")
                .padding(.top, 12)
        case .waitingForGoogle:
            heading(title: "Finish signing in in your browser", glyph: .google)
            waitingLine("Waiting for Google…")
                .padding(.top, 14)
        case .welcome(let line):
            VStack(spacing: 10) {
                if let account = app.account {
                    AccountMonogram(account: account, size: 56)
                    Text("Welcome back, \(AccountWords.firstName(account))")
                        .display(18, .bold)
                        .foregroundStyle(Palette.label)
                }
                Text(line)
                    .font(.ui(12.5))
                    .foregroundStyle(Palette.label2)
                    .multilineTextAlignment(.center)
                if let glance = PlanGlance.make(app.plan) {
                    PlanBar(fraction: Double(glance.percentLeft) / 100, isLow: glance.isLow)
                        .frame(width: 220)
                        .padding(.top, 4)
                }
            }
            .frame(maxWidth: .infinity)
            .padding(.top, 6)
        case .differentAccount(let login):
            VStack(alignment: .leading, spacing: 12) {
                Text("That's a different OpenGrind account").font(.ui(14, .semibold)).foregroundStyle(Palette.label)
                Text("\(login) isn't the account this app is signed in to. You're still signed in as \(app.account?.login ?? "before"); nothing was changed or sent. Switching signs that account out first.")
                    .font(.ui(12.5))
                    .foregroundStyle(Palette.label2)
                    .fixedSize(horizontal: false, vertical: true)
                if !app.canSwitchAccount {
                    // The session's calls send this account's sign-in: it would carry on as someone else.
                    Text("A session is running on this account's plan. End it first, then switch.")
                        .font(.ui(12.5))
                        .foregroundStyle(Palette.warning)
                        .fixedSize(horizontal: false, vertical: true)
                }
                HStack(spacing: 8) {
                    Button("Switch to it") {
                        app.switchToPendingAccount()
                        Task { await finished() }
                    }
                    .buttonStyle(.primary)
                    .disabled(!app.canSwitchAccount)
                    Button("Keep my current account") { close() }
                        .buttonStyle(.secondary)
                }
            }
        case .failed(let message):
            VStack(alignment: .leading, spacing: 12) {
                Text(message).font(.ui(13)).foregroundStyle(Palette.negative).fixedSize(horizontal: false, vertical: true)
                Button("Try again") { stage = .intro }.buttonStyle(.secondary)
            }
        }
    }

    private var intro: some View {
        VStack(alignment: .leading, spacing: 0) {
            HStack(alignment: .top, spacing: 12) {
                BrandGlyph()
                VStack(alignment: .leading, spacing: 3) {
                    Text(isAdding ? "Add a sign-in" : app.signInAgain ? "Sign in again" : forSharing ? "Sign in to share" : "Sign in to OpenGrind")
                        .display(17, .bold)
                        .foregroundStyle(Palette.label)
                    Text(isAdding ? "Then either one opens this account."
                         : app.signInAgain ? "Your sign-in has expired. Sign in with a login this account holds."
                         : forSharing ? ShareFlow.signInWords
                         : "Your account keeps your plan and your shared interviews. Use the same sign-in on any computer.")
                        .font(.ui(12.5))
                        .foregroundStyle(Palette.label2)
                        .fixedSize(horizontal: false, vertical: true)
                }
            }
            VStack(spacing: 8) {
                ForEach(offered, id: \.self) { login in
                    Button { begin(login) } label: {
                        HStack(spacing: 8) {
                            ProviderLogo(login: login, size: 15)
                            Text("Continue with \(login.displayName)")
                        }
                        .frame(maxWidth: .infinity)
                    }
                    .buttonStyle(.opengrind(.secondary, .medium))
                }
                if offered.isEmpty {
                    Text("This build has no sign-in set up yet. A fork can add a GitHub client id in Settings → Advanced.")
                        .font(.ui(12))
                        .foregroundStyle(Palette.warning)
                }
            }
            .padding(.top, 18)
            Text("OpenGrind never sees your password.")
                .font(.ui(11))
                .foregroundStyle(Palette.label3)
                .frame(maxWidth: .infinity)
                .padding(.top, 12)
        }
    }

    private func heading(title: String, glyph: CommunityClient.Login) -> some View {
        HStack(spacing: 12) {
            ProviderLogo(login: glyph, size: 20)
                .frame(width: 32, height: 32)
                .background(Palette.raised, in: RoundedRectangle(cornerRadius: 9, style: .continuous))
            Text(title)
                .display(17, .bold)
                .foregroundStyle(Palette.label)
        }
    }

    private func waitingLine(_ text: String) -> some View {
        HStack(spacing: 6) {
            ProgressView().controlSize(.mini)
            Text(text).font(.ui(11.5)).foregroundStyle(Palette.label3)
        }
    }

    /// Starts `login`'s flow. Signed in already, the account's session goes with it, so the login is added to that account.
    private func begin(_ login: CommunityClient.Login) {
        task?.cancel()
        let client = app.community
        // Adding a login sends the session so it joins this account; signing in again sends none, and the answer is the account the
        // login belongs to, with a new session.
        let linking = app.signInAgain ? nil : app.account
        switch login {
        case .github:
            stage = .starting
            task = Task {
                do {
                    let code = try await client.startSignIn()
                    stage = .waiting(code)
                    NSPasteboard.general.clearContents()
                    NSPasteboard.general.setString(code.userCode, forType: .string)
                    NSWorkspace.shared.open(code.verificationURI)
                    let account = try await client.finishSignIn(code, linkingTo: linking)
                    let applied = app.completeSignIn(account, linkedTo: linking, again: app.signInAgain)
                    if applied { await finished(adding: linking != nil) } else { stage = .differentAccount(account.login) }
                } catch is CancellationError {
                } catch {
                    failed(error)
                }
            }
        case .google:
            stage = .waitingForGoogle
            task = Task {
                do {
                    let applied = try await app.signInWithGoogle()
                    if applied { await finished(adding: linking != nil) } else { stage = .differentAccount(app.pendingAccountSwitch?.login ?? "Google") }
                } catch is CancellationError {
                } catch {
                    failed(error)
                }
            }
        }
    }

    /// Signed in: on a computer where the account has a plan, say so; otherwise the sheet just closes. A login added to the account
    /// just closes it: the Sign-ins list shows it.
    private func finished(adding: Bool = false) async {
        guard !adding, app.offersPlan else { return close() }
        await app.refreshPlan()
        guard !Task.isCancelled else { return }
        if let line = PlanWords.hereLine(app.plan) { stage = .welcome(line) } else { close() }
    }

    /// A login that already has its own account is said over the pane, once this sheet has gone.
    private func failed(_ error: Error) {
        if case CommunityClient.CommunityError.loginBelongsElsewhere(let login) = error {
            close()
            app.linkConflict = login
        } else {
            stage = .failed(error.localizedDescription)
        }
    }

    private func close() {
        task?.cancel()
        app.keepCurrentAccount()
        app.signInAgain = false
        app.isSignInPresented = false
    }
}

/// OpenGrind's mark in a tinted square, as the sheets' glyph.
struct BrandGlyph: View {
    var body: some View {
        BrandMark(size: 22)
            .frame(width: 40, height: 40)
            .background(Palette.accentTint, in: RoundedRectangle(cornerRadius: 11, style: .continuous))
    }
}
