// Tests of src/engine/layout/picture.js (package P5).

import assert from "node:assert/strict";
import { describe, test } from "node:test";

import { figure as FIGURE } from "../../../src/engine/formats.js";
import { layout } from "../../../src/engine/layout/index.js";
import STYLE from "../../../src/engine/layout/style.json" with { type: "json" };
import { IDS, validator } from "../validate.mjs";
import { fits, planOf, problems, sharedTests, word, written } from "./layout-b.mjs";

const { validate } = validator();
const lay = (resolved, room = "lesson") => layout([resolved], { room, plan: planOf(resolved) });
const pictures = (items) => written({ id: "made-up", form: "picture", title: "made up", picture: { items } });
const itemsOf = (laid, key, t) => laid.parts[key].items.map((i) => laid.items[i]).filter((it) => !t || it.t === t);
const key = (j) => `/picture/items#${j}`;

await sharedTests("picture", { describe, test, assert, layout, validate, IDS, FIGURE });

describe("picture", () => {
  test("pictures stand left to right, one size, each with its label centred under it", () => {
    const laid = lay(pictures([{ name: "one", label: "a label" }, { name: "two" }, { name: "three", label: "a label long enough to wrap onto a second line of words" }]));
    const pics = [0, 1, 2].map((j) => itemsOf(laid, key(j), "pic")[0]);
    assert.deepEqual(pics.map((p) => [p.w, p.h]), pics.map(() => STYLE.min.item));
    assert.ok(pics[0].x < pics[1].x && pics[1].x < pics[2].x);
    assert.deepEqual(pics.map((p) => p.name), ["one", "two", "three"]);
    const label = itemsOf(laid, key(0), "text")[0];
    assert.ok(label.y >= pics[0].y + pics[0].h);
    assert.ok(Math.abs(label.x + label.w / 2 - (pics[0].x + pics[0].w / 2)) < 0.02);
    assert.equal(itemsOf(laid, key(1), "text").length, 0);
    assert.ok(itemsOf(laid, key(2), "text").length > 1);
  });

  test("an absent item holds its column and draws nothing", () => {
    const resolved = pictures([{ name: "one" }, { name: "two" }, { name: "three" }]);
    resolved.parts.find((p) => p.key === key(1)).absent = true;
    const laid = lay(resolved);
    assert.deepEqual(laid.parts[key(1)].items, []);
    assert.ok(itemsOf(laid, key(2), "pic")[0].x > laid.parts[key(1)].box[0] + laid.parts[key(1)].box[2]);
  });

  test("at its limit in each room: laid out without a fault, its size reported", (t) => {
    for (const room of ["page", "lesson", "interview"]) {
      const n = FIGURE.limits.list.find((l) => l.id === "picture-items")[room];
      const shapes = {
        "short labels": pictures(Array.from({ length: n }, (_, j) => ({ name: word(j), label: word(j) }))),
        "long labels": pictures(Array.from({ length: n }, (_, j) => ({ name: word(j), label: Array.from({ length: 12 }, (_, k) => word(j + k)).join(" ") }))),
      };
      for (const [name, resolved] of Object.entries(shapes)) {
        const laid = lay(resolved, room);
        assert.deepEqual(validate(IDS.laid, laid), []);
        assert.deepEqual(problems(laid, resolved), [], `${name} ${room}`);
        t.diagnostic(`${n} pictures, ${name}: ${fits(FIGURE, laid, room).line}`);
      }
    }
  });
});
