// The stored figure a see, put, note or picture cue makes (package P3; aligned with the reference
// reading, jobs/verify/figure_reading.py made, at integration).
//
// see draws a value of the test in view in the default drawing of its type (formats/types.json draw),
// or in a view (formats/cues.json views) with its alias written out. put draws values the voice chose,
// read by the type of the parameter of that name, or by the type its view names, under data.given.
// note is a card of a line or a few and picture a row of pictures from the library, their words under
// data.given. Each figure is what a writer would store: the builder holds paths into the data and
// the engine fills them when it resolves the figure.

import { cues as CUES, figure as RULES, types as TYPES } from "./formats.js";
import { NUMBER_WORDS } from "./builder.js";
import { needsRun, resolve } from "./resolve.js";
import { statesOf } from "./state.js";
import { typeRow } from "./types.js";
import { caught, refuse, shown } from "./values.js";

const objects = (o) => Object.fromEntries(Object.entries(o).filter(([, v]) => v && typeof v === "object" && !Array.isArray(v)));
const VIEWS = objects(CUES.views);
/** Every view a cue may name (formats/cues.json views). */
export const VIEW_NAMES = Object.freeze(Object.keys(VIEWS));
const ALIASES = objects(RULES.aliases);
const KEPT = new Set(RULES.identity.kept);
const UNKNOWN = TYPES.reading.unknown;
const has = (o, k) => o != null && Object.hasOwn(o, k);

/** A figure named after its data (cues.json reading.named): lowered, with _ as -; a name that is then no id, or a kept word, takes f-. */
export function idFromName(name) {
  let s = String(name).toLowerCase().replace(/_/g, "-").replace(/[^a-z0-9-]/g, "-").replace(/-+/g, "-").replace(/^-+|-+$/g, "");
  if (!/^[a-z][a-z0-9]*(?:-[a-z0-9]+)*$/.test(s) || KEPT.has(s)) s = `f-${s}`.replace(/-+$/, "");
  return s.slice(0, RULES.limits.names.id).replace(/-+$/, "");
}

/** Two JSON values alike: numbers by value, true and false apart from numbers, lists item by item, maps key by key. */
export function sameValue(a, b) {
  if (typeof a === "boolean" || typeof b === "boolean") return a === b;
  if (typeof a === "number" && typeof b === "number") return a === b;
  if (Array.isArray(a) || Array.isArray(b)) return Array.isArray(a) && Array.isArray(b) && a.length === b.length && a.every((x, i) => sameValue(x, b[i]));
  if (a && b && typeof a === "object" && typeof b === "object") {
    const [ka, kb] = [Object.keys(a).sort(), Object.keys(b).sort()];
    return ka.length === kb.length && ka.every((k, i) => k === kb[i] && sameValue(a[k], b[k]));
  }
  return a === b;
}

/**
 * figure.json engine.example: "own" for a figure that holds the question's example (a see of an argument or a table of the
 * test in view, or a put of the very values it gives), "other" for a put of other values under such a name, else null.
 */
export function exampleKind(verb, name, given, facts) {
  if (name === null || name === undefined) return null;
  const example = facts?.example ?? {};
  const argsOf = { ...(example.args ?? {}), ...Object.fromEntries(Object.entries(example.tables ?? {}).map(([n, t]) => [n, t.rows])) };
  if (!has(argsOf, name)) return null;
  if (verb === "see") return "own";
  return sameValue(given?.[name], argsOf[name]) ? "own" : "other";
}

/** The id the question's example keeps beside another example: its id with -example, cut as a mark id is. */
export const keptId = (id) => `${id}-example`.slice(0, RULES.limits.names.id).replace(/-+$/, "");

/** The type table's row for a type name; a view's type word (tree, linked) reads as its row (tree<T>, linked<T>). */
function rowOf(name) {
  const { row, inner } = typeRow(name);
  if (row === UNKNOWN && has(TYPES.types, `${name}<T>`)) return { row: TYPES.types[`${name}<T>`], inner: "any" };
  return { row, inner };
}

/** What a value of a type is: {k}, or a list with what it holds, or an object with its places. */
function shapeOf(name) {
  const { row, inner } = typeRow(name);
  const fill = (t) => (inner === null ? t : t.replace(/\bT\b/g, inner));
  const is = row.is;
  if (typeof is === "string") return { k: is };
  if (has(is, "list")) return { k: "list", of: fill(is.list) };
  return { k: "object", class: is.class, places: Object.fromEntries(Object.entries(is.places ?? {}).map(([p, t]) => [p, fill(t)])) };
}

const className = (name) => {
  const { row } = rowOf(name);
  return row.is && typeof row.is === "object" && has(row.is, "class") ? row.is.class : name;
};

/** The type of a value no signature types, from its shape. */
function guessType(value) {
  if (typeof value === "boolean") return "bool";
  if (typeof value === "number") return Number.isInteger(value) ? "int" : "double";
  if (typeof value === "string") return "string";
  if (value === null || value === undefined) return "void";
  if (Array.isArray(value) && value.length && value.every(Array.isArray)) return "grid<any>";
  if (Array.isArray(value)) return "list<any>";
  return "unknown";
}

/** The type a view names, as a row of the type table. */
function typeWord(view) {
  const t = view.type;
  if (t === undefined || t === null) return null;
  return has(TYPES.types, `${t}<T>`) ? `${t}<any>` : t;
}


/** A builder with <value> and <name> filled in (figure.json aliases). */
function withValue(spec, valueText, name = null) {
  let text = JSON.stringify(spec).replaceAll("<value>", () => valueText.replace(/"/g, '\\"'));
  if (name !== null && name !== undefined) text = text.replaceAll("<name>", () => name);
  return JSON.parse(text);
}

/** Moves read in beside a builder's root or each. */
function readAs(spec, stored) {
  const key = has(spec, "root") ? "root" : "each";
  const { [key]: first, ...rest } = spec;
  return { [key]: first, read: stored, ...rest };
}

/**
 * The form, style, series kind and builder a value is drawn with: the type's own drawing, or the view's. A view whose
 * form is the type's own keeps the type's builder; a view that names a type reads the value as that type; any other view
 * makes a part of each item.
 */
export function builderFor(typeName, view, valueText, name) {
  const { row } = rowOf(typeName);
  const draw = row.draw;
  if (!view) {
    if (!draw) refuse("bad-body", "name", `a value of type ${typeName} is never shown`);
    return [draw.form, draw.style, null, has(draw, "from") ? withValue(draw.from, valueText) : null];
  }
  const { form, style, series } = view;
  if (has(view, "alias")) return [form, style, series, withValue(ALIASES[view.alias], valueText, name)];
  if (draw && draw.form === form && has(draw, "from")) return [form, style ?? draw.style, series, withValue(draw.from, valueText)];
  const asType = typeWord(view);
  if (asType) {
    const other = rowOf(asType).row;
    const odraw = other.draw ?? {};
    if (odraw.form === form && has(odraw, "from")) {
      let spec = withValue(odraw.from, valueText);
      if ((other.stored ?? "plain") !== "plain" && (row.stored ?? "plain") === "plain") spec = readAs(spec, other.stored);
      return [form, style ?? odraw.style, series, spec];
    }
  }
  return [form, style, series, { each: valueText }];
}

/** A form's body holding one from. */
export function bodyFor(form, style, spec, fid, series) {
  const styled = style ? { style } : {};
  if (form === "row") return { ...styled, strips: [{ id: fid, from: spec }] };
  if (form === "grid" || form === "tree" || form === "network") return { ...styled, from: spec };
  if (form === "chart") {
    if (Array.isArray(spec.pick) && spec.pick.length === 2 && !series) return { bands: [{ id: fid, from: spec }] };
    return { series: [{ id: fid, kind: series || "line", from: spec }] };
  }
  if (form === "card") return { from: spec };
  return refuse("bad-body", "view", `nothing is drawn as a ${form} from a value`);
}

const WORDS = { null: null, true: true, false: false };

/** A cue's value as stored JSON: a number keeps its source text, a quoted text its text, a bare word is null, true, false or the word. */
function valueOfCue(v) {
  if (v.k === "n") return Number(v.t);
  if (v.k === "w") return has(WORDS, v.t) ? WORDS[v.t] : v.t;
  return v.t;
}

const viewNamed = (args) => {
  if (args.view === undefined || args.view === null) return null;
  const view = VIEWS[args.view];
  if (!view) refuse("bad-format", "view", `no view is named ${args.view}; the views are ${Object.keys(VIEWS).join(", ")}`);
  return view;
};

function seeFigure(args, facts, room) {
  const scope = args.scope ?? null;
  const name = args.name ?? null;
  const view = viewNamed(args);
  if (view && has(view, "alias") && needsRun(ALIASES[view.alias])) refuse("unbound-name", "data.run", "this view draws a run, and this board has no recorder");
  if (scope === "run" || scope === "was") refuse("unbound-name", "data.run", "this board has no recorder, so a variable of a run has no value");
  const example = facts.example;
  if (!example) refuse("unbound-name", "data.test", "this question has no example in view");
  const types = Object.fromEntries((facts.params ?? []).map((p) => [p.name, p.type]));
  const tables = Object.fromEntries((facts.tables ?? []).map((t) => [t.name, t.columns]));
  const argsOf = { ...(example.args ?? {}), ...Object.fromEntries(Object.entries(example.tables ?? {}).map(([n, t]) => [n, t.rows])) };
  if (scope === "given") refuse("unbound-name", "name", `nothing was given under the name ${name}`);
  if (scope === "out" && room === "interview") refuse("no-right", "out", "an interview shows an input and nothing else, never the expected answer");
  let text;
  let title;
  let typeName;
  if (scope === "out") {
    [text, title] = ["{{out}}", "out"];
    typeName = has(example, "tables") ? "answer" : guessType(example.out);
  } else {
    if (!has(argsOf, name) && !has(types, name) && !has(tables, name)) {
      if (scope === null) refuse("unbound-name", "data.run", `${name} is no argument of the test in view, and this board has no run to read it from`);
      refuse("unbound-name", "name", `the test has no argument named ${name}`);
    }
    [text, title] = [`{{in.${name}}}`, name];
    typeName = has(tables, name) ? "table" : types[name] || guessType(argsOf[name]);
  }
  const { row } = rowOf(typeName);
  if (row.stored === "hidden" && room === "interview") refuse("no-right", "name", "an interview never shows an object the question provides");
  const fid = args.named ?? idFromName(name ?? "out");
  const head = { format: 1, id: fid, made: "code", title };
  const shape = row !== UNKNOWN ? shapeOf(typeName) : { k: "any" };
  if (shape.k === "object" && !view) {
    // A value that is an object holding a table (an answer): drawn from that table, its list of texts as the headings.
    const places = Object.entries(shape.places);
    const rowsAt = places.find(([, t]) => t === "table")?.[0];
    const heads = places.find(([, t]) => t === "list<string>")?.[0];
    if (rowsAt) {
      const base = text.slice(2, -2);
      const grid = { style: "table", ...(heads ? { columns: [`{{${base}.${heads}}}`] } : {}), from: { each: `{{${base}.${rowsAt}}}` } };
      return { ...head, form: "grid", data: { test: example.id }, grid };
    }
  }
  if (row.stored === "hidden" && !view) return { ...head, form: "card", card: { lines: [{ text: className(typeName) }] } };
  const [form, style, series, spec] = builderFor(typeName, view, text, name);
  const value = name !== null && has(argsOf, name) ? argsOf[name] : example.out;
  let body;
  if (spec === null) {
    if (form !== "card") refuse("bad-body", "view", `a ${typeName} has no builder for a ${form}`);
    body = { items: [{ key: title, value: text }] };
  } else if (form === "card" && row.stored !== "hidden" && (value === null || typeof value !== "object")) {
    body = { items: [{ key: title, value: text }] };
  } else {
    body = bodyFor(form, style, spec, fid, series);
    if (view?.index && form === "row") body.index = true;
  }
  return { ...head, form, data: { test: example.id }, [form]: body };
}

const NOT_PUT = new Set(["records", "nested", "hidden", "table-rows", "call-sequence"]);
const ONE_VALUE = new Set(["number", "truth", "text", "nothing", "any"]);

function putFigure(args, facts) {
  const types = Object.fromEntries((facts.params ?? []).map((p) => [p.name, p.type]));
  // A table of the question, and no parameter, is its rows, drawn as see draws the table (cues.json put).
  const tables = new Set((facts.tables ?? []).map((t) => t.name).filter((name) => !has(types, name)));
  for (const name of tables) types[name] = "grid<any>";
  const view = viewNamed(args);
  const sets = args.sets ?? [];
  if (!sets.length) refuse("bad-format", "sets", "put needs a name and its values");
  // A view drawn as one row takes one row (cues.json verbs.put).
  if (view && view.form === "row" && !has(view, "alias")) {
    sets.forEach((entry, i) => {
      if (entry.rows.length > 1) refuse("bad-body", `sets[${i}]`, `as ${args.view} draws one row, and ${entry.name} has several: put each row under a name of its own, or draw them as grid or as table`);
    });
  }
  const { given, typed } = setValues(sets, types, view);
  const first = sets[0].name;
  const fid = args.named ?? idFromName(first);
  // A put written part by part has one group with each (figure.json reveal.made).
  const reveal = args.parts ? { reveal: [{ id: "parts", each: true }] } : {};
  if (sets.length === 1) {
    let [form, style, series, spec] = builderFor(typed[first], view, `{{given.${first}}}`, first);
    if (tables.has(first) && !view) style = "table";
    spec = readGiven(spec, typed[first], view, form);
    const body = spec === null ? { items: [{ key: first, value: `{{given.${first}}}` }] } : bodyFor(form, style, spec, fid, series);
    if (spec !== null && view?.index && form === "row") body.index = true;
    // A table's rows keep its column names as the grid's headings, as see draws the table.
    const columns = (facts.tables ?? []).find((t) => t.name === first)?.columns;
    if (tables.has(first) && !view && form === "grid" && Array.isArray(columns) && columns.length) body.columns = [...columns];
    const other = !args.named && exampleKind("put", first, given, facts) === "other";
    const title = other ? RULES.engine.another.replace("{name}", first) : first;
    return { format: 1, id: fid, form, made: "code", title, data: { given }, ...reveal, [form]: body };
  }
  const strips = sets.map((entry) => {
    let typeName = typed[entry.name];
    let [form, , , spec] = builderFor(typeName, null, `{{given.${entry.name}}}`, entry.name);
    // In lists in line, a name holding a single value is a one-item row (cues.json verbs.put).
    if ((form !== "row" || spec === null) && ONE_VALUE.has(rowOf(typeName).row.is) && !Array.isArray(given[entry.name])) {
      given[entry.name] = [given[entry.name]];
      typeName = "list<any>";
      [form, , , spec] = builderFor(typeName, null, `{{given.${entry.name}}}`, entry.name);
    }
    if (form !== "row" || spec === null) refuse("bad-body", "sets", `several names are drawn as lists in line, and ${entry.name} is no list`);
    return { id: idFromName(entry.name), label: entry.name, from: readGiven(spec, typeName, null, form) };
  });
  return { format: 1, id: fid, form: "row", made: "code", data: { given }, ...reveal, row: { strips, ...(view?.index ? { index: true } : {}) } };
}

/**
 * A put's builder with its type's reading (cues.json verbs.put): values under given are stored as the type stores them, so a
 * builder that is the type's own drawing (no view, or a view in the type's own form and no alias) reads them as the type does.
 * A view that names another type has its reading already (builderFor).
 */
function readGiven(spec, typeName, view, form) {
  if (spec === null || has(spec, "read")) return spec;
  const { row } = rowOf(typeName);
  const stored = row.stored ?? "plain";
  const draw = row.draw ?? {};
  const own = !view || (!has(view, "alias") && draw.form === form && has(draw, "from"));
  return stored === "plain" || !own ? spec : readAs(spec, stored);
}

/**
 * The values of put's or try's sets (formats/cues.json reading.values), each read by the type types names for it, else by
 * the view's, else by its own look, and stored as the question's tests store that type. Refuses what the type can't read.
 * Returns {given, typed}: the values and the type of each name.
 */
export function setValues(sets, types, view = null) {
  const given = {};
  const typed = {};
  sets.forEach((entry, i) => {
    const rows = entry.rows.map((r) => r.map(valueOfCue));
    let typeName = types[entry.name] || (view && view.type ? typeWord(view) : null);
    if (!typeName) typeName = guessType(rows.length === 1 && rows[0].length === 1 ? rows[0][0] : rows.length === 1 ? rows[0] : rows);
    const { row, inner } = rowOf(typeName);
    const stored = row.stored ?? "plain";
    const shape = row.is;
    // What one item is, its T filled: a list of lists takes several rows.
    const item = shape && typeof shape === "object" && has(shape, "list") ? (inner === null ? String(shape.list) : String(shape.list).replace(/\bT\b/g, inner)) : null;
    const at = `sets[${i}]`;
    if (NOT_PUT.has(stored)) refuse("bad-body", at, `a value of type ${typeName} can't be put; show its test with see`);
    let value;
    if (row.size === "characters") {
      if (rows.length !== 1) refuse("bad-body", at, `${entry.name} is one text: no /`);
      value = rows[0].length > 1 ? rows[0].map(String).join("") : rows[0][0];
    } else if (typeof shape === "string" && ONE_VALUE.has(shape)) {
      if (rows.length !== 1 || rows[0].length !== 1) refuse("bad-body", at, `${entry.name} holds one value`);
      value = rows[0][0];
    } else if (item !== null && (item.startsWith("list") || item.startsWith("grid"))) {
      value = rows;
    } else {
      if (rows.length !== 1) refuse("bad-body", at, `${entry.name} is one row: no /`);
      value = rows[0];
    }
    given[entry.name] = value;
    typed[entry.name] = typeName;
  });
  return { given, typed };
}

/** Whether a value reads as a number: a number, or words or a lone placeholder's words that read as one (figure.json numbers.read). */
function readsNumber(v) {
  if (typeof v === "number") return true;
  if (typeof v !== "string") return false;
  const inner = /^\{\{([^{}]+)\}\}$/.exec(v);
  return NUMBER_WORDS.test(inner ? inner[1] : v);
}

/**
 * Why a figure a view made draws nothing of its value (cues.json reading.drawn), or null. A figure resolve refuses is left
 * to resolve.
 */
function drawsNothing(figure, session) {
  const r = resolve(figure, session, statesOf(figure, session)[0]);
  if (r.refuse) return null;
  const fig = r.figure;
  if (fig.form === "chart") {
    const points = (fig.chart.series ?? []).some((s) => (s.points ?? []).some((p) => readsNumber(p.value)));
    const spans = (fig.chart.bands ?? []).some((b) => (b.spans ?? []).some((sp) => readsNumber(sp.start) && readsNumber(sp.end)));
    return points || spans ? null : "no point reads as a number";
  }
  const paths = r.parts.map((p) => p.path);
  const leaves = r.parts.filter((p) => p.path !== "/title" && !paths.some((q) => q.startsWith(`${p.path}/`)));
  return leaves.some((p) => !p.absent) ? null : "no part of it is drawn";
}

/**
 * A sequence from values (cues.json views about, sequence): each row is a message, who sends it, who gets it and its words,
 * and the parties are the names the rows hold, in the order first met. The sequence form has no builder, so the actors and
 * messages are written out, each text a placeholder into the values, as a writer would store them.
 */
function sequenceFigure(verb, args, facts) {
  let base;
  let rows;
  let data;
  let name;
  if (verb === "put") {
    const sets = args.sets ?? [];
    if (sets.length !== 1) refuse("bad-body", "sets", "a sequence is drawn from one name's rows");
    name = sets[0].name;
    rows = sets[0].rows.map((r) => r.map(valueOfCue));
    base = `given.${name}`;
    data = { given: { [name]: rows } };
  } else {
    if (args.scope === "out" || args.scope === "run" || args.scope === "was" || args.scope === "given") refuse("bad-body", "view", "a sequence is drawn from rows an input of the test holds");
    const example = facts.example;
    if (!example) refuse("unbound-name", "data.test", "this question has no example in view");
    name = args.name;
    if (!has(example.args ?? {}, name)) refuse("unbound-name", "name", `the test has no argument named ${name}`);
    const type = (facts.params ?? []).find((p) => p.name === name)?.type;
    if (type && (rowOf(type).row.stored ?? "plain") !== "plain") refuse("bad-body", "view", `a ${type} is read as objects, and a sequence is drawn from rows of plain values`);
    rows = example.args[name];
    base = `in.${name}`;
    data = { test: example.id };
  }
  const where = verb === "put" ? "sets[0]" : "name";
  if (!Array.isArray(rows) || !rows.length || !rows.every((r) => Array.isArray(r) && r.length === 3)) {
    refuse("bad-body", where, "each row of a sequence is a message: who sends it, who gets it, and its words, so three values a row, between /");
  }
  const actors = [];
  const idOf = new Map();
  const actor = (value, r, c) => {
    const text = shown(value);
    if (idOf.has(text)) return idOf.get(text);
    const taken = new Set(actors.map((a) => a.id));
    const first = idFromName(text);
    let id = first;
    for (let n = 2; taken.has(id); n += 1) id = `${first}-${n}`.slice(0, RULES.limits.names.id);
    idOf.set(text, id);
    actors.push({ id, label: `{{${base}[${r}][${c}]}}` });
    return id;
  };
  const messages = rows.map((row, r) => {
    const from = actor(row[0], r, 0);
    const to = actor(row[1], r, 1);
    return { from, ...(to === from ? {} : { to }), label: `{{${base}[${r}][2]}}` };
  });
  const fid = args.named ?? idFromName(name);
  return { format: 1, id: fid, form: "sequence", made: "code", title: name, data, sequence: { actors, messages } };
}

/**
 * A view's style for a network whose lines make no cycle (cues.json views about, acyclic): read from each line's first end to
 * its second, no node is reached again, so a chain, a tree or a pipeline is laid out in layers; a graph with a cycle keeps
 * the view's own style. A figure resolve refuses is left as it is.
 */
function withoutCycle(figure, view, session) {
  if (!view?.acyclic || figure.form !== "network") return figure;
  const r = resolve(figure, session, statesOf(figure, session)[0]);
  if (r.refuse) return figure;
  const ids = (r.figure.network.nodes ?? []).map((n) => n.id);
  const out = new Map(ids.map((id) => [id, []]));
  for (const e of r.figure.network.edges ?? []) out.get(e.from)?.push(e.to);
  // Depth first: a node met again while it is still open closes a cycle.
  const state = new Map();
  const cycleFrom = (id) => {
    state.set(id, 1);
    for (const next of out.get(id) ?? []) {
      if (state.get(next) === 1 || (!state.has(next) && cycleFrom(next))) return true;
    }
    state.set(id, 2);
    return false;
  };
  if (ids.some((id) => !state.has(id) && cycleFrom(id))) return figure;
  // The view's lines keep the direction they had: a ring draws arrowheads, a free graph draws them only when told.
  const directed = figure.network.directed ?? (figure.network.style ?? "free") !== "free";
  return { ...figure, network: { ...figure.network, style: view.acyclic, directed } };
}

/**
 * @param {{verb: string, text: string, args: object}} cue
 * @param {{room: string, facts: object, values: object}} session
 * @returns {object} a figure, or {refuse: {code, at, hint}}
 */
export function made(cue, session) {
  return caught(() => {
    const args = cue?.args ?? {};
    const facts = session?.facts ?? {};
    switch (cue?.verb) {
      case "see":
      case "put": {
        const room = session?.room ?? "lesson";
        const figure = viewNamed(args)?.form === "sequence" ? sequenceFigure(cue.verb, args, facts) : cue.verb === "see" ? seeFigure(args, facts, room) : putFigure(args, facts);
        const nothing = args.view === undefined || args.view === null ? null : drawsNothing(figure, session);
        if (nothing) refuse("bad-body", "view", `as ${args.view} draws nothing of this value: ${nothing}`);
        return withoutCycle(figure, VIEWS[args.view], session);
      }
      case "note": {
        const id = args.named ?? "note";
        const lines = String(args.words ?? "").split("\n").filter(Boolean);
        if (!lines.length) refuse("bad-format", "words", "a note's words are empty once their escapes are filled: write the words");
        if (lines.length === 1) return { format: 1, id, form: "card", made: "code", data: { given: { words: lines[0] } }, card: { lines: [{ text: "{{given.words}}" }] } };
        // A note of several lines (figure.json engine.note): a line each, an empty one left out.
        return { format: 1, id, form: "card", made: "code", data: { given: { lines } }, card: { lines: lines.map((_, i) => ({ text: `{{given.lines[${i}]}}` })) } };
      }
      case "picture": {
        const given = {};
        const items = (args.items ?? []).map((item, i) => {
          if (!item.words) return { name: item.name };
          given[`label${i}`] = item.words;
          return { name: item.name, label: `{{given.label${i}}}` };
        });
        return { format: 1, id: args.named ?? "picture", form: "picture", made: "code", ...(Object.keys(given).length ? { data: { given } } : {}), picture: { items } };
      }
      default:
        return refuse("bad-format", "verb", `${cue?.verb} makes no figure`);
    }
  });
}
