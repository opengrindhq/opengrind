// Tests of src/engine/address.js (package P3), on every resolved fixture: each name a part holds that
// the grammar reads as an address names that part, words find their part, and what names nothing is
// refused. Folding and whole words are also run against the conformance set's keys.

import assert from "node:assert/strict";
import { readFileSync, readdirSync } from "node:fs";
import path from "node:path";
import { describe, test } from "node:test";
import { fileURLToPath } from "node:url";

import { addressed, isAddress, keyOf, textsOf, wholeWord } from "../../src/engine/address.js";
import { resolve } from "../../src/engine/resolve.js";
import { statesOf } from "../../src/engine/state.js";

const here = path.dirname(fileURLToPath(import.meta.url));
const DIR = path.join(here, "fixtures/resolved");
const FIXTURES = readdirSync(DIR).filter((f) => f.endsWith(".json")).map((f) => [f, JSON.parse(readFileSync(path.join(DIR, f), "utf8"))]);
const NUMBER = /^\d+$/;

describe("addressed", () => {
  const lesson = { room: "lesson", facts: {}, values: {} };
  const resolved = (figure) => resolve(figure, lesson, statesOf(figure, lesson)[0]);
  const strips = { format: 1, id: "overwrite", form: "row", made: "writer", row: { strips: [{ label: "Before", cells: ["a", "b", "c"].map((text) => ({ text })) }, { label: "After", cells: ["a", "b", "X", "Y"].map((text) => ({ text })) }] } };

  test("a run of cells in a grid's row or column names each cell in order; a typed one must name a cell", () => {
    const grid = { format: 1, id: "pairs", form: "grid", made: "writer", grid: { cells: [["a", "b", "c"], ["d", "e", "f"], ["g", "h", "i"]] } };
    const got = resolved(grid);
    assert.deepEqual(addressed(got, "0/1..2").map((k) => k.split("/cells/")[1]), ["0#1", "0#2"]);
    assert.deepEqual(addressed(got, "1..2/0").map((k) => k.split("/cells/")[1]), ["1#0", "2#0"]);
    assert.equal(addressed(got, "1/2..1").refuse?.code, "bad-target");
    assert.equal(addressed(got, "1/2..0").refuse?.code, "bad-target");
    assert.equal(addressed(got, "0/2..3").refuse?.code, "bad-target");
  });

  test("a position counts every cell across the strips, the first strip's first, ranges included", () => {
    const got = resolved(strips);
    assert.deepEqual(addressed(got, "3"), ["/row/strips/1/cells#0"]);
    assert.deepEqual(addressed(got, "6"), ["/row/strips/1/cells#3"]);
    assert.deepEqual(addressed(got, "overwrite:2"), ["/row/strips/0/cells#2"]);
    assert.deepEqual(addressed(got, "2..4"), ["/row/strips/0/cells#2", "/row/strips/1/cells#0", "/row/strips/1/cells#1"]);
    assert.equal(addressed(got, "7").refuse?.code, "bad-target");
  });

  test("three strips of three cells: every cell answers to its place, and its words", () => {
    const grid = { format: 1, id: "grid", form: "row", made: "writer", row: { strips: ["ABC", "DEF", "GHI"].map((t) => ({ cells: [...t].map((text) => ({ text, sub: "1 driver" })) })) } };
    const got = resolved(grid);
    assert.deepEqual(addressed(got, "grid:4"), ["/row/strips/1/cells#1"]);
    assert.equal(addressed(got, "grid:0..8").length, 9);
    assert.deepEqual(addressed(got, 'grid:"E"'), addressed(got, "grid:4"));
  });

  test("every refusal of a target says what does answer, whatever failed", () => {
    const got = resolved(strips);
    for (const address of ["9", "1..9", "5..2", "#2", "a>b", "0/1", "before.7", "nothing"]) {
      const { hint } = addressed(got, address).refuse ?? {};
      assert.ok(hint?.includes("positions 0 to 6") && hint.includes("all"), `${address}: ${hint}`);
    }
  });

  test("the figure's own id is the whole figure; a refusal says what does answer", () => {
    const got = resolved(strips);
    assert.deepEqual(addressed(got, "overwrite:overwrite"), addressed(got, "all"));
    assert.deepEqual(addressed(got, "overwrite"), addressed(got, "all"));
    const { hint } = addressed(got, "overwrite:ids").refuse;
    for (const want of ["positions 0 to 6", '"Before"', "all"]) assert.ok(hint.includes(want), hint);
  });

  test("an edge's ends are nodes: two nodes with the same words are two ends", () => {
    const lesson = { room: "lesson", facts: {}, values: {} };
    for (const directed of [true, false]) {
      const figure = {
        format: 1, id: "f", form: "network", made: "writer",
        network: { style: "system", directed, nodes: [{ id: "a", label: "front" }, { id: "b", label: "worker" }, { id: "c", label: "worker" }], edges: [{ from: "a", to: "b" }, { from: "a", to: "c" }] },
      };
      const got = resolve(figure, lesson, statesOf(figure, lesson)[0]);
      const edges = got.parts.filter((p) => p.kind === "edge").map((p) => p.key);
      assert.deepEqual(addressed(got, "a>b"), [edges[0]]);
      assert.deepEqual(addressed(got, "a>c"), [edges[1]]);
      // An end is a node's id (or in a network made by from its name), never its words.
      assert.equal(addressed(got, "front>c").refuse?.code, "bad-target");
      assert.equal(Array.isArray(addressed(got, "c>a")), !directed);
      if (!directed) assert.deepEqual(addressed(got, "c>a"), [edges[1]]);
    }
  });

  test("a name that is an address and no bare number names its part", () => {
    for (const [file, resolved] of FIXTURES) {
      for (const part of resolved.parts) {
        for (const name of part.names) {
          // A part's words, quoted, may be said by other parts too: the next test reads them.
          if (NUMBER.test(name) || name.startsWith('"') || !isAddress(name)) continue;
          const got = addressed(resolved, name);
          assert.ok(Array.isArray(got) && got.includes(part.key), `${file}: ${name} -> ${JSON.stringify(got)} (wanted ${part.key})`);
        }
      }
    }
  });

  test("a part's own words, quoted, name it or a part with the same words, or are refused as ambiguous naming the parts", () => {
    for (const [file, resolved] of FIXTURES) {
      for (const part of resolved.parts) {
        for (const text of textsOf(resolved, part)) {
          if (!text.trim() || /["[\]]/.test(text) || [...text].length > 60) continue;
          const got = addressed(resolved, `"${text}"`);
          if (got.refuse?.code === "ambiguous") {
            assert.match(got.refuse.hint, / or /, `${file}: "${text}" names the parts it could be`);
            continue;
          }
          assert.ok(Array.isArray(got) && got.length === 1, `${file}: "${text}" -> ${JSON.stringify(got)}`);
          const hit = resolved.parts.find((p) => p.key === got[0]);
          assert.ok(textsOf(resolved, hit).some((t) => keyOf(t) === keyOf(text)), `${file}: "${text}" found ${hit.key}`);
        }
      }
    }
  });

  test("a bare position names one part, and one past the last is refused with bad-target", () => {
    for (const [file, resolved] of FIXTURES) {
      const first = addressed(resolved, "0");
      if (first.refuse) {
        assert.equal(first.refuse.code, "bad-target", file);
        continue;
      }
      let n = 0;
      while (!addressed(resolved, String(n)).refuse) n += 1;
      assert.equal(addressed(resolved, String(n)).refuse.code, "bad-target", file);
      const range = addressed(resolved, `0..${n - 1}`);
      assert.equal(range.length, n, `${file}: 0..${n - 1}`);
    }
  });

  test("all names every part, in written order; in a scene with no figure named, its first figure answers", () => {
    for (const [file, resolved] of FIXTURES) {
      const scene = resolved.figure.figures;
      const want = scene ? resolved.parts.filter((p) => p.path.startsWith("/figures/0/")) : resolved.parts;
      assert.deepEqual(addressed(resolved, "all"), want.map((p) => p.key), file);
      if (scene) assert.deepEqual(addressed(resolved, `${scene[1].id}:all`), resolved.parts.filter((p) => p.path.startsWith("/figures/1/")).map((p) => p.key), file);
    }
  });

  test("a figure named before the colon must be this one", () => {
    for (const [file, resolved] of FIXTURES) {
      if (resolved.figure.figures) continue;
      assert.ok(Array.isArray(addressed(resolved, `${resolved.figure.id}:all`)), file);
      assert.equal(addressed(resolved, `${resolved.figure.id}-other:all`).refuse?.code, "bad-target", file);
    }
  });

  test("an address no part answers to, a run's address and no address at all are refused", () => {
    for (const [file, resolved] of FIXTURES) {
      assert.equal(addressed(resolved, "nothing-here").refuse.code, "bad-target", file);
      assert.equal(addressed(resolved, '"words nobody wrote"').refuse.code, "bad-target", file);
      assert.deepEqual([addressed(resolved, "@i").refuse.code, addressed(resolved, "@i").refuse.at], ["unbound-name", "data.run"], file);
      assert.equal(addressed(resolved, "$wrote").refuse.code, "unbound-name", file);
      assert.equal(addressed(resolved, "not an address!").refuse.code, "bad-target", file);
    }
  });

  test("an edge is named from either end when its lines have no direction", () => {
    for (const [file, resolved] of FIXTURES) {
      const network = resolved.figure.network;
      if (!network || network.directed !== false) continue;
      for (const edge of network.edges ?? []) {
        const there = addressed(resolved, `${edge.from}>${edge.to}`);
        const back = addressed(resolved, `${edge.to}>${edge.from}`);
        assert.deepEqual(back, there, file);
      }
    }
  });

  test("words two parts answer to equally are refused, naming both, in a stored figure and a cue alike", () => {
    const resolved = {
      figure: { id: "f", form: "card", card: { lines: [{ text: "same" }, { text: "same" }] } },
      groups: [{ id: "first", each: false }],
      parts: [0, 1].map((i) => ({ key: `/card/lines#${i}`, path: `/card/lines/${i}`, kind: "cardline", names: [String(i), '"same"'], group: 0, order: i, hangs: [] })),
      marks: [],
    };
    assert.equal(addressed(resolved, '"same"', { stored: true }).refuse.code, "ambiguous");
    const cue = addressed(resolved, '"same"', { near: ["/card/lines#1"] }).refuse;
    assert.equal(cue.code, "ambiguous");
    assert.match(cue.hint, /name one, as 0 or 1/);
  });

  test("words a part and a part inside it both say name the outer one", () => {
    const resolved = {
      figure: { id: "f", form: "card", card: { lines: [{ text: "lane" }] } },
      groups: [{ id: "first", each: false }],
      parts: [
        { key: "outer", path: "/a", kind: "node", names: ["outer", '"lane"'], group: 0, order: 0, hangs: [] },
        { key: "inner", path: "/a/b", kind: "node", names: ["inner", '"lane"'], group: 0, order: 1, hangs: [], parent: "outer" },
      ],
      marks: [],
    };
    assert.deepEqual(addressed(resolved, '"lane"'), ["outer"]);
  });

  test("an exact match wins over a longer text that holds the words", () => {
    const resolved = {
      figure: { id: "f", form: "card", card: { lines: [{ text: "a key here" }, { text: "key" }] } },
      groups: [{ id: "first", each: false }],
      parts: ["a key here", "key"].map((text, i) => ({ key: `k${i}`, path: `/card/lines/${i}`, kind: "cardline", names: [String(i), `"${text}"`], group: 0, order: i, hangs: [] })),
      marks: [],
    };
    assert.deepEqual(addressed(resolved, '"KEY"'), ["k1"]);
    assert.ok(wholeWord("key", "a key here") && !wholeWord("key", "keys"));
  });
});
