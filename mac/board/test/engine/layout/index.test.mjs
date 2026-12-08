// The layout entry: one module per form, and per style for a network.

import assert from "node:assert/strict";
import { readFileSync, readdirSync } from "node:fs";
import path from "node:path";
import { describe, test } from "node:test";
import { fileURLToPath } from "node:url";

import { client, figure as FIGURE } from "../../../src/engine/formats.js";
import { layFor, layout, moduleFor } from "../../../src/engine/layout/index.js";
import { IDS, validator } from "../validate.mjs";
import { resolve } from "../../../src/engine/resolve.js";
import { statesOf } from "../../../src/engine/state.js";
import { itemBounds, union } from "../../../src/engine/layout/frame.js";

const here = path.dirname(fileURLToPath(import.meta.url));
const fixtures = path.resolve(here, "../fixtures/resolved");
const RESOLVED = readdirSync(fixtures).filter((f) => f.endsWith(".json")).sort().map((f) => JSON.parse(readFileSync(path.join(fixtures, f), "utf8")));
const { validate } = validator();

/** A figure of `form` with an empty body, for dispatch only. */
const bare = (form, body = {}) => ({ id: "x", form, [form]: body });

describe("layout/index", () => {
  test("every form this client lays out has a module", () => {
    for (const form of client.forms) {
      const name = moduleFor(bare(form));
      assert.ok(name, form);
      assert.equal(typeof layFor(name), "function", form);
    }
  });

  test("every network style has a module, and no style is free (R15)", () => {
    for (const style of FIGURE.closed.networkStyle) {
      const name = moduleFor(bare("network", { style }));
      assert.equal(typeof layFor(name), "function", style);
    }
    assert.equal(moduleFor(bare("network")), moduleFor(bare("network", { style: "free" })));
    assert.equal(moduleFor(bare("network", { style: "system" })), "system");
    assert.equal(moduleFor(bare("network", { style: "flow" })), "layered");
  });

  test("a sketch goes to its own module, a scene to the scene's", () => {
    assert.notEqual(moduleFor(bare("picture", { sketch: { parts: [] } })), moduleFor(bare("picture", { items: [] })));
    assert.equal(moduleFor({ id: "x", figures: [] }), "scene");
  });

  test("a form or a style this client doesn't know is refused, not guessed", () => {
    assert.equal(moduleFor(bare("hologram")), null);
    assert.equal(moduleFor(bare("network", { style: "spiral" })), null);
    const refused = layout([{ figure: bare("hologram"), groups: [], parts: [], marks: [] }], { room: "lesson", plan: [] });
    assert.equal(refused.refuse.code, "newer-format");
    assert.throws(() => layFor("hologram"));
  });

  test("every resolved fixture lays out to a valid Laid or a refusal", () => {
    for (const resolved of RESOLVED) {
      assert.ok(moduleFor(resolved.figure), resolved.figure.id);
      for (const room of ["page", "lesson", "interview"]) {
        const plan = [{ group: resolved.groups[0].id, keys: resolved.parts.map((p) => p.key) }];
        const out = layout([resolved], { room, plan });
        if (out.refuse) {
          assert.ok(Object.keys(FIGURE.refusal.codes).includes(out.refuse.code), out.refuse.code);
          assert.equal(typeof out.refuse.hint, "string");
        } else {
          assert.deepEqual(validate(IDS.laid, out), [], `${resolved.figure.id} ${room}`);
        }
      }
    }
  });

  test("needs one Resolved per state, all of one figure", () => {
    assert.throws(() => layout([], { room: "lesson" }));
    const [a, b] = RESOLVED;
    assert.throws(() => layout([a, b], { room: "lesson", plan: [] }), /same figure/);
  });

  test("a network laid across that is too wide for the room is laid down, so a stored figure can be shown", () => {
    const label = (i) => `Step number ${i} of a longer process`;
    const nodes = Array.from({ length: 6 }, (_, i) => ({ id: `n${i}`, label: label(i) }));
    const edges = nodes.slice(1).map((n, i) => ({ from: nodes[i].id, to: n.id }));
    for (const style of ["flow", "states"]) {
      const figure = { format: 1, id: "wide", form: "network", network: { style, direction: "across", nodes, edges } };
      const session = { room: "lesson", facts: null, values: { estimates: {} } };
      const r = resolve(figure, session, statesOf(figure, session)[0]);
      const ink = (laid) => union(laid.items.map(itemBounds));
      const width = FIGURE.limits.list.find((l) => l.id === "width").lesson;
      const laid = layout([r], { room: "lesson" });
      assert.ok(ink(laid)[2] <= width, `${style}: ${ink(laid)[2]} wide`);
      assert.ok(ink(laid)[3] > ink(laid)[2], `${style}: laid down`);
      const page = layout([r], { room: "page" });
      assert.ok(ink(page)[2] <= ink(laid)[2] + 1, `${style}: the same on a page`);
    }
  });

  test("a table whose headings are wider than the room wraps them at a space or after an underscore, so it fits, on the page where example rows stay", () => {
    const columns = Array.from({ length: 8 }, (_, i) => `column_heading_${["one", "two", "three", "four", "five", "six", "seven", "eight", "nine", "ten", "eleven"][i]}`);
    const cells = columns.map((_, i) => String(i));
    const node = { id: "t", label: "t", compartments: [{ title: "rows", columns, lines: [{ cells }, { cells }] }] };
    const figure = { format: 1, id: "wide", form: "network", network: { style: "tables", nodes: [node] } };
    const session = { room: "page", facts: null, values: { estimates: {} } };
    const r = resolve(figure, session, statesOf(figure, session)[0]);
    const ink = (laid) => union(laid.items.map(itemBounds));
    const width = FIGURE.limits.list.find((l) => l.id === "width").page;
    const laid = layout([r], { room: "page" });
    assert.ok(!laid.refuse && ink(laid)[2] <= width, `${ink(laid)[2]} wide against ${width}`);
    const texts = laid.items.filter((it) => it.t === "text").map((it) => it.text);
    assert.ok(texts.includes("column_") && texts.includes("heading_") && texts.includes("eight"), "a heading broken after its underscores");
    assert.ok(!texts.some((t) => /^_|[^_ ]$/.test(t) && columns.some((c) => c.startsWith(t) && t !== c && !t.endsWith("_"))), "never inside a piece");
    // A figure that fits keeps its headings whole.
    const narrow = { ...figure, network: { style: "tables", nodes: [{ ...node, compartments: [{ title: "rows", columns: columns.slice(0, 2), lines: [{ cells: cells.slice(0, 2) }] }] }] } };
    const n = resolve(narrow, session, statesOf(narrow, session)[0]);
    assert.ok(layout([n], { room: "page" }).items.some((it) => it.t === "text" && it.text === columns[0]));
  });
});
