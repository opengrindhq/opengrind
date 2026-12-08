// A test helper: the Resolved of a figure written out by hand, for a row, a grid, a card or a scene
// of them, so a test can make a figure of any size. It writes parts the way plan section 3.5 says
// the reference does: keys are ids or "<list path>#<i>", paths are JSON pointers, groups follow
// reveal. It reads no placeholder and no from: the figures a test writes have none.

import { existsSync, readFileSync, readdirSync } from "node:fs";
import path from "node:path";
import { fileURLToPath } from "node:url";

import { figure as FIGURE } from "../../../src/engine/formats.js";
import { layout, moduleFor } from "../../../src/engine/layout/index.js";
import { resolvedIn, simplePlan } from "../../tools/laid-svg.mjs";

/** The Resolved of `figure`; `marks` are resolved marks the test writes, targets as keys. */
export function resolvedOf(figure, marks = []) {
  const groups = (figure.reveal ?? [{ id: "first" }]).map((g) => ({ id: g.id, ...(g.label ? { label: g.label } : {}), each: g.each === true }));
  const groupOf = (id) => Math.max(0, groups.findIndex((g) => g.id === id));
  const parts = [];
  const add = (part, reveal) => parts.push({ names: [], hangs: [], ...part, group: groupOf(reveal), order: parts.length });
  if (figure.title) add({ key: "/title", path: "/title", kind: "title" });
  if (Array.isArray(figure.figures)) figure.figures.forEach((child, i) => partsOf(child, `/figures/${i}`, add));
  else partsOf(figure, "", add);
  for (const part of parts) part.names.sort();
  return { figure, groups, parts, marks };
}

function partsOf(figure, root, add) {
  if (root && figure.title) add({ key: `${root}/title`, path: `${root}/title`, kind: "title" });
  const keyOf = (item, list, i) => item?.id ?? `${list}#${i}`;
  if (figure.form === "row") {
    figure.row.strips.forEach((strip, i) => {
      const key = keyOf(strip, `${root}/row/strips`, i);
      add({ key, path: `${root}/row/strips/${i}`, kind: "strip", names: [key] }, strip.reveal);
      strip.cells.forEach((cell, j) => {
        add({ key: keyOf(cell, `${root}/row/strips/${i}/cells`, j), path: `${root}/row/strips/${i}/cells/${j}`, kind: "cell", names: [String(j)], hangs: [key], parent: key }, cell.reveal ?? strip.reveal);
      });
    });
  } else if (figure.form === "grid") {
    const g = figure.grid;
    (g.columns ?? []).forEach((_, j) => add({ key: `${root}/grid/columns#${j}`, path: `${root}/grid/columns/${j}`, kind: "heading", names: [`*/${j}`] }));
    (g.rows ?? []).forEach((_, i) => add({ key: `${root}/grid/rows#${i}`, path: `${root}/grid/rows/${i}`, kind: "heading", names: [`${i}/*`] }));
    g.cells.forEach((row, i) => {
      const key = `${root}/grid/cells#${i}`;
      add({ key, path: `${root}/grid/cells/${i}`, kind: "gridrow", names: [`${i}/*`] });
      row.forEach((_, j) => add({ key: `${root}/grid/cells/${i}#${j}`, path: `${root}/grid/cells/${i}/${j}`, kind: "gridcell", names: [`${i}/${j}`], hangs: [key], parent: key }));
    });
  } else if (figure.form === "card") {
    const name = figure.card.items ? "items" : "lines";
    figure.card[name].forEach((line, i) => add({ key: keyOf(line, `${root}/card/${name}`, i), path: `${root}/card/${name}/${i}`, kind: name === "items" ? "carditem" : "cardline", names: [String(i)] }, line.reveal));
  } else {
    throw new Error(`written: no parts for form ${figure.form}`);
  }
}

/** The reveal plan a layout is given in these tests: revealPlan's rule. */
export const planOf = simplePlan;

/** A resolved mark of `kind` on `keys` (one address), with `to` for a bracket or an arrow. */
export function markOn(id, kind, keys, { to, words, tone } = {}) {
  const mark = { id, kind, at: keys.map(() => "0"), targets: keys.map((k) => [k]), hidden: false };
  if (to) mark.to = to;
  if (words !== undefined) mark.words = words;
  if (tone) mark.tone = tone;
  return mark;
}

/** formats/figure.json's limit `id` for `room`. */
export const limit = (id, room) => FIGURE.limits.list.find((l) => l.id === id)[room];

/** formats/figure.json's numbers for a mark kind: targets, text, keeps. */
export const markRule = (kind) => FIGURE.marks[kind];

/** Neutral words of `n` characters, made of short words, never a number. */
export function words(n, seed = 0) {
  const pool = ["red", "blue", "green", "small", "large", "near", "far", "left", "right", "upper", "lower", "plain"];
  let out = "";
  for (let i = seed; out.length < n; i += 1) out += (out ? " " : "") + pool[i % pool.length];
  return out.slice(0, n).trimEnd().padEnd(n, "x");
}

// ---------------------------------------------------------------------------------------------
// What every test of this package lays out: the resolved fixtures, and the conformance set's
// resolve cases when they are there (OPENGRIND_CONFORMANCE, default jobs/verify/conformance).


const here = path.dirname(fileURLToPath(import.meta.url));
const FIXTURES = path.resolve(here, "../fixtures/resolved");
const CONFORMANCE = process.env.OPENGRIND_CONFORMANCE ?? path.resolve(here, "../../../../../jobs/verify/conformance");

const readAll = (dir) =>
  existsSync(dir)
    ? readdirSync(dir, { recursive: true }).map(String).filter((f) => f.endsWith(".json")).sort().flatMap((f) => resolvedIn(JSON.parse(readFileSync(path.join(dir, f), "utf8"))).map((r, i) => ({ name: `${f}#${i}`, resolved: r })))
    : [];

/** The resolved fixtures and examples laid out by `modules` (layout module names). */
export function resolvedFor(modules) {
  const want = new Set(modules);
  return [...readAll(FIXTURES).map((c) => ({ ...c, name: `fixture ${c.name}` })), ...readAll(path.join(CONFORMANCE, "resolve")).map((c) => ({ ...c, name: `example ${c.name}` }))].filter((c) => want.has(moduleFor(c.resolved.figure)));
}

/** A Resolved laid out in `room` with the plan revealPlan's rule gives. */
export function layOut(resolved, room, extra = {}) {
  const list = Array.isArray(resolved) ? resolved : [resolved];
  return layout(list, { room, plan: planOf(list[0]), ...extra });
}

export const ROOMS = ["page", "lesson", "interview"];

/**
 * What a test of every fixture and example gates on. A hand-written fixture must be clean. A
 * conformance example holds figures made at each limit, and the size limits are first guesses
 * (plan section 5), so for those too-big is counted, not gated: overlap and clipped still fail.
 */
export const tooBig = new Map();
export function gate(problems, name, room) {
  if (!name.startsWith("example")) return problems;
  for (const p of problems.filter((p) => p.code === "too-big")) tooBig.set(`${room} ${name}`, `${p.have} > ${p.limit}`);
  return problems.filter((p) => p.code !== "too-big");
}
