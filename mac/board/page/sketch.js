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
import { placeMarks } from "../src/engine/layout/marks.js";
import { joinDrawnMark } from "../src/engine/resolve.js";
import { revealPlan } from "../src/engine/reveal.js";
import { isStaged, laidStaged, stagedResolve, wordsAt } from "../src/engine/stages.js";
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
 * Lays out a figure for the page and draws it.
 *
 * A figure with stages (reveal groups) is drawn once for each and the drawings merged: an element shown at some stages only is
 * wrapped in <g data-in="i" data-out="j">, shown at stage s when i <= s < j (no data-out: to the end), with the stages' group
 * ids in the svg's data-stages. An element the last stage doesn't show has opacity 0, so a page with no stepper shows the
 * last stage. With at, only that stage is drawn, in the whole figure's frame, so every stage has the same size.
 *
 * @param {object} figure a format-1 figure, its words already filled in
 * @param {{id: string, label: string, at?: string, wide?: boolean}} options id: unique on the page, it prefixes the glyph ids; label: what a
 *   screen reader says; at: a reveal group's id, to draw the figure as it stands there; wide: the page has no map beside the figure, so it keeps the
 *   way it reads best when that is wider than the text's column
 * @returns {{svg?: string, width?: number, height?: number, stages?: string[], problems: string[]}}
 */
export function sketch(figure, { id, label, at, values, figures = [], wide = false, facts = null }) {
  return drawLaid(lay(figure, { values, figures, wide, facts }), { id, label, at });
}

/**
 * The slow half of `sketch`: the figure laid out and inked at every stage. It doesn't depend on `at`, so a caller that draws one
 * figure at each of its stages lays it out once and calls drawLaid for each (page/serve.mjs).
 */
export function lay(figure, { values, figures = [], wide = false, facts = null } = {}) {
  // values: the question's estimates by id, and their words as the page writes them (estimateTexts); figures: the question's
  // other figures, which a part's of names (a sequence's actor that is a node of the system); facts: a coding question's sheet
  // facts, whose example in. and out read.
  const session = { room: "page", facts, values: values ?? { estimates: {} }, figures: [figure, ...figures] };
  const staged = stagedResolve(figure, session);
  if (staged.refuse) return { problems: [`the board can't draw it: ${staged.refuse.code}${staged.refuse.hint ? ` (${staged.refuse.hint})` : ""}`] };
  const { list, stateOf, leaves } = staged;
  const first = list[0];
  const laid = laidStaged(staged, layout, { room: "page", wide, plan: revealPlan(first), leaves });
  if (laid.refuse) return { problems: [`the board can't lay it out: ${laid.refuse.code}`] };
  // A part's words that have no line at some stage would vanish there with nothing said. A chart is left out: its texts are
  // its axis' marks as well, and those change in number when a stage moves its scale.
  const problems = (figure.form === "chart" ? [] : (laid.lost ?? [])).map(({ state, part, text }) => `at ${first.groups[stateOf.indexOf(state)]?.id} the picture leaves out "${text}" of ${part}: say it in about as many words at every stage`);
  // A system network is drawn in the system look, unless it asks for the clean one.
  if (figure.form === "network" && figure.look !== "clean" && !laid.items.some((it) => it.sketch)) problems.push("the board draws it plain, not in the system look");
  const groups = first.groups;
  const byKey = new Map(first.parts.map((p) => [p.key, p]));
  const inOf = (key) => byKey.get(key)?.group ?? 0;
  const outOf = (key) => leaves.get(key) ?? Infinity;
  // The figure's stored marks, placed once over the whole figure: a figure written in stages (or in a look) shows them, each from
  // its own group and the groups of what it marks, until what it marks leaves.
  const marked = (isStaged(figure) || figure.look) && first.marks.length;
  // A scene's join arrows are marks too, but the scene's layout draws them, so they are not placed again (as the board).
  const joinDrawn = joinDrawnMark(first);
  // Each member of a scene names its own marks, so two members may both have a "span": each is kept apart here, or the
  // later one's stages would be taken for both.
  const listed = marked ? first.marks.filter((m) => !m.hidden && !joinDrawn(m)) : [];
  const twice = new Set(listed.map((m) => m.id).filter((id, i, ids) => ids.indexOf(id) !== i));
  const placing = listed.map((m, i) => ({ ...m, id: twice.has(m.id) ? `${m.id}@${i}` : m.id, written: m.at, hidden: false, group: m.group }));
  const placed = placing.length ? placeMarks(laid, placing, { room: "page", resolved: first }) : { items: [] };
  const markSpan = new Map(
    placing.map((m) => {
      const keys = [...m.targets.flat(), ...(m.to ?? [])];
      return [`mark:${m.id}`, [Math.max(m.group ?? 0, ...keys.map(inOf)), Math.min(Infinity, ...keys.map(outOf))]];
    }),
  );
  const spanOf = (part) => markSpan.get(part) ?? [inOf(part), outOf(part)];
  const stages = groups.map((_, s) => s);
  // A grid, a row, a chart and every other plain form are in the plain pen, as a lesson draws them, and so are tables drawn by
  // hand; the system look has its own colours.
  const was = plainPen();
  const handTables = figure.look === "sketch" && figure.network?.style === "tables";
  setPlainPen(figure.form !== "network" || handTables || was);
  const drawn = [];
  try {
    for (const s of stages) {
      const now = wordsAt(laid, stateOf[s]);
      const shown = now.items.flatMap((it, i) => {
        if (it.part === "/title") return [];
        const [a, b] = spanOf(it.part);
        return a <= s && s < b ? [i] : [];
      });
      const marks = (placed.items ?? []).filter((it) => {
        const [a, b] = spanOf(it.part);
        return a <= s && s < b;
      });
      drawn.push(ink(now, marks, { origin: [0, 0], figure: figure.id, shown }));
    }
  } finally {
    setPlainPen(was);
  }
  // say.stages: each stage's sentence under the picture, read with the values given at that stage (figure.json steps.say).
  const said = groups.map((g, s) => list[stateOf[s]]?.saidStages?.[g.id] ?? "");
  const unknown = Object.keys(figure.say?.stages ?? {}).filter((id) => !groups.some((g) => g.id === id));
  if (unknown.length) problems.push(`say names no reveal group ${unknown.join(", ")}`);
  return { drawn: withSaid(drawn, said), ids: groups.map((g) => g.id), problems };
}

/** What `lay` gave as one SVG: the whole figure, or with `at` one stage of it. It changes nothing it is given. */
export function drawLaid({ drawn, ids, problems }, { id, label, at }) {
  if (!drawn) return { problems: [...problems] };
  const only = at === undefined ? null : ids.indexOf(at);
  if (only === -1) return { problems: [`the figure has no reveal group ${at}`] };
  return { ...draw(drawn, { id, label, only, ids }), problems: [...problems], stages: [...ids] };
}

/**
 * The skeletons of each stage as one SVG, cropped to the ink of every stage. An element drawn the same at several stages is one
 * element; one drawn at only some carries the stages it is shown at (sketch, above).
 */
export function draw(stages, { id, label, only = null, ids = [] }) {
  if (stages.length && !Array.isArray(stages[0])) stages = [stages];
  const used = new Map();
  const missing = new Set();
  const all = stages.flat();
  const [x0, y0, x1, y1] = bounds(all);
  const width = Math.ceil(x1 - x0 + 2 * MARGIN);
  const height = Math.ceil(y1 - y0 + 2 * MARGIN);
  // Each element's drawing, and the stages it is in, in the order first met: a later stage's new element after what it joins.
  // Every stage keeps its own drawing order: an element an earlier stage put before what this stage draws under it (a word
  // that stage drew before a tint this one adds, a tint drawn before a row that came in later) gets a second copy, shown
  // from this stage, so a tint never covers the words it sits under.
  const seen = new Map();
  const order = [];
  stages.forEach((els, s) => {
    if (only !== null && s !== only) return;
    let after = -1;
    for (const el of els) {
      const out = element(el, used, missing);
      if (!out) continue;
      const copies = seen.get(out) ?? [];
      const box = boxOf(el);
      // A copy drawn before something this stage has already drawn over the same spot would end up under it.
      const under = (c) => order.slice(order.indexOf(c) + 1, after + 1).some((o) => o.in.at(-1) === s && meetsBox(o.box, box));
      let at = copies.find((c) => c.in.at(-1) !== s && !under(c));
      if (!at) {
        at = { out, in: [], box };
        copies.push(at);
        seen.set(out, copies);
        order.splice(after + 1, 0, at);
      }
      at.in.push(s);
      after = Math.max(after, order.indexOf(at));
    }
  });
  const last = stages.length - 1;
  const staged = only === null && stages.length > 1;
  const body = order
    .flatMap(({ out, in: at }) => {
      if (!staged || at.length === stages.length) return [out];
      // Shown at runs of stages: one copy for each run.
      const runs = [];
      for (const s of at) {
        if (runs.length && runs.at(-1)[1] === s) runs.at(-1)[1] = s + 1;
        else runs.push([s, s + 1]);
      }
      return runs.map(([a, b]) => `<g data-in="${a}"${b <= last ? ` data-out="${b}" opacity="0"` : ""}>${out}</g>`);
    })
    .join("");
  const defs = [...used].map(([cp, ref]) => `<path id="${ref}" d="${GLYPHS.glyphs[cp][1]}"/>`).join("");
  const stagesAttr = staged ? ` data-stages="${ids.map(esc).join(" ")}"` : "";
  const svg =
    `<svg class="sd sketch" xmlns="http://www.w3.org/2000/svg" viewBox="${n(x0 - MARGIN)} ${n(y0 - MARGIN)} ${width} ${height}" ` +
    `style="max-width:${width}px" role="img" aria-label="${esc(label)}"${stagesAttr}>` +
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

function boxOf(el) {
  const xs = [0, el.width ?? 0, ...(el.points ?? []).map((p) => p[0])];
  const ys = [0, el.height ?? 0, ...(el.points ?? []).map((p) => p[1])];
  return [el.x + Math.min(...xs), el.y + Math.min(...ys), el.x + Math.max(...xs), el.y + Math.max(...ys)];
}

const meetsBox = (a, b) => a[0] <= b[2] && b[0] <= a[2] && a[1] <= b[3] && b[1] <= a[3];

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
  if (kind === "diamond" || kind === "diamond_outline") {
    // Twice as long as it is wide at its middle, its tip on the box: what a class owns or holds, marked at the owner.
    const tail = [x2 - nx * minSize * 2, y2 - ny * minSize * 2];
    return [generator.polygon([[x2, y2], [x3, y3], tail, [x4, y4], [x2, y2]], { ...options, fill: kind === "diamond_outline" ? "#ffffff" : el.strokeColor, fillStyle: "solid", roughness: Math.min(1, options.roughness || 0) })];
  }
  options.roughness = Math.min(1, options.roughness || 0);
  return [generator.line(x3, y3, x2, y2, options), generator.line(x4, y4, x2, y2, options)];
}

/** The box round every element's points, text and shapes alike. */
/** How big a step's sentence is written under a run's picture (figure.json steps.say). */
const SAID_SIZE = 17;
/** The narrowest a step's sentence wraps at, so a small picture's sentence doesn't run to a column of words. */
const SAID_MIN = 420;

/**
 * Each stage with its sentence written under the ink of every stage, left edges level, in the font of the picture's words
 * (figure.json steps.say). A stage with no sentence is left as it is; every sentence starts at the same line, so none
 * moves the picture.
 */
export function withSaid(stages, said) {
  if (!said.some(Boolean)) return stages;
  const [x0, , x1, y1] = bounds(stages.flat());
  const words = stages.flat().find((el) => el.type === "text");
  const family = words?.fontFamily ?? FONTS.sketch;
  const color = words?.strokeColor ?? "#1e1e1e";
  const scale = SAID_SIZE / GLYPHS.unitsPerEm;
  const advance = (ch) => (family === FONTS.sketch ? (GLYPHS.glyphs[ch.codePointAt(0)]?.[0] ?? 0) * scale : SAID_SIZE * 0.55);
  const widthOf = (text) => [...text].reduce((w, ch) => w + advance(ch), 0);
  const room = Math.max(x1 - x0, SAID_MIN);
  const lineHeight = 1.35;
  return stages.map((els, k) => {
    const text = said[k];
    if (!text) return els;
    const lines = [];
    for (const word of text.split(/\s+/)) {
      const last = lines.at(-1);
      if (last !== undefined && widthOf(`${last} ${word}`) <= room) lines[lines.length - 1] = `${last} ${word}`;
      else lines.push(word);
    }
    const height = lines.length * SAID_SIZE * lineHeight;
    return [
      ...els,
      { type: "text", x: x0, y: y1 + 18, width: room, height, text: lines.join("\n"), originalText: lines.join("\n"), fontSize: SAID_SIZE, fontFamily: family, lineHeight, textAlign: "left", verticalAlign: "top", autoResize: false, strokeColor: color, roughness: 0, opacity: 100 },
    ];
  });
}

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

