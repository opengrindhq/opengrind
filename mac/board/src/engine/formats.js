// The format files the engine reads, with their prose taken out.
//
// formats/ is the one statement of the rules, written for people and for the reference reading
// alike. The page needs only its machine parts: tokens, patterns, verbs, rights, limits, closed and
// open word lists, refusal code names, the numbers of the marks, and every word of sheet.json and
// client.json. strip() keeps those and drops the rest by one rule, so no list of keys has to follow
// the files as they grow.
//
// The build (build.mjs) runs strip() on each file before bundling it, which keeps prose out of
// board.js. This module runs it again on what it imports. In the bundle that second pass changes
// nothing; under `node --test` it means the engine's tests see exactly the data the page sees, so a
// rule that reads a stripped key fails in a test, not in the app.

import cuesFile from "../../../../formats/cues.json" with { type: "json" };
import figureFile from "../../../../formats/figure.json" with { type: "json" };
import figureSchemaFile from "../../../../formats/figure.schema.json" with { type: "json" };
import sheetFile from "../../../../formats/sheet.json" with { type: "json" };
import clientFile from "../../../../formats/client.json" with { type: "json" };
import typesFile from "../../../../formats/types.json" with { type: "json" };

/** Keys that hold prose in every format file. A key ending in "Why" is prose too. */
const PROSE_KEYS = new Set(["about", "why", "does"]);

/** A JSON Schema's annotations: prose for people, never read by a validator. */
const SCHEMA_KEYS = new Set(["description", "title", "$comment"]);

/** Inside these keys of a schema, a child's key is a name, never an annotation. */
const NAMED_CHILDREN = new Set(["properties", "$defs", "patternProperties"]);

/** Lists of examples that are tests of the rules, not rules: the conformance set covers them. */
const EXAMPLES = { "cues.json": new Set(["good", "bad"]) };

/** Files every string of which is text the engine shows or compares: kept word for word. */
const ALL_WORDS = new Set(["sheet.json", "client.json"]);

/**
 * A sentence for people: five words or more, a full stop, question or exclamation mark ending a
 * sentence, and no pattern syntax. Patterns hold `<token>` names and `(?` groups; prose holds neither.
 */
export function isProse(text) {
  if (text.split(/\s+/).filter(Boolean).length < 5) return false;
  if (!/[.!?](?:\s|$)/.test(text)) return false;
  return !/<[a-z]+>|\(\?/.test(text);
}

/**
 * The file `name` (its base name in formats/) with its prose taken out. Prose keys are dropped;
 * a prose string under any other key becomes "", so a key that is itself a name (a refusal code,
 * a scope, a room) is kept. Idempotent.
 */
export function strip(name, data) {
  const schema = name.endsWith(".schema.json");
  const examples = EXAMPLES[name] ?? new Set();
  const words = ALL_WORDS.has(name);
  const walk = (value, depth, named) => {
    if (Array.isArray(value)) return value.map((item) => walk(item, depth + 1, false));
    if (value && typeof value === "object") {
      const out = {};
      for (const [key, child] of Object.entries(value)) {
        if (!named) {
          if (PROSE_KEYS.has(key) || key.endsWith("Why")) continue;
          if (schema && SCHEMA_KEYS.has(key)) continue;
          if (depth === 0 && examples.has(key)) continue;
        }
        out[key] = walk(child, depth + 1, schema && !named && NAMED_CHILDREN.has(key));
      }
      return out;
    }
    if (typeof value === "string" && !words && !schema && isProse(value)) return "";
    return value;
  };
  return walk(data, 0, false);
}

// Marked pure, so a bundle keeps only the files some module imports.
export const cues = /* @__PURE__ */ strip("cues.json", cuesFile);
export const figure = /* @__PURE__ */ strip("figure.json", figureFile);
export const figureSchema = /* @__PURE__ */ strip("figure.schema.json", figureSchemaFile);
export const sheet = /* @__PURE__ */ strip("sheet.json", sheetFile);
export const client = /* @__PURE__ */ strip("client.json", clientFile);
export const types = /* @__PURE__ */ strip("types.json", typesFile);
