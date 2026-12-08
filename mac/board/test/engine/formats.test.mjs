// The format files as the engine sees them: prose out, every machine part kept.

import assert from "node:assert/strict";
import { readFileSync } from "node:fs";
import path from "node:path";
import { describe, test } from "node:test";

import * as formats from "../../src/engine/formats.js";
import { isProse, strip } from "../../src/engine/formats.js";
import { ROOT } from "./validate.mjs";

const raw = (name) => JSON.parse(readFileSync(path.join(ROOT, "formats", name), "utf8"));
const EXPORTS = { cues: "cues.json", figure: "figure.json", figureSchema: "figure.schema.json", sheet: "sheet.json", client: "client.json", types: "types.json" };

/** Every [path, value] of a JSON value's leaves. */
function* leaves(value, at = "") {
  if (Array.isArray(value)) for (const [i, v] of value.entries()) yield* leaves(v, `${at}/${i}`);
  else if (value && typeof value === "object") for (const [k, v] of Object.entries(value)) yield* leaves(v, `${at}/${k}`);
  else yield [at, value];
}
function* keyPaths(value, at = "") {
  if (Array.isArray(value)) for (const [i, v] of value.entries()) yield* keyPaths(v, `${at}/${i}`);
  else if (value && typeof value === "object") for (const [k, v] of Object.entries(value)) yield [`${at}/${k}`, k], yield* keyPaths(v, `${at}/${k}`);
}
/** data with `key` left out at every level. */
const without = (data, key) => {
  if (Array.isArray(data)) return data.map((item) => without(item, key));
  if (!data || typeof data !== "object") return data;
  return Object.fromEntries(Object.entries(data).filter(([k]) => k !== key).map(([k, v]) => [k, without(v, key)]));
};

describe("formats the engine imports", () => {
  test("each export is its file stripped, and stripping again changes nothing", () => {
    for (const [name, file] of Object.entries(EXPORTS)) {
      assert.deepEqual(formats[name], strip(file, raw(file)), name);
      assert.deepEqual(strip(file, formats[name]), formats[name], `${name} twice`);
    }
  });

  test("no prose key is left, and no prose text outside the files whose words are output", () => {
    for (const [name, file] of Object.entries(EXPORTS)) {
      for (const [at, key] of keyPaths(formats[name])) {
        if (file.endsWith(".schema.json")) continue;
        assert.ok(!["about", "why", "does"].includes(key) && !key.endsWith("Why"), `${file}${at}`);
      }
      if (file === "sheet.json" || file === "client.json") continue;
      for (const [at, value] of leaves(formats[name])) if (typeof value === "string") assert.ok(!isProse(value), `${file}${at} is prose`);
    }
  });

  test("sheet.json and client.json keep every word", () => {
    assert.deepEqual(formats.sheet, without(raw("sheet.json"), "about"));
    assert.deepEqual(formats.client, without(raw("client.json"), "about"));
  });

  test("cues.json keeps its tokens, every verb's pattern, the tag's numbers and the rights", () => {
    const source = raw("cues.json");
    for (const [key, value] of Object.entries(source.tokens)) if (key !== "about") assert.equal(formats.cues.tokens[key], value, key);
    for (const [verb, entry] of Object.entries(source.verbs)) assert.equal(formats.cues.verbs[verb].pattern, entry.pattern, verb);
    for (const key of ["wrapper", "longest", "most", "points", "typed", "between"]) assert.deepEqual(formats.cues.tag[key], source.tag[key], key);
    assert.deepEqual(formats.cues.tag.checks.order, source.tag.checks.order);
    assert.deepEqual(Object.keys(formats.cues.rights.rooms), Object.keys(source.rights.rooms));
    for (const [verb, entry] of Object.entries(source.rights.verbs)) if (verb !== "about") assert.deepEqual(formats.cues.rights.verbs[verb], entry, verb);
    assert.deepEqual(formats.cues.views, without(source.views, "about"));
  });

  test("figure.json keeps its closed words, open word lists, limits, refusal codes, marks' numbers and patterns", () => {
    const source = raw("figure.json");
    assert.deepEqual(formats.figure.closed, source.closed);
    for (const [key, entry] of Object.entries(source.open)) if (Array.isArray(entry.words)) assert.deepEqual(formats.figure.open[key].words, entry.words, key);
    assert.deepEqual(Object.keys(formats.figure.refusal.codes), Object.keys(source.refusal.codes));
    source.limits.list.forEach((limit, i) => {
      for (const room of ["page", "lesson", "interview"]) assert.equal(formats.figure.limits.list[i][room], limit[room], `${limit.id} ${room}`);
      assert.equal(formats.figure.limits.list[i].id, limit.id);
    });
    for (const [kind, entry] of Object.entries(source.marks)) {
      if (!entry || typeof entry !== "object") continue;
      for (const [key, value] of Object.entries(entry)) if (typeof value !== "string") assert.deepEqual(formats.figure.marks[kind][key], value, `${kind}.${key}`);
    }
    for (const [key, value] of Object.entries(source.address.tokens)) assert.equal(formats.figure.address.tokens[key], value, key);
    assert.equal(formats.figure.placeholders.pattern, source.placeholders.pattern);
    assert.deepEqual(formats.figure.identity.kept, source.identity.kept);
    for (const [key, value] of Object.entries(source.sketch.shapes)) assert.equal(formats.figure.sketch.shapes[key], value, key);
  });

  test("the figure schema keeps every keyword a validator reads", () => {
    const source = raw("figure.schema.json");
    const annotations = new Set(["description", "title", "$comment"]);
    const strippedLeaves = new Map(leaves(formats.figureSchema));
    for (const [at, value] of leaves(source)) {
      const last = at.split("/").at(-1);
      const parent = at.split("/").at(-2);
      if (annotations.has(last) && parent !== "properties") continue;
      assert.deepEqual(strippedLeaves.get(at), value, at);
    }
  });
});
