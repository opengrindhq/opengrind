// The page's host over a fake page: where figures go, what a write puts in and leaves alone, how
// it follows the learner, and that it takes away only the engine's own ink.

import assert from "node:assert/strict";
import { readFileSync, readdirSync } from "node:fs";
import path from "node:path";
import { describe, test } from "node:test";
import { fileURLToPath } from "node:url";

import { HOST_METHODS, boundsOf, createHost, engineFigure } from "../../src/engine/host.js";
import { INTERVIEWER } from "../../src/engine/ink.js";
import { PICTURES } from "../../src/pictures.js";
import { GAP, NOTE_GAP } from "../../src/view.js";

const dir = path.resolve(path.dirname(fileURLToPath(import.meta.url)), "fixtures/laid");
const LAID = readdirSync(dir).filter((f) => f.endsWith(".json")).sort().map((f) => JSON.parse(readFileSync(path.join(dir, f), "utf8")));
const clone = (v) => JSON.parse(JSON.stringify(v));

/** A scene in memory with the page hooks the host uses. Text is "measured" wrong on purpose. */
function fakePage({ view = { x: 0, y: 0, width: 1200, height: 800 }, reducedMotion = false } = {}) {
  const page = {
    scene: [],
    commits: 0,
    reveals: [],
    shown: [],
    shownFigures: [],
    pointed: [],
    laserAt: null,
    settles: 0,
    elements: () => page.scene,
    convert: (skeletons) =>
      skeletons.map((s) => ({
        ...s,
        version: 1,
        isDeleted: false,
        ...(s.type === "text" ? { x: s.x - 5, width: 999, height: 1, lineHeight: 1.25, autoResize: true } : {}),
      })),
    commit: (elements) => {
      page.scene = elements;
      page.commits += 1;
    },
    settle: () => {
      page.settles += 1;
    },
    reveal: (plan) => page.reveals.push(plan),
    show: (elements, id) => {
      page.shown.push(elements.length);
      page.shownFigures.push(id);
    },
    view: () => view,
    pointAt: (rects) => page.pointed.push(rects),
    lastLaser: () => page.laserAt,
    reducedMotion: () => reducedMotion,
    move: (el, at) => ({ ...el, ...at, version: el.version + 1 }),
  };
  return page;
}

const learnerBox = (id, x, y) => ({ id, type: "rectangle", x, y, width: 50, height: 40, isDeleted: false, version: 1 });
const learnerText = (id, text) => ({ id, type: "text", x: 0, y: 0, width: 10, height: 10, text, originalText: text, isDeleted: false, version: 1 });
const mine = (page, id) => page.scene.filter((el) => engineFigure(el) === id);

describe("host", () => {
  const laid = LAID.find((l) => l.reveal.length >= 1 && l.items.some((i) => i.t === "text"));
  const all = laid.items.map((_, i) => i);

  test("has the fixed methods", () => {
    const host = createHost(fakePage());
    for (const name of HOST_METHODS) assert.equal(typeof host[name], "function", name);
  });

  test("place puts a new figure beside what is drawn, never on it", () => {
    const page = fakePage();
    page.scene = [learnerBox("l1", 100, 100)];
    const host = createHost(page);
    const at = host.place(laid.id, laid.width, laid.height);
    const clear = at.x >= 150 || at.y >= 140;
    assert.ok(clear, JSON.stringify(at));
    assert.deepEqual(host.originOf(laid.id), [at.x, at.y]);
  });

  test("placing a figure already on the board keeps its place; after remove it is placed afresh", () => {
    const page = fakePage();
    const host = createHost(page);
    const first = host.place(laid.id, laid.width, laid.height);
    host.write(laid.id, laid, [], laid.items.map((_, i) => i));
    page.scene = page.scene.map((el) => (engineFigure(el) ? { ...el, x: el.x + 15, y: el.y + 5 } : el));
    assert.deepEqual(host.place(laid.id, laid.width * 2, laid.height), { x: first.x + 15, y: first.y + 5 });
    host.remove(laid.id);
    page.scene = [learnerBox("l1", first.x, first.y)];
    const again = host.place(laid.id, laid.width, laid.height);
    assert.notDeepEqual(again, { x: first.x + 15, y: first.y + 5 });
  });

  test("write puts the shown items in at the Laid's places, tagged, and leaves the rest of the scene", () => {
    const page = fakePage();
    page.scene = [learnerBox("l1", 0, 0)];
    const host = createHost(page);
    const origin = host.place(laid.id, laid.width, laid.height);
    host.write(laid.id, laid, [], new Set(all));
    assert.equal(page.scene[0].id, "l1");
    const ink = mine(page, laid.id);
    assert.ok(ink.length >= laid.items.length);
    for (const el of ink) assert.equal(el.customData.opengrind, INTERVIEWER);
    const texts = laid.items.filter((i) => i.t === "text");
    const inked = ink.filter((el) => el.type === "text");
    assert.equal(inked.length, texts.length);
    texts.forEach((item, k) => {
      const el = inked[k];
      assert.deepEqual([el.x, el.y, el.width, el.height], [origin.x + item.x, origin.y + item.y, item.w, item.h], "the Laid's measure, not the page's");
      assert.equal(el.autoResize, false);
    });
    assert.ok(page.reveals.length === 1 && page.reveals[0].order.length === ink.length);
    assert.ok(page.settles >= 1, "a reveal still coming in is put in first");
  });

  test("unrevealed items are not in the scene, and showing more adds only them", () => {
    const page = fakePage();
    const host = createHost(page);
    const step = laid.reveal[0].slice(0, 1);
    host.write(laid.id, laid, [], new Set(step));
    const first = mine(page, laid.id);
    assert.ok(first.length >= 1 && first.length < laid.items.length);
    host.write(laid.id, laid, [], new Set(all));
    const second = mine(page, laid.id);
    for (const el of first) assert.ok(second.includes(el), "what was there is left exactly as it was");
    assert.equal(page.reveals.at(-1).order.length, second.length - first.length);
  });

  test("a part whose words change keeps its element id; the element is new", () => {
    const page = fakePage();
    const host = createHost(page);
    host.write(laid.id, laid, [], all);
    const before = mine(page, laid.id).find((el) => el.type === "text");
    const changed = clone(laid);
    const i = changed.items.findIndex((item) => item.t === "text");
    changed.items[i].text += "!";
    host.write(laid.id, changed, [], all);
    const after = mine(page, laid.id).find((el) => el.id === before.id);
    assert.ok(after && after !== before);
    assert.equal(after.text, before.text + "!");
    assert.equal(after.version, before.version + 1);
  });

  test("when the learner moves the figure, later writes follow it", () => {
    const page = fakePage();
    const host = createHost(page);
    const origin = host.place(laid.id, laid.width, laid.height);
    host.write(laid.id, laid, [], laid.reveal[0].slice(0, 1));
    page.scene = page.scene.map((el) => (engineFigure(el) ? { ...el, x: el.x + 40, y: el.y - 10 } : el));
    host.write(laid.id, laid, [], all);
    assert.deepEqual(host.originOf(laid.id), [origin.x + 40, origin.y - 10]);
    const text = laid.items.findIndex((item) => item.t === "text");
    const el = mine(page, laid.id).find((e) => e.type === "text" && e.text === laid.items[text].text);
    assert.equal(el.x, origin.x + 40 + laid.items[text].x);
  });

  test("an element the learner erased stays erased; alive is false once all of it is gone", () => {
    const page = fakePage();
    const host = createHost(page);
    host.write(laid.id, laid, [], all);
    const victim = mine(page, laid.id)[0];
    page.scene = page.scene.map((el) => (el.id === victim.id ? { ...el, isDeleted: true } : el));
    host.write(laid.id, laid, [], all);
    assert.equal(page.scene.find((el) => el.id === victim.id).isDeleted, true);
    assert.equal(host.alive(laid.id), true);
    page.scene = page.scene.map((el) => (engineFigure(el) ? { ...el, isDeleted: true } : el));
    assert.equal(host.alive(laid.id), false);
    assert.equal(host.alive("never-placed"), false);
  });

  test("a mark that moves glides; one that stays is left alone", () => {
    const page = fakePage();
    const host = createHost(page);
    const mark = (x) => ({ t: "box", x, y: 2, w: 20, h: 10, shape: "rect", stroke: "accent", part: "mark:m-a", role: "mark" });
    host.write(laid.id, laid, [mark(2)], all);
    const at = mine(page, laid.id).find((el) => el.customData.engine.part === "mark:m-a");
    host.write(laid.id, laid, [mark(30)], all);
    const plan = page.reveals.at(-1);
    assert.deepEqual(plan.moved.map((m) => m.id), [at.id]);
    assert.equal(plan.order.length, 0);
    assert.equal(mine(page, laid.id).find((el) => el.id === at.id).x, at.x + 28);
  });

  test("a mark added later is what the page is asked to bring into view", () => {
    const page = fakePage();
    const host = createHost(page);
    host.write(laid.id, laid, [], all);
    const before = page.shown.length;
    const mark = { t: "box", x: 2, y: 2, w: 20, h: 10, shape: "rect", stroke: "accent", part: "mark:m-b", role: "mark" };
    host.write(laid.id, laid, [mark], all);
    assert.equal(page.shown.length, before + 1);
    assert.equal(page.shown.at(-1), mine(page, laid.id).filter((el) => el.customData.engine.part === "mark:m-b").length);
  });

  test("a highlight added later goes under the words it tints, never over them", () => {
    const page = fakePage();
    const host = createHost(page);
    const text = laid.items.find((i) => i.t === "text" && i.text !== "");
    host.write(laid.id, laid, [], all);
    const tint = { t: "box", x: text.x - 4, y: text.y - 4, w: text.w + 8, h: text.h + 8, shape: "rect", fill: "good", stroke: "good", part: "mark:m1", role: "mark" };
    host.write(laid.id, laid, [tint], all);
    const scene = mine(page, laid.id);
    const at = scene.findIndex((el) => el.customData.engine.part === "mark:m1");
    const words = scene.findIndex((el) => el.type === "text" && el.text === text.text);
    assert.ok(at >= 0 && words >= 0);
    assert.ok(at < words, "the tint is drawn before the words");
  });

  test("remove and reset take only the engine's ink", () => {
    const page = fakePage();
    page.scene = [learnerBox("l1", 0, 0), { ...learnerBox("old", 0, 0), customData: { opengrind: INTERVIEWER, drawing: "x" } }];
    const host = createHost(page);
    host.write("first", laid, [], all);
    host.write("second", laid, [], all);
    host.remove("first");
    assert.equal(mine(page, "first").length, 0);
    assert.ok(mine(page, "second").length > 0);
    host.reset();
    assert.deepEqual(page.scene.map((el) => el.id), ["l1", "old"]);
    assert.equal(host.originOf("second"), null);
  });

  test("the laser takes points and boxes in board coordinates, and place gives a moved figure's origin", () => {
    const page = fakePage();
    const host = createHost(page);
    const origin = host.place(laid.id, laid.width, laid.height);
    host.write(laid.id, laid, [], all);
    page.scene = page.scene.map((el) => (engineFigure(el) ? { ...el, x: el.x + 30, y: el.y + 7 } : el));
    const now = host.place(laid.id, laid.width, laid.height);
    assert.deepEqual(now, { x: origin.x + 30, y: origin.y + 7 });
    host.laser([[now.x + 10, now.y + 20], [1, 2, 300, 40], [1, 2, 3], [1, 2, -3, 4], { figure: laid.id, box: [0, 0, 1, 1] }]);
    const [rects] = page.pointed;
    assert.equal(rects.length, 2, "only [x, y] points and [x, y, w, h] boxes are the contract's");
    assert.ok(rects[0].x < now.x + 10 && rects[0].x + rects[0].width > now.x + 10);
    assert.ok(rects[0].y < now.y + 20 && rects[0].y + rects[0].height > now.y + 20);
    assert.deepEqual(rects[1], { x: 1, y: 2, width: 300, height: 40 }, "a box is pointed at as it is");
    page.laserAt = { x: 3, y: 4 };
    assert.deepEqual(host.lastLaser(), [3, 4]);
  });

  test("figures placed before any is written don't share a place", () => {
    const page = fakePage();
    const host = createHost(page);
    const boxes = LAID.slice(0, 3).map((l, n) => {
      const at = host.place(`f${n}`, l.width, l.height);
      return [at.x, at.y, l.width, l.height];
    });
    const overlap = ([ax, ay, aw, ah], [bx, by, bw, bh]) => ax < bx + bw && bx < ax + aw && ay < by + bh && by < ay + ah;
    for (let i = 0; i < boxes.length; i++) for (let j = i + 1; j < boxes.length; j++) assert.ok(!overlap(boxes[i], boxes[j]), JSON.stringify(boxes));
  });

  test("a library picture's own words keep the page's measure", () => {
    const withWords = [...PICTURES.values()].filter((p) => p.elements.some((e) => e.type === "text"));
    for (const picture of withWords) {
      const page = fakePage();
      const host = createHost(page);
      const l = { id: "p", width: 100, height: 100, inner: [0, 0, 100, 100], parts: {}, reveal: [[0]], items: [{ t: "pic", x: 0, y: 0, w: 100, h: 100, name: picture.name, part: "a", role: "box" }] };
      host.write("p", l, [], [0]);
      const texts = mine(page, "p").filter((el) => el.type === "text");
      assert.ok(texts.length > 0, picture.name);
      for (const el of texts) for (const k of ["x", "y", "width", "height", "lineHeight"]) assert.ok(Number.isFinite(el[k]), `${picture.name} ${k}`);
    }
  });

  test("learnerTexts are the learner's words only", () => {
    const page = fakePage();
    page.scene = [learnerText("t1", "first words"), { ...learnerText("t2", "gone"), isDeleted: true }];
    const host = createHost(page);
    host.write(laid.id, laid, [], all);
    assert.deepEqual(host.learnerTexts(), ["first words"]);
  });

  test("with reduced motion nothing animates", () => {
    const page = fakePage({ reducedMotion: true });
    const host = createHost(page);
    host.write(laid.id, laid, [], all);
    assert.equal(page.reveals.length, 0);
    assert.ok(mine(page, laid.id).length > 0);
  });

  test("every laid fixture writes and rewrites with nothing added the second time", () => {
    for (const l of LAID) {
      const page = fakePage();
      const host = createHost(page);
      const every = l.items.map((_, i) => i);
      host.write(l.id, l, [], every);
      const count = mine(page, l.id).length;
      const result = host.write(l.id, l, [], every);
      assert.deepEqual(result, { added: 0, kept: count, moved: 0 }, l.id);
    }
  });

  test("a new figure goes GAP right of the last one placed, tops level", () => {
    const page = fakePage();
    const host = createHost(page);
    const first = host.place("a", 300, 200);
    host.write("a", { ...laid, width: 300, height: 200 }, [], all);
    const second = host.place("b", 100, 50);
    assert.deepEqual(second, { x: first.x + 300 + GAP, y: first.y });
    const third = host.place("c", 100, 50);
    assert.deepEqual(third, { x: second.x + 100 + GAP, y: first.y }, "beside the last placed, not the first");
  });

  test("a figure made again after another was written goes beside the last one placed; with none between, it stays", () => {
    const page = fakePage();
    const host = createHost(page);
    const note = () => clone(laid);
    host.write("note", note(), [], all);
    const kept = host.originOf("note");
    host.write("note", note(), [], all);
    assert.deepEqual(host.originOf("note"), kept, "made again with nothing between: its place is kept");
    host.write("table", clone(laid), [], all);
    const table = host.originOf("table");
    const again = note();
    host.write("note", again, [], all);
    const moved = host.originOf("note");
    assert.deepEqual(moved, [table[0] + laid.width + GAP, table[1]]);
    // Its ink is all at the new place, none left behind.
    const ink = mine(page, "note").map(boundsOf);
    assert.ok(ink.every((b) => b.x >= moved[0] - 1), JSON.stringify(ink.slice(0, 3)));
    // Written again with the same Laid (shown again, or marked) after the table is, it stays.
    host.write("table", clone(laid), [], all);
    host.write("note", again, [], all);
    assert.deepEqual(host.originOf("note"), moved);
  });

  /** The gap between two boxes {x, y, width, height}: 0 when they touch or overlap. */
  const gapBetween = (p, q) => Math.max(q.x - (p.x + p.width), p.x - (q.x + q.width), q.y - (p.y + p.height), p.y - (q.y + q.height));
  const unionOf = (boxes) => boxes.reduce((p, q) => ({ x: Math.min(p.x, q.x), y: Math.min(p.y, q.y), width: Math.max(p.x + p.width, q.x + q.width) - Math.min(p.x, q.x), height: Math.max(p.y + p.height, q.y + q.height) - Math.min(p.y, q.y) }));
  const NOTE = { width: 312, height: 172, inner: [56, 56, 200, 60] };
  const noteInk = (at) => ({ x: at.x + NOTE.inner[0], y: at.y + NOTE.inner[1], width: NOTE.inner[2], height: NOTE.inner[3] });

  test("a note stands NOTE_GAP from the ink of the figure it belongs to, not beside the last one placed, and the page shows them together", () => {
    const page = fakePage();
    const host = createHost(page);
    host.write("a", clone(laid), [], all);
    host.write("b", clone(laid), [], all);
    const at = host.place("note", NOTE.width, NOTE.height, { under: "a", inner: NOTE.inner });
    const ink = noteInk(at);
    const own = mine(page, "a").map(boundsOf);
    // Against a's ink on some side, the nearest ink exactly the gap away, and clear of b's place.
    assert.equal(Math.min(...own.map((box) => gapBetween(box, ink))), NOTE_GAP, JSON.stringify(ink));
    const b = host.originOf("b");
    assert.ok(gapBetween({ x: b[0], y: b[1], width: laid.width, height: laid.height }, ink) > 0);
    const shows = [];
    page.show = (elements, id, options) => shows.push([id, options]);
    host.write("note", { ...clone(laid), width: NOTE.width, height: NOTE.height, inner: NOTE.inner }, [], all);
    assert.deepEqual(shows.at(-1), ["note", { with: "a" }]);
    // A new figure goes beside the last figure placed that is no note.
    const c = host.place("c", 100, 50);
    assert.deepEqual(c, { x: b[0] + laid.width + GAP, y: b[1] });
  });

  test("a note takes the place against its figure that frames the two largest: right of a tall figure, under a wide one", () => {
    const page = fakePage();
    const host = createHost(page);
    host.write("a", clone(laid), [], all);
    const at = host.place("note", NOTE.width, NOTE.height, { under: "a", inner: NOTE.inner });
    const a = unionOf(mine(page, "a").map(boundsOf));
    const ink = noteInk(at);
    const tall = a.height > a.width / 2;
    if (tall) assert.deepEqual([ink.x, ink.y], [a.x + a.width + NOTE_GAP, a.y]);
    else assert.deepEqual([ink.x, ink.y], [a.x, a.y + a.height + NOTE_GAP]);
  });

  test("notes of one figure pile up: a later one stands against the last one placed, under it, out of the figure's ink", () => {
    const page = fakePage();
    const host = createHost(page);
    host.write("a", clone(laid), [], all);
    host.place("note", NOTE.width, NOTE.height, { under: "a", inner: NOTE.inner });
    host.write("note", { ...clone(laid), id: "note", width: NOTE.width, height: NOTE.height, inner: NOTE.inner }, [], all);
    const two = host.place("note-2", NOTE.width, NOTE.height, { under: "a", inner: NOTE.inner });
    const first = unionOf(mine(page, "note").map(boundsOf));
    const second = noteInk(two);
    assert.deepEqual([second.x, second.y], [first.x, first.y + first.height + NOTE_GAP], JSON.stringify({ first, second }));
    const a = unionOf(mine(page, "a").map(boundsOf));
    assert.ok(gapBetween(a, second) > 0, "clear of the figure");
  });

  test("a note moves when a write of its figure puts ink where it stands", () => {
    const page = fakePage();
    const host = createHost(page);
    const a = clone(laid);
    host.write("a", a, [], all);
    host.place("note", NOTE.width, NOTE.height, { under: "a", inner: NOTE.inner });
    host.write("note", { ...clone(laid), width: NOTE.width, height: NOTE.height, inner: NOTE.inner }, [], all);
    const before = unionOf(mine(page, "note").map(boundsOf));
    // A mark of a's in its band, right where the note stands.
    const origin = host.originOf("a");
    const mark = { t: "box", x: before.x - origin[0], y: before.y - origin[1], w: 30, h: 20, shape: "rect", part: "mark:m", role: "mark" };
    host.write("a", a, [mark], all);
    const after = unionOf(mine(page, "note").map(boundsOf));
    assert.notDeepEqual([after.x, after.y], [before.x, before.y]);
    assert.ok(mine(page, "a").map(boundsOf).every((box) => gapBetween(box, after) > 0), JSON.stringify(after));
  });

  test("a renamed figure keeps its place and its ink, and writing it again under its new id adds nothing", () => {
    const page = fakePage();
    const host = createHost(page);
    host.write("grid", clone(laid), [], all);
    const at = host.originOf("grid");
    const before = mine(page, "grid").map((el) => [el.x, el.y, el.type]);
    host.rename("grid", "grid-example");
    assert.deepEqual(mine(page, "grid"), []);
    assert.deepEqual(mine(page, "grid-example").map((el) => [el.x, el.y, el.type]), before);
    assert.deepEqual(host.originOf("grid-example"), at);
    assert.equal(host.originOf("grid"), null);
    assert.deepEqual(host.write("grid-example", clone(laid), [], all), { added: 0, kept: before.length, moved: 0 });
    // The new figure under the old id is placed afresh, beside it.
    const fresh = host.place("grid", laid.width, laid.height);
    assert.deepEqual(fresh, { x: at[0] + laid.width + GAP, y: at[1] });
  });

  test("every write asks the page to show the figure it was for", () => {
    const page = fakePage();
    const host = createHost(page);
    host.write("a", laid, [], all);
    host.write("a", laid, [], all);
    assert.deepEqual(page.shownFigures, ["a", "a"]);
    assert.equal(page.shown.at(-1), 0, "a write that put nothing in shows the figure with nothing new");
  });

  test("the board's own ink, under @board, never asks the page to show it", () => {
    const page = fakePage();
    const host = createHost(page);
    host.write("a", laid, [], all);
    host.place("@links", 0, 0, { at: { x: 0, y: 0 }, under: "@board" });
    host.write("@links", { ...laid, id: "@links" }, [], all);
    host.write("@links", { ...laid, id: "@links" }, [], all);
    assert.deepEqual(page.shownFigures, ["a"]);
  });
});
