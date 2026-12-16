// Values: placeholders filled from a state, and a value shown as a text (package P3).
//
// formats/figure.json placeholders and formats/types.json text are the rules. A value here is what
// types.js reads a stored value into: a number, a text, true or false, null, a list (an array), a map
// (a plain object), an object of a class (Obj) or a row of a table (Row).

import { figure as RULES } from "./formats.js";

/** One step of a path: a name, a position, a quoted key, a looked-up name or the item's own place. */
export const STEP = /\$?\w+|\[-?\d+\]|\["[^"\]]*"\]|\[[A-Za-z_]\w*\]|\[\.(?:\$at)?\]/g;
/** A placeholder inside a text. */
export const BRACES = /\{\{([^{}]*)\}\}/g;
const PLACEHOLDER = new RegExp(RULES.placeholders.pattern, "u");
const SCOPES = new Set(["in", "out", "run", "was", "given"]);

/** No value: a path that leads nowhere. A text shows it as empty; a part made from it is absent (R4). */
export const NONE = Symbol("none");

/** An object of a class: a node of a tree, a list or a graph, read from a test's value (types.js). */
export class Obj {
  constructor(cls, places = {}, pos = null, hidden = false) {
    this.cls = cls;
    this.places = places;
    this.pos = pos;
    this.hidden = hidden;
  }
}

/**
 * Values of a run (run.js): each list, set, map and object a trace made, by its trace id ("o3"); each node of the calls
 * tree ({{run.$calls}}), by its call's index; and the lists that are sets. A part made from one of them says which place
 * it was made from, so $wrote and $read reach it, and a mark can name the part made from an object.
 */
export const RUN_IDS = new WeakMap();
export const CALL_IDS = new WeakMap();
export const SETS = new WeakSet();

/** A row of a table: it answers to a position and to a column's name. */
export class Row {
  constructor(columns, cells, pos = null) {
    this.columns = columns;
    this.cells = cells;
    this.pos = pos;
  }
}

/** A refusal: formats/figure.json refusal.shape. */
export class Refusal extends Error {
  constructor(code, at, hint, extra = {}) {
    super(hint);
    this.refuse = { code, at, hint, ...extra };
  }
}

export const refuse = (code, at, hint, extra) => {
  throw new Refusal(code, at, hint, extra);
};

/** Runs fn and turns a thrown Refusal into {refuse}. */
export function caught(fn) {
  try {
    return fn();
  } catch (error) {
    if (error instanceof Refusal) return { refuse: error.refuse };
    throw error;
  }
}

/**
 * A number as a text (figure.json placeholders.shown, R10): the shortest digits that read back as the
 * same number, in positional form and never with an exponent. A whole number of any size is an
 * integer, minus zero is 0, NaN is empty and infinity keeps types.json's sign.
 */
export function numberText(value) {
  if (Number.isNaN(value)) return "";
  if (value === Infinity) return "∞";
  if (value === -Infinity) return "-∞";
  if (Number.isInteger(value)) return BigInt(value).toString();
  const written = String(value);
  const e = written.indexOf("e");
  if (e < 0) return written;
  const sign = written[0] === "-" ? "-" : "";
  const mantissa = written.slice(sign.length, e);
  const exponent = Number(written.slice(e + 1));
  const [whole, fraction = ""] = mantissa.split(".");
  const digits = whole + fraction;
  const point = whole.length + exponent;
  if (point <= 0) return `${sign}0.${"0".repeat(-point)}${digits}`;
  if (point >= digits.length) return sign + digits + "0".repeat(point - digits.length);
  return `${sign}${digits.slice(0, point)}.${digits.slice(point)}`;
}

/**
 * An estimate as a text (figure.json placeholders.estimates): numberText, with a whole part of five
 * digits or more grouped in threes by commas, and of four when the figure shows a grouped estimate (grouped). Anything but
 * a finite number is shown as shown() shows it.
 */
export function estimateText(value, grouped = false) {
  if (typeof value !== "number") return shown(value);
  const text = numberText(value);
  const m = /^(-?)([0-9]+)(\.[0-9]+)?$/.exec(text);
  if (!m || m[2].length < (grouped ? 4 : 5)) return text;
  return m[1] + m[2].replace(/\B(?=(?:[0-9]{3})+$)/g, ",") + (m[3] ?? "");
}

/**
 * Whether a figure shows a grouped estimate (figure.json placeholders.estimates): a placeholder anywhere in it names an
 * estimate whose whole part has five digits or more. A scene is one figure.
 */
export function estimatesGrouped(doc, estimates) {
  const texts = (x) => (typeof x === "string" ? [x] : Array.isArray(x) ? x.flatMap(texts) : x && typeof x === "object" ? Object.values(x).flatMap(texts) : []);
  return texts(doc).some((text) =>
    [...text.matchAll(BRACES)].some(([, ref]) => {
      const value = namesEstimate(ref) && Object.hasOwn(estimates ?? {}, ref) ? estimates[ref] : undefined;
      return typeof value === "number" && estimateText(value).includes(",");
    }),
  );
}

/** Whether a placeholder names an estimate: one name with no scope (figure.json placeholders.scopes.none). */
export function namesEstimate(ref) {
  if (ref.startsWith(".")) return false;
  const steps = stepsOf(ref);
  return steps.length === 1 && !SCOPES.has(steps[0]);
}

/**
 * A placeholder's value as a text in words: an estimate's as the page writes it, unit and all, when values.estimateTexts has
 * it, else as estimateText writes it, grouped as its figure's state says; any other's as shown (figure.json placeholders.estimates).
 */
export function textOf(ref, value, state, around = null) {
  if (!namesEstimate(ref)) return typeof value === "number" && groupable(ref, around) ? estimateText(value) : shown(value);
  const texts = state?.estimateTexts ?? {};
  if (value !== NONE && Object.hasOwn(texts, ref) && typeof texts[ref] === "string") return texts[ref];
  return typeof value === "number" ? estimateText(value, Boolean(state?.grouped)) : shown(value);
}

/** The last word of a name that makes a number a code, not an amount (figure.json placeholders.grouped). */
const CODE_WORDS = new Set(["id", "ids", "code", "codes", "key", "hash", "seed", "year", "port", "zip", "pin", "phone", "version", "serial", "token", "uuid", "isbn"]);

/**
 * Whether a number a placeholder writes may have thousands separators (figure.json placeholders.grouped): not when the
 * name it reads ends in a word of CODE_WORDS or is a position ($at, $key, $call, $last), and not when the words
 * round it make a code with it ("user-48213", "v12345", "id:12345"). around is {text, start, end} of the placeholder in
 * its text, or null when it is the whole text.
 */
export function groupable(ref, around = null) {
  const last = ref.replace(/\[[^\]]*\]/g, "").split(".").pop();
  if (last.startsWith("$")) return last === "$len";
  if (CODE_WORDS.has(last.replace(/([a-z0-9])([A-Z])/g, "$1_$2").toLowerCase().split("_").pop())) return false;
  if (!around) return true;
  const { text, start, end } = around;
  const [b, b2, a, a2] = [text[start - 1] ?? "", text[start - 2] ?? "", text[end] ?? "", text[end + 1] ?? ""];
  const alnum = /[A-Za-z0-9]/;
  if (/[A-Za-z0-9_#@:/]/.test(b) || (/[-.]/.test(b) && alnum.test(b2))) return false;
  return !(/[A-Za-z0-9_#@:]/.test(a) || (/[-.]/.test(a) && alnum.test(a2)));
}

/** A value as a text: formats/types.json text. */
export function shown(value) {
  if (value === NONE || value === null || value === undefined) return "";
  if (typeof value === "boolean") return value ? "true" : "false";
  if (typeof value === "number") return numberText(value);
  if (typeof value === "string") return value;
  if (value instanceof Obj) return value.cls;
  if (value instanceof Row) return "[" + value.cells.map(shown).join(", ") + "]";
  if (Array.isArray(value)) return "[" + value.map(shown).join(", ") + "]";
  if (value instanceof Map) return "{" + [...value].map(([k, v]) => `${shown(k)}: ${shown(v)}`).join(", ") + "}";
  if (typeof value === "object") return "{" + Object.entries(value).map(([k, v]) => `${k}: ${shown(v)}`).join(", ") + "}";
  return String(value);
}

/** Whether the inside of braces is a placeholder of the grammar (and not a literal such as {{4}}). */
export const isPlaceholder = (ref) => PLACEHOLDER.test(ref);

/** The steps of a path. */
export const stepsOf = (path) => path.match(STEP) ?? [];

/** Whether a text is exactly one placeholder; its inside, or null. */
export function soleRef(text) {
  if (typeof text !== "string") return null;
  const match = /^\{\{([^{}]*)\}\}$/.exec(text);
  return match ? match[1] : null;
}

/** The insides of every placeholder in a text. */
export const refsIn = (text) => (typeof text === "string" ? [...text.matchAll(BRACES)].map((m) => m[1]) : []);

/** Whether a placeholder reads the run: a run., was. scope, or a looked-up name (R3). */
export function readsRun(ref) {
  const steps = stepsOf(ref);
  if (steps[0] === "run" || steps[0] === "was") return true;
  return steps.some((step) => /^\[[A-Za-z_]\w*\]$/.test(step));
}

/** Items a value holds, each with its key (figure.json builder.each; R8 for numbers). */
export function held(value) {
  if (typeof value === "number") {
    if (Number.isInteger(value) && value >= 0) {
      const n = Math.min(value, RULES.limits.general.list + 1);
      return Array.from({ length: n }, (_, i) => [i, i + 1]);
    }
    return [[null, value]];
  }
  if (value instanceof Row) return value.cells.map((cell, i) => [i, cell]);
  if (value instanceof Obj || value === null || value === NONE) return [[null, value]];
  if (Array.isArray(value)) return value.map((item, i) => [i, item]);
  if (value instanceof Map) return [...value];
  if (typeof value === "string") return [...value].map((ch, i) => [i, ch]);
  if (typeof value === "object") return Object.entries(value);
  return [[null, value]];
}

/** How many items a collection holds, for $len and $last; NONE when it holds none. */
function size(value) {
  if (value instanceof Row) return value.cells.length;
  if (Array.isArray(value)) return value.length;
  if (typeof value === "string") return [...value].length;
  if (value instanceof Map) return value.size;
  if (value && typeof value === "object" && !(value instanceof Obj)) return Object.keys(value).length;
  return NONE;
}

/** One step from a value. NONE when it leads nowhere. key is the step already read as a key. */
function stepInto(value, key) {
  if (value === NONE || value === null || value === undefined) return NONE;
  if (typeof key === "number") {
    const list = value instanceof Row ? value.cells : Array.isArray(value) ? value : typeof value === "string" ? [...value] : null;
    if (!list) return NONE;
    const at = key < 0 ? list.length + key : key;
    return at >= 0 && at < list.length ? list[at] : NONE;
  }
  if (value instanceof Obj) return Object.hasOwn(value.places, key) ? value.places[key] : NONE;
  if (value instanceof Map) {
    // A map of a run keeps its keys as the trace wrote them: a number, a text or a list of them.
    if (value.has(key)) return value.get(key);
    for (const [k, v] of value) if (shown(k) === shown(key)) return v;
    return NONE;
  }
  if (value instanceof Row) {
    const at = value.columns ? value.columns.indexOf(key) : -1;
    return at >= 0 ? value.cells[at] : NONE;
  }
  if (typeof value === "object" && !Array.isArray(value)) return Object.hasOwn(value, key) ? value[key] : NONE;
  return NONE;
}

/**
 * A path from a value. item and at are the item of a from and its position, for [.] and [.$at]. A looked-up name is the
 * value a variable of the run holds at the step shown (lookup); with no run it is refused (R3).
 */
export function follow(value, steps, { item, at, where = "data.run", lookup } = {}) {
  for (const step of steps) {
    if (value === NONE) return NONE;
    if (step === "$len" || step === "$last") {
      const n = size(value);
      if (n === NONE) return NONE;
      value = step === "$len" ? n : n - 1;
      continue;
    }
    let key;
    if (step === "[.]") key = keyOf(item);
    else if (step === "[.$at]") key = at;
    else if (/^\[-?\d+\]$/.test(step)) key = Number(step.slice(1, -1));
    else if (step.startsWith('["')) key = step.slice(2, -2);
    else if (step.startsWith("[")) {
      if (!lookup) refuse("unbound-name", where, "this board has no run: a looked-up name needs one");
      const looked = lookup(step.slice(1, -1));
      if (looked === NONE) return NONE;
      key = keyOf(looked);
    }
    else key = step;
    value = stepInto(value, key);
  }
  return value;
}

/** A value used as a key: a whole number stays a position, anything else is its text. */
const keyOf = (value) => (typeof value === "number" && Number.isInteger(value) ? value : shown(value));

/**
 * What a placeholder reads. ctx: {state, item, key, at, where}. state holds in, out, given and
 * estimates (state.js). Throws unbound-name when the name does not exist; NONE when it has no value.
 */
export function valueOf(ref, ctx) {
  const where = ctx.where ?? "";
  if (!PLACEHOLDER.test(ref)) refuse("bad-text", where, `{{${ref}}} is not a placeholder`);
  if (ref.startsWith(".")) {
    if (!ctx.hasItem) refuse("unbound-name", where, `{{${ref}}} reads an item outside a from`);
    const steps = stepsOf(ref.slice(1));
    if (steps[0] === "$at") return follow(ctx.at, steps.slice(1), ctx);
    if (steps[0] === "$key") return follow(ctx.key === undefined ? NONE : ctx.key, steps.slice(1), ctx);
    if (steps[0] && ["$call", "$out", "$kids", "$by"].includes(steps[0]) && !ctx.state?.run) refuse("unbound-name", "data.run", "this board has no run");
    return follow(ctx.item, steps, withLookup(ctx));
  }
  const steps = stepsOf(ref);
  const scope = steps[0];
  const state = ctx.state ?? {};
  if (readsRun(ref)) {
    const run = state.run;
    if (!run) refuse("unbound-name", "data.run", "this board has no run: draw the value from a test instead");
    if (scope === "run" || scope === "was") return run.play.read(scope === "was" ? run.k - 1 : run.k, steps.slice(1), withLookup(ctx));
    ctx = withLookup(ctx);
  }
  if (!SCOPES.has(scope) || (steps.length === 1 && scope !== "out")) {
    if (steps.length !== 1) refuse("unbound-name", where, `{{${ref}}} names nothing`);
    const estimates = state.estimates ?? {};
    if (Object.hasOwn(estimates, scope)) return estimates[scope];
    // With no question at hand nothing names an estimate, and the reference fills it with nothing (R4).
    if (state.estimateNames === null || (state.estimateNames ?? []).includes(scope)) return NONE;
    refuse("unbound-name", where, `no estimate is named ${scope}`);
  }
  if (scope === "out") {
    if (state.out === undefined) refuse("unbound-name", where, "this figure has no test with an answer");
    return follow(state.out, steps.slice(1), ctx);
  }
  const name = steps[1];
  if (scope === "in") {
    const args = state.in;
    if (!args || !Object.hasOwn(args, name)) refuse("unbound-name", where, `the test has no argument named ${name}`);
    return follow(args[name], steps.slice(2), ctx);
  }
  const given = state.given ?? {};
  if (!Object.hasOwn(given, name)) refuse("unbound-name", where, `nothing is given by the name ${name}`);
  return follow(given[name], steps.slice(2), ctx);
}

/** A context whose looked-up names read the run at the step shown (placeholders.lookup). */
function withLookup(ctx) {
  const run = ctx.state?.run;
  if (!run || ctx.lookup) return ctx;
  return { ...ctx, lookup: (name) => run.play.read(run.k, [name]) };
}

/**
 * A text with its placeholders filled. A text that is exactly one placeholder gives
 * {value, text}; any other gives its text. Placeholders with no value give empty text (R4).
 */
export function fill(text, ctx) {
  if (typeof text !== "string" || !text.includes("{{")) return { text, value: NONE, sole: false };
  const sole = soleRef(text);
  if (sole !== null) {
    const value = valueOf(sole, ctx);
    return { text: textOf(sole, value, ctx.state), value, sole: true };
  }
  const out = text.replace(BRACES, (whole, ref, at) => textOf(ref, valueOf(ref, ctx), ctx.state, { text, start: at, end: at + whole.length }));
  return { text: out, value: NONE, sole: false };
}

/** Code points in a text. */
export const length = (text) => [...text].length;
