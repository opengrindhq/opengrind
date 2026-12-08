// Lays out a row of pictures from the library.
//
// Each item is a picture of one size with its label under it, wrapped, in a column as wide as the
// wider of the two. Labels wrap narrower when the room's width can't hold every column at full width. Columns stand side by side in the order written. A name the library doesn't
// have is still laid out as a picture: the skin draws a plain box with the label in its place.

import { figure as FIGURE } from "../formats.js";
import { frame } from "./frame.js";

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

/**
 * @param {object[]} resolvedList one Resolved per state (one in this build)
 * @param {{room: string, measure: object, style: object, plan: object[], layFor: Function}} ctx
 * @returns {object} a Laid (contracts/laid.schema.json), or {refuse: {code, at, hint}}
 */
export function lay(resolvedList, ctx) {
  const first = resolvedList[0];
  const f = frame(first, ctx);
  const { style, measure } = f;
  const words = { font: "hand", size: style.sizes.label };
  const lineH = measure.text("", words).h;
  const [pw, ph] = style.min.item;
  const texts = {};
  const items = first.parts.filter((p) => p.kind === "item");
  const roomWidth = FIGURE.limits.list.find((l) => l.id === "width")?.[ctx.room];
  const share = roomWidth ? (roomWidth - 2 * style.markRoom - (items.length - 1) * style.gap.item) / items.length : Infinity;
  const max = Math.min(style.wrap.label, Math.max(pw, share));
  let x = 0;
  for (const part of items) {
    const states = resolvedList.map((r) => pointer(r.figure, part.path) ?? {});
    const item = states[0];
    const blocks = states.map((s) => (s.label ? measure.wrap(s.label, { ...words, max }) : []));
    const tw = Math.max(0, ...blocks.flat().map((l) => measure.text(l, words).w));
    const rows = Math.max(...blocks.map((b) => b.length));
    const w = Math.max(pw, tw);
    const mid = x + w / 2;
    if (part.absent) {
      f.place(part.key, { box: [x, 0, w, ph + (rows ? style.gap.label + rows * lineH : 0)] });
    } else {
      f.pic(part.key, { x: mid - pw / 2, y: 0, w: pw, h: ph, name: item.name ?? "" });
      const single = blocks.every((b) => b.length <= 1);
      blocks[0].forEach((line, k) => {
        const lw = single ? tw : measure.text(line, words).w;
        const i = f.text(part.key, { x: mid - lw / 2, y: ph + style.gap.label + k * lineH, w: lw, h: lineH, text: line, ...words, align: "center" });
        if (single && resolvedList.length > 1) texts[i] = states.map((s) => s.label ?? "");
      });
    }
    x += w + style.gap.item;
  }
  drawTitle(f, first);
  return f.finish({ plan: ctx.plan, ...(resolvedList.length > 1 && Object.keys(texts).length ? { texts } : {}) });
}
