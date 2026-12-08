// Tests of src/engine/layout/card.js: lines, or names with their values, on one note.

import assert from "node:assert/strict";
import { describe, test } from "node:test";

import { figure as FIGURE } from "../../../src/engine/formats.js";
import { check, inside } from "../../../src/engine/layout/check.js";
import STYLE from "../../../src/engine/layout/style.json" with { type: "json" };
import { IDS, validator } from "../validate.mjs";
import { ROOMS, layOut, limit, resolvedFor, resolvedOf, words } from "./written.mjs";

const { validate } = validator();
const card = (body, extra = {}) => ({ format: 1, id: "probe", form: "card", made: "writer", title: "a card", ...extra, card: body });
const lines = (n, size = 20) => Array.from({ length: n }, (_, i) => ({ text: words(size, i) }));

describe("layout/card", () => {
  test("every card fixture and example lays out valid and clean in every room", () => {
    for (const { name, resolved } of resolvedFor(["card"])) {
      for (const room of ROOMS) {
        const laid = layOut(resolved, room);
        assert.ok(!laid.refuse, `${name} ${room}`);
        assert.deepEqual(validate(IDS.laid, laid), [], `${name} ${room}`);
        assert.deepEqual(check(laid, [], room), [], `${name} ${room}`);
      }
    }
  });

  test("long names wrap at half the card, so their values are not cut to a word a line", () => {
    const long = "a name long enough to fill most of a card";
    const resolved = resolvedOf(card({ items: [{ key: long, value: "a value of several words too" }, { key: "short", value: "7" }] }));
    const laid = layOut(resolved, "lesson");
    assert.deepEqual(check(laid, [], "lesson"), []);
    const texts = laid.items.filter((it) => it.t === "text" && it.part === "/card/items#0");
    const names = texts.filter((t) => t.role === "name");
    const values = texts.filter((t) => t.role !== "name");
    assert.ok(names.length > 1, "the name wraps");
    assert.ok(Math.max(...names.map((t) => t.w)) <= STYLE.wrap.card / 2, "within half the card");
    assert.ok(values.some((t) => t.text.includes(" ")), "a value line holds more than one word");
  });

  test("one card holds every line, drawn with the line that shows first; each line's place is its own band", () => {
    const resolved = resolvedOf(card({ lines: [{ text: "one", reveal: "later" }, { text: "two" }, { text: "three" }] }, { reveal: [{ id: "first" }, { id: "later" }] }));
    const laid = layOut(resolved, "lesson");
    const boxes = laid.items.filter((it) => it.t === "box");
    assert.equal(boxes.length, 1);
    assert.equal(boxes[0].part, "/card/lines#1", "the first line shown, not the first written");
    const cardBox = [boxes[0].x, boxes[0].y, boxes[0].w, boxes[0].h];
    const bands = [0, 1, 2].map((i) => laid.parts[`/card/lines#${i}`].box);
    for (let i = 0; i < 3; i += 1) assert.ok(inside(bands[i], cardBox), `line ${i} inside the card`);
    for (let i = 1; i < 3; i += 1) assert.ok(bands[i][1] >= bands[i - 1][1] + bands[i - 1][3] - 0.01, "bands do not overlap");
    for (const item of laid.items.filter((it) => it.t === "text" && it.part.startsWith("/card/"))) assert.equal(laid.items[item.within].t, "box");
  });

  test("a long line wraps at the card's width", () => {
    const laid = layOut(resolvedOf(card({ lines: [{ text: words(120) }] })), "lesson");
    const texts = laid.items.filter((it) => it.part === "/card/lines#0" && it.t === "text");
    assert.ok(texts.length > 1);
    assert.ok(texts.every((t) => t.w <= STYLE.wrap.card));
    assert.deepEqual(check(laid, [], "lesson"), []);
  });

  test("items put names in one column and values in the next", () => {
    const laid = layOut(resolvedOf(card({ items: [{ key: "a", value: words(6) }, { key: words(9), value: "b" }] })), "lesson");
    const value = (i) => laid.items.find((it) => it.part === `/card/items#${i}` && it.t === "text" && it.role === "words");
    const name = (i) => laid.items.find((it) => it.part === `/card/items#${i}` && it.role === "name");
    assert.equal(value(0).x, value(1).x);
    assert.ok(value(0).x >= name(1).x + name(1).w);
    assert.deepEqual(check(laid, [], "lesson"), []);
  });

  test("a line's tone colours its words", () => {
    const laid = layOut(resolvedOf(card({ lines: [{ text: "x", tone: "bad" }, { text: "y", tone: "no-such-tone" }] })), "lesson");
    const colour = (i) => laid.items.find((it) => it.part === `/card/lines#${i}` && it.t === "text").color;
    assert.equal(colour(0), "bad");
    assert.equal(colour(1), "ink");
  });

  test("two states with different values give one layout, as wide as the wider", () => {
    const narrow = resolvedOf(card({ lines: [{ text: "a" }] }));
    const wide = structuredClone(narrow);
    wide.figure.card.lines[0].text = words(30);
    const both = layOut([narrow, wide], "lesson");
    assert.deepEqual(validate(IDS.laid, both), []);
    assert.equal(both.parts["/card/lines#0"].box[2], layOut(wide, "lesson").parts["/card/lines#0"].box[2]);
    assert.ok(Object.values(both.texts).some((t) => t[0] === "a" && t[1] === words(30)));
  });

  test("every room's card-lines limit lays out; at the longest text a line may have, the interview's board is too short", () => {
    const tooBig = [];
    for (const room of ROOMS) {
      const n = limit("card-lines", room);
      assert.deepEqual(check(layOut(resolvedOf(card({ lines: lines(n) })), room), [], room), [], room);
      const longest = FIGURE.limits.general.text;
      if (check(layOut(resolvedOf(card({ lines: lines(n, longest) })), room), [], room).some((p) => p.code === "too-big")) tooBig.push(room);
    }
    // The lesson's height was raised at integration; the interview's is still a first guess.
    assert.deepEqual(tooBig, ["interview"], "reported as too high for the board");
  });
});
