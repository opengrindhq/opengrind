// Helpers for the tests of the tree, chart, sequence, picture and sketch layouts (package P5).
//
// - written(figure): a Resolved for a figure written by hand with no placeholder and no from, by
//   the key rules of plan section 3.5. Enough to lay out such a figure before the engine's own
//   resolve lands; it never fills a value.
// - planOf(resolved): a reveal plan by groups, one step per part in a group with each.
// - problems(laid, resolved): this package's own geometric check, since check.js is another
//   package's: boxes on boxes, words on words or on a box, words outside their box, lines through a box.
// - svgOf(laid): a plain SVG of a Laid, to look at.
// - sources(): every Resolved of these forms the tests can reach: the fixtures, the written
//   examples, and the conformance set's resolve cases when it has them.

import { existsSync, readFileSync, readdirSync, statSync } from "node:fs";
import path from "node:path";
import { fileURLToPath } from "node:url";

import { moduleFor } from "../../../src/engine/layout/index.js";
import { itemBounds } from "../../../src/engine/layout/frame.js";

const here = path.dirname(fileURLToPath(import.meta.url));
export const ROOT = path.resolve(here, "../../../../..");

/** The modules this package owns. */
export const MINE = new Set(["tree", "chart", "sequence", "picture", "sketch"]);

const readJSON = (file) => JSON.parse(readFileSync(file, "utf8"));
const jsonFiles = (dir) => (existsSync(dir) ? readdirSync(dir).filter((f) => f.endsWith(".json")).sort() : []);

/** Every JSON file under dir, depth first. */
function walkFiles(dir) {
  if (!existsSync(dir)) return [];
  const out = [];
  for (const name of readdirSync(dir).sort()) {
    const full = path.join(dir, name);
    if (statSync(full).isDirectory()) out.push(...walkFiles(full));
    else if (name.endsWith(".json")) out.push(full);
  }
  return out;
}

/** Every object inside value that has the shape of a Resolved. */
function resolvedIn(value, out = []) {
  if (Array.isArray(value)) value.forEach((v) => resolvedIn(v, out));
  else if (value && typeof value === "object") {
    if (value.figure && Array.isArray(value.groups) && Array.isArray(value.parts)) out.push(value);
    else Object.values(value).forEach((v) => resolvedIn(v, out));
  }
  return out;
}

/** A figure with no placeholder, no from and no data: one this helper can resolve. */
function plain(figure) {
  const text = JSON.stringify(figure);
  return !text.includes("{{") && !/"from":\{/.test(text) && !figure.data && !figure.picture?.file;
}

/**
 * Every Resolved of these forms, as [{label, resolved}]. label says where it came from without
 * naming an example: fixtures by file name, examples by number, conformance cases by number.
 */
export function sources() {
  const out = [];
  const fixtures = path.resolve(here, "../fixtures/resolved");
  for (const file of jsonFiles(fixtures)) {
    const resolved = readJSON(path.join(fixtures, file));
    if (MINE.has(moduleFor(resolved.figure))) out.push({ label: `fixture ${file}`, resolved });
  }
  const examples = path.join(ROOT, "formats/examples/figures");
  jsonFiles(examples).forEach((file, i) => {
    const figure = readJSON(path.join(examples, file));
    const figures = Array.isArray(figure.figures) ? figure.figures : [figure];
    figures.forEach((one, j) => {
      if (MINE.has(moduleFor(one)) && plain(one)) out.push({ label: `example ${i}.${j}`, resolved: written(one) });
    });
  });
  const conformance = path.resolve(process.env.OPENGRIND_CONFORMANCE ?? path.join(ROOT, "jobs/verify/conformance"), "resolve");
  walkFiles(conformance).forEach((file, i) => {
    resolvedIn(readJSON(file)).forEach((resolved, j) => {
      if (MINE.has(moduleFor(resolved.figure))) out.push({ label: `conformance ${i}.${j}`, resolved });
    });
  });
  return out;
}

/** A Resolved for a written figure of these forms (see the top of this file). */
export function written(figure) {
  const fig = { format: 1, made: "writer", ...structuredClone(figure) };
  const reveal = fig.reveal ?? [{ id: "first" }];
  fig.reveal = reveal;
  const groups = reveal.map((g) => ({ id: g.id, ...(g.label ? { label: g.label } : {}), each: g.each === true }));
  const groupOf = (thing, parent) => {
    const id = thing?.reveal;
    const i = id ? reveal.findIndex((g) => g.id === id) : -1;
    return Math.max(i, parent ?? 0);
  };
  const parts = [{ key: "/title", path: "/title", kind: "title", names: [fig.title ?? fig.id], group: 0, hangs: [] }];
  const add = (key, at, kind, thing, extra = {}) => parts.push({ key, path: at, kind, names: [key], group: groupOf(thing, extra.parentGroup), hangs: extra.hangs ?? [], ...(extra.parent ? { parent: extra.parent } : {}) });
  const keyOf = (thing, list, i) => thing.id ?? `${list}#${i}`;
  if (fig.form === "tree") {
    const byId = new Map();
    fig.tree.nodes.forEach((n, i) => {
      const parentGroup = n.parent ? byId.get(n.parent) : 0;
      add(n.id, `/tree/nodes/${i}`, "node", n, n.parent ? { parent: n.parent, hangs: [n.parent], parentGroup } : {});
      byId.set(n.id, parts[parts.length - 1].group);
    });
  } else if (fig.form === "chart") {
    (fig.chart.series ?? []).forEach((s, i) => {
      add(s.id, `/chart/series/${i}`, "series", s);
      const g = parts[parts.length - 1].group;
      (s.points ?? []).forEach((p, j) => add(keyOf(p, `/chart/series/${i}/points`, j), `/chart/series/${i}/points/${j}`, "point", p, { parent: s.id, hangs: [s.id], parentGroup: g }));
    });
    (fig.chart.bands ?? []).forEach((b, i) => {
      add(b.id, `/chart/bands/${i}`, "band", b);
      const g = parts[parts.length - 1].group;
      (b.spans ?? []).forEach((s, j) => add(keyOf(s, `/chart/bands/${i}/spans`, j), `/chart/bands/${i}/spans/${j}`, "span", s, { parent: b.id, hangs: [b.id], parentGroup: g }));
    });
  } else if (fig.form === "sequence") {
    const groupBy = new Map();
    fig.sequence.actors.forEach((a, i) => {
      add(a.id, `/sequence/actors/${i}`, "actor", a);
      groupBy.set(a.id, parts[parts.length - 1].group);
    });
    (fig.sequence.frames ?? []).forEach((fr, i) => add(fr.id, `/sequence/frames/${i}`, "frame", fr));
    fig.sequence.messages.forEach((m, i) => {
      const ends = [...new Set([m.from, m.to ?? m.from])];
      add(keyOf(m, "/sequence/messages", i), `/sequence/messages/${i}`, "message", m, { hangs: ends.sort(), parentGroup: Math.max(...ends.map((e) => groupBy.get(e) ?? 0)) });
    });
  } else if (fig.form === "picture" && fig.picture.sketch) {
    fig.picture.sketch.parts.forEach((p, i) => add(keyOf(p, "/picture/sketch/parts", i), `/picture/sketch/parts/${i}`, "sketchpart", p));
  } else if (fig.form === "picture") {
    fig.picture.items.forEach((p, i) => add(keyOf(p, "/picture/items", i), `/picture/items/${i}`, "item", p));
  } else {
    throw new Error(`written: no form ${fig.form} here`);
  }
  parts.forEach((p, i) => (p.order = i));
  return { figure: fig, groups, parts, marks: [] };
}

/** A reveal plan by groups: one step per group, or one per part in a group with each. */
export function planOf(resolved) {
  const steps = [];
  resolved.groups.forEach((group, g) => {
    const keys = resolved.parts.filter((p) => p.group === g).map((p) => p.key);
    if (!keys.length) return;
    if (group.each) keys.forEach((key) => steps.push({ group: group.id, part: key, keys: [key] }));
    else steps.push({ group: group.id, keys });
  });
  return steps;
}

const EPS = 0.05;
const area = (a, b) => {
  const w = Math.min(a[0] + a[2], b[0] + b[2]) - Math.max(a[0], b[0]);
  const h = Math.min(a[1] + a[3], b[1] + b[3]) - Math.max(a[1], b[1]);
  return w > EPS && h > EPS ? w * h : 0;
};
const inside = (a, b) => a[0] >= b[0] - EPS && a[1] >= b[1] - EPS && a[0] + a[2] <= b[0] + b[2] + EPS && a[1] + a[3] <= b[1] + b[3] + EPS;

/** Whether the segment p-q passes through the inside of box b (its edge is not inside). */
function crosses(p, q, b) {
  const [x0, y0, x1, y1] = [b[0] + 1, b[1] + 1, b[0] + b[2] - 1, b[1] + b[3] - 1];
  if (x1 <= x0 || y1 <= y0) return false;
  let t0 = 0;
  let t1 = 1;
  const d = [q[0] - p[0], q[1] - p[1]];
  for (const [pk, qk] of [[-d[0], p[0] - x0], [d[0], x1 - p[0]], [-d[1], p[1] - y0], [d[1], y1 - p[1]]]) {
    if (pk === 0) {
      if (qk < 0) return false;
    } else {
      const t = qk / pk;
      if (pk < 0) t0 = Math.max(t0, t);
      else t1 = Math.min(t1, t);
    }
  }
  return t1 - t0 > 1e-6;
}

/**
 * This package's geometric check of a Laid. A frame of a sequence is a background: what stands in
 * it, and a bar or a lifeline that crosses its edge, is no overlap, but words may not sit on its
 * edge. A busy bar (a box of a message) stands under the messages: another message's line may
 * pass over it, as in today's reading pages, but words may not. A line may not run through words,
 * except a dashed lifeline, which today's pages draw behind a message's words. A sketch's shapes
 * are where its writer put them and are not checked against each other.
 */
export function problems(laid, resolved) {
  const kind = new Map(resolved.parts.map((p) => [p.key, p.kind]));
  const out = [];
  const items = laid.items.map((item, i) => ({ item, i, b: itemBounds(item), kind: kind.get(item.part) }));
  const free = items.filter((x) => x.kind !== "sketchpart");
  const boxes = free.filter((x) => x.item.t === "box" || x.item.t === "pic");
  const textItems = free.filter((x) => x.item.t === "text");
  const lines = free.filter((x) => x.item.t === "line");
  const container = (x) => x.kind === "frame";
  for (let a = 0; a < boxes.length; a += 1) {
    for (let c = a + 1; c < boxes.length; c += 1) {
      const [p, q] = [boxes[a], boxes[c]];
      if (!area(p.b, q.b)) continue;
      if (container(p) || container(q)) continue;
      out.push(`overlap: box ${p.i} (${p.item.part}) and box ${q.i} (${q.item.part})`);
    }
  }
  for (let a = 0; a < textItems.length; a += 1) {
    for (let c = a + 1; c < textItems.length; c += 1) {
      if (area(textItems[a].b, textItems[c].b)) out.push(`overlap: words ${textItems[a].i} "${textItems[a].item.text}" and ${textItems[c].i} "${textItems[c].item.text}"`);
    }
  }
  for (const t of textItems) {
    if (t.item.within !== undefined && !inside(t.b, itemBounds(laid.items[t.item.within]))) out.push(`clipped: words ${t.i} "${t.item.text}" outside box ${t.item.within}`);
    for (const x of boxes) {
      if (x.i === t.item.within || !area(t.b, x.b)) continue;
      if (container(x) && (inside(t.b, x.b) || x.item.part === t.item.part)) continue;
      out.push(`overlap: words ${t.i} "${t.item.text}" on box ${x.i} (${x.item.part})`);
    }
  }
  const bar = (x) => x.kind === "message";
  for (const l of lines) {
    for (let k = 1; k < l.item.pts.length; k += 1) {
      for (const x of boxes) {
        if (container(x) || (bar(x) && l.kind === "message")) continue;
        if (crosses(l.item.pts[k - 1], l.item.pts[k], x.b)) out.push(`overlap: line ${l.i} (${l.item.part}) through box ${x.i} (${x.item.part})`);
      }
      if (l.item.dash === "dashed" && l.kind === "actor") continue;
      for (const t of textItems) {
        if (t.item.text !== "" && crosses(l.item.pts[k - 1], l.item.pts[k], t.b)) out.push(`overlap: line ${l.i} (${l.item.part}) through words ${t.i} "${t.item.text}"`);
      }
    }
  }
  return out;
}

const esc = (s) => String(s).replace(/&/g, "&amp;").replace(/</g, "&lt;").replace(/>/g, "&gt;");
const COLOURS = { ink: "#222", muted: "#888", wash: "#eef", good: "#2a2", bad: "#c22", accent: "#36c", c1: "#c60", c2: "#06c", c3: "#909", c4: "#090", c5: "#c09", c6: "#099" };

/** A plain SVG of a Laid: boxes, lines, words, and a picture as a labelled square. */
export function svgOf(laid) {
  const body = laid.items.map((it) => {
    const stroke = COLOURS[it.stroke] ?? "#222";
    const dash = it.dash === "dashed" ? ' stroke-dasharray="6 4"' : it.dash === "dotted" ? ' stroke-dasharray="2 3"' : "";
    if (it.t === "box") {
      const fill = it.fill ? COLOURS[it.fill] : "none";
      const opacity = it.fill && it.fill !== "ink" ? ' fill-opacity="0.25"' : "";
      if (it.shape === "ellipse") return `<ellipse cx="${it.x + it.w / 2}" cy="${it.y + it.h / 2}" rx="${it.w / 2}" ry="${it.h / 2}" fill="${fill}"${opacity} stroke="${stroke}"${dash}/>`;
      if (it.shape === "diamond") return `<polygon points="${it.x + it.w / 2},${it.y} ${it.x + it.w},${it.y + it.h / 2} ${it.x + it.w / 2},${it.y + it.h} ${it.x},${it.y + it.h / 2}" fill="${fill}"${opacity} stroke="${stroke}"${dash}/>`;
      const r = it.shape === "round" || it.shape === "double" ? 8 : 0;
      const inner = it.shape === "double" ? `<rect x="${it.x + 3}" y="${it.y + 3}" width="${Math.max(0, it.w - 6)}" height="${Math.max(0, it.h - 6)}" rx="${r}" fill="none" stroke="${stroke}"/>` : "";
      return `<rect x="${it.x}" y="${it.y}" width="${it.w}" height="${it.h}" rx="${r}" fill="${fill}"${opacity} stroke="${stroke}"${dash}/>${inner}`;
    }
    if (it.t === "line") {
      const marker = it.end ? ' marker-end="url(#head)"' : "";
      const start = it.start ? ' marker-start="url(#head)"' : "";
      return `<polyline points="${it.pts.map((p) => p.join(",")).join(" ")}" fill="none" stroke="${stroke}"${dash}${marker}${start}/>`;
    }
    if (it.t === "text") {
      const anchor = it.align === "center" ? "middle" : it.align === "end" ? "end" : "start";
      const x = it.align === "center" ? it.x + it.w / 2 : it.align === "end" ? it.x + it.w : it.x;
      const family = it.font === "mono" ? "monospace" : "sans-serif";
      return `<text x="${x}" y="${it.y + it.h * 0.75}" font-size="${it.size}" font-family="${family}" text-anchor="${anchor}" fill="${COLOURS[it.color] ?? "#222"}">${esc(it.text)}</text>`;
    }
    return `<rect x="${it.x}" y="${it.y}" width="${it.w}" height="${it.h}" fill="none" stroke="#c90" stroke-dasharray="3 3"/><text x="${it.x + 2}" y="${it.y + 12}" font-size="10" fill="#c90">${esc(it.name)}</text>`;
  });
  const defs = '<defs><marker id="head" viewBox="0 0 10 10" refX="9" refY="5" markerWidth="7" markerHeight="7" orient="auto-start-reverse"><path d="M0,0 L10,5 L0,10 z" fill="#222"/></marker></defs>';
  const band = `<rect x="${laid.inner[0]}" y="${laid.inner[1]}" width="${laid.inner[2]}" height="${laid.inner[3]}" fill="none" stroke="#ddd" stroke-dasharray="2 4"/>`;
  return `<svg xmlns="http://www.w3.org/2000/svg" width="${laid.width}" height="${laid.height}" viewBox="0 0 ${laid.width} ${laid.height}"><rect width="100%" height="100%" fill="#fff"/>${defs}${band}${body.join("")}</svg>\n`;
}

/** The room limits of figure.json by id, for a room. */
export function limit(FIGURE, id, room) {
  return FIGURE.limits.list.find((l) => l.id === id)[room];
}

/** Neutral words for made-up figures: "a", "b" ... "z", "aa" ... */
export function word(i) {
  let s = "";
  let n = i;
  do {
    s = String.fromCharCode(97 + (n % 26)) + s;
    n = Math.floor(n / 26) - 1;
  } while (n >= 0);
  return s;
}

/** A fixed-width measurer: each size has its own advance per character. For tests that compare rules, not fonts. */
export function fixedMeasure(advance, lineHeight = 1.35) {
  const text = (str, { size }) => ({ w: [...String(str)].length * (advance[size] ?? size * 0.5), h: size * lineHeight });
  const wrap = (str, { font, size, max }) => {
    const lines = [];
    let line = null;
    for (const w of String(str).split(" ")) {
      if (line === null) line = w;
      else if (text(`${line} ${w}`, { font, size }).w <= max) line = `${line} ${w}`;
      else {
        lines.push(line);
        line = w;
      }
    }
    lines.push(line ?? "");
    return lines;
  };
  return { text, wrap };
}

/**
 * The tests every module of this package shares: each source of its form lays out in every room
 * to a valid Laid that this package's check finds nothing wrong with, the same every time. With
 * OPENGRIND_LAYOUT_SVG set, an SVG of each is written to that folder.
 */
export async function sharedTests(name, { describe, test, assert, layout, validate, IDS, FIGURE }) {
  const { mkdirSync, writeFileSync } = await import("node:fs");
  const out = process.env.OPENGRIND_LAYOUT_SVG;
  describe(`${name}: every fixture, written example and conformance case`, () => {
    const mine = sources().filter(({ resolved }) => moduleFor(resolved.figure) === name);
    test("there is something to lay out", () => assert.ok(mine.length > 0));
    for (const { label, resolved } of mine) {
      test(label, () => {
        for (const room of ["page", "lesson", "interview"]) {
          const plan = planOf(resolved);
          const laid = layout([resolved], { room, plan });
          assert.equal(laid.refuse, undefined, `${label} ${room}: ${JSON.stringify(laid.refuse)}`);
          assert.deepEqual(validate(IDS.laid, laid), [], `${label} ${room}`);
          assert.deepEqual(problems(laid, resolved), [], `${label} ${room}`);
          assert.deepEqual(layout([structuredClone(resolved)], { room, plan }), laid, "the same every time");
          assert.equal(laid.reveal.length, plan.length);
          if (out && room === "lesson") {
            mkdirSync(out, { recursive: true });
            writeFileSync(path.join(out, `${name}-${label.replace(/[^a-z0-9]+/gi, "-")}.svg`), svgOf(laid));
          }
        }
      });
    }
  });
  return { limit: (id, room) => limit(FIGURE, id, room) };
}

/** Whether a Laid fits a room's width and height (a height of 0 is no limit), and the line saying so. */
export function fits(FIGURE, laid, room) {
  const W = limit(FIGURE, "width", room);
  const H = limit(FIGURE, "height", room);
  const ok = laid.width <= W && (H === 0 || laid.height <= H);
  return { ok, line: `${Math.round(laid.width)}x${Math.round(laid.height)} in ${room} (${W}x${H || "any"}): ${ok ? "fits" : "too big"}` };
}
