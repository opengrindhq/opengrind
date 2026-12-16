// What a builder is given, checked against the type of its value (formats/figure.json builder; formats/types.json is).
//
// The reference reading checks every from before it builds: the value a from's each or root reads has a shape that the
// question's types say (a list of numbers, an object of a class with its places, a row of a table), and every path the from
// reads into an item must lead somewhere in that shape. A hidden object is refused whole. This is that check, step for step
// with jobs/verify/figure_format.py builder_problems. It knows no type by name: types.json says what each one is.

import { figure as RULES } from "./formats.js";
import { typeRow } from "./types.js";
import { STEP, refsIn } from "./values.js";

const ANY = { k: "any" };
const PLACEHOLDER = new RegExp(RULES.placeholders.pattern, "u");
/** The places of an item the engine gives it (figure.json placeholders.scopes.item). */
const ITEM_PLACES = new Set(["$at", "$key", "$call", "$out", "$kids", "$by"]);

class Lookup extends Error {}
const nowhere = (why) => {
  throw new Lookup(why);
};

/** What a value of a type is: {k: number, text, truth, nothing, any, hidden, list, row or object}. */
export function shapeOf(name, columns = null) {
  if (name === "row") return { k: "row", columns };
  const { row, inner } = typeRow(name);
  const fill = (t) => (inner === null ? t : t.replace(/\bT\b/g, inner));
  const is = row.is;
  if (typeof is === "string") return { k: is };
  if (is && Object.hasOwn(is, "list")) return { k: "list", of: fill(is.list), columns };
  return { k: "object", class: is.class, places: Object.fromEntries(Object.entries(is.places ?? {}).map(([p, t]) => [p, fill(t)])), columns };
}

/** The shape of a value at hand: one somebody gave. */
function shapeFrom(value) {
  if (value === null || value === undefined) return { k: "nothing" };
  if (typeof value === "boolean") return { k: "truth" };
  if (typeof value === "number") return { k: "number" };
  if (typeof value === "string") return { k: "text" };
  if (Array.isArray(value)) return { k: "list", items: value.map(shapeFrom) };
  return { k: "map", entries: Object.fromEntries(Object.entries(value).map(([key, v]) => [key, shapeFrom(v)])) };
}

const innerOf = (shape, what) => (typeof what === "string" ? shapeOf(what, shape.columns ?? null) : what);

const named = (shape) =>
  ({ object: `a ${shape.class}`, row: "a row of a table", list: "a list", map: "a map", nothing: "nothing", hidden: "an object the question provides" })[shape.k] ?? `a ${shape.k}`;

/** The shapes of the items a collection holds. */
function members(shape) {
  if (shape.k === "list") return shape.items ?? [innerOf(shape, shape.of)];
  if (shape.k === "map") return Object.values(shape.entries);
  if (shape.k === "text") return [{ k: "text" }];
  return [shape];
}

/** A shape as a key that two equal shapes share, whatever order their fields were written in. */
function keyOf(value) {
  if (Array.isArray(value)) return `[${value.map(keyOf).join(",")}]`;
  if (value && typeof value === "object") return `{${Object.keys(value).sort().map((k) => `${JSON.stringify(k)}:${keyOf(value[k])}`).join(",")}}`;
  return JSON.stringify(value ?? null);
}

/** The shape one step of a path leads to; Lookup says why there is none. */
function stepShape(shape, step) {
  const k = shape.k;
  if (k === "any") return ANY;
  if (step === "$len" || step === "$last") {
    if (["list", "map", "text", "row"].includes(k)) return { k: "number" };
    nowhere(`${named(shape)} has no count`);
  }
  let name = step;
  if (step[0] === "[") {
    const quoted = step[1] === '"';
    const key = quoted ? step.slice(2, -2) : step.slice(1, -1);
    if (k === "list" && !quoted) {
      if (!shape.items) return innerOf(shape, shape.of);
      const at = /^-?\d+$/.test(key) ? Number(key) : null;
      if (at !== null && !(-shape.items.length <= at && at < shape.items.length)) nowhere(`a list of ${shape.items.length} has no place ${at}`);
      if (at !== null) return shape.items[at < 0 ? shape.items.length + at : at];
      return new Set(shape.items.map(keyOf)).size === 1 ? shape.items[0] : ANY;
    }
    if (k === "text" && !quoted) return { k: "text" };
    if (k === "row" && !quoted) return ANY;
    if (!quoted) nowhere(`${named(shape)} has no positions`);
    name = key;
  }
  if (k === "object") {
    if (Object.hasOwn(shape.places, name)) return innerOf(shape, shape.places[name]);
    nowhere(`${named(shape)} has no place named ${name}; it has ${Object.keys(shape.places).join(", ")}`);
  }
  if (k === "row") {
    if (shape.columns === null || shape.columns === undefined || shape.columns.includes(name)) return ANY;
    nowhere(`the table has no column named ${name}; it has ${shape.columns.join(", ")}`);
  }
  if (k === "map") {
    if (Object.hasOwn(shape.entries, name)) return shape.entries[name];
    nowhere(`the map has no key ${name}; it has ${Object.keys(shape.entries).slice(0, 8).join(", ")}`);
  }
  nowhere(`${named(shape)} has no place named ${name}`);
}

const pathShape = (shape, steps) => steps.reduce(stepShape, shape);

/** A place of an item, from a path with no braces or from a placeholder that starts with a dot. */
const itemSteps = (path) => path.replace(/^\.+/, "").match(STEP) ?? [];

/** Where a path into an item leads. $at, $key, $call, $out, $kids and $by are the engine's own places. */
function itemShape(shape, steps) {
  if (steps.length && ITEM_PLACES.has(steps[0])) return pathShape({ $at: { k: "number" }, $call: { k: "text" } }[steps[0]] ?? ANY, steps.slice(1));
  return pathShape(shape, steps);
}

/** The shape of what a placeholder with a scope reads, from the question's types and the values given; ANY where only a run can tell. */
function boundShape(ref, data, context) {
  const steps = ref.match(STEP) ?? [];
  const [scope, ...after] = steps;
  let rest = after;
  let shape;
  if (scope === "in" && rest.length) {
    if (Object.hasOwn(context.tables, rest[0])) shape = shapeOf("table", context.tables[rest[0]]);
    else if (Object.hasOwn(context.params, rest[0])) shape = shapeOf(context.params[rest[0]]);
    else return ANY;
    rest = rest.slice(1);
  } else if (scope === "out") {
    if (!Object.keys(context.tables).length) return ANY;
    // A question whose test data is tables answers with a table.
    const expected = context.tests[data.test]?.expected;
    shape = shapeOf("answer", expected && typeof expected === "object" && !Array.isArray(expected) ? (expected.columns ?? null) : null);
  } else if (scope === "given" && rest.length && Object.hasOwn(data.given ?? {}, rest[0])) {
    shape = shapeFrom(data.given[rest[0]]);
    rest = rest.slice(1);
  } else if (scope === "given" && rest.length && (data.derive ?? []).some((d) => d.name === rest[0])) {
    shape = { k: "number" };
    rest = rest.slice(1);
  } else return ANY;
  return pathShape(shape, rest.map((step) => (/^\[(?:[A-Za-z_]\w*|\.(?:\$at)?)\]$/.test(step) ? "[0]" : step)));
}

/** Every shape an item of a builder may have: the items of each or root, and what its links lead to. */
function reached(shape, spec) {
  const found = [];
  const queue = "each" in spec || shape.k === "list" ? [...members(shape)] : [shape];
  const seen = new Set();
  while (queue.length) {
    const item = queue.shift();
    const mark = keyOf(item);
    if (seen.has(mark)) continue; // the type table is finite, so the walk ends by itself
    seen.add(mark);
    found.push(item);
    for (const link of spec.links ?? []) {
      if (link.arrow || link.back) continue;
      let target;
      try {
        target = itemShape(item, itemSteps(link.at));
      } catch (error) {
        if (error instanceof Lookup) continue;
        throw error;
      }
      const next = target.k === "list" || target.k === "map" ? members(target) : [target];
      queue.push(...next.filter((m) => ["object", "map", "list", "any", "row"].includes(m.k)));
    }
  }
  return found;
}

/** Every place of an item a builder reads: [field, steps, as written]. */
function builderPaths(spec) {
  const out = [];
  for (const field of ["mark", "key"]) if (typeof spec[field] === "string") out.push([field, itemSteps(spec[field]), spec[field]]);
  for (const path of spec.pick ?? []) out.push(["pick", itemSteps(path), path]);
  for (const link of spec.links ?? []) out.push(["links", itemSteps(link.at), link.at]);
  const texts = ["label", "value", "tone", "edge"].filter((f) => typeof spec[f] === "string").map((f) => [f, spec[f]]);
  for (const link of spec.links ?? []) if (typeof link.label === "string") texts.push(["links", link.label]);
  for (const [field, text] of texts) {
    for (const ref of refsIn(text)) if (ref[0] === "." && PLACEHOLDER.test(ref)) out.push([field, itemSteps(ref), `{{${ref}}}`]);
  }
  return out;
}

/** The question a session holds, as the check reads it: its parameters' and tables' types, and its example's answer. */
export function contextOf(session) {
  const facts = session?.facts;
  if (!facts) return null;
  const example = facts.example ?? null;
  return {
    params: Object.fromEntries((facts.params ?? []).map((p) => [p.name, p.type])),
    tables: Object.fromEntries((facts.tables ?? []).map((t) => [t.name, t.columns])),
    tests: example ? { [example.id]: { expected: example.out } } : {},
  };
}

/**
 * Why a from may not be built from its value, as [code, at, hint], or null. A from that names a reading (from.read) reads
 * its value into objects with other places, so its paths are read again when it is built and a place with no value leaves
 * its part absent (R4): only a hidden value is refused there.
 */
export function builderProblem(spec, at, data, context) {
  const text = spec.each ?? spec.root;
  if (typeof text !== "string") return null;
  const [ref] = refsIn(text);
  if (ref === undefined || !PLACEHOLDER.test(ref) || ref[0] === ".") return null;
  let shape;
  try {
    shape = boundShape(ref, data ?? {}, context ?? { params: {}, tables: {}, tests: {} });
  } catch (error) {
    if (error instanceof Lookup) return null; // the placeholder itself is refused where every placeholder is read
    throw error;
  }
  if (shape.k === "hidden") return ["no-right", at, `{{${ref}}} is an object the question provides: its state is hidden, so nothing is made from it`];
  if (spec.read) return null;
  const items = reached(shape, spec);
  for (const [field, steps, written] of builderPaths(spec)) {
    const reasons = [];
    let reads = false;
    for (const item of items) {
      try {
        itemShape(item, steps);
        reads = true;
        break;
      } catch (error) {
        if (!(error instanceof Lookup)) throw error;
        reasons.push(error.message);
      }
    }
    if (!reads && reasons.length) return ["unbound-name", at, `${field}: ${written} reads nothing in an item of {{${ref}}}: ${reasons[0]}`];
  }
  return null;
}
