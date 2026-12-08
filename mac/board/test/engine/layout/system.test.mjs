// Tests of src/engine/layout/system.js: the system look.

import assert from "node:assert/strict";
import { describe, test } from "node:test";

import { check, roomSize } from "../../../src/engine/layout/check.js";
import { layout } from "../../../src/engine/layout/index.js";
import { readNetwork } from "../../../src/engine/layout/network.js";
import { accented, laneOf, roleOf } from "../../../src/engine/layout/system.js";
import { planOf, resolveWritten } from "./network-kit.mjs";

const lay = (figure, room = "lesson") => {
  const resolved = resolveWritten(figure);
  return { resolved, laid: layout([resolved], { room, plan: planOf(resolved) }) };
};
const system = (nodes, edges, more = {}) => ({
  format: 1,
  id: "made",
  form: "network",
  made: "writer",
  network: { style: "system", nodes: nodes.map(([id, kind, extra]) => ({ id, label: id, kind, ...extra })), edges: edges.map(([from, to, label, extra]) => ({ from, to, ...(label ? { label } : {}), ...extra })), ...more },
});
const middle = (box) => [box[0] + box[2] / 2, box[1] + box[3] / 2];

// A small design: an app through a gateway, a writer and a reader, a queue and its consumer, three stores.
const design = system(
  [["app", "client"], ["gw", "edge"], ["posts", "service", { lane: "write" }], ["feed", "service", { lane: "read", note: "builds a page" }], ["log", "queue"], ["fan", "worker"], ["db", "database"], ["cache", "cache"], ["files", "storage"]],
  [["app", "gw", "HTTPS"], ["gw", "posts", "post"], ["gw", "feed", "read"], ["posts", "db", "save"], ["posts", "log", "events", { async: true }], ["log", "fan", null, { async: true }], ["fan", "cache", "insert"], ["fan", "files", "copy"], ["feed", "cache", "ids"], ["feed", "db", "bodies"]],
);

describe("layout/system", () => {
  test("every kind has its tier, and an unknown kind is a caller", () => {
    assert.deepEqual(["client", "edge", "database", "storage", "cache", "search", "queue", "external", "service", "worker", "gizmo"].map(roleOf), ["entry", "entry", "store", "store", "store", "store", "queue", "external", "caller", "caller", "caller"]);
  });

  test("a lane written wins; without one a queue's consumer writes and a caller that only names its reads reads", () => {
    const fig = system(
      [["a", "service", { lane: "read" }], ["b", "service"], ["c", "worker"], ["q", "queue"], ["d", "database"], ["e", "service"], ["f", "service"]],
      [["a", "d", "save"], ["b", "d", "bodies"], ["q", "c"], ["c", "d"], ["e", "d", "write"], ["b", "f", "rank"]],
    );
    const resolved = resolveWritten(fig);
    const model = readNetwork(resolved);
    const roles = model.nodes.map((n) => roleOf(n.node.kind));
    const lanes = laneOf(model, roles, model.edges);
    const lane = (id) => lanes.get(model.nodes.findIndex((n) => n.node.id === id));
    assert.equal(lane("a"), "read");
    assert.equal(lane("b"), "read");
    assert.equal(lane("c"), "write");
    assert.equal(lane("e"), "write");
    assert.equal(lane("f"), "read", "called only by a reader");
  });

  test("read left to right: the client, the gateway, then each service before what it calls; writers over readers", () => {
    const { laid, resolved } = lay(design);
    assert.ok(laid.items.some((it) => it.sketch), "drawn in the system look");
    const at = (id) => middle(laid.parts[id].box);
    const left = (id) => laid.parts[id].box[0];
    const right = (id) => laid.parts[id].box[0] + laid.parts[id].box[2];
    assert.ok(right("app") < left("gw"), "the client leftmost");
    for (const id of ["posts", "feed"]) assert.ok(right("gw") < left(id), `${id} after the gateway`);
    for (const [from, to] of [["posts", "db"], ["feed", "db"], ["feed", "cache"], ["fan", "cache"], ["fan", "files"], ["log", "fan"]]) {
      assert.ok(at(to)[0] > at(from)[0], `${to} right of ${from}`);
    }
    assert.ok(at("log")[0] >= left("posts"), "the queue right of or under what feeds it");
    assert.ok(at("posts")[1] < at("feed")[1], "the writer over the reader");
    assert.deepEqual(check(laid, [], "lesson", resolved), []);
  });

  test("two lines between the same two nodes, opposite ways, are drawn as one with a head at each end", () => {
    const fig = system([["app", "client"], ["gw", "edge"], ["a", "service"], ["b", "service"]], [["app", "gw"], ["gw", "a"], ["a", "b", "ask"], ["b", "a", "answer"]]);
    const { laid } = lay(fig);
    const lines = laid.items.filter((it) => it.t === "line" && it.end && /edges#[23]$/.test(it.part) && it.role === "line");
    assert.equal(lines.length, 1);
    assert.equal(lines[0].start, "arrow");
    for (const word of ["ask", "answer"]) assert.ok(laid.items.some((it) => it.t === "text" && it.text === word), word);
  });

  test("a long row turns back under itself rather than leave the room; a system network may be wider than other figures", () => {
    const chain = ["s1", "s2", "s3", "s4", "s5", "s6", "s7", "s8", "s9", "s10"];
    const fig = system([["app", "client"], ["gw", "edge"], ...chain.map((id) => [id, "service"])], [["app", "gw"], ["gw", "s1"], ...chain.slice(1).map((id, i) => [chain[i], id])]);
    const { laid, resolved } = lay(fig);
    assert.ok(laid.items.some((it) => it.sketch), "still in the system look");
    assert.deepEqual(check(laid, [], "lesson", resolved), []);
    const ys = chain.map((id) => middle(laid.parts[id].box)[1]);
    assert.ok(Math.max(...ys) - Math.min(...ys) > 40, "on more than one row");
    assert.ok(roomSize("lesson", resolved).width > roomSize("lesson").width);
  });

  test("a network no try fits is still drawn in the system look, and the gate says it is too big", () => {
    const many = Array.from({ length: 40 }, (_, i) => `s${i}`);
    const fig = system([["app", "client"], ["gw", "edge"], ...many.map((id) => [id, "service"])], [["app", "gw"], ...many.map((id) => ["gw", id])]);
    const { laid, resolved } = lay(fig);
    assert.ok(laid.items.some((it) => it.sketch), "never drawn plain");
    assert.ok(check(laid, [], "lesson", resolved).some((p) => p.code === "too-big"));
  });

  test("lines are straight or right-angled, and each line's head points into the node it ends at", () => {
    const { laid, resolved } = lay(design);
    const nodes = design.network.nodes.map((n) => n.id);
    const keyOf = (id) => resolved.parts.find((p) => p.path === `/network/nodes/${nodes.indexOf(id)}`).key;
    design.network.edges.forEach((e, i) => {
      const key = resolved.parts.find((p) => p.path === `/network/edges/${i}`).key;
      const it = laid.items.find((x) => x.part === key && x.t === "line" && x.role === "line");
      if (!it) return; // drawn as its twin
      it.pts.slice(1).forEach((q, k) => assert.ok(Math.abs(it.pts[k][0] - q[0]) < 0.01 || Math.abs(it.pts[k][1] - q[1]) < 0.01));
      const [p, q] = it.pts.slice(-2);
      const l = Math.hypot(q[0] - p[0], q[1] - p[1]);
      const ahead = [q[0] + ((q[0] - p[0]) / l) * 10, q[1] + ((q[1] - p[1]) / l) * 10];
      const box = laid.parts[keyOf(e.to)].box;
      assert.ok(ahead[0] > box[0] && ahead[0] < box[0] + box[2] && ahead[1] > box[1] && ahead[1] < box[1] + box[3], `${e.from} to ${e.to}`);
    });
  });

  test("a note is a grey line under its name, and async lines are dashed with a key", () => {
    const { laid } = lay(design);
    assert.ok(laid.items.some((it) => it.t === "text" && it.text === "builds a page" && it.color === "grey" && it.font === "sketch"));
    assert.ok(laid.items.some((it) => it.t === "line" && it.dash === "dashed" && it.part !== "/title"));
    assert.ok(laid.items.some((it) => it.t === "text" && it.text === "async"));
  });

  test("a network with groups is laid out by the layered layout", () => {
    const fig = system([["a", "service"], ["b", "database"]], [["a", "b"]], { groups: [{ id: "g", label: "region", nodes: ["a", "b"] }] });
    const { laid } = lay(fig);
    assert.ok(!laid.items.some((it) => it.sketch));
  });

  test("the accent goes on the lines and words of the parts just shown, the rest stays in ink", () => {
    const { laid } = lay(design);
    const edgeKey = Object.keys(laid.parts).find((k) => laid.parts[k].items.some((i) => laid.items[i].t === "text" && laid.items[i].text === "save"));
    const lit = accented(laid, new Set([edgeKey]));
    const mine = lit.items.filter((it) => it.part === edgeKey);
    assert.ok(mine.some((it) => it.t === "line" && it.stroke === "accent"));
    assert.ok(mine.some((it) => it.t === "text" && it.color === "accent"));
    assert.ok(lit.items.filter((it) => it.part !== edgeKey).every((it) => it.stroke !== "accent" && it.color !== "accent"));
    assert.equal(lit.base, laid);
  });
});
