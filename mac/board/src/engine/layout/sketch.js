// Lays out a sketch: a picture made of typed shapes.
//
// Each shape is where its writer put it, at full size, in the shape grammar of figure.json's
// sketch: a rect, an ellipse or a circle is a box, a line or an arrow is a line, a text is words at
// its own size with its top left where written, and a pic is a library picture as tall as written
// and as wide (the skin fits the picture inside). The drawing is moved, never scaled, so it sits
// under the title. Fill is a wash, or the part's tone (figure.json sketch.tone): a filled shape is
// tinted and keeps its dark outline, words inside one stay dark, and the part's other lines,
// outlines and words take the tone. A closed line returns to its first point; its fill is not drawn.
// A shape that doesn't read is left out, as a picture the library lacks is.

import { figure as FIGURE } from "../formats.js";
import { frame } from "./frame.js";

/** The colour words a part's tone may be; any other is no tone. */
const TONE_WORDS = new Set(FIGURE.open.tone.words);

/** Whether the point x, y is inside the box [bx, by, w, h]. */
const within = (x, y, [bx, by, w, h]) => x >= bx && x <= bx + w && y >= by && y <= by + h;

/** A JSON pointer into `figure`. */
function pointer(figure, path) {
  let node = figure;
  for (const piece of path.split("/").slice(1)) node = node?.[piece.replace(/~1/g, "/").replace(/~0/g, "~")];
  return node;
}

/** The figure's name: its title, or its id with hyphens as spaces. */
const titleOf = (figure) => figure.title ?? figure.id.replace(/-/g, " ");

/** Draws the title over everything drawn so far, wrapped to the drawing's width. */
function drawTitle(f, resolved) {
  const part = resolved.parts.find((p) => p.kind === "title");
  if (!part) return;
  const { style } = f;
  const body = f.bounds() ?? [0, 0, 0, 0];
  const size = style.sizes.title;
  const text = part.absent ? "" : titleOf(resolved.figure);
  const max = Math.max(body[2], style.wrap.note);
  const lines = f.measure.wrap(text, { font: "hand", size, max });
  const h = lines.length * f.measure.text("", { font: "hand", size }).h;
  if (part.absent || !text) f.place(part.key, { box: [body[0], body[1] - h - style.gap.title, 0, h] });
  else f.words(part.key, { x: body[0], y: body[1] - h - style.gap.title, max, text, size, role: "name" });
}

/** Each shape's whole pattern, with the number token filled in, from figure.json. */
const PATTERNS = Object.fromEntries(
  Object.entries(FIGURE.sketch.shapes).map(([name, pattern]) => [name, new RegExp(`^${pattern.replaceAll("<num>", `(?:${FIGURE.sketch.num})`)}$`)]),
);
const NUM = new RegExp(`^${FIGURE.sketch.num}$`);

/** A shape line read: {shape, nums, flags, words}, or null when it doesn't match its pattern. */
export function readShape(line) {
  const shape = String(line).split(" ", 1)[0];
  if (!PATTERNS[shape]?.test(line)) return null;
  const tokens = line.split(" ").slice(1);
  if (shape === "text") return { shape, nums: tokens.slice(0, 3).map(Number), flags: [], words: tokens.slice(3).join(" ") };
  if (shape === "pic") return { shape, nums: tokens.slice(0, 3).map(Number), flags: [], words: tokens[3] };
  const nums = [];
  const flags = [];
  for (const t of tokens) (NUM.test(t) ? nums : flags).push(t);
  return { shape, nums: nums.map(Number), flags, words: "" };
}

/**
 * @param {object[]} resolvedList one Resolved per state (one in this build)
 * @param {{room: string, measure: object, style: object, plan: object[], layFor: Function}} ctx
 * @returns {object} a Laid (contracts/laid.schema.json), or {refuse: {code, at, hint}}
 */
export function lay(resolvedList, ctx) {
  const first = resolvedList[0];
  const f = frame(first, ctx);
  const { measure } = f;
  const empty = [];
  for (const part of first.parts.filter((p) => p.kind === "sketchpart")) {
    const written = pointer(first.figure, part.path);
    const shapes = (written?.shapes ?? []).map(readShape).filter(Boolean);
    const tone = TONE_WORDS.has(written?.tone) ? written.tone : null;
    if (part.absent || !shapes.length) {
      empty.push(part.key);
      continue;
    }
    const filled = [];
    for (const { shape, nums, flags, words } of shapes) {
      const washed = flags.includes("fill") && shape !== "line";
      const fill = washed ? { fill: tone ?? "wash" } : {};
      const pen = { ...(tone && !washed ? { stroke: tone } : {}), ...(flags.includes("dashed") ? { dash: "dashed" } : {}) };
      if (shape === "rect" || shape === "ellipse") {
        const [x, y, w, h] = nums;
        const kind = shape === "ellipse" ? "ellipse" : flags.includes("round") ? "round" : "rect";
        f.box(part.key, { x: Math.min(x, x + w), y: Math.min(y, y + h), w: Math.abs(w), h: Math.abs(h), shape: kind, ...fill, ...pen });
        if (washed) filled.push([Math.min(x, x + w), Math.min(y, y + h), Math.abs(w), Math.abs(h)]);
      } else if (shape === "circle") {
        const [cx, cy, r] = nums;
        f.box(part.key, { x: cx - Math.abs(r), y: cy - Math.abs(r), w: 2 * Math.abs(r), h: 2 * Math.abs(r), shape: "ellipse", ...fill, ...pen });
        if (washed) filled.push([cx - Math.abs(r), cy - Math.abs(r), 2 * Math.abs(r), 2 * Math.abs(r)]);
      } else if (shape === "line" || shape === "arrow") {
        const pts = [];
        for (let i = 0; i + 1 < nums.length; i += 2) pts.push([nums[i], nums[i + 1]]);
        if (flags.includes("closed")) pts.push(pts[0]);
        f.line(part.key, { pts, ...(flags.includes("curved") ? { curved: true } : {}), ...(shape === "arrow" ? { end: "arrow" } : {}), ...pen });
      } else if (shape === "text") {
        const [x, y, size] = nums;
        f.text(part.key, { x, y, text: words, size, font: "hand", ...(tone && !filled.some((box) => within(x, y, box)) ? { color: tone } : {}) });
      } else if (shape === "pic") {
        const [x, y, h] = nums;
        f.pic(part.key, { x, y, w: Math.abs(h), h: Math.abs(h), name: words });
      }
    }
  }
  // A part with nothing to draw holds a point where the drawing starts.
  const [x0, y0] = f.bounds() ?? [0, 0];
  for (const key of empty) f.place(key, { box: [x0, y0, 0, 0] });
  drawTitle(f, first);
  return f.finish({ plan: ctx.plan });
}
