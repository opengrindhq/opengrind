// Tests of src/engine/layout/tree.js (package P5).

import assert from "node:assert/strict";
import { describe, test } from "node:test";

import { figure as FIGURE } from "../../../src/engine/formats.js";
import { layout } from "../../../src/engine/layout/index.js";
import { IDS, validator } from "../validate.mjs";
import { fits, planOf, problems, sharedTests, word, written } from "./layout-b.mjs";

const { validate } = validator();
const ROOMS = ["page", "lesson", "interview"];
const lay = (resolved, room = "lesson") => layout([resolved], { room, plan: planOf(resolved) });
/** A node's ring or box: its first box item, or the place it holds. */
const boxOf = (laid, key) => {
  const it = laid.items[laid.parts[key].items.find((i) => laid.items[i].t === "box")];
  return it ? [it.x, it.y, it.w, it.h] : laid.parts[key].box;
};
const centre = (laid, key) => {
  const [x, y, w, h] = boxOf(laid, key);
  return [x + w / 2, y + h / 2];
};

/** A tree of neutral words: nodes as [id, parent, extra]. */
function tree(nodes, { style = "general", direction = "down", title = "made up" } = {}) {
  return written({
    id: "made-up",
    form: "tree",
    title,
    tree: { style, direction, nodes: nodes.map(([id, parent, extra = {}]) => ({ id, label: id, ...(parent ? { parent } : {}), ...extra })) },
  });
}

/** n nodes filled level by level, two under each. */
const full = (n, opts) => tree(Array.from({ length: n }, (_, i) => [word(i), i ? word(Math.floor((i - 1) / 2)) : null, i ? { side: i % 2 ? "left" : "right" } : {}]), { style: "binary", ...opts });

await sharedTests("tree", { describe, test, assert, layout, validate, IDS, FIGURE });

describe("tree", () => {
  test("children keep the order written, and a parent sits over the middle of them", () => {
    const laid = lay(tree([["r"], ["a", "r"], ["b", "r"], ["c", "r"]]));
    const [ra, rb, rc] = ["a", "b", "c"].map((k) => centre(laid, k));
    assert.ok(ra[0] < rb[0] && rb[0] < rc[0]);
    assert.equal(ra[1], rc[1]);
    assert.ok(Math.abs(centre(laid, "r")[0] - (ra[0] + rc[0]) / 2) < 0.02);
    assert.ok(centre(laid, "r")[1] < ra[1]);
  });

  test("a binary node's only child keeps its side", () => {
    for (const side of ["left", "right"]) {
      const laid = lay(tree([["r"], ["k", "r", { side }]], { style: "binary" }));
      const [px] = centre(laid, "r");
      const [cx] = centre(laid, "k");
      assert.ok(side === "left" ? cx < px : cx > px, side);
    }
  });

  test("a lopsided tree packs by outline: no node meets another", () => {
    const nodes = [["r"]];
    for (let i = 1; i < 12; i += 1) nodes.push([word(i), i < 6 ? (i === 1 ? "r" : word(i - 1)) : "r"]);
    const resolved = tree(nodes);
    assert.deepEqual(problems(lay(resolved), resolved), []);
  });

  test("across runs depth to the right and siblings down", () => {
    const laid = lay(tree([["r"], ["a", "r"], ["b", "r"]], { direction: "across" }));
    const [r, a, b] = ["r", "a", "b"].map((k) => centre(laid, k));
    assert.ok(a[0] > r[0] && b[0] > r[0]);
    assert.ok(a[1] < b[1]);
    const edge = laid.items[laid.parts.a.items.find((i) => laid.items[i].t === "line")];
    assert.equal(edge.pts[0][0], boxOf(laid, "r")[0] + boxOf(laid, "r")[2], "the edge leaves the parent's right side");
  });

  test("an edge's words sit beside the line, and an end is drawn with a second ring", () => {
    const resolved = tree([["r"], ["a", "r", { edge: "some words", end: true }], ["b", "r", { edge: "other words" }]]);
    for (const direction of ["down", "across"]) {
      resolved.figure.tree.direction = direction;
      const laid = lay(resolved);
      assert.deepEqual(problems(laid, resolved), [], direction);
      const words = laid.parts.a.items.map((i) => laid.items[i]).filter((it) => it.t === "text" && it.text === "some words");
      assert.equal(words.length, 1, direction);
      assert.equal(laid.items[laid.parts.a.items.find((i) => laid.items[i].t === "box")].shape, "double");
    }
  });

  test("an edge's words keep off every line, whichever way the lines lean", () => {
    const shapes = {
      "three, a slanted middle": [["r"], ["a", "r", { edge: "a long edge words" }], ["b", "r", { edge: "middle words here" }], ["c", "r", { edge: "another long edge words" }]],
      "four short": [["r", null, { label: "a much longer root label" }], ["a", "r", { edge: word(0) }], ["b", "r", { edge: word(1) }], ["c", "r", { edge: `${word(2)}${word(3)}${word(4)}${word(5)}` }], ["d", "r", { edge: `${word(6)}${word(7)}${word(8)}` }]],
      "wide first": [["r"], ["a", "r", { label: "a wide first child here", edge: "x" }], ["b", "r", { edge: "words on b" }], ["c", "r", { edge: "y" }], ["d", "r", { edge: "z" }]],
      "a word-less neighbour": [["r"], ["a", "r", { edge: "words long enough to reach" }], ["b", "r"], ["c", "r"]],
    };
    for (const [name, nodes] of Object.entries(shapes)) {
      for (const direction of ["down", "across"]) {
        const resolved = tree(nodes, { direction });
        assert.deepEqual(problems(lay(resolved), resolved), [], `${name}, ${direction}`);
      }
    }
  });

  test("a short label is a ring and a long one a rounded box; a value sits beside the label", () => {
    const laid = lay(tree([["r"], ["a", "r", { label: "a label that wraps onto more than one line of words" }], ["b", "r", { value: "more" }]]));
    assert.equal(laid.items[laid.parts.r.items[0]].shape, "ellipse");
    assert.equal(laid.items[laid.parts.a.items.find((i) => laid.items[i].t === "box")].shape, "round");
    const texts = laid.parts.b.items.map((i) => laid.items[i]).filter((it) => it.t === "text");
    assert.deepEqual(texts.map((t) => t.text), ["b", "more"]);
    assert.ok(texts[1].x > texts[0].x && texts[1].y >= texts[0].y - texts[0].h);
  });

  test("a tree's one-line nodes are all rings or all rounded boxes, never ovals", () => {
    const shapes = (labels) => {
      const laid = lay(tree(labels.map((label, i) => [`n${i}`, i ? "n0" : null, { label }])));
      return labels.map((_, i) => laid.items[laid.parts[`n${i}`].items.find((k) => laid.items[k].t === "box")]);
    };
    assert.deepEqual(shapes(["7", "42", "512", "2048"]).map((b) => b.shape), ["ellipse", "ellipse", "ellipse", "ellipse"]);
    // One label too long for a ring a sibling gap wider than the smallest node makes every node a box.
    const boxes = shapes(["7", "42", "a longer label"]);
    assert.deepEqual(boxes.map((b) => b.shape), ["round", "round", "round"]);
    for (const b of [...shapes(["7", "42", "512", "2048"]), ...boxes]) assert.ok(b.shape !== "ellipse" || b.w === b.h, "a ring is a circle");
  });

  test("a ring is a circle, one size in a tree, round its words; numbers of up to four figures stay rings", () => {
    const labels = ["7", "42", "512", "2048", "-15", "3.14", "-0.5"];
    const resolved = tree(labels.map((label, i) => [`n${i}`, i ? "n0" : null, { label }]));
    for (const direction of ["down", "across"]) {
      resolved.figure.tree.direction = direction;
      const laid = lay(resolved);
      const rings = labels.map((_, i) => laid.items[laid.parts[`n${i}`].items.find((k) => laid.items[k].t === "box")]);
      assert.deepEqual(rings.map((r) => r.shape), labels.map(() => "ellipse"), direction);
      assert.equal(new Set(rings.map((r) => `${r.w}x${r.h}`)).size, 1, "one size");
      assert.equal(rings[0].w, rings[0].h, "a circle");
      for (const [i, r] of rings.entries()) {
        const words = laid.items[laid.parts[`n${i}`].items.find((k) => laid.items[k].t === "text")];
        // The words' box lies within the circle.
        const [cx, cy, rad] = [r.x + r.w / 2, r.y + r.h / 2, r.w / 2];
        for (const [x, y] of [[words.x, words.y], [words.x + words.w, words.y + words.h]]) assert.ok(Math.hypot(x - cx, y - cy) <= rad + 0.5, `${labels[i]} fits its ring`);
      }
      assert.deepEqual(problems(laid, resolved), [], direction);
    }
  });

  test("an absent node holds its slot and draws nothing", () => {
    const resolved = tree([["r"], ["a", "r"], ["b", "r"]]);
    resolved.parts.find((p) => p.key === "a").absent = true;
    const laid = lay(resolved);
    assert.deepEqual(laid.parts.a.items, []);
    assert.ok(laid.parts.a.box[2] > 0);
    assert.ok(centre(laid, "b")[0] > laid.parts.a.box[0] + laid.parts.a.box[2]);
  });

  test("with two states, a node is as wide as its wider label, and each state's text is kept", () => {
    const one = tree([["r"], ["a", "r"]]);
    const two = structuredClone(one);
    two.figure.tree.nodes[1].label = "a much longer label";
    const laid = layout([one, two], { room: "lesson", plan: planOf(one) });
    const alone = lay(two);
    assert.equal(boxOf(laid, "a")[2], boxOf(alone, "a")[2]);
    const label = laid.parts.a.items.find((i) => laid.items[i].t === "text");
    assert.equal(laid.items[label].text, "a");
    assert.deepEqual(laid.texts[label], ["a", "a much longer label"]);
    assert.deepEqual(validate(IDS.laid, laid), []);
  });

  test("each step shows only its own nodes", () => {
    const resolved = tree([["r"], ["a", "r", { reveal: "more" }]]);
    resolved.figure.reveal = [{ id: "first" }, { id: "more" }];
    resolved.groups = [{ id: "first", each: false }, { id: "more", each: false }];
    resolved.parts.find((p) => p.key === "a").group = 1;
    const laid = lay(resolved);
    assert.equal(laid.reveal.length, 2);
    assert.ok(laid.reveal[1].every((i) => laid.items[i].part === "a"));
  });

  test("at its limit in each room: laid out without a fault, its size reported", (t) => {
    for (const room of ROOMS) {
      const n = FIGURE.limits.list.find((l) => l.id === "tree-nodes")[room];
      const shapes = {
        "full binary": full(n),
        "full binary, across": full(n, { direction: "across" }),
        chain: tree(Array.from({ length: n }, (_, i) => [word(i), i ? word(i - 1) : null])),
        star: tree(Array.from({ length: n }, (_, i) => [word(i), i ? word(0) : null])),
      };
      for (const [name, resolved] of Object.entries(shapes)) {
        const laid = lay(resolved, room);
        assert.deepEqual(validate(IDS.laid, laid), [], name);
        assert.deepEqual(problems(laid, resolved), [], `${name} ${room}`);
        t.diagnostic(`tree of ${n}, ${name}: ${fits(FIGURE, laid, room).line}`);
      }
    }
  });

  test("parents in a loop, as a run that rewires a tree leaves them, are cut at the node written first", () => {
    const resolved = tree([["r"], ["a", "r"], ["b", "a"]]);
    resolved.parts.find((p) => p.key === "r").parent = "b";
    const laid = lay(resolved);
    for (const key of ["r", "a", "b"]) assert.ok(laid.parts[key].items.length, `${key} is drawn`);
    assert.ok(centre(laid, "r")[1] < centre(laid, "a")[1] && centre(laid, "a")[1] < centre(laid, "b")[1], "r is the root, b under a");
    assert.equal(laid.parts.r.items.filter((i) => laid.items[i].t === "line").length, 0, "the line back to the root is left out");
  });
});
