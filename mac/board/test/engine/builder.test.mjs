// Tests of src/engine/builder.js (package P3): the parts a from makes, on
// small values made up here. No question and no type is named: the shapes of the data decide.

import assert from "node:assert/strict";
import { describe, test } from "node:test";

import { build, compares, items } from "../../src/engine/builder.js";
import { Obj } from "../../src/engine/values.js";

const ctx = (given) => ({ state: { given }, apart: new Map() });
const texts = (cells) => cells.map((c) => c.text);

describe("items", () => {
  test("each takes the items of a list, a map, a text, and a whole number counts from 1", () => {
    assert.deepEqual(items({ each: "{{given.v}}" }, ctx({ v: ["a", "b"] }), "f").map((e) => e.item), ["a", "b"]);
    assert.deepEqual(items({ each: "{{given.v}}" }, ctx({ v: { p: 1, q: 2 } }), "f").map((e) => [e.key, e.item]), [["p", 1], ["q", 2]]);
    assert.deepEqual(items({ each: "{{given.v}}" }, ctx({ v: "xy" }), "f").map((e) => e.item), ["x", "y"]);
    assert.deepEqual(items({ each: "{{given.v}}" }, ctx({ v: 3 }), "f").map((e) => [e.at, e.item]), [[0, 1], [1, 2], [2, 3]]);
  });

  test("a number that is not a whole number of 0 or more is one item (R8)", () => {
    assert.equal(items({ each: "{{given.v}}" }, ctx({ v: 2.5 }), "f").length, 1);
    assert.equal(items({ each: "{{given.v}}" }, ctx({ v: -1 }), "f").length, 1);
  });

  test("a root walks its links, and an item is one part however many links reach it", () => {
    const a = new Obj("N", { name: "a" });
    const b = new Obj("N", { name: "b" });
    const c = new Obj("N", { name: "c" });
    a.places.out = [b, c];
    b.places.out = [c];
    c.places.out = [a];
    const got = items({ root: "{{given.v}}", links: [{ at: "out" }] }, ctx({ v: a }), "f");
    assert.deepEqual(got.map((e) => e.item.places.name), ["a", "b", "c"]);
  });

  test("stop ends a walk at that item", () => {
    const tail = new Obj("N", { name: "t", next: null });
    const head = new Obj("N", { name: "h", next: tail });
    assert.equal(items({ root: "{{given.v}}", links: [{ at: "next" }], stop: "{{given.s}}" }, ctx({ v: head, s: tail }), "f").length, 1);
  });
});

describe("build", () => {
  test("a strip takes labels, values and tones by value", () => {
    const spec = { each: "{{given.v}}", label: "{{.}}", tones: [{ is: "{{given.mid}}", by: "lt", tone: "good" }] };
    const got = build("strip", spec, ctx({ v: [1, 5, 9], mid: 5 }), "f");
    assert.deepEqual(texts(got.cells), ["1", "5", "9"]);
    assert.deepEqual(got.cells.map((c) => c.tone), ["good", undefined, undefined]);
  });

  test("with by and no tone a number orders as a number, a text as a text, and words with no type as a number when they read as one", () => {
    const lt = (is) => [{ is, by: "lt", tone: "good" }];
    const numbers = build("strip", { each: "{{given.v}}", tones: lt("{{given.mid}}") }, ctx({ v: [10, 5, 1, 100, 9], mid: 5 }), "f");
    assert.deepEqual(numbers.cells.map((c) => c.tone), [undefined, undefined, "good", undefined, undefined]);
    const literal = build("strip", { each: "{{given.v}}", tones: lt("5") }, ctx({ v: [10, 5, 1, 100, 9] }), "f");
    assert.deepEqual(literal.cells.map((c) => c.tone), [undefined, undefined, "good", undefined, undefined]);
    const digits = build("strip", { each: "{{given.v}}", digits: { base: 2, width: 4 }, tones: [{ is: "{{given.mid}}", by: "ge", tone: "good" }] }, ctx({ v: [10, 1], mid: 5 }), "f");
    assert.deepEqual(digits.cells.map((c) => c.tone), ["good", undefined]);
    const words = build("strip", { each: "{{given.v}}", tones: lt("b") }, ctx({ v: ["c", "a", "10"] }), "f");
    assert.deepEqual(words.cells.map((c) => c.tone), [undefined, "good", "good"]);
    const objects = build("strip", { each: "{{given.v}}", label: "{{.n}}", tones: lt("{{given.mid}}") }, ctx({ v: [{ n: 10 }, { n: 1 }], mid: 5 }), "f");
    assert.deepEqual(objects.cells.map((c) => c.tone), [undefined, "good"]);
  });

  test("tone with no tones tells values apart, in the order first met, c1 onward", () => {
    const got = build("strip", { each: "{{given.v}}", tone: "{{.}}" }, ctx({ v: ["x", "y", "x"] }), "f");
    assert.deepEqual(got.cells.map((c) => c.tone), ["c1", "c2", "c1"]);
  });

  test("a tree takes a parent from a link back, matched by key", () => {
    const rows = [{ id: 1, up: null, n: "top" }, { id: 2, up: 1, n: "below" }];
    const got = build("tree", { each: "{{given.v}}", key: "id", links: [{ at: "up", back: true }], label: "{{.n}}" }, ctx({ v: rows }), "f");
    assert.equal(got.nodes[1].parent, got.nodes[0].id);
    assert.deepEqual(got.made.map((m) => m.name), ["1", "2"]);
  });

  test("a binary tree puts the first link's child on the left", () => {
    const l = new Obj("T", { v: 1, a: null, b: null });
    const r = new Obj("T", { v: 3, a: null, b: null });
    const top = new Obj("T", { v: 2, a: l, b: r });
    const got = build("tree", { root: "{{given.v}}", links: [{ at: "a" }, { at: "b" }], label: "{{.v}}" }, { ...ctx({ v: top }), treeStyle: "binary" }, "f");
    assert.deepEqual(got.nodes.map((n) => [n.label, n.side]), [["2", undefined], ["1", "left"], ["3", "right"]]);
  });

  test("a network's lines follow links, once each way when it has no direction", () => {
    const a = new Obj("N", { v: "a" });
    const b = new Obj("N", { v: "b" });
    a.places.next = [b];
    b.places.next = [a];
    const undirected = build("network", { root: "{{given.v}}", links: [{ at: "next" }], label: "{{.v}}" }, ctx({ v: a }), "f");
    assert.equal(undirected.edges.length, 1);
    const directed = build("network", { root: "{{given.v}}", links: [{ at: "next" }], label: "{{.v}}" }, { ...ctx({ v: a }), directed: true }, "f");
    assert.equal(directed.edges.length, 2);
  });

  test("an edge list makes nodes of the names its lines hold, and those listed", () => {
    const got = build("network", { each: "{{given.v}}", read: "edge-list", nodes: "{{given.all}}" }, ctx({ v: [["p", "q"]], all: ["p", "q", "r"] }), "f");
    assert.deepEqual(got.nodes.map((n) => n.label), ["p", "q", "r"]);
    assert.equal(got.edges.length, 1);
  });

  test("digits write a whole number in its base, every row as wide as the widest", () => {
    const got = build("grid", { each: "{{given.v}}", digits: { base: 2 } }, ctx({ v: [1, 5] }), "f");
    assert.deepEqual(got.cells, [["0", "0", "1"], ["1", "0", "1"]]);
  });

  test("a grid's pick takes those places of each row", () => {
    const got = build("grid", { each: "{{given.v}}", pick: ["b", "a"] }, ctx({ v: [{ a: 1, b: 2 }] }), "f");
    assert.deepEqual(got.cells, [["2", "1"]]);
  });

  test("a series' pick is a point's place and value, each written as one placeholder", () => {
    const got = build("series", { each: "{{given.v}}", pick: ["[0]", "[1]"] }, ctx({ v: [[1, 10]] }), "f");
    assert.deepEqual(got.points, [{ x: "{{1}}", value: "{{10}}" }]);
  });

  test("a card's from makes items, each a key and a value (R5)", () => {
    const got = build("card", { each: "{{given.v}}" }, ctx({ v: { k: "w" } }), "f");
    assert.deepEqual(got.items, [{ key: "k", value: "w" }]);
  });

  test("compares holds as figure.json's closed compare words say", () => {
    assert.ok(compares(2, "lt", 3));
    assert.ok(!compares(2, "lt", "3"));
    assert.ok(compares("a", "in", "abc"));
    assert.ok(compares(2, "in", [1, 2]));
    assert.ok(compares([1], "eq", [1]));
  });
});
