// Tests of src/engine/report.js (package P3): the board's text for a model, from formats/sheet.json's
// words, cut to its most by sheet.json report.cut. Report texts are also run against the conformance set.

import assert from "node:assert/strict";
import { describe, test } from "node:test";

import { sheet as SHEET } from "../../src/engine/formats.js";
import { filled, reportText } from "../../src/engine/report.js";

const W = SHEET.report;
const length = (text) => [...text].length;
const group = (id, shown, parts, partsShown) => ({ id, shown, parts, partsShown });
const figure = (id, extra = {}) => ({ id, form: "row", title: `the ${id}`, made: "code", groups: [group("first", true, 1, 1)], marks: [], ...extra });

describe("reportText", () => {
  test("an empty board is the empty line alone", () => {
    assert.equal(reportText({ through: 0, focus: null, figures: [] }), W.empty);
  });

  test("the lines: head, focus, then one line per figure, oldest first", () => {
    const text = reportText({ through: 1, focus: "b", figures: [figure("a"), figure("b")] });
    const lines = text.split("\n");
    assert.equal(lines[0], W.head);
    assert.equal(lines[1], filled(W.focus, { id: "b" }));
    assert.ok(lines[2].startsWith(filled(W.figure, { id: "a", form: "row", title: "the a" })));
    assert.ok(lines[3].startsWith(filled(W.figure, { id: "b", form: "row", title: "the b" })));
  });

  test("a figure's line: style, illustration, shown and partly, next or all, marks with hidden ones", () => {
    const groups = [group("one", true, 1, 1), group("two", false, 3, 1), group("three", false, 2, 0)];
    const marks = [
      { id: "m1", kind: "pointer", at: ["0"], words: "here", hidden: false },
      { id: "m2", kind: "cross", at: ["1", "2"], hidden: true },
      { id: "m3", kind: "arrow", at: ["0"], to: "g:3", hidden: false },
    ];
    const line = reportText({ through: 1, focus: null, figures: [figure("f", { style: "stack", illustration: true, groups, marks, values: "1 2 3", count: 3 })] }).split("\n")[1];
    const want =
      filled(W.styled, { id: "f", form: "row", style: "stack", title: "the f" }) +
      W.illustration +
      filled(W.shown, { groups: ["one", filled(W.partly, { group: "two", shown: 1, parts: 3 })].join(W.join) }) +
      filled(W.next, { group: "two" }) +
      filled(W.values, { values: "1 2 3" }) +
      filled(W.marks, {
        marks: [
          filled(W.mark, { id: "m1", at: "0" }) + filled(W.markWords, { words: "here" }),
          filled(W.hidden, { mark: filled(W.mark, { id: "m2", at: ["1", "2"].join(W.atJoin) }) }),
          filled(W.markTo, { id: "m3", at: "0", to: "g:3" }),
        ].join(W.join),
      });
    assert.equal(line, want);
    const all = reportText({ through: 1, focus: null, figures: [figure("f")] }).split("\n")[1];
    assert.ok(all.endsWith(W.all));
    const gone = reportText({ through: 1, focus: null, figures: [figure("f", { gone: true })] }).split("\n")[1];
    assert.equal(gone, filled(W.gone, { id: "f" }));
  });

  test("an over-long text: lines go short oldest first, then short lines are dropped and counted", () => {
    const long = (id) => figure(id, { title: "x".repeat(60) });
    for (let n = 1; n <= 40; n++) {
      const figures = Array.from({ length: n }, (_, i) => long(`f${i}`));
      const text = reportText({ through: 1, focus: `f${n - 1}`, figures });
      assert.ok(length(text) <= W.most, `${n}: ${length(text)}`);
      const lines = text.split("\n");
      assert.equal(lines[0], W.head);
      assert.equal(lines[1], filled(W.focus, { id: `f${n - 1}` }));
      const shorts = lines.map((l, i) => [l, i]).filter(([l]) => /^f\d+\.$/.test(l)).map(([, i]) => i);
      const fulls = lines.map((l, i) => [l, i]).filter(([l]) => l.includes("(row)")).map(([, i]) => i);
      if (shorts.length && fulls.length) assert.ok(Math.max(...shorts) < Math.min(...fulls), `${n}: older lines go short first`);
      const dropped = lines.find((l) => l === filled(W.dropped, { count: n - (shorts.length + fulls.length) }));
      if (shorts.length + fulls.length < n) assert.ok(dropped, `${n}: the drop is counted`);
    }
  });
});
