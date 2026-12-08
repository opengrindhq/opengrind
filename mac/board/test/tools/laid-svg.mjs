// A test-only skin: draws a Laid and its marks' items as plain SVG, for people to look at.
//
// It walks the same seam as the ink skin: everything it knows is in the Laid. Colours
// here are a reviewer's, not the board's. Text is drawn in a generic face at the Laid's size and
// box, so a text that overflows its box shows as overflowing.
//
//   node test/tools/laid-svg.mjs --out DIR [--room R] [--resolved DIR]... [--laid DIR]...
//
// lays out every resolved figure in each --resolved folder (default: the engine's resolved
// fixtures, and the conformance set's resolve/ cases when they are there), places its marks, and
// writes one SVG per figure and a contact sheet, index.svg. --laid draws Laid files as they are.

import { mkdirSync, readFileSync, readdirSync, writeFileSync, existsSync } from "node:fs";
import path from "node:path";
import { fileURLToPath } from "node:url";

const COLOURS = {
  ink: "#1f2328",
  muted: "#6e7781",
  wash: "#f3f0e8",
  good: "#2da44e",
  bad: "#cf222e",
  accent: "#0969da",
  c1: "#d4a72c",
  c2: "#8250df",
  c3: "#1b7c83",
  c4: "#bf3989",
  c5: "#953800",
  c6: "#57606a",
};
// The system look's words: their colours as the board's ink skin gives them (engine/ink.js TONES), each its fill.
const SYSTEM = { pen: "#2c2a33", grey: "#86818f", paper: "#ffffff", none: "none", entry: "#efece6", "entry-deep": "#dcd7cd", compute: "#e4e8f6", "compute-deep": "#cdd4ec", data: "#d9ede0", "data-deep": "#b7d9c3", "data-lit": "#eff8f2", stream: "#f8e8d2", "stream-deep": "#ebcfa6", "stream-lit": "#fdf8ef", pointed: "#fff3bf" };
Object.assign(COLOURS, SYSTEM);
const FACES = { hand: "cursive, sans-serif", mono: "monospace", sketch: "cursive, sans-serif" };

const esc = (s) => String(s).replace(/&/g, "&amp;").replace(/</g, "&lt;").replace(/>/g, "&gt;").replace(/"/g, "&quot;");
const colour = (word) => COLOURS[word] ?? COLOURS.ink;
const n = (v) => Math.round(v * 100) / 100;

/** A smooth path through points, for a curved line. */
function smooth(pts) {
  if (pts.length < 3) return `M${pts.map((p) => p.map(n).join(" ")).join(" L")}`;
  let d = `M${n(pts[0][0])} ${n(pts[0][1])}`;
  for (let i = 0; i < pts.length - 1; i += 1) {
    const p0 = pts[i - 1] ?? pts[i];
    const p1 = pts[i];
    const p2 = pts[i + 1];
    const p3 = pts[i + 2] ?? p2;
    const c1 = [p1[0] + (p2[0] - p0[0]) / 6, p1[1] + (p2[1] - p0[1]) / 6];
    const c2 = [p2[0] - (p3[0] - p1[0]) / 6, p2[1] - (p3[1] - p1[1]) / 6];
    d += ` C${n(c1[0])} ${n(c1[1])} ${n(c2[0])} ${n(c2[1])} ${n(p2[0])} ${n(p2[1])}`;
  }
  return d;
}

/** An arrowhead at `tip`, coming from `from`. */
function head(word, tip, from, stroke) {
  if (!word) return "";
  const a = Math.atan2(tip[1] - from[1], tip[0] - from[0]);
  const at = (r, da) => [tip[0] - r * Math.cos(a + da), tip[1] - r * Math.sin(a + da)];
  const [l, r] = [at(10, 0.45), at(10, -0.45)];
  const hollow = word.startsWith("hollow");
  return `<path d="M${n(l[0])} ${n(l[1])} L${n(tip[0])} ${n(tip[1])} L${n(r[0])} ${n(r[1])}${word === "arrow" ? "" : " Z"}" fill="${word === "arrow" || hollow ? "none" : stroke}" stroke="${stroke}" stroke-width="1.5"/>`;
}

/** One item as SVG. */
export function itemSvg(item) {
  const stroke = colour(item.stroke);
  const dash = item.dash === "dashed" ? ' stroke-dasharray="6 4"' : item.dash === "dotted" ? ' stroke-dasharray="2 3"' : "";
  if (item.t === "box") {
    const fill = item.fill ? colour(item.fill) : "none";
    const opacity = item.role === "mark" ? ' fill-opacity="0.18" stroke-opacity="0.6"' : item.fill && item.fill !== "wash" && !(item.fill in SYSTEM) ? ' fill-opacity="0.25"' : "";
    const { x, y, w, h } = item;
    switch (item.shape) {
      case "round":
        return `<rect x="${n(x)}" y="${n(y)}" width="${n(w)}" height="${n(h)}" rx="${item.radius ?? Math.min(10, Math.min(w, h) / 4)}" fill="${fill}" stroke="${stroke}"${opacity}${dash}/>`;
      case "ellipse":
        return `<ellipse cx="${n(x + w / 2)}" cy="${n(y + h / 2)}" rx="${n(w / 2)}" ry="${n(h / 2)}" fill="${fill}" stroke="${stroke}"${opacity}${dash}/>`;
      case "diamond":
        return `<path d="M${n(x + w / 2)} ${n(y)} L${n(x + w)} ${n(y + h / 2)} L${n(x + w / 2)} ${n(y + h)} L${n(x)} ${n(y + h / 2)} Z" fill="${fill}" stroke="${stroke}"${opacity}${dash}/>`;
      case "double":
        return `<rect x="${n(x)}" y="${n(y)}" width="${n(w)}" height="${n(h)}" fill="${fill}" stroke="${stroke}"${opacity}${dash}/><rect x="${n(x + 3)}" y="${n(y + 3)}" width="${n(w - 6)}" height="${n(h - 6)}" fill="none" stroke="${stroke}"/>`;
      default:
        return `<rect x="${n(x)}" y="${n(y)}" width="${n(w)}" height="${n(h)}" fill="${fill}" stroke="${stroke}"${opacity}${dash}/>`;
    }
  }
  if (item.t === "line") {
    const d = item.curved ? smooth(item.pts) : `M${item.pts.map((p) => p.map(n).join(" ")).join(" L")}`;
    const last = item.pts.length - 1;
    return `<path d="${d}" fill="${item.fill ? colour(item.fill) : "none"}" stroke="${stroke}" stroke-width="1.5"${dash}/>${head(item.end, item.pts[last], item.pts[last - 1], stroke)}${head(item.start, item.pts[0], item.pts[1], stroke)}`;
  }
  if (item.t === "text") {
    const anchor = { start: "start", center: "middle", end: "end" }[item.align];
    const x = item.align === "start" ? item.x : item.align === "center" ? item.x + item.w / 2 : item.x + item.w;
    const baseline = item.y + item.h * 0.75;
    return `<text x="${n(x)}" y="${n(baseline)}" font-family="${FACES[item.font]}" font-size="${item.size}" text-anchor="${anchor}" fill="${colour(item.color)}">${esc(item.text)}</text>`;
  }
  if (item.t === "pic") {
    return `<g><rect x="${n(item.x)}" y="${n(item.y)}" width="${n(item.w)}" height="${n(item.h)}" fill="none" stroke="${COLOURS.muted}" stroke-dasharray="3 3"/><text x="${n(item.x + item.w / 2)}" y="${n(item.y + item.h / 2)}" font-size="11" text-anchor="middle" fill="${COLOURS.muted}">${esc(item.name)}</text></g>`;
  }
  throw new Error(`laid-svg: item type ${item.t}`);
}

/**
 * A Laid and its marks as one SVG group, its origin at x, y. With outline, the band kept for marks
 * and the figure's own box are drawn faintly.
 */
export function laidGroup(laid, markItems = [], { x = 0, y = 0, outline = true } = {}) {
  const tints = markItems.filter((i) => i.t === "box");
  const rest = markItems.filter((i) => i.t !== "box");
  const parts = [];
  if (outline) {
    parts.push(`<rect x="0" y="0" width="${n(laid.width)}" height="${n(laid.height)}" fill="none" stroke="#d0d7de" stroke-dasharray="2 4"/>`);
    parts.push(`<rect x="${n(laid.inner[0])}" y="${n(laid.inner[1])}" width="${n(laid.inner[2])}" height="${n(laid.inner[3])}" fill="none" stroke="#eaeef2"/>`);
  }
  for (const item of tints) parts.push(itemSvg(item));
  for (const item of laid.items) parts.push(itemSvg(item));
  for (const item of rest) parts.push(itemSvg(item));
  return `<g transform="translate(${n(x)} ${n(y)})">${parts.join("")}</g>`;
}

/** One figure as a standalone SVG document. */
export function svgOf(laid, markItems = [], options = {}) {
  return `<svg xmlns="http://www.w3.org/2000/svg" width="${Math.ceil(laid.width)}" height="${Math.ceil(laid.height)}" viewBox="0 0 ${Math.ceil(laid.width)} ${Math.ceil(laid.height)}"><rect width="100%" height="100%" fill="white"/>${laidGroup(laid, markItems, options)}</svg>\n`;
}

/** Several figures on one sheet, in rows, each under its caption. */
export function contactSheet(entries, { width = 1600, gap = 24 } = {}) {
  const groups = [];
  let x = gap;
  let y = gap;
  let rowH = 0;
  for (const { caption, laid, markItems } of entries) {
    const w = laid.width;
    const h = laid.height + 18;
    if (x > gap && x + w > width) {
      x = gap;
      y += rowH + gap;
      rowH = 0;
    }
    groups.push(`<text x="${n(x)}" y="${n(y + 12)}" font-family="sans-serif" font-size="12" fill="${COLOURS.muted}">${esc(caption)}</text>`);
    groups.push(laidGroup(laid, markItems, { x, y: y + 18 }));
    x += w + gap;
    rowH = Math.max(rowH, h);
  }
  const height = y + rowH + gap;
  return `<svg xmlns="http://www.w3.org/2000/svg" width="${width}" height="${Math.ceil(height)}" viewBox="0 0 ${width} ${Math.ceil(height)}"><rect width="100%" height="100%" fill="white"/>${groups.join("")}</svg>\n`;
}

/** One reveal step per group, a step per part in a group with each: what revealPlan gives. */
export function simplePlan(resolved) {
  const steps = [];
  resolved.groups.forEach((group, g) => {
    const own = resolved.parts.filter((p) => p.group === g);
    if (!own.length) return;
    if (!group.each) return void steps.push({ group: group.id, keys: own.map((p) => p.key) });
    const inGroup = new Set(own.map((p) => p.key));
    const below = (key) => own.filter((p) => p.parent === key).flatMap((p) => [p.key, ...below(p.key)]);
    for (const p of own) {
      if (p.parent && inGroup.has(p.parent)) continue;
      steps.push({ group: group.id, part: p.key, keys: [p.key, ...below(p.key)] });
    }
  });
  return steps;
}

async function main(argv) {
  const here = path.dirname(fileURLToPath(import.meta.url));
  const board = path.resolve(here, "../..");
  const { layout } = await import(path.join(board, "src/engine/layout/index.js"));
  const { placeMarks } = await import(path.join(board, "src/engine/layout/marks.js"));
  const { check } = await import(path.join(board, "src/engine/layout/check.js"));
  const { revealPlan } = await import(path.join(board, "src/engine/reveal.js"));

  const take = (flag) => argv.flatMap((a, i) => (a === flag ? [argv[i + 1]] : []));
  const out = take("--out")[0];
  if (!out) throw new Error("laid-svg: --out DIR is needed");
  const room = take("--room")[0] ?? "lesson";
  const conformance = process.env.OPENGRIND_CONFORMANCE ?? path.resolve(board, "../../jobs/verify/conformance");
  let resolvedDirs = take("--resolved");
  const laidDirs = take("--laid");
  if (!resolvedDirs.length && !laidDirs.length) {
    resolvedDirs = [path.join(board, "test/engine/fixtures/resolved"), path.join(conformance, "resolve")].filter((d) => existsSync(d));
  }
  mkdirSync(out, { recursive: true });
  const entries = [];
  const files = (dir) => readdirSync(dir, { recursive: true }).filter((f) => String(f).endsWith(".json")).sort().map((f) => path.join(dir, String(f)));
  for (const dir of resolvedDirs) {
    for (const file of files(dir)) {
      for (const resolved of resolvedIn(JSON.parse(readFileSync(file, "utf8")))) {
        const plan = revealPlan(resolved);
        let laid;
        try {
          laid = layout([resolved], { room, plan: plan.length ? plan : simplePlan(resolved) });
        } catch (error) {
          console.log(`${path.basename(file)}: ${error.message}`);
          continue;
        }
        if (laid.refuse) {
          console.log(`${path.basename(file)}: refused ${laid.refuse.code} at ${laid.refuse.at}`);
          continue;
        }
        const marks = placeMarks(laid, resolved.marks ?? [], { room });
        const problems = check(laid, marks.items, room, resolved);
        const name = `${path.basename(dir)}-${path.basename(file, ".json")}-${laid.id}`;
        writeFileSync(path.join(out, `${name}.svg`), svgOf(laid, marks.items));
        entries.push({ caption: `${name}${problems.length ? `  [${problems.map((p) => p.code).join(", ")}]` : ""}`, laid, markItems: marks.items });
      }
    }
  }
  for (const dir of laidDirs) {
    for (const file of files(dir)) {
      const laid = JSON.parse(readFileSync(file, "utf8"));
      const name = `laid-${path.basename(file, ".json")}`;
      writeFileSync(path.join(out, `${name}.svg`), svgOf(laid));
      entries.push({ caption: name, laid, markItems: [] });
    }
  }
  writeFileSync(path.join(out, "index.svg"), contactSheet(entries));
  console.log(`${entries.length} figures drawn into ${out}`);
}

/** The Resolved figures a file holds: a Resolved itself, or a conformance case's. */
export function resolvedIn(doc) {
  if (doc && doc.figure && Array.isArray(doc.parts)) return [doc];
  const found = [];
  const walk = (node) => {
    if (!node || typeof node !== "object") return;
    if (node.figure && Array.isArray(node.parts) && Array.isArray(node.groups)) return void found.push(node);
    for (const value of Object.values(node)) walk(value);
  };
  walk(doc);
  return found;
}

if (process.argv[1] && path.resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  main(process.argv.slice(2)).catch((error) => {
    console.error(error.message);
    process.exit(1);
  });
}
