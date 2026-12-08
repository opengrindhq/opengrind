import assert from "node:assert/strict";
import { describe, test } from "node:test";

import { EditorState, Text } from "@codemirror/state";

import { changeMarks, changeMarksOf, lineMarks, lineRuns, setChangeStart } from "../src/changeMarks.js";

const text = (s) => Text.of(s.split("\n"));
const marks = (start, now) => Object.fromEntries(lineMarks(start === null || start === undefined ? start : text(start), text(now)));

describe("lineMarks", () => {
  test("an unchanged file has no marks", () => {
    assert.deepEqual(marks("a\nb\nc", "a\nb\nc"), {});
  });

  test("a changed line, added lines and a deletion are each marked on the file as it is now", () => {
    assert.deepEqual(marks("a\nb\nc", "a\nB\nc"), { 2: "modified" });
    assert.deepEqual(marks("a\nc", "a\nb1\nb2\nc"), { 2: "added", 3: "added" });
    assert.deepEqual(marks("a\nb\nc", "a\nc"), { 2: "deleted" }, "the line the deletion sits above");
  });

  test("a deletion at the end marks the last line", () => {
    assert.deepEqual(marks("a\nb\nc", "a\nb"), { 2: "deleted" });
  });

  test("a new file is all added; no start marks nothing", () => {
    assert.deepEqual(marks(null, "x\ny"), { 1: "added", 2: "added" });
    assert.deepEqual(marks(undefined, "x\ny"), {});
  });
});

describe("change marks in a state", () => {
  test("follow edits once a start is set, and go when the text is back to its start", () => {
    let state = EditorState.create({ doc: "one\ntwo\nthree", extensions: [changeMarks] });
    assert.deepEqual(Object.fromEntries(changeMarksOf(state)), {}, "no start, no marks");
    state = state.update({ effects: setChangeStart.of("one\ntwo\nthree") }).state;
    state = state.update({ changes: { from: 4, to: 7, insert: "TWO" } }).state;
    assert.deepEqual(Object.fromEntries(changeMarksOf(state)), { 2: "modified" });
    state = state.update({ changes: { from: state.doc.length, insert: "\nfour" } }).state;
    assert.deepEqual(Object.fromEntries(changeMarksOf(state)), { 2: "modified", 4: "added" });
    state = state.update({ changes: { from: 0, to: state.doc.length, insert: "one\ntwo\nthree" } }).state;
    assert.deepEqual(Object.fromEntries(changeMarksOf(state)), {});
  });

  test("a null start marks every line as added", () => {
    const state = EditorState.create({ doc: "a\nb", extensions: [changeMarks] }).update({ effects: setChangeStart.of(null) }).state;
    assert.deepEqual(Object.fromEntries(changeMarksOf(state)), { 1: "added", 2: "added" });
  });

  test("a start that isn't text is refused", () => {
    const state = EditorState.create({ doc: "a", extensions: [changeMarks] });
    assert.throws(() => state.update({ effects: setChangeStart.of(3) }).state, TypeError);
  });
});

describe("lineRuns", () => {
  test("keeps the common lines and says what each stretch between them adds and removes", () => {
    assert.deepEqual(lineRuns(["a", "b", "c"], ["a", "B", "c", "d"]), [
      { atB: 1, added: 1, removed: 1 },
      { atB: 3, added: 1, removed: 0 },
    ]);
    assert.deepEqual(lineRuns(["a", "b"], ["b"]), [{ atB: 0, added: 0, removed: 1 }]);
    assert.deepEqual(lineRuns(["x"], ["x"]), []);
  });
});
