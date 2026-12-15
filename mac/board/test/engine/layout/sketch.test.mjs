// Tests of src/engine/layout/sketch.js (package P5).

import assert from "node:assert/strict";
import { describe, test } from "node:test";

import { figure as FIGURE } from "../../../src/engine/formats.js";
import { layout } from "../../../src/engine/layout/index.js";
import { readShape } from "../../../src/engine/layout/sketch.js";
import { pictureNamed } from "../../../src/pictures.js";
import { IDS, validator } from "../validate.mjs";
import { fits, planOf, sharedTests, word, written } from "./layout-b.mjs";

const { validate } = validator();
const lay = (resolved, room = "lesson") => layout([resolved], { room, plan: planOf(resolved) });
const sketch = (parts) => written({ id: "made-up", form: "picture", title: "made up", picture: { sketch: { parts } } });
const itemsOf = (laid, key, t) => laid.parts[key].items.map((i) => laid.items[i]).filter((it) => !t || it.t === t);

await sharedTests("sketch", { describe, test, assert, layout, validate, IDS, FIGURE });

describe("sketch", () => {
  test("reads each shape by figure.json's grammar, and leaves out what doesn't read", () => {
    assert.deepEqual(readShape("rect 1 2 3 4 fill round"), { shape: "rect", nums: [1, 2, 3, 4], flags: ["fill", "round"], words: "" });
    assert.deepEqual(readShape("text 5 6 14 some words"), { shape: "text", nums: [5, 6, 14], flags: [], words: "some words" });
    assert.deepEqual(readShape("pic 1 2 30 some-name"), { shape: "pic", nums: [1, 2, 30], flags: [], words: "some-name" });
    assert.equal(readShape("rect 1 2 3"), null);
    assert.equal(readShape("star 1 2 3 4"), null);
    assert.equal(readShape("text 1 2 99 too big"), null);
  });

  test("every shape stands where it was written, moved but never scaled", () => {
    const resolved = sketch([
      { id: "a", shapes: ["rect 10 20 100 40 fill round", "circle 200 60 15", "ellipse 300 20 40 20"] },
      { id: "b", shapes: ["line 0 100 50 150 100 100 closed curved", "arrow 120 120 180 120", "text 20 200 18 some words", "pic 250 180 30 some-name", "nonsense here"] },
    ]);
    const laid = lay(resolved);
    const [rect, circle, ellipse] = itemsOf(laid, "a", "box");
    const [dx, dy] = [rect.x - 10, rect.y - 20];
    assert.deepEqual([rect.w, rect.h, rect.shape, rect.fill], [100, 40, "round", "wash"]);
    assert.deepEqual([circle.x - dx, circle.y - dy, circle.w, circle.shape], [185, 45, 30, "ellipse"]);
    assert.deepEqual([ellipse.x - dx, ellipse.y - dy, ellipse.w, ellipse.h], [300, 20, 40, 20]);
    const [line, arrow] = itemsOf(laid, "b", "line");
    assert.equal(line.pts.length, 4);
    assert.deepEqual(line.pts[0], line.pts[3]);
    assert.equal(line.curved, true);
    assert.deepEqual(arrow.pts.map(([x, y]) => [x - dx, y - dy]), [[120, 120], [180, 120]]);
    assert.equal(arrow.end, "arrow");
    const text = itemsOf(laid, "b", "text")[0];
    assert.deepEqual([text.x - dx, text.y - dy, text.size, text.text], [20, 200, 18, "some words"]);
    const pic = itemsOf(laid, "b", "pic")[0];
    assert.deepEqual([pic.x - dx, pic.y - dy, pic.w, pic.h, pic.name], [250, 180, 30, 30, "some-name"]);
    assert.equal(laid.items.length, 8, "the shape that doesn't read is left out; the title is the eighth");
  });

  test("a part's tone tints what it fills, colours its other ink, and leaves words inside a filled box dark", () => {
    const laid = lay(sketch([
      { id: "a", tone: "good", shapes: ["rect 0 0 100 40 fill round", "text 10 10 14 inside", "text 10 60 14 under it", "line 0 90 100 90", "circle 150 20 10"] },
      { id: "b", tone: "no-such-tone", shapes: ["rect 200 0 50 40 fill", "text 200 60 14 plain"] },
    ]));
    const [filled, ring] = itemsOf(laid, "a", "box");
    assert.deepEqual([filled.fill, filled.stroke], ["good", "ink"], "a tint, under its usual outline");
    assert.deepEqual([ring.fill, ring.stroke], [undefined, "good"]);
    assert.deepEqual(itemsOf(laid, "a", "text").map((it) => it.color), ["ink", "good"]);
    assert.equal(itemsOf(laid, "a", "line")[0].stroke, "good");
    assert.equal(itemsOf(laid, "b", "box")[0].fill, "wash", "a word that is no tone is no colour");
    assert.equal(itemsOf(laid, "b", "text")[0].color, "ink");
    assert.deepEqual(validate(IDS.laid, laid), []);
  });

  test("a shape that ends in dashed has a dashed outline", () => {
    assert.deepEqual(readShape("rect 1 2 3 4 round dashed").flags, ["round", "dashed"]);
    const laid = lay(sketch([{ id: "a", shapes: ["rect 0 0 100 40 dashed", "arrow 0 60 100 60 dashed", "line 0 80 100 80"] }]));
    assert.equal(itemsOf(laid, "a", "box")[0].dash, "dashed");
    assert.deepEqual(itemsOf(laid, "a", "line").map((it) => it.dash), ["dashed", undefined]);
  });

  test("a library picture is found by its name with hyphens for spaces", () => {
    assert.ok(pictureNamed("stick-figure"));
    assert.equal(pictureNamed("stick-figure"), pictureNamed("stick figure"));
    assert.equal(pictureNamed("no-such-picture"), null);
  });

  test("a part with nothing that reads, or absent, holds a place and draws nothing", () => {
    const resolved = sketch([{ id: "a", shapes: ["rect 0 0 10 10"] }, { id: "b", shapes: ["nonsense"] }, { id: "c", shapes: ["rect 20 0 10 10"] }]);
    resolved.parts.find((p) => p.key === "c").absent = true;
    const laid = lay(resolved);
    assert.deepEqual(laid.parts.b.items, []);
    assert.deepEqual(laid.parts.c.items, []);
    assert.deepEqual(validate(IDS.laid, laid), []);
  });

  test("at its budget in each room: laid out, its size reported", (t) => {
    const parts = FIGURE.limits.list.find((l) => l.id === "sketch-parts").lesson;
    const shapes = FIGURE.limits.list.find((l) => l.id === "sketch-shapes").lesson;
    const words = FIGURE.limits.list.find((l) => l.id === "sketch-words").lesson;
    const per = Math.floor(shapes / parts);
    const resolved = sketch(Array.from({ length: parts }, (_, p) => ({
      id: word(p),
      shapes: Array.from({ length: per }, (_, k) => (k === 0 ? `text ${(p % 4) * 100} ${Math.floor(p / 4) * 50} 12 ${"w".repeat(words)}` : `rect ${(p % 4) * 100 + k} ${Math.floor(p / 4) * 50 + k} 20 20`)),
    })));
    for (const room of ["page", "lesson", "interview"]) {
      const laid = lay(resolved, room);
      assert.deepEqual(validate(IDS.laid, laid), []);
      t.diagnostic(`sketch of ${parts} parts, ${per * parts} shapes: ${fits(FIGURE, laid, room).line}`);
    }
  });
});
