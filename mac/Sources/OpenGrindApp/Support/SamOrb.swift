import AppKit
import OpenGrindAudio
import OpenGrindCore
import SwiftUI

/// The interviewer's presence: a sphere of moving light in the brand colours instead of a
/// monogram, like a call tile whose camera is off but whose person is clearly there.
///
/// One form in every state; what changes is how fast the light inside flows, how much the
/// surface moves, the glow, the colour balance and the scale, each eased by springs
/// (`OrbMotion`). Speaking moves with the voice's real level as it leaves the speaker
/// (`voice`), with a short breath in just before the first sound; thinking draws light into a
/// turning core; listening breathes slowly; hearing the candidate sends soft ripples out with
/// the microphone's level; idle is dim and nearly still. Reduce Motion keeps the colours and
/// glow of each state and stops the flowing.
///
/// Drawn by a Metal shader on its own thread (`SamOrbRenderer`), at the display's rate while
/// something moves and 30 Hz while it only breathes. The still marks (`animated: false`) are a
/// picture from the same shader.
struct SamOrb: View {
    enum Mood: Equatable, Hashable {
        case idle, listening, thinking, speaking, hearing

        init(_ state: InterviewerState, candidateSpeaking: Bool) {
            if candidateSpeaking { self = .hearing; return }
            switch state {
            case .speaking: self = .speaking
            case .thinking: self = .thinking
            case .listening: self = .listening
            case .idle: self = .idle
            }
        }
    }

    var mood: Mood = .listening
    /// The sphere's diameter. The halo and ripples spill outside it without taking space.
    var size: CGFloat = 132
    /// The microphone's level, 0…1, used only while `hearing`.
    var level: Double = 0
    /// The interviewer's voice as it plays; nil (or a meter given no audio) leaves speaking
    /// moving without a level.
    var voice: VoiceLevelMeter? = nil
    /// Draws the halo and ripples around the sphere (off for the small marks).
    var showsAura = true
    /// A still frame: the brand mark.
    var animated = true

    @Environment(\.accessibilityReduceMotion) private var reduceMotion
    @Environment(\.colorScheme) private var colorScheme

    /// The canvas around the sphere: room for the halo, or a sliver for the surface's movement.
    nonisolated static func margin(size: CGFloat, aura: Bool) -> CGFloat { aura ? size * 0.42 : size * 0.04 }

    var body: some View {
        let margin = Self.margin(size: size, aura: showsAura)
        let side = size + margin * 2
        let inputs = OrbInputs(
            mood: mood, microphone: level, reduceMotion: reduceMotion, dark: colorScheme == .dark, aura: showsAura,
            radius: Float(size / side), colors: OrbColors(ColorTheme.current))
        Group {
            if animated, let renderer = SamOrbRenderer.shared {
                SamOrbLive(renderer: renderer, inputs: inputs, voice: voice)
            } else {
                SamOrbStill(inputs: inputs, side: side)
            }
        }
        .frame(width: side, height: side)
        .padding(-margin)
        .accessibilityHidden(true)
    }

    /// The theme's two brand colours as the orb's own flat stand-in draws them (its dark tones in
    /// either appearance): Indigo's indigo into cyan.
    static var brand: [Color] {
        let tones = ColorTheme.current.dark
        return [Color(nsColor: tones.accent.nsColor), Color(nsColor: tones.accent2.nsColor)]
    }
}

private struct SamOrbLive: NSViewRepresentable {
    let renderer: SamOrbRenderer
    let inputs: OrbInputs
    let voice: VoiceLevelMeter?

    func makeNSView(context: Context) -> SamOrbLayerView {
        let view = SamOrbLayerView(renderer: renderer)
        view.loop.update(inputs, voice: voice)
        return view
    }

    func updateNSView(_ view: SamOrbLayerView, context: Context) {
        view.loop.update(inputs, voice: voice)
    }
}

/// A still orb: the shader's settled frame for the mood, drawn once per size, scale and
/// appearance and kept.
private struct SamOrbStill: View {
    let inputs: OrbInputs
    let side: CGFloat
    @Environment(\.displayScale) private var displayScale

    var body: some View {
        if let image = SamOrbStillCache.image(inputs, side: side, scale: displayScale) {
            Image(decorative: image, scale: displayScale)
                .resizable()
                .interpolation(.high)
        } else {
            Circle()
                .fill(LinearGradient(colors: SamOrb.brand, startPoint: .topLeading, endPoint: .bottomTrailing))
                .padding(side * CGFloat(1 - inputs.radius) / 2)
        }
    }
}

@MainActor
enum SamOrbStillCache {
    private static var images: [String: CGImage] = [:]

    static func image(_ inputs: OrbInputs, side: CGFloat, scale: CGFloat) -> CGImage? {
        guard let renderer = SamOrbRenderer.shared else { return nil }
        let pixels = max(1, Int((side * scale).rounded()))
        let key = "\(inputs.mood)-\(pixels)-\(inputs.dark)-\(inputs.aura)-\(inputs.radius)-\(inputs.colors.id)"
        if let image = images[key] { return image }
        guard let image = renderer.image(OrbMotion.still(inputs), width: pixels, height: pixels) else { return nil }
        images[key] = image
        return image
    }
}

/// The app's mark, the app icon's glyph: code brackets holding Sam's orb
/// (`scripts/app/icon/glyph.svg`, drawn here so it stays sharp at 15 pt).
struct BrandMark: View {
    var size: CGFloat = 22

    var body: some View {
        // Read here, not in the drawing closure, so the mark redraws when the colour theme changes.
        let ink = AccentColors.current
        let orbStops = Self.orbStops(ColorTheme.current)
        Canvas { context, canvas in
            let unit = canvas.width / 24
            var brackets = Path()
            brackets.move(to: CGPoint(x: 8 * unit, y: 6 * unit))
            brackets.addLine(to: CGPoint(x: 3 * unit, y: 12 * unit))
            brackets.addLine(to: CGPoint(x: 8 * unit, y: 18 * unit))
            brackets.move(to: CGPoint(x: 16 * unit, y: 6 * unit))
            brackets.addLine(to: CGPoint(x: 21 * unit, y: 12 * unit))
            brackets.addLine(to: CGPoint(x: 16 * unit, y: 18 * unit))
            context.stroke(
                brackets,
                with: .linearGradient(Gradient(colors: [ink.accentText, ink.accentDeep, ink.accent2]),
                                      startPoint: .zero, endPoint: CGPoint(x: canvas.width, y: canvas.height)),
                style: StrokeStyle(lineWidth: 2.6 * unit, lineCap: .round, lineJoin: .round))
            let orb = Path(ellipseIn: CGRect(x: 9 * unit, y: 9 * unit, width: 6 * unit, height: 6 * unit))
            context.fill(orb, with: .radialGradient(
                Gradient(colors: orbStops),
                center: CGPoint(x: 11.3 * unit, y: 11 * unit), startRadius: 0, endRadius: 4.5 * unit))
        }
        .frame(width: size, height: size)
        .shadow(color: ink.accent2.opacity(0.35), radius: size * 0.15)
        .accessibilityHidden(true)
    }

    /// The small orb's three stops, light to deep: drawn for Indigo round its light `accent2`
    /// (#1FA5EE), and moved round the theme's own (`ThemeShift`).
    static func orbStops(_ theme: ColorTheme) -> [Color] {
        let drawn = [NSColor(srgbRed: 0.62, green: 0.89, blue: 1, alpha: 1), NSColor(srgbRed: 0.12, green: 0.65, blue: 0.93, alpha: 1),
                     NSColor(srgbRed: 0.09, green: 0.53, blue: 0.87, alpha: 1)]
        return drawn.map { Color(nsColor: ThemeShift.color($0, pickedFor: NSColor(hex: 0x1FA5EE), movedTo: theme.light.accent2.nsColor)) }
    }
}
