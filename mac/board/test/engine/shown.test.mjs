// A box of compartments drawn for what is shown (figure.json reveal.whole, src/engine/layout/shown.js): on the real layout,
// a class shown at its first stage has its shown lines together and ends under the last, and no box moves.

import assert from "node:assert/strict";
import { describe, test } from "node:test";

import { createBoard } from "../../src/engine/board.js";
import { check } from "../../src/engine/layout/check.js";
import { itemBounds } from "../../src/engine/layout/frame.js";
import { layout } from "../../src/engine/layout/index.js";
import { placeMarks } from "../../src/engine/layout/marks.js";
import { defectsOf } from "../tools/defects.mjs";
import { fakeHost } from "./board-fakes.mjs";

/** Two classes in two stages: the second adds a field between two fields, a method, and a field of the other class. */
const FIGURE = {
  format: 1, id: "kinds", form: "network", made: "writer", title: "Two classes",
  reveal: [{ id: "base" }, { id: "more" }],
  network: {
    style: "classes", direction: "down", directed: true,
    nodes: [
      { id: "holder", label: "Holder", layer: 0, compartments: [
        { id: "holder-fields", lines: [{ text: "items: list" }, { text: "log: Log", reveal: "more" }, { text: "next: long" }] },
        { id: "holder-methods", lines: [{ text: "add(item)" }, { text: "count(): int" }, { text: "drain(): list", reveal: "more" }] },
      ] },
      { id: "item", label: "Item", layer: 1, compartments: [{ id: "item-fields", lines: [{ text: "size: int" }, { text: "weight: int", reveal: "more" }] }] },
    ],
    edges: [{ from: "holder", to: "item", kind: "holds", many: "many" }],
  },
};

let seq = 0;
function shownAt(cues) {
  const host = fakeHost();
  const board = createBoard({ layout, placeMarks, check, host });
  board.open({ room: "lesson", facts: {}, figures: [FIGURE], values: {} });
  for (const cue of cues) assert.ok(board.apply({ text: "[BOARD …]", cues: [{ verb: cue[0], text: cue[0], args: cue[1] }] }, ++seq).results[0].ok);
  return host.written.get("kinds");
}

/** Per class box: its box, and the boxes of its shown words below its name. */
function classes({ laid, shown }) {
  const on = new Set(shown);
  return Object.fromEntries(["holder", "item"].map((id) => {
    const boxAt = laid.parts[id].items.find((i) => laid.items[i].t === "box");
    const box = itemBounds(laid.items[boxAt]);
    const words = [...on].filter((i) => laid.items[i].t === "text" && laid.items[i].within === boxAt && !laid.parts[id].items.includes(i)).map((i) => itemBounds(laid.items[i])).sort((a, b) => a[1] - b[1]);
    return [id, { box, words }];
  }));
}

describe("a box of compartments drawn for what is shown", () => {
  test("at the first stage the shown lines close up and the box ends under the last; no box moves", () => {
    const first = classes(shownAt([["show", { figure: "kinds" }]]));
    const all = classes(shownAt([["show", { figure: "kinds", upto: "all" }]]));
    for (const id of ["holder", "item"]) {
      const { box, words } = first[id];
      assert.deepEqual(box.slice(0, 3), all[id].box.slice(0, 3), `${id} keeps its place and width`);
      const under = box[1] + box[3] - Math.max(...words.map((w) => w[1] + w[3]));
      const underAll = all[id].box[1] + all[id].box[3] - Math.max(...all[id].words.map((w) => w[1] + w[3]));
      assert.ok(under <= underAll + 0.5, `${id}: ${under} px under its last shown line, as under its last line when all is shown`);
      const gaps = (list) => list.slice(1).map((w, i) => w[1] - (list[i][1] + list[i][3]));
      assert.ok(Math.max(...gaps(words)) <= Math.max(...gaps(all[id].words)) + 0.5, `${id}: no blank row between shown lines`);
    }
  });

  test("the line between the classes still meets the box it leaves, and the drawn figure reads clean", () => {
    const drawn = shownAt([["show", { figure: "kinds" }]]);
    const { laid, shown, markItems } = drawn;
    const holder = classes(drawn).holder.box;
    const edge = Object.entries(laid.parts).find(([k]) => k.startsWith("/network/edges"))[1].items.map((i) => laid.items[i]).find((it) => it.t === "line");
    const ends = [edge.pts[0], edge.pts.at(-1)];
    assert.ok(ends.some(([x, y]) => Math.abs(y - (holder[1] + holder[3])) < 1 && x >= holder[0] && x <= holder[0] + holder[2]), JSON.stringify(ends));
    const visible = { ...laid, items: laid.items.map((it, i) => (shown.includes(i) ? it : { ...it, t: "text", text: "", x: 0, y: 0, w: 0, h: 0 })) };
    const counts = defectsOf(visible, markItems).counts;
    assert.equal(counts["line-through-box"] + counts["words-on-box"] + counts["box-on-box"], 0, JSON.stringify(counts));
  });
});
