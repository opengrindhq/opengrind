import AppKit
import OpenGrindData
import OpenGrindSession
import SwiftUI

/// Settings → Account & data: who you are, your plan and its use, your sign-ins (GitHub and Google, linked), Sign out; then how fresh
/// the questions are, the tests kept on this Mac, and the version.
struct AccountPane: View {
    @Bindable var app: AppModel
    @State private var downloading: String?
    @State private var testsOnDisk: Int64 = 0
    @State private var isUnlimited = false
    @State private var showsNotes = false

    var body: some View {
        if let account = app.account {
            // Who you are: the monogram, the name and the login it was signed in with.
            Section {
                HStack(spacing: 14) {
                    AccountMonogram(account: account, size: 48)
                    VStack(alignment: .leading, spacing: 2) {
                        Text(AccountWords.name(account))
                            .font(.ui(16, .semibold))
                            .foregroundStyle(Palette.label)
                        Text(AccountWords.handleLine(account))
                            .font(.ui(12.5))
                            .foregroundStyle(Palette.label3)
                    }
                }
                .padding(.bottom, 2)
            }
            .settingsBare()
            // The plan, the sign-ins and Sign out stay in the header's column, in this order, however wide the window.
            if app.offersPlan { PlanCard(app: app).settingsKeepsWithPrevious() }
            signIns(account).settingsKeepsWithPrevious()
            Section {
                HStack(spacing: 10) {
                    Button("Sign out") { app.isSignOutConfirmPresented = true }
                        .buttonStyle(.opengrind(.secondary, .regular))
                        // A session on the plan sends this account's sign-in: it ends first.
                        .disabled(!app.canSwitchAccount)
                        .fixedSize()
                    if !app.canSwitchAccount {
                        Text("Finish the session first.")
                            .font(.ui(12))
                            .foregroundStyle(Palette.label3)
                    }
                }
            }
            .settingsBare()
            .settingsKeepsWithPrevious()
        } else {
            Section("Account") {
                HStack(spacing: 16) {
                    Text(app.offersPlan
                         ? "Sign in to keep your plan and share interviews. Your plan works on every computer you sign in on."
                         : "Sign in to share interviews.")
                        .foregroundStyle(Palette.label)
                        .fixedSize(horizontal: false, vertical: true)
                    Spacer(minLength: 8)
                    Button("Sign in") { app.requestSignIn(nil) }
                        .buttonStyle(.opengrind(.primary, .medium))
                        .fixedSize()
                }
            }
            if app.offersPlan { PlanCard(app: app).settingsKeepsWithPrevious() }
        }
        Section("Questions") {
            LabeledContent {
                Button(app.catalogSync == .syncing ? "Checking…" : "Check now") { Task { await app.syncCatalog() } }
                    .buttonStyle(.secondary)
                    .disabled(app.catalogSync == .syncing || !app.syncsCatalog)
            } label: {
                Text(updatedLine)
                Text(Format.count(app.repo?.questionCount ?? 0, "question"))
            }
        }
        Section("Tests on disk") {
            VStack(alignment: .leading, spacing: 6) {
                HStack {
                    Text("Space used")
                    Spacer()
                    Text(usedLine)
                        .font(.mono(12))
                        .foregroundStyle(Palette.label2)
                }
                FillBar(value: isUnlimited ? 1 : Double(testsOnDisk) / Double(TestsCache.defaultLimit))
                Text(isUnlimited
                    ? "Every question's tests stay on this Mac and the limit is off, until you clear them."
                    : "A question's tests download the first time you practice it. Past 500 MB the ones used longest ago are removed, and download again if needed.")
                    .font(.ui(12))
                    .foregroundStyle(Palette.label3)
                    .fixedSize(horizontal: false, vertical: true)
            }
            LabeledContent {
                Button(downloading ?? (isUnlimited ? "All downloaded" : "Download all tests")) { Task { await downloadAll() } }
                    .buttonStyle(.secondary)
                    .disabled(downloading != nil || app.repo == nil || isUnlimited)
            } label: {
                Text("Run every question offline")
                Text("About 1.1 GB. The 500 MB limit is then turned off.")
            }
            LabeledContent {
                Button("Clear tests") { app.testsCache?.clear(); refreshTests() }
                    .buttonStyle(.secondary)
                    .disabled(testsOnDisk == 0)
            } label: {
                Text("Free this space")
                Text("Your progress isn't touched, and tests download again when you need them.")
            }
        }
        .task(id: app.catalogSync) { refreshTests() }
        Section("Privacy") {
            LabeledContent {
                // The page opens in the browser, as the plan's checkout does.
                Button("Open privacy policy") { app.openPlanURL(app.privacyPolicyURL) }
                    .buttonStyle(.secondary)
            } label: {
                Text("Privacy policy")
                Text("What OpenGrind keeps, why, and who else sees it.")
            }
        }
        Section("Updates") {
            LabeledContent {
                HStack(spacing: 8) {
                    if let notes = updateNotes {
                        Button("What's new") { showsNotes = true }
                            .buttonStyle(.secondary)
                            .popover(isPresented: $showsNotes, arrowEdge: .bottom) {
                                Text(notes).font(.ui(12.5)).frame(width: 320, alignment: .leading).padding(16)
                            }
                    }
                    Button("Check for updates") { app.updater.checkNow() }
                        .buttonStyle(.secondary)
                        .disabled(!app.updater.canUpdate)
                }
            } label: {
                Text(versionText)
                Text(updateLine)
            }
        }
    }

    /// The logins this account holds, the one signed in with marked, and Add for the one it lacks: either opens the account after.
    private func signIns(_ account: CommunityClient.Account) -> some View {
        let shown = CommunityClient.Login.allCases.filter { account.logins.contains($0) || app.canSignIn($0) }
        let current = AccountWords.signedInWith(account)
        return Section {
            ForEach(shown, id: \.self) { login in
                HStack(spacing: 12) {
                    ProviderLogo(login: login, size: 16)
                        .frame(width: 20)
                    Text([login.displayName, AccountWords.loginName(account, login)].compactMap { $0 }.joined(separator: " · "))
                        .foregroundStyle(Palette.label)
                    Spacer(minLength: 8)
                    if login == current {
                        HStack(spacing: 5) {
                            Image(systemName: "checkmark")
                                .font(.ui(10.5, .bold))
                                .foregroundStyle(Palette.positive)
                            Text("Signed in with this")
                                .font(.ui(12.5))
                                .foregroundStyle(Palette.label2)
                        }
                    } else if !account.logins.contains(login) {
                        Button("Add") { app.requestSignIn(nil, start: login) }
                            .buttonStyle(.opengrind(.secondary, .regular))
                            .fixedSize()
                    }
                }
            }
        } header: {
            Text("Sign-ins")
        } footer: {
            if shown.contains(where: { !account.logins.contains($0) }) {
                Text("Add both and either one opens this account.")
            }
        }
    }

    private var updatedLine: String {
        switch app.catalogSync {
        case .syncing: return "Checking for new questions…"
        case .offline: return lastUpdated.map { "Updated \($0), offline now" } ?? "The questions that came with this version, offline now"
        case .failed: return lastUpdated.map { "Updated \($0); the last check failed" } ?? "The questions that came with this version; the last check failed"
        default: return lastUpdated.map { "Updated \($0)" } ?? "The questions that came with this version"
        }
    }

    /// When the newest shard was applied, as people say it.
    private var lastUpdated: String? {
        app.syncClient?.state().updatedAt.map { Ago.day($0).lowercased() }
    }

    private var usedLine: String { Self.usedLine(bytes: testsOnDisk, limit: isUnlimited ? nil : TestsCache.defaultLimit) }

    /// "12 MB of 500 MB"; "0 MB of 500 MB" with none yet, where the formatter says "Zero KB". Binary units, as the limit is set: 500 MB, not 524.3.
    static func usedLine(bytes: Int64, limit: Int64?) -> String {
        let used = bytes == 0 ? "0 MB" : ByteCountFormatter.string(fromByteCount: bytes, countStyle: .memory)
        return limit.map { "\(used) of \(ByteCountFormatter.string(fromByteCount: $0, countStyle: .memory))" } ?? "\(used), no limit"
    }

    private var versionText: String {
        guard AppModel.isDevelopmentBuild() else { return "Version \(StartUp.appVersion)" }
        return ClientVersion.commit.map { "Version in development (\($0))" } ?? "Version in development"
    }

    private var updateNotes: String? {
        switch app.updateStatus {
        case .available(_, let notes), .required(_, let notes): notes.flatMap { $0.isEmpty ? nil : $0 }
        case .current: nil
        }
    }

    private var updateLine: String {
        switch app.updateStatus {
        case .available(let latest, _): "OpenGrind \(latest) is out. Updates never start during a session."
        case .required(let minimum, _): "This version is older than \(minimum), the oldest that reads today's questions."
        case .current: app.updater.canUpdate ? "Up to date. Updates never start during a session." : "Updates install themselves from the first release on."
        }
    }

    private func refreshTests() {
        testsOnDisk = app.testsCache?.usedBytes ?? 0
        isUnlimited = app.testsCache?.isUnlimited ?? false
    }

    private func downloadAll() async {
        guard let cache = app.testsCache, let all = app.repo?.allTestsFiles() else { return }
        downloading = "Downloading…"
        defer {
            downloading = nil
            refreshTests()
        }
        do {
            try await cache.downloadAll(all, shardBase: app.shardBase) { done, total in
                Task { @MainActor in downloading = "Downloading \(done) of \(total)…" }
            }
        } catch {
            app.appProblem = "Downloading the tests stopped: \(error.localizedDescription) Those already fetched stay on this Mac."
        }
    }
}
