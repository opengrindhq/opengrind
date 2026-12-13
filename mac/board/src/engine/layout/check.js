// Checks a laid figure and its marks against the room (formats/figure.json refusal: too-big,
// overlap, clipped).
//
// too-big measures the ink: every item of the figure and of its marks. The band kept round a
// figure for marks is room the board offers, not ink, so it never counts.
// overlap is the format's own list: a box on a box, a label on a box or a label, a line through a
// box (through a diamond's inside, for a diamond: a line may meet its edge anywhere). A box wholly inside another is a part inside a group, not an overlap, and a box holding
// another box is a container that lines may cross and labels may sit in.
// clipped is a text that does not fit the box it is drawn within.
//
// Three readings settle what the layouts draw on purpose. A line that stays wholly
// inside a box is drawn on that box (a divider, a slot, a stack line), not through it. A group's or
// a frame's box is a background: other boxes, lines and words may sit across its edge. A message's
// line passes in front of another message's busy bar, as on today's pages. Two parts of a sketch
// are where their writer put them, so they are never an overlap of each other. The boxes of one part, one of them
// hand-drawn, are the pieces of one shape of the system look (a cylinder, a stack of cards), never an overlap.
// The last two need the part kinds, so they hold only when the Resolved is given.
//
// For a mark's items: its words may not sit on the figure or on another mark's words, and its
// lines may not run through words, except a strike wholly inside the box it strikes. A mark is
// drawn over the figure, so its line may cross the edge of a box, as an arrow over a table does.
// A tint lies under the figure and hides nothing, so it is not checked, a tint in a part's own shape (a filled outline)
// as little as a box.

import { figure as FIGURE } from "../formats.js";
import { itemBounds, union } from "./frame.js";

/** Less than this is touching, not overlapping: shared edges and rounding. */
export const EPS = 0.5;

/** Positive area in common. */
export function intersects(a, b, eps = EPS) {
  return a[0] + eps < b[0] + b[2] && b[0] + eps < a[0] + a[2] && a[1] + eps < b[1] + b[3] && b[1] + eps < a[1] + a[3];
}

/** a wholly inside b. */
export function inside(a, b, eps = EPS) {
  return a[0] >= b[0] - eps && a[1] >= b[1] - eps && a[0] + a[2] <= b[0] + b[2] + eps && a[1] + a[3] <= b[1] + b[3] + eps;
}

/** Whether the segment p..q passes through the inside of rect r (its edges excluded by eps). */
export function segmentCrosses(p, q, r, eps = EPS) {
  const x0 = r[0] + eps;
  const y0 = r[1] + eps;
  const x1 = r[0] + r[2] - eps;
  const y1 = r[1] + r[3] - eps;
  if (x1 <= x0 || y1 <= y0) return false;
  // Liang-Barsky clipping: does any part of the segment lie strictly inside?
  let t0 = 0;
  let t1 = 1;
  const dx = q[0] - p[0];
  const dy = q[1] - p[1];
  for (const [pp, qq] of [[-dx, p[0] - x0], [dx, x1 - p[0]], [-dy, p[1] - y0], [dy, y1 - p[1]]]) {
    if (pp === 0) {
      if (qq <= 0) return false;
    } else {
      const t = qq / pp;
      if (pp < 0) t0 = Math.max(t0, t);
      else t1 = Math.min(t1, t);
      if (t0 >= t1) return false;
    }
  }
  return t1 - t0 > 1e-9;
}

/** Whether a polyline passes through the inside of rect r. */
export function lineCrosses(pts, r, eps = EPS) {
  for (let i = 1; i < pts.length; i += 1) if (segmentCrosses(pts[i - 1], pts[i], r, eps)) return true;
  return false;
}

/**
 * Whether the segment p..q passes through the inside of the diamond drawn in rect r: its corners at
 * the middles of r's sides. Clipped against each edge pulled in by eps, so a line that ends on the
 * diamond's edge, or runs along it, is not through it.
 */
export function segmentCrossesDiamond(p, q, r, eps = EPS) {
  const [x, y, w, h] = r;
  if (w <= 2 * eps || h <= 2 * eps) return false;
  const cx = x + w / 2;
  const cy = y + h / 2;
  // Each edge as n . (point - centre) <= limit, with n pointing out.
  const len = Math.hypot(h / 2, w / 2);
  let t0 = 0;
  let t1 = 1;
  const d = [q[0] - p[0], q[1] - p[1]];
  for (const [sx, sy] of [[1, 1], [1, -1], [-1, 1], [-1, -1]]) {
    const n = [(sx * h) / 2 / len, (sy * w) / 2 / len];
    const limit = (w * h) / 4 / len - eps;
    const at = n[0] * (p[0] - cx) + n[1] * (p[1] - cy);
    const rate = n[0] * d[0] + n[1] * d[1];
    if (Math.abs(rate) < 1e-12) {
      if (at >= limit) return false;
      continue;
    }
    const t = (limit - at) / rate;
    if (rate > 0) t1 = Math.min(t1, t);
    else t0 = Math.max(t0, t);
    if (t0 >= t1) return false;
  }
  return true;
}

/** Whether a polyline passes through the inside of a box item: its diamond for a diamond, else its rect. */
export function lineCrossesShape(pts, item, r, eps = EPS) {
  if (item.shape !== "diamond") return lineCrosses(pts, r, eps);
  for (let i = 1; i < pts.length; i += 1) if (segmentCrossesDiamond(pts[i - 1], pts[i], r, eps)) return true;
  return false;
}

/** Whether two segments cross or touch. */
export function segmentsMeet(a, b, c, d) {
  const cross = (o, p, q) => (p[0] - o[0]) * (q[1] - o[1]) - (p[1] - o[1]) * (q[0] - o[0]);
  const d1 = cross(c, d, a);
  const d2 = cross(c, d, b);
  const d3 = cross(a, b, c);
  const d4 = cross(a, b, d);
  if (((d1 > 0 && d2 < 0) || (d1 < 0 && d2 > 0)) && ((d3 > 0 && d4 < 0) || (d3 < 0 && d4 > 0))) return true;
  const on = (o, p, q) => Math.min(o[0], p[0]) <= q[0] && q[0] <= Math.max(o[0], p[0]) && Math.min(o[1], p[1]) <= q[1] && q[1] <= Math.max(o[1], p[1]);
  return (d1 === 0 && on(c, d, a)) || (d2 === 0 && on(c, d, b)) || (d3 === 0 && on(a, b, c)) || (d4 === 0 && on(a, b, d));
}

/** Whether two polylines cross. */
export function linesMeet(p, q) {
  for (let i = 1; i < p.length; i += 1) for (let j = 1; j < q.length; j += 1) if (segmentsMeet(p[i - 1], p[i], q[j - 1], q[j])) return true;
  return false;
}

/**
 * formats/figure.json's drawn width and height for `room`; a height of 0 means no limit. A system network reads left to
 * right, so it has its own width (system-width) when `resolved` (one Resolved or one per state) is one.
 */
export function roomSize(room, resolved) {
  const get = (id) => FIGURE.limits.list.find((l) => l.id === id)?.[room];
  const figure = [resolved ?? []].flat()[0]?.figure;
  const system = figure?.form === "network" && figure.network?.style === "system";
  return { width: (system && get("system-width")) || get("width"), height: get("height") };
}

const isBoxy = (item) => item.t === "box" || item.t === "pic";

/** Two boxes of one part, one of them hand-drawn: pieces of one shape of the system look (a cylinder's lid on its body). */
export const oneShape = (a, b) => a.part === b.part && Boolean(a.sketch || b.sketch);

/**
 * @param {object} laid a Laid
 * @param {object[]} markItems the items placeMarks gave
 * @param {string} room page, lesson or interview
 * @param {object|object[]} [resolved] the Resolved (or one per state) the Laid was made from
 * @returns {{code: "too-big" | "overlap" | "clipped", at: string, have?: number, limit?: number, hint: string}[]}
 *   `at` is "/" for the whole figure. With `resolved` it is a path into the figure, as for every
 *   other refusal (figure.json refusal.shape): the part's path, or a stored mark's. Without it, or
 *   for a mark a cue made, which has no path, it is the part key or mark:<id>.
 */
export function check(laid, markItems = [], room, resolved) {
  const out = [];
  const items = laid.items;
  const paths = pathsOf(resolved);
  const name = (key) => paths.get(key) ?? key;
  const kinds = kindsOf(resolved);
  const background = (i) => BACKGROUND.has(kinds.get(items[i].part));
  const bothSketch = (i, j) => kinds.get(items[i].part) === "sketchpart" && kinds.get(items[j].part) === "sketchpart";
  const bothMessages = (i, j) => kinds.get(items[i].part) === "message" && kinds.get(items[j].part) === "message";
  const bounds = items.map(itemBounds);
  const seen = new Set();
  const report = (code, at, hint, extra = {}) => {
    const key = `${code} ${at} ${hint}`;
    if (seen.has(key)) return;
    seen.add(key);
    out.push({ code, at: name(at), ...extra, hint });
  };

  // too-big: the ink of the figure and its marks against the room.
  const ink = union([...bounds, ...markItems.map(itemBounds)]);
  const { width, height } = roomSize(room, resolved);
  if (ink && typeof width === "number" && ink[2] > width + EPS) report("too-big", "/", "the figure is wider than the board allows", { have: Math.ceil(ink[2]), limit: width });
  if (ink && typeof height === "number" && height > 0 && ink[3] > height + EPS) report("too-big", "/", "the figure is taller than the board allows", { have: Math.ceil(ink[3]), limit: height });

  // A container holds another box wholly: lines may cross it and labels may sit in it.
  const container = items.map((item, i) => isBoxy(item) && items.some((other, j) => j !== i && isBoxy(other) && inside(bounds[j], bounds[i]) && !inside(bounds[i], bounds[j])));
  const boxes = items.map((item, i) => (isBoxy(item) ? i : -1)).filter((i) => i >= 0);
  const texts = items.map((item, i) => (item.t === "text" && item.text !== "" ? i : -1)).filter((i) => i >= 0);
  const lines = items.map((item, i) => (item.t === "line" ? i : -1)).filter((i) => i >= 0);

  // clipped: a text past the box it must fit.
  for (const i of texts) {
    const within = items[i].within;
    if (within !== undefined && items[within] && !inside(bounds[i], bounds[within])) {
      report("clipped", items[i].part, `the words "${items[i].text}" do not fit their box`, { have: Math.ceil(bounds[i][2]), limit: Math.floor(bounds[within][2]) });
    }
  }

  // A box on a box.
  for (let a = 0; a < boxes.length; a += 1) {
    for (let b = a + 1; b < boxes.length; b += 1) {
      const [i, j] = [boxes[a], boxes[b]];
      if (!intersects(bounds[i], bounds[j]) || inside(bounds[i], bounds[j]) || inside(bounds[j], bounds[i])) continue;
      if (background(i) || background(j) || bothSketch(i, j) || oneShape(items[i], items[j])) continue;
      report("overlap", items[i].part, `a box of ${name(items[i].part)} sits on a box of ${name(items[j].part)}`);
    }
  }

  // A label on a box: fine inside its own box, a box of its own part, or a container.
  const sitsIn = (i, j) => {
    const text = items[i];
    if (!inside(bounds[i], bounds[j])) return false;
    if (text.part === items[j].part || container[j]) return true;
    return text.within !== undefined && inside(bounds[text.within], bounds[j]);
  };
  for (const i of texts) {
    for (const j of boxes) {
      if (!intersects(bounds[i], bounds[j]) || sitsIn(i, j)) continue;
      if (items[i].within === j) continue; // clipped already says so
      if (bothSketch(i, j) || background(j)) continue;
      if (items[j].sketch && items[j].part === items[i].part) continue; // a piece of its own shape (a card behind)
      report("overlap", items[i].part, `the words "${items[i].text}" sit on a box of ${name(items[j].part)}`);
    }
  }
  // A label on a label.
  for (let a = 0; a < texts.length; a += 1) {
    for (let b = a + 1; b < texts.length; b += 1) {
      const [i, j] = [texts[a], texts[b]];
      if (intersects(bounds[i], bounds[j]) && !bothSketch(i, j)) report("overlap", items[i].part, `the words "${items[i].text}" sit on the words "${items[j].text}"`);
    }
  }
  // A line through a box, other than its own part's or a container.
  for (const i of lines) {
    for (const j of boxes) {
      if (items[i].part === items[j].part || container[j] || background(j) || bothSketch(i, j) || bothMessages(i, j)) continue;
      if (inside(bounds[i], bounds[j])) continue; // drawn on the box, not through it
      if (lineCrossesShape(items[i].pts, items[j], bounds[j])) report("overlap", items[i].part, `a line of ${name(items[i].part)} runs through a box of ${name(items[j].part)}`);
    }
  }

  // The marks' own items.
  const markBounds = markItems.map(itemBounds);
  markItems.forEach((mark, m) => {
    if (mark.t === "text" && mark.text !== "") {
      for (const j of [...boxes, ...texts]) {
        if (intersects(markBounds[m], bounds[j]) && !(isBoxy(items[j]) && container[j] && inside(markBounds[m], bounds[j]))) {
          report("overlap", mark.part, `the words of ${name(mark.part)} sit on ${name(items[j].part)}`);
        }
      }
      markItems.forEach((other, n) => {
        if (n > m && other.t === "text" && other.text !== "" && intersects(markBounds[m], markBounds[n])) report("overlap", mark.part, `the words of ${name(mark.part)} sit on the words of ${name(other.part)}`);
      });
    } else if (mark.t === "line" && !mark.fill) {
      const strikes = boxes.filter((j) => inside(markBounds[m], bounds[j]));
      for (const j of texts) {
        if (strikes.some((b) => inside(bounds[j], bounds[b]))) continue;
        if (mark.struck?.includes(items[j].part)) continue; // a cross through the words of the part it strikes
        if (lineCrosses(mark.pts, bounds[j])) report("overlap", mark.part, `a line of ${name(mark.part)} runs through the words "${items[j].text}"`);
      }
      markItems.forEach((other, k) => {
        if (k !== m && other.t === "text" && other.text !== "" && lineCrosses(mark.pts, markBounds[k])) report("overlap", mark.part, `a line of ${name(mark.part)} runs through the words of ${name(other.part)}`);
      });
    }
  });
  return out;
}

/** Kinds of part whose box stands behind the others. */
const BACKGROUND = new Set(["group", "frame"]);

/** Part key to its kind, from the Resolved (or one per state). */
function kindsOf(resolved) {
  const map = new Map();
  for (const r of [resolved ?? []].flat()) for (const p of r.parts ?? []) if (!map.has(p.key)) map.set(p.key, p.kind);
  return map;
}

/** Part key, and mark:<id> of a stored mark, to its path in the figure. */
function pathsOf(resolved) {
  const map = new Map();
  for (const r of [resolved ?? []].flat()) {
    for (const p of r.parts ?? []) if (!map.has(p.key)) map.set(p.key, p.path);
    const stored = (list, root) => (Array.isArray(list) ? list : []).forEach((m, i) => {
      if (m && typeof m.id === "string" && !map.has(`mark:${m.id}`)) map.set(`mark:${m.id}`, `${root}/marks/${i}`);
    });
    stored(r.figure?.marks, "");
    (Array.isArray(r.figure?.figures) ? r.figure.figures : []).forEach((child, k) => stored(child?.marks, `/figures/${k}`));
  }
  return map;
}
