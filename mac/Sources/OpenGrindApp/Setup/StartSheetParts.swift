import AppKit
import OpenGrindCore
import OpenGrindSession
import SwiftUI

/// A row of the setup card: the label in a 118 pt column, the control after it.
struct ChoiceRow<Content: View>: View {
    let label: String
    var alignment: VerticalAlignment = .center
    /// The start sheet's rows: shorter, so a whole Interview fits a window without scrolling.
    var compact = false
    @ViewBuilder var content: Content

    init(_ label: String, alignment: VerticalAlignment = .center, compact: Bool = false, @ViewBuilder content: () -> Content) {
        self.label = label
        self.alignment = alignment
        self.compact = compact
        self.content = content()
    }

    var body: some View {
        HStack(alignment: alignment, spacing: 0) {
            Text(label)
                .font(.ui(13, .medium))
                .foregroundStyle(Palette.label2)
                .frame(width: compact ? 104 : 118, alignment: .leading)
                .padding(.top, alignment == .top ? 4 : 0)
            content
                .frame(maxWidth: .infinity, alignment: .leading)
        }
        .padding(.horizontal, compact ? 16 : 18)
        .padding(.vertical, compact ? 8 : alignment == .top ? 14 : 12)
        .frame(minHeight: compact ? 48 : 58)
    }
}

/// How to talk, as tiles: the symbol, the name and a line; the chosen one has an accent rim and a soft accent halo.
struct ModeTiles: View {
    /// The tiles to draw, in order: Learn's and Interview's three, or help's four (`IOMode.offered`).
    let options: [IOMode]
    /// Modes this session can run (the demo has no audio); the others show, dimmed.
    let available: [IOMode]
    /// Modes whose speech models aren't downloaded yet: still chosen freely, with a hint.
    var needsDownload: Set<IOMode> = []
    @Binding var selection: IOMode
    let interviewer: String

    var body: some View {
        HStack(spacing: 8) {
            ForEach(options, id: \.self) { mode in
                ModeTile(
                    mode: mode, selected: mode == selection, enabled: available.contains(mode),
                    needsDownload: needsDownload.contains(mode), interviewer: interviewer
                ) {
                    withAnimation(.spring(duration: 0.3, bounce: 0.12)) { selection = mode }
                }
            }
        }
        // Tiles in a row keep one height when a description takes two lines.
        .fixedSize(horizontal: false, vertical: true)
    }

    private struct ModeTile: View {
        let mode: IOMode
        let selected: Bool
        let enabled: Bool
        let needsDownload: Bool
        let interviewer: String
        let action: () -> Void
        @State private var hovering = false

        var body: some View {
            let shape = RoundedRectangle(cornerRadius: 10, style: .continuous)
            Button(action: action) {
                VStack(alignment: .leading, spacing: 2) {
                    Image(systemName: Format.modeSymbol(mode))
                        .font(.ui(16))
                        .foregroundStyle(selected ? Palette.accentText : Palette.label2)
                        .frame(height: 20)
                        .padding(.bottom, 8)
                    Text(Format.mode(mode))
                        .font(.ui(12.5, .semibold))
                        .foregroundStyle(Palette.label)
                    Text(Format.modeDetail(mode, interviewer: interviewer))
                        .font(.ui(11.5))
                        .foregroundStyle(Palette.label3)
                        .lineLimit(2)
                        .fixedSize(horizontal: false, vertical: true)
                    if needsDownload {
                        Label("Needs download", systemImage: "arrow.down.circle")
                            .font(.ui(11, .medium))
                            .foregroundStyle(Palette.warning)
                            .lineLimit(1)
                            .padding(.top, 6)
                    }
                }
                .padding(.horizontal, 14)
                .padding(.vertical, 12)
                .frame(maxWidth: .infinity, maxHeight: .infinity, alignment: .topLeading)
                .background(Palette.panel, in: shape)
                .overlay(shape.strokeBorder(selected ? Palette.accent : hovering ? Palette.glyph3 : Palette.line2, lineWidth: selected ? 1.5 : 1))
                .background(shape.inset(by: -4).fill(selected ? Palette.accentTint : .clear))
                .contentShape(shape)
                .opacity(enabled ? 1 : 0.45)
            }
            .buttonStyle(.plain)
            .disabled(!enabled)
            .onHover { hovering = $0 }
            .help(enabled ? (needsDownload ? "Its speech models aren't on this Mac yet. They download once, above Start." : "") : "The demo has no audio: text only.")
            .accessibilityAddTraits(selected ? .isSelected : [])
        }
    }
}

/// The interviewer's voice: engine, then voice, and a sample of it (output only, never the
/// microphone), with a note when its model isn't downloaded.
struct VoicePicker: View {
    @Binding var voice: VoiceSettings
    let app: AppModel
    let interviewer: String
    let offersDownload: Bool

    var body: some View {
        VStack(alignment: .leading, spacing: 7) {
            HStack(spacing: 8) {
                MenuPicker(title: "Engine", selection: $voice.engine, options: VoiceEngine.allCases, name: \.displayName)
                    .onChange(of: voice.engine) { voice = VoiceCatalog.keepingVoice(voice, clones: app.settings.clonedVoices) }
                VoiceDropdown(voice: $voice, clones: app.settings.clonedVoices)
                Spacer(minLength: 8)
                VoiceSampleButton(
                    player: app.voiceSample, voice: voice, interviewer: interviewer,
                    enabled: app.canPlayVoiceSample, disabledReason: "Not during an interview")
            }
            VoiceSampleNotes(
                player: app.voiceSample, downloads: app.speechDownloads, voice: voice, offersDownload: offersDownload)
        }
    }
}

/// Where audio goes, with the barge-in advice, and the microphone check (voice mode).
struct AudioCheck: View {
    let model: SetupModel

    var body: some View {
        HStack(spacing: 16) {
            HStack(alignment: .firstTextBaseline, spacing: 8) {
                Image(systemName: model.route.route == .headphones ? "headphones" : "speaker.wave.2")
                    .foregroundStyle(Palette.label2)
                Text(Format.route(model.route.route))
                    .font(.ui(13, .medium))
                    .foregroundStyle(Palette.label)
                Text(OutputRouteWatcher.shortAdvice(for: model.route.route))
                    .font(.ui(12))
                    .foregroundStyle(model.mode == .voice && model.route.route != .headphones ? Palette.warning : Palette.label3)
                    .lineLimit(1)
            }
            .help(OutputRouteWatcher.advice(for: model.route.route))
            if model.mode == .voice {
                Spacer(minLength: 8)
                MicrophoneCheck(meter: model.meter, allowed: model.allowsAudioCheck) {
                    await model.checkMicrophone()
                }
            }
        }
    }
}

/// "Check microphone" → a live level meter ("Say something"). Opens the microphone only on a
/// click, never on appear.
struct MicrophoneCheck: View {
    let meter: MicrophoneLevelMeter
    var allowed = true
    var start: (() async -> Void)?

    var body: some View {
        VStack(alignment: .leading, spacing: 6) {
            HStack(spacing: 12) {
                if meter.isRunning {
                    LevelMeterBars(level: meter.level, color: Palette.accentText)
                    Text("Say something")
                        .font(.ui(12.5))
                        .foregroundStyle(Palette.label2)
                    Button("Stop") { meter.stop() }
                        .buttonStyle(.opengrind(.secondary, .small))
                } else {
                    Button {
                        Task {
                            if let start { await start() } else { await meter.start() }
                        }
                    } label: {
                        Label("Check microphone", systemImage: "mic")
                    }
                    .buttonStyle(.opengrind(.secondary, .small))
                    .disabled(!allowed)
                }
            }
            if let problem = meter.problem {
                Text(problem)
                    .font(.ui(12))
                    .foregroundStyle(Palette.negative)
            }
        }
    }
}

/// Ten thin bars lit to the level, as the room's dock meter.
struct LevelMeterBars: View {
    let level: Double
    var color: Color = Palette.label
    var count = 10

    var body: some View {
        HStack(alignment: .center, spacing: 2.5) {
            ForEach(0..<count, id: \.self) { index in
                let threshold = Double(index) / Double(count)
                let lit = level > threshold
                Capsule()
                    .fill(color.opacity(lit ? 0.85 : 0.18))
                    .frame(width: 3, height: lit ? 6 + 14 * min(1, (level - threshold) * 2 + 0.3) : 4)
            }
        }
        .frame(height: 22)
        .animation(.linear(duration: 0.08), value: level)
        .accessibilityElement()
        .accessibilityLabel("Microphone level")
        .accessibilityValue("\(Int(level * 100)) percent")
    }
}

/// Start, then the Connecting card, warnings, blockers and failures in the same place. Learn and
/// Interview list what is still missing above Start, which waits until it is done.
struct StartArea: View {
    let model: SetupModel
    let app: AppModel
    let readiness: SessionReadiness

    private var canStart: Bool { SetupModel.canStart(kind: model.kind, readiness: readiness) }

    var body: some View {
        Group {
            switch model.stage {
            case .choosing:
                startBlock(title: Self.startTitle(model.kind))
                    .transition(.opacity)
            case .failed(let message):
                VStack(alignment: .leading, spacing: 14) {
                    Label(message, systemImage: "exclamationmark.triangle.fill")
                        .font(.ui(13))
                        .foregroundStyle(Palette.negative)
                        .textSelection(.enabled)
                    startBlock(title: "Try again")
                }
                .transition(.opacity)
            case .loading, .preparing, .starting, .ready, .blocked:
                ConnectingCard(model: model, app: app)
                    .background(Palette.panel, in: RoundedRectangle(cornerRadius: 14, style: .continuous))
                    .overlay(RoundedRectangle(cornerRadius: 14, style: .continuous).strokeBorder(Palette.line2, lineWidth: 1))
                    .shadow(color: Palette.dropShadow, radius: 18, y: 8)
                    .transition(.scale(scale: 0.97, anchor: .topLeading).combined(with: .opacity))
            }
        }
        .animation(.spring(duration: 0.35, bounce: 0.1), value: model.stage)
        .animation(.spring(duration: 0.3, bounce: 0.1), value: canStart)
    }

    static func startTitle(_ kind: SessionKind) -> String {
        switch kind {
        case .learn: "Start learning"
        case .practice: "Start practice"
        case .interview: "Start interview"
        case .help: "Start help"
        }
    }

    /// Start alone when nothing is missing; otherwise what is, then Start, disabled, with what's left beside it.
    @ViewBuilder private func startBlock(title: String) -> some View {
        if canStart {
            VStack(alignment: .leading, spacing: 8) {
                startRow(title: title)
                if let note = app.planStartNote(kind: model.kind) {
                    HStack(spacing: 8) {
                        Text(note)
                            .font(.ui(12))
                            .foregroundStyle(Palette.label3)
                            .fixedSize(horizontal: false, vertical: true)
                        Button("Use my own key") { app.useOwnKey() }
                            .buttonStyle(.plain)
                            .font(.ui(12, .medium))
                            .foregroundStyle(Palette.accentText)
                            .fixedSize()
                    }
                }
            }
            // What the note says is from the plan as last seen: look again as Start comes up.
            .task(id: app.usesPlan && model.kind != .practice) {
                if app.usesPlan, model.kind != .practice { await app.refreshPlan() }
            }
        } else {
            VStack(alignment: .leading, spacing: 18) {
                BeforeYouStart(model: model, app: app, readiness: readiness)
                HStack(spacing: 14) {
                    startRow(title: title)
                    if let line = SetupModel.waitingLine(readiness, downloading: app.speechDownloadsIfMade?.isDownloadingVoice == true) {
                        Text(line)
                            .font(.ui(12.5))
                            .foregroundStyle(Palette.label2)
                            .fixedSize(horizontal: false, vertical: true)
                    }
                }
            }
        }
    }

    private func startRow(title: String) -> some View {
        Button {
            guard canStart else { return }
            Task { await model.start() }
        } label: {
            HStack(spacing: 10) {
                Text(title)
                // Off reads as off: a neutral button, no shortcut hint.
                if canStart { KeyHint("⌘↩", style: .onAccent) }
            }
            .fixedSize()
        }
        .buttonStyle(.opengrind(canStart ? .primary : .secondary, .large))
        .keyboardShortcut(.return, modifiers: .command)
        // A disabled button's shortcut doesn't fire, so ⌘↩ waits too.
        .disabled(!canStart)
    }
}

/// "Before you start": what a Learn or Interview session still needs, one row each, with its fix
/// right there. A row goes when it is done; the box goes with the last one.
struct BeforeYouStart: View {
    /// The setup the rows are for; nil on a sheet with no speech, whose rows are only the models' (a Codebase room's).
    let model: SetupModel?
    let app: AppModel
    let readiness: SessionReadiness

    var body: some View {
        // Only the plan stands in the way: its compact choice, or its amber line, with no box around it.
        if !readiness.items.isEmpty, readiness.items.allSatisfy({ $0.fix.isPlanChoice }) {
            VStack(alignment: .leading, spacing: 10) {
                ForEach(readiness.items) { item in
                    if item.fix == .planSignIn {
                        PlanOrKeyStartChoice(app: app)
                    } else {
                        PlanUsedUpStartLine(app: app)
                    }
                }
            }
        } else {
            box
        }
    }

    private var box: some View {
        VStack(alignment: .leading, spacing: 0) {
            Text("Before you start")
                .font(.ui(13, .semibold))
                .foregroundStyle(Palette.label)
                .padding(.horizontal, 18)
                .padding(.top, 14)
            ForEach(Array(readiness.items.enumerated()), id: \.element.id) { index, item in
                if index > 0 { Hairline() }
                row(item)
            }
        }
        .frame(maxWidth: .infinity, alignment: .leading)
        .background(Palette.raised, in: RoundedRectangle(cornerRadius: 12, style: .continuous))
        // The voice models stand out: the box is the only way to a spoken session that sounds natural.
        .overlay(RoundedRectangle(cornerRadius: 12, style: .continuous)
            .strokeBorder(asksForVoice ? Palette.accentRing : Palette.line, lineWidth: asksForVoice ? 1.5 : 1))
        .animation(.spring(duration: 0.3, bounce: 0.1), value: readiness.items.map(\.id))
    }

    private var asksForVoice: Bool { readiness.item("voiceDownload") != nil }

    private func row(_ item: SessionReadiness.Item) -> some View {
        HStack(alignment: .firstTextBaseline, spacing: 10) {
            Image(systemName: item.id == "voiceDownload" ? "arrow.down.circle.fill" : "exclamationmark.triangle.fill")
                .font(.ui(11.5, .semibold))
                .foregroundStyle(item.id == "voiceDownload" ? Palette.accent : Palette.warning)
                .frame(width: 16)
            VStack(alignment: .leading, spacing: 4) {
                Text(item.title)
                    .font(.ui(13, .medium))
                    .foregroundStyle(Palette.label)
                    .fixedSize(horizontal: false, vertical: true)
                Text(reason(item))
                    .font(.ui(12))
                    .foregroundStyle(Palette.label2)
                    .fixedSize(horizontal: false, vertical: true)
                fix(item)
                    .padding(.top, 8)
            }
            .frame(maxWidth: .infinity, alignment: .leading)
        }
        .padding(.horizontal, 18)
        .padding(.vertical, 14)
    }

    private func reason(_ item: SessionReadiness.Item) -> String {
        guard case .voiceDownload(_, let bytes) = item.fix else { return item.reason }
        // While it runs the total is the run's, which doesn't shrink as models land.
        let total = if case .downloading(let progress) = app.speechDownloads.voice, progress.bytesTotal > 0 { progress.bytesTotal } else { bytes }
        let size = ByteCountFormatter.string(fromByteCount: total, countStyle: .file)
        guard let model else { return item.reason }
        return SessionReadiness.downloadWhy(mode: model.mode, speaker: model.speaksWithTeacher ? "teacher" : "interviewer", size: size)
    }

    @ViewBuilder private func fix(_ item: SessionReadiness.Item) -> some View {
        switch item.fix {
        case .chatKey(let account):
            VStack(alignment: .leading, spacing: 8) {
                APIKeyEntry(controller: app.keyController(account))
                    .frame(maxWidth: 440, alignment: .leading)
                HStack(spacing: 14) {
                    // The other way in, as plain as the key: the row becomes the plan's sign-in or purchase.
                    if app.offersPlan {
                        Button("Use the OpenGrind plan") { app.choosePlan(true) }
                            .buttonStyle(.opengrind(.secondary, .small))
                            .fixedSize()
                    }
                    Button("Use a model server instead") { app.showSettings(.models) }
                        .buttonStyle(.plain)
                        .font(.ui(12, .medium))
                        .foregroundStyle(Palette.accentText)
                        .fixedSize()
                }
            }
        case .planSignIn:
            planFix([PlanFixButton(title: "Sign in", kind: .primary) { app.requestSignIn("to use your plan") }])
        case .planBuy:
            // The offers and their prices, in the buy sheet over this one.
            planFix([PlanFixButton(title: "Choose a plan", kind: .primary) { app.openPlanBuy() }])
        case .planFixPayment:
            planFix([
                PlanFixButton(title: "Fix the payment", kind: .primary, page: .fixPayment) { Task { await app.managePlan() } },
                PlanFixButton(title: "Buy a pack", kind: .secondary) { app.openPlanBuy(.pack) }])
        case .planUsedUp:
            // The row is the only place this is said: it has the same choices the sheet would.
            planFix([PlanFixButton(title: "Buy a pack", kind: .primary) { app.openPlanBuy(.pack) }])
        case .planSignInAgain:
            planFix([PlanFixButton(title: "Sign in again", kind: .primary) { app.signInAgainForPlan() }], showsProblem: false)
        case .planRefused, .planNoAssistant:
            planFix([], showsProblem: false)
        case .planUpdateRequired:
            planFix(app.updater.canUpdate ? [PlanFixButton(title: "Update the app", kind: .primary) { app.updater.checkNow() }] : [], showsProblem: false)
        case .planUnknown(let checking):
            // Nothing to buy until the plan has answered: a subscriber could be sold a pack they don't need.
            planFix(checking ? [] : [PlanFixButton(title: "Try again", kind: .primary) { Task { await app.refreshPlan() } }], showsProblem: false)
        case .modelSettings:
            ChipFlow(spacing: 8) {
                Button("Open model settings") { app.showSettings(.models) }
                    .buttonStyle(.opengrind(.secondary, .small))
                    .fixedSize()
            }
        case .voiceDownload(_, let bytes):
            voiceDownload(bytes: bytes)
        case .microphoneDenied:
            ChipFlow(spacing: 8) {
                Button("Open privacy settings") { SystemSettings.openMicrophonePrivacy() }
                    .buttonStyle(.opengrind(.secondary, .small))
                    .fixedSize()
                switchToText
            }
        case .frameworkRuntime:
            ChipFlow(spacing: 8) {
                Button("Open language settings") { app.showSettings(.languages) }
                    .buttonStyle(.opengrind(.secondary, .small))
                    .fixedSize()
                // After an install: look for the runtimes again, then at the framework.
                Button("Check again") { Task { await checkRuntimeAgain() } }
                .buttonStyle(.opengrind(.ghost, .small))
                .fixedSize()
            }
        case .frameworkPackages(let packages):
            frameworkPackages(packages)
        case .toolchain:
            ChipFlow(spacing: 8) {
                Button("Open language settings") { app.showSettings(.languages) }
                    .buttonStyle(.opengrind(.secondary, .small))
                    .fixedSize()
                Button("Check again") { Task { await app.detectToolchains() } }
                    .buttonStyle(.opengrind(.ghost, .small))
                    .fixedSize()
            }
        case .assessmentTests(let checking):
            if !checking {
                ChipFlow(spacing: 8) {
                    Button("Try again") { if let model { Task { await app.loadAssessmentRun(model) } } }
                        .buttonStyle(.opengrind(.secondary, .small))
                        .fixedSize()
                }
            }
        }
    }

    /// The runtime row's Check again: the runtimes looked for again, then the framework.
    private func checkRuntimeAgain() async {
        await app.detectToolchains()
        if let codebase = model?.codebase { await app.refreshFramework(codebase) }
    }

    /// An app task's framework packages: Download, then the bytes as they come, then the row goes.
    @ViewBuilder private func frameworkPackages(_ packages: SessionReadiness.Framework.Packages) -> some View {
        switch packages {
        case .downloading(let received, let total):
            VStack(alignment: .leading, spacing: 6) {
                FillBar(value: total > 0 ? Double(received) / Double(total) : 0, height: 4)
                    .frame(maxWidth: 320)
                Text("Keeps going if you leave this page.")
                    .font(.ui(12))
                    .foregroundStyle(Palette.label3)
            }
            .accessibilityElement(children: .combine)
        case .missing(let bytes):
            ChipFlow(spacing: 8) {
                Button("Download \(ByteCountFormatter.string(fromByteCount: bytes, countStyle: .file))") {
                    if let sheet = model?.codebase { app.downloadFrameworkPackages(sheet) }
                }
                .buttonStyle(.opengrind(.primary, .small))
                .fixedSize()
            }
        case .failed:
            ChipFlow(spacing: 8) {
                Button("Retry") { if let sheet = model?.codebase { app.downloadFrameworkPackages(sheet) } }
                    .buttonStyle(.opengrind(.secondary, .small))
                    .fixedSize()
            }
        case .ready:
            EmptyView()
        }
    }

    /// The plan's fixes, and the way out: use your own key instead, which switches Settings → Models to your own keys.
    /// - Parameter showsProblem: the last plan request's words under the buttons; off where the row's own words already say it.
    private func planFix(_ fixes: [PlanFixButton], showsProblem: Bool = true) -> some View {
        VStack(alignment: .leading, spacing: 8) {
            ChipFlow(spacing: 8) {
                ForEach(Array(fixes.enumerated()), id: \.offset) { _, fix in
                    PlanPageButton(app: app, title: fix.title, kind: fix.kind, size: .small, page: fix.page, action: fix.action)
                }
                // On Setup this switches in place: the key row takes this one's place.
                Button(PlanFailureFix.ownKeyTitle(app)) { app.useOwnKey() }
                    .buttonStyle(.opengrind(fixes.isEmpty ? .primary : .secondary, .small))
                    .fixedSize()
            }
            if showsProblem, let problem = app.planProblem {
                Text(problem)
                    .font(.ui(12))
                    .foregroundStyle(Palette.warning)
                    .fixedSize(horizontal: false, vertical: true)
            }
        }
        // The check itself asks nothing; the row looks again when it appears and whenever the app comes back to the front, so a plan
        // bought in the browser is seen at once and Start isn't left blocked by what was last seen.
        .task { await app.refreshPlan() }
        .onReceive(NotificationCenter.default.publisher(for: NSApplication.didBecomeActiveNotification)) { _ in
            Task { await app.refreshPlan() }
        }
    }

    @ViewBuilder private func voiceDownload(bytes: Int64) -> some View {
        switch app.speechDownloads.voice {
        case .downloading(let progress):
            VStack(alignment: .leading, spacing: 6) {
                FillBar(value: progress.fraction, height: 4)
                    .frame(maxWidth: 320)
                Text("\(progress.bytesText). Keeps going if you leave this page.")
                    .font(.ui(12))
                    .foregroundStyle(Palette.label3)
                    .fixedSize(horizontal: false, vertical: true)
            }
            .accessibilityElement(children: .combine)
        case .failed(let problem):
            VStack(alignment: .leading, spacing: 8) {
                Text(problem.message)
                    .font(.ui(12))
                    .foregroundStyle(Palette.label)
                    .fixedSize(horizontal: false, vertical: true)
                ChipFlow(spacing: 8) {
                    // The download for this setup's models: carries on with the stopped run and adds what this mode needs.
                    Button("Retry") { app.startVoiceDownload(mode: model?.mode ?? .voice, voice: model?.voice) }
                        .buttonStyle(.opengrind(.secondary, .small))
                        .help(problem.detail)
                        .fixedSize()
                    switchToText
                }
            }
        case .idle, .finished:
            ChipFlow(spacing: 8) {
                Button("Download \(ByteCountFormatter.string(fromByteCount: bytes, countStyle: .file))") {
                    app.startVoiceDownload(mode: model?.mode ?? .voice, voice: model?.voice)
                }
                .buttonStyle(.opengrind(.primary, .small))
                .fixedSize()
                switchToText
            }
        }
    }

    private var switchToText: some View {
        Button("Switch to Text mode") {
            withAnimation(.spring(duration: 0.3, bounce: 0.12)) { model?.mode = .text }
        }
        .buttonStyle(.opengrind(.secondary, .small))
        .fixedSize()
    }
}

/// "Connecting…": three rows that tick off, then the room. Warnings and blockers stay on the card.
struct ConnectingCard: View {
    let model: SetupModel
    let app: AppModel

    var body: some View {
        let rows = ConnectingRow.rows(for: model.preparation ?? PreparationProgress(mode: model.mode), modelsName: app.modelsName(speaksWithTeacher: model.speaksWithTeacher))
        VStack(alignment: .leading, spacing: 10) {
            if isWaiting {
                // Still connecting: the orb breathes over what is happening and how far it has got.
                LoadingOrb(status: heading, detail: ConnectingRow.stepLine(rows), size: 26, compact: true, delay: 0)
            } else {
                HStack(spacing: 10) {
                    SamOrb(mood: isBlocked ? .idle : .thinking, size: 22, showsAura: false)
                    Text(heading)
                        .font(.ui(15, .semibold))
                        .tracking(-0.2)
                        .foregroundStyle(Palette.label)
                }
            }
            // Blocked before anything was prepared (the plan said no at the start): no checklist of steps that never ran.
            if model.preparation != nil || !isBlocked {
                let parts = ConnectingRow.speechParts(for: model.preparation ?? PreparationProgress(mode: model.mode))
                // While speech loads, a clock and its parts tick along under it, once a second: a slow computer can take a minute.
                if let started = model.preparationStarted, rows.contains(where: { $0.kind == .speech && $0.state == .running }) {
                    TimelineView(.periodic(from: started, by: 1)) { context in
                        rowList(rows, parts: parts, elapsed: context.date.timeIntervalSince(started))
                    }
                } else {
                    rowList(rows, parts: parts, elapsed: 0)
                }
            }
            footer
        }
        .padding(18)
        // Wide enough for its buttons on one line most of the time; they wrap past that.
        .frame(minWidth: 400, maxWidth: 520, alignment: .leading)
    }

    private var isBlocked: Bool {
        if case .blocked = model.stage { return true }
        return false
    }

    /// Still on its way to the room: reading the question, preparing or starting.
    private var isWaiting: Bool {
        switch model.stage {
        case .loading, .preparing, .starting: true
        default: false
        }
    }

    private var heading: String {
        switch model.stage {
        case .ready: "Ready, with a warning"
        case .blocked: "Can't start yet"
        case .starting: "Starting…"
        default: "Connecting…"
        }
    }

    private func rowList(_ rows: [ConnectingRow], parts: [ConnectingPart], elapsed: TimeInterval) -> some View {
        VStack(alignment: .leading, spacing: 0) {
            ForEach(Array(rows.enumerated()), id: \.element.id) { index, row in
                // One cause often fails several steps ("speech isn't available" fails the
                // voice and the stock lines); say it once.
                rowView(row, explains: !rows[..<index].contains { $0.reason == row.reason },
                        parts: ConnectingRow.showsParts(row, elapsed: elapsed) ? parts : [], elapsed: elapsed)
            }
        }
    }

    /// The row's title, and under it why it was skipped, warned or failed, wrapping. A row with `parts` shows its clock and lists them.
    private func rowView(_ row: ConnectingRow, explains: Bool, parts: [ConnectingPart] = [], elapsed: TimeInterval = 0) -> some View {
        VStack(alignment: .leading, spacing: 0) {
            HStack(spacing: 10) {
                icon(row.state).frame(width: 16)
                Text(row.title)
                    .font(.ui(13))
                    .foregroundStyle(row.state == .pending ? Palette.label3 : Palette.label)
                if !parts.isEmpty {
                    Spacer(minLength: 8)
                    Text(ConnectingRow.elapsedText(elapsed))
                        .font(.mono(11.5))
                        .monospacedDigit()
                        .foregroundStyle(Palette.label3)
                        .accessibilityLabel("\(Int(elapsed)) seconds so far")
                }
            }
            .frame(height: 28)
            if !parts.isEmpty {
                VStack(alignment: .leading, spacing: 0) {
                    ForEach(parts) { part in
                        HStack(spacing: 8) {
                            icon(part.state).scaleEffect(0.85).frame(width: 14)
                            Text(part.title)
                                .font(.ui(12))
                                .foregroundStyle(part.state == .pending ? Palette.label3 : Palette.label2)
                            if let percent = part.percent {
                                Spacer(minLength: 8)
                                Text("\(percent)%")
                                    .font(.mono(11))
                                    .monospacedDigit()
                                    .foregroundStyle(Palette.label3)
                            }
                        }
                        .frame(height: 23)
                    }
                }
                .padding(.leading, 26)
                .padding(.bottom, 4)
            }
            if let detail = detail(row.state, explains: explains) {
                Text(detail)
                    .font(.ui(12))
                    .foregroundStyle(row.state == .skipped(detail) ? Palette.label3 : Palette.label2)
                    .padding(.leading, 26)
                    .padding(.bottom, 6)
                    .fixedSize(horizontal: false, vertical: true)
                    .textSelection(.enabled)
            }
        }
    }

    private func detail(_ state: ConnectingRow.State, explains: Bool) -> String? {
        switch state {
        case .skipped(let why): why
        case .warning(let why) where explains, .failed(let why) where explains: why
        default: nil
        }
    }

    @ViewBuilder private func icon(_ state: ConnectingRow.State) -> some View {
        switch state {
        case .pending: Image(systemName: "circle").foregroundStyle(Palette.glyph3)
        case .running: ProgressView().controlSize(.mini)
        case .done: Image(systemName: "checkmark.circle.fill").foregroundStyle(Palette.positive)
        case .skipped: Image(systemName: "minus.circle").foregroundStyle(Palette.label3)
        case .warning: Image(systemName: "exclamationmark.triangle.fill").foregroundStyle(Palette.warning)
        case .failed: Image(systemName: "exclamationmark.triangle.fill").foregroundStyle(Palette.warning)
        }
    }

    @ViewBuilder private var footer: some View {
        switch model.stage {
        case .loading, .preparing:
            HStack {
                Spacer()
                Button("Cancel") { Task { await model.cancel() } }
                    .buttonStyle(.secondary)
                    .keyboardShortcut(.cancelAction)
            }
        case .ready:
            HStack(spacing: 8) {
                Spacer()
                Button("Cancel") { Task { await model.cancel() } }
                    .buttonStyle(.secondary)
                    .keyboardShortcut(.cancelAction)
                Button {
                    Task { await model.startAnyway() }
                } label: {
                    HStack(spacing: 8) {
                        Text(StartArea.startTitle(model.kind))
                        KeyHint("↩", style: .onAccent)
                    }
                    .fixedSize()
                }
                .buttonStyle(.primary)
                // Return, as the sheet's own Start.
                .keyboardShortcut(.defaultAction)
            }
        case .blocked(let blocker):
            BlockerActions(model: model, app: app, blocker: blocker, showsMessage: !ConnectingRow.rows(for: model.preparation ?? PreparationProgress(mode: model.mode)).contains { $0.reason == blocker.message })
        default:
            EmptyView()
        }
    }
}

/// The ways out of a blocker: text mode, Settings, the speech download, privacy settings. They
/// wrap onto a second line rather than cut a label short.
private struct BlockerActions: View {
    let model: SetupModel
    let app: AppModel
    let blocker: SessionBlocker
    var showsMessage = true

    var body: some View {
        VStack(alignment: .leading, spacing: 10) {
            if showsMessage {
                Text(blocker.message(offersPlan: app.offersPlan))
                    .font(.ui(12.5))
                    .foregroundStyle(Palette.label)
                    .fixedSize(horizontal: false, vertical: true)
                    .textSelection(.enabled)
            }
            ChipFlow(spacing: 8) {
                if blocker.textModeWouldHelp {
                    Button("Continue in text mode") { Task { await model.continueInTextMode() } }
                        .buttonStyle(.primary)
                        .fixedSize()
                }
                switch blocker {
                case .missingAPIKey, .apiKeyRejected:
                    if app.offersPlan {
                        // Back to the choices, where the plan's own row (sign in, buy) takes the key's place.
                        Button("Use the OpenGrind plan") {
                            app.choosePlan(true)
                            Task { await model.cancel() }
                        }
                        .buttonStyle(.secondary)
                        .fixedSize()
                    }
                    Button("Open settings") { app.showSettings(.keys) }.buttonStyle(.secondary).fixedSize()
                case .plan(let failure):
                    PlanFailureFix(app: app, failure: failure, size: .medium)
                case .modelConfiguration:
                    Button("Open settings") { app.showSettings(.models) }.buttonStyle(.secondary).fixedSize()
                case .speechModelsMissing(let models) where !Set(models).isSubset(of: SpeechStack.Model.essential):
                    // A recogniser chosen in Settings, which the voice download doesn't fetch.
                    Button("Open voice settings") { app.showSettings(.voice) }.buttonStyle(.secondary).fixedSize()
                case .speechModelsMissing, .speechModelsFailed:
                    // Starts the download and goes back to the choices, where Before you start shows it.
                    Button("Download speech models") { Task { await model.downloadVoiceInstead() } }
                        .buttonStyle(.secondary)
                        .fixedSize()
                case .microphoneDenied:
                    Button("Open privacy settings") { SystemSettings.openMicrophonePrivacy() }
                        .buttonStyle(.secondary)
                        .fixedSize()
                case .modelsUnavailable(let problems):
                    // Picking a model saves it and starts again; the other roles' lists are cached.
                    ForEach(problems, id: \.role) { problem in
                        ModelSwitchDropdown(
                            app: app, role: problem.role, current: problem.choice,
                            title: problems.count > 1 ? "Switch \(problem.role.displayName.lowercased())" : "Switch model"
                        ) { _ in Task { await model.start() } }
                        .fixedSize()
                    }
                case .speechUnavailable, .setupFailed:
                    EmptyView()
                }
                // A plan that only needs a moment: Try again leads, and the person's own key is the other way on.
                if case .plan(let failure) = blocker, PlanFailureFix.isTemporary(failure) {
                    Button("Try again") { Task { await model.start() } }.buttonStyle(.primary).fixedSize()
                    Button(PlanFailureFix.ownKeyTitle(app)) { app.useOwnKey() }.buttonStyle(.secondary).fixedSize()
                } else {
                    Button("Try again") { Task { await model.start() } }.buttonStyle(.secondary).fixedSize()
                }
                Button("Cancel") { Task { await model.cancel() } }
                    .buttonStyle(.ghost)
                    .keyboardShortcut(.cancelAction)
                    .fixedSize()
            }
        }
        .padding(.top, 4)
    }
}

/// A sheet's top: title and a line under it on the left, actions on the right.
struct SheetHeader<Actions: View>: View {
    let title: String
    var subtitle: String?
    @ViewBuilder var actions: Actions

    var body: some View {
        HStack(alignment: .center, spacing: 12) {
            VStack(alignment: .leading, spacing: 3) {
                Text(title)
                    .display(19, .bold)
                    .foregroundStyle(Palette.label)
                if let subtitle {
                    Text(subtitle)
                        .font(.ui(12.5))
                        .foregroundStyle(Palette.label2)
                }
            }
            Spacer()
            actions
        }
        .padding(.horizontal, 22)
        .padding(.vertical, 18)
    }
}

extension Text {
    /// Inline Markdown (code spans, emphasis) with line breaks kept. Statements are drawn by
    /// `StatementView` now, which understands blocks too; this stays for short inline text.
    init(markdown: String) {
        let options = AttributedString.MarkdownParsingOptions(interpretedSyntax: .inlineOnlyPreservingWhitespace)
        self.init((try? AttributedString(markdown: markdown, options: options)) ?? AttributedString(markdown))
    }
}

/// A Codebase question's practice kept unfinished, at the top of its start sheet: what it is and how far it got, with Resume practice.
/// Start over it asks here first, and Throw away and start is the only way a kept practice goes.
struct CodebaseResumeCard: View {
    let model: SetupModel
    let app: AppModel
    @Bindable var codebase: CodebaseStartModel
    let kept: CodebaseKept

    var body: some View {
        let shape = RoundedRectangle(cornerRadius: 12, style: .continuous)
        VStack(alignment: .leading, spacing: 10) {
            HStack(alignment: .firstTextBaseline, spacing: 10) {
                Image(systemName: "pause.circle.fill")
                    .font(.system(size: 15))
                    .foregroundStyle(Palette.accent)
                VStack(alignment: .leading, spacing: 3) {
                    Text("Unfinished practice")
                        .font(.ui(13.5, .semibold))
                        .foregroundStyle(Palette.label)
                    Text(Format.keptLine(format: kept.format, resume: kept.resume))
                        .font(.ui(12))
                        .foregroundStyle(Palette.label2)
                        .fixedSize(horizontal: false, vertical: true)
                }
                Spacer(minLength: 10)
                if !codebase.asksToDiscard {
                    Button("Resume practice") { app.resumeCodebase(kept, sheet: codebase) }
                        .buttonStyle(.opengrind(.primary, .small))
                        .disabled(codebase.isStarting)
                        .accessibilityIdentifier("resume-practice")
                }
            }
            if codebase.asksToDiscard {
                Text("Starting fresh throws this practice away: its files, answers and chat. It can't be brought back.")
                    .font(.ui(12.5))
                    .foregroundStyle(Palette.label)
                    .fixedSize(horizontal: false, vertical: true)
                HStack(spacing: 8) {
                    Spacer(minLength: 0)
                    Button("Keep it") { codebase.asksToDiscard = false }
                        .buttonStyle(.opengrind(.secondary, .small))
                    Button("Throw away and start") {
                        Task {
                            await app.discardKeptCodebase(on: codebase)
                            if codebase.kept == nil { await model.start() }
                        }
                    }
                    .buttonStyle(.opengrind(.danger, .small))
                }
            }
        }
        .padding(.horizontal, 14)
        .padding(.vertical, 12)
        .frame(maxWidth: .infinity, alignment: .leading)
        .background(Palette.raised, in: shape)
        .overlay(shape.strokeBorder(codebase.asksToDiscard ? Palette.negative.opacity(0.6) : Palette.line, lineWidth: 1))
        .animation(.spring(duration: 0.25, bounce: 0.1), value: codebase.asksToDiscard)
    }
}
