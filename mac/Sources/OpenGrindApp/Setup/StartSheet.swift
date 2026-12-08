import AppKit
import OpenGrindCore
import OpenGrindSession
import SwiftUI

/// The one sheet that starts every session on every question: the session, the format where the question has
/// formats, the language, how an interview runs, what is still missing with its fix in place, and Start on Return. Nothing about
/// the question itself: its page is right behind.
struct StartSheet: View {
    @Bindable var model: SetupModel
    @Bindable var app: AppModel

    static let width: CGFloat = 640
    /// The middle's own height, and the header's and footer's together: the middle scrolls when the three don't fit the window.
    @State private var bodyHeight: CGFloat = 0
    @State private var chromeHeight: CGFloat = 0
    /// The window's height for content, which a sheet can't grow past.
    @State private var windowHeight: CGFloat = 0

    /// How tall the middle may be: all of it when it fits, else what the window leaves under the header and over the footer.
    nonisolated static func middleHeight(content: CGFloat, chrome: CGFloat, window: CGFloat) -> CGFloat {
        guard window > 0 else { return content }
        return min(content, max(160, window - chrome - 24))
    }

    var body: some View {
        // Read here so every key, plan, download and setting it depends on is observed.
        let readiness = model.readiness(in: app)
        let canStart = model.canStart(readiness)
        VStack(alignment: .leading, spacing: 0) {
            VStack(spacing: 0) {
                header
                Hairline()
            }
            .onGeometryChange(for: CGFloat.self) { $0.size.height } action: { headerHeight = $0 }
            ScrollView {
                middle(readiness: readiness)
                    .onGeometryChange(for: CGFloat.self) { $0.size.height } action: { bodyHeight = $0 }
            }
            .scrollBounceBehavior(.basedOnSize)
            .frame(height: Self.middleHeight(content: bodyHeight, chrome: chromeHeight, window: windowHeight))
            if !isConnecting {
                VStack(spacing: 0) {
                    Hairline()
                    footer(readiness: readiness, canStart: canStart)
                }
                .onGeometryChange(for: CGFloat.self) { $0.size.height } action: { footerHeight = $0 }
            }
        }
        .onChange(of: headerHeight + (isConnecting ? 0 : footerHeight), initial: true) { _, total in chromeHeight = total }
        .onAppear { windowHeight = Self.contentHeight(of: app.libraryWindow) }
        .onReceive(NotificationCenter.default.publisher(for: NSWindow.didResizeNotification)) { note in
            if let window = note.object as? NSWindow, window === app.libraryWindow { windowHeight = Self.contentHeight(of: window) }
        }
        .modifier(sheetModifiers(readiness: readiness))
    }

    @State private var headerHeight: CGFloat = 0
    @State private var footerHeight: CGFloat = 0

    static func contentHeight(of window: NSWindow?) -> CGFloat {
        window.map { $0.contentLayoutRect.height } ?? 0
    }

    /// The session, format and option rows, Before you start, a failure or the key check's note, and the Connecting card.
    private func middle(readiness: SessionReadiness) -> some View {
            VStack(alignment: .leading, spacing: 18) {
                if model.kind == .practice, let codebase = model.codebase, let kept = codebase.kept, !isConnecting {
                    CodebaseResumeCard(model: model, app: app, codebase: codebase, kept: kept)
                }
                sessionAndFormat
                options
                    .disabled(model.isBusy)
                if model.needsModels ? !readiness.isReady : readiness.blocksEveryStart, !isConnecting {
                    BeforeYouStart(model: model, app: app, readiness: readiness)
                }
                if let failure {
                    Label(failure, systemImage: "exclamationmark.triangle.fill")
                        .font(.ui(12.5))
                        .foregroundStyle(Palette.negative)
                        .textSelection(.enabled)
                        .fixedSize(horizontal: false, vertical: true)
                }
                if let note = model.keyCheckNote {
                    Label(note, systemImage: "wifi.exclamationmark")
                        .font(.ui(12))
                        .foregroundStyle(Palette.label3)
                        .fixedSize(horizontal: false, vertical: true)
                }
                if isConnecting {
                    ConnectingCard(model: model, app: app)
                        .frame(maxWidth: .infinity, alignment: .leading)
                        .background(Palette.raised, in: RoundedRectangle(cornerRadius: 12, style: .continuous))
                        .overlay(RoundedRectangle(cornerRadius: 12, style: .continuous).strokeBorder(Palette.line, lineWidth: 1))
                        .transition(.opacity.combined(with: .offset(y: -6)))
                }
            }
            .padding(.horizontal, 22)
            .padding(.top, 18)
            .padding(.bottom, 20)
            .frame(width: Self.width, alignment: .leading)
    }

    private func sheetModifiers(readiness: SessionReadiness) -> SheetBehaviour {
        SheetBehaviour(model: model, app: app, readiness: readiness)
    }
}

/// What the start sheet does around its content: its size and colour, its animations, the languages and plan it reads, and the
/// sheets it opens over itself (the dossier, and the sign-in, plan and key sheets its fixes ask for, which can't show from the
/// window while it is up).
private struct SheetBehaviour: ViewModifier {
    @Bindable var model: SetupModel
    @Bindable var app: AppModel
    let readiness: SessionReadiness

    func body(content: Content) -> some View {
        content
        .frame(width: StartSheet.width, alignment: .leading)
        .background(Palette.panel)
        .animation(.spring(duration: 0.3, bounce: 0.1), value: model.kind)
        .animation(.spring(duration: 0.3, bounce: 0.1), value: model.mode)
        .animation(.spring(duration: 0.3, bounce: 0.1), value: model.stage)
        .animation(.spring(duration: 0.3, bounce: 0.1), value: readiness.items.map(\.id))
        .onAppear { model.route.start() }
        .onDisappear {
            model.meter.stop()
            model.route.stop()
        }
        .task {
            if model.run != nil {
                await app.loadAssessmentRun(model)
            } else if let codebase = model.codebase {
                await app.loadStartLanguages(codebase)
            }
        }
        .task(id: app.usesPlan && model.needsModels) { if app.usesPlan, model.needsModels { await app.refreshPlan() } }
        .onChange(of: app.toolchains) { _, report in
            if let report { model.toolchainsDetected(report) }
        }
        .onChange(of: readiness) { old, new in
            Task { await model.readinessChanged(from: old, to: new) }
        }
        .sheet(item: Binding(get: { model.inspectedDossier }, set: { model.inspectedDossier = $0 })) { dossier in
            DossierInspector(dossier: dossier)
        }
        .accountSheets(app: app, over: .startSheet)
    }
}

extension StartSheet {
    // MARK: - Parts

    /// The Connecting card has the sheet's way out while it is up; the footer's buttons would only repeat it.
    private var isConnecting: Bool {
        switch model.stage {
        case .loading, .preparing, .starting, .ready, .blocked: true
        case .choosing, .failed: false
        }
    }

    private var failure: String? {
        if case .failed(let message) = model.stage { return message }
        return model.codebase?.failure
    }

    /// The question's name (or the mystery's), its difficulty, and for a named Learn or Interview the interviewer's notes.
    private var header: some View {
        HStack(alignment: .center, spacing: 12) {
            VStack(alignment: .leading, spacing: 4) {
                HStack(alignment: .center, spacing: 10) {
                    Text(model.title)
                        .display(19, .bold)
                        .foregroundStyle(Palette.label)
                        .lineLimit(1)
                        .truncationMode(.tail)
                        .help(model.title)
                    if model.run != nil {
                        EmptyView()
                    } else if let level = model.designLevel {
                        DifficultyPill(difficulty: level)
                    } else {
                        DifficultyPill(difficulty: model.entry.difficulty)
                    }
                    if !model.isRandom, model.codebase?.entry.offersAI == true { WithAIMark() }
                }
                if model.run != nil {
                    Text(SetupModel.runParts)
                        .font(.ui(12))
                        .foregroundStyle(Palette.label2)
                } else if model.isRandom {
                    Text("\(model.interviewerName) presents the problem when the interview starts, as in a real one.")
                        .font(.ui(12))
                        .foregroundStyle(Palette.label2)
                }
            }
            Spacer(minLength: 12)
            if model.offersNotes {
                Button("Interviewer's notes") { Task { await model.inspectDossier() } }
                    .buttonStyle(.opengrind(.ghost, .small, flush: .trailing))
                    .help("The interviewer's private notes: solutions, hints, tests. Reading it spoils the problem.")
                    .disabled(model.isBusy)
            }
        }
        .padding(.horizontal, 22)
        .padding(.top, 16)
        .padding(.bottom, 14)
    }

    /// The session tiles, then the format tiles.
    @ViewBuilder private var sessionAndFormat: some View {
        if model.kinds.count > 1 {
            group("Session") {
                SessionKindTiles(
                    selection: $model.kind, interviewer: model.interviewerName, kinds: model.kinds, layout: .inline,
                    detail: { kind in Self.sessionDetail(kind, model: model) }, unavailable: model.kindUnavailable)
            }
            .disabled(model.isBusy)
        }
        if model.hasFormats {
            group("Format") {
                FormatTiles(model: model)
            }
            .disabled(model.isBusy)
        }
    }

    private func group(_ title: String, @ViewBuilder content: () -> some View) -> some View {
        VStack(alignment: .leading, spacing: 8) {
            SectionLabel(title)
            content()
        }
    }

    /// The rows that apply to this session, in one card: the language, the length and strictness (an interview's) or the teaching style (a design lesson's), how to talk, the voice and
    /// audio when it talks, and Fast or Strong. Practice in one language has none, and no card.
    @ViewBuilder private var options: some View {
        let rows = optionRows
        if !rows.isEmpty {
            VStack(alignment: .leading, spacing: 0) {
                ForEach(Array(rows.enumerated()), id: \.element) { index, row in
                    if index > 0 { Hairline() }
                    optionRow(row)
                }
            }
            .background(Palette.raised, in: RoundedRectangle(cornerRadius: 12, style: .continuous))
            .overlay(RoundedRectangle(cornerRadius: 12, style: .continuous).strokeBorder(Palette.line, lineWidth: 1))
        }
    }

    private enum Row: Hashable { case language, framework, length, strictness, teaching, talk, voice, audio, model }

    private var optionRows: [Row] {
        var rows: [Row] = []
        let languages = model.languages
        if languages.count > 1 { rows.append(.language) }
        if model.codebase.map({ $0.frameworks.count > 1 }) == true { rows.append(.framework) }
        if let codebase = model.codebase {
            if codebase.format.assistant?.strongOnRequest == true { rows.append(.model) }
            if model.kind == .interview {
                rows.append(.talk)
                if model.codebaseMode == .voice { rows += [.voice, .audio] }
            }
            return rows
        }
        guard model.kind != .practice else { return rows }
        if model.kind == .interview {
            rows += [.length, .strictness]
        }
        if model.offersTeachingStyle { rows.append(.teaching) }
        rows.append(.talk)
        if model.mode != .text { rows += [.voice, .audio] }
        return rows
    }

    @ViewBuilder private func optionRow(_ row: Row) -> some View {
        switch row {
        case .language:
            ChoiceRow("Language", compact: true) { languageTrack }
        case .framework:
            if let codebase = model.codebase, let first = codebase.frameworks.first {
                ChoiceRow("Framework", compact: true) {
                    ChoiceTrack(options: codebase.frameworks, selection: Binding(get: { codebase.framework ?? first }, set: { app.chooseFramework($0, on: codebase) }),
                                title: \.title)
                }
            }
        case .length:
            ChoiceRow("Length", compact: true) {
                if model.isBuild {
                    // A Build round has the length of its format.
                    Text("\(Int(model.buildFormat.minutes)) min, the round's own length")
                        .font(.ui(12.5))
                        .foregroundStyle(Palette.label2)
                } else {
                    ChoiceTrack(options: SetupModel.durations, selection: $model.durationMinutes, title: { "\(Int($0)) min" })
                }
            }
        case .strictness:
            ChoiceRow("Interviewer", compact: true) {
                HStack(spacing: 14) {
                    ChoiceTrack(options: Strictness.allCases, selection: $model.strictness, title: Format.strictness)
                    Text(Format.strictnessDetail(model.strictness))
                        .font(.ui(11.5))
                        .foregroundStyle(Palette.label3)
                        .lineLimit(2)
                        .fixedSize(horizontal: false, vertical: true)
                        .contentTransition(.opacity)
                        .animation(.easeOut(duration: 0.2), value: model.strictness)
                }
            }
        case .teaching:
            ChoiceRow("Teaching", compact: true) {
                HStack(spacing: 14) {
                    ChoiceTrack(options: TeachingStyle.allCases, selection: $model.teaching, title: Format.teaching)
                    Text(Format.teachingDetail(model.teaching, teacher: model.interviewerName))
                        .font(.ui(11.5))
                        .foregroundStyle(Palette.label3)
                        .lineLimit(2)
                        .fixedSize(horizontal: false, vertical: true)
                        .contentTransition(.opacity)
                        .animation(.easeOut(duration: 0.2), value: model.teaching)
                }
            }
        case .talk:
            // One track for every interview: aloud (voice), typed with a spoken interviewer, or typed. A Codebase Interview is aloud
            // or typed, and aloud you can still type there.
            let codebase = model.codebase != nil
            let options = codebase ? [IOMode.voice, .text] : model.offeredModes
            let needsDownload = modesNeedingDownload
            ChoiceRow("Talk", compact: true) {
                HStack(spacing: 14) {
                    ChoiceTrack(
                        options: options, selection: codebase ? Binding(get: { model.codebaseMode }, set: { model.mode = $0 }) : $model.mode,
                        title: Format.mode, isEnabled: { model.availableModes.contains($0) },
                        help: { mode in
                            !model.availableModes.contains(mode) ? "The demo has no audio: text only."
                                : needsDownload.contains(mode) ? "Its speech models aren't on this Mac yet. They download once, under Before you start." : nil
                        })
                    Text(codebase ? (model.codebaseMode == .text ? "Type both ways" : "Talk both ways; you can still type")
                         : Format.modeDetail(model.mode, interviewer: model.interviewerName))
                        .font(.ui(11.5))
                        .foregroundStyle(Palette.label3)
                        .lineLimit(2)
                        .fixedSize(horizontal: false, vertical: true)
                }
            }
        case .voice:
            ChoiceRow("Voice", compact: true) {
                VoicePicker(
                    voice: $model.voice, app: app, interviewer: model.interviewerName,
                    // Before you start already offers these files, once.
                    offersDownload: model.readiness(in: app).item("voiceDownload") == nil)
            }
        case .audio:
            ChoiceRow("Audio", compact: true) { AudioCheck(model: model) }
        case .model:
            if let codebase = model.codebase {
                ChoiceRow("Assistant", compact: true) {
                    HStack(spacing: 14) {
                        ChoiceTrack(options: CodebaseAssistantModel.allCases, selection: Binding(get: { codebase.model }, set: { codebase.model = $0 }),
                                    title: { $0 == .fast ? "Fast" : "Strong" })
                        Text("You can switch in the room. Strong uses more of the plan, or of your key's spend.")
                            .font(.ui(11.5))
                            .foregroundStyle(Palette.label3)
                            .lineLimit(2)
                            .fixedSize(horizontal: false, vertical: true)
                    }
                }
            }
        }
    }

    @ViewBuilder private var languageTrack: some View {
        if let codebase = model.codebase, model.run == nil {
            let languages = codebase.languages
            ChoiceTrack(options: languages, selection: Binding(get: { codebase.language ?? languages[0] }, set: { codebase.language = $0 }),
                        title: \.displayName)
        } else {
            ChoiceTrack(
                options: CodeLanguage.programming, selection: $model.language, title: \.displayName,
                isEnabled: { language in app.toolchains.map { $0.runnable.contains(language) } ?? true },
                help: { language in
                    app.toolchains.map { $0.runnable.contains(language) } == false
                        ? "\(language.displayName) isn't installed on this Mac (Settings → Languages)" : nil
                })
        }
    }

    /// The voice modes that can't run yet because their speech models aren't on this Mac. None in the demo (text only), and none
    /// known while nothing has made the speech stack: a typed session never makes it just to hint at a download.
    private var modesNeedingDownload: Set<IOMode> {
        guard !app.options.demo, model.kind != .practice else { return [] }
        return Set([IOMode.voice, .textInVoiceOut].filter {
            !(app.missingVoiceModelsIfKnown(mode: $0, voice: model.voice) ?? []).isEmpty
        })
    }

    // MARK: - Footer

    /// What Start waits for, or the plan's line, on the left; Cancel and Start on the right, as a Mac sheet has them.
    private func footer(readiness: SessionReadiness, canStart: Bool) -> some View {
        HStack(spacing: 10) {
            if let line = footnote(readiness: readiness, canStart: canStart) {
                Text(line)
                    .font(.ui(12))
                    .foregroundStyle(Palette.label3)
                    .lineLimit(2)
                    .fixedSize(horizontal: false, vertical: true)
            }
            if canStart, model.codebase == nil { planSwitch }
            Spacer(minLength: 12)
            Button("Cancel") { app.closeStartSheet() }
                .buttonStyle(.opengrind(.secondary, .medium))
                .keyboardShortcut(.cancelAction)
                .disabled(model.codebase?.isStarting == true)
            Button {
                guard canStart else { return }
                Task { await model.start() }
            } label: {
                HStack(spacing: 8) {
                    if model.isBusy { ProgressView().controlSize(.small).tint(Palette.onAccent) }
                    Text(startTitle)
                    if canStart, !model.isBusy { KeyHint("↩", style: .onAccent) }
                }
                .fixedSize()
            }
            .buttonStyle(.opengrind(canStart ? .primary : .secondary, .medium))
            .keyboardShortcut(.defaultAction)
            // A disabled button's shortcut doesn't fire, so Return waits too.
            .disabled(!canStart || model.isBusy)
        }
        .padding(.horizontal, 22)
        .padding(.vertical, 14)
        .background(Palette.sunken.opacity(0.5))
    }

    private func footnote(readiness: SessionReadiness, canStart: Bool) -> String? {
        if !canStart {
            // The plan's own row in the box above says it all, with its buttons.
            if readiness.items.allSatisfy({ $0.fix.isPlanChoice }) { return nil }
            return SetupModel.waitingLine(readiness, downloading: app.speechDownloadsIfMade?.isDownloadingVoice == true)
        }
        if model.codebase != nil {
            return model.kind == .practice && model.codebase?.format.withAI == true ? app.codebasePlanNote() : nil
        }
        return app.planStartNote(kind: model.kind) ?? app.ownKeyStartNote(kind: model.kind)
    }

    /// Beside the AI line: "Use my own key" on the plan, "Use my plan" on a key while a plan with use is there.
    @ViewBuilder private var planSwitch: some View {
        if app.planStartNote(kind: model.kind) != nil {
            Button("Use my own key") { app.useOwnKey() }
                .buttonStyle(.plain)
                .font(.ui(12, .medium))
                .foregroundStyle(Palette.accentText)
                .fixedSize()
        } else if app.ownKeyStartNote(kind: model.kind) != nil {
            Button("Use my plan") { app.choosePlan(true) }
                .buttonStyle(.plain)
                .font(.ui(12, .medium))
                .foregroundStyle(Palette.accentText)
                .fixedSize()
        }
    }

    private var startTitle: String {
        if failure != nil { return "Try again" }
        if model.run != nil { return "Start" }
        if model.kind == .practice, model.codebase?.kept != nil { return "Start fresh" }
        if model.kind == .practice, model.isBuild, app.buildDrafts.exists(question: model.entry.id, format: model.buildFormat, language: model.language) {
            return "Continue"
        }
        return StartArea.startTitle(model.kind)
    }

    /// A Codebase question's Practice says whether an assistant is in the room.
    static func sessionDetail(_ kind: SessionKind, model: SetupModel) -> String? {
        guard kind == .practice, let codebase = model.codebase else { return nil }
        return codebase.format.withAI ? "You, the tests and an AI assistant" : "Just you and the tests, no AI"
    }
}

/// A question's formats as tiles in one row: the name with the With AI sparkles, one line on what it is,
/// and "Practice only" on a round alone where the question has an Interview at all. In an Interview those are off.
private struct FormatTiles: View {
    @Bindable var model: SetupModel

    var body: some View {
        HStack(spacing: 8) {
            if let codebase = model.codebase {
                ForEach(codebase.entry.codebaseFormats, id: \.self) { format in
                    FormatTile(title: format.title, detail: Self.about(format, phases: codebase.phases.filter(format.runs).map(\.kind)),
                               withAI: format.withAI,
                               practiceOnly: model.entry.supports(.interview) && SetupModel.isPracticeOnly(format), selected: codebase.format == format,
                               enabled: !(model.kind == .interview && SetupModel.isPracticeOnly(format))) {
                        model.choose(format)
                    }
                }
            } else {
                ForEach(model.entry.formats, id: \.self) { format in
                    FormatTile(title: format.title, detail: Self.about(format), withAI: false,
                               practiceOnly: model.entry.supports(.interview) && SetupModel.isPracticeOnly(format), selected: model.buildFormat == format,
                               enabled: !(model.kind == .interview && SetupModel.isPracticeOnly(format))) {
                        model.choose(format)
                    }
                }
            }
        }
        // Tiles in a row keep one height when a line takes two.
        .fixedSize(horizontal: false, vertical: true)
    }

    /// One line on what a format is: the phases it runs, once the question is read (an app task may have no scale phase, or no
    /// build), and what its assistant may do. The assistant looks things up in the files; it doesn't read them all.
    static func about(_ format: CodebaseFormat, phases: [CodebasePhaseKind] = []) -> String {
        switch format {
        case .inheritedProject: "\(steps(phases, else: "Fix, build, then scale")), with an assistant that looks things up in the files."
        case .codeReading: "\(steps(phases, else: "Explain the code, fix it, then make it faster"))."
        case .assessment: "\(steps(phases, else: "Fix and build")), then Submit. Hints and explanations only, no fixes."
        case .onYourOwn: "The same project with no assistant."
        }
    }

    /// "Fix, build, then scale" from the phases' kinds, in order; `fallback` before the question is read.
    static func steps(_ phases: [CodebasePhaseKind], else fallback: String) -> String {
        var words: [String] = []
        for kind in phases {
            let word = switch kind {
            case .fix: "fix"
            case .build: "build"
            case .scale: "scale"
            case .speedUp: "make it faster"
            case .explain: "explain the code"
            }
            if !words.contains(word) { words.append(word) }
        }
        guard let first = words.first else { return fallback }
        let line = words == ["fix"] ? "fix the bugs" : words.count == 1 ? first
            : words.count == 2 && phases.last != .scale && phases.last != .speedUp ? "\(first) and \(words[1])"
            : words.dropLast().joined(separator: ", ") + ", then " + words[words.count - 1]
        return line.prefix(1).uppercased() + line.dropFirst()
    }

    static func about(_ format: BuildFormat) -> String {
        switch format {
        case .implementation: "Working code, with requirements released stage by stage."
        case .machineCoding: "A written spec alone, then a live change."
        case .classic: "Talk and sketch from a vague prompt. Tests don't decide."
        }
    }

    private struct FormatTile: View {
        let title: String
        let detail: String
        let withAI: Bool
        let practiceOnly: Bool
        let selected: Bool
        let enabled: Bool
        let action: () -> Void
        @State private var hovering = false

        var body: some View {
            let shape = RoundedRectangle(cornerRadius: 10, style: .continuous)
            Button {
                withAnimation(.spring(duration: 0.3, bounce: 0.12)) { action() }
            } label: {
                VStack(alignment: .leading, spacing: 3) {
                    HStack(spacing: 5) {
                        if withAI {
                            Image(systemName: "sparkles").font(.ui(10.5, .semibold)).foregroundStyle(Palette.violet)
                        }
                        Text(title)
                            .font(.ui(12.5, .semibold))
                            .foregroundStyle(Palette.label)
                            .lineLimit(1)
                    }
                    Text(detail)
                        .font(.ui(11.5))
                        .foregroundStyle(Palette.label3)
                        .lineLimit(3)
                        .fixedSize(horizontal: false, vertical: true)
                    Spacer(minLength: 0)
                    if practiceOnly {
                        Text("Practice only")
                            .font(.ui(10.5, .medium))
                            .foregroundStyle(Palette.label3)
                            .padding(.top, 4)
                    }
                }
                .padding(.horizontal, 12)
                .padding(.vertical, 10)
                .frame(maxWidth: .infinity, maxHeight: .infinity, alignment: .topLeading)
                .background(Palette.panel, in: shape)
                .overlay(shape.strokeBorder(selected ? Palette.accent : hovering && enabled ? Palette.glyph3 : Palette.line2, lineWidth: selected ? 1.5 : 1))
                .background(shape.inset(by: -4).fill(selected ? Palette.accentTint : .clear))
                .contentShape(shape)
                .opacity(enabled ? 1 : 0.45)
            }
            .buttonStyle(.plain)
            .disabled(!enabled)
            .onHover { hovering = $0 }
            .help(enabled ? detail : "A round alone, so it has no interview.")
            .accessibilityLabel(withAI ? "\(title), with AI" : title)
            .accessibilityHint(detail)
            .accessibilityAddTraits(selected ? .isSelected : [])
        }
    }
}
