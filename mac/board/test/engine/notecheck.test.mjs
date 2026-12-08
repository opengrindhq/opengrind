// A note's own numbers (notecheck.js, figure.json engine.note): what is refused with bad-number, and that ordinary notes never are.

import assert from "node:assert/strict";
import { describe, test } from "node:test";

import { createBoard } from "../../src/engine/board.js";
import { check } from "../../src/engine/layout/check.js";
import { layout } from "../../src/engine/layout/index.js";
import { placeMarks } from "../../src/engine/layout/marks.js";
import { checkNote } from "../../src/engine/notecheck.js";
import { fakeHost } from "./board-fakes.mjs";
import { EXAMPLES } from "./run-examples.mjs";

const refused = (words, values = new Map()) => checkNote(words, values, "at step 2 of 4 of the run");
const fine = (words, values = new Map()) => assert.equal(refused(words, values), null, words);

describe("a note's sums", () => {
  test("a product or a sum written out with a wrong result is refused, with the right result in the hint", () => {
    for (const [words, hint] of [
      ["2 × 5 = 11", /2 × 5 is 10/],
      ["2 x 5 = 12", /2 x 5 is 10/],
      ["3 * 4 = 13", /3 \* 4 is 12/],
      ["3 + 4 = 8", /3 \+ 4 is 7/],
      ["9 - 4 = 6", /9 - 4 is 5/],
      ["9 − 4 = 6", /9 − 4 is 5/],
      ["2 + 3 × 4 = 20", /2 \+ 3 × 4 is 14/],
      ["1 + 2 + 3 = 7", /is 6/],
      ["area: 4 × 3 = 11 → best 12", /4 × 3 is 12/],
    ]) {
      const got = refused(words);
      assert.equal(got?.code, "bad-number", words);
      assert.match(got.hint, hint, words);
    }
  });

  test("a right sum, in any writing, is left alone", () => {
    for (const words of ["2 × 5 = 10", "2 x 5 = 10", "2×5=10", "3 + 4 = 7", "9 - 4 = 5", "2 + 3 × 4 = 14", "1,000 × 2 = 2,000", "2.3 × 1.1 = 2.5", "0.1 + 0.2 = 0.3",
      "2 × 5 = 10 → best 10", "w = 2 × 5 = 10", "10 = 2 × 5", "3 × 1 = 3, then drop 2", "area 2 × 1 = 2"]) fine(words);
  });

  test("a result with a magnitude suffix or any letter after it is not a plain number, so it is not read", () => {
    for (const words of ["water < 20,000 × 100,000 = 2B", "20,000 × 100,000 = 2B", "20,000 × 100,000 = 2 B", "5 × 1,000 = 5k", "5 × 1,000 = 5K", "3 × 2 = 6M", "4 × 5 = 20bn",
      "20,000 × 100,000 = 2 billion", "20,000 × 100,000 = 2 million", "5 × 1,000 = 5 thousand", "2 × 3 = 6e9", "1,000 × 1,000 = 1M steps"]) fine(words);
  });

  test("a wrong result followed by an ordinary word is still refused", () => {
    for (const [words, hint] of [["2 × 5 = 11 squares", /2 × 5 is 10/], ["4 × 3 = 11 best", /4 × 3 is 12/], ["20,000 × 100,000 = 2 steps", /is 2000000000/]]) {
      const got = refused(words);
      assert.equal(got?.code, "bad-number", words);
      assert.match(got.hint, hint, words);
    }
  });

  test("a sum that is part of a longer one, a bracketed one or a range is not read", () => {
    for (const words of ["(2 + 3) × 4 = 20", "10 ÷ 2 × 3 = 15", "2 × 5 = 10 + 1 = 11", "pages 1-3 = 3", "2 × 5 = 10%", "x2 × 3 = 6", "8 / 2 = 5", "2^2 × 3 = 12", "2 × (1 + 3) = 8"]) fine(words);
  });
});

describe("a note that corrects itself", () => {
  test("a sum cut off by an ellipsis and another sum after it is refused", () => {
    for (const words of ["2 × 4... → 2 × 2 = 4", "2 × 4… no, 2 × 2 = 4", "1 + 2... then 1 + 3 = 4"]) {
      const got = refused(words);
      assert.equal(got?.code, "bad-number", words);
      assert.match(got.hint, /corrects itself/, words);
    }
  });

  test("an ellipsis alone, or before the same sum, is left alone", () => {
    for (const words of ["wait... then drop 2", "2 × 4... = 8", "2 × 4... 2 × 4 = 8", "left 0 → 1..."]) fine(words);
  });
});

describe("a note's variables", () => {
  const values = new Map([["best", 3], ["left", 0], ["right", 2], ["row", 4]]);

  test("a variable of the run given another number than it has now is refused, with its value in the hint", () => {
    for (const words of ["2 × 5 = 10 → best 10", "best = 10", "best: 10", "Best stays 21", "best stays at 21", "best is now 4", "left 1, right 2", "tank 2, best 3 → 2 × 1 = 2, right 3"]) {
      const got = refused(words, values);
      assert.equal(got?.code, "bad-number", words);
      assert.match(got.hint, /the run has \w+ at \d+ at step 2 of 4 of the run, and the note says \d+/, words);
    }
    assert.match(refused("best stays 21", values).hint, /best at 3 at step 2 of 4 of the run, and the note says 21/);
  });

  test("the right number, another word, a past or coming value and a change are left alone", () => {
    for (const words of ["best 3", "best = 3", "best stays 3", "best 3 so far", "best stays at 3", "left 0, right 2", "best was 3", "best 3 → 10", "best 3 -> 10", "then best 10", "next best 10",
      "if best 10", "after that best 4", "best 3 x 2", "best 3 + 2", "bestest 10", "row 2 sums to 7", "new best", "best of 10"]) fine(words, values);
  });

  test("with no run on the board, no variable is read", () => {
    fine("best 10");
  });
});

describe("a note on the board", () => {
  const two = EXAMPLES.find((e) => e.name === "two-sum");
  /** A lesson board holding a two-sum run, at its step `at`. */
  function boardAt(at) {
    const board = createBoard({ layout, placeMarks, check, host: fakeHost() });
    board.open({ room: "lesson", facts: two.facts, figures: [], values: {}, runs: [two.run] });
    let seq = 0;
    const cue = (text) => {
      seq += 1;
      const [verb] = text.split(" ");
      const words = /^note "(.*)"$/.exec(text)?.[1];
      return board.apply({ text: `[BOARD ${text}]`, cues: [{ verb, text, args: words === undefined ? {} : { words } }] }, seq).results[0];
    };
    assert.equal(cue(`run ${two.run.solution}`).ok, true);
    for (let k = 0; k < at; k += 1) assert.equal(cue("step").ok, true);
    return { cue, board };
  }

  test("a note that gives a variable the wrong number is refused with its step and value, and one that gives its value is drawn", () => {
    const { cue } = boardAt(2);
    const wrong = cue('note "-2 + 11 = 9 → value 5"');
    assert.equal(wrong.ok, false);
    assert.equal(wrong.code, "bad-number");
    assert.match(wrong.hint, /the run has value at -2 at step 2 of 4 of the run, and the note says 5/);
    assert.equal(cue('note "value -2, target 9 → 9 - -2 is 11"').ok, true);
  });

  test("the trial refuses the note as the cue would, after the step cue of the same reply, and leaves the board as it was", () => {
    const { board } = boardAt(1);
    const tag = (text, cues) => ({ text: `[BOARD ${text}]`, cues });
    const step = tag("step", [{ verb: "step", text: "step", args: {} }]);
    const note = (words) => tag(`note "${words}"`, [{ verb: "note", text: `note "${words}"`, args: { words } }]);
    const before = JSON.stringify(board.report());
    // At step 1 the run has value 5; after the step of the same reply it has -2.
    assert.equal(board.trial([step], note("value 5"))[1][0].ok, false);
    assert.equal(board.trial([step], note("value -2"))[1][0].ok, true);
    assert.equal(board.trial([], note("value 5"))[0][0].ok, true);
    assert.equal(JSON.stringify(board.report()), before);
  });

  test("a note with a wrong sum is refused with no run on the board, and a plain note is drawn", () => {
    const board = createBoard({ layout, placeMarks, check, host: fakeHost() });
    board.open({ room: "lesson", facts: {}, figures: [], values: {}, runs: [] });
    const note = (words) => board.apply({ text: `[BOARD note "${words}"]`, cues: [{ verb: "note", text: `note "${words}"`, args: { words } }] }, 1).results[0];
    assert.equal(note("2 × 4 = 9").code, "bad-number");
    assert.equal(note("2 × 4... → 2 × 2 = 4").code, "bad-number");
    assert.equal(note("2 × 4 = 8").ok, true);
  });
});
