// What the network layouts' tests share (package P7): written network figures turned into Resolved
// without the engine's resolve (a stub until P3 lands), made-up networks from a seeded generator, the
// reveal plan, geometric checks of a Laid, and Python's fixed-width measure for comparing with the
// chapters' layouts. Nothing here names an example or holds one of its values.

import { spawnSync } from "node:child_process";
import { existsSync, readFileSync, readdirSync } from "node:fs";
import os from "node:os";
import path from "node:path";
import { fileURLToPath } from "node:url";

import STYLE from "../../../src/engine/layout/style.json" with { type: "json" };
import { itemBounds } from "../../../src/engine/layout/frame.js";

const here = path.dirname(fileURLToPath(import.meta.url));
export const ROOT = path.resolve(here, "../../../../..");
export const FIXTURES = path.resolve(here, "../fixtures/resolved");
export const EXAMPLES = path.join(ROOT, "formats/examples/figures");
export const ROOMS = ["page", "lesson", "interview"];

/** Every resolved fixture of form network. */
export function networkFixtures() {
  return readdirSync(FIXTURES)
    .filter((f) => f.endsWith(".json"))
    .sort()
    .map((f) => JSON.parse(readFileSync(path.join(FIXTURES, f), "utf8")))
    .filter((r) => r.figure.form === "network");
}

/** Every example figure of form network that is written whole: no from and no placeholder. */
export function writtenNetworkExamples() {
  if (!existsSync(EXAMPLES)) return [];
  return readdirSync(EXAMPLES)
    .filter((f) => f.endsWith(".json"))
    .sort()
    .map((f) => JSON.parse(readFileSync(path.join(EXAMPLES, f), "utf8")))
    .filter((fig) => fig.form === "network" && fig.network && !fig.network.from && !fig.data && !JSON.stringify(fig).includes("{{"));
}

/**
 * A written network as a Resolved: one part per title, node, compartment, line, edge and group,
 * keyed by id or "<list path>#<i>", each in the group its reveal names (else the first). Names and
 * hangs are left empty: no layout reads them.
 */
export function resolveWritten(figure) {
  const fig = structuredClone(figure);
  const net = fig.network;
  net.style ??= "free";
  const groups = (fig.reveal?.length ? fig.reveal : [{ id: "first" }]).map((g) => ({ id: g.id, ...(g.label ? { label: g.label } : {}), each: !!g.each }));
  const groupOf = (reveal) => Math.max(0, groups.findIndex((g) => g.id === reveal));
  const parts = [];
  const add = (key, ptr, kind, reveal, parent) => {
    const part = { key, path: ptr, kind, names: [], group: groupOf(reveal), order: parts.length, hangs: [] };
    if (parent) part.parent = parent;
    parts.push(part);
    return key;
  };
  if (fig.title) add("/title", "/title", "title", undefined);
  (net.nodes ?? []).forEach((node, i) => {
    const nk = add(node.id, `/network/nodes/${i}`, "node", node.reveal);
    (node.compartments ?? []).forEach((comp, j) => {
      const cp = `/network/nodes/${i}/compartments/${j}`;
      const ck = add(comp.id ?? `/network/nodes/${i}/compartments#${j}`, cp, "compartment", comp.reveal ?? node.reveal, nk);
      comp.lines.forEach((line, k) => add(line.id ?? `${cp}/lines#${k}`, `${cp}/lines/${k}`, "line", line.reveal ?? comp.reveal ?? node.reveal, ck));
    });
  });
  (net.edges ?? []).forEach((edge, i) => add(edge.id ?? `/network/edges#${i}`, `/network/edges/${i}`, "edge", edge.reveal));
  (net.groups ?? []).forEach((group, i) => add(group.id, `/network/groups/${i}`, "group", group.reveal));
  return { figure: fig, groups, parts, marks: [] };
}

/** One reveal step per group, each holding the parts of that group. */
export function planOf(resolved) {
  return resolved.groups.map((g, gi) => ({ group: g.id, keys: resolved.parts.filter((p) => p.group === gi).map((p) => p.key) }));
}

/** A seeded generator of numbers in [0, 1). */
export function seeded(seed) {
  let s = seed >>> 0 || 1;
  return () => {
    s ^= s << 13;
    s >>>= 0;
    s ^= s >>> 17;
    s ^= s << 5;
    s >>>= 0;
    return s / 4294967296;
  };
}

const SYLLABLES = ["ka", "lo", "mi", "ne", "ru", "so", "ta", "vi", "zo", "pe", "du", "fa"];

/** A made-up word of `parts` syllables. */
const word = (rand, parts) => Array.from({ length: parts }, () => SYLLABLES[Math.floor(rand() * SYLLABLES.length)]).join("");

/**
 * A made-up network of `style` with `nodes` nodes and about `edges` lines, from `seed`. Words are
 * random syllables; the shapes, kinds, counts and words on lines vary with the seed.
 */
/** How many nodes a made-up network of `seed` has, 3 to 11. The generator's first draws from a small seed are small, so it runs a few first. */
function sizeOf(seed) {
  const rand = seeded(seed * 7919 + 101);
  for (let i = 0; i < 3; i += 1) rand();
  return 3 + Math.floor(rand() * 9);
}

export function madeUp(style, seed, { nodes = sizeOf(seed), edges, kinds = true } = {}) {
  const rand = seeded(seed * 7919 + 13);
  const pick = (list) => list[Math.floor(rand() * list.length)];
  const count = Math.max(1, nodes);
  const nodeKinds = { system: ["service", "client", "database", "queue", "worker", "cache", "external", undefined], flow: ["step", "decision", "step", undefined], states: ["state", "end"], classes: ["interface", undefined, undefined, "abstract"] };
  const list = [];
  for (let i = 0; i < count; i += 1) {
    const node = { id: `n${i}`, label: word(rand, 1 + Math.floor(rand() * 3)) };
    if (kinds && nodeKinds[style]) {
      const k = pick(nodeKinds[style]);
      if (k) node.kind = k;
    }
    if (style === "classes") {
      node.compartments = [{ lines: Array.from({ length: 1 + Math.floor(rand() * 3) }, () => ({ text: `${word(rand, 1 + Math.floor(rand() * 2))}: ${word(rand, 1)}` })) }];
      if (rand() < 0.6) node.compartments.push({ lines: Array.from({ length: 1 + Math.floor(rand() * 3) }, () => ({ text: `${word(rand, 2)}()` })) });
    }
    if (style === "tables") {
      node.compartments = [{ columns: ["column", "type"], lines: Array.from({ length: 1 + Math.floor(rand() * 4) }, (_, k) => ({ cells: [word(rand, 1 + Math.floor(rand() * 2)), pick(["int", "text", "time"])], ...(k === 0 ? { badge: "pk" } : {}) })) }];
    }
    if (rand() < 0.1 && style !== "classes" && style !== "tables") node.note = `${word(rand, 2)} ${word(rand, 1)}`;
    list.push(node);
  }
  if (style === "states") list[0].start = true;
  const want = edges ?? Math.floor(count * (0.8 + rand() * 0.9));
  const seen = new Set();
  const lines = [];
  for (let tries = 0; lines.length < want && tries < want * 20; tries += 1) {
    let a = Math.floor(rand() * count);
    let b = Math.floor(rand() * count);
    if (style !== "states" && a === b && rand() < 0.9) continue;
    if (style === "flow" || style === "system") {
      if (a > b) [a, b] = [b, a];
      if (a === b) continue;
    }
    const key = `${a}>${b}`;
    if (seen.has(key)) continue;
    seen.add(key);
    const edge = { from: `n${a}`, to: `n${b}` };
    if (rand() < 0.4) edge.label = word(rand, 1 + Math.floor(rand() * 2));
    if (style === "classes") {
      edge.kind = pick(["owns", "holds", "implements", "extends", "uses", "knows"]);
      if (rand() < 0.3) edge.many = pick(["1", "0..1", "*", "1..*"]);
    }
    if (style === "system" && rand() < 0.2) edge.async = true;
    lines.push(edge);
  }
  const network = { style, nodes: list, edges: lines };
  if (style === "ring" || style === "free") network.directed = rand() < 0.5;
  const group = () => {
    const size = 2 + Math.floor(rand() * 2);
    const chosen = new Set();
    while (chosen.size < size) chosen.add(Math.floor(rand() * count));
    network.groups = [{ id: "part", label: word(rand, 2), nodes: [...chosen].map((i) => `n${i}`) }];
  };
  if (style === "system" && count >= 4 && rand() < 0.5) group();
  if (style === "classes" && rand() < 0.5) list.forEach((node, i) => (node.layer = Math.min(9, Math.floor(i / 3))));
  // Every other style may have a group too, drawn after the rest so earlier draws stay as they were.
  if (style !== "system" && count >= 4 && rand() < 0.5) group();
  return { format: 1, id: `made${seed}`, form: "network", made: "writer", title: word(rand, 2), network };
}

// ---------------------------------------------------------------------------------------------
// Geometric checks of a Laid, the network layouts' own (check.js is P4's and may not have landed).

const overlap = (a, b, tol = 0.5) => a[0] + tol < b[0] + b[2] && b[0] + tol < a[0] + a[2] && a[1] + tol < b[1] + b[3] && b[1] + tol < a[1] + a[3];
const inside = (a, b, tol = 0.5) => a[0] >= b[0] - tol && a[1] >= b[1] - tol && a[0] + a[2] <= b[0] + b[2] + tol && a[1] + a[3] <= b[1] + b[3] + tol;

function crosses([p, q], r) {
  const [x0, y0, w, h] = r;
  let t0 = 0;
  let t1 = 1;
  const dx = q[0] - p[0];
  const dy = q[1] - p[1];
  for (const [num, den] of [[p[0] - x0, -dx], [x0 + w - p[0], dx], [p[1] - y0, -dy], [y0 + h - p[1], dy]]) {
    if (Math.abs(den) < 1e-12) {
      if (num <= 0) return false;
      continue;
    }
    const t = num / den;
    if (den < 0) t0 = Math.max(t0, t);
    else t1 = Math.min(t1, t);
    if (t0 >= t1) return false;
  }
  return t1 - t0 > 1e-6;
}

/** Whether two segments run along one line and share more than a few pixels of it. */
function onEachOther([p, q], [r, s]) {
  const len = Math.hypot(q[0] - p[0], q[1] - p[1]);
  if (len < 1e-9 || Math.hypot(s[0] - r[0], s[1] - r[1]) < 1e-9) return false;
  const [ux, uy] = [(q[0] - p[0]) / len, (q[1] - p[1]) / len];
  const off = (v) => Math.abs((v[0] - p[0]) * uy - (v[1] - p[1]) * ux);
  if (off(r) > 1 || off(s) > 1) return false;
  const along = (v) => (v[0] - p[0]) * ux + (v[1] - p[1]) * uy;
  const [lo, hi] = [Math.min(along(r), along(s)), Math.max(along(r), along(s))];
  return Math.min(hi, len) - Math.max(lo, 0) > 3;
}

/**
 * What a reader would call broken in a laid network: a text that leaves its box, two nodes on each
 * other, two texts on each other, a text on another part's box, a line through a node it doesn't
 * join, a line through words, two lines on each other, and anything outside the Laid's own size. Returns a list of strings.
 */
const net0 = (resolved) => resolved.figure.network ?? {};

export function problems(laid, resolved) {
  const out = [];
  const kind = new Map(resolved.parts.map((p) => [p.key, p.kind]));
  const parent = new Map(resolved.parts.map((p) => [p.key, p.parent]));
  const ancestors = (key) => {
    const list = [];
    for (let k = parent.get(key); k; k = parent.get(k)) list.push(k);
    return list;
  };
  const items = laid.items.map((it, i) => ({ it, i, b: itemBounds(it) }));
  for (const { it, i, b } of items) {
    if (b[0] < -0.5 || b[1] < -0.5 || b[0] + b[2] > laid.width + 0.5 || b[1] + b[3] > laid.height + 0.5) out.push(`item ${i} of ${it.part} is outside the Laid`);
    if (it.t === "text" && it.within !== undefined && !inside(b, itemBounds(laid.items[it.within]))) out.push(`text "${it.text}" leaves its box`);
  }
  const nodeBoxes = items.filter(({ it }) => it.t === "box" && kind.get(it.part) === "node");
  const owner = (part) => (kind.get(part) === "node" ? part : ancestors(part).find((k) => kind.get(k) === "node"));
  // One box per node: its largest, or, for a shape of the system look drawn in pieces, all of them.
  const biggest = new Map();
  for (const n of nodeBoxes) if (!biggest.has(n.it.part) || n.b[2] * n.b[3] > biggest.get(n.it.part).b[2] * biggest.get(n.it.part).b[3]) biggest.set(n.it.part, n);
  for (const [part, n] of biggest) {
    if (!n.it.sketch) continue;
    const all = nodeBoxes.filter((m) => m.it.part === part).map((m) => m.b);
    const x0 = Math.min(...all.map((b) => b[0]));
    const y0 = Math.min(...all.map((b) => b[1]));
    biggest.set(part, { ...n, b: [x0, y0, Math.max(...all.map((b) => b[0] + b[2])) - x0, Math.max(...all.map((b) => b[1] + b[3])) - y0] });
  }
  const nodes = [...biggest.values()];
  for (let a = 0; a < nodes.length; a += 1) for (let c = a + 1; c < nodes.length; c += 1) if (overlap(nodes[a].b, nodes[c].b)) out.push(`nodes ${nodes[a].it.part} and ${nodes[c].it.part} overlap`);
  const texts = items.filter(({ it }) => it.t === "text");
  for (let a = 0; a < texts.length; a += 1) for (let c = a + 1; c < texts.length; c += 1) if (overlap(texts[a].b, texts[c].b)) out.push(`texts "${texts[a].it.text}" and "${texts[c].it.text}" overlap`);
  for (const t of texts) {
    for (const n of nodes) {
      if (!overlap(t.b, n.b)) continue;
      if (owner(t.it.part) === n.it.part && inside(t.b, n.b)) continue;
      out.push(`text "${t.it.text}" of ${t.it.part} is on node ${n.it.part}`);
    }
    for (const g of items.filter(({ it }) => it.t === "box" && kind.get(it.part) === "group")) {
      if (overlap(t.b, g.b) && !inside(t.b, g.b)) out.push(`text "${t.it.text}" is cut by group ${g.it.part}`);
    }
  }
  // A group's box holds its own nodes and no other.
  (net0(resolved).groups ?? []).forEach((g, i) => {
    const key = resolved.parts.find((p) => p.path === `/network/groups/${i}`)?.key;
    const members = new Set(g.nodes.map((id) => resolved.parts.find((p) => p.kind === "node" && p.path === `/network/nodes/${(net0(resolved).nodes ?? []).findIndex((nd) => nd.id === id)}`)?.key));
    for (const box of items.filter(({ it }) => it.t === "box" && it.part === key)) {
      for (const nb of nodes) if (!members.has(nb.it.part) && overlap(nb.b, box.b)) out.push(`node ${nb.it.part} is inside group ${key}, not one of its nodes`);
    }
  });
  const edgeEnds = new Map();
  const net = resolved.figure.network ?? {};
  (net.edges ?? []).forEach((e, i) => {
    const key = resolved.parts.find((p) => p.path === `/network/edges/${i}`)?.key;
    const keyOf = (id) => resolved.parts.find((p) => p.kind === "node" && p.path === `/network/nodes/${(net.nodes ?? []).findIndex((nd) => nd.id === id)}`)?.key;
    edgeEnds.set(key, [keyOf(e.from), keyOf(e.to)]);
  });
  const edgeLines = items.filter(({ it }) => it.t === "line" && kind.get(it.part) === "edge");
  // Two lines lying on each other along a stretch, where one would hide the other. Lines that meet
  // at one end and share the stretch into it are merging there, not hiding each other.
  const same = (u, v) => Math.abs(u[0] - v[0]) < 1 && Math.abs(u[1] - v[1]) < 1;
  for (let a = 0; a < edgeLines.length; a += 1) {
    for (let c = a + 1; c < edgeLines.length; c += 1) {
      const [p, q] = [edgeLines[a].it, edgeLines[c].it];
      if (p.part === q.part) continue;
      const ends = [p.pts[0], p.pts[p.pts.length - 1]].filter((u) => same(u, q.pts[0]) || same(u, q.pts[q.pts.length - 1]));
      const sp = p.pts.slice(1).map((v, i) => [p.pts[i], v]);
      const sq = q.pts.slice(1).map((v, i) => [q.pts[i], v]);
      const merging = (s1, s2) => ends.some((u) => (same(s1[0], u) || same(s1[1], u)) && (same(s2[0], u) || same(s2[1], u)));
      if (sp.some((s1) => sq.some((s2) => onEachOther(s1, s2) && !merging(s1, s2)))) out.push(`lines ${p.part} and ${q.part} lie on each other`);
    }
  }
  for (const { it } of edgeLines) {
    const [a, b] = edgeEnds.get(it.part) ?? [];
    const segs = it.pts.slice(1).map((q, i) => [it.pts[i], q]);
    for (const n of nodes) {
      if (n.it.part === a || n.it.part === b) continue;
      const shrunk = [n.b[0] + 2, n.b[1] + 2, n.b[2] - 4, n.b[3] - 4];
      if (segs.some((s) => crosses(s, shrunk))) out.push(`line ${it.part} runs through node ${n.it.part}`);
    }
    for (const t of texts) {
      // A node's own words inside its box are its own; its note, outside the box, is words a line must miss.
      const ownBox = biggest.get(owner(t.it.part))?.b;
      const outside = kind.get(t.it.part) === "node" && !(ownBox && inside(t.b, ownBox));
      if (!outside && (kind.get(t.it.part) === "node" || kind.get(t.it.part) === "line" || kind.get(t.it.part) === "compartment")) continue;
      // A line's own words on a patch of paper over it (the system look).
      if (t.it.part === it.part && laid.items.some((o) => o.t === "box" && o.part === it.part && o.fill === "paper" && inside(t.b, itemBounds(o)))) continue;
      if (segs.some((s) => crosses(s, t.b))) out.push(`line ${it.part} runs through the words "${t.it.text}"`);
    }
  }
  return out;
}

// ---------------------------------------------------------------------------------------------
// Python's fixed-width measure and the chapters' layouts, for comparing placement and routing.

/** The measure the chapters' Python layouts use: a fixed width per character by what the text is. */
export function pythonMeasure(style = STYLE) {
  const per = (font, size) => (font === "mono" ? 6.9 : size >= style.sizes.label ? 6.8 : 6);
  const text = (str, { font, size }) => ({ w: Math.ceil([...String(str)].length * per(font, size)), h: Math.ceil(size * style.lineHeight[font]) });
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

/** The project's Python, or null when this machine has none. */
export function python() {
  const candidates = [process.env.OPENGRIND_PY, path.join(ROOT, ".venv/bin/python"), path.join(os.homedir(), "Projects/opengrind/.venv/bin/python"), "python3"].filter(Boolean);
  for (const exe of candidates) {
    const probe = spawnSync(exe, ["-c", "print(1)"], { encoding: "utf8" });
    if (probe.status === 0) return exe;
  }
  return null;
}

const PY = `
import json, sys
sys.path.insert(0, ${JSON.stringify(path.join(ROOT, "jobs/verify"))})
import sd_figures as sd
out = []
for job in json.load(sys.stdin):
    if job["kind"] == "classes":
        out.append([sd.classes_layout(job["classes"], job["relations"])["size"][0], True])
    else:
        got = sd.states_layout(job["states"], job["transitions"])
        boxes = {k: b for k, b in got["boxes"].items() if k != "start"}
        first = got["start"] not in boxes or boxes[got["start"]][0] <= min(b[0] for b in boxes.values()) + 0.5
        out.append([got["size"][0], first])
print(json.dumps(out))
`;

/** The width the chapters' layout gives a network of style classes or states, or null if it can't take it. */
export function pythonJob(figure) {
  const net = figure.network;
  const nodes = net.nodes ?? [];
  const labels = nodes.map((n) => n.label ?? n.id);
  if (new Set(labels).size !== labels.length) return null;
  const name = new Map(nodes.map((n, i) => [n.id, labels[i]]));
  if (net.style === "classes") {
    const classes = nodes.map((n, i) => {
      const comps = n.compartments ?? [];
      const text = (c) => (c.lines ?? []).map((l) => l.text ?? (l.cells ?? []).join("  "));
      const cls = { name: labels[i], fields: comps[0] ? text(comps[0]) : [], methods: comps.slice(1).flatMap(text) };
      if (Number.isInteger(n.layer)) cls.row = n.layer;
      if (n.kind === "interface" || n.kind === "abstract") cls.stereotype = n.kind;
      return cls;
    });
    const known = new Set(["owns", "holds", "implements", "extends", "uses", "knows"]);
    const relations = (net.edges ?? [])
      .filter((e) => name.has(e.from) && name.has(e.to))
      .map((e) => ({ from: name.get(e.from), to: name.get(e.to), kind: known.has(e.kind) ? e.kind : "knows", ...(e.label ? { label: e.label } : {}), ...(e.many ? { many: e.many } : {}) }));
    return { kind: "classes", classes, relations };
  }
  if (net.style === "states") {
    const states = nodes.map((n, i) => ({ id: n.id, label: labels[i], ...(n.start ? { start: true } : {}) }));
    const transitions = (net.edges ?? []).filter((e) => name.has(e.from) && name.has(e.to)).map((e) => ({ from: e.from, to: e.to, label: e.label ?? "" }));
    return { kind: "states", states, transitions };
  }
  return null;
}

/**
 * [width, comparable] from the chapters' layouts for each job, in order. A states layout is
 * comparable only when it puts the start state first, as figure.json says; where it doesn't, the
 * two follow different rules and their widths say nothing about placement.
 */
export function pythonWidths(exe, jobs) {
  const run = spawnSync(exe, ["-I", "-c", PY], { input: JSON.stringify(jobs), encoding: "utf8" });
  if (run.status !== 0) throw new Error(run.stderr);
  return JSON.parse(run.stdout);
}
