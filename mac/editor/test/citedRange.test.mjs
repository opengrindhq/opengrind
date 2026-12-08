import assert from "node:assert/strict";
import { describe, test } from "node:test";

import { EditorState } from "@codemirror/state";

import { citedRange, citedRangeField, clampLines, setCitedRange } from "../src/citedRange.js";

const doc = ["def f(x):", "    y = x + 1", "    return y", "", "print(f(1))"].join("\n");

function cited(first, last) {
  const state = EditorState.create({ doc, extensions: [citedRangeField] });
  return state.update({ effects: setCitedRange.of({ first, last }) }).state;
}

describe("cited range", () => {
  test("marks the cited lines, clamped to the document", () => {
    assert.deepEqual(citedRange(cited(2, 3)), [2, 3]);
    assert.deepEqual(citedRange(cited(4, 99)), [4, 5]);
    assert.deepEqual(citedRange(cited(0, 0)), [1, 1]);
    assert.deepEqual(clampLines(cited(1, 1).doc, 3, 2), { first: 3, last: 3 });
  });

  test("lines past the end of the file mark nothing", () => {
    assert.equal(clampLines(cited(1, 1).doc, 500, 510), null);
    assert.equal(citedRange(cited(500, 510)), null);
  });

  test("a new citation replaces the last one, and null clears it", () => {
    let state = cited(2, 3).update({ effects: setCitedRange.of({ first: 5, last: 5 }) }).state;
    assert.deepEqual(citedRange(state), [5, 5]);
    state = state.update({ effects: setCitedRange.of(null) }).state;
    assert.equal(citedRange(state), null);
  });

  test("an edit clears it", () => {
    const state = cited(2, 3).update({ changes: { from: 0, insert: "# a\n" } }).state;
    assert.equal(citedRange(state), null);
  });

  test("the candidate moving out of the lines clears it; moving within them, or the host moving the cursor, keeps it", () => {
    const start = cited(2, 3);
    const inside = start.update({ selection: { anchor: start.doc.line(3).from + 2 }, userEvent: "select.pointer" }).state;
    assert.deepEqual(citedRange(inside), [2, 3]);
    const byHost = start.update({ selection: { anchor: start.doc.line(5).from } }).state;
    assert.deepEqual(citedRange(byHost), [2, 3]);
    const outside = start.update({ selection: { anchor: start.doc.line(5).from }, userEvent: "select.pointer" }).state;
    assert.equal(citedRange(outside), null);
    const byKey = start.update({ selection: { anchor: start.doc.line(1).from }, userEvent: "select" }).state;
    assert.equal(citedRange(byKey), null);
  });
});
