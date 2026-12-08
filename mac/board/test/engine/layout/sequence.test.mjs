// Tests of src/engine/layout/sequence.js (package P5).

import assert from "node:assert/strict";
import { spawnSync } from "node:child_process";
import path from "node:path";
import { describe, test } from "node:test";

import { figure as FIGURE } from "../../../src/engine/formats.js";
import { layout, moduleFor } from "../../../src/engine/layout/index.js";
import { union } from "../../../src/engine/layout/frame.js";
import STYLE from "../../../src/engine/layout/style.json" with { type: "json" };
import { IDS, validator } from "../validate.mjs";
import { ROOT, fits, fixedMeasure, planOf, problems, sharedTests, sources, word, written } from "./layout-b.mjs";

const { validate } = validator();
const ROOMS = ["page", "lesson", "interview"];
const lay = (resolved, room = "lesson", extra = {}) => layout([resolved], { room, plan: planOf(resolved), ...extra });
const itemsOf = (laid, key, t) => laid.parts[key].items.map((i) => laid.items[i]).filter((it) => !t || it.t === t);
const msg = (j) => `/sequence/messages#${j}`;

/** A sequence of neutral words. */
function sequence(actors, messages, extra = {}) {
  return written({ id: "made-up", form: "sequence", title: "made up", sequence: { actors: actors.map((id) => ({ id, label: id })), messages, ...extra } });
}

await sharedTests("sequence", { describe, test, assert, layout, validate, IDS, FIGURE });

describe("sequence", () => {
  test("a sequence too wide for the room wraps its names and words and draws its actors closer until it fits, its text never smaller", () => {
    const names = Array.from({ length: 5 }, (_, i) => [word(i).repeat(6), word(i + 1).repeat(5), word(i + 2).repeat(6)].join(" "));
    const make = () => {
      const r = written({ id: "made-up", form: "sequence", title: "made up", sequence: { actors: names.map((n, i) => ({ id: `a${i}`, label: n })), messages: names.slice(1).map((_, i) => ({ from: `a${i}`, to: `a${i + 1}`, label: word(i).repeat(4) })) } });
      return r;
    };
    for (const room of ["lesson", "page"]) {
      const resolved = make();
      const laid = lay(resolved, room);
      const width = FIGURE.limits.list.find((l) => l.id === "width")[room];
      assert.ok(laid.inner[2] <= width - 2 * STYLE.markRoom + 0.5, `${room}: ${laid.inner[2]}`);
      assert.deepEqual(problems(laid, resolved), [], room);
      const texts = laid.items.filter((it) => it.t === "text");
      assert.ok(texts.every((it) => it.size >= STYLE.sizes.small), "no text below the engine's smallest size");
      assert.ok(texts.some((it) => it.part === "a0" && it.size === STYLE.sizes.words), "names keep their size");
    }
    // One that fits is drawn as before: one line a name.
    const small = sequence(["a", "b"], [{ from: "a", to: "b", label: "one" }]);
    assert.equal(lay(small).items.filter((it) => it.t === "text" && it.part === "a").length, 1);
  });

  test("actors stand in the order written and messages go down in theirs; same sits level", () => {
    const resolved = sequence(["a", "b", "c"], [
      { from: "a", to: "b", label: "one" },
      { from: "b", to: "c", label: "two" },
      { from: "a", to: "c", label: "three", same: true },
      { from: "c", to: "a", label: "four", reply: true },
    ]);
    const laid = lay(resolved);
    const xs = ["a", "b", "c"].map((k) => laid.parts[k].box[0]);
    assert.ok(xs[0] < xs[1] && xs[1] < xs[2]);
    const ys = [0, 1, 2, 3].map((j) => itemsOf(laid, msg(j), "line")[0].pts[0][1]);
    assert.ok(ys[0] < ys[1] && ys[1] === ys[2] && ys[2] < ys[3]);
  });

  test("a call has a filled head, a reply is dashed, a message nobody waits for has an open head, a lost one stops short with a cross", () => {
    const laid = lay(sequence(["a", "b"], [
      { from: "a", to: "b", label: "request" },
      { from: "b", to: "a", label: "reply", reply: true },
      { from: "a", to: "b", label: "later", async: true },
      { from: "a", to: "b", label: "gone", lost: true },
    ]));
    const [call, reply, later, gone] = [0, 1, 2, 3].map((j) => itemsOf(laid, msg(j), "line")[0]);
    assert.equal(call.end, "triangle");
    assert.equal(reply.end, "arrow");
    assert.equal(reply.dash, "dashed");
    assert.equal(later.end, "arrow");
    assert.equal(later.dash, undefined);
    // The cross is two strokes at the tip, which stops between lifelines, never on one.
    assert.ok(!gone.end);
    const strokes = itemsOf(laid, msg(3), "line").slice(1);
    assert.equal(strokes.length, 2);
    const tip = gone.pts[1][0];
    for (const s of strokes) assert.ok(Math.min(s.pts[0][0], s.pts[1][0]) < tip && tip < Math.max(s.pts[0][0], s.pts[1][0]));
    const middle = (box) => box[0] + box[2] / 2;
    const [a, b] = [middle(laid.parts.a.box), middle(laid.parts.b.box)];
    assert.ok(Math.abs(tip - (a + b) / 2) < 1, "a lost message stops halfway between its sender and its target");
    const words = itemsOf(laid, msg(3), "text")[0];
    assert.ok(words.y + words.h <= Math.min(...strokes.flatMap((s) => s.pts.map((p) => p[1]))), "the cross never strikes its words");
  });

  test("a message to oneself loops out and back, with its words beside the loop", () => {
    const resolved = sequence(["a", "b"], [{ from: "a", label: "think it over" }, { from: "a", to: "b", label: "tell" }]);
    const laid = lay(resolved);
    const loop = itemsOf(laid, msg(0), "line")[0];
    assert.equal(loop.pts.length, 4);
    assert.equal(loop.pts[0][1], loop.pts[1][1]);
    assert.ok(loop.pts[2][1] > loop.pts[1][1]);
    const words = itemsOf(laid, msg(0), "text")[0];
    assert.ok(words.x >= loop.pts[1][0]);
    assert.deepEqual(problems(laid, resolved), []);
  });

  test("a frame holds the messages that name it, with its kind and label", () => {
    const resolved = sequence(["a", "b", "c"], [
      { from: "a", to: "b", label: "before" },
      { from: "b", to: "c", label: "inside", frame: "f" },
      { from: "c", to: "b", label: "back", reply: true, frame: "f" },
      { from: "b", to: "a", label: "at the end", reply: true },
    ], { frames: [{ id: "f", label: "some time", kind: "loop" }] });
    const laid = lay(resolved);
    assert.deepEqual(problems(laid, resolved), []);
    const box = itemsOf(laid, "f", "box")[0];
    const inside = (it) => {
      const b = it.t === "line" ? union([[...it.pts[0], 0, 0], [...it.pts.at(-1), 0, 0]]) : [it.x, it.y, it.w, it.h];
      return b[0] >= box.x && b[1] >= box.y && b[0] + b[2] <= box.x + box.w && b[1] + b[3] <= box.y + box.h;
    };
    for (const j of [1, 2]) assert.ok(itemsOf(laid, msg(j)).filter((it) => it.t !== "box").every(inside), `message ${j} inside`);
    for (const j of [0, 3]) assert.ok(!itemsOf(laid, msg(j), "line").every(inside), `message ${j} outside`);
    assert.deepEqual(itemsOf(laid, "f", "text").map((t) => t.text), ["loop", "[some time]"]);
  });

  test("a busy bar shows with the message that opens it, and no lifeline runs through a bar", () => {
    const resolved = sequence(["a", "b"], [{ from: "a", to: "b", label: "request" }, { from: "b", to: "a", label: "done", reply: true }]);
    const laid = lay(resolved);
    assert.ok(itemsOf(laid, msg(0), "box").length >= 1);
    assert.deepEqual(problems(laid, resolved), []);
  });

  test("a busy bar runs unbroken from call to reply, and a message passing over it leaves it whole", () => {
    const resolved = sequence(["a", "b", "c"], [
      { from: "a", to: "b", label: "call" },
      { from: "b", to: "c", label: "ask" },
      { from: "c", to: "a", label: "notify", async: true },
      { from: "c", to: "b", label: "answer", reply: true },
      { from: "b", to: "a", label: "done", reply: true },
    ]);
    const laid = lay(resolved);
    assert.deepEqual(problems(laid, resolved), []);
    const x = laid.parts.b.box[0] + laid.parts.b.box[2] / 2;
    const bars = laid.items.filter((it) => it.t === "box" && it.part.startsWith("/sequence/messages") && Math.abs(it.x + it.w / 2 - x) < 0.5);
    assert.equal(bars.length, 1, "one bar for one busy time");
    const [call, done] = [0, 4].map((j) => itemsOf(laid, msg(j), "line")[0].pts[0][1]);
    assert.ok(bars[0].y <= call && bars[0].y + bars[0].h >= done, "from the call to the reply");
  });

  test("a message's words keep an arrowhead's length clear of its head, whichever way it points", () => {
    const laid = lay(sequence(["a", "b", "c"], [
      { from: "a", to: "b", label: "a long request that fills the gap" },
      { from: "b", to: "a", label: "already there, seq 42", reply: true },
      { from: "c", to: "a", label: "the missed message", reply: true },
    ]));
    for (const j of [0, 1, 2]) {
      const line = itemsOf(laid, msg(j), "line")[0];
      const [tip, from] = [line.pts.at(-1)[0], line.pts[0][0]];
      for (const t of itemsOf(laid, msg(j), "text")) {
        const near = tip > from ? tip - (t.x + t.w) : t.x - tip;
        assert.ok(near >= STYLE.line.arrow - 1e-6, `message ${j}: words ${near} px from the tip`);
      }
    }
  });

  test("a lifeline is cut where words stand on it, and a frame closes clear of its last bar", () => {
    const resolved = sequence(["a", "b", "c"], [
      { from: "a", to: "c", label: "goes over b" },
      { from: "a", to: "b", label: "inside", frame: "f" },
      { from: "b", to: "a", label: "back", reply: true, frame: "f" },
    ], { frames: [{ id: "f", label: "a label long enough to pass the next lifeline", kind: "opt" }] });
    const laid = lay(resolved);
    assert.deepEqual(problems(laid, resolved), []);
    const words = laid.items.filter((it) => it.t === "text" && (it.part === msg(0) || it.part === "f"));
    const lifelines = laid.items.filter((it) => it.t === "line" && it.dash === "dashed" && ["a", "b", "c"].includes(it.part));
    for (const w of words) {
      for (const l of lifelines) {
        const x = l.pts[0][0];
        const [y0, y1] = [l.pts[0][1], l.pts[1][1]];
        const crosses = w.x < x && x < w.x + w.w && y0 < w.y + w.h && y1 > w.y;
        assert.ok(!crosses, `the lifeline of ${l.part} runs through "${w.text}"`);
      }
    }
    const box = itemsOf(laid, "f", "box")[0];
    const bars = laid.items.filter((it) => it.t === "box" && it.part.startsWith("/sequence/messages"));
    for (const b of bars.filter((b) => b.y < box.y + box.h && b.y + b.h > box.y)) assert.ok(b.y + b.h < box.y + box.h, "a bar inside the frame ends above its bottom");
  });

  test("numbered messages carry their numbers", () => {
    const laid = lay(sequence(["a", "b"], [{ from: "a", to: "b", label: "one" }, { from: "b", to: "a", label: "two" }], { numbered: true }));
    assert.equal(itemsOf(laid, msg(1), "text")[0].text, "2. two");
  });

  test("an absent message holds its row and draws nothing", () => {
    const resolved = sequence(["a", "b"], [{ from: "a", to: "b", label: "one" }, { from: "b", to: "a", label: "two" }, { from: "a", to: "b", label: "three" }]);
    resolved.parts.find((p) => p.key === msg(1)).absent = true;
    const laid = lay(resolved);
    assert.deepEqual(laid.parts[msg(1)].items, []);
    assert.ok(itemsOf(laid, msg(2), "line")[0].pts[0][1] > itemsOf(laid, msg(0), "line")[0].pts[0][1] + STYLE.gap.message);
  });

  test("at its limits in each room: laid out without a fault, its size reported", (t) => {
    const most = FIGURE.limits.general.list;
    for (const room of ROOMS) {
      const actors = Array.from({ length: 8 }, (_, i) => word(i));
      const shapes = {
        [`${most} messages among 4`]: sequence(actors.slice(0, 4), Array.from({ length: most }, (_, j) => ({ from: actors[j % 4], to: actors[(j + 1 + (j % 3)) % 4], label: `${word(j)} ${word(j + 1)}`, ...(j % 5 === 4 ? { reply: true } : {}) }))),
        "8 actors": sequence(actors, actors.slice(1).map((to, j) => ({ from: actors[j], to, label: word(j) }))),
      };
      for (const [name, resolved] of Object.entries(shapes)) {
        const laid = lay(resolved, room);
        assert.deepEqual(validate(IDS.laid, laid), [], name);
        assert.deepEqual(problems(laid, resolved), [], `${name} ${room}`);
        t.diagnostic(`sequence, ${name}: ${fits(FIGURE, laid, room).line}`);
      }
    }
  });
});

// The reading pages' own layout of a sequence, with the same rules and its own fixed-width
// measure: the same actors and messages, in the same order, and the width within a tenth.
describe("sequence, beside the reading pages' layout", () => {
  // Python's constants, as a style and a measure: names are 6.6 a character and wrap at 12,
  // a message's words 6.25 a character; a box is at least 84 wide with 11 each side; neighbours
  // keep 16; a message's words need 22 more than their width and a loop to oneself 40.
  const style = structuredClone(STYLE);
  Object.assign(style.gap, { actor: 16, label: 8 });
  style.min.actor = [84, 40];
  style.min.dot = [9, 9];
  style.pad.box = [11, 6];
  style.wrap.label = 12 * 6.6;
  style.wrap.message = 1e9;
  style.line.loop = 31.5;
  const measure = fixedMeasure({ [style.sizes.words]: 6.6, [style.sizes.label]: 6.25 });
  const SCRIPT = [
    "import json, re, sys",
    `sys.path.insert(0, ${JSON.stringify(path.join(ROOT, "jobs/verify"))})`,
    "import sd_figures as figs",
    "out = []",
    "for case in json.load(sys.stdin):",
    "    svg = figs.sequence_svg(case['actors'], case['messages'], 'x')",
    "    width = float(re.search(r'viewBox=\"0 0 ([0-9.]+) ', svg).group(1))",
    "    actors = [float(x) for x in re.findall(r'<rect class=\"actor\" x=\"([-0-9.]+)\"', svg)]",
    "    rows = []",
    "    for line, loop in re.findall(r'class=\"link[^\"]*\" (?:x1=\"[-0-9.]+\" y1=\"([-0-9.]+)\"|d=\"M[-0-9.]+ ([-0-9.]+))', svg):",
    "        rows.append(float(line) if line else float(loop) + 8)",
    "    out.append({'width': width, 'actors': actors, 'rows': rows})",
    "print(json.dumps(out))",
  ].join("\n");

  const cases = sources().filter(({ resolved }) => moduleFor(resolved.figure) === "sequence");
  const python = process.env.PYTHON ?? "python3";
  const probe = spawnSync(python, ["-c", "import sys"], { encoding: "utf8" });

  test("every sequence the tests reach", { skip: probe.status !== 0 && `no ${python} here` }, () => {
    assert.ok(cases.length > 0);
    const input = cases.map(({ resolved }) => {
      const seq = resolved.figure.sequence;
      return {
        actors: seq.actors.map((a) => ({ id: a.id, label: a.label ?? a.id })),
        messages: seq.messages.map((m, j) => ({
          from: m.from,
          ...(m.to ? { to: m.to } : {}),
          label: m.label,
          ...(m.reply ? { reply: true } : {}),
          ...(m.async ? { async: true } : {}),
          ...(m.lost ? { fail: true } : {}),
          ...(m.frame ? { group: m.frame } : {}),
          ...(seq.numbered ? { number: j + 1 } : {}),
        })),
      };
    });
    const run = spawnSync(python, ["-c", SCRIPT], { input: JSON.stringify(input), encoding: "utf8" });
    assert.equal(run.status, 0, run.stderr);
    const theirs = JSON.parse(run.stdout);
    // Where each comes in its row's order, ties in the order written.
    const ranks = (ys) => ys.map((y, i) => [y, i]).sort((a, b) => a[0] - b[0] || a[1] - b[1]).map(([, i]) => i);
    cases.forEach(({ label, resolved }, k) => {
      const laid = lay(resolved, "page", { style, measure });
      const actorParts = resolved.parts.filter((p) => p.kind === "actor");
      const messageParts = resolved.parts.filter((p) => p.kind === "message");
      assert.equal(theirs[k].actors.length, actorParts.length, `${label}: they draw every actor`);
      assert.equal(theirs[k].rows.length, messageParts.length, `${label}: they draw every message`);
      for (const p of actorParts.filter((a) => !a.absent)) assert.ok(laid.parts[p.key].items.some((i) => ["box", "pic"].includes(laid.items[i].t)), `${label}: actor ${p.key} is drawn`);
      const ours = actorParts.map((p) => laid.parts[p.key].box[0]);
      assert.deepEqual(ranks(ours), ranks(theirs[k].actors), `${label}: actors in the same order`);
      const rows = messageParts.map((p) => {
        const line = laid.parts[p.key].items.map((i) => laid.items[i]).find((it) => it.t === "line");
        assert.ok(p.absent || line, `${label}: message ${p.key} has a line`);
        return line?.pts[0][1];
      });
      const shown = messageParts.map((_, j) => j).filter((j) => !messageParts[j].absent);
      assert.deepEqual(ranks(shown.map((j) => rows[j])), ranks(shown.map((j) => theirs[k].rows[j])), `${label}: messages in the same order`);
      const body = union(resolved.parts.filter((p) => p.kind === "actor" || p.kind === "message").map((p) => laid.parts[p.key].box));
      const pad = 8;
      const width = theirs[k].width - 2 * pad;
      // What fits the page is drawn as the reading pages draw it. What doesn't is drawn more
      // compactly (names and words wrapped, actors closer) when that fits, so narrower than theirs;
      // when nothing fits, as they draw it.
      const budget = FIGURE.limits.list.find((l) => l.id === "width").page - 2 * style.markRoom;
      const same = Math.abs(body[2] - width) <= width / 10;
      if (width <= budget) assert.ok(same, `${label}: width ${body[2]} against ${width}`);
      // Compact, never shrunk: the steps wrap words and close the room between actors, so the
      // drawing keeps at least half the reading page's width.
      else assert.ok(same || (body[2] < width && body[2] >= width / 2 && laid.inner[2] <= budget + 0.5), `${label}: width ${body[2]} against ${width}, room ${budget}`);
    });
  });
});
