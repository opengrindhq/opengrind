// Tests of src/engine/layout/dial.js: a ring of places, a network of style ring whose nodes are places and keys.

import assert from "node:assert/strict";
import { describe, test } from "node:test";

import { inkOrder } from "../../../src/engine/ink.js";
import { check } from "../../../src/engine/layout/check.js";
import { isDial } from "../../../src/engine/layout/dial.js";
import { itemBounds } from "../../../src/engine/layout/frame.js";
import { layout } from "../../../src/engine/layout/index.js";
import { placeMarks } from "../../../src/engine/layout/marks.js";
import { revealPlan } from "../../../src/engine/reveal.js";
import { resolve } from "../../../src/engine/resolve.js";
import { statesOf } from "../../../src/engine/state.js";
import { IDS, validator } from "../validate.mjs";

const { validate } = validator();
const ROOMS = ["page", "lesson", "interview"];

const place = (id, label, more = {}) => ({ id, kind: "place", ...(label ? { label } : {}), ...more });
const key = (id, label, more = {}) => ({ id, kind: "key", label, ...more });
const ring = (id, nodes, edges = [], more = {}) => ({ format: 1, made: "writer", id, form: "network", title: "made up", ...more, network: { style: "ring", directed: true, nodes, edges, ...(more.groups ? { groups: more.groups } : {}) } });

/** Three places, two keys, a fourth place joining after them: the stages a lesson walks. */
const JOIN = ring(
  "join",
  [place("a", "alpha", { reveal: "places" }), key("k1", "kilo", { reveal: "keys" }), place("b", "bravo", { reveal: "places" }), key("k2", "lima", { reveal: "keys" }), place("d", "delta", { reveal: "join", tone: "accent" }), place("c", "charlie", { reveal: "places" })],
  [
    { from: "k1", to: "b", kind: "lands", reveal: "keys" },
    { from: "k2", to: "c", kind: "lands", reveal: "keys" },
    { id: "moved", from: "b", to: "d", kind: "arc", label: "only this stretch", reveal: "join" },
    { id: "goes", from: "k2", to: "d", kind: "moves", reveal: "join" },
  ],
  { reveal: [{ id: "places", role: "setup" }, { id: "keys", role: "answer" }, { id: "join", role: "answer" }] },
);

/** Four servers with five places each, unlabelled, in their groups. */
const MANY = (() => {
  const names = ["north", "east", "south", "west"];
  const order = [0, 1, 2, 3, 1, 0, 3, 2, 2, 3, 0, 1, 3, 2, 1, 0, 0, 2, 1, 3];
  const nodes = order.map((s, k) => place(`${names[s]}${k}`));
  const groups = names.map((nm, s) => ({ id: nm, label: nm, nodes: nodes.filter((_, k) => order[k] === s).map((n) => n.id) }));
  return ring("many", nodes, [], { groups });
})();

/** A key and its three copies on the places after it. */
const COPIES = ring("copies", [place("p", "papa"), place("q", "quebec"), key("k", "kilo"), place("r", "romeo"), place("s", "sierra"), place("t", "tango")], [
  { id: "one", from: "k", to: "r", kind: "copy" },
  { id: "two", from: "k", to: "s", kind: "copy" },
  { id: "three", from: "k", to: "t", kind: "copy" },
]);

function resolved(figure, room = "lesson") {
  const session = { room, facts: null, values: { estimates: {} } };
  const r = resolve(figure, session, statesOf(figure, session)[0]);
  assert.ok(!r.refuse, JSON.stringify(r.refuse));
  return r;
}
const lay = (figure, room = "lesson") => {
  // An interview shows a writer's figure's example groups only; code's figure is shown whole.
  const r = resolved(room === "interview" ? { ...figure, made: "code" } : figure, room);
  return { r, laid: layout([r], { room, plan: revealPlan(r) }) };
};
const own = (laid, part) => laid.parts[part].items.map((i) => laid.items[i]);
const centreOf = (pts) => [pts.reduce((s, p) => s + p[0], 0) / pts.length, pts.reduce((s, p) => s + p[1], 0) / pts.length];
/** The middle of a node's mark on the circle: its first closed or straight line. */
const markAt = (laid, part) => {
  const line = own(laid, part).find((it) => it.t === "line" && it.role === "box");
  return centreOf(line.pts.length > 2 ? line.pts.slice(0, -1) : line.pts);
};
/** The circle: the longest closed line of the figure. */
const circleOf = (laid) => {
  const line = laid.items.filter((it) => it.t === "line" && it.pts.length > 30).sort((a, b) => b.pts.length - a.pts.length)[0];
  const c = centreOf(line.pts.slice(0, -1));
  return { c, r: Math.hypot(line.pts[0][0] - c[0], line.pts[0][1] - c[1]), line };
};
const angleOf = (c, p) => Math.atan2(p[1] - c[1], p[0] - c[0]);

describe("layout/dial", () => {
  test("a ring is a ring of places only when a node is a place or a key", () => {
    assert.ok(isDial(JOIN));
    assert.ok(!isDial(ring("plain", [{ id: "a" }, { id: "b" }])));
    assert.ok(!isDial({ ...JOIN, network: { ...JOIN.network, style: "free" } }));
    // A plain ring keeps its boxes.
    const { laid } = lay(ring("plain", [{ id: "a" }, { id: "b" }, { id: "c" }], [{ from: "a", to: "b" }]));
    assert.ok(laid.items.some((it) => it.t === "box"));
  });

  test("every node stands on the circle, clockwise from the top, in the order written, a slot each", () => {
    const { laid } = lay(JOIN);
    const { c, r } = circleOf(laid);
    const ids = JOIN.network.nodes.map((n) => n.id);
    const points = ids.map((id) => markAt(laid, id));
    for (const p of points) assert.ok(Math.abs(Math.hypot(p[0] - c[0], p[1] - c[1]) - r) < 1.5, "on the circle");
    assert.ok(Math.abs(points[0][0] - c[0]) < 1 && points[0][1] < c[1], "the first at the top");
    const step = (2 * Math.PI) / ids.length;
    points.forEach((p, i) => {
      const want = -Math.PI / 2 + i * step;
      const got = angleOf(c, p);
      assert.ok(Math.abs(Math.atan2(Math.sin(got - want), Math.cos(got - want))) < 0.02, `${ids[i]} at its slot`);
    });
  });

  test("a place is a solid dot, a key a solid diamond, a place of a group with no label a tick in the group's tone", () => {
    const { laid } = lay(JOIN);
    const dot = own(laid, "a").find((it) => it.role === "box");
    assert.ok(dot.fill && dot.solid && dot.pts.length > 8);
    const diamond = own(laid, "k1").find((it) => it.role === "box");
    assert.equal(diamond.pts.length, 5);
    assert.ok(diamond.solid);
    assert.equal(diamond.stroke, "c2");
    assert.ok(own(laid, "a").some((it) => it.t === "text" && it.text === "alpha" && it.font === "sketch"));
    assert.equal(own(laid, "d").find((it) => it.t === "text").color, "accent", "a place's tone colours its words");

    const many = lay(MANY).laid;
    const tones = new Map();
    for (const g of MANY.network.groups) {
      for (const id of g.nodes) {
        const marks = own(many, id).filter((it) => it.role === "box");
        assert.equal(marks.length, 1, `${id}: one tick`);
        assert.ok(!own(many, id).some((it) => it.t === "text"), `${id}: no words`);
        assert.equal(marks[0].pts.length, 2);
        tones.set(id, marks[0].stroke);
      }
      const legend = own(many, g.id);
      assert.ok(legend.some((it) => it.t === "text" && it.text === g.label));
      assert.equal(new Set(g.nodes.map((id) => tones.get(id))).size, 1, `${g.id}: one tone`);
    }
    assert.equal(new Set(tones.values()).size, 4, "four servers, four tones");
    assert.ok(![...tones.values()].includes("c2"), "the keys' colour is left to the keys");
  });

  test("lands and moves run inside the circle, clockwise from the key to the place, moves a lane further in", () => {
    const { laid } = lay(JOIN);
    const { c, r } = circleOf(laid);
    const lineOf = (part) => own(laid, part).find((it) => it.t === "line");
    const lands = lineOf("/network/edges#1");
    const moves = lineOf("goes");
    for (const [line, from, to] of [[lands, "k2", "c"], [moves, "k2", "d"]]) {
      assert.equal(line.end, "arrow");
      const radii = line.pts.map((p) => Math.hypot(p[0] - c[0], p[1] - c[1]));
      assert.ok(Math.max(...radii) < r - 5, "inside the circle");
      const a0 = angleOf(c, line.pts[0]);
      const a1 = angleOf(c, line.pts.at(-1));
      const turn = (x, y) => (y - x + 4 * Math.PI) % (2 * Math.PI);
      assert.ok(turn(angleOf(c, markAt(laid, from)), a0) < 0.3, "starts by the key");
      assert.ok(turn(a1, angleOf(c, markAt(laid, to))) < 0.3, "ends by the place, before it");
      assert.ok(turn(a0, angleOf(c, line.pts[1])) < Math.PI, "clockwise");
    }
    const radius = (line) => Math.hypot(line.pts[1][0] - c[0], line.pts[1][1] - c[1]);
    assert.ok(radius(moves) < radius(lands) - 5);
    assert.equal(lands.stroke, "good");
    assert.equal(moves.stroke, "accent");
  });

  test("an arc lights the circle between two places, its words in the middle, and its tint is a band", () => {
    const { laid } = lay(JOIN);
    const { c, r } = circleOf(laid);
    const strokes = own(laid, "moved").filter((it) => it.t === "line");
    assert.equal(strokes.length, 2);
    for (const s of strokes) for (const p of s.pts) assert.ok(Math.abs(Math.hypot(p[0] - c[0], p[1] - c[1]) - r) < 4);
    const words = own(laid, "moved").find((it) => it.t === "text");
    assert.equal(words.text, "only this stretch");
    assert.ok(Math.abs(words.x + words.w / 2 - c[0]) < 1, "in the middle");
    const band = laid.parts.moved.tint;
    assert.ok(band.length > 8 && band[0][0] === band.at(-1)[0] && band[0][1] === band.at(-1)[1], "a closed band");
  });

  test("a key's copies are numbered in the order written, on one arc that ends in an arrowhead", () => {
    const { laid } = lay(COPIES);
    const numbers = ["one", "two", "three"].map((id) => own(laid, id).find((it) => it.t === "text").text);
    assert.deepEqual(numbers, ["1", "2", "3"]);
    const ends = ["one", "two", "three"].map((id) => own(laid, id).find((it) => it.t === "line" && it.role === "line").end);
    assert.deepEqual(ends, [null, null, "arrow"]);
    const badge = own(laid, "one").find((it) => it.role === "box");
    assert.ok(badge.solid);
    assert.equal(own(laid, "one").find((it) => it.t === "text").color, "paper");
  });

  test("the circle comes with the node shown first, and each stage shows only its own parts", () => {
    const { r, laid } = lay(JOIN);
    const plan = revealPlan(r);
    assert.deepEqual(plan.map((s) => s.group), ["places", "keys", "join"]);
    const { line } = circleOf(laid);
    const circle = laid.items.indexOf(line);
    assert.ok(laid.reveal[0].includes(circle), "the circle at the first stage");
    assert.equal(line.part, "a");
    const joinItems = laid.reveal[2].map((i) => laid.items[i].part);
    assert.deepEqual([...new Set(joinItems)].sort(), ["d", "goes", "moved"]);
    // A part's box is its own mark and words, never the circle.
    const box = laid.parts.a.box;
    assert.ok(box[2] < 120 && box[3] < 60, JSON.stringify(box));
  });

  test("no overlap and no clipping in any room, and the Laid keeps its contract", () => {
    for (const figure of [JOIN, MANY, COPIES]) {
      for (const room of ROOMS) {
        const { r, laid } = lay(figure, room);
        assert.deepEqual(validate(IDS.laid, laid), [], `${figure.id} ${room}`);
        assert.deepEqual(check(laid, [], room, r), [], `${figure.id} ${room}`);
      }
    }
  });

  test("a highlight or a point tints a node in a disc and a line in a band, under the figure", () => {
    const { r, laid } = lay(JOIN);
    const marks = [
      { id: "lit", kind: "highlight", at: ["moved"], targets: [["moved"]], tone: "accent" },
      { id: "spot", kind: "highlight", at: ["d"], targets: [["d"]], soft: true },
    ];
    const out = placeMarks(laid, marks, { room: "lesson", resolved: r });
    assert.deepEqual(out.hidden, []);
    const tints = out.items.filter((it) => it.role === "mark");
    assert.equal(tints.length, 2);
    for (const t of tints) {
      assert.equal(t.t, "line");
      assert.ok(t.fill);
    }
    assert.equal(tints[1].fill, "pointed");
    assert.deepEqual(check(laid, out.items, "lesson", r), [], "a tint is not checked against words");
    // Under everything it touches: before the circle.
    const order = inkOrder(laid, out.items).map(([from, i]) => `${from}${i}`);
    assert.ok(order.indexOf("m0") < order.indexOf(`i${laid.items.indexOf(circleOf(laid).line)}`));
    // A part with no shape of its own is tinted in a box as before.
    const plain = lay(ring("plain", [{ id: "a" }, { id: "b" }, { id: "c" }]));
    const boxed = placeMarks(plain.laid, [{ id: "lit", kind: "highlight", at: ["a"], targets: [["a"]] }], { room: "lesson", resolved: plain.r });
    assert.equal(boxed.items[0].t, "box");
  });

  test("labels keep clear of each other when the ring is crowded: the circle grows", () => {
    const nodes = Array.from({ length: 16 }, (_, i) => (i % 2 ? key(`k${i}`, `key number ${i}`) : place(`p${i}`, `server number ${i}`)));
    const small = lay(ring("small", nodes.slice(0, 4))).laid;
    const big = lay(ring("big", nodes)).laid;
    assert.ok(circleOf(big).r > circleOf(small).r);
    const texts = big.items.filter((it) => it.t === "text").map(itemBounds);
    for (let i = 0; i < texts.length; i += 1) {
      for (let j = i + 1; j < texts.length; j += 1) {
        const [a, b] = [texts[i], texts[j]];
        assert.ok(!(a[0] < b[0] + b[2] && b[0] < a[0] + a[2] && a[1] < b[1] + b[3] && b[1] < a[1] + a[3]), `words ${i} and ${j}`);
      }
    }
  });
});
