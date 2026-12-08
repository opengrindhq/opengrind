// Tests of test/tools/layout-all.mjs's interview list: it shows the size the gate measured, the ink, beside the laid
// size, which is larger by the band kept round a figure for marks. A figure laid 697 by 591 fitted the 800 by 500 room,
// since its ink is 585 by 479, and the old line printed only the laid size.

import assert from "node:assert/strict";
import { describe, test } from "node:test";

import { check } from "../../src/engine/layout/check.js";
import { exampleHeader, exampleLine, inkOf } from "./layout-all.mjs";

const box = (part, x, y, w, h) => ({ t: "box", x, y, w, h, shape: "rect", stroke: "ink", part, role: "box" });
const laid = (items, width, height) => ({ id: "probe", width, height, inner: [56, 56, width - 112, height - 112], items, parts: {}, reveal: [items.map((_, i) => i)] });

describe("the interview list", () => {
  test("a figure laid taller than the room fits when its ink does, and the line says which size is which", async () => {
    const figure = laid([box("a", 56, 56, 585, 479)], 697, 591);
    assert.deepEqual(check(figure, [], "interview").filter((p) => p.code === "too-big"), []);
    const ink = await inkOf(figure);
    assert.deepEqual(ink, { inkWidth: 585, inkHeight: 479 });
    const line = exampleLine({ source: "q/labels", ...ink, width: 697, height: 591, over: [] });
    assert.match(line, /ink 585 by 479 \(laid 697 by 591 with the band for marks\)$/);
    assert.match(exampleHeader(800, 500, 1, 1), /800 by 500, measured on the ink, as the gate does\): 1 of 1 fit/);
  });

  test("ink past the room is over, and its line names the measure against the limit", async () => {
    const figure = laid([box("a", 56, 56, 585, 556)], 697, 668);
    const over = check(figure, [], "interview").filter((p) => p.code === "too-big");
    assert.deepEqual(over.map((p) => [p.have, p.limit]), [[556, 500]]);
    const line = exampleLine({ source: "q/labels", ...(await inkOf(figure)), width: 697, height: 668, over });
    assert.match(line, /ink 585 by 556 .* over: 556 against 500$/);
  });
});
