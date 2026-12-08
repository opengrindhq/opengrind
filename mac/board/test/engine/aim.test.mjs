// Where the laser goes and what a cue may reach, on the real layout: a part named whole is pointed at by its head when it
// has one, all is the figure on view without its titles, and a cue reaches only what is on view (figure.json address.shown).

import assert from "node:assert/strict";
import { readFileSync } from "node:fs";
import path from "node:path";
import { describe, test } from "node:test";
import { fileURLToPath } from "node:url";

import { createBoard } from "../../src/engine/board.js";
import { check } from "../../src/engine/layout/check.js";
import { layout } from "../../src/engine/layout/index.js";
import { placeMarks } from "../../src/engine/layout/marks.js";
import { fakeHost } from "./board-fakes.mjs";

const here = path.dirname(fileURLToPath(import.meta.url));
const fixture = (name) => JSON.parse(readFileSync(path.join(here, "fixtures/resolved", `${name}.json`), "utf8")).figure;

let seq = 0;
const tag = (...cues) => ({ text: "[BOARD …]", cues: cues.map(([verb, args]) => ({ verb, text: `${verb} ${JSON.stringify(args)}`, args })) });

function opened(...figures) {
  const host = fakeHost();
  const board = createBoard({ layout, placeMarks, check, host });
  board.open({ room: "lesson", facts: {}, figures, values: {} });
  const apply = (...cues) => board.apply(tag(...cues), ++seq).results;
  /** The boxes of the last laser, figure-local. */
  const lastLaser = (id) => {
    const origin = host.place(id);
    return host.calls.filter(([c]) => c === "laser").at(-1)[1].map(([x, y, w, h]) => [x - origin.x, y - origin.y, w, h]);
  };
  return { board, host, apply, lastLaser, laid: (id) => host.written.get(id).laid };
}

const within = (inner, outer) => inner[0] >= outer[0] && inner[1] >= outer[1] && inner[0] + inner[2] <= outer[0] + outer[2] && inner[1] + inner[3] <= outer[1] + outer[3];

describe("the laser's aim", () => {
  test("a box of compartments is pointed at by its name, not its middle", () => {
    const figure = fixture("network-classes");
    const { apply, lastLaser, laid } = opened(figure);
    apply(["show", { figure: figure.id }]);
    const node = Object.entries(laid(figure.id).parts).find(([, p]) => p.head)?.[0];
    assert.ok(node, "a class has a head");
    assert.ok(apply(["point", { where: [`${figure.id}:${node}`] }])[0].ok);
    const [aim] = lastLaser(figure.id);
    const { box, head } = laid(figure.id).parts[node];
    assert.deepEqual(aim, head);
    assert.ok(within(head, box) && head[3] < box[3] / 2, "the head is the top strip of the box");
  });

  test("an actor is pointed at by its box, not the middle of its lifeline", () => {
    const figure = fixture("sequence-1");
    const { apply, lastLaser, laid } = opened(figure);
    apply(["show", { figure: figure.id }]);
    assert.ok(apply(["point", { where: [`${figure.id}:one`] }])[0].ok);
    const [aim] = lastLaser(figure.id);
    const { box, head } = laid(figure.id).parts.one;
    assert.deepEqual(aim, head);
    assert.ok(head[3] < box[3], "the lifeline runs below the head");
  });

  test("all is one target: the figure on view, its title left out", () => {
    for (const name of ["row-1", "chart-1", "network-flow"]) {
      const figure = fixture(name);
      const { apply, lastLaser, laid } = opened(figure);
      apply(["show", { figure: figure.id }]);
      assert.ok(apply(["point", { where: [`${figure.id}:all`] }])[0].ok);
      const aims = lastLaser(figure.id);
      assert.equal(aims.length, 1, name);
      const title = laid(figure.id).parts["/title"]?.box;
      if (title) assert.ok(aims[0][1] >= title[1] + title[3] || aims[0][0] >= title[0] + title[2], `${name}: the title is left out`);
      // The figure's own id, with or without its colon, is the same one target.
      for (const whole of [`${figure.id}:${figure.id}`, figure.id]) {
        assert.ok(apply(["point", { where: [whole] }])[0].ok, whole);
        assert.deepEqual(lastLaser(figure.id), aims, `${name}: ${whole}`);
      }
    }
  });

  test("a part named whole that has no head is pointed at by its whole box", () => {
    const figure = fixture("chart-1");
    const { apply, lastLaser, laid } = opened(figure);
    apply(["show", { figure: figure.id }]);
    const [key] = Object.entries(laid(figure.id).parts).find(([k]) => !k.startsWith("/"));
    assert.ok(apply(["point", { where: [`${figure.id}:${key}`] }])[0].ok);
    assert.deepEqual(lastLaser(figure.id)[0], laid(figure.id).parts[key].box);
  });
});

describe("a cue reaches only what is on view", () => {
  const figure = fixture("network-system");
  const later = () => {
    const r = JSON.parse(readFileSync(path.join(here, "fixtures/resolved/network-system.json"), "utf8"));
    return r.parts.find((p) => p.group === 1 && p.kind === "node").key;
  };

  test("a point or a mark at a part of a group not shown yet is refused, naming the group", () => {
    const { apply, host } = opened(figure);
    apply(["show", { figure: figure.id }]);
    const before = host.calls.filter(([c]) => c === "laser").length;
    const [point] = apply(["point", { where: [`${figure.id}:${later()}`] }]);
    assert.deepEqual([point.ok, point.code], [false, "bad-target"]);
    assert.match(point.hint, /not shown yet; add parts:later/);
    assert.equal(host.calls.filter(([c]) => c === "laser").length, before, "no laser at an empty place");
    const [mark] = apply(["pointer", { where: `${figure.id}:${later()}`, words: "here" }]);
    assert.deepEqual([mark.ok, mark.code], [false, "bad-target"]);
    apply(["add", { figure: figure.id, group: "later" }]);
    assert.ok(apply(["point", { where: [`${figure.id}:${later()}`] }])[0].ok);
    assert.ok(apply(["pointer", { where: `${figure.id}:${later()}`, words: "here" }])[0].ok);
  });

  test("all on a figure partly shown points at what is shown", () => {
    const { apply, lastLaser, laid } = opened(figure);
    apply(["show", { figure: figure.id }]);
    assert.ok(apply(["point", { where: [`${figure.id}:all`] }])[0].ok);
    const [aim] = lastLaser(figure.id);
    assert.ok(!within(laid(figure.id).parts[later()].box, aim), "the part not shown is left out");
  });
});

describe("a point on the real layout", () => {
  test("leaves a tint in a colour of its own, under the part, and #0 is the first message", () => {
    const figure = fixture("sequence-1");
    const { apply, host, lastLaser } = opened(figure);
    apply(["show", { figure: figure.id }]);
    assert.ok(apply(["point", { where: [`${figure.id}:#1`] }])[0].ok);
    const first = lastLaser(figure.id);
    const tint = host.written.get(figure.id).markItems.filter((it) => it.part === "mark:~point");
    assert.ok(tint.length > 0 && tint.every((it) => it.t === "box" && it.fill === "pointed"), "a pointed tint, never a cue's tone");
    assert.ok(apply(["point", { where: [`${figure.id}:#0`, `${figure.id}:#1`] }])[0].ok);
    assert.deepEqual(lastLaser(figure.id)[0], first[0], "#0 counts from 0: it is the message #1 names");
  });
});
