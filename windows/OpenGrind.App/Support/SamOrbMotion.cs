using System.Numerics;
using OpenGrind.Session;

namespace OpenGrind.App;

/// What the orb's shader draws in one frame. The layout matches `OrbUniforms` in `SamOrbShader.Source` (a float2, then floats, then float4
/// colours, each on a 16-byte boundary in both languages; `SamOrbRenderer` writes it field by field in that order).
public sealed record OrbUniforms
{
    public Vector2 Resolution { get; set; } = Vector2.Zero;
    /// The sphere's radius as a fraction of half the canvas's shorter side.
    public float Radius { get; set; } = 0.54f;
    public float Scale { get; set; } = 1;
    /// Phase of the light flowing inside.
    public float Flow { get; set; }
    /// Phase of the surface's slow change of shape.
    public float Wobble { get; set; }
    /// How far the surface leaves a circle, as a fraction of the radius.
    public float Deform { get; set; } = 0.01f;
    public float Glow { get; set; } = 0.4f;
    /// Colour balance: 0 indigo … 1 cyan.
    public float Hue { get; set; } = 0.3f;
    /// Thinking: light drawn into the middle and twisted round it.
    public float Gather { get; set; }
    /// The inside's rotation, radians.
    public float Swirl { get; set; }
    /// Ripples leaving the surface (the candidate heard), 0…1.
    public float Ripple { get; set; }
    public float RipplePhase { get; set; }
    public float Brightness { get; set; } = 0.9f;
    public float Dark { get; set; } = 1;
    /// 1 draws the halo and ripples around the sphere; 0 for the small marks.
    public float Aura { get; set; } = 1;
    /// The voice's level, for the light it adds inside.
    public float Level { get; set; }
    /// Phase of the thinking core's slow pulse.
    public float Pulse { get; set; }
    /// The colour theme's orb (`ColorTheme.Orb`), sRGB with alpha 1: deep is the appearance's.
    public Vector4 Deep { get; set; } = Vector4.Zero;
    public Vector4 Body { get; set; } = Vector4.Zero;
    public Vector4 Middle { get; set; } = Vector4.Zero;
    public Vector4 Highlight { get; set; } = Vector4.Zero;
    public Vector4 Ice { get; set; } = Vector4.Zero;
}

/// A colour theme's orb, as the shader takes it.
public sealed record OrbColors
{
    /// The theme's id: one still picture per theme.
    public string Id { get; init; }
    public Vector4 DeepLight { get; init; }
    public Vector4 DeepDark { get; init; }
    public Vector4 Body { get; init; }
    public Vector4 Middle { get; init; }
    public Vector4 Highlight { get; init; }
    public Vector4 Ice { get; init; }

    public OrbColors(ColorTheme theme)
    {
        static Vector4 Vector(CSSColor color) => new((float)color.Red, (float)color.Green, (float)color.Blue, 1);
        Id = theme.Id;
        DeepLight = Vector(theme.OrbColors.DeepLight);
        DeepDark = Vector(theme.OrbColors.DeepDark);
        Body = Vector(theme.OrbColors.Body);
        Middle = Vector(theme.OrbColors.Middle);
        Highlight = Vector(theme.OrbColors.Highlight);
        Ice = Vector(theme.OrbColors.Ice);
    }
}

/// What the orb is told from outside, per frame.
public sealed record OrbInputs
{
    public SamOrb.MoodType Mood { get; init; } = SamOrb.MoodType.Listening;
    /// The candidate's microphone level, 0…1 (used while hearing).
    public double Microphone { get; init; }
    public bool ReduceMotion { get; init; }
    public bool Dark { get; init; } = true;
    public bool Aura { get; init; } = true;
    /// The sphere's radius in the canvas (see `OrbUniforms.Radius`).
    public float Radius { get; init; } = 0.54f;
    /// Its colours: the theme on screen's (`SamOrb` reads it when it is told, so the orb follows a change).
    public OrbColors Colors { get; init; } = new(ColorTheme.Default);
}

/// A spring on one value: `Response` is the period of the undamped oscillation, `Damping` the ratio (1 never overshoots). Stepped in 1/240 s
/// pieces so a long frame can't blow it up.
public sealed record OrbSpring
{
    public double Value { get; set; }
    public double Velocity { get; set; }
    public double Response { get; set; }
    public double Damping { get; set; }

    public OrbSpring(double value, double response, double damping)
    {
        Value = value;
        Response = response;
        Damping = damping;
    }

    public void Step(double toward, double dt)
    {
        var omega = 2 * Math.PI / Response;
        var remaining = dt;
        while (remaining > 1e-9)
        {
            var h = Math.Min(remaining, 1.0 / 240);
            var acceleration = omega * omega * (toward - Value) - 2 * Damping * omega * Velocity;
            Velocity += acceleration * h;
            Value += Velocity * h;
            remaining -= h;
        }
    }

    public bool IsSettled(double at) => Math.Abs(Velocity) < 1e-3 && Math.Abs(at - Value) < 1e-3;
}

/// The orb's motion: one form whose parameters ease between states, never a different drawing per state.
///
/// Each mood has a look (speeds, deformation, glow, colour, scale), some of it a function of the live voice or microphone level. Every mood's
/// weight is a critically damped spring, and the drawn parameters are the weighted blend of the looks, so a change of state is a continuous
/// morph whatever was happening before. Phases are integrated from speeds (never `time × speed`), so a change of speed never makes the pattern
/// jump. The levels have springs of their own, quicker and slightly underdamped, which is what makes the surface feel like it has mass rather
/// than following a meter.
public sealed class OrbMotion
{
    public sealed record LookType
    {
        public double FlowSpeed { get; set; } = 0.1;
        public double WobbleSpeed { get; set; } = 0.1;
        public double Deform { get; set; } = 0.01;
        public double Glow { get; set; } = 0.4;
        public double Hue { get; set; } = 0.3;
        public double Gather { get; set; }
        public double SwirlSpeed { get; set; }
        public double Ripple { get; set; }
        public double RippleSpeed { get; set; } = 0.4;
        public double Brightness { get; set; } = 0.9;
        public double Breath { get; set; }
        public double Scale { get; set; } = 1;

        public static LookType Blend(IReadOnlyList<(LookType Look, double Weight)> items)
        {
            var output = new LookType
            {
                FlowSpeed = 0, WobbleSpeed = 0, Deform = 0, Glow = 0, Hue = 0, Gather = 0, SwirlSpeed = 0, Ripple = 0,
                RippleSpeed = 0, Brightness = 0, Breath = 0, Scale = 0,
            };
            var total = Math.Max(items.Sum(item => Math.Max(item.Weight, 0)), 1e-6);
            foreach (var (look, raw) in items)
            {
                var w = Math.Max(raw, 0) / total;
                output.FlowSpeed += look.FlowSpeed * w;
                output.WobbleSpeed += look.WobbleSpeed * w;
                output.Deform += look.Deform * w;
                output.Glow += look.Glow * w;
                output.Hue += look.Hue * w;
                output.Gather += look.Gather * w;
                output.SwirlSpeed += look.SwirlSpeed * w;
                output.Ripple += look.Ripple * w;
                output.RippleSpeed += look.RippleSpeed * w;
                output.Brightness += look.Brightness * w;
                output.Breath += look.Breath * w;
                output.Scale += look.Scale * w;
            }
            return output;
        }
    }

    public static readonly SamOrb.MoodType[] Moods =
        [SamOrb.MoodType.Idle, SamOrb.MoodType.Listening, SamOrb.MoodType.Hearing, SamOrb.MoodType.Thinking, SamOrb.MoodType.Speaking];

    /// How the orb looks in `mood`, given the smoothed voice level `v` and microphone level `m` (both 0…1).
    public static LookType Look(SamOrb.MoodType mood, double voice, double mic)
    {
        var v = voice;
        var m = mic;
        return mood switch
        {
            SamOrb.MoodType.Idle => new LookType { FlowSpeed = 0.05, WobbleSpeed = 0.05, Deform = 0.008, Glow = 0.24, Hue = 0.22, Brightness = 0.74, Breath = 0.010, Scale = 0.97 },
            SamOrb.MoodType.Listening => new LookType { FlowSpeed = 0.09, WobbleSpeed = 0.08, Deform = 0.010, Glow = 0.46, Hue = 0.4, Brightness = 0.93, Breath = 0.020, Scale = 1 },
            SamOrb.MoodType.Hearing => new LookType
            {
                FlowSpeed = 0.16 + 0.14 * m, WobbleSpeed = 0.16 + 0.45 * m, Deform = 0.008 + 0.010 * m, Glow = 0.5 + 0.32 * m,
                Hue = 0.8, Ripple = 0.3 + 0.7 * m, RippleSpeed = 0.32 + 0.3 * m, Brightness = 0.92 + 0.06 * m, Breath = 0.004,
                Scale = 1 + 0.015 * m,
            },
            SamOrb.MoodType.Thinking => new LookType
            {
                FlowSpeed = 0.26, WobbleSpeed = 0.07, Deform = 0.008, Glow = 0.5, Hue = 0.12, Gather = 1, SwirlSpeed = 0.85,
                Brightness = 0.95, Breath = 0.006, Scale = 0.97,
            },
            SamOrb.MoodType.Speaking => new LookType
            {
                FlowSpeed = 0.2 + 0.4 * v, WobbleSpeed = 0.28 + 1.1 * v, Deform = 0.010 + 0.022 * v, Glow = 0.62 + 0.38 * v,
                Hue = 0.5 + 0.2 * v, Brightness = 0.98 + 0.12 * v, Breath = 0.004, Scale = 1 + 0.055 * v,
            },
            _ => throw new ArgumentOutOfRangeException(nameof(mood)),
        };
    }

    private readonly List<OrbSpring> weights;
    private readonly OrbSpring voice = new(0, 0.11, 0.62);
    private readonly OrbSpring mic = new(0, 0.14, 0.75);
    private readonly OrbSpring lead = new(0, 0.14, 1);
    private readonly OrbSpring still = new(0, 0.5, 1);
    public double Flow { get; private set; }
    public double Wobble { get; private set; }
    public double Swirl { get; private set; }
    public double RipplePhase { get; private set; }
    private double breathPhase;
    private double pulsePhase;
    private bool started;

    public OrbMotion(SamOrb.MoodType mood = SamOrb.MoodType.Listening, double seed = 0)
    {
        weights = [.. Moods.Select(m => new OrbSpring(m == mood ? 1 : 0, 0.7, 1))];
        Flow = seed * 3.1;
        Wobble = seed * 1.7;
        breathPhase = seed;
    }

    /// Whether every spring has come to rest (with Reduce Motion the orb then stops drawing).
    public bool IsSettled(OrbInputs inputs)
    {
        for (var index = 0; index < Moods.Length; index++)
        {
            if (!weights[index].IsSettled(Moods[index] == inputs.Mood ? 1 : 0)) return false;
        }
        return true;
    }

    /// Whether the motion needs the display's full rate: anything but slow breathing.
    public bool WantsFullRate
    {
        get
        {
            var busy = Weight(SamOrb.MoodType.Speaking) + Weight(SamOrb.MoodType.Thinking) + Weight(SamOrb.MoodType.Hearing);
            return busy > 0.04 || lead.Value > 0.01 || weights.Any(w => Math.Abs(w.Velocity) > 0.02);
        }
    }

    public double Weight(SamOrb.MoodType mood) => Math.Max(0, weights[Array.IndexOf(Moods, mood)].Value);

    /// Advances by `dt` seconds and returns the frame to draw.
    public OrbUniforms Step(double dt, OrbInputs inputs, VoiceLevelMeter.ReadingType? reading)
    {
        dt = Math.Min(Math.Max(dt, 0), 0.1);
        if (!started)
        {
            started = true;
            still.Value = inputs.ReduceMotion ? 1 : 0;
        }
        for (var index = 0; index < weights.Count; index++)
        {
            weights[index].Step(Moods[index] == inputs.Mood ? 1 : 0, dt);
        }
        // The levels always follow their sources; each counts only through its mood's weight, so leaving a state fades its level out with it
        // instead of dropping it.
        voice.Step((double)(reading?.Level ?? 0), dt);
        lead.Step((double)(reading?.Anticipation ?? 0), dt);
        mic.Step(Math.Min(Math.Max(inputs.Microphone, 0), 1), dt);
        still.Step(inputs.ReduceMotion ? 1 : 0, dt);

        // Reduce Motion: no flowing, no ripples, and the levels move nothing; each state shows only in its light and colour, so the orb can
        // stop drawing once settled.
        var motion = 1 - Math.Min(Math.Max(still.Value, 0), 1);
        var v = Math.Max(voice.Value, 0) * motion;
        var m = Math.Max(mic.Value, 0) * motion;
        var a = Math.Min(Math.Max(lead.Value, 0), 1) * motion;
        var look = LookType.Blend([.. Enumerable.Range(0, Moods.Length).Select(i => (Look(Moods[i], v, m), weights[i].Value))]);
        // The lead-in: a small breath in and a brightening just before the first sound.
        look.Scale *= 1 - 0.03 * a;
        look.Glow += 0.22 * a;
        look.Brightness += 0.08 * a;
        look.WobbleSpeed += 0.25 * a;
        look.Hue += 0.08 * a;

        Flow += look.FlowSpeed * motion * dt;
        Wobble += look.WobbleSpeed * motion * dt;
        Swirl = (Swirl + look.SwirlSpeed * motion * dt) % (2 * Math.PI);
        RipplePhase = (RipplePhase + look.RippleSpeed * motion * dt) % 1;
        breathPhase = (breathPhase + 2 * Math.PI / 5.5 * motion * dt) % (2 * Math.PI);
        pulsePhase = (pulsePhase + 2 * Math.PI / 2.6 * motion * dt) % (2 * Math.PI);

        var breath = look.Breath * Math.Sin(breathPhase) * motion;
        var colors = inputs.Colors;
        return new OrbUniforms
        {
            Radius = inputs.Radius,
            Scale = (float)(look.Scale * (1 + breath)),
            Deform = (float)(look.Deform * (0.3 + 0.7 * motion)),
            Glow = (float)(look.Glow * (1 + 4 * breath)),
            Hue = (float)Math.Min(Math.Max(look.Hue, 0), 1),
            Gather = (float)look.Gather,
            Swirl = (float)Swirl,
            Ripple = (float)(look.Ripple * motion),
            RipplePhase = (float)RipplePhase,
            Brightness = (float)look.Brightness,
            Flow = (float)Flow,
            Wobble = (float)Wobble,
            Level = (float)(v * Weight(SamOrb.MoodType.Speaking)),
            Pulse = (float)(0.5 + 0.5 * Math.Sin(pulsePhase)),
            Dark = inputs.Dark ? 1 : 0,
            Aura = inputs.Aura ? 1 : 0,
            Deep = inputs.Dark ? colors.DeepDark : colors.DeepLight,
            Body = colors.Body,
            Middle = colors.Middle,
            Highlight = colors.Highlight,
            Ice = colors.Ice,
        };
    }

    /// A frame with every spring at rest in `inputs.Mood`: the still marks and pictures.
    public static OrbUniforms Still(OrbInputs inputs, double seed = 0.6)
    {
        var motion = new OrbMotion(inputs.Mood, seed);
        return motion.Step(0, inputs with { ReduceMotion = false }, null);
    }
}
