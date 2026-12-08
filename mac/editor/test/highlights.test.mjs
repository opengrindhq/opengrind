import assert from "node:assert/strict";
import { describe, test } from "node:test";

import { EditorState } from "@codemirror/state";

import { checkHighlightKind, clearHighlights, highlightedLines, highlightField, setHighlights } from "../src/highlights.js";

const doc = ["def f(x):", "    y = x + 1", "    return y", "", "print(f(1))"].join("\n");

function stateWith(...effects) {
  let state = EditorState.create({ doc, extensions: [highlightField] });
  for (const effect of effects) state = state.update({ effects: effect }).state;
  return state;
}

describe("line highlights", () => {
  test("highlights the requested lines, ignoring out-of-range and non-integer ones", () => {
    const state = stateWith(setHighlights.of({ kind: "error", lines: [3, 2, 2, 0, 99, 1.5, -1] }));
    assert.deepEqual(highlightedLines(state, "error"), [2, 3]);
    assert.deepEqual(highlightedLines(state, "info"), []);
  });

  test("a new set of one kind replaces that kind only", () => {
    const state = stateWith(
      setHighlights.of({ kind: "error", lines: [2] }),
      setHighlights.of({ kind: "info", lines: [5] }),
      setHighlights.of({ kind: "error", lines: [3] }),
    );
    assert.deepEqual(highlightedLines(state, "error"), [3]);
    assert.deepEqual(highlightedLines(state, "info"), [5]);
  });

  test("the same line can carry both kinds", () => {
    const state = stateWith(setHighlights.of({ kind: "error", lines: [2] }), setHighlights.of({ kind: "info", lines: [2] }));
    assert.deepEqual(highlightedLines(state, "error"), [2]);
    assert.deepEqual(highlightedLines(state, "info"), [2]);
  });

  test("clearing one kind keeps the other; clearing all removes everything", () => {
    let state = stateWith(setHighlights.of({ kind: "error", lines: [2] }), setHighlights.of({ kind: "info", lines: [3] }));
    state = state.update({ effects: clearHighlights.of("error") }).state;
    assert.deepEqual(highlightedLines(state, "error"), []);
    assert.deepEqual(highlightedLines(state, "info"), [3]);
    state = state.update({ effects: clearHighlights.of(null) }).state;
    assert.deepEqual(highlightedLines(state, "info"), []);
  });

  test("highlights follow their line when lines are inserted above", () => {
    let state = stateWith(setHighlights.of({ kind: "error", lines: [3] }));
    state = state.update({ changes: { from: 0, insert: "import sys\n\n" } }).state;
    assert.deepEqual(highlightedLines(state, "error"), [5]);
    assert.equal(state.doc.line(5).text, "    return y");
  });

  test("editing inside a highlighted line keeps the highlight", () => {
    let state = stateWith(setHighlights.of({ kind: "error", lines: [2] }));
    const line = state.doc.line(2);
    state = state.update({ changes: { from: line.to, insert: " * 2" } }).state;
    assert.deepEqual(highlightedLines(state, "error"), [2]);
  });

  test("a highlight whose line is joined into the previous one is dropped", () => {
    let state = stateWith(setHighlights.of({ kind: "error", lines: [3] }));
    // Delete from the middle of line 2 into line 3: line 3's start no longer starts a line.
    const from = state.doc.line(2).from + 5;
    const to = state.doc.line(3).from + 4;
    state = state.update({ changes: { from, to } }).state;
    assert.deepEqual(highlightedLines(state, "error"), []);
  });

  test("deleting a highlighted line removes its highlight instead of moving it down", () => {
    let state = stateWith(setHighlights.of({ kind: "error", lines: [3, 5] }));
    state = state.update({ changes: { from: state.doc.line(3).from, to: state.doc.line(4).from } }).state;
    assert.equal(state.doc.line(3).text, "");
    assert.deepEqual(highlightedLines(state, "error"), [4], "line 5 moved up to 4; line 3's highlight is gone");
  });

  test("deleting a highlighted last line removes its highlight", () => {
    let state = stateWith(setHighlights.of({ kind: "info", lines: [5] }));
    state = state.update({ changes: { from: state.doc.line(4).to, to: state.doc.length } }).state;
    assert.deepEqual(highlightedLines(state, "info"), []);
  });

  test("deleting lines above a highlight moves it up", () => {
    let state = stateWith(setHighlights.of({ kind: "error", lines: [5] }));
    state = state.update({ changes: { from: state.doc.line(2).from, to: state.doc.line(4).from } }).state;
    assert.deepEqual(highlightedLines(state, "error"), [3]);
    assert.equal(state.doc.line(3).text, "print(f(1))");
  });

  test("rejects unknown kinds", () => {
    assert.equal(checkHighlightKind("info"), "info");
    assert.throws(() => checkHighlightKind("warning"), /unknown highlight kind "warning"; expected one of error, info/);
    assert.throws(() => checkHighlightKind(undefined), TypeError);
  });
});
