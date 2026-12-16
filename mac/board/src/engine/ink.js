// The ink skin: a Laid and its mark items as Excalidraw element skeletons (package P6).
//
// This is the one place that turns the engine's words into a look: a tone word into a colour, hand
// and mono into a font, a shape word into an element. A clean skin later is one more function of
// the same Laid.
//
// Every skeleton carries customData {opengrind: "interviewer", engine: {figure, part, ident}} (R17),
// so every rule that tells the learner's work from the interviewer's holds unchanged. `ident` names
// an element by what it is in its part, never by where it is, so a redraw finds it again. Its id is
// made from the figure and the ident: a part that keeps its key keeps its element ids.
//
// Pure: no DOM and no Excalidraw import, so node tests ink every fixture.

import { ACCENT, INK, base } from "../ink.js";
import { pictureNamed, pictureScale, pictureSkeletons } from "../pictures.js";
import STYLE from "./layout/style.json" with { type: "json" };
import { FADED } from "./classmap.js";

/** `customData.opengrind` on every element the interviewer drew; the engine's ink is theirs (R17). */
export const INTERVIEWER = "interviewer";

/**
 * Tone words to colours: `stroke` for lines and words, `fill` for a box filled with the tone.
 * Light values: in dark mode Excalidraw draws the canvas through an inverting filter. ink, muted,
 * wash and accent are the accent family, as the old drawings are; good and bad are
 * a green and a red; c1 to c6 are six plain colours that mean nothing. The accent family is indigo in
 * every colour theme (`ACCENT`). ink, muted and wash are the room's own pen (`INK`): indigo in an interview, the plain pen
 * in a lesson, debrief or help. accent is indigo in every room: it means a pointer, a highlight or a lit part.
 */
export const TONES = Object.freeze({
  ink: { get stroke() { return INK.stroke; }, get fill() { return INK.stroke; } },
  muted: { get stroke() { return INK.muted; }, get fill() { return INK.wash; } },
  wash: { get stroke() { return INK.muted; }, get fill() { return INK.wash; } },
  accent: { stroke: ACCENT.stroke, fill: ACCENT.tint },
  good: { stroke: "#2f9e44", fill: "#d3f9d8" },
  bad: { stroke: "#e03131", fill: "#ffe3e3" },
  c1: { stroke: "#1971c2", fill: "#d0ebff" },
  c2: { stroke: "#e8590c", fill: "#ffe8cc" },
  c3: { stroke: "#0c8599", fill: "#c5f6fa" },
  c4: { stroke: "#c2255c", fill: "#ffdeeb" },
  c5: { stroke: "#9c36b5", fill: "#f3d9fa" },
  c6: { stroke: "#5c940d", fill: "#e9fac8" },
  // The system look (layout/system.js): dark ink, a grey for sub-labels, the paper under a line's words, no stroke at all,
  // and four muted tints by tier with a deeper and a lighter one each for a shape's second surface. One palette for both
  // appearances: the dark mode's inverting filter turns each tint into a dark one of the same hue.
  pen: { stroke: "#2c2a33", fill: "#2c2a33" },
  grey: { stroke: "#86818f", fill: "#86818f" },
  paper: { stroke: "#ffffff", fill: "#ffffff" },
  none: { stroke: "transparent", fill: "transparent" },
  entry: { stroke: "#2c2a33", fill: "#efece6" },
  "entry-deep": { stroke: "#2c2a33", fill: "#dcd7cd" },
  compute: { stroke: "#2c2a33", fill: "#e4e8f6" },
  "compute-deep": { stroke: "#2c2a33", fill: "#cdd4ec" },
  data: { stroke: "#2c2a33", fill: "#d9ede0" },
  "data-deep": { stroke: "#2c2a33", fill: "#b7d9c3" },
  "data-lit": { stroke: "#2c2a33", fill: "#eff8f2" },
  stream: { stroke: "#2c2a33", fill: "#f8e8d2" },
  "stream-deep": { stroke: "#2c2a33", fill: "#ebcfa6" },
  "stream-lit": { stroke: "#2c2a33", fill: "#fdf8ef" },
  // The soft tint a point leaves until the next point or the line's end (cues.json verbs.point): a highlighter's yellow, so it
  // is never taken for a highlight's or a writer's indigo, nor for good, bad or a series colour.
  pointed: { stroke: "#f0d264", fill: "#fff3bf" },
});

/** The colour words the system look adds to the tone words (laid.schema.json colour). */
export const LOOK_WORDS = Object.freeze(["pen", "grey", "paper", "none", "entry", "entry-deep", "compute", "compute-deep", "data", "data-deep", "data-lit", "stream", "stream-deep", "stream-lit"]);

/** The colour words only the engine's own marks use: the tint a point leaves (laid.schema.json colour). */
export const MARK_WORDS = Object.freeze(["pointed"]);

/** Excalidraw's font families: Nunito for hand, Cascadia for mono, Excalifont for sketch, the faces metrics.json reads. */
export const FONTS = Object.freeze({ hand: 6, mono: 3, sketch: 5 });

/** The faces document.fonts must have loaded before the first write, by the same words. */
export const FONT_FACES = Object.freeze({ hand: "Nunito", mono: "Cascadia", sketch: "Excalifont" });

/** An item marked sketch is drawn by hand: Excalidraw's roughness 1, a stroke a little heavier than the clean one. */
const SKETCH = Object.freeze({ roughness: 1, strokeWidth: 1.75 });
/** A round outline that is a box (a state's pill, a closed curved line with role box) shakes less, so its many points don't fray its edge. */
const SKETCH_ROUND = Object.freeze({ roughness: 0.5, strokeWidth: 1.75 });
const closed = (pts) => pts.length > 2 && Math.hypot(pts[0][0] - pts[pts.length - 1][0], pts[0][1] - pts[pts.length - 1][1]) < 0.5;

const ALIGN = Object.freeze({ start: "left", center: "center", end: "right" });

/** Arrowhead words to Excalidraw's. Excalidraw has no cross head; a bar is the nearest. */
export const HEADS = Object.freeze({
  arrow: "arrow",
  triangle: "triangle",
  "hollow-triangle": "triangle_outline",
  diamond: "diamond",
  "hollow-diamond": "diamond_outline",
  dot: "circle",
  "hollow-dot": "circle_outline",
  bar: "bar",
  one: "crowfoot_one",
  many: "crowfoot_many",
  cross: "bar",
});

/** How far inside a double box its inner line runs. */
const DOUBLE_INSET = 4;

const tone = (word) => TONES[word] ?? TONES.ink;
const head = (word) => (word ? HEADS[word] ?? null : null);

/**
 * An element's id from its figure and ident: the same pair gives the same id in every write and on
 * every client. FNV-1a, twice with different seeds, in base 36.
 */
export function elementId(figure, ident) {
  const text = `${figure}␟${ident}`;
  let a = 0x811c9dc5;
  let b = 0x01000193 ^ 0x5bd1e995;
  for (let i = 0; i < text.length; i++) {
    const c = text.charCodeAt(i);
    a = Math.imul(a ^ c, 0x01000193) >>> 0;
    b = Math.imul(b ^ c, 0x85ebca6b) >>> 0;
  }
  return `og${a.toString(36)}${b.toString(36)}`;
}

/** A seed for Excalidraw's rough strokes from an element's id: FNV-1a, a positive 31-bit integer. */
export function seedOf(id) {
  let a = 0x811c9dc5;
  for (let i = 0; i < id.length; i++) a = Math.imul(a ^ id.charCodeAt(i), 0x01000193) >>> 0;
  return (a % 2147483646) + 1;
}

/**
 * Each item's ident: its part, its role, its kind and its place among the part's items of that
 * role and kind. Not its position, size or words, so a cell rewritten is the same cell.
 *
 * @param {object[]} items Laid items, in draw order.
 * @returns {string[]}
 */
export function itemIdents(items) {
  const seen = new Map();
  return items.map((item) => {
    const stem = `${item.part}|${item.role}|${item.t}`;
    const n = seen.get(stem) ?? 0;
    seen.set(stem, n + 1);
    return `${stem}|${n}`;
  });
}

/** Points [[x, y], ...] as a linear element's box. */
function linear(pts, [ox, oy]) {
  const [x0, y0] = pts[0];
  const points = pts.map(([x, y]) => [x - x0, y - y0]);
  const xs = points.map((p) => p[0]);
  const ys = points.map((p) => p[1]);
  return {
    x: ox + x0,
    y: oy + y0,
    points,
    width: Math.max(...xs) - Math.min(...xs),
    height: Math.max(...ys) - Math.min(...ys),
  };
}

/** The skeletons of one item; `tag(n)` gives the customData of its nth element. */
function itemSkeletons(item, origin, tag) {
  const [ox, oy] = origin;
  const stroke = (word) => tone(word).stroke;
  const dashed = item.dash ? { strokeStyle: item.dash } : {};
  switch (item.t) {
    case "box": {
      const look = {
        ...base,
        ...dashed,
        ...(item.sketch ? SKETCH : {}),
        strokeColor: stroke(item.stroke),
        backgroundColor: item.fill ? (item.solid ? tone(item.fill).stroke : tone(item.fill).fill) : "transparent",
      };
      const at = { x: ox + item.x, y: oy + item.y, width: item.w, height: item.h };
      if (item.shape === "ellipse" || item.shape === "diamond") return [{ ...look, type: item.shape, ...at, customData: tag(0) }];
      // radius: a round box's corners at that size (Excalidraw's adaptive radius with its value), as a cache's tight ones.
      const roundness = item.shape === "round" ? { roundness: item.radius !== undefined ? { type: 3, value: item.radius } : { type: 3 } } : { roundness: null };
      const outer = { ...look, type: "rectangle", ...at, ...roundness, customData: tag(0) };
      if (item.shape !== "double") return [outer];
      const inset = Math.min(DOUBLE_INSET, item.w / 4, item.h / 4);
      return [
        outer,
        {
          ...look,
          backgroundColor: "transparent",
          type: "rectangle",
          x: at.x + inset,
          y: at.y + inset,
          width: Math.max(0, item.w - 2 * inset),
          height: Math.max(0, item.h - 2 * inset),
          roundness: null,
          customData: tag(1),
        },
      ];
    }
    case "line": {
      const start = head(item.start);
      const end = head(item.end);
      return [
        {
          ...base,
          ...dashed,
          ...(item.sketch ? (item.role === "box" && item.curved && closed(item.pts) ? SKETCH_ROUND : SKETCH) : {}),
          type: start || end ? "arrow" : "line",
          ...linear(item.pts, origin),
          strokeColor: stroke(item.stroke),
          // A closed line (its last point on its first) with a fill is a filled shape: a hexagon, a bucket, a cloud.
          // solid fills it with the tone's stroke colour, not its tint: a ring's dots and keys.
          ...(item.fill && !start && !end ? { backgroundColor: item.solid ? tone(item.fill).stroke : tone(item.fill).fill } : {}),
          roundness: item.curved ? { type: 2 } : null,
          ...(start || end ? { startArrowhead: start, endArrowhead: end } : {}),
          customData: tag(0),
        },
      ];
    }
    case "text":
      return [
        {
          type: "text",
          x: ox + item.x,
          y: oy + item.y,
          width: item.w,
          height: item.h,
          text: item.text,
          originalText: item.text,
          fontSize: item.size,
          fontFamily: FONTS[item.font] ?? FONTS.hand,
          lineHeight: STYLE.lineHeight[item.font] ?? STYLE.lineHeight.hand,
          textAlign: ALIGN[item.align] ?? "left",
          verticalAlign: "top",
          autoResize: false,
          strokeColor: stroke(item.color),
          roughness: 0,
          opacity: 100,
          customData: tag(0),
        },
      ];
    case "pic": {
      const picture = pictureNamed(item.name);
      if (!picture) {
        // A name the library lacks: its place, dashed, so nothing moves and nothing is guessed.
        return [{ ...base, type: "rectangle", strokeStyle: "dashed", strokeColor: INK.muted, x: ox + item.x, y: oy + item.y, width: item.w, height: item.h, roundness: { type: 3 }, customData: tag(0) }];
      }
      const scale = pictureScale(picture, item.h, item.w);
      const x = ox + item.x + (item.w - picture.width * scale) / 2;
      const y = oy + item.y + (item.h - picture.height * scale) / 2;
      return pictureSkeletons(picture, { x, y, scale, ident: "pic" }).map((s, n) => ({ ...s, customData: tag(n) }));
    }
    default:
      throw new Error(`ink: an item of kind ${JSON.stringify(item.t)}`);
  }
}

/**
 * The skeletons of a laid figure and its marks, in board coordinates.
 *
 * @param {object} laid a Laid
 * @param {object[]} markItems the items placeMarks gave, figure-local like the Laid's
 * @param {{origin: [number, number] | {x: number, y: number}, figure: string, shown?: Iterable<number>}} options
 *   shown: the indices of the Laid's items on view; every item when left out. Marks are always inked.
 * @returns {object[]} skeletons; each has an `id` and customData.engine {figure, part, ident}, and the
 *   text ones their width and height from the Laid
 */
export function ink(laid, markItems, { origin, figure, shown }) {
  const at = Array.isArray(origin) ? origin : [origin.x, origin.y];
  const show = shown === undefined ? null : new Set(shown);
  const out = [];
  const add = (item, ident) => {
    const tag = (n) => ({ opengrind: INTERVIEWER, engine: { figure, part: item.part, ident: n === 0 ? ident : `${ident}.${n}` } });
    for (const raw of itemSkeletons(item, at, tag)) {
      // A faded item (what a stage's change didn't touch on a class map, engine.classMap) is drawn faint.
      const skeleton = item.fade ? { ...raw, opacity: FADED } : raw;
      const id = elementId(figure, skeleton.customData.engine.ident);
      // A hand-drawn element wobbles by its seed: one from its id, so a redraw draws the same wobble.
      out.push(skeleton.roughness ? { ...skeleton, id, seed: seedOf(id) } : { ...skeleton, id });
    }
  };
  const idents = itemIdents(laid.items);
  const markIdents = itemIdents(markItems ?? []);
  for (const [from, i] of inkOrder(laid, markItems)) {
    if (from === "m") add(markItems[i], markIdents[i]);
    else if (show === null || show.has(i)) add(laid.items[i], idents[i]);
  }
  return out;
}

const holds = (outer, inner, tol = 0.5) => inner.x >= outer.x - tol && inner.y >= outer.y - tol && inner.x + inner.w <= outer.x + outer.w + tol && inner.y + inner.h <= outer.y + outer.h + tol;
/** {x, y, w, h} of an item: a line's points' box. */
const boundsOf = (it) => {
  if (it.t !== "line") return it;
  const xs = it.pts.map((p) => p[0]);
  const ys = it.pts.map((p) => p[1]);
  // Half a pixel round it, so a straight line along a box's side meets that box.
  return { x: Math.min(...xs) - 0.5, y: Math.min(...ys) - 0.5, w: Math.max(...xs) - Math.min(...xs) + 1, h: Math.max(...ys) - Math.min(...ys) + 1 };
};
const meets = (a, b) => a.x < b.x + b.w && b.x < a.x + a.w && a.y < b.y + b.h && b.y < a.y + a.h;

/**
 * The order items are drawn in, as [["i" | "m", index]]: the Laid's items in their order, then the
 * marks'. A mark's filled box is a tint under what it marks: it goes over the filled boxes it meets
 * that are its target's own body or stand behind it (boxes it holds or that hold it), and under
 * every other item it meets, so a node's outline, its icon, a line and the words stay on top; drawn
 * over them, an opaque tint hid a whole table's words, and a cylinder's lid and sides. A tint in a
 * part's own shape goes under the first item it touches.
 */
export function inkOrder(laid, markItems = []) {
  const order = laid.items.map((_, i) => ["i", i]);
  const later = [];
  (markItems ?? []).forEach((item, m) => {
    // A tint in its part's own shape (a filled outline round a ring's node or along its line) goes under everything it touches.
    if (item.t === "line" && item.fill) {
      const area = boundsOf(item);
      const first = laid.items.findIndex((it) => meets(area, boundsOf(it)));
      if (first < 0) return void later.push(["m", m]);
      const k = order.findIndex(([from, i]) => from === "i" && i === first);
      return void order.splice(k < 0 ? order.length : k, 0, ["m", m]);
    }
    if (item.t !== "box" || !item.fill) return void later.push(["m", m]);
    let at = laid.items.findIndex((it) => meets(item, boundsOf(it)) && !behindTint(item, it));
    if (at < 0) {
      laid.items.forEach((it, i) => {
        if (behindTint(item, it) && meets(item, it)) at = i + 1;
      });
      if (at < 0) return void later.push(["m", m]);
    }
    // Before the item that stood at `at`, after any tint already put there.
    let k = order.findIndex(([from, i]) => from === "i" && i === at);
    if (k < 0) k = order.length;
    order.splice(k, 0, ["m", m]);
  });
  return [...order, ...later];
}

/** A filled box a tint goes over: its target's own body, or a box behind it. */
const behindTint = (tint, it) => !tint.under && it.t === "box" && Boolean(it.fill) && (holds(tint, it) || holds(it, tint));

/**
 * The items a filled mark is drawn over that it should be under, in a drawing order: [{mark, item}] by index. Only another
 * mark, or a filled box the tint goes over (behindTint), may be drawn before a tint it meets. Empty when every tint is under.
 */
export function tintsOver(laid, markItems, order = inkOrder(laid, markItems)) {
  const out = [];
  const seen = [];
  for (const [from, i] of order) {
    if (from === "i") {
      seen.push(i);
      continue;
    }
    const mark = markItems[i];
    if (!mark.fill || (mark.t !== "box" && mark.t !== "line")) continue;
    const area = boundsOf(mark);
    for (const j of seen) {
      const it = laid.items[j];
      if (it.t === "text" && it.text === "") continue;
      if (meets(area, boundsOf(it)) && !(mark.t === "box" && behindTint(mark, it))) out.push({ mark: i, item: j });
    }
  }
  return out;
}

/** The ident an element's skeleton came from, back to its item: `<item ident>` or `<item ident>.<n>`. */
export function itemIdentOf(ident) {
  const dot = ident.lastIndexOf(".");
  const bar = ident.lastIndexOf("|");
  return dot > bar ? ident.slice(0, dot) : ident;
}
