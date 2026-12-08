// The ink skin: every laid fixture inked, tagged as the interviewer's, at its Laid place, with ids
// that a redraw finds again.

import assert from "node:assert/strict";
import { readFileSync, readdirSync } from "node:fs";
import path from "node:path";
import { describe, test } from "node:test";
import { fileURLToPath } from "node:url";

import { PICTURES } from "../../src/pictures.js";
import { FONTS, HEADS, INTERVIEWER, TONES, elementId, ink, itemIdentOf, itemIdents } from "../../src/engine/ink.js";
import STYLE from "../../src/engine/layout/style.json" with { type: "json" };
import { IDS, validator } from "./validate.mjs";

const dir = path.resolve(path.dirname(fileURLToPath(import.meta.url)), "fixtures/laid");
const LAID = readdirSync(dir).filter((f) => f.endsWith(".json")).sort().map((f) => [f, JSON.parse(readFileSync(path.join(dir, f), "utf8"))]);
const { validate } = validator();
const laidSchema = JSON.parse(readFileSync(path.resolve(dir, "../../../../src/engine/contracts/laid.schema.json"), "utf8"));

const ORIGIN = [300, 200];
const COLOURS = new Set(Object.values(TONES).flatMap((t) => [t.stroke, t.fill]));
const near = (a, b) => Math.abs(a - b) < 1e-9;

/** The skeletons of item i, by the ident ink gives it. */
function byItem(laid, skeletons) {
  const idents = itemIdents(laid.items);
  const out = laid.items.map(() => []);
  for (const s of skeletons) {
    const i = idents.indexOf(itemIdentOf(s.customData.engine.ident));
    if (i >= 0) out[i].push(s);
  }
  return out;
}

describe("ink of every laid fixture", () => {
  for (const [file, laid] of LAID) {
    test(file, () => {
      assert.deepEqual(validate(IDS.laid, laid), []);
      const skeletons = ink(laid, [], { origin: ORIGIN, figure: laid.id });
      const ids = skeletons.map((s) => s.id);
      assert.equal(new Set(ids).size, ids.length, "ids are unique");
      const items = byItem(laid, skeletons);
      laid.items.forEach((item, i) => {
        const mine = items[i];
        assert.ok(mine.length >= 1, `item ${i} is inked`);
        for (const s of mine) {
          assert.equal(s.customData.opengrind, INTERVIEWER);
          assert.deepEqual(Object.keys(s.customData.engine).sort(), ["figure", "ident", "part"]);
          assert.equal(s.customData.engine.figure, laid.id);
          assert.equal(s.customData.engine.part, item.part);
          assert.equal(s.id, elementId(laid.id, s.customData.engine.ident));
          if (s.strokeColor) assert.ok(COLOURS.has(s.strokeColor), `${s.strokeColor} is a tone's`);
        }
        const [s] = mine;
        if (item.t === "text") {
          assert.equal(mine.length, 1);
          assert.ok(near(s.x, ORIGIN[0] + item.x) && near(s.y, ORIGIN[1] + item.y), "text at its Laid place");
          assert.equal(s.width, item.w);
          assert.equal(s.height, item.h);
          assert.equal(s.text, item.text);
          assert.equal(s.fontSize, item.size);
          assert.equal(s.fontFamily, FONTS[item.font]);
          assert.equal(s.lineHeight, STYLE.lineHeight[item.font]);
          assert.equal(s.autoResize, false);
          assert.equal(s.containerId, undefined, "no bound label");
        } else if (item.t === "box") {
          assert.equal(mine.length, item.shape === "double" ? 2 : 1);
          assert.ok(near(s.x, ORIGIN[0] + item.x) && near(s.y, ORIGIN[1] + item.y));
          assert.equal(s.width, item.w);
          assert.equal(s.height, item.h);
          assert.equal(s.label, undefined, "no bound label");
          if (item.fill) assert.equal(s.backgroundColor, TONES[item.fill].fill);
          if (item.dash) assert.equal(s.strokeStyle, item.dash);
        } else if (item.t === "line") {
          assert.equal(mine.length, 1);
          assert.ok(near(s.x, ORIGIN[0] + item.pts[0][0]) && near(s.y, ORIGIN[1] + item.pts[0][1]));
          item.pts.forEach(([x, y], k) => {
            assert.ok(near(s.x + s.points[k][0], ORIGIN[0] + x) && near(s.y + s.points[k][1], ORIGIN[1] + y), `point ${k}`);
          });
          const heads = item.start || item.end;
          assert.equal(s.type, heads ? "arrow" : "line");
          if (item.end) assert.equal(s.endArrowhead, HEADS[item.end]);
          if (item.start) assert.equal(s.startArrowhead, HEADS[item.start]);
        } else if (item.t === "pic") {
          // A library picture inside its Laid box.
          for (const p of mine) {
            assert.ok(p.x >= ORIGIN[0] + item.x - 1 && p.y >= ORIGIN[1] + item.y - 1, "inside its box");
          }
        }
      });
    });
  }
});

describe("ink", () => {
  const laid = LAID[0][1];

  test("shown limits the items; marks are always inked", () => {
    const first = laid.reveal[0].slice(0, 1);
    const mark = { t: "box", x: 0, y: 0, w: 10, h: 10, shape: "rect", stroke: "accent", part: "mark:m-a", role: "mark" };
    const skeletons = ink(laid, [mark], { origin: { x: 0, y: 0 }, figure: laid.id, shown: first });
    const parts = new Set(skeletons.map((s) => s.customData.engine.part));
    assert.ok(parts.has(laid.items[first[0]].part));
    assert.ok(parts.has("mark:m-a"));
    assert.equal(skeletons.filter((s) => s.customData.engine.part !== "mark:m-a").length, ink(laid, [], { origin: [0, 0], figure: laid.id, shown: first }).length);
  });

  test("the same part keeps its ids when its words change or the figure moves", () => {
    const a = ink(laid, [], { origin: [0, 0], figure: laid.id });
    const changed = { ...laid, items: laid.items.map((item) => (item.t === "text" ? { ...item, text: `${item.text}x` } : item)) };
    const b = ink(changed, [], { origin: [500, 40], figure: laid.id });
    assert.deepEqual(b.map((s) => s.id), a.map((s) => s.id));
    const other = ink(laid, [], { origin: [0, 0], figure: `${laid.id}-other` });
    assert.equal(other.filter((s, i) => s.id === a[i].id).length, 0, "another figure's ids differ");
  });

  test("every arrowhead word of the Laid contract has an Excalidraw head", () => {
    const words = laidSchema.$defs.head.enum.filter((w) => w !== null);
    assert.deepEqual(Object.keys(HEADS).sort(), [...words].sort());
  });

  test("every colour word of the Laid contract has a tone", () => {
    assert.deepEqual(Object.keys(TONES).sort(), [...laidSchema.$defs.colour.enum].sort());
  });

  test("a double box is two lines; a picture the library lacks keeps its place", () => {
    const items = [
      { t: "box", x: 0, y: 0, w: 40, h: 30, shape: "double", stroke: "ink", part: "a", role: "box" },
      { t: "pic", x: 50, y: 0, w: 40, h: 30, name: "no such picture name", part: "b", role: "box" },
    ];
    assert.ok(!PICTURES.has(items[1].name));
    const skeletons = ink({ id: "x", width: 100, height: 40, inner: [0, 0, 100, 40], items, parts: {}, reveal: [[0, 1]] }, [], { origin: [0, 0], figure: "x" });
    assert.equal(skeletons.filter((s) => s.customData.engine.part === "a").length, 2);
    const placeholder = skeletons.filter((s) => s.customData.engine.part === "b");
    assert.equal(placeholder.length, 1);
    assert.deepEqual([placeholder[0].x, placeholder[0].y, placeholder[0].width, placeholder[0].height], [50, 0, 40, 30]);
  });

  test("a library picture is scaled into its box", () => {
    const [name, picture] = [...PICTURES.entries()][0];
    const items = [{ t: "pic", x: 10, y: 20, w: 64, h: 64, name, part: "p", role: "box" }];
    const skeletons = ink({ id: "x", width: 100, height: 100, inner: [0, 0, 100, 100], items, parts: {}, reveal: [[0]] }, [], { origin: [0, 0], figure: "x" });
    assert.equal(skeletons.length, picture.elements.length);
    for (const s of skeletons) assert.ok(s.x >= 10 - 1 && s.x <= 74 + 1 && s.y >= 20 - 1 && s.y <= 84 + 1);
  });

  test("an ident goes back to its item", () => {
    assert.equal(itemIdentOf("a.b|box|pic|0.3"), "a.b|box|pic|0");
    assert.equal(itemIdentOf("a.b|box|pic|0"), "a.b|box|pic|0");
  });
});

describe("the room's pen", () => {
  const INDIGO = new Set(["#5146f5", "#8a84f6", "#dedbfd", "#efedfe"]);
  const hostOf = async () => {
    const { createHost } = await import("../../src/engine/host.js");
    return createHost({ elements: () => [], convert: (s) => s, commit() {}, settle() {} });
  };
  const indigo = (laid) => ink(laid, [], { origin: ORIGIN, figure: laid.id }).filter((s) => INDIGO.has(s.strokeColor) || INDIGO.has(s.backgroundColor)).length;

  test("a lesson, debrief or help room draws in the plain pen, an interview in indigo, and a closed session as the page began", async () => {
    const host = await hostOf();
    const { plainPen } = await import("../../src/ink.js");
    assert.equal(plainPen(), false, "no session: indigo, as the page began");
    try {
      for (const room of ["lesson", "debrief", "help"]) {
        host.room(room);
        assert.equal(plainPen(), true, room);
        assert.equal(TONES.ink.stroke, "#2c2a33");
        assert.equal(TONES.muted.stroke, "#86818f");
      }
      host.room("interview");
      assert.equal(plainPen(), false);
      assert.equal(TONES.ink.stroke, "#5146f5");
      host.room("lesson");
      host.room(null);
      assert.equal(plainPen(), false);
    } finally {
      host.room(null);
    }
  });

  test("the accent tone is indigo in every room, and a lesson's figures hold less indigo than an interview's", async () => {
    const host = await hostOf();
    try {
      host.room("interview");
      const before = LAID.map(([, laid]) => indigo(laid));
      host.room("lesson");
      assert.equal(TONES.accent.stroke, "#5146f5");
      assert.equal(TONES.accent.fill, "#dedbfd");
      const after = LAID.map(([, laid]) => indigo(laid));
      for (const [i, [name]] of LAID.entries()) assert.ok(after[i] <= before[i], `${name}: ${after[i]} of ${before[i]}`);
      assert.ok(after.reduce((a, b) => a + b, 0) < before.reduce((a, b) => a + b, 0));
    } finally {
      host.room(null);
    }
  });
});
