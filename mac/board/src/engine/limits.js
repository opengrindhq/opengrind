// Limits: formats/figure.json's limits for a room, counted on a figure (package P3).
//
// Each limit with a count names a path into a figure, [] meaning each item, and the size for each room.
// The ones the engine computes (grid cells, sketch shapes) are counted here too; drawn width and height
// are the layout's check.

import { figure as RULES, figureSchema } from "./formats.js";

const LIST = RULES.limits.list;
const GENERAL = RULES.limits.general;

/** The room a limit is read for: a debrief takes a lesson's. */
export const limitRoom = (room) => (room === "debrief" ? "lesson" : room === "interview" || room === "page" ? room : "lesson");

/** One limit by id, for a room. */
export function limitOf(id, room) {
  const limit = LIST.find((l) => l.id === id);
  return limit ? limit[limitRoom(room)] : undefined;
}

/** Every list a count path reaches in a figure, with where it is: [[where, list]]. */
function reach(node, path, where) {
  const [head, ...rest] = path;
  if (node === null || typeof node !== "object") return [];
  if (head.endsWith("[]")) {
    const key = head.slice(0, -2);
    const list = node[key];
    if (!Array.isArray(list)) return [];
    if (!rest.length) return [[`${where}${key}`, list]];
    return list.flatMap((item, i) => reach(item, rest, `${where}${key}[${i}].`));
  }
  if (!rest.length) return Array.isArray(node[head]) ? [[`${where}${head}`, node[head]]] : [];
  return reach(node[head], rest, `${where}${head}.`);
}

/** The engine's own counts, by limit id. */
const COMPUTED = {
  "grid-cells": (fig) => (Array.isArray(fig.grid?.cells) ? [["grid.cells", fig.grid.cells.reduce((n, row) => n + (Array.isArray(row) ? row.length : 0), 0)]] : []),
  "sketch-shapes": (fig) => (Array.isArray(fig.picture?.sketch?.parts) ? [["picture.sketch.parts", fig.picture.sketch.parts.reduce((n, p) => n + (p.shapes?.length ?? 0), 0)]] : []),
};

/** Every value a limit's path reaches in a figure, where [] means each item: 'row.strips[].cells' (the reference's at_path). */
function atPath(node, path) {
  let found = [node];
  for (const step of path.match(/[A-Za-z]+|\[\]/g) ?? []) {
    found = step === "[]" ? found.filter(Array.isArray).flat() : found.filter((n) => n && typeof n === "object" && !Array.isArray(n) && Object.hasOwn(n, step)).map((n) => n[step]);
  }
  return found;
}

/** The lists no figure's builder may make longer than a list holds, whatever the room. */
const PART_LISTS = ["network.nodes", "network.edges", "tree.nodes", "row.strips[].cells"];

/**
 * The first limit a figure passes in a room, as a refusal {code, at, have, limit, hint}, or null, in the reference's order:
 * a scene's own limits, then for each figure the limits counted on what its builders made (the path as the limit writes
 * it), then the schema's sizes on the whole figure (the path of the list or text itself).
 */
export function overLimit(fig, room) {
  const scene = Array.isArray(fig.figures);
  const size = limitRoom(room);
  if (scene) {
    for (const limit of LIST) {
      const most = limit[size];
      if (limit.of !== "scene" || !most || !limit.count) continue;
      for (const [at, list] of reach(fig, limit.count.split("."), "")) {
        if (list.length > most) return { code: "too-many", at, have: list.length, limit: most, hint: `${limit.id}: at most ${most} here` };
      }
    }
  }
  for (const [i, member] of (scene ? fig.figures : [fig]).entries()) {
    const where = scene ? `figures[${i}].` : "";
    for (const limit of LIST) {
      const most = limit[size];
      if (!limit.count || limit.of) continue;
      for (const value of atPath(member, limit.count)) {
        if (Array.isArray(value) && value.length > most) return { code: "too-many", at: where + limit.count, have: value.length, limit: most, hint: `${limit.id}: at most ${most} here; use a smaller input` };
      }
    }
    for (const [id, count] of Object.entries(COMPUTED)) {
      const most = limitOf(id, room);
      for (const [at, have] of count(member)) {
        if (most && have > most) return { code: "too-many", at: where + at, have, limit: most, hint: `${id}: at most ${most} here; use a smaller input` };
      }
    }
    for (const path of PART_LISTS) {
      for (const value of atPath(member, path)) {
        if (Array.isArray(value) && value.length > GENERAL.list) return { code: "too-many", at: where + path, have: value.length, limit: GENERAL.list, hint: `no list holds more than ${GENERAL.list} parts; use a smaller input` };
      }
    }
  }
  return overSchema(fig);
}

/** A schema with its $ref followed and its allOf taken in, as the list of schemas a value meets. */
function schemas(node) {
  if (!node || typeof node !== "object") return [];
  if (node.$ref) return schemas(figureSchema.$defs[node.$ref.split("/").pop()]);
  return [node, ...(node.allOf ?? []).flatMap(schemas)];
}

/** Two paths in the order the reference sorts them: their steps as texts. */
function before(a, b) {
  for (let i = 0; i < Math.min(a.length, b.length); i += 1) if (a[i] !== b[i]) return a[i] < b[i] ? -1 : 1;
  return a.length - b.length;
}

/**
 * What the figure schema still refuses once the builders have run (the reference's schema_limits): a list longer than
 * the schema holds is too-many, a text too long is too-long. The first by path.
 */
function overSchema(fig) {
  const found = [];
  const walk = (value, list, path) => {
    for (const s of list) {
      if (Array.isArray(value) && Number.isInteger(s.maxItems) && value.length > s.maxItems) found.push({ path, code: "too-many", have: value.length, limit: s.maxItems });
      if (typeof value === "string" && Number.isInteger(s.maxLength) && [...value].length > s.maxLength) found.push({ path, code: "too-long", have: [...value].length, limit: s.maxLength });
    }
    if (Array.isArray(value)) {
      const items = list.flatMap((s) => schemas(s.items));
      if (items.length) value.forEach((item, i) => walk(item, items, [...path, i]));
    } else if (value && typeof value === "object") {
      for (const [key, child] of Object.entries(value)) {
        const own = list.flatMap((s) => schemas(s.properties?.[key]));
        if (own.length) walk(child, own, [...path, key]);
      }
    }
  };
  const top = schemas(Array.isArray(fig.figures) ? figureSchema.then : figureSchema.else);
  walk(fig, top, []);
  if (!found.length) return null;
  found.sort((a, b) => before(a.path.map(String), b.path.map(String)));
  const { path, code, have, limit } = found[0];
  const at = path.map((p) => (typeof p === "number" ? `[${p}]` : `.${p}`)).join("").replace(/^\./, "");
  return { code, at, have, limit, hint: code === "too-many" ? `${have} items; this list holds at most ${limit}; use a smaller input` : `a text of ${have} characters; at most ${limit}` };
}
