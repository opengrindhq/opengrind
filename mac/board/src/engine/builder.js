// Builders: the parts a from makes from a value (package P3), by formats/figure.json builder.
//
// A from holds paths into the data and no functions. walk() goes through the data to the items it names;
// build() writes the parts of one holder as if a writer had written them, each with the name it is
// known by (figure.json identity.made). Nothing here knows a type or a question: the shape of the
// data decides.

import { figure as RULES } from "./formats.js";
import { shapedBy, readValue } from "./types.js";
import { CALL_IDS, NONE, Obj, RUN_IDS, Row, SETS, estimateText, fill, follow, held, numberText, refsIn, refuse, shown, soleRef, stepsOf, valueOf } from "./values.js";

const MOST = RULES.limits.general.list;
const APART = ["c1", "c2", "c3", "c4", "c5", "c6"];

/** A list, a map, an object of a class or a row: what a link can lead to and identity can know. */
const isThing = (v) => v !== null && typeof v === "object" && v !== NONE;
/** A collection whose items a link reaches one by one. */
const isCollection = (v) => Array.isArray(v) || (isThing(v) && !(v instanceof Obj) && !(v instanceof Row));

/** Deep equality of two plain values; objects of a class are equal when they are the same object. */
export function same(a, b) {
  if (a === b) return true;
  if (a instanceof Obj || b instanceof Obj) return false;
  if (a instanceof Row && b instanceof Row) return same(a.cells, b.cells);
  if (Array.isArray(a) && Array.isArray(b)) return a.length === b.length && a.every((v, i) => same(v, b[i]));
  if (a instanceof Map || b instanceof Map) return a instanceof Map && b instanceof Map && a.size === b.size && [...a].every(([k, v], i) => same(k, [...b][i][0]) && same(v, [...b][i][1]));
  if (isThing(a) && isThing(b) && !Array.isArray(a) && !Array.isArray(b)) {
    const ka = Object.keys(a);
    return ka.length === Object.keys(b).length && ka.every((k) => Object.hasOwn(b, k) && same(a[k], b[k]));
  }
  return false;
}

/** One of closed.compare (figure.json steps.when, used by tone by value). */
export function compares(left, how, right) {
  if (how === "in") {
    if (typeof right === "string") return typeof left === "string" && [...left].length === 1 && right.includes(left);
    if (right instanceof Row) return right.cells.some((item) => same(item, left));
    if (Array.isArray(right)) return right.some((item) => same(item, left));
    if (right instanceof Map) return [...right.keys()].some((key) => same(key, left) || shown(key) === shown(left));
    if (isThing(right) && !(right instanceof Obj)) return Object.keys(right).some((key) => key === left || key === shown(left));
    return false;
  }
  if (how === "eq" || how === "ne") return same(left, right) === (how === "eq");
  const numbers = typeof left === "number" && typeof right === "number";
  const texts = typeof left === "string" && typeof right === "string";
  if (!numbers && !texts) return false;
  return { lt: left < right, gt: left > right, le: left <= right, ge: left >= right }[how] ?? false;
}

/** The context of one item: what {{.}}, {{.$at}} and {{.$key}} read. */
const itemCtx = (ctx, entry, where) => ({ ...ctx, hasItem: true, item: entry.item, at: entry.at, key: entry.key, where });

/** A place of an item, by a path with no braces (figure.json builder.paths). */
function place(entry, path, ctx) {
  const steps = path === "." ? [] : stepsOf(path.replace(/^\./, ""));
  if (steps[0] === "$at") return follow(entry.at, steps.slice(1), ctx);
  if (steps[0] === "$key") return follow(entry.key === undefined ? NONE : entry.key, steps.slice(1), ctx);
  if (["$call", "$out", "$kids", "$by"].includes(steps[0]) && !ctx.state?.run) refuse("unbound-name", "data.run", "this board has no run");
  return follow(entry.item, steps, ctx);
}

/** A read value back as plain JSON, for comparing: an object is its places (an object inside one, its class), a row its cells. */
function plain(value) {
  if (value instanceof Obj) return Object.fromEntries(Object.entries(value.places).map(([p, v]) => [p, v instanceof Obj ? v.cls : plain(v)]));
  if (value instanceof Row) return value.cells.map(plain);
  if (Array.isArray(value)) return value.map(plain);
  if (value instanceof Map) return Object.fromEntries([...value].map(([k, v]) => [shown(k), plain(v)]));
  if (isThing(value)) return Object.fromEntries(Object.entries(value).map(([k, v]) => [k, plain(v)]));
  return value;
}

/** The value a from reads: its each or root, read again by from.read; nothing for a path that leads nowhere. */
function fromValue(spec, ctx, where) {
  const ref = soleRef(spec.each ?? spec.root ?? "");
  if (ref === null) refuse("bad-body", where, "a from needs each or root, one placeholder");
  const at = { ...ctx, where: `${where}.${spec.each !== undefined ? "each" : "root"}` };
  if (spec.read) {
    const raw = rawOf(ref, at);
    if (raw === NONE) return [];
    return spec.read === "edge-list" ? raw : readValue(raw, null, null, spec.read, shapedBy(spec));
  }
  const value = valueOf(ref, at);
  return value === NONE ? [] : value;
}

/** The stored value under a placeholder, before its type reads it: what a from with read reads again. */
function rawOf(ref, ctx) {
  const steps = stepsOf(ref);
  const raw = ctx.state?.raw;
  if (steps[0] === "in" && steps.length > 1 && raw && Object.hasOwn(raw, steps[1])) return follow(raw[steps[1]], steps.slice(2), ctx);
  const value = valueOf(ref, ctx);
  return value === NONE ? NONE : plain(value);
}

/**
 * Every item a from reaches, in the order made, and the lines between them (figure.json builder.once), as the reference
 * walks them. An each takes the items of its value, a root walks its links; an item is one part however many links reach
 * it, and a link to an item already made is a line to it. Each item is {item, key, at, name, pos, keyed}; each line is
 * [from, to, link, back, arrow] by the items' places in the list. The walk stops one past the most a list holds: what it
 * made is then refused by the limits.
 */
export function walk(spec, value, ctx) {
  const made = [];
  const lines = [];
  const seen = new Map();
  const keyPath = typeof spec.key === "string" ? stepsOf(spec.key.replace(/^\./, "")) : null;
  let stop = NONE;
  if (spec.stop) {
    const stopRef = soleRef(spec.stop);
    stop = stopRef === null ? NONE : valueOf(stopRef, { ...ctx, where: "from.stop" });
  }
  const each = spec.each !== undefined;
  const top = each || Array.isArray(value) ? held(value) : value === null ? [] : [[null, value]];
  const byMap = each && isCollection(value) && !Array.isArray(value);
  const topHolder = each || Array.isArray(value) ? value : null;
  const queue = top.map(([key, item]) => ({ key, item, parent: null, link: null, keyed: byMap, holder: topHolder, via: null }));
  const pending = [];
  while (queue.length && made.length <= MOST) {
    const { key, item, parent, link: linkNo, keyed, holder, via } = queue.shift();
    if (item === null && parent !== null) continue;
    const thing = isThing(item);
    if ((thing && seen.has(item)) || (stop !== NONE && stop !== null && stop === item)) {
      if (parent !== null && thing && seen.has(item)) lines.push([parent, seen.get(item), linkNo, false, false]);
      continue;
    }
    const index = made.length;
    if (thing) seen.set(item, index);
    let name = null;
    if (keyPath !== null) {
      const v = follow(item, keyPath);
      name = v === NONE ? null : shown(v);
    } else if (keyed) name = String(key);
    const own = (item instanceof Obj || item instanceof Row) && Number.isInteger(item.pos) ? item.pos : null;
    // A key of a map is the part's name, never its position: a map's entry is placed as it comes (figure.json address
    // targets.position), so key 5 of a map whose first entry it is answers to 0.
    const pos = own ?? (Number.isInteger(key) && parent === null && each && !keyed ? key : null);
    const entry = { item, key, at: index, name, pos, keyed };
    const from = runFrom(item, key, holder, via);
    if (from) entry.from = from;
    made.push(entry);
    if (parent !== null) lines.push([parent, index, linkNo, false, false]);
    (spec.links ?? []).forEach((link, n) => {
      const target = link.at === "." ? item : follow(item, stepsOf(link.at.replace(/^\./, "")));
      if (target === NONE) return;
      if (link.arrow || link.back) return void lines.push([index, target, n, Boolean(link.back), Boolean(link.arrow)]);
      const collection = isCollection(target);
      const members = collection ? held(target) : [[null, target]];
      // Through a map only lists, maps and objects are items: its other values are places of the item. Through a list
      // every item but null is one, so a nested list's leaves are parts.
      const things = members.filter(([, v]) => isThing(v) || (Array.isArray(target) && v !== null && link.at === "."));
      const throughMap = isCollection(target) && !Array.isArray(target);
      const field = /^\.?[A-Za-z_]\w*$/.test(link.at) ? link.at.replace(/^\./, "") : null;
      if (things.length) queue.push(...things.map(([k, v]) => ({ key: k, item: v, parent: index, link: n, keyed: throughMap, holder: collection ? target : item, via: collection ? null : field })));
      else if (keyPath !== null) pending.push([index, n, members.filter(([, v]) => v !== null).map(([, v]) => shown(v))]);
    });
  }
  // Lines that name items by from.key, and lines only drawn or drawn back: found once every item is made.
  const find = (target) => {
    if (isThing(target) && seen.has(target)) return seen.get(target);
    if (keyPath !== null && target !== null && !isThing(target)) {
      const i = made.findIndex((it) => it.name === shown(target));
      return i >= 0 ? i : null;
    }
    return null;
  };
  const out = [];
  for (const [a, b, n, back, arrow] of lines) {
    if (!back && !arrow) {
      out.push([a, b, n, back, arrow]);
      continue;
    }
    for (const t of Array.isArray(b) ? b : [b]) {
      const i = find(t);
      if (i !== null) out.push([a, i, n, back, arrow]);
    }
  }
  for (const [a, n, names] of pending) {
    for (const name of names) {
      const i = find(name);
      if (i !== null) out.push([a, i, n, false, false]);
    }
  }
  return { made, lines: out };
}

/** A key of a run's map or a member of its set as the trace writes it in a place. */
const rawKey = (key) => (isThing(key) && RUN_IDS.has(key) ? { $: RUN_IDS.get(key) } : key === Infinity ? { $: "inf" } : key === -Infinity ? { $: "-inf" } : key);

/**
 * Where a part made from a value of a run came from (figure.json steps.wrote): the place that holds it, as the trace writes
 * a place, and the object it is, by its trace id or as call:n for a node of the calls tree. null for a value no run made.
 */
function runFrom(item, key, holder, via) {
  const obj = isThing(item) ? (RUN_IDS.get(item) ?? (CALL_IDS.has(item) ? `call:${CALL_IDS.get(item)}` : null)) : null;
  const hid = holder && isThing(holder) ? RUN_IDS.get(holder) : undefined;
  let place = null;
  if (hid !== undefined) {
    if (via) place = `${hid}.${via}`;
    else if (holder instanceof Map) place = `${hid}[${JSON.stringify(rawKey(key))}]`;
    else if (SETS.has(holder)) place = `${hid}[${JSON.stringify(rawKey(item))}]`;
    else if (Array.isArray(holder) && Number.isInteger(key)) place = `${hid}[${key}]`;
  }
  return obj || place ? { obj, place } : null;
}

/** The items a from makes parts of, each {item, key, at, name, pos}. */
export function items(spec, ctx, where) {
  return walk(spec, fromValue(spec, ctx, where), ctx).made;
}

/** A whole number in a base, with zeros in front up to width (types.json text.digits); anything else as it shows. */
function digitsOf(value, base, width) {
  if (typeof value !== "number" || !Number.isInteger(value) || value < 0) return shown(value);
  return BigInt(value).toString(base).padStart(width ?? 0, "0");
}

/** The width every number of a from is written to in its base, when none is given: the longest, at least 1. */
function digitsWidth(spec, made) {
  if (!spec.digits) return 0;
  if (spec.digits.width) return spec.digits.width;
  const widths = made.filter((it) => typeof it.item === "number").map((it) => digitsOf(it.item, spec.digits.base, 1).length);
  return widths.length ? Math.max(...widths) : 1;
}

/** A field of a from filled for one item. */
const filled = (spec, field, entry, ctx, where) => fill(spec[field], itemCtx(ctx, entry, `${where}.${field}`)).text;

/** A part's words: from.label, or the item itself, or its key when it is a map's value reached from a root. */
function labelOf(spec, entry, ctx, where) {
  if (typeof spec.label === "string") return filled(spec, "label", entry, ctx, where);
  if (entry.keyed && spec.root !== undefined) return String(entry.key);
  return estimateText(entry.item);
}

/** Whether every placeholder of a field reads: a from path with no value makes its part absent (R4). */
function hasValue(spec, field, entry, ctx, where) {
  return refsIn(spec[field] ?? "").every((ref) => valueOf(ref, itemCtx(ctx, entry, `${where}.${field}`)) !== NONE);
}

/** One placeholder's value, or NONE. */
const lone = (text, ctx) => {
  const ref = soleRef(text);
  return ref === null ? NONE : valueOf(ref, ctx);
};

/** A number in a text, its whole part plain or grouped in threes by commas (figure.json numbers.read). */
export const NUMBER_WORDS = /^-?(?:[0-9]{1,3}(?:,[0-9]{3})+|[0-9]+)(?:\.[0-9]+)?$/;

/** A number in a text, as the reference reads a literal compared with a number. */
const asNumber = (text) => (NUMBER_WORDS.test(text) ? Number(text.replace(/,/g, "")) : null);

/** Two texts of one words, or of one number written with and without thousands separators. */
const sameWords = (a, b) => a === b || (NUMBER_WORDS.test(a) && NUMBER_WORDS.test(b) && a.replace(/,/g, "") === b.replace(/,/g, ""));

/** Words with no type of their own, compared as a number when they read as one (figure.json tone.byValue). */
export const untyped = (words) => (typeof words === "string" && asNumber(words) !== null ? asNumber(words) : words);

/**
 * A part's tone by value (figure.json tone.byValue and tone.apart), or undefined. text is the part's words, compared when
 * the from has no tone of its own. entry is null for a grid's cell, which is toned by its text alone. An entry with by
 * compares the part's value: its item when that is a number or a text, else its words.
 */
function toneOf(spec, entry, text, ctx, where) {
  const at = (field) => (entry ? itemCtx(ctx, entry, `${where}.${field}`) : { ...ctx, where: `${where}.${field}` });
  let left, against;
  if (typeof spec.tone === "string" && soleRef(spec.tone) !== null) {
    left = lone(spec.tone, at("tone"));
    if (left === NONE) left = null;
    against = left;
  } else if (typeof spec.tone === "string") {
    left = fill(spec.tone, at("tone")).text;
    against = untyped(left);
  } else {
    left = text;
    const item = entry?.item;
    against = typeof item === "number" || typeof item === "string" ? item : untyped(text);
  }
  if (!spec.tones) {
    if (spec.tone === undefined || left === null || left === undefined) return undefined;
    return apart(ctx, left);
  }
  return byValue(spec.tones, left, ctx, entry, `${where}.tones`, against);
}

/** The first of tones that holds: an entry without by by the part's text (left), one with by by its value (against). */
export function byValue(tones, left, ctx, entry, where, against = left) {
  for (const [i, tone] of tones.entries()) {
    const c = entry ? itemCtx(ctx, entry, `${where}[${i}].is`) : { ...ctx, where: `${where}[${i}].is` };
    if (!tone.by) {
      if (sameWords(shown(left), fill(tone.is, c).text)) return tone.tone;
      continue;
    }
    let right;
    if (soleRef(tone.is) !== null) {
      right = lone(tone.is, c);
      if (right === NONE) continue;
    } else {
      right = tone.is;
      if (typeof plain(against) === "number" && asNumber(right) !== null) right = asNumber(right);
    }
    const [l, r] = [plain(against), plain(right)];
    if (tone.by === "in" && Array.isArray(r)) {
      if (r.some((x) => same(x, l))) return tone.tone;
      continue;
    }
    if (compares(l, tone.by, r)) return tone.tone;
  }
  return undefined;
}

/** Each different value takes the next of c1 to c6 in the order first met in the figure; a seventh none. */
function apart(ctx, value) {
  const seen = ctx.apart;
  const key = shown(value);
  if (!seen.has(key)) seen.set(key, seen.size < APART.length ? APART[seen.size] : undefined);
  return seen.get(key);
}

/** Whether an item's mark place holds true. A place that holds anything else is false (R8). */
const marked = (spec, entry) => typeof spec.mark === "string" && follow(entry.item, stepsOf(spec.mark.replace(/^\./, ""))) === true;

/** Ids for made nodes, which the schema requires: n and the place, the reference's rule. A node's identity is its key. */
const nodeId = (i) => `n${i}`;

/** How a made part is known (figure.json identity.made): a name, or a position as the value's reading counts it. */
const identity = (it, i) => ({ name: it.name ?? String(it.pos ?? i), named: it.name !== null, pos: it.pos ?? i, ...(it.from ? { from: it.from } : {}) });

/** The one part an empty value makes: it holds its slot and draws nothing (R4). */
const NOTHING = [{ name: "0", named: false, pos: 0, absent: true }];

/**
 * The cells of one row of a grid made by from, and the headings its item names: its picks, its digits, every place, or the
 * characters of a text. A row of a table keeps a missing value as no text (null); anywhere else it shows as empty.
 */
function rowCells(spec, entry, ctx, width) {
  const item = entry.item;
  let values;
  let heads = null;
  if (spec.pick) values = spec.pick.map((path) => place(entry, path, ctx));
  else if (spec.digits) values = [...digitsOf(item, spec.digits.base, width)];
  else if (item instanceof Row) [values, heads] = [item.cells, item.columns];
  else if (typeof item === "string") values = [...item];
  else if (Array.isArray(item)) values = item;
  else if (item instanceof Obj) [values, heads] = [Object.values(item.places), Object.keys(item.places)];
  else if (item instanceof Map) [values, heads] = [[...item.values()], [...item.keys()].map(shown)];
  else if (isThing(item)) [values, heads] = [Object.values(item), Object.keys(item)];
  else values = [item];
  const cells = values.map((value) => ((value === null || value === NONE) && item instanceof Row ? null : typeof value === "string" ? value : estimateText(value)));
  return { cells, heads: heads?.length ? heads : null };
}

/** Drops the fields left undefined. */
const clean = (o) => Object.fromEntries(Object.entries(o).filter(([, v]) => v !== undefined));

/**
 * Writes out the parts a holder's from makes, step for step with the reference's builders. kind is the holder
 * (figure.json builder.holders). Returns what to put in place of the from; made, one entry per part with how it is
 * known; and arrows, the lines an arrow link draws between two parts, [from, to, words], by their places in the list.
 */
export function build(kind, spec, ctx, where) {
  if (spec.fill && !ctx.state?.run) refuse("unbound-name", "data.run", "this board has no run: fill goes with a run");
  const value = fromValue(spec, ctx, where);
  if (kind === "network" && spec.read === "edge-list") return edgeList(spec, value, ctx, where);
  if (kind === "card" && value instanceof Obj && value.hidden) return { lines: [{ text: value.cls }], made: [] };
  // A grid and a card follow no links.
  const { made, lines } = walk(kind === "grid" || kind === "card" ? { ...spec, links: undefined } : spec, value, ctx);
  const info = made.map(identity);
  const at = (i) => ({ ...made[i], at: i });
  const linkWords = (n, entry) => {
    const text = spec.links?.[n]?.label;
    if (typeof text !== "string") return undefined;
    return (entry ? fill(text, itemCtx(ctx, entry, `${where}.links[${n}].label`)) : fill(text, { ...ctx, where: `${where}.links[${n}].label` })).text || undefined;
  };
  const arrows = lines.filter(([, , , , arrow]) => arrow).map(([a, b, n]) => [a, b, linkWords(n, null)]);

  if (kind === "strip") {
    const width = digitsWidth(spec, made);
    const cells = made.map((it, i) => {
      const text = spec.digits ? digitsOf(it.item, spec.digits.base, width) : labelOf(spec, at(i), ctx, where);
      const sub = typeof spec.value === "string" ? filled(spec, "value", at(i), ctx, where) || undefined : undefined;
      let tone = toneOf(spec, at(i), text, ctx, where);
      if (spec.mark && marked(spec, it)) tone = tone || "accent";
      info[i].absent = !hasValue(spec, "label", at(i), ctx, where);
      // fill: a part whose place no frame has written yet is muted (dim) or not shown (written) (figure.json steps.written).
      if (spec.fill && it.from?.place && !ctx.state.run.written.has(it.from.place)) {
        if (spec.fill === "dim") {
          tone = tone || "muted";
          info[i].from = { ...info[i].from, dim: true };
        } else info[i].absent = true;
      }
      return clean({ text, sub, tone });
    });
    const back = (spec.links ?? []).some((l) => l.back);
    if (!cells.length) return { cells: [{ text: "" }], back, made: NOTHING, arrows };
    return { cells, back, made: info, arrows };
  }
  if (kind === "card") {
    const items = made.map((it, i) => {
      const key = typeof spec.label === "string" ? filled(spec, "label", at(i), ctx, where) : shown(it.key ?? i);
      const val = typeof spec.value === "string" ? filled(spec, "value", at(i), ctx, where) : spec.digits ? digitsOf(it.item, spec.digits.base, 1) : estimateText(it.item);
      return clean({ key: key || " ", value: val || " ", tone: toneOf(spec, at(i), val, ctx, where) });
    });
    return items.length ? { items, made: info } : { items: [{ key: " ", value: " " }], made: [] };
  }
  if (kind === "grid") {
    const width = digitsWidth(spec, made);
    const rows = made.map((it, i) => rowCells(spec, at(i), ctx, width));
    // fill written: a cell of a row of the run shows nothing until a frame writes its place; dim keeps its text, since a
    // grid's cell has no tone of its own (figure.json steps.written).
    if (spec.fill === "written" && ctx.state?.run) {
      made.forEach((it, i) => {
        const row = isThing(it.item) ? RUN_IDS.get(it.item) : undefined;
        if (row !== undefined) rows[i].cells = rows[i].cells.map((text, c) => (ctx.state.run.written.has(`${row}[${c}]`) ? text : ""));
      });
    }
    const most = Math.max(1, ...rows.map((r) => r.cells.length));
    const cells = rows.map((r) => [...r.cells, ...Array(most - r.cells.length).fill("")]);
    const heads = rows.find((r) => r.heads)?.heads ?? null;
    // Headings: the picks of rows of a table, or the names the items' places have.
    let columns;
    if (heads && made[0].item instanceof Row && spec.pick) columns = spec.pick.map((p) => p.replace(/^\./, ""));
    else if (heads && !spec.pick) columns = heads.map(String);
    // Tone by value: per row when the from has tone, else each cell by its own text. A resolved grid holds a tone only by
    // text, so the tones are written as the exact texts that take them, first row first, and a text two of a row's own
    // cells would tone differently is a clash the caller refuses (figure.json tone.byValue).
    const tones = [];
    const toned = new Set();
    const took = new Map();
    let clash;
    cells.forEach((row, r) => {
      const rowTone = spec.tone !== undefined ? toneOf(spec, at(r), null, ctx, where) : undefined;
      row.forEach((text, c) => {
        if (text === null) return;
        const tone = spec.tone !== undefined ? rowTone : spec.tones ? toneOf({ tones: spec.tones }, null, text, ctx, where) : undefined;
        if (c < rows[r].cells.length) {
          if (!took.has(text)) took.set(text, tone ?? null);
          else if (took.get(text) !== (tone ?? null)) clash ??= text;
        }
        if (tone && !toned.has(text)) {
          tones.push({ is: text, tone });
          toned.add(text);
        }
      });
    });
    if (!made.length) return { cells: [[""]], tones, made: NOTHING };
    return { cells, columns, tones, clash, made: info };
  }
  if (kind === "series") {
    const points = made.map((it, i) => {
      let x;
      let v;
      if (typeof spec.value === "string") v = lone(spec.value, itemCtx(ctx, at(i), `${where}.value`));
      else if (spec.pick && spec.pick.length >= 2) {
        [x, v] = [place(at(i), spec.pick[0], ctx), place(at(i), spec.pick[1], ctx)];
        // A place that leads nowhere leaves the point absent, with no place along the axis.
        if (x === NONE || v === NONE) [x, v] = [undefined, NONE];
      } else if (spec.pick) v = place(at(i), spec.pick[0], ctx);
      else v = it.item;
      const label = typeof spec.label === "string" ? filled(spec, "label", at(i), ctx, where) || undefined : undefined;
      // Absent is decided by the value, not by its text: a space has a text that reads as the empty bound (R4).
      const value = boundOf(v);
      const point = clean({ x: x === undefined ? undefined : boundOf(x) ?? undefined, value: value ?? EMPTY, label, tone: toneOf(spec, at(i), shown(it.item), ctx, where) });
      if (value === null) info[i].absent = true;
      return point;
    });
    return points.length ? { points, made: info } : { points: [{ value: EMPTY }], made: NOTHING };
  }
  if (kind === "band") {
    const spans = made.map((it, i) => {
      let [start, end] = [NONE, NONE];
      if (typeof it.item === "number") [start, end] = [it.item, it.item];
      else {
        const picks = spec.pick ?? ["[0]", "[1]"];
        [start, end] = [place(at(i), picks[0], ctx), place(at(i), picks[1] ?? picks[0], ctx)];
      }
      // A span is absent when either end has no value, and then holds its slot with neither (R4).
      if (boundOf(start) === null || boundOf(end) === null) [start, end] = [NONE, NONE];
      if (start === NONE) info[i].absent = true;
      const label = typeof spec.label === "string" ? filled(spec, "label", at(i), ctx, where) || undefined : undefined;
      return clean({ start: bound(start), end: bound(end), label, tone: toneOf(spec, at(i), shown(it.item), ctx, where) });
    });
    return spans.length ? { spans, made: info } : { spans: [{ start: EMPTY, end: EMPTY }], made: NOTHING };
  }
  if (kind === "tree") {
    const parent = new Map();
    const side = new Map();
    const edge = new Map();
    for (const [a, b, n, back, arrow] of lines) {
      if (arrow) continue;
      const [child, up] = back ? [a, b] : [b, a];
      if (parent.has(child) || child === up) continue;
      parent.set(child, up);
      side.set(child, n === 0 ? "left" : n === 1 ? "right" : undefined);
      // from.edge reads the node's own item (the choice that made it); else the link's label, read from the parent.
      const words = typeof spec.edge === "string" ? filled(spec, "edge", at(child), ctx, where) || undefined : linkWords(n, at(up));
      if (words) edge.set(child, words);
    }
    const binary = ctx.treeStyle === "binary";
    const nodes = made.map((it, i) => {
      const label = labelOf(spec, at(i), ctx, where);
      info[i].absent = !hasValue(spec, "label", at(i), ctx, where);
      const value = typeof spec.value === "string" ? filled(spec, "value", at(i), ctx, where) || undefined : undefined;
      const up = parent.get(i);
      return clean({
        id: nodeId(i),
        label,
        value,
        parent: up === undefined ? undefined : nodeId(up),
        side: up !== undefined && binary ? side.get(i) : undefined,
        edge: up !== undefined ? edge.get(i) : undefined,
        end: spec.mark && marked(spec, it) ? true : undefined,
        tone: toneOf(spec, at(i), label, ctx, where),
      });
    });
    return nodes.length ? { nodes, made: info, arrows } : { nodes: [{ id: nodeId(0), label: "" }], made: NOTHING, arrows: [] };
  }
  if (kind === "network") {
    const nodes = made.map((it, i) => {
      const label = labelOf(spec, at(i), ctx, where);
      info[i].absent = !hasValue(spec, "label", at(i), ctx, where);
      const value = typeof spec.value === "string" ? filled(spec, "value", at(i), ctx, where) || undefined : undefined;
      return clean({ id: nodeId(i), label: label || undefined, value, kind: spec.mark && marked(spec, it) ? "end" : undefined, tone: toneOf(spec, at(i), label, ctx, where) });
    });
    const pairs = new Set();
    const edges = [];
    for (const [a, b, n, back] of lines) {
      const [x, y] = back ? [b, a] : [a, b];
      const pair = ctx.directed ? `${x}>${y}` : `${Math.min(x, y)}>${Math.max(x, y)}`;
      if (pairs.has(pair) && !ctx.directed) continue;
      pairs.add(pair);
      edges.push(clean({ from: nodeId(x), to: nodeId(y), label: linkWords(n, at(a)) }));
    }
    return nodes.length ? { nodes, edges, made: info } : { nodes: [{ id: nodeId(0) }], edges, made: NOTHING };
  }
  refuse("bad-body", where, `a from can't make parts of ${kind}`);
}

/** A value written where the schema wants one placeholder: a point's place and value, a span's ends. */
export const bound = (value, estimate = false, grouped = false) => boundOf(value, estimate, grouped) ?? EMPTY;

/** A bound value's text in braces, or null when it has none. An estimate's is written as estimateText writes it. */
function boundOf(value, estimate, grouped) {
  const text = value === NONE || value === null || value === undefined ? "" : typeof value === "number" ? (estimate ? estimateText(value, grouped) : numberText(value)) : shown(value);
  // A value with no text, or with braces of its own, has no place on an axis: the part holds its slot (R4).
  return text === "" || /[{}]/.test(text) ? null : `{{${text}}}`;
}

/** A bound field with no value: the part is absent and holds its slot. */
const EMPTY = "{{ }}";

/**
 * edge-list (types.json readings): each item of the stored value is a line between its two picked ends, the nodes are
 * from.nodes and then the ends the lines name, in the order first met. A line whose end has no place is left out.
 */
function edgeList(spec, value, ctx, where) {
  const picks = (spec.pick ?? ["[0]", "[1]"]).slice(0, 2).map((p) => stepsOf(p.replace(/^\./, "")));
  const key = (v) => JSON.stringify(v);
  const lines = [];
  const names = [];
  (Array.isArray(value) ? value : []).forEach((line, i) => {
    const [a, b] = picks.map((p) => follow(line, p));
    if (a === NONE || b === NONE || a === undefined || b === undefined) return;
    lines.push([i, line, a, b]);
    for (const n of [plain(a), plain(b)]) if (!names.some((m) => key(m) === key(n))) names.push(n);
  });
  let listed = [];
  if (spec.nodes !== undefined) {
    const got = lone(spec.nodes, { ...ctx, where: `${where}.nodes` });
    if (typeof got === "number" && Number.isInteger(got)) {
      const start = names.some((n) => n === got) ? 1 : 0;
      listed = Array.from({ length: Math.max(0, Math.min(got, MOST + 1)) }, (_, i) => i + start);
    } else if (Array.isArray(got)) listed = got.map(plain);
  }
  const order = [...listed, ...names.filter((n) => !listed.some((l) => key(l) === key(n)))].slice(0, MOST + 1);
  const index = new Map(order.map((n, i) => [key(n), i]));
  const nodes = order.map((name, i) => {
    const text = typeof spec.value === "string" ? fill(spec.value, { ...ctx, hasItem: true, item: name, at: i, key: name, where: `${where}.value` }).text : "";
    return clean({ id: nodeId(i), label: shown(name), value: text || undefined });
  });
  const edges = lines
    .filter(([, , a, b]) => index.has(key(plain(a))) && index.has(key(plain(b))))
    .map(([i, line, a, b]) => {
      const entry = { item: line, key: i, at: i };
      const label = typeof spec.label === "string" ? filled(spec, "label", entry, ctx, where) || undefined : undefined;
      const tone = spec.tone !== undefined || spec.tones ? toneOf(spec, entry, null, ctx, where) : undefined;
      return clean({ from: nodeId(index.get(key(plain(a)))), to: nodeId(index.get(key(plain(b)))), label, tone });
    });
  if (!nodes.length) return { nodes: [{ id: nodeId(0) }], edges, made: NOTHING };
  return { nodes, edges, made: order.map((name, i) => ({ name: shown(name), named: true, pos: i })) };
}
