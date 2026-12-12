// Drawn, not pasted: the timing of a figure coming onto the board piece by piece, behind a pen-tip
// dot. Pure, so test/live-pen.test.mjs checks it in Node; the engine plans the order
// (engine/reveal.js) and board.jsx runs the frames.

/** Timing, in milliseconds. */
export const REVEAL = Object.freeze({
  /** The whole drawing is in within this. */
  total: 1500,
  /** One element's turn, at most and at least (a big drawing goes faster per element). */
  step: 80,
  minStep: 6,
  /** How long an element takes to fade in once the pen reaches it. */
  fade: 110,
  /** An element that only moved glides there. */
  glide: 250,
  /** A part that left fades out, while what comes in is drawn. */
  leave: 300,
  /** The pen-tip dot lingers, then fades, after the last element. */
  penFade: 220,
});

/**
 * When each of `count` new elements appears: the gliding first (if anything moves), then one
 * element a step, each fading in over `fade`. The whole within `REVEAL.total`.
 */
export function revealTimeline(count, { moving = false, leaving = false } = {}) {
  const start = moving ? Math.round(REVEAL.glide * 0.6) : 0;
  const room = REVEAL.total - start - REVEAL.fade;
  const step = count <= 1 ? REVEAL.step : Math.max(REVEAL.minStep, Math.min(REVEAL.step, room / (count - 1)));
  const fade = Math.min(REVEAL.fade, Math.max(40, step * 1.6));
  const last = count === 0 ? 0 : start + (count - 1) * step + fade;
  return { start, step, fade, glide: moving ? REVEAL.glide : 0, leave: leaving ? REVEAL.leave : 0, end: Math.max(moving ? REVEAL.glide : 0, leaving ? REVEAL.leave : 0, last) };
}

const clamp01 = (v) => Math.min(1, Math.max(0, v));
export const easeInOut = (k) => (k < 0.5 ? 2 * k * k : 1 - (-2 * k + 2) ** 2 / 2);

/** How far in (0 to 1) the `i`th new element is at `t` ms. */
export function revealAt(timeline, i, t) {
  return clamp01((t - (timeline.start + i * timeline.step)) / timeline.fade);
}

/** How far gone (0 to 1, eased) the leaving elements are at `t` ms. */
export function leaveAt(timeline, t) {
  return timeline.leave ? easeInOut(clamp01(t / timeline.leave)) : 1;
}

/** How far along (0 to 1, eased) the gliding elements are at `t` ms. */
export function glideAt(timeline, t) {
  return timeline.glide === 0 ? 1 : easeInOut(clamp01(t / timeline.glide));
}

/**
 * The pen-tip dot at `t` ms: it reaches the `i`th element's point as that element starts to appear,
 * travelling there from the one before; it rests on the last, then fades. Null once gone.
 *
 * @param {{x: number, y: number}[]} points One per new element, in reveal order.
 */
export function penAt(points, timeline, t) {
  if (points.length === 0) return null;
  const { start, step } = timeline;
  const arrive = (i) => start + i * step;
  const lastAt = arrive(points.length - 1);
  if (t >= lastAt) {
    const fading = clamp01((t - lastAt - timeline.fade) / REVEAL.penFade);
    return fading >= 1 ? null : { ...points.at(-1), alpha: 1 - fading };
  }
  if (t < arrive(0) - step) return null;
  if (t < arrive(0)) {
    // Coming in to the first point from a little up and to the left.
    const k = easeInOut(clamp01((t - (arrive(0) - step)) / step));
    const from = { x: points[0].x - 24, y: points[0].y - 16 };
    return { x: from.x + (points[0].x - from.x) * k, y: from.y + (points[0].y - from.y) * k, alpha: k };
  }
  const i = Math.min(points.length - 1, Math.floor((t - start) / step) + 1);
  const k = easeInOut(clamp01((t - arrive(i - 1)) / step));
  const a = points[i - 1];
  const b = points[i];
  return { x: a.x + (b.x - a.x) * k, y: a.y + (b.y - a.y) * k, alpha: 1 };
}
