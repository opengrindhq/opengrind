// Tests of src/engine/layout/classes.js (package P7).

import assert from "node:assert/strict";
import { describe, test } from "node:test";

import { layout } from "../../../src/engine/layout/index.js";
import { widthsAgainstPython } from "./compare-python.mjs";
import { madeUp, networkFixtures, planOf, problems, python, pythonJob, resolveWritten, writtenNetworkExamples } from "./network-kit.mjs";

const lay = (figure) => {
  const resolved = resolveWritten(figure);
  return { resolved, laid: layout([resolved], { room: "lesson", plan: planOf(resolved) }) };
};
const lineOf = (laid, key) => laid.parts[key].items.map((i) => laid.items[i]).find((it) => it.t === "line" && it.role === "line");
const classes = (nodes, edges) => ({
  format: 1,
  id: "made",
  form: "network",
  made: "writer",
  network: { style: "classes", nodes: nodes.map(([id, layer]) => ({ id, ...(layer !== undefined ? { layer } : {}), compartments: [{ lines: [{ text: `${id}: int` }] }] })), edges: edges.map(([from, to, kind, label]) => ({ from, to, kind, ...(label ? { label } : {}) })) },
});

describe("layout/classes", () => {
  test("a parent or an interface stands before who implements it; an owner before what it owns: left of it, or above it down the page", () => {
    const figure = classes([["kid"], ["base"], ["part"]], [["kid", "base", "extends"], ["kid", "part", "owns"]]);
    const { resolved, laid } = lay(figure);
    assert.deepEqual(problems(laid, resolved), []);
    assert.ok(laid.parts.base.box[0] + laid.parts.base.box[2] < laid.parts.kid.box[0]);
    assert.ok(laid.parts.kid.box[0] + laid.parts.kid.box[2] < laid.parts.part.box[0]);
    assert.equal(lineOf(laid, "/network/edges#0").end, "hollow-triangle");
    assert.equal(lineOf(laid, "/network/edges#1").start, "diamond");
    const down = lay({ ...figure, network: { ...figure.network, direction: "down" } });
    assert.deepEqual(problems(down.laid, down.resolved), []);
    assert.ok(down.laid.parts.base.box[1] + down.laid.parts.base.box[3] < down.laid.parts.kid.box[1]);
    assert.ok(down.laid.parts.kid.box[1] + down.laid.parts.kid.box[3] < down.laid.parts.part.box[1]);
  });

  test("a written layer is kept, and the written order breaks a tie in a layer", () => {
    const { laid } = lay(classes([["c", 0], ["a", 0], ["b", 1]], [["a", "b", "uses"], ["c", "b", "uses"]]));
    assert.ok(laid.parts.c.box[1] < laid.parts.a.box[1]);
    assert.ok(laid.parts.a.box[0] < laid.parts.b.box[0]);
  });

  test("the order inside a layer is the engine's, so lines cross least (figure.json layout.classes)", () => {
    // d and c share a layer below a and b. Written c then d, but a owns d and b owns c: d stands first.
    const { resolved, laid } = lay(classes([["a"], ["b"], ["c"], ["d"]], [["a", "d", "owns"], ["b", "c", "owns"]]));
    assert.deepEqual(problems(laid, resolved), []);
    assert.equal(laid.parts.c.box[0], laid.parts.d.box[0]);
    assert.ok(laid.parts.a.box[1] < laid.parts.b.box[1]);
    assert.ok(laid.parts.d.box[1] < laid.parts.c.box[1]);
    // Owned by one class, nothing chooses between them: they keep the order written.
    const tie = lay(classes([["a"], ["c"], ["d"]], [["a", "c", "owns"], ["a", "d", "owns"]]));
    assert.ok(tie.laid.parts.c.box[1] < tie.laid.parts.d.box[1]);
  });

  test("a relation inside a layer runs straight between neighbours and past the layer beyond others", () => {
    // Across the page a layer is a column: straight is upright, and past it is to its right.
    const level = (line) => line.pts.length === 2 && line.pts[0][0] === line.pts[1][0];
    const bottomOf = (laid, keys) => Math.max(...keys.map((k) => laid.parts[k].box[0] + laid.parts[k].box[2]));
    // Written a, b, c with a joined to both: the engine stands c beside a, so both run level.
    const two = lay(classes([["a", 0], ["b", 0], ["c", 0]], [["a", "b", "uses", "near"], ["a", "c", "knows", "far"]]));
    assert.deepEqual(problems(two.laid, two.resolved), []);
    assert.ok(level(lineOf(two.laid, "/network/edges#0")) && level(lineOf(two.laid, "/network/edges#1")));
    // a joined to three: two stand beside it and run level; the third runs under the layer.
    const three = lay(classes([["a", 0], ["b", 0], ["c", 0], ["d", 0]], [["a", "b", "uses", "one"], ["a", "c", "knows", "two"], ["a", "d", "uses", "three"]]));
    assert.deepEqual(problems(three.laid, three.resolved), []);
    const lines = [0, 1, 2].map((i) => lineOf(three.laid, `/network/edges#${i}`));
    const bottom = bottomOf(three.laid, ["a", "b", "c", "d"]);
    assert.equal(lines.filter(level).length, 2);
    assert.equal(lines.filter((l) => Math.max(...l.pts.map((p) => p[0])) > bottom).length, 1);
  });

  test("lines are right-angled, and every made-up diagram is clean", () => {
    // With groups a made-up diagram runs down; without them, across.
    const ungrouped = (f) => ({ ...f, network: { ...f.network, groups: [], nodes: f.network.nodes.map(({ group, ...n }) => n) } });
    for (let seed = 1; seed <= 80; seed += 1) {
      const { resolved, laid } = lay(seed > 40 ? ungrouped(madeUp("classes", seed - 40)) : madeUp("classes", seed));
      assert.deepEqual(problems(laid, resolved), [], `${seed}`);
      for (const it of laid.items.filter((i) => i.t === "line" && i.part.startsWith("/network/edges"))) {
        it.pts.slice(1).forEach((q, i) => assert.ok(Math.abs(it.pts[i][0] - q[0]) < 0.01 || Math.abs(it.pts[i][1] - q[1]) < 0.01, `${seed}`));
      }
    }
  });

  const exe = python();
  test("no wider than the chapters' layout by more than 20%, both with Python's fixed widths", { skip: exe ? false : "no Python on this machine" }, () => {
    // Compared down the page, as the chapters' layout draws them.
    const down = (f) => ({ ...f, network: { ...f.network, direction: "down" } });
    const figures = [...networkFixtures().map((r) => r.figure), ...writtenNetworkExamples()].filter((f) => f.network.style === "classes").map(down);
    // Made-up figures the chapters' layout can take (it needs every label to differ), enough for thirty comparisons.
    for (let seed = 1, taken = 0; taken < 90 && seed <= 300; seed += 1) {
      const figure = madeUp("classes", seed);
      if (pythonJob(figure)) {
        figures.push(down(figure));
        taken += 1;
      }
    }
    const rows = widthsAgainstPython(exe, figures);
    assert.ok(rows.length >= 30);
    // The system look's boxes keep more room round their words than the chapters' did, so 20% here.
    for (const [id, ours, theirs] of rows) assert.ok(ours <= theirs * 1.2, `${id}: ${ours} against ${theirs}`);
  });
});

describe("a class diagram's map, and a wide page", () => {
  const diagram = (id) => ({ format: 1, id, made: "writer", form: "network", title: "The shop's classes", reveal: [{ id: "all", role: "answer" }],
    network: { style: "classes", nodes: ["Front", "Shop", "Shelf", "Book"].map((label, layer) => ({ id: label.toLowerCase(), label, note: "what it is for", layer })),
      edges: [["front", "shop"], ["shop", "shelf"], ["shelf", "book"]].map(([from, to]) => ({ from, to, kind: "owns", label: "keeps every one of them" })) } });
  const lay = (id, more = {}) => {
    const resolved = resolveWritten(diagram(id));
    return layout([resolved], { room: "page", plan: planOf(resolved), ...more });
  };
  const words = (laid) => laid.items.filter((it) => it.t === "text").map((it) => it.text);
  const size = (laid) => ["x", "y"].map((k, i) => Math.max(...laid.items.map((it) => (it.pts ? Math.max(...it.pts.map((p) => p[i])) : it[k] + (it[i ? "h" : "w"] ?? 0)))));

  test("the map goes up with no title, the diagram with its own", () => {
    assert.ok(words(lay("classes")).includes("The shop's classes"));
    assert.ok(!words(lay("classes-map")).includes("The shop's classes"));
  });

  test("a wide page keeps the diagram left to right; the text's column turns it down", () => {
    const [w, h] = size(lay("classes"));
    const [wide, low] = size(lay("classes", { wide: true }));
    assert.ok(h > w && wide > low && low < h, `${w} by ${h}, wide ${wide} by ${low}`);
  });
});
