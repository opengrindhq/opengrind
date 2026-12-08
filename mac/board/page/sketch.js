// The board's look on the reading page: a system network or a grid laid out by the board's own engine in the page room
// and drawn as one SVG, with no browser, so the page shows the same picture the board draws (docs/mac/modules/board.md,
// "The reading page"). A grid's words are in the board's plain faces, drawn as SVG text in the page's own fonts.
//
// The engine lays the figure out and the ink skin (engine/ink.js) turns it into Excalidraw element skeletons. This
// file draws those skeletons the way Excalidraw does: the same rough.js strokes from the same seeds, the same corner
// radii, arrowheads and text offsets (its scene/Shape.ts and renderElement), so a box wobbles on the page as it does
// on the board. Words are drawn as the sketch font's outlines (glyphs.json): a page may load no font. Dark mode is the
// board's own: the page puts Excalidraw's inverting filter on the SVG.
//
// Pure apart from rough.js: the same figure gives the same SVG, byte for byte.

import rough from "roughjs/bundled/rough.esm.js";

import { FONTS, ink } from "../src/engine/ink.js";
import { layout } from "../src/engine/layout/index.js";
import { resolve } from "../src/engine/resolve.js";
import { revealPlan } from "../src/engine/reveal.js";
import { statesOf } from "../src/engine/state.js";
import { plainPen, setPlainPen } from "../src/ink.js";
import GLYPHS from "./glyphs.json" with { type: "json" };

/** Excalifont's metrics as Excalidraw reads them (its FONT_METADATA), for where a line of words sits in its box. */
const FONT = { unitsPerEm: 1000, ascender: 886, descender: -374 };
/** Room kept round the ink, so a wobble or an arrowhead at the edge isn't cut. */
const MARGIN = 6;

const generator = rough.generator();
const n = (v) => Math.round(v * 100) / 100;
const esc = (s) => String(s).replace(/&/g, "&amp;").replace(/</g, "&lt;").replace(/>/g, "&gt;").replace(/"/g, "&quot;");
const transparent = (c) => !c || c === "transparent" || c === "none";

/**
 * Lays out a system network for the page and draws it.
 *
 * @param {object} figure a format-1 figure, its words already filled in
 * @param {{id: string, label: string}} options id: unique on the page, it prefixes the glyph ids; label: what a screen
 *   reader says
 * @returns {{svg?: string, width?: number, height?: number, problems: string[]}}
 */
export function sketch(figure, { id, label }) {
  const session = { room: "page", facts: null, values: { estimates: {} }, figures: [figure] };
  const resolvedList = [];
  for (const state of statesOf(figure, session)) {
    const r = resolve(figure, session, state);
    if (r.refuse) return { problems: [`the board can't draw it: ${r.refuse.code}${r.refuse.hint ? ` (${r.refuse.hint})` : ""}`] };
    resolvedList.push(r);
  }
  const laid = layout(resolvedList, { room: "page", plan: revealPlan(resolvedList[0]) });
  if (laid.refuse) return { problems: [`the board can't lay it out: ${laid.refuse.code}`] };
  const problems = [];
  // A grid is drawn in the board's plain look, its words in the board's own fonts; a network is drawn in the system look.
  if (figure.form === "network" && !laid.items.some((it) => it.sketch)) problems.push("the board draws it plain, not in the system look");
  // The page's caption names the figure; the board's own title over it would say it twice.
  const shown = laid.items.flatMap((it, i) => (it.part === "/title" ? [] : [i]));
  // A grid is in the plain pen, as a lesson draws it; the system look has its own colours.
  const was = plainPen();
  setPlainPen(figure.form === "grid" || was);
  let elements;
  try {
    elements = ink(laid, [], { origin: [0, 0], figure: figure.id, shown });
  } finally {
    setPlainPen(was);
  }
  return { ...draw(elements, { id, label }), problems };
}

/** The skeletons as one SVG, cropped to their ink. */
export function draw(elements, { id, label }) {
  const used = new Map();
  const missing = new Set();
  const body = elements.map((el) => element(el, used, missing)).join("");
  const [x0, y0, x1, y1] = bounds(elements);
  const width = Math.ceil(x1 - x0 + 2 * MARGIN);
  const height = Math.ceil(y1 - y0 + 2 * MARGIN);
  const defs = [...used].map(([cp, ref]) => `<path id="${ref}" d="${GLYPHS.glyphs[cp][1]}"/>`).join("");
  const svg =
    `<svg class="sd sketch" xmlns="http://www.w3.org/2000/svg" viewBox="${n(x0 - MARGIN)} ${n(y0 - MARGIN)} ${width} ${height}" ` +
    `style="max-width:${width}px" role="img" aria-label="${esc(label)}">` +
    `<defs>${defs}</defs>` +
    `<g stroke-linecap="round" stroke-linejoin="round">${body}</g></svg>`;
  return { svg, width, height, missing: [...missing] };

  function element(el, glyphs, lost) {
    if (el.type === "text") return text(el, glyphs, lost);
    const out = drawables(el)
      .flatMap((shape) => generator.toPaths(shape).map((p) => [p, shape.options.strokeLineDash]))
      .map(([p, dash]) => {
        const filled = !transparent(p.fill);
        const stroked = !transparent(p.stroke);
        if (!filled && !stroked) return "";
        // A dashed line's arrowheads are solid: getArrowheadShapes drops the dash from theirs.
        const dashes = stroked && dash ? ` stroke-dasharray="${dash.join(" ")}"` : "";
        return `<path d="${short(p.d)}" fill="${filled ? p.fill : "none"}" stroke="${stroked ? p.stroke : "none"}"${stroked ? ` stroke-width="${n(p.strokeWidth)}"` : ""}${dashes}/>`;
      })
      .join("");
    return `<g transform="translate(${n(el.x)} ${n(el.y)})">${out}</g>`;
  }

  function text(el, glyphs, lost) {
    const lineHeightPx = el.fontSize * el.lineHeight;
    const em = el.fontSize / FONT.unitsPerEm;
    const gap = (lineHeightPx - em * FONT.ascender + em * FONT.descender) / 2;
    const offset = em * FONT.ascender + gap;
    if (el.fontFamily !== FONTS.sketch) return plainText(el, lineHeightPx, offset);
    const scale = el.fontSize / GLYPHS.unitsPerEm;
    const lines = String(el.text).split("\n");
    const out = lines.map((line, i) => {
      const chars = [...line];
      const advance = (ch) => GLYPHS.glyphs[ch.codePointAt(0)]?.[0] ?? 0;
      const lineWidth = chars.reduce((w, ch) => w + advance(ch) * scale, 0);
      let x = el.textAlign === "center" ? el.x + (el.width - lineWidth) / 2 : el.textAlign === "right" ? el.x + el.width - lineWidth : el.x;
      const y = el.y + i * lineHeightPx + offset;
      const uses = [];
      for (const ch of chars) {
        const cp = ch.codePointAt(0);
        const glyph = GLYPHS.glyphs[cp];
        if (!glyph) lost.add(ch);
        else if (glyph[1]) {
          if (!glyphs.has(cp)) glyphs.set(cp, `${id}-g${cp.toString(36)}`);
          uses.push(`<use href="#${glyphs.get(cp)}" x="${n(x / scale)}"/>`);
        }
        x += (glyph?.[0] ?? 0) * scale;
      }
      // Outlines are in font units, y up: one scale for the line, flipped, at its baseline.
      return uses.length ? `<g transform="translate(0 ${n(y)}) scale(${n4(scale)} ${n4(-scale)})">${uses.join("")}</g>` : "";
    });
    return `<g fill="${el.strokeColor}">${out.join("")}</g>`;
  }
}

/**
 * Words in the board's plain fonts (a grid's cells and headings), as SVG text in the page's own faces: the page loads no font,
 * and these are the system's look-alikes of the board's Nunito and Cascadia. The board measured them, so a line is placed as
 * Excalidraw places it, by its alignment in its box.
 */
function plainText(el, lineHeightPx, offset) {
  const face = el.fontFamily === FONTS.mono ? PAGE_FACES.mono : PAGE_FACES.hand;
  const anchor = el.textAlign === "center" ? "middle" : el.textAlign === "right" ? "end" : "start";
  const x = el.textAlign === "center" ? el.x + el.width / 2 : el.textAlign === "right" ? el.x + el.width : el.x;
  const lines = String(el.text).split("\n").map((line, i) =>
    line ? `<text x="${n(x)}" y="${n(el.y + i * lineHeightPx + offset)}">${esc(line)}</text>` : "");
  return `<g fill="${el.strokeColor}" font-family="${face}" font-size="${n(el.fontSize)}" text-anchor="${anchor}">${lines.join("")}</g>`;
}

/** The page's faces for the board's plain fonts. */
const PAGE_FACES = Object.freeze({
  hand: "Nunito, ui-rounded, -apple-system, 'Segoe UI', system-ui, sans-serif",
  mono: "'Cascadia Code', ui-monospace, SFMono-Regular, Menlo, Consolas, monospace",
});

const n4 = (v) => Math.round(v * 10000) / 10000;
/** rough.js writes every coordinate to 16 places; a tenth of a pixel is past what anyone sees. */
const short = (d) => d.replace(/-?\d+\.\d+(?:e-?\d+)?/g, (v) => String(Math.round(Number(v) * 10) / 10));

// Excalidraw's shapes (scene/Shape.ts), from an element's own box.

function adjustRoughness(el) {
  const maxSize = Math.max(el.width, el.height);
  const minSize = Math.min(el.width, el.height);
  const linear = el.type === "arrow" || el.type === "line";
  const roundable = el.type === "rectangle" || el.type === "diamond" || linear;
  if ((minSize >= 20 && maxSize >= 50) || (minSize >= 15 && !!el.roundness && roundable) || (linear && maxSize >= 50)) return el.roughness;
  return Math.min(el.roughness / (maxSize < 10 ? 3 : 2), 2.5);
}

function roughOptions(el, continuousPath = false) {
  const strokeStyle = el.strokeStyle ?? "solid";
  const options = {
    seed: el.seed ?? 1,
    strokeLineDash: strokeStyle === "dashed" ? [8, 8 + el.strokeWidth] : strokeStyle === "dotted" ? [1.5, 6 + el.strokeWidth] : undefined,
    disableMultiStroke: strokeStyle !== "solid",
    strokeWidth: strokeStyle !== "solid" ? el.strokeWidth + 0.5 : el.strokeWidth,
    fillWeight: el.strokeWidth / 2,
    hachureGap: el.strokeWidth * 4,
    roughness: adjustRoughness(el),
    stroke: el.strokeColor,
    preserveVertices: continuousPath || el.roughness < 2,
  };
  if (el.type === "rectangle" || el.type === "diamond" || el.type === "ellipse") {
    options.fillStyle = el.fillStyle ?? "solid";
    options.fill = transparent(el.backgroundColor) ? undefined : el.backgroundColor;
    if (el.type === "ellipse") options.curveFitting = 1;
  } else if (el.type === "line" && loop(el.points)) {
    options.fillStyle = el.fillStyle ?? "solid";
    options.fill = transparent(el.backgroundColor) ? undefined : el.backgroundColor;
  }
  return options;
}

const loop = (points) => points.length >= 3 && Math.hypot(points[0][0] - points.at(-1)[0], points[0][1] - points.at(-1)[1]) <= 8;

function cornerRadius(x, el) {
  if (el.roundness?.type === 1 || el.roundness?.type === 2) return x * 0.25;
  if (el.roundness?.type === 3) {
    const fixed = el.roundness.value ?? 32;
    return x <= fixed / 0.25 ? x * 0.25 : fixed;
  }
  return 0;
}

function drawables(el) {
  const w = el.width;
  const h = el.height;
  switch (el.type) {
    case "rectangle": {
      if (!el.roundness) return [generator.rectangle(0, 0, w, h, roughOptions(el))];
      const r = cornerRadius(Math.min(w, h), el);
      return [generator.path(`M ${r} 0 L ${w - r} 0 Q ${w} 0, ${w} ${r} L ${w} ${h - r} Q ${w} ${h}, ${w - r} ${h} L ${r} ${h} Q 0 ${h}, 0 ${h - r} L 0 ${r} Q 0 0, ${r} 0`, roughOptions(el, true))];
    }
    case "diamond": {
      const pts = [[w / 2, 0], [w, h / 2], [w / 2, h], [0, h / 2]];
      return [generator.polygon(pts, roughOptions(el))];
    }
    case "ellipse":
      return [generator.ellipse(w / 2, h / 2, w, h, roughOptions(el))];
    case "line":
    case "arrow": {
      const options = roughOptions(el);
      const points = el.points.length ? el.points : [[0, 0]];
      const shape = [el.roundness ? generator.curve(points, options) : options.fill ? generator.polygon(points, options) : generator.linearPath(points, options)];
      if (el.type === "arrow") {
        if (el.startArrowhead) shape.push(...arrowhead(el, shape, "start", el.startArrowhead, { ...options }));
        if (el.endArrowhead) shape.push(...arrowhead(el, shape, "end", el.endArrowhead, { ...options }));
      }
      return shape;
    }
    default:
      throw new Error(`sketch: an element of type ${el.type}`);
  }
}

const SIZE = { arrow: 25, diamond: 12, diamond_outline: 12, crowfoot_many: 20, crowfoot_one: 20 };
const ANGLE = { bar: 90, arrow: 20 };

function rotate([x, y], [cx, cy], angle) {
  const c = Math.cos(angle);
  const s = Math.sin(angle);
  return [(x - cx) * c - (y - cy) * s + cx, (x - cx) * s + (y - cy) * c + cy];
}

/** getArrowheadPoints and getArrowheadShapes: the head's direction from the drawn curve's last stretch, as Excalidraw. */
function arrowhead(el, shape, position, kind, options) {
  const ops = shape[0].sets[0].ops;
  if (ops.length < 2) return [];
  const index = position === "start" ? 1 : ops.length - 1;
  const data = ops[index].data;
  const p3 = [data[4], data[5]];
  const p2 = [data[2], data[3]];
  const p1 = [data[0], data[1]];
  const prev = ops[index - 1];
  const p0 = prev.op === "move" ? [prev.data[0], prev.data[1]] : prev.op === "bcurveTo" ? [prev.data[4], prev.data[5]] : [0, 0];
  const at = (t, k) => (1 - t) ** 3 * p3[k] + 3 * t * (1 - t) ** 2 * p2[k] + 3 * t ** 2 * (1 - t) * p1[k] + p0[k] * t ** 3;
  const [x2, y2] = position === "start" ? p0 : p3;
  const [x1, y1] = [at(0.3, 0), at(0.3, 1)];
  const distance = Math.hypot(x2 - x1, y2 - y1);
  const nx = (x2 - x1) / distance;
  const ny = (y2 - y1) / distance;
  const pts = el.points;
  const [cx, cy] = position === "end" ? pts.at(-1) : pts[0];
  const [px, py] = pts.length > 1 ? (position === "end" ? pts.at(-2) : pts[1]) : [0, 0];
  const length = Math.hypot(cx - px, cy - py);
  const minSize = Math.min(SIZE[kind] ?? 15, length * (kind.startsWith("diamond") ? 0.25 : 0.5));
  const xs = x2 - nx * minSize;
  const ys = y2 - ny * minSize;
  const angle = ((ANGLE[kind] ?? 25) * Math.PI) / 180;
  delete options.strokeLineDash;
  if (kind === "circle" || kind === "circle_outline" || kind === "dot") {
    const diameter = Math.hypot(ys - y2, xs - x2) + el.strokeWidth - 2;
    return [generator.circle(x2, y2, diameter, { ...options, fill: kind === "circle_outline" ? "#ffffff" : el.strokeColor, fillStyle: "solid", roughness: Math.min(0.5, options.roughness || 0) })];
  }
  const [x3, y3] = rotate([xs, ys], [x2, y2], -angle);
  const [x4, y4] = rotate([xs, ys], [x2, y2], angle);
  if (kind === "triangle" || kind === "triangle_outline") {
    return [generator.polygon([[x2, y2], [x3, y3], [x4, y4], [x2, y2]], { ...options, fill: kind === "triangle_outline" ? "#ffffff" : el.strokeColor, fillStyle: "solid", roughness: Math.min(1, options.roughness || 0) })];
  }
  options.roughness = Math.min(1, options.roughness || 0);
  return [generator.line(x3, y3, x2, y2, options), generator.line(x4, y4, x2, y2, options)];
}

/** The box round every element's points, text and shapes alike. */
function bounds(elements) {
  let x0 = Infinity;
  let y0 = Infinity;
  let x1 = -Infinity;
  let y1 = -Infinity;
  const take = (x, y) => {
    x0 = Math.min(x0, x);
    y0 = Math.min(y0, y);
    x1 = Math.max(x1, x);
    y1 = Math.max(y1, y);
  };
  for (const el of elements) {
    if (el.points) for (const [x, y] of el.points) take(el.x + x, el.y + y);
    else {
      take(el.x, el.y);
      take(el.x + el.width, el.y + el.height);
    }
  }
  return [x0, y0, x1, y1];
}

