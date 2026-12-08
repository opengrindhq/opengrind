// A stress set made by rule: every form, every network style, with words of every length in every
// place a figure draws words, few and many. Nothing in it comes from a question.
//
//   import { stressFigures, VALUES } from "./stress.mjs";
//   stressFigures() -> [{name, form, figure, session}]
//
//   node test/tools/stress.mjs [--rooms lesson,page] [--defects FILE] [--svg DIR] [--only TEXT]
//
// lays out each figure as layout-all.mjs does, and prints the defect report's summary by form and by
// kind of value. --svg draws each laid figure; --defects writes the report as JSON.

import { mkdirSync, writeFileSync } from "node:fs";
import path from "node:path";
import { fileURLToPath } from "node:url";

import { defectsOf, summarize, summaryLines } from "./defects.mjs";
import { svgOf } from "./laid-svg.mjs";
import { formOf, runOne } from "./layout-all.mjs";

/** The kinds of value: lengths of numbers, a sign, a point, one long word, several words, nothing. */
export const VALUES = Object.freeze({
  d1: "7",
  d2: "42",
  d3: "512",
  d4: "2048",
  neg: "-15",
  dec: "3.14",
  word: "Internationalization",
  words: "keeps the smallest seen so far",
  empty: "",
});

/** How many parts: few and many. */
export const COUNTS = Object.freeze({ few: 3, many: 12 });

const NUMERIC = new Set(["d1", "d2", "d3", "d4", "neg", "dec"]);

/** The value of kind `kind` for the i-th part: numbers move a little, so parts differ. */
function valueOf(kind, i) {
  const v = VALUES[kind];
  if (!NUMERIC.has(kind) || i === 0) return v;
  if (kind === "dec") return `${v.slice(0, -1)}${i % 10}`;
  const digits = v.replace("-", "").length;
  const n = (Number(v.replace("-", "")) + i * 7) % 10 ** digits;
  const text = String(Math.max(n, digits > 1 ? 10 ** (digits - 1) : n));
  return v.startsWith("-") ? `-${text}` : text;
}

/** words for a text that may not be empty: the value, or nothing when the value is empty. */
const some = (kind, i) => valueOf(kind, i) || undefined;

const session = (room) => ({ room, facts: null, values: { estimates: {} } });

function row(style, kind, n) {
  const cells = Array.from({ length: n }, (_, i) => ({ text: valueOf(kind, i) }));
  return { form: "row", row: { style, index: true, strips: [{ id: "s", cells }] } };
}

function grid(style, kind, n) {
  const side = Math.max(2, Math.round(Math.sqrt(n)) + 1);
  const cells = Array.from({ length: side }, (_, r) => Array.from({ length: side }, (_, c) => valueOf(kind, r * side + c)));
  const g = { style, index: style === "matrix", cells };
  if (style === "table") g.columns = Array.from({ length: side }, (_, c) => valueOf(kind, c) || "col");
  return { form: "grid", grid: g };
}

function tree(style, direction, kind, n) {
  const nodes = Array.from({ length: n }, (_, i) => {
    const node = { id: `n${i}`, label: valueOf(kind, i) };
    if (i > 0) node.parent = `n${style === "binary" ? Math.floor((i - 1) / 2) : Math.floor((i - 1) / 3)}`;
    if (style === "binary" && i > 0) node.side = i % 2 ? "left" : "right";
    return node;
  });
  return { form: "tree", tree: { style, direction, nodes } };
}

const KINDS_OF = {
  system: ["client", "service", "database", "queue", "cache", "worker"],
  flow: ["step", "decision", "step"],
  states: ["state", "state", "end"],
};

function network(style, kind, n) {
  const nodes = Array.from({ length: n }, (_, i) => {
    const node = { id: `n${i}` };
    const label = some(kind, i);
    if (label) node.label = label;
    if (KINDS_OF[style]) node.kind = KINDS_OF[style][i % KINDS_OF[style].length];
    if (style === "states" && i === 0) node.start = true;
    if (style === "classes") node.compartments = [{ lines: [{ text: some(kind, i + 1) ?? "field" }, { text: `${some(kind, i + 2) ?? "call"}()` }] }];
    if (style === "tables") node.compartments = [{ columns: [some(kind, 0) ?? "column", "type"], lines: [{ cells: [valueOf(kind, i), "int"], badge: "pk" }, { cells: [valueOf(kind, i + 1), "text"] }] }];
    return node;
  });
  const edges = [];
  for (let i = 1; i < n; i += 1) {
    const edge = { from: `n${style === "ring" ? i - 1 : Math.floor((i - 1) / 2)}`, to: `n${i}` };
    if (i % 2 && some(kind, i)) edge.label = some(kind, i);
    edges.push(edge);
  }
  if (style === "ring" && n > 2) edges.push({ from: `n${n - 1}`, to: "n0" });
  const net = { style, nodes, edges };
  if (style === "ring" || style === "free") net.directed = true;
  return { form: "network", network: net };
}

function sequence(kind, n) {
  const count = Math.min(n, 6);
  const actors = Array.from({ length: count }, (_, i) => ({ id: `a${i}`, ...(some(kind, i) ? { label: some(kind, i) } : {}) }));
  const messages = Array.from({ length: n }, (_, i) => ({ from: `a${i % count}`, to: `a${(i + 1) % count}`, label: some(kind, i) ?? "-", ...(i % 3 === 2 ? { reply: true } : {}) }));
  return { form: "sequence", sequence: { actors, messages } };
}

function card(shape, kind, n) {
  const count = Math.min(n, 8);
  if (shape === "lines") return { form: "card", card: { lines: Array.from({ length: count }, (_, i) => ({ text: some(kind, i) ?? "-" })) } };
  return { form: "card", card: { items: Array.from({ length: count }, (_, i) => ({ key: some(kind, i + 1) ?? "key", value: some(kind, i) ?? "-" })) } };
}

const PICTURES = ["book", "bell", "battery", "bed", "bicycle", "airplane"];
function picture(kind, n) {
  const count = Math.min(n, 6);
  return { form: "picture", picture: { items: Array.from({ length: count }, (_, i) => ({ name: PICTURES[i], ...(some(kind, i) ? { label: some(kind, i) } : {}) })) } };
}

/** Every figure of the set: {name, form, figure, session}. */
export function stressFigures() {
  const out = [];
  const add = (name, body) => {
    const id = name.replace(/[^a-z0-9]+/g, "-").replace(/^-|-$/g, "").slice(0, 32).replace(/-$/, "");
    const figure = { format: 1, id, made: "writer", title: name, ...body };
    out.push({ name, form: formOf(figure), figure, session });
  };
  for (const kind of Object.keys(VALUES)) {
    for (const [size, n] of Object.entries(COUNTS)) {
      const tag = `${kind} ${size}`;
      for (const style of ["cells", "linked", "stack"]) add(`row ${style} ${tag}`, row(style, kind, n));
      for (const style of ["matrix", "table"]) add(`grid ${style} ${tag}`, grid(style, kind, n));
      for (const style of ["binary", "general"]) for (const dir of ["down", "across"]) add(`tree ${style} ${dir} ${tag}`, tree(style, dir, kind, n + (size === "many" ? 3 : 0)));
      for (const style of ["system", "flow", "states", "classes", "tables", "ring", "free"]) add(`network ${style} ${tag}`, network(style, kind, size === "many" ? 10 : n));
      add(`sequence ${tag}`, sequence(kind, n));
      for (const shape of ["lines", "items"]) add(`card ${shape} ${tag}`, card(shape, kind, n));
      add(`picture ${tag}`, picture(kind, n));
    }
  }
  return out;
}

/**
 * Every mark kind on every figure of the set with few parts: each kind filled to its keeps, spread
 * over the figure's parts, words at its length limit. Returns [{name, kind, laid, markItems, refused}].
 */
export async function markSweep({ room = "lesson", values = ["d2", "words"] } = {}) {
  const engine = (file) => import(new URL(`../../src/engine/${file}`, import.meta.url));
  const { statesOf } = await engine("state.js");
  const { resolve } = await engine("resolve.js");
  const { revealPlan } = await engine("reveal.js");
  const { layout } = await engine("layout/index.js");
  const { placeMarks } = await engine("layout/marks.js");
  const { figure: FIGURE } = await engine("formats.js");
  const { simplePlan } = await import("./laid-svg.mjs");
  const out = [];
  for (const { name, figure, session } of stressFigures()) {
    if (!name.endsWith(" few") || !values.includes(valueKindOf(name))) continue;
    const s = session(room);
    const resolved = resolve(figure, s, statesOf(figure, s)[0]);
    if (resolved.refuse) continue;
    const planned = revealPlan(resolved);
    const laid = layout([resolved], { room, plan: planned.length ? planned : simplePlan(resolved) });
    if (laid.refuse) continue;
    const keys = resolved.parts.filter((p) => p.kind !== "title" && laid.parts[p.key]?.items?.length).map((p) => p.key);
    if (!keys.length) continue;
    for (const kind of FIGURE.closed.mark) {
      const rule = FIGURE.marks[kind];
      const text = (n, i) => "some words to say".repeat(4).slice(i % 3, (i % 3) + n).trim();
      const marks = Array.from({ length: rule.keeps }, (_, i) => {
        const spread = Math.floor((i * keys.length) / rule.keeps);
        const mark = { id: `m${i}`, kind, at: ["0"], targets: [[keys[spread]]], hidden: false };
        if (rule.to) mark.to = [keys[Math.min(keys.length - 1, spread + 1)]];
        if (rule.text) mark.words = text(rule.text, i);
        if (kind === "highlight") mark.tone = "good";
        return mark;
      });
      const placed = placeMarks(laid, marks, { room });
      out.push({ name, kind, laid, markItems: placed.items, refused: placed.refused.length });
    }
  }
  return out;
}

/** The kind of value a stress figure's name says. */
export const valueKindOf = (name) => Object.keys(VALUES).find((k) => name.split(" ").includes(k)) ?? "?";

async function main(argv) {
  const take = (flag) => argv.flatMap((a, i) => (a === flag ? [argv[i + 1]] : []));
  const rooms = (take("--rooms")[0] ?? "lesson").split(",");
  const svg = take("--svg")[0];
  const defectsFile = take("--defects")[0];
  const only = take("--only")[0];
  const reports = [];
  const refused = [];
  if (svg) mkdirSync(svg, { recursive: true });
  for (const room of rooms) {
    for (const { name, form, figure, session: s } of stressFigures()) {
      if (only && !name.includes(only)) continue;
      const out = await runOne(figure, s(room), room);
      if (!out.laid) {
        refused.push(`${room} ${name}: ${out.stage} ${out.code}`);
        continue;
      }
      const { counts, found } = defectsOf(out.laid, out.markItems);
      reports.push({ room, source: name, form, value: valueKindOf(name), counts, found, problems: out.problems.map((p) => p.code) });
      if (svg) writeFileSync(path.join(svg, `${room}-${name.replace(/ /g, "_")}.svg`), svgOf(out.laid, out.markItems));
    }
  }
  console.log(`${reports.length} laid, ${refused.length} not laid`);
  for (const r of refused) console.log(`  ${r}`);
  for (const room of rooms) {
    console.log(`\n${room} by form (clean/figures, then count in figures):`);
    console.log(summaryLines(summarize(reports.filter((r) => r.room === room))).join("\n"));
    console.log(`${room} by value:`);
    console.log(summaryLines(summarize(reports.filter((r) => r.room === room).map((r) => ({ ...r, form: r.value })))).join("\n"));
  }
  if (defectsFile) writeFileSync(defectsFile, JSON.stringify(reports, null, 1));
  if (argv.includes("--marks")) {
    // Faults a mark brings: those at a mark's part, or naming one.
    const counts = {};
    let refused = 0;
    for (const { name, kind, laid, markItems, refused: r } of await markSweep({ room: rooms[0] })) {
      refused += r;
      for (const f of defectsOf(laid, markItems).found) {
        if (!f.at.startsWith("mark:") && !f.hint.includes("mark:")) continue;
        const key = `${kind} ${f.kind}`;
        counts[key] = (counts[key] ?? 0) + 1;
        if (svg && f.kind === "mark-covers-words") writeFileSync(path.join(svg, `marks-${kind}-${name.replace(/ /g, "_")}.svg`), svgOf(laid, markItems));
      }
    }
    console.log(`\nmarks on every form (${refused} refused for room):`);
    for (const [k, n] of Object.entries(counts).sort()) console.log(`  ${k} ${n}`);
  }
}

if (process.argv[1] && path.resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  main(process.argv.slice(2)).catch((error) => {
    console.error(error.stack ?? error.message);
    process.exit(1);
  });
}
