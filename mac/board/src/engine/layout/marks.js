// Places marks on a laid figure, in its mark band and free space, never on a part (R18).
//
// A pointer, a callout, a bracket and an arrow are words and lines: each is put in the nearest
// free place round its target that touches no item of the figure and no word of an earlier mark,
// and stays inside the laid figure and the room. Marks are placed in the order they were set, so
// an earlier mark keeps the nearer place and a later one on the same target stands further out.
// A place whose line crosses nothing is tried first; failing that, a mark's line may cross the
// edge of a box, as an arrow drawn over a table does, but never words. A highlight and a cross are
// drawn on their target's own box, which is what they are: a tint under it and a strike through
// it. Nothing is laid out again, so no part moves; a mark that finds no place is refused with
// too-big.
//
// A target key "<list pointer>@before" or "@after" is the slot just outside a list (R7), the form
// the reference and resolve write. Which marks are drawn there is resolve's to say (it hides the
// rest), so a mark that reaches here is placed. The list's parts are found through the Resolved
// (ctx.resolved) by their paths; without it, through keys "<list pointer>#<n>".

import STYLE from "./style.json" with { type: "json" };
import { figure as FIGURE } from "../formats.js";
import { itemBounds, union } from "./frame.js";
import { EPS, intersects, lineCrosses, roomSize, segmentCrosses } from "./check.js";
import { measure as shippedMeasure } from "./measure.js";
import { timeOf, valueOf } from "./chart.js";
import { CLEAR as LANE_CLEAR, lanePlan, sameLine } from "./lanes.js";

const TONES = new Set(FIGURE.open.tone.words);
const tone = (word, fallback) => (TONES.has(word) ? word : fallback);

/** Room left between a mark and anything else. */
const CLEAR = 3;
/** How far a mark's line keeps from the figure's words when it can: a label's gap and a pixel more. */
const WORDS_CLEAR = STYLE.gap.label + 1;
/** A tint on something thinner than this (a straight link, a rule) is a band this wide round it. */
const TINT = 2 * STYLE.gap.label;
const tintOf = ([x, y, w, h]) => [w < TINT ? x - (TINT - w) / 2 : x, h < TINT ? y - (TINT - h) / 2 : y, Math.max(w, TINT), Math.max(h, TINT)];
/** The longest line from a pointer's or a callout's words to its target, as a multiple of the mark band: past it the
 * words no longer read as the target's, and the mark is refused. */
const LEADER_BANDS = 2;
/** How far a line stops short of what it points at. */
const SHORT = 4;
/** The step between places tried. */
const STEP = 8;
/** How far inside its target a pointer's tip ends at most: well inside, not on the edge. */
const TIP_IN = 6;

/**
 * @param {object} laid a Laid
 * @param {object[]} marks resolved marks (targets as part keys), in the order they were set
 * @param {{room: string, measure?: object, style?: object, resolved?: object}} ctx the Resolved, when given,
 *   finds the parts of a list whose slot just outside a mark names
 * @returns {{items: object[], hidden: string[], refused: {id: string, code: string, hint: string}[]}}
 */
export function placeMarks(laid, marks, ctx = {}) {
  const S = ctx.style ?? STYLE;
  const M = ctx.measure ?? shippedMeasure;
  const { width: roomW, height: roomH } = roomSize(ctx.room, ctx.resolved);
  const figureRects = [];
  const figureWords = [];
  const figureLines = [];
  for (const item of laid.items) {
    if (item.t === "line") figureLines.push(item.pts);
    else if (item.t === "text") {
      if (item.text !== "") {
        figureRects.push(itemBounds(item));
        figureWords.push(itemBounds(item));
      }
    } else figureRects.push(itemBounds(item));
  }
  const state = { rects: [], ink: laid.inner.slice(), arcs: [], ends: [], leaders: [] };
  const items = [];
  const hidden = [];
  const refused = [];

  const segments = figureLines.flatMap((pts) => pts.slice(1).map((q, i) => [pts[i], q]));
  const env = {
    laid, S, M, roomW, roomH: roomH > 0 ? roomH : undefined, state, owners: [],
    figureRects: spatial(figureRects, (r) => r),
    figureWords: spatial(figureWords, (r) => r),
    figureLines: spatial(segments, ([p, q]) => itemBounds({ t: "line", pts: [p, q] })),
  };

  // Arrows between boxes on one line run in lanes beside it, laid out together (lanes.js).
  env.lanes = lanesOf(env, marks, ctx);

  // Arrows set together are placed shortest first, so a longer one bends round a shorter one and their words keep apart.
  // Each mark's ink is still listed in the order the marks were set.
  const span = (mark) => {
    const a = target(laid, (mark.targets ?? []).flat()[0], ctx.resolved, ctx.whole)?.box;
    const b = target(laid, (mark.to ?? [])[0], ctx.resolved, ctx.whole)?.box;
    return a && b ? Math.hypot(b[0] + b[2] / 2 - a[0] - a[2] / 2, b[1] + b[3] / 2 - a[1] - a[3] / 2) : 0;
  };
  const order = marks.map((mark, i) => ({ mark, i }));
  for (let i = 0; i < order.length; ) {
    let j = i;
    while (j < order.length && order[j].mark.kind === "arrow" && !order[j].mark.hidden) j += 1;
    if (j > i + 1) order.splice(i, j - i, ...order.slice(i, j).map((o) => ({ ...o, span: span(o.mark) })).sort((p, q) => p.span - q.span || p.i - q.i));
    i = Math.max(j, i + 1);
  }
  // Pointers on one cell share one arrow and its words, one label to a name, so none is left unsaid.
  const together = pointersTogether(laid, marks, ctx);
  const placed = new Map();
  for (const { mark, i } of order) {
    const out = [];
    placed.set(i, out);
    if (together.lead.has(i)) continue;
    if (!together.words.has(i)) {
      placeOne(mark, out);
      continue;
    }
    // Joined labels that fit no place go back to one pointer each, as if they stood on cells of their own.
    const before = refused.length;
    placeOne({ ...mark, words: together.words.get(i) }, out);
    if (refused.length > before) {
      refused.length = before;
      for (const [other, lead] of together.lead) if (lead === i) together.lead.delete(other);
      placeOne(mark, out);
    }
  }
  for (let i = 0; i < marks.length; i += 1) items.push(...(placed.get(i) ?? []));
  return { items, hidden, refused };

  function placeOne(mark, items) {
    if (mark.hidden) {
      hidden.push(mark.id);
      return;
    }
    const ends = (keys) => keys.map((key) => target(laid, key, ctx.resolved, ctx.whole));
    // A highlight on a stretch of a chart's axis tints that stretch; its address names no part.
    const along = mark.kind === "highlight" ? (mark.at ?? []).map((a) => stretchOf(laid, a)).filter(Boolean) : [];
    // A stretch of the value axis (y=a..b) with one of the x axis tints where the two cross: water between two walls
    // up to a level (figure.json marks.highlight.does). Alone, it tints across the plot.
    const levels = mark.kind === "highlight" ? (mark.at ?? []).map((a) => levelOf(laid, a)).filter(Boolean) : [];
    const between = levels.length ? (mark.at ?? []).map((a) => stretchOf(laid, a, { centres: true })).filter(Boolean) : along;
    const stretches = !levels.length ? along : (between.length ? between : [null]).flatMap((x) => levels.map((y) => crossing(x, y))).filter(Boolean);
    if (stretches.length) {
      const colour = tone(mark.tone, "accent");
      const rest = ends((mark.targets ?? []).flat());
      if (rest.some((t) => !t)) {
        hidden.push(mark.id);
        return;
      }
      // A stretch of an axis stands behind the columns it reaches, as water behind its walls does, so it never hides one
      // (ink.js inkOrder); a part's own tint goes over its body as ever.
      for (const box of stretches) items.push({ t: "box", x: box[0], y: box[1], w: box[2], h: box[3], shape: "rect", fill: colour, stroke: colour, part: `mark:${mark.id}`, role: "mark", under: true });
      for (const box of rest.map((t) => tintOf(t.own))) items.push({ t: "box", x: box[0], y: box[1], w: box[2], h: box[3], shape: "rect", fill: colour, stroke: colour, part: `mark:${mark.id}`, role: "mark" });
      return;
    }
    const at = ends((mark.targets ?? []).flat());
    const to = ends(mark.to ?? []);
    const needsTo = mark.kind === "bracket" || mark.kind === "arrow";
    if (!at.length || at.some((t) => !t) || (needsTo && (!to.length || to.some((t) => !t)))) {
      hidden.push(mark.id);
      return;
    }
    const part = `mark:${mark.id}`;
    const saved = { rects: state.rects.length, ink: state.ink.slice(), arcs: state.arcs.length, ends: state.ends.length, leaders: state.leaders.length };
    const made = KINDS[mark.kind]?.(env, mark, part, at, to);
    // A cross strikes its parts' own words on purpose: the check lets its lines through them, and nothing else.
    if (made && mark.kind === "cross") for (const item of made) Object.defineProperty(item, "struck", { value: (mark.targets ?? []).flat(), enumerable: false });
    if (!made) {
      state.rects.length = saved.rects;
      state.ink = saved.ink;
      state.arcs.length = saved.arcs;
      state.ends.length = saved.ends;
      state.leaders.length = saved.leaders;
      refused.push({ id: mark.id, code: "too-big", hint: fullHint(env, mark, at) });
      return;
    }
    items.push(...made);
    env.owners.push({ id: mark.id, box: union(made.map(itemBounds)) });
  }
}

/**
 * The pointers that stand on one cell (the same box), which are drawn as one: the first keeps its arrow and takes every
 * label, joined by commas, and the others are absorbed, drawn by it and neither placed nor refused (unless the joined words find no place, when each stands as its own). Two variables on one
 * index, three of them, or the teacher's two pointers at one cell all read this way, and none takes a place of its own
 * round a cell whose neighbours leave room for two at most. Returns {words: carrier's index -> joined labels, lead: absorbed index -> carrier's}.
 */
function pointersTogether(laid, marks, ctx) {
  const words = new Map();
  const lead = new Map();
  const first = new Map();
  marks.forEach((mark, i) => {
    const keys = (mark.targets ?? []).flat();
    if (mark.kind !== "pointer" || mark.hidden || keys.length !== 1) return;
    const box = target(laid, keys[0], ctx.resolved, ctx.whole)?.box;
    if (!box) return;
    const at = box.map((v) => Math.round(v)).join(",");
    if (!first.has(at)) {
      first.set(at, i);
      return;
    }
    const carrier = first.get(at);
    const labels = (words.get(carrier) ?? marks[carrier].words ?? "").split(", ").filter(Boolean);
    const say = (mark.words ?? "").trim();
    if (say && !labels.includes(say)) labels.push(say);
    words.set(carrier, labels.join(", "));
    lead.set(i, carrier);
  });
  return { words, lead };
}

/**
 * Why a mark found no place, naming what is full: the marks already standing near its target, else the band round the
 * figure against the room its words take, else the parts round the target.
 */
function fullHint(env, mark, at) {
  const where = (mark.at ?? []).join(" ") || "its target";
  const reach = LEADER_BANDS * env.S.markRoom;
  const near = (b) => at.some((t) => t && b[0] < t.box[0] + t.box[2] + reach && t.box[0] < b[0] + b[2] + reach && b[1] < t.box[1] + t.box[3] + reach && t.box[1] < b[1] + b[3] + reach);
  const crowd = env.owners.filter((o) => o.box && near(o.box)).map((o) => o.id);
  if (crowd.length) return `no free place near ${where} for the ${mark.kind}: the room round it holds ${crowd.join(", ")}; unmark one or point instead`;
  if (mark.words) {
    const size = mark.kind === "callout" ? env.S.sizes.note : env.S.sizes.mark;
    const w = Math.ceil(env.M.text(mark.words, { font: "hand", size }).w);
    if (w + env.S.line.arrow > env.S.markRoom) return `no free place near ${where} for the ${mark.kind}: the band round the figure is ${env.S.markRoom} px and its words take ${w} px; use fewer words or point instead`;
  }
  return `no free place near ${where} for the ${mark.kind}: the parts round it leave no room within ${reach} px; point instead`;
}

/**
 * The lanes of the arrows that join two boxes on one line, by mark id. Room next to a line is kept
 * clear of the words that stand just under (or over) one of its boxes, as a row's index numbers do.
 * A line's lanes are taken only when every one of them is free of the figure and of the others'
 * words, its larger set above the line or else below it; otherwise its arrows are placed one by one,
 * as other arrows are. Lanes may cross only where three arrows' ends interleave, which no two sides
 * can keep apart.
 */
function lanesOf(env, marks, ctx) {
  const { laid, S, M } = env;
  const groups = new Map();
  for (const mark of marks) {
    if (mark.kind !== "arrow" || mark.hidden) continue;
    const from = (mark.targets ?? []).flat();
    if (from.length !== 1 || (mark.to ?? []).length !== 1) continue;
    const a = target(laid, from[0], ctx.resolved, ctx.whole)?.own;
    const b = target(laid, mark.to[0], ctx.resolved, ctx.whole)?.own;
    if (!a || !b || !sameLine(a, b) || Math.min(a[0] + a[2], b[0] + b[2]) > Math.max(a[0], b[0]) + EPS) continue;
    const line = `${Math.round(a[1])}|${Math.round(a[3])}`;
    if (!groups.has(line)) groups.set(line, []);
    groups.get(line).push({ key: mark.id, a, b, words: mark.words ?? "" });
  }
  const out = new Map();
  const words = laid.items.filter((it) => it.t === "text" && it.text !== "");
  for (const arcs of groups.values()) {
    const boxes = arcs.flatMap((arc) => [arc.a, arc.b]);
    const [top, bottom] = [boxes[0][1], boxes[0][1] + boxes[0][3]];
    const near = S.sizes.index * 2;
    const inset = { top: 0, bottom: 0 };
    for (const t of words) {
      if (!boxes.some((bx) => t.x >= bx[0] - EPS && t.x + t.w <= bx[0] + bx[2] + EPS)) continue;
      if (t.y >= bottom - EPS && t.y < bottom + near) inset.bottom = Math.max(inset.bottom, t.y + t.h - bottom + LANE_CLEAR);
      if (t.y + t.h <= top + EPS && t.y + t.h > top - near) inset.top = Math.max(inset.top, top - t.y + LANE_CLEAR);
    }
    for (const flip of [false, true]) {
      const plan = lanePlan(arcs, { S, M, inset, flip }).arcs;
      const lanes = [...plan.values()];
      const free = lanes.every((lane, i) =>
        freeLine(env, lane.pts) &&
        (!lane.words || freeRect(env, lane.words)) &&
        lanes.every((other, j) => j === i || !other.words || !lineCrosses(lane.pts, grow(other.words, 1))));
      if (!free) continue;
      for (const [key, lane] of plan) out.set(key, lane);
      break;
    }
  }
  return out;
}

/** The key of a mark's one target when it names the figure whole (all, or the figure's own id): the box `whole` gives. */
export const WHOLE = "@whole";

/** A target's box: a part's, the figure on view (WHOLE), or the slot just outside a list. */
function target(laid, key, resolved, whole) {
  if (key === WHOLE) return whole ? { box: whole, own: whole } : null;
  const part = laid.parts[key];
  if (part) {
    const tint = part.tint ?? linkBand(laid, key, part);
    return { box: part.box, own: drawnBox(laid, part), ...(tint ? { tint } : {}) };
  }
  const found = /^(.*)@(before|after)$/.exec(key);
  if (!found) return null;
  const [, list, side] = found;
  const before = side === "before";
  const siblings = [];
  if (resolved) {
    for (const p of resolved.parts ?? []) {
      const rest = p.path.startsWith(`${list}/`) ? p.path.slice(list.length + 1) : null;
      if (rest !== null && /^\d+$/.test(rest) && laid.parts[p.key]) siblings.push([Number(rest), laid.parts[p.key].box]);
    }
  } else {
    for (const [k, p] of Object.entries(laid.parts)) {
      const m = /^(.*)#(\d+)$/.exec(k);
      if (m && m[1] === list) siblings.push([Number(m[2]), p.box]);
    }
  }
  if (!siblings.length) return null;
  siblings.sort((a, b) => a[0] - b[0]);
  // A part that holds the list and keeps its slots says where they are.
  const all = union(siblings.map((s) => s[1]));
  for (const p of Object.values(laid.parts)) {
    if (p.outside && contains(p.box, all)) return { box: before ? p.outside.before : p.outside.after, slot: true };
  }
  // Else one step past the end, the step the list itself takes.
  const [a, b] = before ? [siblings[0][1], siblings[1]?.[1]] : [siblings[siblings.length - 1][1], siblings[siblings.length - 2]?.[1]];
  const step = b ? [a[0] - b[0], a[1] - b[1]] : [before ? -a[2] : a[2], 0];
  const box = [a[0] + step[0], a[1] + step[1], a[2], a[3]];
  return { box, own: box, slot: true };
}

/**
 * The box a stretch of a chart's x axis covers, from the top of the axis's reach to its bottom, for an
 * address x=a..b ([figure:]x=a..b), or null. A place on an index or a category axis is its whole slot.
 * With more than one chart in the figure, an address that names none of them is no stretch.
 */
function stretchOf(laid, address, { centres = false } = {}) {
  const found = /^(?:([a-z][a-z0-9-]*):)?x=(.+?)\.\.(.+)$/.exec(String(address));
  if (!found || !laid.axes?.length) return null;
  const [, name, a, b] = found;
  const axis = name ? laid.axes.find((x) => x.figure === name) : laid.axes.length === 1 ? laid.axes[0] : null;
  if (!axis) return null;
  const read = (text) => {
    if (axis.kind === "time") return timeOf(valueOf(text).text);
    if (axis.kind === "category" && axis.names?.includes(valueOf(text).text)) return axis.names.indexOf(valueOf(text).text);
    return valueOf(text).num;
  };
  const [va, vb] = [read(a), read(b)];
  if (va === null || vb === null) return null;
  const at = (v) => axis.scale[0] + axis.scale[1] * v;
  // Between two places' centres, for water that stands between two walls; else from slot edge to slot edge.
  const pad = centres ? 0 : axis.slot / 2;
  const [lo, hi] = [Math.min(at(va), at(vb)) - pad, Math.max(at(va), at(vb)) + pad];
  // A stretch with no length is a place: a thin band round it.
  const [x0, x1] = hi - lo < STEP ? [(lo + hi) / 2 - STEP / 2, (lo + hi) / 2 + STEP / 2] : [lo, hi];
  const [left, right] = [Math.max(x0, axis.reach[0]), Math.min(x1, axis.reach[1])];
  if (right <= left) return null;
  return [left, axis.span[0], right - left, axis.span[1] - axis.span[0]];
}

/**
 * The box a stretch of a chart's value axis covers, for an address y=a..b ([figure:]y=a..b), across the plot, or null.
 * Read on the axis's own scale, so y=0..5 is from the ground to the height 5 stands at.
 */
function levelOf(laid, address) {
  const found = /^(?:([a-z][a-z0-9-]*):)?y=(.+?)\.\.(.+)$/.exec(String(address));
  if (!found || !laid.axes?.length) return null;
  const [, name, a, b] = found;
  const axis = name ? laid.axes.find((x) => x.figure === name) : laid.axes.length === 1 ? laid.axes[0] : null;
  if (!axis?.values) return null;
  const { H, lo, hi, log } = axis.values;
  // The plot's top is the top of the axis's span, wherever the figure was moved to.
  const y0 = axis.span[0];
  const at = (v) => y0 + (log ? (v > 0 ? H - ((Math.log10(v) - lo) / (hi - lo)) * H : H) : H - ((v - lo) / (hi - lo)) * H);
  const [va, vb] = [valueOf(a).num, valueOf(b).num];
  if (va === null || vb === null) return null;
  const [top, bottom] = [Math.max(y0, Math.min(at(va), at(vb))), Math.min(y0 + H, Math.max(at(va), at(vb)))];
  if (bottom - top < 1) return null;
  return [axis.reach[0], top, axis.reach[1] - axis.reach[0], bottom - top];
}

/** Where a stretch of the x axis and one of the value axis cross, or the value axis's alone; null when they miss. */
function crossing(x, y) {
  if (!x) return y;
  const [left, right] = [Math.max(x[0], y[0]), Math.min(x[0] + x[2], y[0] + y[2])];
  const [top, bottom] = [Math.max(x[1], y[1]), Math.min(x[1] + x[3], y[1] + y[3])];
  return right > left && bottom > top ? [left, top, right - left, bottom - top] : null;
}

/** A part's own box, the union of its boxes, when it lies in the part's place; else the place. */
function drawnBox(laid, part) {
  const boxes = part.items.map((i) => laid.items[i]).filter((item) => item.t === "box").map(itemBounds);
  const own = union(boxes);
  return own && contains(part.box, own) ? own : part.box;
}

/**
 * The shape a bent or slanted link is tinted in: a closed band along its line, as wide as a straight link's. The box
 * round such a link is mostly empty, and tinted whole it read as a part of its own. Null for a straight link, whose own
 * box makes that band, and for a curved one.
 */
function linkBand(laid, key, part) {
  if (!/\/edges#\d+$/.test(key)) return null;
  const lines = part.items.map((i) => laid.items[i]).filter((item) => item.t === "line");
  if (lines.length !== 1 || lines[0].curved || lines[0].fill) return null;
  const pts = lines[0].pts.filter((p, i, all) => !i || Math.hypot(p[0] - all[i - 1][0], p[1] - all[i - 1][1]) > EPS);
  const spread = (axis) => Math.max(...pts.map((p) => p[axis])) - Math.min(...pts.map((p) => p[axis]));
  if (pts.length < 2 || spread(0) <= EPS || spread(1) <= EPS) return null;
  const normals = pts.slice(1).map((p, i) => {
    const [dx, dy] = [p[0] - pts[i][0], p[1] - pts[i][1]];
    const long = Math.hypot(dx, dy);
    return [-dy / long, dx / long];
  });
  // At a bend both sides meet on the line halfway between the two normals; a very sharp one is cut short.
  const side = (by) => pts.map(([x, y], i) => {
    const a = normals[Math.max(0, i - 1)];
    const b = normals[Math.min(normals.length - 1, i)];
    const k = by / Math.max(0.5, 1 + a[0] * b[0] + a[1] * b[1]);
    return [x + (a[0] + b[0]) * k, y + (a[1] + b[1]) * k];
  });
  const left = side(TINT / 2);
  return [...left, ...side(-TINT / 2).reverse(), left[0]];
}

const contains = (outer, inner) => inner[0] >= outer[0] - EPS && inner[1] >= outer[1] - EPS && inner[0] + inner[2] <= outer[0] + outer[2] + EPS && inner[1] + inner[3] <= outer[1] + outer[3] + EPS;
const grow = ([x, y, w, h], by) => [x - by, y - by, w + 2 * by, h + 2 * by];

/** The side of a cell of the spatial index, in px. */
const CELL = 64;

/**
 * The things of a list by where they lie, so a test of one place looks only at what is near it.
 * near(rect) gives every thing whose bounds share a cell with rect: all that can touch it, and a few
 * more that the exact test then turns down.
 */
function spatial(things, boundsOf) {
  const cells = new Map();
  const key = (x, y) => x * 1e6 + y;
  const span = (r) => [Math.floor(r[0] / CELL), Math.floor(r[1] / CELL), Math.floor((r[0] + r[2]) / CELL), Math.floor((r[1] + r[3]) / CELL)];
  things.forEach((thing, i) => {
    const [x0, y0, x1, y1] = span(boundsOf(thing));
    for (let x = x0; x <= x1; x += 1) {
      for (let y = y0; y <= y1; y += 1) {
        const at = key(x, y);
        if (!cells.has(at)) cells.set(at, []);
        cells.get(at).push(i);
      }
    }
  });
  const seen = new Int32Array(things.length);
  let stamp = 0;
  return {
    near(rect) {
      stamp += 1;
      const out = [];
      const [x0, y0, x1, y1] = span(rect);
      for (let x = x0; x <= x1; x += 1) {
        for (let y = y0; y <= y1; y += 1) {
          for (const i of cells.get(key(x, y)) ?? []) {
            if (seen[i] === stamp) continue;
            seen[i] = stamp;
            out.push(things[i]);
          }
        }
      }
      return out;
    },
  };
}

/** Whether a block of words is free: inside the figure and the room, on nothing. */
function freeRect(env, rect) {
  const { laid, state, roomW, roomH } = env;
  if (rect[0] < -EPS || rect[1] < -EPS || rect[0] + rect[2] > laid.width + EPS || rect[1] + rect[3] > laid.height + EPS) return false;
  const ink = union([state.ink, rect]);
  if (roomW !== undefined && ink[2] > roomW + EPS) return false;
  if (roomH !== undefined && ink[3] > roomH + EPS) return false;
  const near = grow(rect, CLEAR);
  if (env.figureRects.near(near).some((r) => intersects(near, r, 0))) return false;
  if (state.rects.some((r) => intersects(near, r, 0))) return false;
  // Nor on a mark's line already drawn: a block of words narrow enough to fit between parts could land on one.
  if ([...state.leaders, ...state.arcs].some((pts) => lineCrosses(pts, near, 0))) return false;
  return !env.figureLines.near(near).some(([p, q]) => segmentCrosses(p, q, near, 0));
}

/**
 * Whether a line is free: inside the figure and the room, through no word of a mark, and through
 * no item of the figure; with loose, through no words of the figure, though it may cross a box. With
 * keep, it also keeps that far from the figure's words.
 */
function freeLine(env, pts, loose = false, keep = 0) {
  const { laid, state, roomW, roomH } = env;
  const bounds = itemBounds({ t: "line", pts });
  if (bounds[0] < -EPS || bounds[1] < -EPS || bounds[0] + bounds[2] > laid.width + EPS || bounds[1] + bounds[3] > laid.height + EPS) return false;
  const ink = union([state.ink, bounds]);
  if (roomW !== undefined && ink[2] > roomW + EPS) return false;
  if (roomH !== undefined && ink[3] > roomH + EPS) return false;
  if ((loose ? env.figureWords : env.figureRects).near(grow(bounds, 2)).some((r) => lineCrosses(pts, loose ? grow(r, 1) : r))) return false;
  if (keep && env.figureWords.near(grow(bounds, keep + 1)).some((r) => lineCrosses(pts, grow(r, keep)))) return false;
  return !state.rects.some((r) => lineCrosses(pts, grow(r, 1)));
}

/**
 * An arrow's end on a box's side, moved along that side, within the box, until it is a step from every end an arrow
 * already takes there and from `also`. The point is on the side; ends taken are a SHORT step out from it.
 */
function apart(env, point, box, n, also = []) {
  const out = (p) => [p[0] + n[0] * SHORT, p[1] + n[1] * SHORT];
  const taken = [...env.state.ends, ...also.map(out)];
  const along = n[1] !== 0 ? [1, 0] : [0, 1];
  const [lo, hi] = n[1] !== 0 ? [box[0] + SHORT, box[0] + box[2] - SHORT] : [box[1] + SHORT, box[1] + box[3] - SHORT];
  for (let k = 0; k <= 2 * Math.ceil((hi - lo) / STEP); k += 1) {
    const shift = (k % 2 ? 1 : -1) * Math.ceil(k / 2) * STEP;
    const p = [point[0] + along[0] * shift, point[1] + along[1] * shift];
    const at = n[1] !== 0 ? p[0] : p[1];
    if (at < lo - EPS || at > hi + EPS) continue;
    if (taken.every((q) => Math.hypot(out(p)[0] - q[0], out(p)[1] - q[1]) >= STEP - EPS)) return p;
  }
  return point;
}

/** Whether two polylines cross, their shared end points aside. */
function polylinesCross(a, b) {
  const cross = (p, q, r) => (q[0] - p[0]) * (r[1] - p[1]) - (q[1] - p[1]) * (r[0] - p[0]);
  for (let i = 1; i < a.length; i += 1) {
    for (let j = 1; j < b.length; j += 1) {
      const [p1, p2, q1, q2] = [a[i - 1], a[i], b[j - 1], b[j]];
      const d1 = cross(q1, q2, p1);
      const d2 = cross(q1, q2, p2);
      const d3 = cross(p1, p2, q1);
      const d4 = cross(p1, p2, q2);
      if (((d1 > 0 && d2 < 0) || (d1 < 0 && d2 > 0)) && ((d3 > 0 && d4 < 0) || (d3 < 0 && d4 > 0))) return true;
    }
  }
  return false;
}

/** Whether a line crosses a pointer's or a callout's line, and with arcs, an arrow's: no mark's line crosses a leader. */
function crossesMarks(env, pts, arcs = true) {
  return env.state.leaders.some((other) => polylinesCross(pts, other)) || (arcs && env.state.arcs.some((other) => polylinesCross(pts, other)));
}

/** The free place for words nearest `at`, within two lines' height of it, or null. */
function nearestFree(env, at, size, free) {
  const reach = 2 * env.S.sizes.mark * 2;
  for (let r = STEP; r <= reach; r += STEP / 2) {
    for (let k = 0; k < 16; k += 1) {
      const a = (k / 16) * 2 * Math.PI;
      const rect = [at[0] + r * Math.cos(a) - size.w / 2, at[1] + r * Math.sin(a) - size.h / 2, size.w, size.h];
      if (free(rect)) return rect;
    }
  }
  return null;
}

/** Keeps what a mark took, so later marks go round it. */
function take(env, rects, lines) {
  for (const r of rects) env.state.rects.push(r);
  env.state.ink = union([env.state.ink, ...rects, ...lines.map((pts) => itemBounds({ t: "line", pts }))]);
}

/** Words as text items stacked from x, y; one item per line. */
function wordItems(part, lines, { x, y, w, size, color, M, align = "center" }) {
  const out = [];
  let top = y;
  for (const line of lines) {
    const m = M.text(line, { font: "hand", size });
    out.push({ t: "text", x, y: top, w, h: m.h, text: line, size, align, color, font: "hand", part, role: "mark" });
    top += m.h;
  }
  return out;
}

/** The size of words wrapped at max. */
function block(M, words, size, max) {
  const lines = max ? M.wrap(words, { font: "hand", size, max }) : [words];
  const w = Math.max(...lines.map((l) => M.text(l, { font: "hand", size }).w));
  const h = lines.reduce((sum, l) => sum + M.text(l, { font: "hand", size }).h, 0);
  return { lines, w, h };
}

const SIDES = {
  bottom: { n: [0, 1], anchor: (b) => [b[0] + b[2] / 2, b[1] + b[3]] },
  top: { n: [0, -1], anchor: (b) => [b[0] + b[2] / 2, b[1]] },
  right: { n: [1, 0], anchor: (b) => [b[0] + b[2], b[1] + b[3] / 2] },
  left: { n: [-1, 0], anchor: (b) => [b[0], b[1] + b[3] / 2] },
};

/**
 * Words joined to a target by a line, in the nearest free place round it: tried side by side in
 * `order`, nearest first. Returns {place: [rect, line points], strict} or null; strict when the line
 * crosses nothing of the figure on its way to the target.
 */
function nearBlock(env, box, size, order, inside = false) {
  const { laid } = env;
  const reach = Math.max(laid.width, laid.height);
  const least = env.S.line.arrow + 2 * SHORT;
  // How far out and how far along a block can go on each side and still lie inside the figure.
  // A try past these would fail its first test, so they are skipped; the order of the rest holds.
  const bounds = Object.fromEntries(order.map((side) => [side, reachOf(laid, box, size, side)]));
  const most = Math.min(2 * reach, Math.max(...order.map((side) => bounds[side].out + Math.max(-bounds[side].lo, bounds[side].hi))));
  // One walk serves both passes: the first place whose line crosses nothing wins, and failing
  // that the first whose line crosses no words, which is what a second, loose walk would find.
  let loose = null;
  // Nearest first: by distance out plus distance along, then by side, then straight before slanted.
  for (let cost = least; cost <= most; cost += STEP) {
    for (const side of order) {
      const { out, lo, hi } = bounds[side];
      const top = Math.min(cost - least, Math.max(-lo, hi));
      for (let s = Math.max(0, Math.ceil((cost - out) / STEP) * STEP); s <= top; s += STEP) {
        for (const shift of s ? [s, -s] : [0]) {
          if (shift < lo || shift > hi) continue;
          const found = tryBlock(env, box, size, side, cost - s, shift, !loose, inside);
          if (!found) continue;
          if (found.strict) return found;
          loose = found.place;
        }
      }
    }
  }
  return loose && { place: loose, strict: false };
}

/** For tryBlock on `side`: the most it may go out, and the least and most it may go along. */
function reachOf(laid, box, size, side) {
  const { n, anchor } = SIDES[side];
  const [ax, ay] = anchor(box);
  const W = laid.width;
  const H = laid.height;
  const slack = 2 * EPS;
  if (n[1] !== 0) {
    const out = n[1] > 0 ? H - size.h - ay : ay - size.h;
    return { out: out + slack, lo: size.w / 2 - ax - slack, hi: W - size.w / 2 - ax + slack };
  }
  const out = n[0] > 0 ? W - size.w - ax : ax - size.w;
  return { out: out + slack, lo: size.h / 2 - ay - slack, hi: H - size.h / 2 - ay + slack };
}

/** Whether a point lies on a part of the figure other than `box` and the boxes that hold it (a table's outline). */
function onOther(env, [x, y], box) {
  const inside = (r, px, py) => px > r[0] + EPS && px < r[0] + r[2] - EPS && py > r[1] + EPS && py < r[1] + r[3] - EPS;
  return env.figureRects.near([x - 1, y - 1, 2, 2]).some((r) => inside(r, x, y) && !contains(r, box));
}

/**
 * Words `d` out from a side of `box` and `s` along it, with the line to the box: {place, strict}
 * when its line crosses nothing, or with `loose` when it crosses no words; else null. With `inside` (a pointer) the tip
 * ends well inside the box, short of its words.
 */
function tryBlock(env, box, size, side, d, s, loose, inside = false) {
  const { n, anchor } = SIDES[side];
  const [ax, ay] = anchor(box);
  let rect;
  let from;
  if (n[1] !== 0) {
    const x = ax - size.w / 2 + s;
    const y = n[1] > 0 ? ay + d : ay - d - size.h;
    rect = [x, y, size.w, size.h];
    from = [x + size.w / 2, n[1] > 0 ? y - 2 : y + size.h + 2];
  } else {
    const y = ay - size.h / 2 + s;
    const x = n[0] > 0 ? ax + d : ax - d - size.w;
    rect = [x, y, size.w, size.h];
    from = [n[0] > 0 ? x - 2 : x + size.w + 2, y + size.h / 2];
  }
  // The line meets the side at its point nearest the words, a little in from the corners.
  const inset = (span) => span / 4;
  const along = n[1] !== 0
    ? [Math.min(Math.max(from[0], box[0] + inset(box[2])), box[0] + box[2] - inset(box[2])), ay]
    : [ax, Math.min(Math.max(from[1], box[1] + inset(box[3])), box[1] + box[3] - inset(box[3]))];
  // A pointer's tip ends well inside the target, short of its words; a callout's line stops short of the side. When the
  // point just outside the side lies on another part (the next row of a table, a neighbouring cell), either ends inside,
  // deep enough that a pointer's head is inside too, so it never lands on what it does not mean.
  const room = (n[1] !== 0 ? box[3] : box[2]) / 2;
  let depth = -SHORT;
  if (inside) {
    const clear = (k) => !env.figureWords.near(grow(box, 1)).some((r) => lineCrosses([along, [along[0] - n[0] * k, along[1] - n[1] * k]], grow(r, 1)));
    depth = [Math.min(TIP_IN, (2 * room) / 3), 4, 2].find(clear) ?? 2;
  }
  if (onOther(env, [along[0] + n[0] * SHORT, along[1] + n[1] * SHORT], box)) {
    const len = Math.hypot(along[0] - from[0], along[1] - from[1]) || 1;
    const across = Math.abs(((along[0] - from[0]) * n[0] + (along[1] - from[1]) * n[1]) / len);
    depth = Math.max(depth, Math.min(room, SHORT + env.S.line.arrow * across));
  }
  const to = [along[0] - n[0] * depth, along[1] - n[1] * depth];
  if (Math.hypot(to[0] - from[0], to[1] - from[1]) > LEADER_BANDS * env.S.markRoom) return null;
  if (!freeRect(env, rect) || crossesMarks(env, [from, to])) return null;
  // A head where another pointer's already is would read as one.
  if (inside && env.state.leaders.some((pts) => Math.hypot(pts.at(-1)[0] - to[0], pts.at(-1)[1] - to[1]) < env.S.line.arrow)) return null;
  // The shaft is the line up to the target's side; past it is the tip, inside the target. A shaft that crosses nothing
  // also keeps a label's gap from the figure's words, so they stay nearer their own line.
  const shaft = [from, along];
  const tip = [along, to];
  if (depth > 0 && [...env.figureWords.near(grow(itemBounds({ t: "line", pts: tip }), 2)), ...env.state.rects].some((r) => lineCrosses(tip, grow(r, 1)))) return null;
  if (freeLine(env, shaft, false, WORDS_CLEAR)) return { place: [rect, [from, to]], strict: true };
  return loose && freeLine(env, shaft, true) ? { place: [rect, [from, to]], strict: false } : null;
}

/**
 * A pointer or a callout: words and a line to each target. Words that wrap are tried at each width
 * of `widths` in turn, narrowest first, since a wide, low block fits a band a tall one doesn't.
 */
function joined(env, mark, part, at, { arrow, size, widths, color, order }) {
  const out = [];
  const words = mark.words ?? "";
  const blocks = (typeof widths === "function" ? widths(words) : widths ?? [0]).map((max) => block(env.M, words || " ", size, max));
  for (const t of at) {
    // The first width whose line crosses nothing of the figure, else the first that has a place at all.
    let found = null;
    let b = blocks[0];
    for (const candidate of blocks) {
      const got = nearBlock(env, t.box, { w: Math.max(candidate.w, 1), h: candidate.h }, order, arrow);
      if (got && (!found || (got.strict && !found.strict))) [found, b] = [got, candidate];
      if (found?.strict) break;
    }
    if (!found) return null;
    const [rect, pts] = found.place;
    out.push({ t: "line", pts, start: null, end: arrow ? "arrow" : null, stroke: color, part, role: "mark", aim: t.box });
    if (words) out.push(...wordItems(part, b.lines, { x: rect[0], y: rect[1], w: rect[2], size, color, M: env.M }));
    take(env, [rect], [pts]);
    env.state.leaders.push(pts);
  }
  return out;
}

/**
 * An arrow straight across the gap between two parts that face each other, one wholly above or beside the other, as two
 * rows of one figure do: from the side of one to the facing side of the other, where the gap is long enough for a full
 * arrowhead and the line crosses nothing. Words go beside its middle. Returns {pts, rect} or null. Arcs that leave and come
 * back on one side had to go round the parts between, and were refused on a figure that has no room round it.
 */
function facing(env, a, b, text) {
  const { S } = env;
  const pairs = [];
  if (a[1] + a[3] <= b[1]) pairs.push(["bottom", "top"]);
  if (b[1] + b[3] <= a[1]) pairs.push(["top", "bottom"]);
  if (a[0] + a[2] <= b[0]) pairs.push(["right", "left"]);
  if (b[0] + b[2] <= a[0]) pairs.push(["left", "right"]);
  for (const [sa, sb] of pairs) {
    const na = SIDES[sa].n;
    const nb = SIDES[sb].n;
    // Each end at the point of its side nearest the other part, kept to the middle half of the side.
    const toward = (box, other, n) => {
      const [ax, ay] = SIDES[n[1] > 0 ? "bottom" : n[1] < 0 ? "top" : n[0] > 0 ? "right" : "left"].anchor(box);
      return n[1] !== 0
        ? [Math.min(Math.max(other[0] + other[2] / 2, box[0] + box[2] / 4), box[0] + (3 * box[2]) / 4), ay]
        : [ax, Math.min(Math.max(other[1] + other[3] / 2, box[1] + box[3] / 4), box[1] + (3 * box[3]) / 4)];
    };
    let pa = apart(env, toward(a, b, na), a, na);
    let pb = apart(env, toward(b, a, nb), b, nb, [pa]);
    pa = [pa[0] + na[0] * SHORT, pa[1] + na[1] * SHORT];
    pb = [pb[0] + nb[0] * SHORT, pb[1] + nb[1] * SHORT];
    if (Math.hypot(pb[0] - pa[0], pb[1] - pa[1]) < S.line.arrow + SHORT) continue;
    const pts = [pa, pb];
    if (!freeLine(env, pts) || crossesMarks(env, pts)) continue;
    // Never along a line of the figure: a network's own edge runs in the gap between two nodes.
    const lane = grow(itemBounds({ t: "line", pts }), 3);
    if (env.figureLines.near(lane).some(([p, q]) => segmentCrosses(p, q, lane, 0))) continue;
    let rect = null;
    if (text) {
      const mid = [(pa[0] + pb[0]) / 2, (pa[1] + pb[1]) / 2];
      const free = (r) => freeRect(env, r) && !lineCrosses(pts, grow(r, 1));
      const places = na[1] !== 0
        ? [[mid[0] + 2 * SHORT, mid[1] - text.h / 2], [mid[0] - 2 * SHORT - text.w, mid[1] - text.h / 2]]
        : [[mid[0] - text.w / 2, mid[1] - 2 * SHORT - text.h], [mid[0] - text.w / 2, mid[1] + 2 * SHORT]];
      rect = places.map(([x, y]) => [x, y, text.w, text.h]).find(free) ?? nearestFree(env, mid, text, free);
      if (!rect) continue;
    }
    return { pts, rect };
  }
  return null;
}

/**
 * The filled boxes that tile `own` side by side in one line, a table row's or column's cells, as [x, y, w, h]; else [own].
 */
function cellsOf(laid, own) {
  const [x, y, w, h] = own;
  const near = (a, b) => Math.abs(a - b) <= 1;
  const held = laid.items.filter((it) => it.t === "box" && it.fill && it.x >= x - 1 && it.y >= y - 1 && it.x + it.w <= x + w + 1 && it.y + it.h <= y + h + 1 && !(near(it.w, w) && near(it.h, h)));
  if (held.length < 2) return [own];
  const sum = (k) => held.reduce((n, it) => n + it[k], 0);
  const row = held.every((it) => near(it.y, y) && near(it.h, h)) && Math.abs(sum("w") - w) <= held.length;
  const column = held.every((it) => near(it.x, x) && near(it.w, w)) && Math.abs(sum("h") - h) <= held.length;
  return row || column ? held.map((it) => [it.x, it.y, it.w, it.h]) : [own];
}

const KINDS = {
  // A pointer's words on one line, else a word a line, so they fit the band beside a part and the shaft need not cross
  // the figure's other parts to reach it.
  pointer: (env, mark, part, at) =>
    joined(env, mark, part, at, { arrow: true, size: env.S.sizes.mark, color: tone(mark.tone, "accent"), order: ["bottom", "top", "right", "left"],
      widths: (words) => [0, Math.max(1, ...words.split(/\s+/).map((w) => env.M.text(w, { font: "hand", size: env.S.sizes.mark }).w))] }),

  callout: (env, mark, part, at) =>
    joined(env, mark, part, at, { arrow: false, size: env.S.sizes.note, widths: [...new Set([env.S.wrap.note, env.S.wrap.card, env.laid.width - 2 * CLEAR])].filter((w) => w > 0).sort((a, b) => a - b), color: tone(mark.tone, "ink"), order: ["right", "top", "bottom", "left"] }),

  highlight(env, mark, part, at) {
    // The soft tint a point leaves has a colour of its own, apart from every tone a cue can name (cues.json verbs.point).
    const colour = mark.soft ? "pointed" : tone(mark.tone, "accent");
    return at.flatMap(({ own, tint }) => {
      // A part that says the shape it is tinted in (a ring's node or line) is tinted in that shape.
      if (tint) return [{ t: "line", pts: tint, start: null, end: null, stroke: colour, fill: colour, part, role: "mark" }];
      // A table's row or column is tinted cell by cell: one tint over the whole row went over its first cell's body and
      // under the next cells' own fills, so only the first cell showed it.
      return cellsOf(env.laid, own).map((cell) => {
        const box = tintOf(cell);
        return { t: "box", x: box[0], y: box[1], w: box[2], h: box[3], shape: "rect", fill: colour, stroke: colour, part, role: "mark" };
      });
    });
  },

  cross(env, mark, part, at) {
    const colour = tone(mark.tone, "bad");
    const out = [];
    for (const { own } of at) {
      // A part smaller than two tints (a dot on an axis, a key on a ring) is struck across that size, so the cross shows
      // past it: struck within its own few pixels, it hid under the dot.
      const big = 2 * TINT;
      const box = [own[2] < big ? own[0] - (big - own[2]) / 2 : own[0], own[3] < big ? own[1] - (big - own[3]) / 2 : own[1], Math.max(own[2], big), Math.max(own[3], big)];
      const i = Math.min(SHORT, box[2] / 4, box[3] / 4);
      const [x0, y0, x1, y1] = [box[0] + i, box[1] + i, box[0] + box[2] - i, box[1] + box[3] - i];
      out.push({ t: "line", pts: [[x0, y0], [x1, y1]], start: null, end: null, stroke: colour, part, role: "mark" });
      out.push({ t: "line", pts: [[x1, y0], [x0, y1]], start: null, end: null, stroke: colour, part, role: "mark" });
    }
    return out;
  },

  bracket(env, mark, part, at, to) {
    const { S, M, laid } = env;
    const span = union([...at, ...to].map((t) => t.box));
    const a = union(at.map((t) => t.box));
    const b = union(to.map((t) => t.box));
    const across = Math.abs(b[0] + b[2] / 2 - (a[0] + a[2] / 2)) >= Math.abs(b[1] + b[3] / 2 - (a[1] + a[3] / 2));
    const colour = tone(mark.tone, "accent");
    const words = mark.words ?? "";
    const size = S.sizes.mark;
    const text = words ? block(M, words, size, 0) : { lines: [], w: 0, h: 0 };
    const depth = 2 * S.line.pair;
    const reach = Math.max(laid.width, laid.height);
    for (let d = SHORT; d <= reach; d += STEP / 2) {
      for (const sign of [1, -1]) {
        let pts;
        let rect = null;
        if (across) {
          const y = sign > 0 ? span[1] + span[3] + d : span[1] - d;
          const [x0, x1] = [span[0], span[0] + span[2]];
          const mid = (x0 + x1) / 2;
          const half = sign * depth / 2;
          pts = [[x0, y], [x0, y + half], [mid - depth / 2, y + half], [mid, y + 2 * half], [mid + depth / 2, y + half], [x1, y + half], [x1, y]];
          if (words) rect = [[mid - text.w / 2, sign > 0 ? y + depth + 2 : y - depth - 2 - text.h]];
        } else {
          const x = sign > 0 ? span[0] + span[2] + d : span[0] - d;
          const [y0, y1] = [span[1], span[1] + span[3]];
          const mid = (y0 + y1) / 2;
          const half = sign * depth / 2;
          pts = [[x, y0], [x + half, y0], [x + half, mid - depth / 2], [x + 2 * half, mid], [x + half, mid + depth / 2], [x + half, y1], [x, y1]];
          // Beside the tip, else over the brace's first end or under its last.
          if (words) rect = [[sign > 0 ? x + depth + 2 : x - depth - 2 - text.w, mid - text.h / 2], [x + half - text.w / 2, y0 - 2 - text.h], [x + half - text.w / 2, y1 + 2]];
        }
        const braceBox = itemBounds({ t: "line", pts });
        if (!freeRect(env, braceBox)) continue;
        if (rect) {
          rect = rect.map(([rx, ry]) => [rx, ry, text.w, text.h]).find((r) => freeRect(env, r) && !intersects(grow(r, 1), braceBox, 0)) ?? null;
          if (!rect) continue;
        }
        const out = [{ t: "line", pts, start: null, end: null, stroke: colour, part, role: "mark" }];
        if (rect) out.push(...wordItems(part, text.lines, { x: rect[0], y: rect[1], w: rect[2], size, color: colour, M }));
        take(env, rect ? [braceBox, rect] : [braceBox], []);
        return out;
      }
    }
    return null;
  },

  arrow(env, mark, part, at, to) {
    const { S, M, laid } = env;
    const colour = tone(mark.tone, "accent");
    const words = mark.words ?? "";
    const size = S.sizes.mark;
    const text = words ? block(M, words, size, 0) : null;
    const out = [];
    const reach = Math.max(laid.width, laid.height);
    // With no room for an arc, a straight line between the nearest sides, over what is between (figure.json marks.fallback).
    if (mark.straight) return straight(env, mark, part, at, to, text, colour);
    // In its lane, when the lane is free.
    const lane = at.length === 1 && to.length === 1 ? env.lanes?.get(mark.id) : undefined;
    if (lane && freeLine(env, lane.pts) && !crossesMarks(env, lane.pts, false) && (!lane.words || (freeRect(env, lane.words) && !lineCrosses(lane.pts, grow(lane.words, 1))))) {
      out.push({ t: "line", pts: lane.pts, curved: true, start: null, end: "arrow", stroke: colour, part, role: "mark" });
      if (lane.words) out.push(...wordItems(part, lane.lines, { x: lane.words[0], y: lane.words[1], w: lane.words[2], size, color: colour, M }));
      take(env, lane.words ? [lane.words] : [], [lane.pts]);
      env.state.arcs.push(lane.pts);
      env.state.ends.push(lane.pts[0], lane.pts.at(-1));
      return out;
    }
    for (const from of at) {
      for (const end of to) {
        const a = from.box;
        const b = end.box;
        const across = Math.abs(b[0] + b[2] / 2 - (a[0] + a[2] / 2)) >= Math.abs(b[1] + b[3] / 2 - (a[1] + a[3] / 2));
        const order = across ? ["top", "bottom"] : ["right", "left"];
        let done = facing(env, a, b, text);
        // Arcs of a comfortable height first, then low ones, which may pass under a title kept close. An arc crosses no
        // other mark's arc while one that crosses none can be found.
        const heights = [];
        for (let d = 2 * STEP; d <= reach; d += STEP) heights.push(d);
        for (let d = SHORT + 2; d < 2 * STEP; d += 2) heights.push(d);
        for (const [loose, crossing] of [[false, false], [true, false], [true, true]]) for (const d of heights) {
          if (done) break;
          for (const side of [...order, ...(across ? ["right", "left"] : ["top", "bottom"])]) {
            const { n, anchor } = SIDES[side];
            // Each end leaves its side at the point nearest the other end, kept to the middle half.
            const toward = (box, other) => {
              const [ax, ay] = anchor(box);
              const [ox, oy] = anchor(other);
              return n[1] !== 0
                ? [Math.min(Math.max(ox, box[0] + box[2] / 4), box[0] + (3 * box[2]) / 4), ay]
                : [ax, Math.min(Math.max(oy, box[1] + box[3] / 4), box[1] + (3 * box[3]) / 4)];
            };
            let pa = toward(a, b);
            let pb = toward(b, a);
            if (Math.hypot(pa[0] - pb[0], pa[1] - pb[1]) < 1) {
              // From a part to itself: leave and come back on the same side.
              const along = n[1] !== 0 ? [a[2] / 4, 0] : [0, a[3] / 4];
              pa = [pa[0] - along[0], pa[1] - along[1]];
              pb = [pb[0] + along[0], pb[1] + along[1]];
            }
            // Two arcs never share an end: a later one moves along the side until it is a step from every end taken.
            pa = apart(env, pa, a, n);
            pb = apart(env, pb, b, n, [pa]);
            pa = [pa[0] + n[0] * SHORT, pa[1] + n[1] * SHORT];
            pb = [pb[0] + n[0] * SHORT, pb[1] + n[1] * SHORT];
            const mid = n[1] !== 0
              ? [(pa[0] + pb[0]) / 2, (n[1] < 0 ? Math.min(pa[1], pb[1]) : Math.max(pa[1], pb[1])) + n[1] * d]
              : [(n[0] < 0 ? Math.min(pa[0], pb[0]) : Math.max(pa[0], pb[0])) + n[0] * d, (pa[1] + pb[1]) / 2];
            const pts = [pa, mid, pb];
            if (!freeLine(env, pts, loose)) continue;
            if (crossesMarks(env, pts, !crossing)) continue;
            let rect = null;
            if (text) {
              // Beyond the bend if there is room, else beside it.
              const places = n[1] !== 0
                ? [[mid[0] - text.w / 2, n[1] < 0 ? mid[1] - 2 - text.h : mid[1] + 2], [mid[0] + 2 * SHORT, mid[1] - text.h / 2], [mid[0] - 2 * SHORT - text.w, mid[1] - text.h / 2]]
                : [[n[0] > 0 ? mid[0] + 2 : mid[0] - 2 - text.w, mid[1] - text.h / 2], [mid[0] - text.w / 2, mid[1] - 2 * SHORT - text.h], [mid[0] - text.w / 2, mid[1] + 2 * SHORT]];
              const free = (r) => freeRect(env, r) && !lineCrosses(pts, grow(r, 1));
              rect = places.map(([x, y]) => [x, y, text.w, text.h]).find(free) ?? nearestFree(env, mid, text, free);
              if (!rect) continue;
            }
            done = { pts, rect };
            break;
          }
        }
        if (!done) return null;
        out.push({ t: "line", pts: done.pts, curved: done.pts.length > 2, start: null, end: "arrow", stroke: colour, part, role: "mark" });
        if (done.rect) out.push(...wordItems(part, text.lines, { x: done.rect[0], y: done.rect[1], w: done.rect[2], size, color: colour, M }));
        take(env, done.rect ? [done.rect] : [], [done.pts]);
        env.state.arcs.push(done.pts);
        env.state.ends.push(done.pts[0], done.pts.at(-1));
      }
    }
    return out;
  },
};

/**
 * An arrow drawn straight between the nearest sides of its two ends, over what lies between, its words by its middle on
 * nothing, or left off where no place near the middle is free (figure.json marks.fallback). null for an arrow from a part to
 * itself or between parts that overlap, which no straight line can show.
 */
function straight(env, mark, part, at, to, text, colour) {
  const { S, M } = env;
  const out = [];
  for (const from of at) {
    for (const end of to) {
      const [a, b] = [from.box, end.box];
      const across = Math.abs(b[0] + b[2] / 2 - (a[0] + a[2] / 2)) >= Math.abs(b[1] + b[3] / 2 - (a[1] + a[3] / 2));
      const [sa, sb] = across ? (a[0] < b[0] ? ["right", "left"] : ["left", "right"]) : a[1] < b[1] ? ["bottom", "top"] : ["top", "bottom"];
      const pa = SIDES[sa].anchor(a);
      const pb = SIDES[sb].anchor(b);
      if (Math.hypot(pa[0] - pb[0], pa[1] - pb[1]) < SHORT || (across ? (sa === "right" ? pb[0] <= pa[0] : pb[0] >= pa[0]) : sa === "bottom" ? pb[1] <= pa[1] : pb[1] >= pa[1])) return null;
      const pts = [pa, pb];
      out.push({ t: "line", pts, curved: false, start: null, end: "arrow", stroke: colour, part, role: "mark" });
      if (text) {
        const mid = [(pa[0] + pb[0]) / 2, (pa[1] + pb[1]) / 2];
        const rect = nearestFree(env, mid, text, (r) => freeRect(env, r) && !lineCrosses(pts, grow(r, 1)));
        if (rect) {
          out.push(...wordItems(part, text.lines, { x: rect[0], y: rect[1], w: rect[2], size: S.sizes.mark, color: colour, M }));
          take(env, [rect], [pts]);
        } else take(env, [], [pts]);
      } else take(env, [], [pts]);
      env.state.arcs.push(pts);
      env.state.ends.push(pa, pb);
    }
  }
  return out;
}

/** A target's own box in a laid figure (a part, the figure on view, or the slot just outside a list), or null. */
export function targetBox(laid, key, resolved, whole) {
  const found = target(laid, key, resolved, whole);
  return found ? found.own ?? found.box : null;
}

/**
 * An arrow between parts of two figures on the board (figure.json marks.arrow), in board coordinates. a and b are the two
 * parts' boxes; rects are the boxes and words of everything on the board, lines its lines and the arrows already routed. It
 * takes the shortest route that crosses no box and no words but its two ends' (and the boxes that hold them), crossing
 * fewest lines: straight between the sides that face each other, bowed, or out from a side and in to a side. Where no
 * route is clear it runs straight between the nearest sides, over what is between. Its words stand by its middle, on
 * nothing. Returns {items, rects, lines}: the ink, and what later arrows keep off.
 */
export function routeLink(a, b, { rects, lines = [], words = "", tone: word, part, measure, style }) {
  const S = style ?? STYLE;
  const M = measure ?? shippedMeasure;
  const colour = tone(word, "accent");
  const containsOrIn = (r) => contains(grow(a, 1), r) || contains(grow(b, 1), r) || contains(r, a) || contains(r, b);
  const hard = rects.filter((r) => !containsOrIn(r)).map((r) => grow(r, 2));
  const clear = (pts) => !hard.some((r) => lineCrosses(pts, r, 0));
  const crossings = (pts) => lines.reduce((n, other) => n + (polylinesCross(pts, other) ? 1 : 0), 0);
  const length = (pts) => pts.slice(1).reduce((n, q, i) => n + Math.hypot(q[0] - pts[i][0], q[1] - pts[i][1]), 0);
  const end = (box, other, side) => {
    const { n, anchor } = SIDES[side];
    const [ax, ay] = anchor(box);
    const c = [other[0] + other[2] / 2, other[1] + other[3] / 2];
    const p = n[1] !== 0 ? [Math.min(Math.max(c[0], box[0] + box[2] / 4), box[0] + (3 * box[2]) / 4), ay] : [ax, Math.min(Math.max(c[1], box[1] + box[3] / 4), box[1] + (3 * box[3]) / 4)];
    return [p[0] + n[0] * SHORT, p[1] + n[1] * SHORT];
  };
  const lastRun = (pts) => Math.hypot(pts.at(-1)[0] - pts.at(-2)[0], pts.at(-1)[1] - pts.at(-2)[1]);
  const ahead = (p, n, q) => (q[0] - p[0]) * n[0] + (q[1] - p[1]) * n[1] > 0;
  const reach = Math.max(Math.abs(b[0] - a[0]) + b[2] + a[2], Math.abs(b[1] - a[1]) + b[3] + a[3], 4 * S.markRoom);
  const outs = [];
  for (let d = 2 * STEP; d <= reach; d += 2 * STEP) outs.push(d);
  // Routes of straight runs that turn at right angles, as a network's lines do; a straight line where two sides face.
  const candidates = [];
  const sides = Object.keys(SIDES);
  for (const sa of sides) {
    for (const sb of sides) {
      const pa = end(a, b, sa);
      const pb = end(b, a, sb);
      const [na, nb] = [SIDES[sa].n, SIDES[sb].n];
      const upright = na[1] !== 0;
      if (na[0] === -nb[0] && na[1] === -nb[1]) {
        // Facing sides: straight across, or in three runs that cross the gap at its middle or further out.
        if (ahead(pa, na, pb) && ahead(pb, nb, pa)) {
          candidates.push([pa, pb]);
          const mid = upright ? (pa[1] + pb[1]) / 2 : (pa[0] + pb[0]) / 2;
          candidates.push(upright ? [pa, [pa[0], mid], [pb[0], mid], pb] : [pa, [mid, pa[1]], [mid, pb[1]], pb]);
        }
      } else if (na[0] === nb[0] && na[1] === nb[1]) {
        // The same side of both: out past the further of the two and back.
        for (const d of outs) {
          const o = upright ? (na[1] < 0 ? Math.min(pa[1], pb[1]) - d : Math.max(pa[1], pb[1]) + d) : na[0] < 0 ? Math.min(pa[0], pb[0]) - d : Math.max(pa[0], pb[0]) + d;
          candidates.push(upright ? [pa, [pa[0], o], [pb[0], o], pb] : [pa, [o, pa[1]], [o, pb[1]], pb]);
        }
      } else {
        // A side and one across it: one turn, where it lies ahead of both.
        const corner = upright ? [pa[0], pb[1]] : [pb[0], pa[1]];
        if (ahead(pa, na, corner) && ahead(pb, nb, corner)) candidates.push([pa, corner, pb]);
      }
    }
  }
  const tidy = (pts) => pts.filter((p, i) => i === 0 || Math.hypot(p[0] - pts[i - 1][0], p[1] - pts[i - 1][1]) > 0.5);
  // The last run is long enough for a full arrowhead: twice the head after a turn, as the layered layout's lines keep.
  const long = candidates.map(tidy).filter((pts) => pts.length >= 2 && lastRun(pts) >= (pts.length > 2 ? 2 * S.line.arrow : S.line.arrow + 2));
  const cost = (pts) => length(pts) + (pts.length - 2) * 2 * STEP + crossings(pts) * 4 * S.markRoom;
  const free = long.filter(clear).map((pts) => ({ pts, cost: cost(pts) })).sort((p, q) => p.cost - q.cost);
  const nearest = long.map((pts) => ({ pts, cost: hard.filter((r) => lineCrosses(pts, r, 0)).length * 1e6 + cost(pts) })).sort((p, q) => p.cost - q.cost);
  const route = free[0] ?? nearest[0] ?? { pts: [end(a, b, "right"), end(b, a, "left")] };
  const items = [{ t: "line", pts: route.pts, start: null, end: "arrow", stroke: colour, part, role: "mark" }];
  const out = { items, rects: [], lines: [route.pts] };
  if (words) {
    const text = block(M, words, S.sizes.mark, 0);
    // Beside the middle of its longest run, nearest first, on nothing and off its own line.
    const runs = route.pts.slice(1).map((q, i) => [route.pts[i], q]).sort((p, q) => Math.hypot(q[1][0] - q[0][0], q[1][1] - q[0][1]) - Math.hypot(p[1][0] - p[0][0], p[1][1] - p[0][1]));
    const [p, q] = runs[0];
    const at = [(p[0] + q[0]) / 2, (p[1] + q[1]) / 2];
    const ok = (r) => !hard.some((h) => intersects(grow(r, CLEAR), h, 0)) && !lineCrosses(route.pts, grow(r, 1)) && !lines.some((l) => lineCrosses(l, grow(r, 1)));
    let rect = null;
    for (let r = 2 * SHORT; r <= 6 * S.sizes.mark && !rect; r += STEP / 2) {
      for (let k = 0; k < 16 && !rect; k += 1) {
        const ang = (k / 16) * 2 * Math.PI;
        const c = [at[0] + r * Math.cos(ang) - text.w / 2, at[1] + r * Math.sin(ang) - text.h / 2, text.w, text.h];
        if (ok(c)) rect = c;
      }
    }
    rect ??= [at[0] + 2 * SHORT, at[1] - text.h / 2, text.w, text.h];
    items.push(...wordItems(part, text.lines, { x: rect[0], y: rect[1], w: rect[2], size: S.sizes.mark, color: colour, M }));
    out.rects.push(rect);
  }
  return out;
}
