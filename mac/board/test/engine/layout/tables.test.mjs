// Tests of src/engine/layout/tables.js (package P7).

import assert from "node:assert/strict";
import { describe, test } from "node:test";

import { figure as FORMAT } from "../../../src/engine/formats.js";
import STYLE from "../../../src/engine/layout/style.json" with { type: "json" };
import { layFor, layout } from "../../../src/engine/layout/index.js";
import { itemBounds, union } from "../../../src/engine/layout/frame.js";
import { measure } from "../../../src/engine/layout/measure.js";
import { ROOMS, madeUp, planOf, problems, resolveWritten } from "./network-kit.mjs";

describe("layout/tables", () => {
  test("tables read in the order written, row by row, as many to a row as the room's width holds, drawn", () => {
    for (let seed = 1; seed <= 25; seed += 1) {
      const figure = madeUp("tables", seed);
      const resolved = resolveWritten(figure);
      for (const room of ROOMS) {
        const laid = layout([resolved], { room, plan: planOf(resolved) });
        assert.deepEqual(problems(laid, resolved), [], `${seed} ${room}`);
        const boxes = figure.network.nodes.map((n) => laid.parts[n.id].box);
        for (let i = 1; i < boxes.length; i += 1) {
          const [p, q] = [boxes[i - 1], boxes[i]];
          const sameRow = Math.abs(p[1] - q[1]) < 0.5;
          assert.ok(sameRow ? q[0] > p[0] : q[1] > p[1], `${seed} ${room}: ${i}`);
        }
        const rows = new Set(boxes.map((b) => b[1])).size;
        const wide = FORMAT.limits.list.find((l) => l.id === "width")[room] - 2 * STYLE.markRoom;
        if (rows > 1) {
          // One more to a row would not have fitted: its columns, each as wide as its widest table, pass the room.
          const first = boxes.filter((b) => Math.abs(b[1] - boxes[0][1]) < 0.5).length;
          assert.ok(first >= 1);
          const more = first + 1;
          const columns = Array.from({ length: more }, (_, j) => Math.max(0, ...boxes.filter((_, i) => i % more === j).map((b) => b[2])));
          // Else they fitted counted with the plain gap, and drawn with the room their lines' words took they did not.
          if (columns.reduce((s, w) => s + w, 0) + STYLE.gap.table * first <= wide - 1) {
            const wider = layFor("tables")([resolved], { room, measure, style: STYLE, plan: planOf(resolved), layFor, inRow: more });
            const limit = FORMAT.limits.list.find((l) => l.id === "width")[room];
            // The rooms leave a table's example rows out, so a row of tables may also be refused for the height its lines take.
            const tall = FORMAT.limits.list.find((l) => l.id === "height")[room];
            const ink = union(wider.items.map(itemBounds));
            assert.ok(ink[2] > limit || (tall > 0 && ink[3] > tall), `${seed} ${room}`);
          }
        }
      }
    }
  });

  test("loops on one table stand apart, and no other line crosses them", () => {
    const cross = ([p, q], [r, s]) => {
      const d = (a, b, c) => (b[0] - a[0]) * (c[1] - a[1]) - (b[1] - a[1]) * (c[0] - a[0]);
      return d(p, q, r) * d(p, q, s) < 0 && d(r, s, p) * d(r, s, q) < 0;
    };
    const segs = (pts) => pts.slice(1).map((q, i) => [pts[i], q]);
    for (let seed = 1; seed <= 25; seed += 1) {
      const figure = madeUp("tables", seed);
      const net = figure.network;
      net.edges = net.edges.filter((e) => e.from !== e.to);
      net.nodes.forEach((node, i) => i % 2 === 0 && net.edges.push({ from: node.id, to: node.id, label: "one" }, { from: node.id, to: node.id }));
      const resolved = resolveWritten(figure);
      for (const room of ROOMS) {
        const laid = layout([resolved], { room, plan: planOf(resolved) });
        assert.deepEqual(problems(laid, resolved), [], `${seed} ${room}`);
        const lines = laid.items.filter((i) => i.t === "line" && i.part.startsWith("/network/edges"));
        const loops = lines.filter((l) => { const e = net.edges[Number(l.part.split("#")[1])]; return e.from === e.to; });
        for (const loop of loops) {
          for (const other of lines) {
            if (other === loop) continue;
            assert.ok(!segs(loop.pts).some((a) => segs(other.pts).some((b) => cross(a, b))), `${seed} ${room}: ${other.part} crosses the loop ${loop.part}`);
          }
        }
      }
    }
  });

  test("a line's one long word, which can't wrap, gets a gap wide enough for it", async () => {
    const { defectsOf } = await import("../../tools/defects.mjs");
    const word = "Internationalization";
    const table = (id) => ({ id, label: id, compartments: [{ columns: ["column", "type"], lines: [{ cells: ["id", "int"] }] }] });
    const figure = { format: 1, id: "probe", form: "network", made: "writer", title: "probe", network: { style: "tables", nodes: [table("a"), table("b")], edges: [{ from: "a", to: "b", label: word }] } };
    const resolved = resolveWritten(figure);
    for (const room of ROOMS) {
      const laid = layout([resolved], { room, plan: planOf(resolved) });
      assert.deepEqual(problems(laid, resolved), [], room);
      const found = defectsOf(laid).found.filter((f) => f.kind.startsWith("words-") || f.kind === "line-through-words");
      assert.deepEqual(found, [], room);
    }
  });

  test("a badge is drawn only when figure.json lists its word", () => {
    const words = FORMAT.open.badge.words;
    const lines = [...words, "a-word-no-list-has"].map((badge, i) => ({ text: `c${i}`, badge }));
    const resolved = resolveWritten({ format: 1, id: "made", form: "network", made: "writer", network: { style: "tables", nodes: [{ id: "t", compartments: [{ lines }] }], edges: [] } });
    const laid = layout([resolved], { room: "lesson", plan: planOf(resolved) });
    const texts = laid.items.filter((i) => i.t === "text").map((i) => i.text.toLowerCase());
    for (const word of words) assert.ok(texts.includes(word), word);
    assert.ok(!texts.includes("a-word-no-list-has"));
  });

  test("lines run with right angles and have no arrowheads", () => {
    for (let seed = 1; seed <= 25; seed += 1) {
      const resolved = resolveWritten(madeUp("tables", seed));
      const laid = layout([resolved], { room: "lesson", plan: planOf(resolved) });
      for (const it of laid.items.filter((i) => i.t === "line" && i.part.startsWith("/network/edges"))) {
        assert.equal(it.end, null);
        it.pts.slice(1).forEach((q, i) => assert.ok(Math.abs(it.pts[i][0] - q[0]) < 0.01 || Math.abs(it.pts[i][1] - q[1]) < 0.01, `${seed}`));
      }
    }
  });
});
