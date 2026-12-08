// Tests of the network layouts as a whole and of what they share (package P7): every network
// fixture, every written network example and a seeded draw of made-up networks lay out in every room
// to a valid Laid that passes the check and the layouts' own geometric checks.

import assert from "node:assert/strict";
import { describe, test } from "node:test";

import STYLE from "../../../src/engine/layout/style.json" with { type: "json" };
import { figure as FORMAT } from "../../../src/engine/formats.js";
import { check } from "../../../src/engine/layout/check.js";
import { layout } from "../../../src/engine/layout/index.js";
import { measure } from "../../../src/engine/layout/measure.js";
import { Placer, assignTracks, besideLine, endsOf, nodeLook, readNetwork, segmentHits, straighten } from "../../../src/engine/layout/network.js";
import { IDS, validator } from "../validate.mjs";
import { defectsOf } from "../../tools/defects.mjs";
import { ROOMS, madeUp, networkFixtures, planOf, problems, resolveWritten, writtenNetworkExamples } from "./network-kit.mjs";

const { validate } = validator();
const STYLES = FORMAT.closed.networkStyle;

/** Whether a Laid is wider or taller than formats/figure.json lets a room draw (a page height of 0 is no limit). */
function overRoom(laid, room) {
  const wide = FORMAT.limits.list.find((l) => l.id === "width")[room];
  const tall = FORMAT.limits.list.find((l) => l.id === "height")[room];
  return laid.width > wide || (tall > 0 && laid.height > tall);
}
const ctx = { measure, style: STYLE };

/** Lays out `resolved` in `room` and asserts everything a Laid of a network must be. */
function laysOutClean(resolved, room, what) {
  const laid = layout([resolved], { room, plan: planOf(resolved) });
  assert.ok(!laid.refuse, `${what}: refused ${JSON.stringify(laid.refuse)}`);
  assert.deepEqual(validate(IDS.laid, laid), [], what);
  assert.deepEqual(problems(laid, resolved), [], `${what} in ${room}`);
  assert.deepEqual(check(laid, [], room).filter((p) => p.code !== "too-big"), [], `${what}: check in ${room}`);
  return laid;
}

describe("network layouts", () => {
  test("every network fixture lays out clean in every room", () => {
    const fixtures = networkFixtures();
    assert.ok(fixtures.length >= STYLES.length);
    for (const resolved of fixtures) for (const room of ROOMS) laysOutClean(resolved, room, resolved.figure.id);
  });

  test("every written network example lays out clean in every room", () => {
    for (const figure of writtenNetworkExamples()) {
      const resolved = resolveWritten(figure);
      for (const room of ROOMS) laysOutClean(resolved, room, figure.id);
    }
  });

  test("a seeded draw of made-up networks of every style lays out clean in every room", () => {
    for (const style of STYLES) {
      for (let seed = 1; seed <= 30; seed += 1) {
        const resolved = resolveWritten(madeUp(style, seed));
        for (const room of ROOMS) laysOutClean(resolved, room, `${style} ${seed}`);
      }
    }
  });

  test("a line's words wrap at the edge width, sit on no line and are nearer their own line than any other", () => {
    for (const style of STYLES) {
      for (let seed = 1; seed <= 40; seed += 1) {
        const resolved = resolveWritten(madeUp(style, seed));
        const laid = layout([resolved], { room: "lesson", plan: planOf(resolved) });
        const { found } = defectsOf(laid);
        assert.deepEqual(found.filter((f) => f.kind === "label-nearer-other" || f.kind === "line-through-words"), [], `${style} ${seed}`);
        const edgeWords = laid.items.filter((it) => it.t === "text" && it.part.includes("/network/edges"));
        for (const it of edgeWords) assert.ok(it.w <= STYLE.wrap.edge + 0.01 || !it.text.includes(" "), `${style} ${seed}: ${it.text}`);
      }
    }
  });

  test("the reveal order holds: each step shows only its own group's items", () => {
    for (const resolved of [...networkFixtures(), ...writtenNetworkExamples().map(resolveWritten)]) {
      const laid = layout([resolved], { room: "lesson", plan: planOf(resolved) });
      const groupOf = new Map(resolved.parts.map((p) => [p.key, p.group]));
      laid.reveal.forEach((step, gi) => step.forEach((i) => assert.equal(groupOf.get(laid.items[i].part), gi, resolved.figure.id)));
    }
  });

  test("a part with no value holds its slot and draws nothing", () => {
    for (const style of STYLES) {
      const resolved = resolveWritten(madeUp(style, 3, { nodes: 5 }));
      const node = resolved.parts.find((p) => p.kind === "node");
      node.absent = true;
      const laid = layout([resolved], { room: "lesson", plan: planOf(resolved) });
      assert.deepEqual(validate(IDS.laid, laid), [], style);
      assert.deepEqual(laid.parts[node.key].items, [], style);
      assert.ok(laid.parts[node.key].box[2] > 0, style);
    }
  });

  test("a network at the list limit lays out without a refusal, and the sizes rooms take are reported", (t) => {
    const most = FORMAT.limits.general.list;
    const sizes = {};
    for (const style of STYLES) {
      for (const count of [6, 12, most]) {
        const resolved = resolveWritten(madeUp(style, 11, { nodes: count, edges: count }));
        for (const room of ROOMS) {
          const laid = layout([resolved], { room, plan: planOf(resolved) });
          assert.deepEqual(validate(IDS.laid, laid), [], `${style} ${count}`);
          sizes[`${style} ${count} ${room}`] = `${Math.round(laid.width)}x${Math.round(laid.height)}${overRoom(laid, room) ? " too big" : ""}`;
        }
      }
    }
    t.diagnostic(JSON.stringify(sizes));
  });

  test("too-big under the shipped measure is counted per room, not gated", (t) => {
    const counts = {};
    for (const style of STYLES) {
      for (let seed = 1; seed <= 20; seed += 1) {
        const resolved = resolveWritten(madeUp(style, seed));
        for (const room of ROOMS) {
          const laid = layout([resolved], { room, plan: planOf(resolved) });
          counts[`${style} ${room}`] = (counts[`${style} ${room}`] ?? 0) + (overRoom(laid, room) ? 1 : 0);
        }
      }
    }
    t.diagnostic(`too big of 20 per style: ${JSON.stringify(counts)}`);
  });
});

describe("network.js", () => {
  test("readNetwork joins nodes, compartments, lines, edges and groups to their part keys", () => {
    for (const resolved of networkFixtures()) {
      const model = readNetwork(resolved);
      const keys = new Set(resolved.parts.map((p) => p.key));
      for (const n of model.nodes) {
        assert.ok(keys.has(n.key));
        for (const c of n.compartments) {
          assert.ok(keys.has(c.key));
          for (const l of c.lines) assert.ok(keys.has(l.key));
        }
      }
      for (const e of model.edges) assert.ok(keys.has(e.key));
      for (const g of model.groups) assert.ok(keys.has(g.key));
    }
  });

  test("every text of a node fits its box, whatever its kind", () => {
    for (const kind of FORMAT.open.nodeKind.words) {
      const resolved = resolveWritten({ format: 1, id: "one", form: "network", made: "writer", network: { style: "free", nodes: [{ id: "a", label: "a longer label of several words that wraps", kind, value: "7", note: "a note" }] } });
      const model = readNetwork(resolved);
      const look = nodeLook(model.nodes[0], ctx);
      assert.ok(look.box[0] >= 0 && look.box[1] >= 0 && look.box[0] + look.box[2] <= look.w && look.box[1] + look.box[3] <= look.h, kind);
      const laid = layout([resolved], { room: "page", plan: planOf(resolved) });
      assert.deepEqual(problems(laid, resolved), [], kind);
    }
  });

  test("ends follow the style: arrows when directed, the kind's ends in classes", () => {
    assert.deepEqual(endsOf({}, "system", true), { start: null, end: "arrow", dash: undefined });
    assert.deepEqual(endsOf({}, "free", false), { start: null, end: null, dash: undefined });
    assert.equal(endsOf({ async: true }, "system", true).dash, "dashed");
    for (const kind of FORMAT.open.edgeKind.words) {
      const ends = endsOf({ kind }, "classes", true);
      assert.ok(ends.start !== null || ends.end !== null, kind);
    }
    assert.deepEqual(endsOf({ kind: "a-word-no-list-has" }, "classes", true), { start: null, end: "arrow", dash: undefined });
  });

  test("the placer keeps words off boxes, off other words and off lines while it can", () => {
    const placer = new Placer();
    placer.block([0, 0, 100, 100]);
    placer.lines(1, [[150, 0], [150, 200]]);
    const size = { w: 30, h: 20 };
    const got = placer.place(2, size, besideLine([[150, 0], [150, 200]], size, 6));
    assert.ok(got.clean);
    const rect = [got.at[0], got.at[1], 30, 20];
    assert.ok(!segmentHits([[150, 0], [150, 200]], rect));
    assert.ok(rect[0] >= 100 || rect[1] >= 100);
    const again = placer.place(3, size, [[got.at[0] + 15, got.at[1] + 10]]);
    assert.ok(!again.clean);
  });

  test("straighten keeps only corners", () => {
    assert.deepEqual(straighten([[0, 0], [0, 5], [0, 10], [10, 10], [10, 10]]), [[0, 0], [0, 10], [10, 10]]);
  });

  test("runs in one gap take tracks in the order that crosses fewest of each other's uprights", () => {
    // Two lines fanning right from one box: the one leaving further right goes nearer, or the other's
    // upright would cross it; fanning left, the one leaving further left goes nearer.
    const right = [
      { lo: 0, hi: 100, key: "a", up: [0], down: [100] },
      { lo: 20, hi: 120, key: "b", up: [20], down: [120] },
    ];
    const r = assignTracks(right, 16).tracks;
    assert.ok(r.get("b") < r.get("a"));
    const left = [
      { lo: 0, hi: 100, key: "a", up: [100], down: [0] },
      { lo: 20, hi: 120, key: "b", up: [120], down: [20] },
    ];
    const l = assignTracks(left, 16).tracks;
    assert.ok(l.get("a") < l.get("b"));
  });

  test("of the places clear of every line, words take the one most open beside their own line", () => {
    const placer = new Placer(8);
    // Two level lines 40 apart; words for the upper one fit over it or between the two.
    placer.lines("upper", [[0, 100], [200, 100]]);
    placer.lines("lower", [[0, 140], [200, 140]]);
    const got = placer.place("upper", { w: 60, h: 20 }, [[100, 120], [100, 84]]);
    assert.deepEqual(got.at, [70, 74]);
    assert.equal(got.clean, true);
  });
});

