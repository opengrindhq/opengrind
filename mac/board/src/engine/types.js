// Types: a test's value read by its type's reading in formats/types.json (package P3).
//
// Every type a question names has a row there: what a stored value is read as, and how it is drawn
// when nobody says how. A new type needs a row there and no code here: the readings below are the
// open list of formats/types.json readings, and an unknown one reads the stored value as it is.
// Step for step with the reference reading (jobs/verify/figure_reading.py read).

import { types as TYPES } from "./formats.js";
import { Obj, Row } from "./values.js";

const ROWS = {
  ...Object.fromEntries(Object.entries(TYPES.tests).filter(([, row]) => row && typeof row === "object" && !Array.isArray(row))),
  ...TYPES.types,
};
const UNKNOWN = TYPES.reading.unknown;

/** The row of a type and what its T stands for: types.json reading.lookup. */
export function typeRow(name) {
  if (typeof name === "string" && Object.hasOwn(ROWS, name)) return { row: ROWS[name], inner: null };
  const outer = /^([a-z][a-z0-9]*)<(.+)>$/.exec(name ?? "");
  if (outer && Object.hasOwn(ROWS, `${outer[1]}<T>`)) return { row: ROWS[`${outer[1]}<T>`], inner: outer[2] };
  return { row: UNKNOWN, inner: null };
}

/** The row for a type name, a view's type word (tree, linked) read as its row (tree<T>, linked<T>). */
function rowOf(name) {
  const got = typeRow(name);
  if (got.row === UNKNOWN && Object.hasOwn(TYPES.types, `${name}<T>`)) return { row: TYPES.types[`${name}<T>`], inner: "any" };
  return got;
}

/** The places of a class, with their types, T filled in; null for a type that is no class. */
function placesOf(name) {
  if (rowOf(name).row === UNKNOWN) return null;
  const { row, inner } = typeRow(name);
  const is = row.is;
  if (!is || typeof is !== "object" || !is.places) return null;
  return Object.fromEntries(Object.entries(is.places).map(([place, type]) => [place, inner === null ? type : type.replace(/\bT\b/g, inner)]));
}

/** The places of a type's class that hold more of the same (its links, in the order the type lists them), and the others. */
function linkPlaces(name) {
  const places = placesOf(name);
  if (!places) return { links: [], others: [] };
  const links = Object.keys(places).filter((p) => places[p] === name || places[p] === `list<${name}>`);
  return { links, others: Object.keys(places).filter((p) => !links.includes(p)) };
}

/** The forward link and the link back, as the type's own drawing names them. */
function drawLinks(name) {
  const links = rowOf(name).row.draw?.from?.links ?? [];
  return { ahead: links.find((l) => !l.back && !l.arrow)?.at ?? null, back: links.find((l) => l.back)?.at ?? null };
}

/** The name of a type's class, its items' class for a list of objects (list<employee>), or the type's own name. */
function className(name) {
  const is = rowOf(name).row.is;
  if (is && typeof is === "object" && Object.hasOwn(is, "class")) return is.class;
  const item = is && typeof is === "object" && typeof is.list === "string" ? rowOf(is.list).row.is : null;
  return item && typeof item === "object" && Object.hasOwn(item, "class") ? item.class : name;
}

/**
 * The class a reading builds over a value no signature types (from.read on a given value): its link places are the places
 * the from's links name, in order, and its first other place is the first place its label or value reads.
 */
export function shapedBy(spec) {
  const simple = (l) => /^[A-Za-z_]\w*$/.test(l.at);
  const back = (spec.links ?? []).filter((l) => l.back && simple(l)).map((l) => l.at);
  const links = (spec.links ?? []).filter((l) => !l.arrow && simple(l)).map((l) => l.at);
  const reads = [...`${spec.label ?? ""}${spec.value ?? ""}`.matchAll(/\{\{\.([A-Za-z_]\w*)/g)].map((m) => m[1]);
  return { links, back, others: reads.length ? [reads[0]] : ["val"] };
}

/** An object with every place empty but the first other one, which holds the value. */
function node(cls, others, links, value, pos) {
  const places = Object.fromEntries([...others, ...links].map((p) => [p, null]));
  if (others.length) places[others[0]] = value;
  return new Obj(cls, places, pos);
}

/**
 * A stored value read as its type says, or by the reading a figure names (formats/types.json readings). columns are a
 * table's, for its rows. shaped is a reading's class over a value no type names (shapedBy). A type with no row, and a
 * reading this client doesn't know, keep the stored value as it is.
 */
export function readValue(stored, name, columns = null, reading = null, shaped = null) {
  const value = stored === undefined ? null : stored;
  const row = name ? rowOf(name).row : UNKNOWN;
  const how = reading ?? row.stored ?? "plain";
  if (how === "plain" || (value === null && how !== "hidden")) return value;
  if (how === "table-rows") {
    if (value && typeof value === "object" && !Array.isArray(value) && Object.hasOwn(value, "rows")) {
      const cols = value.columns ?? [];
      return { columns: [...cols], rows: value.rows.filter(Array.isArray).map((r, i) => new Row(cols, r, i)) };
    }
    return Array.isArray(value) ? value.filter(Array.isArray).map((r, i) => new Row(columns, r, i)) : value;
  }
  if (how === "hidden") return new Obj(name, {}, null, true);
  let { links, others } = name ? linkPlaces(name) : shaped ? { links: shaped.links.filter((l) => !shaped.back.includes(l)), others: shaped.others } : { links: [], others: [] };
  const cls = name ? className(name) : "object";
  if (how === "level-order") {
    if (!Array.isArray(value) || !value.length || value[0] === null) return null;
    const nodes = value.map((v, i) => (v === null ? null : node(cls, others, links, v, i)));
    const queue = [nodes[0]];
    let i = 1;
    while (queue.length && i < nodes.length) {
      const parent = queue.shift();
      for (const place of links.slice(0, 2)) {
        if (i >= nodes.length) continue;
        parent.places[place] = nodes[i];
        if (nodes[i] !== null) queue.push(nodes[i]);
        i += 1;
      }
    }
    return nodes[0];
  }
  if (how === "in-order") {
    if (!Array.isArray(value) || !value.length) return null;
    const { ahead, back } = name ? drawLinks(name) : { ahead: links[0] ?? null, back: shaped?.back[0] ?? null };
    const nodes = value.map((v, i) => node(cls, others, links, v, i));
    nodes.forEach((a, i) => {
      const b = nodes[i + 1];
      if (!b) return;
      if (ahead) a.places[ahead] = b;
      if (back) b.places[back] = a;
    });
    return nodes[0];
  }
  if (how === "records") {
    if (!Array.isArray(value)) return value;
    const record = row.record ?? [];
    const nodes = value.map((_, i) => new Obj(cls, Object.fromEntries([...others, ...links].map((p) => [p, null])), i));
    const at = (n) => (Number.isInteger(n) && n >= 0 && n < nodes.length ? nodes[n] : null);
    nodes.forEach((obj, i) => {
      const fields = Array.isArray(value[i]) ? value[i] : [value[i]];
      record.forEach((place, j) => {
        if (j >= fields.length) return;
        const v = fields[j];
        obj.places[place] = links.includes(place) ? (Array.isArray(v) ? v.map(at) : at(v)) : v;
      });
    });
    if (row.chained) nodes.forEach((a, i) => i + 1 < nodes.length && (a.places[row.chained] = nodes[i + 1]));
    if (row.is && typeof row.is === "object" && Object.hasOwn(row.is, "list")) return nodes;
    return nodes[0] ?? null;
  }
  if (how === "nested") {
    if (!links.length) return value;
    let count = 0;
    const make = (v) => {
      const obj = new Obj(cls, Object.fromEntries([...others, ...links].map((p) => [p, null])), count++);
      if (Array.isArray(v)) links.forEach((place, i) => i < v.length && (obj.places[place] = make(v[i])));
      else if (others.length) obj.places[others[0]] = v;
      return obj;
    };
    return make(value);
  }
  return value; // call-sequence, and edge-list, which the builder reads; an unknown reading keeps the stored value
}

/** The drawing a type gets when nobody says how: types.json draw, or null for a type never drawn. */
export const drawOf = (name) => typeRow(name).row.draw ?? null;

/** Whether a type's value is state the code never sees. */
export const isHidden = (name) => typeRow(name).row.stored === "hidden";

/** The reading a type's value is stored in. */
export const readingOf = (name) => typeRow(name).row.stored ?? "plain";
