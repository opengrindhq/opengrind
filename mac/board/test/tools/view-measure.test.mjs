// Tests of test/tools/view-measure.mjs: what it counts from a page's numbers after a cue.

import assert from "node:assert/strict";
import { describe, test } from "node:test";

import { measure, summarize } from "./view-measure.mjs";

const probe = (elements, { zoom = 1, scrollX = 0, scrollY = 0, laser = null } = {}) => ({
  view: { zoom, scrollX, scrollY, width: 900, height: 640 },
  top: [[223, 16, 678, 58], [16, 16, 52, 52]],
  bottom: [[16, 504, 230, 540]],
  inset: 84,
  elements,
  laser,
  pointed: null,
});
let n = 0;
const box = (figure, x, y, width, height, more = {}) => ({ id: `e${(n += 1)}`, version: 1, figure, part: null, type: "rectangle", x, y, width, height, points: null, fontSize: null, ...more });
const words = (figure, x, y, fontSize) => box(figure, x, y, 60, fontSize * 1.25, { type: "text", fontSize });

describe("view measure", () => {
  test("a figure whole in the free area counts nothing", () => {
    const m = measure(probe([box("a", 100, 100, 300, 200), words("a", 110, 110, 16)]), { focus: "a" });
    assert.deepEqual({ ...m, zoom: undefined, smallest: undefined }, { zoom: undefined, toolbar: false, zoomButtons: false, edge: false, olderCut: false, newestCut: false, cuedOut: false, namesOut: false, zoomLow: false, wordsUnder: 0, subpixel: false, laserOut: false, smallest: undefined });
    assert.equal(m.smallest, 16);
  });

  test("a figure put up afresh left at a lower zoom than it fits at is counted; one already up is not", () => {
    const before = probe([box("old", 100, 100, 300, 200)]);
    const fresh = [box("a", 100, 100, 300, 200), words("a", 110, 110, 16)];
    assert.equal(measure(probe([...before.elements, ...fresh], { zoom: 0.8 }), { focus: "a", before }).zoomLow, true);
    assert.equal(measure(probe([...before.elements, ...fresh], { zoom: 1 }), { focus: "a", before }).zoomLow, false);
    assert.equal(measure(probe(before.elements, { zoom: 0.8 }), { focus: "old", before }).zoomLow, false, "nothing new");
  });

  test("ink under the tool bar, under the zoom buttons, and past the view's edge", () => {
    const m = measure(probe([box("a", 300, 30, 200, 100), box("b", 40, 480, 100, 100), box("c", 850, 200, 200, 100)]), { focus: "a" });
    assert.equal(m.toolbar, true);
    assert.equal(m.zoomButtons, true);
    assert.equal(m.edge, true);
    assert.equal(m.olderCut, true);
    assert.equal(m.newestCut, true, "a fits in the free area at a readable zoom");
  });

  test("the figure in focus too big to fit at its readable floor is not counted as cut", () => {
    const m = measure(probe([box("a", 0, 100, 600, 3000), words("a", 10, 110, 14)]), { focus: "a" });
    assert.equal(m.newestCut, false);
    assert.equal(m.edge, false, "it is cut whatever the view does");
    assert.equal(m.zoomButtons, false);
  });

  test("the cue's part is what changed, or the laser when it pointed", () => {
    const before = probe([box("a", 100, 100, 100, 100)]);
    const moved = { ...before.elements[0], version: 2, y: 600 };
    assert.equal(measure(probe([moved]), { focus: "a", before }).cuedOut, true);
    assert.equal(measure(probe([before.elements[0]]), { focus: "a", before }).cuedOut, false);
    assert.equal(measure(probe([before.elements[0]], { laser: [300, 20] }), { focus: "a", before, points: true }).cuedOut, true, "under the tool bar");
    // The controls are boxes: above the band but beside the tool bar is free.
    assert.equal(measure(probe([before.elements[0]], { laser: [150, 20] }), { focus: "a", before, points: true }).cuedOut, false);
  });

  test("a column too tall for the band but whole beside the zoom buttons is in the free area; under them it is not", () => {
    const column = (y) => [box("a", 300, y, 200, 520), words("a", 310, y + 10, 14)];
    const inset = (m) => ({ ...m, inset: 0 });
    const m = measure(inset(probe(column(70))), { focus: "a" });
    assert.equal(m.newestCut, false);
    assert.equal(m.zoomButtons, false);
    const under = measure(inset(probe([box("a", 100, 70, 200, 520), words("a", 110, 80, 14)])), { focus: "a" });
    assert.equal(under.zoomButtons, true, "it fits beside them, so ink under them counts");
    assert.equal(under.newestCut, true);
  });

  test("the name of the box round what was pointed at counts when it could have been in view with it", () => {
    const cls = box("a", 100, -100, 300, 600, { part: "k" });
    const name = words("a", 110, -90, 16);
    name.part = "k";
    const before = probe([cls, name]);
    const m = measure(probe([cls, name], { laser: [200, 300] }), { focus: "a", before, points: true });
    assert.equal(m.cuedOut, false);
    assert.equal(m.namesOut, true);
  });

  test("words of a figure too big for the free area under the menu button or the zoom buttons are counted", () => {
    const tall = [box("a", 0, 0, 600, 3000), words("a", 10, 20, 14), words("a", 30, 500, 14), words("a", 300, 300, 14)];
    const m = measure(probe(tall), { focus: "a" });
    assert.equal(m.wordsUnder, 2, "one under the menu button, one under the zoom buttons");
    assert.equal(m.zoomButtons, false, "the old count looks only at figures that fit");
    assert.equal(summarize([m]).wordsUnderTotal, 2);
  });

  test("a view off whole pixels of the screen is counted", () => {
    assert.equal(measure(probe([box("a", 100, 100, 100, 100)], { scrollY: -94.5 }), { focus: "a" }).subpixel, true);
    assert.equal(measure(probe([box("a", 100, 100, 100, 100)], { zoom: 0.5, scrollY: -95 }), { focus: "a" }).subpixel, true);
    assert.equal(measure(probe([box("a", 100, 100, 100, 100)], { zoom: 0.5, scrollY: -94 }), { focus: "a" }).subpixel, false);
  });

  test("a laser at rest on or outside its target's edge is counted", () => {
    const p = (laser) => ({ ...probe([box("a", 100, 100, 100, 100)], { laser }), pointed: [{ x: 100, y: 100, width: 50, height: 40 }] });
    assert.equal(measure(p([125, 120]), { focus: "a", points: true }).laserOut, false);
    assert.equal(measure(p([125, 95]), { focus: "a", points: true }).laserOut, true, "5 px above");
    assert.equal(measure(p([125, 100.5]), { focus: "a", points: true }).laserOut, true, "on the edge");
  });

  test("words are measured on screen at the view's zoom", () => {
    const m = measure(probe([words("a", 100, 100, 14)], { zoom: 0.5 }), { focus: "a" });
    assert.equal(m.smallest, 7);
    assert.equal(summarize([m, null]).smallText, 1);
  });
});
