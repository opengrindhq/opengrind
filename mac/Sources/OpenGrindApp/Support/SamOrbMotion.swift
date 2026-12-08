import Foundation
import OpenGrindAudio

/// What the orb's shader draws in one frame. The layout matches `OrbUniforms` in
/// `SamOrbShader.source` (a float2, then floats, then float4 colours, each on a 16-byte boundary
/// in both languages).
struct OrbUniforms: Equatable {
    var resolution: SIMD2<Float> = .zero
    /// The sphere's radius as a fraction of half the canvas's shorter side.
    var radius: Float = 0.54
    var scale: Float = 1
    /// Phase of the light flowing inside.
    var flow: Float = 0
    /// Phase of the surface's slow change of shape.
    var wobble: Float = 0
    /// How far the surface leaves a circle, as a fraction of the radius.
    var deform: Float = 0.01
    var glow: Float = 0.4
    /// Colour balance: 0 indigo … 1 cyan.
    var hue: Float = 0.3
    /// Thinking: light drawn into the middle and twisted round it.
    var gather: Float = 0
    /// The inside's rotation, radians.
    var swirl: Float = 0
    /// Ripples leaving the surface (the candidate heard), 0…1.
    var ripple: Float = 0
    var ripplePhase: Float = 0
    var brightness: Float = 0.9
    var dark: Float = 1
    /// 1 draws the halo and ripples around the sphere; 0 for the small marks.
    var aura: Float = 1
    /// The voice's level, for the light it adds inside.
    var level: Float = 0
    /// Phase of the thinking core's slow pulse.
    var pulse: Float = 0
    /// The colour theme's orb (`ColorTheme.Orb`), sRGB with alpha 1: deep is the appearance's.
    var deep: SIMD4<Float> = .zero
    var body: SIMD4<Float> = .zero
    var middle: SIMD4<Float> = .zero
    var highlight: SIMD4<Float> = .zero
    var ice: SIMD4<Float> = .zero
}

/// A colour theme's orb, as the shader takes it.
struct OrbColors: Equatable, Hashable {
    /// The theme's id: one still picture per theme.
    var id: String
    var deepLight, deepDark, body, middle, highlight, ice: SIMD4<Float>

    init(_ theme: ColorTheme) {
        func vector(_ color: CSSColor) -> SIMD4<Float> { SIMD4(Float(color.red), Float(color.green), Float(color.blue), 1) }
        id = theme.id
        deepLight = vector(theme.orb.deepLight)
        deepDark = vector(theme.orb.deepDark)
        body = vector(theme.orb.body)
        middle = vector(theme.orb.middle)
        highlight = vector(theme.orb.highlight)
        ice = vector(theme.orb.ice)
    }
}

/// What the orb is told from outside, per frame.
struct OrbInputs: Equatable {
    var mood: SamOrb.Mood = .listening
    /// The candidate's microphone level, 0…1 (used while hearing).
    var microphone: Double = 0
    var reduceMotion = false
    var dark = true
    var aura = true
    /// The sphere's radius in the canvas (see `OrbUniforms.radius`).
    var radius: Float = 0.54
    /// Its colours: the theme on screen's (`SamOrb` reads it in its body, so the orb follows a change).
    var colors = OrbColors(.default)
}

/// A spring on one value: `response` is the period of the undamped oscillation, `damping` the
/// ratio (1 never overshoots). Stepped in 1/240 s pieces so a long frame can't blow it up.
struct OrbSpring: Equatable {
    var value: Double
    var velocity: Double = 0
    var response: Double
    var damping: Double

    mutating func step(toward target: Double, dt: Double) {
        let omega = 2 * Double.pi / response
        var remaining = dt
        while remaining > 1e-9 {
            let h = min(remaining, 1.0 / 240)
            let acceleration = omega * omega * (target - value) - 2 * damping * omega * velocity
            velocity += acceleration * h
            value += velocity * h
            remaining -= h
        }
    }

    func isSettled(at target: Double) -> Bool {
        abs(velocity) < 1e-3 && abs(target - value) < 1e-3
    }
}

/// The orb's motion: one form whose parameters ease between states, never a different drawing
/// per state.
///
/// Each mood has a look (speeds, deformation, glow, colour, scale), some of it a function of
/// the live voice or microphone level. Every mood's weight is a critically damped spring, and
/// the drawn parameters are the weighted blend of the looks, so a change of state is a
/// continuous morph whatever was happening before. Phases are integrated from speeds (never
/// `time × speed`), so a change of speed never makes the pattern jump. The levels have springs
/// of their own, quicker and slightly underdamped, which is what makes the surface feel like
/// it has mass rather than following a meter.
struct OrbMotion: Equatable {
    struct Look {
        var flowSpeed = 0.1
        var wobbleSpeed = 0.1
        var deform = 0.01
        var glow = 0.4
        var hue = 0.3
        var gather = 0.0
        var swirlSpeed = 0.0
        var ripple = 0.0
        var rippleSpeed = 0.4
        var brightness = 0.9
        var breath = 0.0
        var scale = 1.0

        static func blend(_ items: [(Look, Double)]) -> Look {
            var out = Look(flowSpeed: 0, wobbleSpeed: 0, deform: 0, glow: 0, hue: 0, gather: 0, swirlSpeed: 0, ripple: 0,
                           rippleSpeed: 0, brightness: 0, breath: 0, scale: 0)
            let total = max(items.reduce(0) { $0 + max($1.1, 0) }, 1e-6)
            for (look, raw) in items {
                let w = max(raw, 0) / total
                out.flowSpeed += look.flowSpeed * w
                out.wobbleSpeed += look.wobbleSpeed * w
                out.deform += look.deform * w
                out.glow += look.glow * w
                out.hue += look.hue * w
                out.gather += look.gather * w
                out.swirlSpeed += look.swirlSpeed * w
                out.ripple += look.ripple * w
                out.rippleSpeed += look.rippleSpeed * w
                out.brightness += look.brightness * w
                out.breath += look.breath * w
                out.scale += look.scale * w
            }
            return out
        }
    }

    static let moods: [SamOrb.Mood] = [.idle, .listening, .hearing, .thinking, .speaking]

    /// How the orb looks in `mood`, given the smoothed voice level `voice`, microphone level
    /// `mic` and lead-in `lead` (all 0…1).
    static func look(_ mood: SamOrb.Mood, voice v: Double, mic m: Double) -> Look {
        switch mood {
        case .idle:
            Look(flowSpeed: 0.05, wobbleSpeed: 0.05, deform: 0.008, glow: 0.24, hue: 0.22, brightness: 0.74, breath: 0.010, scale: 0.97)
        case .listening:
            Look(flowSpeed: 0.09, wobbleSpeed: 0.08, deform: 0.010, glow: 0.46, hue: 0.4, brightness: 0.93, breath: 0.020, scale: 1)
        case .hearing:
            Look(flowSpeed: 0.16 + 0.14 * m, wobbleSpeed: 0.16 + 0.45 * m, deform: 0.008 + 0.010 * m, glow: 0.5 + 0.32 * m,
                 hue: 0.8, ripple: 0.3 + 0.7 * m, rippleSpeed: 0.32 + 0.3 * m, brightness: 0.92 + 0.06 * m, breath: 0.004,
                 scale: 1 + 0.015 * m)
        case .thinking:
            Look(flowSpeed: 0.26, wobbleSpeed: 0.07, deform: 0.008, glow: 0.5, hue: 0.12, gather: 1, swirlSpeed: 0.85,
                 brightness: 0.95, breath: 0.006, scale: 0.97)
        case .speaking:
            Look(flowSpeed: 0.2 + 0.4 * v, wobbleSpeed: 0.28 + 1.1 * v, deform: 0.010 + 0.022 * v, glow: 0.62 + 0.38 * v,
                 hue: 0.5 + 0.2 * v, brightness: 0.98 + 0.12 * v, breath: 0.004, scale: 1 + 0.055 * v)
        }
    }

    private var weights: [OrbSpring]
    private var voice = OrbSpring(value: 0, response: 0.11, damping: 0.62)
    private var mic = OrbSpring(value: 0, response: 0.14, damping: 0.75)
    private var lead = OrbSpring(value: 0, response: 0.14, damping: 1)
    private var still = OrbSpring(value: 0, response: 0.5, damping: 1)
    private(set) var flow = 0.0
    private(set) var wobble = 0.0
    private(set) var swirl = 0.0
    private(set) var ripplePhase = 0.0
    private var breathPhase = 0.0
    private var pulsePhase = 0.0
    private var started = false

    init(mood: SamOrb.Mood = .listening, seed: Double = 0) {
        weights = Self.moods.map { OrbSpring(value: $0 == mood ? 1 : 0, response: 0.7, damping: 1) }
        flow = seed * 3.1
        wobble = seed * 1.7
        breathPhase = seed
    }

    /// Whether every spring has come to rest (with Reduce Motion the orb then stops drawing).
    func isSettled(_ inputs: OrbInputs) -> Bool {
        for (index, mood) in Self.moods.enumerated() where !weights[index].isSettled(at: mood == inputs.mood ? 1 : 0) {
            return false
        }
        return true
    }

    /// Whether the motion needs the display's full rate: anything but slow breathing.
    var wantsFullRate: Bool {
        let busy = weight(.speaking) + weight(.thinking) + weight(.hearing)
        return busy > 0.04 || lead.value > 0.01 || weights.contains { abs($0.velocity) > 0.02 }
    }

    func weight(_ mood: SamOrb.Mood) -> Double {
        max(0, weights[Self.moods.firstIndex(of: mood)!].value)
    }

    /// Advances by `dt` seconds and returns the frame to draw.
    mutating func step(dt rawDT: Double, inputs: OrbInputs, voice reading: VoiceLevelMeter.Reading?) -> OrbUniforms {
        let dt = min(max(rawDT, 0), 0.1)
        if !started {
            started = true
            still.value = inputs.reduceMotion ? 1 : 0
        }
        for index in weights.indices {
            weights[index].step(toward: Self.moods[index] == inputs.mood ? 1 : 0, dt: dt)
        }
        // The levels always follow their sources; each counts only through its mood's weight,
        // so leaving a state fades its level out with it instead of dropping it.
        voice.step(toward: Double(reading?.level ?? 0), dt: dt)
        lead.step(toward: Double(reading?.anticipation ?? 0), dt: dt)
        mic.step(toward: min(max(inputs.microphone, 0), 1), dt: dt)
        still.step(toward: inputs.reduceMotion ? 1 : 0, dt: dt)

        // Reduce Motion: no flowing, no ripples, and the levels move nothing; each state
        // shows only in its light and colour, so the orb can stop drawing once settled.
        let motion = 1 - min(max(still.value, 0), 1)
        let v = max(voice.value, 0) * motion
        let m = max(mic.value, 0) * motion
        let a = min(max(lead.value, 0), 1) * motion
        var look = Look.blend(Self.moods.indices.map { (Self.look(Self.moods[$0], voice: v, mic: m), weights[$0].value) })
        // The lead-in: a small breath in and a brightening just before the first sound.
        look.scale *= 1 - 0.03 * a
        look.glow += 0.22 * a
        look.brightness += 0.08 * a
        look.wobbleSpeed += 0.25 * a
        look.hue += 0.08 * a

        flow += look.flowSpeed * motion * dt
        wobble += look.wobbleSpeed * motion * dt
        swirl = (swirl + look.swirlSpeed * motion * dt).truncatingRemainder(dividingBy: 2 * .pi)
        ripplePhase = (ripplePhase + look.rippleSpeed * motion * dt).truncatingRemainder(dividingBy: 1)
        breathPhase = (breathPhase + 2 * .pi / 5.5 * motion * dt).truncatingRemainder(dividingBy: 2 * .pi)
        pulsePhase = (pulsePhase + 2 * .pi / 2.6 * motion * dt).truncatingRemainder(dividingBy: 2 * .pi)

        let breath = look.breath * sin(breathPhase) * motion
        var u = OrbUniforms()
        u.radius = inputs.radius
        u.scale = Float(look.scale * (1 + breath))
        u.deform = Float(look.deform * (0.3 + 0.7 * motion))
        u.glow = Float(look.glow * (1 + 4 * breath))
        u.hue = Float(min(max(look.hue, 0), 1))
        u.gather = Float(look.gather)
        u.swirl = Float(swirl)
        u.ripple = Float(look.ripple * motion)
        u.ripplePhase = Float(ripplePhase)
        u.brightness = Float(look.brightness)
        u.flow = Float(flow)
        u.wobble = Float(wobble)
        u.level = Float(v * weight(.speaking))
        u.pulse = Float(0.5 + 0.5 * sin(pulsePhase))
        u.dark = inputs.dark ? 1 : 0
        u.aura = inputs.aura ? 1 : 0
        u.deep = inputs.dark ? inputs.colors.deepDark : inputs.colors.deepLight
        u.body = inputs.colors.body
        u.middle = inputs.colors.middle
        u.highlight = inputs.colors.highlight
        u.ice = inputs.colors.ice
        return u
    }

    /// A frame with every spring at rest in `inputs.mood`: the still marks and pictures.
    static func still(_ inputs: OrbInputs, seed: Double = 0.6) -> OrbUniforms {
        var motion = OrbMotion(mood: inputs.mood, seed: seed)
        var settled = inputs
        settled.reduceMotion = false
        return motion.step(dt: 0, inputs: settled, voice: nil)
    }
}
