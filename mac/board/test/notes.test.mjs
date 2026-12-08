// Tests of the notes column's pure rules (src/notes.js): its width and which groups fold when the groups change. The
// overflow fold and the clicks are measured on the page, in the replays.

import assert from "node:assert/strict";
import { test } from "node:test";

import { NOTES_LEAST, NOTES_MOST, foldsAfter, notesWidth } from "../src/notes.js";

const g = (title, n) => ({ title, lines: Array.from({ length: n }, (_, i) => `${title} ${i}`) });

test("the column takes its share of the board, within its least and largest width", () => {
  assert.equal(notesWidth(400), NOTES_LEAST);
  assert.equal(notesWidth(5000), NOTES_MOST);
  assert.ok(notesWidth(1000) > NOTES_LEAST && notesWidth(1000) < NOTES_MOST);
});

test("a new group folds every earlier one and opens itself", () => {
  assert.deepEqual(foldsAfter([], [g("a", 1)]), [false]);
  assert.deepEqual(foldsAfter([g("a", 2)], [g("a", 2), g("b", 1)]), [true, false]);
  assert.deepEqual(foldsAfter([g("a", 2), g("b", 3)], [g("a", 2), g("b", 3), g("c", 1)]), [true, true, false]);
});

test("lines added to the last group leave every fold as it was", () => {
  assert.equal(foldsAfter([g("a", 2), g("b", 1)], [g("a", 2), g("b", 2)]), null);
  assert.equal(foldsAfter([g("a", 2)], [g("a", 2)]), null);
});

test("fewer groups or lines start afresh", () => {
  assert.deepEqual(foldsAfter([g("a", 2), g("b", 3)], [g("a", 1)]), [false]);
  assert.deepEqual(foldsAfter([g("a", 2), g("b", 3)], [g("a", 1), g("b", 1)]), [true, false]);
  assert.deepEqual(foldsAfter([g("a", 2), g("b", 3)], []), []);
});
