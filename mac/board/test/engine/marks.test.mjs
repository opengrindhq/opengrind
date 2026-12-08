// Tests of src/engine/marks.js (package P3): ids and caps by formats/figure.json marks. Mark ids from
// text are also run against the conformance set's markids.

import assert from "node:assert/strict";
import { describe, test } from "node:test";

import { figure as RULES } from "../../src/engine/formats.js";
import { KINDS, idFor, markId, setMark } from "../../src/engine/marks.js";

describe("marks", () => {
  test("the kinds are figure.json's closed marks, each with what it keeps", () => {
    assert.deepEqual(Object.keys(KINDS), RULES.closed.mark);
    for (const spec of Object.values(KINDS)) assert.ok(Number.isInteger(spec.keeps) && spec.keeps > 0);
  });

  test("when a kind is full, the oldest of that kind goes", () => {
    for (const [kind, spec] of Object.entries(KINDS)) {
      let marks = [];
      const gone = [];
      for (let i = 0; i <= spec.keeps; i++) {
        const out = setMark(marks, { id: `m${i}`, kind });
        marks = out.marks;
        gone.push(...out.gone);
      }
      assert.equal(marks.length, spec.keeps, kind);
      assert.deepEqual(gone, ["m0"], kind);
    }
  });

  test("the same id replaces a mark, which counts as set now: it goes last and is the newest of its kind", () => {
    const one = setMark([], { id: "a", kind: "pointer", words: "x" }).marks;
    const two = setMark(setMark(one, { id: "b", kind: "pointer" }).marks, { id: "a", kind: "pointer", words: "y" }).marks;
    assert.deepEqual(two.map((m) => [m.id, m.words]), [["b", undefined], ["a", "y"]]);
  });

  test("an id without one written: a pointer's text, a highlight's tone, else the kind and a count", () => {
    assert.equal(idFor({ kind: "pointer", text: "Look Here" }, new Set()), markId("Look Here"));
    assert.equal(idFor({ kind: "highlight", tone: "good" }, new Set()), "good");
    assert.equal(idFor({ kind: "cross" }, new Set(["cross-1"])), "cross-2");
    assert.equal(idFor({ kind: "cross", id: "own" }, new Set()), "own");
  });
});
