// The builder every layout module draws through. A layout adds boxes, lines, texts and pictures for
// the parts of one Resolved figure, in its own coordinates; finish() turns them into a Laid
// (contracts/laid.schema.json): it moves the drawing inside the band kept for marks, works out each
// part's box and anchors, and orders each reveal step's items.
//
// It is strict on purpose. An item for a part the figure doesn't have, a part left with no place,
// or an item no reveal step shows is a mistake in a layout, and it throws rather than draw wrong.

import STYLE from "./style.json" with { type: "json" };
import { measure as shippedMeasure } from "./measure.js";

/** The order of items inside one reveal step: the name, then boxes, then lines, then words. */
const ROLE_ORDER = ["name", "box", "line", "words", "mark"];

const SHAPES = new Set(["rect", "round", "ellipse", "diamond", "double"]);
const DASHES = new Set(["dashed", "dotted"]);
const FONTS = new Set(["hand", "mono", "sketch"]);
const ALIGNS = new Set(["start", "center", "end"]);

/** Two decimals: enough for a pixel, and the same text in every runtime. */
const round = (value) => Math.round(value * 100) / 100;

function finite(value, what) {
  if (typeof value !== "number" || !Number.isFinite(value)) throw new Error(`frame: ${what} is not a finite number (${value})`);
  return value;
}

/** [x, y, w, h] of an item. */
export function itemBounds(item) {
  if (item.t === "line") {
    const xs = item.pts.map((p) => p[0]);
    const ys = item.pts.map((p) => p[1]);
    const x = Math.min(...xs);
    const y = Math.min(...ys);
    return [x, y, Math.max(...xs) - x, Math.max(...ys) - y];
  }
  return [item.x, item.y, item.w, item.h];
}

/** The smallest box holding every box given, or null for none. */
export function union(boxes) {
  if (!boxes.length) return null;
  let [x0, y0, x1, y1] = [Infinity, Infinity, -Infinity, -Infinity];
  for (const [x, y, w, h] of boxes) {
    x0 = Math.min(x0, x);
    y0 = Math.min(y0, y);
    x1 = Math.max(x1, x + w);
    y1 = Math.max(y1, y + h);
  }
  return [x0, y0, x1 - x0, y1 - y0];
}

/** The middle of each side of a box. */
export function anchorsOf([x, y, w, h]) {
  return { top: [x + w / 2, y], right: [x + w, y + h / 2], bottom: [x + w / 2, y + h], left: [x, y + h / 2] };
}

/**
 * A builder for `resolved`. `ctx` is the layout's: {measure, style}; both default to the shipped
 * ones. Items are kept in the order added, which is the order they are drawn in.
 */
export function frame(resolved, ctx = {}) {
  const measure = ctx.measure ?? shippedMeasure;
  const style = ctx.style ?? STYLE;
  const keys = new Set(resolved.parts.map((p) => p.key));
  const markIds = new Set((resolved.marks ?? []).map((m) => m.id));
  const items = [];
  const placed = new Map();

  const checkPart = (part) => {
    if (keys.has(part)) return part;
    if (typeof part === "string" && part.startsWith("mark:") && markIds.has(part.slice(5))) return part;
    throw new Error(`frame: ${JSON.stringify(part)} is no part of figure ${resolved.figure.id}`);
  };
  const checkRole = (role) => {
    if (!ROLE_ORDER.includes(role)) throw new Error(`frame: role ${JSON.stringify(role)}`);
    return role;
  };
  const add = (item) => items.push(item) - 1;

  const api = {
    style,
    measure,
    items,

    /**
     * A box. shape rect, round, ellipse, diamond or double; colours are tone words, ink, muted or wash. radius sets a round
     * box's corners; sketch draws it by hand (the system look); solid fills it with the fill's own colour, not its tint.
     */
    box(part, { x, y, w, h, shape = "rect", fill, stroke = "ink", dash, role = "box", radius, sketch, solid }) {
      if (!SHAPES.has(shape)) throw new Error(`frame: shape ${JSON.stringify(shape)}`);
      if (dash !== undefined && !DASHES.has(dash)) throw new Error(`frame: dash ${JSON.stringify(dash)}`);
      const item = { t: "box", x: finite(x, "x"), y: finite(y, "y"), w: finite(w, "w"), h: finite(h, "h"), shape };
      if (fill !== undefined) item.fill = fill;
      if (fill !== undefined && solid) item.solid = true;
      item.stroke = stroke;
      if (dash !== undefined) item.dash = dash;
      if (radius !== undefined) item.radius = finite(radius, "radius");
      if (sketch) item.sketch = true;
      return add(Object.assign(item, { part: checkPart(part), role: checkRole(role) }));
    },

    /**
     * A line through `pts`. start and end are arrowhead words or null. fill fills a closed line (its last point on its
     * first), with the tone's tint, or with its own colour when solid; sketch draws it by hand.
     */
    line(part, { pts, curved, start = null, end = null, dash, stroke = "ink", role = "line", fill, solid, sketch }) {
      if (!Array.isArray(pts) || pts.length < 2) throw new Error("frame: a line needs two points or more");
      const item = { t: "line", pts: pts.map(([px, py]) => [finite(px, "x"), finite(py, "y")]) };
      if (curved) item.curved = true;
      item.start = start;
      item.end = end;
      if (dash !== undefined) {
        if (!DASHES.has(dash)) throw new Error(`frame: dash ${JSON.stringify(dash)}`);
        item.dash = dash;
      }
      item.stroke = stroke;
      if (fill !== undefined) item.fill = fill;
      if (fill !== undefined && solid) item.solid = true;
      if (sketch) item.sketch = true;
      return add(Object.assign(item, { part: checkPart(part), role: checkRole(role) }));
    },

    /**
     * One line of text, its top left at x, y. w and h default to what measure gives; a wider w
     * leaves room for align. within is the index of the box it must fit.
     */
    text(part, { x, y, w, h, text, size = style.sizes.words, align = "start", color = "ink", font = "hand", role = "words", within }) {
      if (!FONTS.has(font)) throw new Error(`frame: font ${JSON.stringify(font)}`);
      if (!ALIGNS.has(align)) throw new Error(`frame: align ${JSON.stringify(align)}`);
      const size_ = measure.text(String(text), { font, size });
      const item = {
        t: "text",
        x: finite(x, "x"),
        y: finite(y, "y"),
        w: finite(w ?? size_.w, "w"),
        h: finite(h ?? size_.h, "h"),
        text: String(text),
        size,
        align,
        color,
        font,
        part: checkPart(part),
        role: checkRole(role),
      };
      if (within !== undefined) {
        if (items[within]?.t !== "box") throw new Error(`frame: within ${within} is not a box`);
        item.within = within;
      }
      return add(item);
    },

    /**
     * A text wrapped at `max`, one item per line, stacked down from x, y. Returns the indices and
     * the block's size.
     */
    words(part, { x, y, max, text, size = style.sizes.words, align = "start", color = "ink", font = "hand", role = "words", within }) {
      const lines = measure.wrap(String(text), { font, size, max });
      const indices = [];
      let top = y;
      let width = 0;
      for (const line of lines) {
        const { w, h } = measure.text(line, { font, size });
        const fill = align === "start" ? w : Math.max(w, max);
        indices.push(api.text(part, { x, y: top, w: fill, h, text: line, size, align, color, font, role, within }));
        width = Math.max(width, fill);
        top += h;
      }
      return { indices, w: width, h: top - y };
    },

    /** A picture from the library, by name. */
    pic(part, { x, y, w, h, name, role = "box" }) {
      return add({ t: "pic", x: finite(x, "x"), y: finite(y, "y"), w: finite(w, "w"), h: finite(h, "h"), name: String(name), part: checkPart(part), role: checkRole(role) });
    },

    /**
     * Sets a part's geometry outright: its box (for a part that holds a slot and draws nothing, or a
     * box larger than its items), the slots just outside a list, as boxes, and the shape a highlight
     * tints when that is not its box: a closed outline, as points.
     */
    place(part, { box, outside, tint } = {}) {
      checkPart(part);
      const was = placed.get(part) ?? {};
      placed.set(part, { ...was, box, outside, ...(tint ? { tint: tint.map(([px, py]) => [finite(px, "tint"), finite(py, "tint")]) } : was.tint ? { tint: was.tint } : {}) });
    },

    /**
     * Sets the head of a part that has one: the strip with its name over a box of compartments, or an actor's box over
     * its lifeline. The laser points there when the part is named whole.
     */
    head(part, box) {
      checkPart(part);
      placed.set(part, { ...placed.get(part), head: box.map((v) => finite(v, "head")) });
    },

    /** [x, y, w, h] of everything added so far, or null. */
    bounds() {
      return union([...items.map(itemBounds), ...[...placed.values()].flatMap((p) => [p.box, p.outside?.before, p.outside?.after].filter(Boolean))]);
    },

    /**
     * The Laid. plan is revealPlan(resolved): [{group, part?, keys}]. texts, only with more than one
     * state, maps an item's index to its text in each state. axes are a chart's x axes in the
     * layout's own coordinates (laid.schema.json axes); they move with the drawing. shapes, only with more than one state,
     * maps a box's index to its shape in each state.
     */
    finish({ plan, texts, shapes, axes } = {}) {
      if (!Array.isArray(plan)) throw new Error("frame: finish needs the reveal plan");
      const room = style.markRoom;
      const all = api.bounds() ?? [0, 0, 0, 0];
      const dx = room - all[0];
      const dy = room - all[1];
      const move = ([x, y, w, h]) => [round(x + dx), round(y + dy), round(w), round(h)];
      const laidItems = items.map((item) => {
        const out = { ...item };
        if (item.t === "line") out.pts = item.pts.map(([x, y]) => [round(x + dx), round(y + dy)]);
        else Object.assign(out, { x: round(item.x + dx), y: round(item.y + dy), w: round(item.w), h: round(item.h) });
        return out;
      });

      const parts = {};
      for (const { key } of resolved.parts) {
        const own = [];
        laidItems.forEach((item, index) => item.part === key && own.push(index));
        const set = placed.get(key);
        const box = set?.box ? move(set.box) : union(own.map((i) => itemBounds(laidItems[i])));
        if (!box) throw new Error(`frame: part ${key} has no items and no place`);
        const entry = { box: box.map(round), items: own, anchors: anchorsOf(box) };
        for (const side of Object.keys(entry.anchors)) entry.anchors[side] = entry.anchors[side].map(round);
        if (set?.outside) entry.outside = { before: move(set.outside.before), after: move(set.outside.after) };
        if (set?.head) entry.head = move(set.head);
        if (set?.tint) entry.tint = set.tint.map(([x, y]) => [round(x + dx), round(y + dy)]);
        parts[key] = entry;
      }

      const rank = (item) => ROLE_ORDER.indexOf(item.role);
      const shown = new Set();
      const reveal = plan.map((step) => {
        const stepKeys = new Set(step.keys);
        const indices = [];
        laidItems.forEach((item, index) => stepKeys.has(item.part) && indices.push(index));
        indices.sort((a, b) => rank(laidItems[a]) - rank(laidItems[b]) || a - b);
        indices.forEach((i) => shown.add(i));
        return indices;
      });
      laidItems.forEach((item, index) => {
        if (!shown.has(index) && !item.part.startsWith("mark:")) throw new Error(`frame: item ${index} of part ${item.part} is in no reveal step`);
      });

      const laid = {
        id: resolved.figure.id,
        width: round(all[2] + 2 * room),
        height: round(all[3] + 2 * room),
        inner: [room, room, round(all[2]), round(all[3])],
        items: laidItems,
        parts,
        reveal,
      };
      if (texts) {
        for (const index of Object.keys(texts)) {
          if (laidItems[Number(index)]?.t !== "text") throw new Error(`frame: texts names item ${index}, which is not a text`);
        }
        laid.texts = texts;
      }
      if (shapes) {
        for (const index of Object.keys(shapes)) {
          if (laidItems[Number(index)]?.t !== "box") throw new Error(`frame: shapes names item ${index}, which is not a box`);
        }
        laid.shapes = shapes;
      }
      if (axes?.length) {
        laid.axes = axes.map((a) =>
          withValues(a, {
            ...a,
            scale: [round(a.scale[0] + dx), a.scale[1]],
            reach: [round(a.reach[0] + dx), round(a.reach[1] + dx)],
            span: [round(a.span[0] + dy), round(a.span[1] + dy)],
          }),
        );
      }
      return laid;
    },
  };
  return api;
}

/**
 * An axis moved, with its value axis carried over: the value axis rides off the contract (laid fixtures hold none), read from
 * the top of the axis's span, so it moves with the span (marks.js levelOf).
 */
export function withValues(from, to) {
  if (from.values) Object.defineProperty(to, "values", { value: from.values, enumerable: false });
  return to;
}
