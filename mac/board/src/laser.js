// The teacher's laser pointer: a glowing red dot that travels to what is being
// talked about and traces round it, just inside it, and rests inside it, with a fading trail. Not part of the scene: drawn on the
// board's overlay, so nothing reaches the undo history, the saved scene or the models' picture.
// The path is pure maths (laserPlan, laserAt), checked in Node; LaserPointer draws it.

/** Timing, in milliseconds. */
export const LASER = Object.freeze({
  travel: 300,
  loop: 600,
  sweep: 420,
  linger: 280,
  fade: 520,
  /** A trail point is gone this long after it was drawn. */
  trail: 480,
  /** Where the dot comes from the first time: this far left of the target. */
  firstFrom: 70,
  /** Reduced motion: a soft ring round each target, gone after this. */
  glow: 1500,
});

const clamp01 = (v) => Math.min(1, Math.max(0, v));
const ease = (k) => (k < 0.5 ? 2 * k * k : 1 - (-2 * k + 2) ** 2 / 2);
const centre = (r) => ({ x: r.x + r.width / 2, y: r.y + r.height / 2 });

/** A target is long and thin (a table's row, a sequence's step) when it is more than 3 times as wide as it is tall. */
export const isLong = (r) => r.width > 3 * r.height;

/**
 * How far inside its target the laser keeps: a fifth of its short side, 3 to 10 px, never past its middle. A loop or a
 * sweep a little outside had read as pointing at the edge, or at the next part over (a class's fields under its name).
 */
export const insetOf = (r) => Math.min(Math.max(3, Math.min(10, 0.2 * Math.min(r.width, r.height))), Math.min(r.width, r.height) / 2);

/** The loop round a compact target: an ellipse just inside it. */
export function loopOf(r) {
  const pad = insetOf(r);
  return { cx: r.x + r.width / 2, cy: r.y + r.height / 2, rx: Math.max(r.width / 2 - pad, 0), ry: Math.max(r.height / 2 - pad, 0) };
}

/** The sweep along a long target, left to right inside its lower part. */
export function sweepOf(r) {
  const pad = insetOf(r);
  const y = r.y + r.height - pad;
  return { from: { x: r.x + pad, y }, to: { x: r.x + r.width - pad, y } };
}

/** Where the dot enters a target's motion: the loop's left-most point, or the sweep's start. */
export function entryOf(r) {
  if (isLong(r)) return sweepOf(r).from;
  const l = loopOf(r);
  return { x: l.cx - l.rx, y: l.cy };
}

/**
 * The laser's legs for visiting `rects` in order, starting at `from` (where the dot is now, or
 * null the first time). Each target: a gentle curve to it, then one loop round it or one sweep
 * under it. Then a short rest and a fade.
 *
 * @returns {{legs: object[], end: number}}
 */
export function laserPlan(from, rects) {
  const legs = [];
  let t = 0;
  let at = from ?? (rects.length ? { x: rects[0].x - LASER.firstFrom, y: centre(rects[0]).y } : { x: 0, y: 0 });
  for (const r of rects) {
    const entry = entryOf(r);
    const distance = Math.hypot(entry.x - at.x, entry.y - at.y);
    if (distance > 1) {
      // Bowed a little to one side, as a hand moves: up, whichever way it goes.
      const mid = { x: (at.x + entry.x) / 2, y: (at.y + entry.y) / 2 };
      const nx = -(entry.y - at.y) / distance;
      const ny = (entry.x - at.x) / distance;
      const side = ny > 0 ? -1 : 1;
      const bow = Math.min(60, distance * 0.18) * side;
      legs.push({ kind: "travel", t0: t, t1: t + LASER.travel, from: at, to: entry, control: { x: mid.x + nx * bow, y: mid.y + ny * bow } });
      t += LASER.travel;
    }
    if (isLong(r)) {
      const s = sweepOf(r);
      legs.push({ kind: "sweep", t0: t, t1: t + LASER.sweep, from: s.from, to: s.to });
      t += LASER.sweep;
      at = s.to;
    } else {
      legs.push({ kind: "loop", t0: t, t1: t + LASER.loop, ...loopOf(r) });
      t += LASER.loop;
      at = entry;
    }
  }
  legs.push({ kind: "linger", t0: t, t1: t + LASER.linger, at });
  t += LASER.linger;
  legs.push({ kind: "fade", t0: t, t1: t + LASER.fade, at });
  t += LASER.fade;
  return { legs, end: t };
}

/** The dot at `t` ms into a plan: where it is, how bright, and whether the plan is over. */
export function laserAt(plan, t) {
  const leg = plan.legs.find((l) => t < l.t1) ?? plan.legs.at(-1);
  const k = clamp01((t - leg.t0) / (leg.t1 - leg.t0));
  switch (leg.kind) {
    case "travel": {
      const e = ease(k);
      const u = 1 - e;
      return {
        x: u * u * leg.from.x + 2 * u * e * leg.control.x + e * e * leg.to.x,
        y: u * u * leg.from.y + 2 * u * e * leg.control.y + e * e * leg.to.y,
        alpha: 1,
        done: false,
      };
    }
    case "loop": {
      // From the left-most point, over the top and round (clockwise on screen), back to the start.
      const angle = Math.PI + ease(k) * 2 * Math.PI;
      return { x: leg.cx + leg.rx * Math.cos(angle), y: leg.cy + leg.ry * Math.sin(angle), alpha: 1, done: false };
    }
    case "sweep": {
      const e = ease(k);
      return { x: leg.from.x + (leg.to.x - leg.from.x) * e, y: leg.from.y, alpha: 1, done: false };
    }
    case "linger":
      return { ...leg.at, alpha: 1, done: false };
    default:
      return { ...leg.at, alpha: 1 - k, done: t >= leg.t1 };
  }
}

/** Colours that read on the white panel and on the dark one (the overlay isn't under Excalidraw's invert filter). */
const RED = { core: "#ff2b2b", hot: "255, 236, 236", glow: "255, 43, 43" };

/**
 * The laser on the overlay: `point` starts a visit (from where the dot is now, if it is showing);
 * `tick` moves it along; `draw` paints the trail and the dot. Positions are in scene coordinates;
 * the overlay turns them into screen points every frame, so the dot stays on its target if the
 * view moves.
 */
export class LaserPointer {
  #plan = null;
  #startedAt = 0;
  #trail = [];
  #dot = null;
  #reduced = null;
  /** Where the dot last was, in scene coordinates (for "the nearest" of several matching words). */
  last = null;

  /** Starts visiting `rects` at `now`. */
  point(rects, now, { reducedMotion = false } = {}) {
    if (reducedMotion) {
      this.#reduced = { rects, startedAt: now };
      this.last = centre(rects.at(-1));
      return;
    }
    const from = this.#dot && this.#dot.alpha > 0.05 ? { x: this.#dot.x, y: this.#dot.y } : null;
    this.#plan = laserPlan(from, rects);
    this.#startedAt = now;
  }

  /** Moves the dot to `now`; false once there is nothing left to draw. */
  tick(now) {
    if (this.#plan) {
      const at = laserAt(this.#plan, now - this.#startedAt);
      this.#dot = at;
      this.last = { x: at.x, y: at.y };
      if (at.alpha > 0) this.#trail.push({ x: at.x, y: at.y, t: now });
      if (at.done) {
        this.#plan = null;
        this.#dot = null;
      }
    }
    while (this.#trail.length && now - this.#trail[0].t > LASER.trail) this.#trail.shift();
    if (this.#reduced && now - this.#reduced.startedAt > LASER.glow) this.#reduced = null;
    return this.#plan !== null || this.#trail.length > 0 || this.#reduced !== null;
  }

  get active() {
    return this.#plan !== null || this.#trail.length > 0 || this.#reduced !== null;
  }

  /** Paints onto the overlay. `toScreen(x, y)` maps scene to canvas points; `zoom` is the view's. */
  draw(ctx, toScreen, now, zoom) {
    if (this.#reduced) {
      const k = (now - this.#reduced.startedAt) / LASER.glow;
      const alpha = k < 0.15 ? k / 0.15 : 1 - (k - 0.15) / 0.85;
      for (const r of this.#reduced.rects) {
        const l = loopOf(r);
        const c = toScreen(l.cx, l.cy);
        ctx.save();
        ctx.globalAlpha = clamp01(alpha);
        ctx.strokeStyle = RED.core;
        ctx.lineWidth = 3;
        ctx.shadowColor = `rgba(${RED.glow}, 0.8)`;
        ctx.shadowBlur = 12;
        ctx.beginPath();
        ctx.ellipse(c.x, c.y, l.rx * zoom, l.ry * zoom, 0, 0, 2 * Math.PI);
        ctx.stroke();
        ctx.restore();
      }
    }
    const trail = this.#trail;
    if (trail.length > 1) {
      ctx.save();
      ctx.lineCap = "round";
      ctx.lineJoin = "round";
      ctx.shadowColor = `rgba(${RED.glow}, 0.7)`;
      ctx.shadowBlur = 8;
      for (let i = 1; i < trail.length; i++) {
        // Thinner and fainter towards the tail: by age, and by how far back along the trail.
        const age = clamp01(1 - (now - trail[i].t) / LASER.trail);
        const along = i / (trail.length - 1);
        const k = Math.min(age, 0.25 + 0.75 * along);
        if (k <= 0.02) continue;
        const a = toScreen(trail[i - 1].x, trail[i - 1].y);
        const b = toScreen(trail[i].x, trail[i].y);
        ctx.strokeStyle = `rgba(${RED.glow}, ${0.85 * k})`;
        ctx.lineWidth = 1 + 4 * k;
        ctx.beginPath();
        ctx.moveTo(a.x, a.y);
        ctx.lineTo(b.x, b.y);
        ctx.stroke();
      }
      ctx.restore();
    }
    const dot = this.#dot;
    if (dot && dot.alpha > 0) {
      const p = toScreen(dot.x, dot.y);
      ctx.save();
      ctx.globalAlpha = dot.alpha;
      const glow = ctx.createRadialGradient(p.x, p.y, 0, p.x, p.y, 16);
      glow.addColorStop(0, `rgba(${RED.glow}, 0.55)`);
      glow.addColorStop(1, `rgba(${RED.glow}, 0)`);
      ctx.fillStyle = glow;
      ctx.beginPath();
      ctx.arc(p.x, p.y, 16, 0, 2 * Math.PI);
      ctx.fill();
      ctx.fillStyle = RED.core;
      ctx.beginPath();
      ctx.arc(p.x, p.y, 4.5, 0, 2 * Math.PI);
      ctx.fill();
      ctx.fillStyle = `rgba(${RED.hot}, 0.9)`;
      ctx.beginPath();
      ctx.arc(p.x, p.y, 1.8, 0, 2 * Math.PI);
      ctx.fill();
      ctx.restore();
    }
  }
}
