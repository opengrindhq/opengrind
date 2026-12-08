// A defect report for any laid figure, read from the laid scene alone: the Laid's items and the
// items placeMarks gave. It knows nothing of the figure's form, id or words beyond what is drawn,
// so the same rules hold for every figure. It is a measure, not a gate (check.js is the gate).
//
//   import { defectsOf, summarize, KINDS } from "./defects.mjs";
//   defectsOf(laid, markItems) -> { counts: {kind: n}, found: [{kind, at, hint}] }
//
// The kinds, each read from geometry and the items' own fields (t, part, start, end, within):
//   box-on-box          two boxes share area and neither holds the other
//   words-on-box        words sit on a box that is not theirs and does not hold them
//   words-on-words      two words share area
//   words-out-of-box    words cross the edge of their own box, or of the box they must fit
//   line-through-words  a line runs through words
//   line-through-box    a line runs through a box it does not end at
//   heads-stacked       two arrowheads' tips closer than STACKED
//   heads-crowded       two arrowheads' tips closer than an arrowhead's length, and not stacked
//   label-far           words further than FAR from every other item of their own part
//   label-nearer-other  words nearer another part's line or box than any of their own part's
//   label-between       a link's words with another link less than twice as far as their own, so
//                       the two lines read as equally theirs
//   outside-figure      an item past the figure's edge (the Laid's width and height)
//   lines-cross         two lines joining parts cross, away from their ends
//   line-jog            a line steps aside by less than JOG between two runs that go the same way
//   gap-nearer-other    boxes of one list stand on lines no nearer each other than to another list's
//                       boxes, so a wrapped line reads as the next list's (bars are not read)
//   no-data             nothing is drawn but words and bare rules: no box, picture or line of the data
//   round-not-round     an ellipse that holds words is not a circle
//   words-out-of-shape  words inside their box's bounds but past its outline: an ellipse's curve or
//                       a diamond's sides
//   token-broken        a number or a word cut across lines: a line break inside one, or one wider
//                       than its words' box by the shipped fonts, which a renderer that wraps words
//                       to their box (Excalidraw does) breaks letter by letter
//   mark-covers-words   a mark's filled box drawn over words, in the order the ink skin draws
//   marks-cross         a line of one mark crosses a line of another, away from their ends: two
//                       leaders, or an arrow over a callout's leader, read as one tangle
//   tip-off-target      a pointer's or a callout's line that names its target (aim) ends outside it
//                       on another part's box, as a pointer at a table's first row ending in the next
//   tip-short           a pointer's tip (an arrow end that names its target) not TIP_IN or more inside
//                       its target: on its edge or outside it
//   leader-through-parts a pointer's or a callout's line crosses a box of the figure that neither holds
//                       its target nor is held by it, as a shaft up through a table's other rows
//
// Readings that keep what layouts draw on purpose out of the count, all structural:
// - A line's words on a patch of paper of their own part sit on that line on purpose: the line runs under the patch.
// - The boxes of one part, one of them hand-drawn, are pieces of one shape of the system look, never on each other.
// - A box that wholly holds a box or a line of another part is a background (a group, a frame):
//   lines and words of other parts may cross its edge and sit in it.
// - A line wholly inside a box is drawn on that box (a divider, a strike), not through it.
// - A line may end inside or on the edge of a box: that is the box it ends at.
// - A mark's box is a tint or a ring round its target, so it covers nothing; a mark's line wholly
//   inside a box strikes what is in it, and a mark's line may cross boxes, as an arrow over a
//   table does (check.js reads marks so too).
// - Words wholly inside a box of their own part, or inside a background, sit where they belong.
// - A line crossing a thin box (a bar, its short side at most BAR) across that side passes in front
//   of it, as a message passes a busy bar.
// - Words of one part stacked line under line are one block of words; a label is that block.
// - A link's words (their part draws only lines that join boxes) are far when their line is, lined
//   up with it or not: nothing else says which line they name.
// - Far words of a part drawn as one box, lined up with the line of like boxes of its list that the
//   box stands on, nothing between, close that line (a strip's `then` comes with its last cell).
// - A label's own drawing is its part's boxes and lines, those of the parts under it (a part key
//   is a path: /a#1 holds /a/1/...), and the part's place in the Laid when that place does not
//   hold the words (a band's row, say). Only words whose nearest own drawing is a line are read as a
//   line's label, and only other lines can steal them: words beside a box name the box.

import STYLE from "../../src/engine/layout/style.json" with { type: "json" };
import { inside, intersects, lineCrosses, oneShape } from "../../src/engine/layout/check.js";
import { itemBounds } from "../../src/engine/layout/frame.js";
import { measure } from "../../src/engine/layout/measure.js";
import { inkOrder } from "../../src/engine/ink.js";

export const KINDS = [
  "box-on-box",
  "words-on-box",
  "words-on-words",
  "words-out-of-box",
  "line-through-words",
  "line-through-box",
  "heads-stacked",
  "heads-crowded",
  "label-far",
  "label-nearer-other",
  "label-between",
  "outside-figure",
  "lines-cross",
  "line-jog",
  "gap-nearer-other",
  "no-data",
  "round-not-round",
  "words-out-of-shape",
  "token-broken",
  "mark-covers-words",
  "marks-cross",
  "tip-off-target",
  "tip-short",
  "leader-through-parts",
];

/** How far inside its target a pointer's tip ends at the least, in px. */
export const TIP_IN = 2;

/** Whether rect r lies within the outline of box item b: an ellipse's curve, a diamond's sides. */
function inShape(r, b) {
  const [cx, cy, a, c] = [b.x + b.w / 2, b.y + b.h / 2, b.w / 2, b.h / 2];
  if (a <= 0 || c <= 0) return false;
  const corners = [[r[0], r[1]], [r[0] + r[2], r[1]], [r[0], r[1] + r[3]], [r[0] + r[2], r[1] + r[3]]];
  const slack = EPS;
  if (b.shape === "ellipse") return corners.every(([x, y]) => ((x - cx) / (a + slack)) ** 2 + ((y - cy) / (c + slack)) ** 2 <= 1);
  if (b.shape === "diamond") return corners.every(([x, y]) => Math.abs(x - cx) / (a + slack) + Math.abs(y - cy) / (c + slack) <= 1);
  return true;
}

/** Tips nearer than this are one point. */
export const STACKED = 4;
/** Tips nearer than an arrowhead's length crowd each other. */
export const CROWDED = STYLE.line.arrow;
/** Words further than two label gaps and a line of small words from their own part are adrift. */
export const FAR = 2 * STYLE.gap.label + STYLE.sizes.label * STYLE.lineHeight.hand;
/** Another part must be nearer by more than this to steal a label. */
export const NEARER = 2;
/** A box no wider (or taller) than this is a bar. */
export const BAR = 12;
/** A step aside shorter than this, between two runs going the same way, is a jog. */
export const JOG = STYLE.gap.lane;
/** Crossings shallower than this are touching, not through. */
const EPS = 1;

const isBoxy = (item) => item.t === "box" || item.t === "pic";
const isWords = (item) => item.t === "text" && item.text !== "";
/** A mark's item: its part is mark:<id> (contracts/laid.schema.json). */
const isMark = (item) => item.part.startsWith("mark:");

/** Distance between two points. */
const dist = (p, q) => Math.hypot(p[0] - q[0], p[1] - q[1]);

/** Distance from point p to segment a..b. */
function pointSegment(p, a, b) {
  const dx = b[0] - a[0];
  const dy = b[1] - a[1];
  const len = dx * dx + dy * dy;
  const t = len === 0 ? 0 : Math.max(0, Math.min(1, ((p[0] - a[0]) * dx + (p[1] - a[1]) * dy) / len));
  return dist(p, [a[0] + t * dx, a[1] + t * dy]);
}

/** Distance from a point to a rect, 0 inside. */
function pointRect(p, [x, y, w, h]) {
  const dx = Math.max(x - p[0], 0, p[0] - (x + w));
  const dy = Math.max(y - p[1], 0, p[1] - (y + h));
  return Math.hypot(dx, dy);
}

/** Distance between two rects, 0 when they touch. */
export function rectRect(a, b) {
  const dx = Math.max(b[0] - (a[0] + a[2]), 0, a[0] - (b[0] + b[2]));
  const dy = Math.max(b[1] - (a[1] + a[3]), 0, a[1] - (b[1] + b[3]));
  return Math.hypot(dx, dy);
}

/** Distance from a polyline to a rect, 0 when it touches or enters. */
export function lineRect(pts, r) {
  let best = Infinity;
  const corners = [[r[0], r[1]], [r[0] + r[2], r[1]], [r[0], r[1] + r[3]], [r[0] + r[2], r[1] + r[3]]];
  for (let i = 1; i < pts.length; i += 1) {
    const [a, b] = [pts[i - 1], pts[i]];
    if (lineCrosses([a, b], r, 0)) return 0;
    best = Math.min(best, pointRect(a, r), pointRect(b, r), ...corners.map((c) => pointSegment(c, a, b)));
  }
  if (pts.length === 1) best = pointRect(pts[0], r);
  return best;
}

/** Distance from words' rect to an item. */
function toItem(r, item, bounds) {
  return item.t === "line" ? lineRect(item.pts, r) : rectRect(r, bounds);
}

/** r shrunk by e on every side. */
const shrink = ([x, y, w, h], e) => [x + e, y + e, Math.max(0, w - 2 * e), Math.max(0, h - 2 * e)];
/** r grown by e on every side. */
const grow = ([x, y, w, h], e) => [x - e, y - e, w + 2 * e, h + 2 * e];

/**
 * Whether a block of words lines up with item j across, with nothing drawn in the gap between them
 * but straight bare rules that run right across it (an axis) and lines leaving that drawing: a header to the left of its row, a
 * caption under its table, a category under its point. Such words read as j's however far.
 */
function levelAndClear(r, j, own, items, bounds, rect = bounds[j]) {
  const b = rect;
  const across = (lo0, len0, lo1, len1) => Math.min(lo0 + len0, lo1 + len1) - Math.max(lo0, lo1) > 0;
  let gap = null;
  let wide = false; // the words are beside the drawing, the gap runs left to right
  if (across(r[1], r[3], b[1], b[3])) {
    wide = true;
    const [x0, x1] = r[0] + r[2] <= b[0] ? [r[0] + r[2], b[0]] : [b[0] + b[2], r[0]];
    const y0 = Math.max(r[1], b[1]);
    gap = [x0, y0, x1 - x0, Math.min(r[1] + r[3], b[1] + b[3]) - y0];
  } else if (across(r[0], r[2], b[0], b[2])) {
    const [y0, y1] = r[1] + r[3] <= b[1] ? [r[1] + r[3], b[1]] : [b[1] + b[3], r[1]];
    const x0 = Math.max(r[0], b[0]);
    gap = [x0, y0, Math.min(r[0] + r[2], b[0] + b[2]) - x0, y1 - y0];
  }
  if (!gap || gap[2] <= 0 || gap[3] <= 0) return false;
  const rule = (item) => item.t === "line" && !item.curved && !item.start && !item.end && item.pts.length === 2 && spansGap(item.pts, gap, wide);
  const attached = (item) => item.t === "line" && [item.pts[0], item.pts[item.pts.length - 1]].some((p) => pointRect(p, b) <= EPS);
  return items.every((item, k) => own.includes(k) || item.t === "text" || rule(item) || attached(item) || !intersects(itemBounds(item), gap, EPS));
}

/**
 * Whether a straight segment is a rule of the gap: one that runs right across it, past both its
 * sides (an axis), or one that runs along it, from side to side, as a tick does.
 */
function spansGap([a, b], [x, y, w, h], wide) {
  const horizontal = a[1] === b[1];
  const vertical = a[0] === b[0];
  if (!horizontal && !vertical) return false;
  const across = wide ? vertical : horizontal; // the gap runs between words and their drawing
  if (across) return wide ? Math.min(a[1], b[1]) <= y + EPS && Math.max(a[1], b[1]) >= y + h - EPS : Math.min(a[0], b[0]) <= x + EPS && Math.max(a[0], b[0]) >= x + w - EPS;
  return true; // along the gap: a tick from the drawing towards the words
}

/** A part key as a path: /a#1 is /a/1. */
const norm = (part) => part.replace(/#/g, "/");

/** Whether a polyline crosses the thin box r across its short side only. */
function acrossBar(pts, r) {
  const [, , w, h] = r;
  if (Math.min(w, h) > BAR) return false;
  for (let i = 1; i < pts.length; i += 1) {
    const [a, b] = [pts[i - 1], pts[i]];
    if (!lineCrosses([a, b], r, 0)) continue;
    const along = w <= h ? Math.abs(b[1] - a[1]) : Math.abs(b[0] - a[0]);
    if (along > BAR) return false;
  }
  return true;
}

/**
 * Words of one part stacked line under line, as blocks: {part, r, first}. Two words join when they
 * share a part, overlap across, and the gap between them is under half a line.
 */
function blocksOf(words, items, bounds) {
  const blocks = [];
  const sorted = [...words].sort((a, b) => bounds[a][1] - bounds[b][1] || bounds[a][0] - bounds[b][0]);
  for (const i of sorted) {
    const b = bounds[i];
    const joins = blocks.find((k) => {
      if (k.part !== items[i].part) return false;
      const gap = b[1] - (k.last[1] + k.last[3]);
      return gap >= -EPS && gap < k.last[3] / 2 && b[0] < k.r[0] + k.r[2] && k.r[0] < b[0] + b[2];
    });
    if (joins) {
      const [x0, y0] = [Math.min(joins.r[0], b[0]), Math.min(joins.r[1], b[1])];
      const [x1, y1] = [Math.max(joins.r[0] + joins.r[2], b[0] + b[2]), Math.max(joins.r[1] + joins.r[3], b[1] + b[3])];
      joins.r = [x0, y0, x1 - x0, y1 - y0];
      joins.last = b;
    } else blocks.push({ part: items[i].part, r: b, last: b, first: i });
  }
  return blocks;
}

/** The points where segments a..b and c..d cross, away from every end by more than EPS: one point or none. */
function crossingOf(a, b, c, d) {
  const r = [b[0] - a[0], b[1] - a[1]];
  const q = [d[0] - c[0], d[1] - c[1]];
  const den = r[0] * q[1] - r[1] * q[0];
  if (Math.abs(den) < 1e-9) return null; // parallel or along each other: touching, not crossing
  const t = ((c[0] - a[0]) * q[1] - (c[1] - a[1]) * q[0]) / den;
  const u = ((c[0] - a[0]) * r[1] - (c[1] - a[1]) * r[0]) / den;
  const lenR = Math.hypot(...r);
  const lenQ = Math.hypot(...q);
  if (t * lenR <= EPS || (1 - t) * lenR <= EPS || u * lenQ <= EPS || (1 - u) * lenQ <= EPS) return null;
  return [a[0] + t * r[0], a[1] + t * r[1]];
}

/** The steps aside of a line shorter than JOG between two runs going the same way: [length]. */
function jogsOf(item) {
  if (item.curved || item.pts.length < 4) return [];
  const out = [];
  const pts = item.pts;
  for (let i = 1; i + 2 < pts.length; i += 1) {
    const before = [pts[i][0] - pts[i - 1][0], pts[i][1] - pts[i - 1][1]];
    const step = [pts[i + 1][0] - pts[i][0], pts[i + 1][1] - pts[i][1]];
    const after = [pts[i + 2][0] - pts[i + 1][0], pts[i + 2][1] - pts[i + 1][1]];
    const len = Math.hypot(...step);
    if (len <= EPS || len >= JOG) continue;
    const same = before[0] * after[0] + before[1] * after[1] > 0 && Math.abs(before[0] * after[1] - before[1] * after[0]) < 1e-6 * Math.hypot(...before) * Math.hypot(...after);
    const across = Math.abs(before[0] * step[0] + before[1] * step[1]) < 1e-6 * Math.hypot(...before) * len;
    if (same && across) out.push(len);
  }
  return out;
}

/** The list a part is an item of: its key without its last step (/a/1#2 is in /a/1). */
const listOf = (part) => norm(part).replace(/\/[^/]*$/, "");

/**
 * The line of boxes a part's lone box stands on: the boxes of its list with the same top and size,
 * side by side. {boxes, rect}, or null when the part's drawing is not one box.
 */
function lineOfBoxes(own, items, bounds, boxes) {
  if (own.length !== 1 || !boxes.includes(own[0])) return null;
  const b = bounds[own[0]];
  const list = listOf(items[own[0]].part);
  const like = boxes.filter((j) => listOf(items[j].part) === list && Math.abs(bounds[j][1] - b[1]) <= EPS && Math.abs(bounds[j][2] - b[2]) <= EPS && Math.abs(bounds[j][3] - b[3]) <= EPS);
  const x0 = Math.min(...like.map((j) => bounds[j][0]));
  const x1 = Math.max(...like.map((j) => bounds[j][0] + bounds[j][2]));
  return { boxes: like, rect: [x0, b[1], x1 - x0, b[3]] };
}

/** The arrowhead tips of a line: [{point, head}]. */
function tipsOf(item) {
  const out = [];
  if (item.t !== "line" || item.pts.length < 2) return out;
  if (item.start) out.push(item.pts[0]);
  if (item.end) out.push(item.pts[item.pts.length - 1]);
  return out;
}

/**
 * The defects of one laid figure and its marks' items.
 * @param {object} laid a Laid
 * @param {object[]} [markItems] the items placeMarks gave
 * @param {{order?: Function}} [options] order(laid, markItems): the draw order, as ink.js inkOrder gives it
 * @returns {{counts: Record<string, number>, found: {kind: string, at: string, hint: string}[]}}
 */
export function defectsOf(laid, markItems = [], { order = inkOrder } = {}) {
  const items = [...laid.items, ...markItems];
  const figureCount = laid.items.length;
  const bounds = items.map(itemBounds);
  const found = [];
  const seen = new Set();
  const add = (kind, at, hint) => {
    const key = `${kind}|${at}|${hint}`;
    if (seen.has(key)) return;
    seen.add(key);
    found.push({ kind, at, hint });
  };
  const idx = (pred) => items.map((item, i) => (pred(item) ? i : -1)).filter((i) => i >= 0);
  // A mark's box is a tint or a ring drawn under or round its target: it covers nothing.
  const boxes = idx((item) => isBoxy(item) && !isMark(item));
  const words = idx(isWords);
  const lines = idx((item) => item.t === "line" && item.pts.length >= 2);
  const say = (i) => (items[i].t === "text" ? `"${items[i].text}"` : items[i].part);

  // A background: a figure box wholly holding a box or a line of another part.
  const background = items.map(
    (item, i) => isBoxy(item) && i < figureCount && [...boxes, ...lines].some((j) => j < figureCount && items[j].part !== item.part && j !== i && inside(bounds[j], bounds[i]) && !inside(bounds[i], bounds[j])),
  );

  // outside-figure.
  const edge = [0, 0, laid.width, laid.height];
  items.forEach((item, i) => {
    if (item.t === "text" && item.text === "") return;
    if (!inside(bounds[i], edge)) add("outside-figure", item.part, `${say(i)} reaches past the figure's edge`);
  });

  // box-on-box.
  for (let a = 0; a < boxes.length; a += 1) {
    for (let b = a + 1; b < boxes.length; b += 1) {
      const [i, j] = [boxes[a], boxes[b]];
      if (!intersects(bounds[i], bounds[j], EPS) || inside(bounds[i], bounds[j]) || inside(bounds[j], bounds[i])) continue;
      if (background[i] || background[j] || oneShape(items[i], items[j])) continue;
      add("box-on-box", items[i].part, `a box of ${items[i].part} sits on a box of ${items[j].part}`);
    }
  }

  // words on boxes, and words out of their own box.
  for (const i of words) {
    const text = items[i];
    const r = shrink(bounds[i], EPS);
    const within = text.within !== undefined && text.within < figureCount ? text.within : undefined;
    if (within !== undefined && !inside(bounds[i], bounds[within])) add("words-out-of-box", text.part, `the words ${say(i)} do not fit their box`);
    for (const j of boxes) {
      if (j === within || !intersects(r, bounds[j], 0)) continue;
      const whole = inside(bounds[i], bounds[j]);
      if (items[j].part === text.part) {
        if (!whole) add("words-out-of-box", text.part, `the words ${say(i)} cross the edge of their own box`);
        continue;
      }
      if (whole && (background[j] || (within !== undefined && inside(bounds[within], bounds[j])))) continue;
      add("words-on-box", text.part, `the words ${say(i)} sit on a box of ${items[j].part}`);
    }
  }

  // words-on-words.
  for (let a = 0; a < words.length; a += 1) {
    for (let b = a + 1; b < words.length; b += 1) {
      const [i, j] = [words[a], words[b]];
      if (intersects(bounds[i], bounds[j], EPS)) add("words-on-words", items[i].part, `the words ${say(i)} sit on the words ${say(j)}`);
    }
  }

  // Lines through words and boxes.
  for (const i of lines) {
    const line = items[i];
    const ends = [line.pts[0], line.pts[line.pts.length - 1]];
    // A mark's line wholly inside a box strikes what is in it.
    const strikes = isMark(line) ? boxes.filter((j) => inside(bounds[i], bounds[j])) : [];
    for (const j of words) {
      if (strikes.some((b) => inside(bounds[j], bounds[b]))) continue;
      // A line's own words on a patch of paper over it (the system look) are meant to sit on it.
      if (items[j].part === line.part && boxes.some((b) => items[b].part === line.part && items[b].fill === "paper" && inside(bounds[j], bounds[b]))) continue;
      if (lineCrosses(line.pts, shrink(bounds[j], EPS), 0)) add("line-through-words", line.part, `a line of ${line.part} runs through the words ${say(j)}`);
    }
    for (const j of boxes) {
      if (isMark(line) || items[j].part === line.part || background[j]) continue; // a mark is drawn over the figure
      if (inside(bounds[i], bounds[j])) continue; // drawn on the box
      if (ends.some((p) => pointRect(p, bounds[j]) <= EPS)) continue; // the box it ends at
      if (acrossBar(line.pts, bounds[j])) continue;
      if (lineCrosses(line.pts, bounds[j], EPS)) add("line-through-box", line.part, `a line of ${line.part} runs through a box of ${items[j].part}`);
    }
  }

  // Arrowheads.
  const tips = lines.flatMap((i) => tipsOf(items[i]).map((point) => ({ point, part: items[i].part, i })));
  for (let a = 0; a < tips.length; a += 1) {
    for (let b = a + 1; b < tips.length; b += 1) {
      if (tips[a].i === tips[b].i) continue;
      const d = dist(tips[a].point, tips[b].point);
      if (d < STACKED) add("heads-stacked", tips[a].part, `arrowheads of ${tips[a].part} and ${tips[b].part} meet at one point`);
      else if (d < CROWDED) add("heads-crowded", tips[a].part, `arrowheads of ${tips[a].part} and ${tips[b].part} are ${d.toFixed(1)} px apart`);
    }
  }

  // Links: lines of a part with no box of its own that join two boxes, not drawn on a box.
  const boxed = new Set(boxes.map((j) => items[j].part));
  const atBox = (p) => boxes.some((j) => pointRect(p, bounds[j]) <= 2 * EPS);
  const joins = (i) => !boxed.has(items[i].part) && atBox(items[i].pts[0]) && atBox(items[i].pts[items[i].pts.length - 1]);
  const drawnOn = (i) => boxes.some((j) => inside(bounds[i], bounds[j]));
  const crossing = lines.filter((i) => i < figureCount && !drawnOn(i) && joins(i));

  // Labels: blocks of words against their own part's drawing, and against other parts' lines.
  const targets = [...boxes, ...lines];
  const ownOf = (part) => {
    const under = `${norm(part)}/`;
    return targets.filter((j) => items[j].part === part || norm(items[j].part).startsWith(under));
  };
  for (const block of blocksOf(words, items, bounds)) {
    const { part, r, first } = block;
    const own = ownOf(part);
    if (!own.length && !laid.parts?.[part]) continue;
    let near = Infinity;
    let nearLine = false;
    // The place the layout gave the part, when it is not just the ink round these words.
    const place = laid.parts?.[part]?.box;
    if (place && !inside(r, place)) near = rectRect(r, place);
    for (const j of own) {
      const d = toItem(r, items[j], bounds[j]);
      if (d < near || (d === near && items[j].t !== "line")) [near, nearLine] = [d, items[j].t === "line"];
    }
    if (near === Infinity) continue; // words that are their part's whole drawing name nothing else
    const link = own.length > 0 && own.every((j) => crossing.includes(j));
    if (near > FAR) {
      // Far words lined up with some drawing of their own, nothing between, are anchored to it; a link's words are not.
      if (!link && own.some((j) => levelAndClear(r, j, own, items, bounds))) continue;
      // Words of a box lined up with the line of like boxes of its list that the box stands on,
      // nothing between, are anchored to that line (words that close a strip of cells).
      const line = lineOfBoxes(own, items, bounds, boxes);
      if (line && levelAndClear(r, line.boxes[0], [...own, ...line.boxes], items, bounds, line.rect)) continue;
      add("label-far", part, `the words ${say(first)} are ${Math.round(near)} px from their own ${part}`);
    }
    if (near <= 0 || !nearLine) continue;
    // A link's words with another link within twice their own line's distance.
    if (link && near <= FAR) {
      const rival = crossing.find((j) => items[j].part !== part && !own.includes(j) && lineRect(items[j].pts, r) + NEARER >= near && lineRect(items[j].pts, r) < 2 * near - EPS);
      if (rival !== undefined) add("label-between", part, `the words ${say(first)} are ${Math.round(near)} px from their own line and ${Math.round(lineRect(items[rival].pts, r))} px from ${items[rival].part}`);
    }
    for (const j of lines) {
      if (items[j].part === part || own.includes(j)) continue;
      const d = lineRect(items[j].pts, r);
      if (d + NEARER < near) {
        add("label-nearer-other", part, `the words ${say(first)} are nearer ${items[j].part} (${Math.round(d)} px) than their own (${Math.round(near)} px)`);
        break;
      }
    }
  }

  // Lines crossing: links, lines of a part with no box of its own that join two boxes, away from
  // both lines' ends. A line of a part that has a box is drawn with that box, and others cross it (a
  // lifeline, a message's bar); a line with an end at no box is a rule (an axis); a line wholly
  // inside a box is drawn on it (a divider); a mark is drawn over the figure. None of them counts.
  for (let a = 0; a < crossing.length; a += 1) {
    for (let b = a + 1; b < crossing.length; b += 1) {
      const [i, j] = [crossing[a], crossing[b]];
      if (items[i].part === items[j].part || !intersects(bounds[i], bounds[j], -EPS)) continue;
      const [p, q] = [items[i].pts, items[j].pts];
      for (let s = 1; s < p.length; s += 1) {
        for (let t = 1; t < q.length; t += 1) {
          const at = crossingOf(p[s - 1], p[s], q[t - 1], q[t]);
          if (at) found.push({ kind: "lines-cross", at: items[i].part, hint: `a line of ${items[i].part} crosses a line of ${items[j].part} at ${Math.round(at[0])},${Math.round(at[1])}` });
        }
      }
    }
  }

  // Jogs.
  for (const i of lines) {
    if (i >= figureCount) continue;
    for (const len of jogsOf(items[i])) found.push({ kind: "line-jog", at: items[i].part, hint: `a line of ${items[i].part} steps aside ${len.toFixed(1)} px` });
  }

  // Boxes of one list on lines further apart than the gap to another list's boxes. Only boxes that
  // stand alone (not in another box, not a background) are read, only up and down, and only against
  // boxes of their list of the same size, as the lines of a wrapped list are.
  const loose = boxes.filter((i) => i < figureCount && !background[i] && Math.min(bounds[i][2], bounds[i][3]) > BAR && !boxes.some((j) => j !== i && inside(bounds[i], bounds[j]) && !inside(bounds[j], bounds[i])));
  for (const i of loose) {
    const r = bounds[i];
    let own = Infinity;
    let other = Infinity;
    let otherPart = null;
    for (const j of loose) {
      if (j === i) continue;
      const b = bounds[j];
      if (Math.min(r[0] + r[2], b[0] + b[2]) - Math.max(r[0], b[0]) <= EPS) continue; // not above or below
      const gap = b[1] >= r[1] + r[3] - EPS ? b[1] - (r[1] + r[3]) : r[1] >= b[1] + b[3] - EPS ? r[1] - (b[1] + b[3]) : null;
      if (gap === null) continue;
      if (listOf(items[j].part) === listOf(items[i].part)) {
        if (Math.abs(b[2] - r[2]) <= EPS && Math.abs(b[3] - r[3]) <= EPS) own = Math.min(own, gap);
      }
      else if (gap < other) [other, otherPart] = [gap, items[j].part];
    }
    if (own > EPS && own < Infinity && other <= own) add("gap-nearer-other", items[i].part, `a box of ${items[i].part} is ${Math.round(own)} px from its own list's next line and ${Math.round(other)} px from ${otherPart}`);
  }

  // Words in round and pointed shapes: the shape their words are in (their `within`, else a box of
  // their own part that wholly holds them).
  const shapeOf = (i) => {
    const text = items[i];
    if (text.within !== undefined && text.within < figureCount && items[text.within]?.t === "box") return text.within;
    return boxes.find((j) => items[j].t === "box" && items[j].part === text.part && inside(bounds[i], bounds[j]));
  };
  const roundSeen = new Set();
  for (const i of words) {
    const j = shapeOf(i);
    if (j === undefined) continue;
    const b = items[j];
    if (b.shape === "ellipse" && Math.abs(b.w - b.h) > EPS && !roundSeen.has(j)) {
      roundSeen.add(j);
      add("round-not-round", b.part, `the ellipse of ${b.part} holding ${say(i)} is ${Math.round(b.w)} by ${Math.round(b.h)}`);
    }
    if (inside(bounds[i], bounds[j]) && !inShape(shrink(bounds[i], EPS), b)) add("words-out-of-shape", items[i].part, `the words ${say(i)} reach past the ${b.shape} of ${b.part}`);
  }

  // Tokens cut across lines.
  for (const i of words) {
    const text = items[i];
    if (/\S\n\S/.test(text.text)) add("token-broken", text.part, `the words ${say(i)} break a word across lines`);
    const font = { font: text.font ?? "hand", size: text.size ?? STYLE.sizes.words };
    const token = String(text.text).split(/\s+/).reduce((a, b) => (measure.text(b, font).w > measure.text(a, font).w ? b : a), "");
    const w = measure.text(token, font).w;
    if (w > text.w + EPS) add("token-broken", text.part, `"${token}" is ${w} px wide in words ${Math.round(text.w)} px wide`);
  }

  // A mark's filled box drawn over words: in the ink's order the tint comes after them.
  const drawn = new Map(order(laid, markItems).map(([from, i], k) => [from === "i" ? i : figureCount + i, k]));
  for (const j of items.keys()) {
    const tint = items[j];
    if (j < figureCount || tint.t !== "box" || !tint.fill) continue;
    for (const i of words) {
      if (intersects(shrink(bounds[i], EPS), bounds[j], 0) && drawn.get(j) > drawn.get(i)) {
        add("mark-covers-words", tint.part, `the tint of ${tint.part} is drawn over the words ${say(i)}`);
      }
    }
  }

  // Marks' lines crossing each other: of two marks, away from both lines' ends.
  // A strike lies wholly inside the box it strikes, so it crosses nothing.
  const strike = (i) => boxes.some((j) => j < figureCount && inside(bounds[i], bounds[j]));
  const markLines = [...items.keys()].filter((i) => i >= figureCount && items[i].t === "line" && !strike(i));
  for (let a = 0; a < markLines.length; a += 1) {
    for (let b = a + 1; b < markLines.length; b += 1) {
      const [i, j] = [markLines[a], markLines[b]];
      if (items[i].part === items[j].part || !intersects(bounds[i], bounds[j], -EPS)) continue;
      const [p, q] = [items[i].pts, items[j].pts];
      let at = null;
      for (let s = 1; s < p.length && !at; s += 1) for (let t = 1; t < q.length && !at; t += 1) at = crossingOf(p[s - 1], p[s], q[t - 1], q[t]);
      if (at) found.push({ kind: "marks-cross", at: items[i].part, hint: `a line of ${items[i].part} crosses a line of ${items[j].part} at ${Math.round(at[0])},${Math.round(at[1])}` });
    }
  }

  // A leader's tip on another part: outside its own target and inside a box of the figure that does not hold that target.
  const within = (p, r) => p[0] > r[0] + EPS && p[0] < r[0] + r[2] - EPS && p[1] > r[1] + EPS && p[1] < r[1] + r[3] - EPS;
  for (const i of items.keys()) {
    const item = items[i];
    if (i < figureCount || item.t !== "line" || !Array.isArray(item.aim)) continue;
    const tip = item.pts.at(-1);
    if (within(tip, item.aim)) continue;
    const other = boxes.find((j) => j < figureCount && within(tip, bounds[j]) && !inside(item.aim, bounds[j]));
    if (other !== undefined) add("tip-off-target", item.part, `the tip of ${item.part} ends on ${items[other].part}, not on its target`);
  }

  // A pointer's tip well inside its target, and a leader's line crossing none of the figure's other boxes.
  for (const i of items.keys()) {
    const item = items[i];
    if (i < figureCount || item.t !== "line" || !Array.isArray(item.aim)) continue;
    const [x, y, w, h] = item.aim;
    const tip = item.pts.at(-1);
    if (item.end && !(tip[0] >= x + TIP_IN - EPS && tip[0] <= x + w - TIP_IN + EPS && tip[1] >= y + TIP_IN - EPS && tip[1] <= y + h - TIP_IN + EPS)) {
      add("tip-short", item.part, `the tip of ${item.part} is not ${TIP_IN} px inside its target`);
    }
    const through = boxes.find((j) => j < figureCount && !inside(item.aim, bounds[j]) && !inside(bounds[j], item.aim) && lineCrosses(item.pts, shrink(bounds[j], EPS), 0));
    if (through !== undefined) add("leader-through-parts", item.part, `the line of ${item.part} crosses ${items[through].part} on its way to its target`);
  }

  // No data: nothing but words and straight bare rules.
  const rule = (item) => item.t === "line" && !item.start && !item.end && item.pts.length === 2 && (item.pts[0][0] === item.pts[1][0] || item.pts[0][1] === item.pts[1][1]);
  if (laid.items.length && !laid.items.some((item) => isBoxy(item) || (item.t === "line" && !rule(item)))) add("no-data", laid.id ?? "figure", "nothing is drawn but words and bare rules");

  const counts = Object.fromEntries(KINDS.map((k) => [k, 0]));
  for (const f of found) counts[f.kind] += 1;
  return { counts, found };
}

/**
 * A summary by form of many figures' reports.
 * @param {{form: string, counts: Record<string, number>}[]} reports
 * @returns {Record<string, {figures: number, clean: number, counts: Record<string, number>, figuresWith: Record<string, number>}>}
 */
export function summarize(reports) {
  const out = {};
  const total = (out.all = blank());
  for (const r of reports) {
    const s = (out[r.form] ??= blank());
    for (const bucket of [s, total]) {
      bucket.figures += 1;
      if (KINDS.every((k) => !r.counts[k])) bucket.clean += 1;
      for (const k of KINDS) {
        bucket.counts[k] += r.counts[k] ?? 0;
        if (r.counts[k]) bucket.figuresWith[k] += 1;
      }
    }
  }
  return out;
}

function blank() {
  return { figures: 0, clean: 0, counts: Object.fromEntries(KINDS.map((k) => [k, 0])), figuresWith: Object.fromEntries(KINDS.map((k) => [k, 0])) };
}

/** The summary as a short table: one line per form, the kinds it has. */
export function summaryLines(summary) {
  const lines = [];
  for (const [form, s] of Object.entries(summary).sort(([a], [b]) => (a === "all") - (b === "all") || a.localeCompare(b))) {
    const kinds = KINDS.filter((k) => s.counts[k]).map((k) => `${k} ${s.counts[k]} in ${s.figuresWith[k]}`).join(", ");
    lines.push(`  ${form.padEnd(18)} ${String(s.clean).padStart(4)}/${String(s.figures).padEnd(4)} clean  ${kinds}`);
  }
  return lines;
}
