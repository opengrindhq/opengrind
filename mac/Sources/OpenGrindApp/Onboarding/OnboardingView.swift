import AppKit
import OpenGrindAudio
import OpenGrindSession
import SwiftUI

/// First run: what OpenGrind is (the questions first, Learn and Interview after), then what each
/// kind of session needs (Practice nothing, Learn and Interview a key, talking out loud the voice and
/// the microphone), then the languages found for running code. Nothing here is needed to start, so
/// nothing is gated: Continue, Done and Escape all close it.
struct OnboardingView: View {
    let app: AppModel
    @State private var model: OnboardingModel?

    var body: some View {
        VStack(spacing: 0) {
            if let model {
                ScrollView {
                    Group {
                        switch model.page {
                        case .checks: ChecksPage(app: app, model: model, finish: finish)
                        case .toolchains: ToolchainsPage(app: app)
                        }
                    }
                    .padding(.horizontal, 36)
                    .padding(.top, 30)
                    .padding(.bottom, 20)
                }
                Hairline()
                HStack(spacing: 10) {
                    if model.page == .toolchains {
                        Button("Back") { model.page = .checks }
                            .buttonStyle(.secondary)
                    }
                    Spacer()
                    Button(model.page == .checks ? "Continue" : "Done") {
                        if model.page == .checks { model.page = .toolchains } else { finish() }
                    }
                    .buttonStyle(.primary)
                    .keyboardShortcut(.defaultAction)
                }
                .padding(.horizontal, 24)
                .padding(.vertical, 14)
                .background(Palette.sunken)
                // Escape closes it from either page: there is always a way out.
                .background {
                    Button("Close", action: finish)
                        .keyboardShortcut(.cancelAction)
                        .opacity(0)
                        .allowsHitTesting(false)
                        .accessibilityHidden(true)
                }
            } else {
                ProgressView().padding(40)
            }
        }
        .background(Palette.panel)
        .frame(width: 640, height: 780)
        // Sign-in and buying open over this sheet and return to it, as it was.
        .accountSheets(app: app, over: .onboarding)
        .onAppear {
            if model == nil { model = OnboardingModel() }
            app.speechDownloads.refreshDownloaded()
        }
        .onDisappear { model?.stop() }
    }

    private func finish() {
        model?.stop()
        app.completeOnboarding()
    }
}

private struct ChecksPage: View {
    let app: AppModel
    let model: OnboardingModel
    let finish: () -> Void

    private var voiceDownloaded: Bool {
        if case .downloading = app.speechDownloads.voice { return false }
        return app.missingVoiceModels(mode: .voice).isEmpty
    }

    var body: some View {
        VStack(alignment: .leading, spacing: 0) {
            // The app's mark, not Sam's orb: the questions are what OpenGrind is, Sam is one feature.
            BrandMark(size: 44)
                .padding(.bottom, 18)
            Text("Welcome to OpenGrind")
                .display(28, .bold)
                .foregroundStyle(Palette.label)
            Text("Thousands of interview questions, the companies that ask them, and real tests to practise on. A teacher and mock interviews are there when you want them. Practice is ready now: set up the rest now or later.")
                .font(.ui(14))
                .lineSpacing(4)
                .foregroundStyle(Palette.label2)
                .fixedSize(horizontal: false, vertical: true)
                .padding(.top, 8)
                .padding(.bottom, 14)

            CheckRow(title: "Practice", systemImage: SessionKindTiles.symbol(.practice), done: true) {
                Note("Ready now. Write code and run the tests, no setup.")
            }
            Hairline()
            if app.offersPlan {
                CheckRow(title: "Learn and Interview", subtitle: "need the OpenGrind plan or your own key", systemImage: "sparkles",
                         done: app.usesPlan ? app.planStartCheck == .ready : app.claudeKey.looksGood) {
                    PlanOrKeyChoice(app: app, finish: finish)
                }
            } else {
                CheckRow(title: "Learn and Interview", subtitle: "need a Claude API key", systemImage: "key",
                         done: app.claudeKey.looksGood) {
                    KeyEntryWithServer(app: app, finish: finish)
                }
            }
            Hairline()
            // The voice models stand out until they're on disk: without them a spoken session sounds robotic or can't start.
            CheckRow(title: "Talking out loud", subtitle: "voice models and microphone", systemImage: "waveform",
                     done: voiceDownloaded && app.microphone == .authorized, standsOut: !voiceDownloaded) {
                VoiceControl(app: app, downloaded: voiceDownloaded)
                MicrophoneControl(app: app, model: model)
            }
        }
    }
}

/// The key field, and the way to a model server on this Mac instead.
private struct KeyEntryWithServer: View {
    let app: AppModel
    let finish: () -> Void

    var body: some View {
        APIKeyEntry(controller: app.claudeKey)
        // Settings is a page of this window, under the sheet: close the sheet to show it.
        Button("Or use a model server on this computer") {
            finish()
            app.showSettings(.models)
        }
        .buttonStyle(.plain)
        .font(.ui(12.5))
        .foregroundStyle(Palette.accentText)
        .fixedSize()
    }
}

/// With the plan offered, Learn and Interview have two equal ways in: the plan, or your own key. The choice is Settings → Models'
/// own (`usesPlan`), so what is picked here is what a session runs on. The plan side says where it stands and offers its next step;
/// signing in and buying open over this sheet and come back to it.
private struct PlanOrKeyChoice: View {
    let app: AppModel
    let finish: () -> Void

    private enum Way: Hashable { case plan, key }

    private var way: Binding<Way> {
        Binding(get: { app.usesPlan ? .plan : .key }, set: { app.choosePlan($0 == .plan) })
    }

    var body: some View {
        ChoiceTrack(options: [Way.plan, .key], selection: way, title: { $0 == .plan ? "OpenGrind plan" : "My own key" })
            .fixedSize()
        Group {
            if app.usesPlan {
                planState
            } else {
                KeyEntryWithServer(app: app, finish: finish)
            }
        }
        // A purchase made in the browser shows when the app comes back to the front.
        .task(id: app.usesPlan) { if app.usesPlan { await app.refreshPlan() } }
        .onReceive(NotificationCenter.default.publisher(for: NSApplication.didBecomeActiveNotification)) { _ in
            if app.usesPlan { Task { await app.refreshPlan() } }
        }
    }

    @ViewBuilder private var planState: some View {
        switch app.planStartCheck {
        case .signIn:
            Note(PlanOffer.welcomeLine)
            HStack(spacing: 14) {
                Button("Sign in") { app.requestSignIn(nil) }
                    .buttonStyle(.primary)
                WhatsIncludedLink()
            }
        case .ready:
            Note(PlanUse.startNote(.interview, plan: app.plan).map { "Your plan is ready. \($0)" } ?? "Your plan is ready.")
        case .buy:
            Note(PlanOffer.welcomeLine)
            HStack(spacing: 14) {
                // The offers and their prices, in the buy sheet over this one.
                Button("Choose a plan") { app.openPlanBuy() }
                    .buttonStyle(.primary)
                WhatsIncludedLink()
            }
        case .fixPayment:
            ControlLine {
                PlanPageButton(app: app, title: "Fix the payment", kind: .secondary, size: .medium, page: .fixPayment) {
                    Task { await app.managePlan() }
                }
            } text: {
                Note(PlanWords.onHoldTitle + ".", color: Palette.warning)
            }
        case .usedUp:
            ControlLine {
                PlanPageButton(app: app, title: "Buy a pack", kind: .secondary, size: .medium, page: .buyPack) {
                    Task { await app.buyPack() }
                }
            } text: {
                Note(PlanWords.usedUpTitle(app.plan) + ".", color: Palette.warning)
            }
        case .checking:
            Note("Checking your plan…")
        case .unknown:
            ControlLine {
                Button("Try again") { Task { await app.refreshPlan() } }
                    .buttonStyle(.secondary)
            } text: {
                Note(PlanWords.couldntCheckTitle + ".", color: Palette.warning)
            }
        case .signInAgain:
            ControlLine {
                Button("Sign in again") { app.signInAgainForPlan() }
                .buttonStyle(.primary)
            } text: {
                Note(PlanWords.signInAgainTitle + ".", color: Palette.warning)
            }
        case .updateRequired:
            ControlLine {
                if app.updater.canUpdate {
                    Button("Update the app") { app.updater.checkNow() }
                        .buttonStyle(.primary)
                }
                Button(PlanFailureFix.ownKeyTitle(app)) { app.useOwnKey() }
                    .buttonStyle(app.updater.canUpdate ? .secondary : .primary)
            } text: {
                Note(PlanWords.updateRequiredTitle + ".", color: Palette.warning)
            }
        case .refused:
            Note(PlanWords.refusedTitle + ". Your own key still works.", color: Palette.warning)
        }
    }
}

/// "What's included": the two offers with their prices and what both include, in a popover beside the link.
private struct WhatsIncludedLink: View {
    @State private var shows = false

    var body: some View {
        Button("What's included") { shows = true }
            .buttonStyle(.plain)
            .font(.ui(12.5, .medium))
            .foregroundStyle(Palette.accentText)
            .fixedSize()
            .popover(isPresented: $shows, arrowEdge: .bottom) {
                VStack(alignment: .leading, spacing: 12) {
                    PlanChoiceTiles(buttons: .none)
                        .fixedSize(horizontal: false, vertical: true)
                    Text(PlanOffer.includedLine)
                        .font(.ui(11.5))
                        .foregroundStyle(Palette.label3)
                        .fixedSize(horizontal: false, vertical: true)
                }
                .padding(16)
                .frame(width: 520)
            }
    }
}

/// The voice models as one thing: download it, how far it got, why it stopped, or done. The
/// state is the app's download, so it is live when the sheet is opened again mid-way.
private struct VoiceControl: View {
    let app: AppModel
    let downloaded: Bool

    var body: some View {
        switch app.speechDownloads.voice {
        case .downloading(let progress):
            VStack(alignment: .leading, spacing: 7) {
                FillBar(value: progress.fraction, height: 4)
                    .frame(maxWidth: 300)
                Note(progress.bytesTotal > 0
                     ? "Downloading \(progress.bytesText). It keeps going if you close this."
                     : "Starting the download. It keeps going if you close this.")
                    .monospacedDigit()
            }
        case .failed(let problem):
            ControlLine {
                Button("Retry") { app.speechDownloads.retryVoice() }
                    .buttonStyle(.secondary)
                    .help(problem.detail)
            } text: {
                Note(problem.message, color: Palette.warning)
            }
        case .idle, .finished:
            if downloaded {
                Note("Voice downloaded.")
            } else {
                VStack(alignment: .leading, spacing: 9) {
                    Note("Voices and listening run on your Mac. Download them once for a natural voice and accurate listening.")
                    Button("Download voice models · \(size)") { app.startVoiceDownload(mode: .voice) }
                        .buttonStyle(.primary)
                        .fixedSize()
                    Note("Without them you type, or speak with the Mac's built-in voice, which sounds flat and robotic.")
                }
            }
        }
    }

    private var size: String {
        let bytes = app.missingVoiceModels(mode: .voice).reduce(Int64(0)) { $0 + $1.approximateBytes }
        return ByteCountFormatter.string(fromByteCount: bytes, countStyle: .file)
    }
}

/// The microphone permission, asked for here as it always was, with a level check once allowed.
private struct MicrophoneControl: View {
    let app: AppModel
    let model: OnboardingModel

    var body: some View {
        switch app.microphone {
        case .authorized:
            HStack(spacing: 12) {
                Label("Microphone allowed", systemImage: "checkmark.circle.fill")
                    .font(.ui(12.5))
                    .foregroundStyle(Palette.label2)
                    .fixedSize()
                MicrophoneCheck(meter: model.meter)
                Spacer(minLength: 0)
            }
        case .notDetermined:
            ControlLine {
                Button("Allow microphone") { Task { await app.requestMicrophone() } }
                    .buttonStyle(.secondary)
            } text: {
                Note("To hear your answers. Sound stays on this Mac.")
            }
        case .denied, .restricted:
            ControlLine {
                Button("Open privacy settings") { SystemSettings.openMicrophonePrivacy() }
                    .buttonStyle(.secondary)
            } text: {
                Note("The microphone is turned off for OpenGrind. Turn it on in System Settings, or type instead.",
                     color: Palette.warning)
            }
        }
    }
}

/// A button at its full size with its explanation beside it; the words wrap, the button never
/// shrinks.
private struct ControlLine<ButtonContent: View, TextContent: View>: View {
    @ViewBuilder let button: ButtonContent
    @ViewBuilder let text: TextContent

    var body: some View {
        HStack(alignment: .center, spacing: 12) {
            button.fixedSize()
            text
            Spacer(minLength: 0)
        }
    }
}

/// A short line of explanation under a row's title. Wraps rather than truncating.
private struct Note: View {
    let text: String
    var color: Color = Palette.label2

    init(_ text: String, color: Color = Palette.label2) {
        self.text = text
        self.color = color
    }

    var body: some View {
        Text(text)
            .font(.ui(12.5))
            .foregroundStyle(color)
            .fixedSize(horizontal: false, vertical: true)
    }
}

private struct ToolchainsPage: View {
    let app: AppModel

    var body: some View {
        VStack(alignment: .leading, spacing: 0) {
            Text("Languages")
                .display(28, .bold)
                .foregroundStyle(Palette.label)
            Text("The interviewer runs your code against the problem's tests on this Mac. These are the languages OpenGrind found.")
                .font(.ui(14))
                .lineSpacing(4)
                .foregroundStyle(Palette.label2)
                .fixedSize(horizontal: false, vertical: true)
                .padding(.top, 8)
                .padding(.bottom, 22)
            if let report = app.toolchains {
                VStack(spacing: 0) {
                    ForEach(report.rows) { row in
                        HStack(spacing: 12) {
                            Image(systemName: row.isInstalled ? "checkmark.circle.fill" : "circle")
                                .foregroundStyle(row.isInstalled ? Palette.positive : Palette.glyph3)
                            Text(row.language.displayName)
                                .font(.ui(14, .semibold))
                                .foregroundStyle(Palette.label)
                            Spacer()
                            if let command = row.installCommand {
                                Text(command)
                                    .font(.mono(12.5))
                                    .foregroundStyle(Palette.label)
                                    .textSelection(.enabled)
                                Button {
                                    NSPasteboard.general.clearContents()
                                    NSPasteboard.general.setString(command, forType: .string)
                                } label: {
                                    Image(systemName: "doc.on.doc")
                                }
                                .buttonStyle(.plain)
                                .foregroundStyle(Palette.label2)
                                .help("Copy the command")
                                .accessibilityLabel("Copy the command")
                            } else {
                                Text(row.unchecked && app.isCheckingToolchains ? "Checking…" : row.detail).font(.ui(13)).foregroundStyle(Palette.label2)
                            }
                        }
                        .frame(height: 44)
                        Hairline()
                    }
                }
            } else {
                HStack { ProgressView().controlSize(.small); Text("Looking for languages…").font(.ui(13)) }
            }
            ToolchainCheck(app: app, buttonFirst: true)
                .buttonStyle(.secondary)
                .padding(.top, 18)
        }
    }
}

/// A check: a status mark, the title (and what it needs, beside it), then what to do about it.
/// No box around it.
private struct CheckRow<Content: View>: View {
    let title: String
    var subtitle: String?
    let systemImage: String
    let done: Bool
    /// Boxed in the accent colour: the one check worth doing before anything else.
    var standsOut = false
    @ViewBuilder let content: Content

    var body: some View {
        if standsOut {
            row
                .padding(.horizontal, 14)
                .background(Palette.accentTint, in: RoundedRectangle(cornerRadius: 12, style: .continuous))
                .overlay(RoundedRectangle(cornerRadius: 12, style: .continuous).strokeBorder(Palette.accentRing, lineWidth: 1.5))
                .padding(.vertical, 6)
        } else {
            row
        }
    }

    private var row: some View {
        HStack(alignment: .top, spacing: 14) {
            Image(systemName: done ? "checkmark" : systemImage)
                .font(.ui(14, done ? .bold : .regular))
                .foregroundStyle(done ? Palette.positive : Palette.label2)
                .frame(width: 32, height: 32)
                .background(done ? Palette.positiveFill : Palette.raised, in: RoundedRectangle(cornerRadius: 9, style: .continuous))
                .overlay(RoundedRectangle(cornerRadius: 9, style: .continuous).strokeBorder(Palette.line, lineWidth: 1))
                .accessibilityLabel(done ? "Ready" : "Not set up")
            VStack(alignment: .leading, spacing: 8) {
                HStack(alignment: .firstTextBaseline, spacing: 8) {
                    Text(title)
                        .font(.ui(15, .semibold))
                        .foregroundStyle(Palette.label)
                    if let subtitle {
                        Text(subtitle)
                            .font(.ui(12.5))
                            .foregroundStyle(Palette.label3)
                    }
                }
                .frame(minHeight: 32, alignment: .leading)
                content
            }
        }
        .padding(.vertical, 14)
    }
}
