// Tests of test/tools/board-replay.mjs: which picture each cue gets, the index page, and, when a browser is here, a replay on
// the bundle on disk.

import assert from "node:assert/strict";
import { existsSync, mkdtempSync, readFileSync, rmSync, writeFileSync } from "node:fs";
import { tmpdir } from "node:os";
import path from "node:path";
import { describe, test } from "node:test";

import { findBrowser } from "./board-page.mjs";
import { hostCallText, indexHTML, plan, replay, verdictText } from "./board-replay.mjs";
import { summarize } from "./view-measure.mjs";

const FACTS = {
  kind: null, params: [], class: null, tables: [], example: null, tests: [], solutions: [], wrong: [], assumptions: [], formulas: [],
  stages: [], figures: [], pictures: [], views: { run: [], norun: [] }, see: null, put: null, data: null,
  has: { tests: false, estimates: false, figures: false, stages: false },
};
const OPEN = { v: 1, id: "c1", op: "open", room: "lesson", facts: FACTS, figures: [], values: {} };
const cueCall = (seq, ...verbs) => ({
  v: 1, id: `c${seq + 1}`, op: "cue", seq,
  tag: { text: `[BOARD ${verbs.join("; ")}]`, cues: verbs.map((v) => ({ verb: v.split(" ")[0], text: v, args: {} })) },
});
const cue = (order, t, text, more = {}) => ({ order, t, tag: `[BOARD ${text}]`, cue: text, verb: text.split(" ")[0], reader: "accepted", ...more });

describe("board replay", () => {
  test("a drawn cue takes its tag's picture; any other the board as it stood when it was read", () => {
    const calls = [{ request: OPEN }, { request: cueCall(1, "clear") }, { request: cueCall(2, "point a:0") }];
    const cues = [
      cue(1, 1, "clear", { seq: 1, drawnAt: 2 }),
      cue(2, 3, "array 1 2", { reader: "refused", code: "bad-format" }),
      cue(3, 4, "point a:0", { seq: 2, drawnAt: 5 }),
      cue(4, 6, "see b"),
    ];
    const { open, steps } = plan(calls, cues);
    assert.equal(open, OPEN);
    assert.deepEqual(
      steps.map((s) => (s.kind === "call" ? `call ${s.request.seq}${s.laser ? " laser" : ""}` : `cue ${s.cue.order} ${s.picture}`)),
      ["call 1", "cue 1 call-1", "cue 2 call-1", "call 2 laser", "cue 3 call-2", "cue 4 call-2"],
    );
  });

  test("calls no cue names are still made, in seq order", () => {
    const { steps } = plan([{ request: OPEN }, { request: cueCall(2, "clear") }, { request: cueCall(1, "clear") }], []);
    assert.deepEqual(steps.map((s) => s.request.seq), [1, 2]);
  });

  test("a run the app recorded (trace) is held where it was written, before the next tag", () => {
    const trace = { v: 1, id: "t1", op: "trace", run: { solution: "s", test: "given" } };
    const { steps } = plan([{ request: OPEN }, { request: cueCall(1, "clear") }, { request: trace }, { request: cueCall(2, "run s on given") }], []);
    assert.deepEqual(steps.map((s) => (s.kind === "call" ? `call ${s.request.seq}` : s.kind)), ["call 1", "trace", "call 2"]);
  });

  test("forget and args come in the order written, with the runs, each before the next tag", () => {
    const call = (id, extra) => ({ request: { v: 1, id, op: "trace", ...extra } });
    const { steps } = plan(
      [
        { request: OPEN },
        call("t1", { forget: "yours" }),
        call("t2", { run: { solution: "yours", test: "example-2" } }),
        { request: { v: 1, id: "a1", op: "args", cue: "try example-3" } },
        { request: cueCall(1, "run yours on example-2") },
        call("t3", { forget: "yours" }),
      ],
      [],
    );
    assert.deepEqual(steps.map((s) => (s.kind === "call" ? `call ${s.request.seq}` : `${s.kind} ${s.request.id}`)), ["trace t1", "trace t2", "args a1", "call 1", "trace t3"]);
  });

  test("a host call of live try is told in a line: held, refused, forgotten, and what try will run", () => {
    const run = { solution: "yours", test: "example-2" };
    assert.equal(hostCallText({ op: "trace", run }, { ok: true, held: { ok: true, steps: 2 } }), "trace yours on example-2: held, 2 steps");
    assert.equal(hostCallText({ op: "trace", run }, { ok: true, held: { ok: false, code: "unbound-name" } }), "trace yours on example-2: not held, unbound-name");
    assert.equal(hostCallText({ op: "trace", run }, { ok: false, error: { code: "bad-request" } }), "trace yours on example-2: bad-request");
    assert.equal(hostCallText({ op: "trace", forget: "yours" }, { ok: true }), "forget yours: done");
    assert.equal(hostCallText({ op: "args", cue: "try nums = 4 4" }, { ok: true, args: { ok: true, solution: "yours", test: "given", held: false } }), "args try nums = 4 4: yours on given");
  });

  test("a reply heard is made where it was written, before the next tag", () => {
    const reply = (n) => ({ v: 1, id: `r${n}`, op: "reply", reply: n });
    const { steps } = plan([{ request: OPEN }, { request: cueCall(1, "clear") }, { request: reply(1) }, { request: cueCall(2, "clear") }, { request: reply(2) }], []);
    assert.deepEqual(steps.map((s) => (s.kind === "reply" ? `reply ${s.request.reply}` : `call ${s.request.seq}`)), ["call 1", "reply 1", "call 2", "reply 2"]);
  });

  test("the index escapes what was said", () => {
    const html = indexHTML([{ ...cue(1, 61, "see <a>"), sentence: "x < y & z", picture: "cue-001.png", seq: 1, page: { ok: false, code: "bad-target", hint: "no <a>" } }], "t");
    assert.match(html, /x &lt; y &amp; z/);
    assert.match(html, /1:01/);
    assert.match(html, /the page refused it: bad-target \(no &lt;a&gt;\)/);
    assert.ok(!html.includes("<a>"));
    assert.equal(verdictText({ ok: true, did: "showed a" }), "the page drew it: showed a");
  });

  let browser = null;
  try {
    browser = findBrowser();
  } catch {}
  test("a run replays on the bundle on disk, a picture a cue", { skip: browser ? false : "no browser here", timeout: 60000 }, async () => {
    const dir = mkdtempSync(path.join(tmpdir(), "board-replay-test-"));
    try {
      const calls = [{ request: OPEN, response: null }, { request: cueCall(1, "clear"), response: null }];
      writeFileSync(path.join(dir, "board-calls.jsonl"), calls.map((c) => JSON.stringify(c)).join("\n") + "\n");
      const cues = [cue(1, 1, "clear", { seq: 1, drawnAt: 1, page: { ok: true } }), cue(2, 2, "nonsense", { reader: "refused", code: "bad-format" })];
      writeFileSync(path.join(dir, "cues.jsonl"), cues.map((c) => JSON.stringify(c)).join("\n") + "\n");
      const rows = await replay(dir, { browser });
      const out = path.join(dir, "board-pictures");
      for (const name of ["open.png", "call-1.png", "cue-001.png", "cue-002.png", "index.html", "index.json"]) assert.ok(existsSync(path.join(out, name)), name);
      assert.equal(rows.length, 2);
      assert.equal(rows[0].replayed.ok, true);
      assert.equal(rows[0].agrees, true);
      assert.equal(rows[1].replayed, null);
      const png = readFileSync(path.join(out, "cue-001.png"));
      assert.equal(png.readUInt32BE(16), 900, "the app's board width");
      assert.equal(png.readUInt32BE(20), 640);
    } finally {
      rmSync(dir, { recursive: true, force: true });
    }
  });

  test("a lesson of rows and notes keeps every figure whole or out of view, clear of the tool bar and the zoom buttons", { skip: browser ? false : "no browser here", timeout: 120000 }, async () => {
    const dir = mkdtempSync(path.join(tmpdir(), "board-replay-view-"));
    try {
      const cell = (n) => ({ k: "n", t: String(n) });
      const put = (seq, name, count) => ({
        v: 1, id: `c${seq + 1}`, op: "cue", seq,
        tag: { text: `[BOARD put ${name}]`, cues: [{ verb: "put", text: `put ${name}`, args: { sets: [{ name, rows: [Array.from({ length: count }, (_, i) => cell(i * 37))] }] } }] },
      });
      const note = (seq, words) => ({ v: 1, id: `c${seq + 1}`, op: "cue", seq, tag: { text: `[BOARD note "${words}"]`, cues: [{ verb: "note", text: `note "${words}"`, args: { words } }] } });
      const point = (seq, at) => ({ v: 1, id: `c${seq + 1}`, op: "cue", seq, tag: { text: `[BOARD point ${at}]`, cues: [{ verb: "point", text: `point ${at}`, args: { where: [at] } }] } });
      const requests = [put(1, "a", 9), note(2, "the window moves right"), put(3, "b", 14), note(4, "each value enters once"), put(5, "c", 5), point(6, "a:2"), put(7, "a", 3), note(8, "and leaves once")];
      writeFileSync(path.join(dir, "board-calls.jsonl"), [OPEN, ...requests].map((request) => JSON.stringify({ request })).join("\n") + "\n");
      const cues = requests.map((r, i) => ({ ...cue(i + 1, i + 1, r.tag.cues[0].text, { seq: r.seq, drawnAt: i + 1 }) }));
      writeFileSync(path.join(dir, "cues.jsonl"), cues.map((c) => JSON.stringify(c)).join("\n") + "\n");
      const rows = await replay(dir, { browser, bundle: process.env.OPENGRIND_REPLAY_BUNDLE || undefined });
      assert.ok(rows.every((r) => r.replayed?.ok), JSON.stringify(rows.map((r) => r.replayed)));
      const counts = summarize(rows.map((r) => r.view));
      assert.deepEqual(
        { toolbar: counts.toolbar, zoomButtons: counts.zoomButtons, edge: counts.edge, olderCut: counts.olderCut, newestCut: counts.newestCut, cuedOut: counts.cuedOut, smallText: counts.smallText },
        { toolbar: 0, zoomButtons: 0, edge: 0, olderCut: 0, newestCut: 0, cuedOut: 0, smallText: 0 },
        JSON.stringify(rows.map((r) => [r.cue, r.view])),
      );
    } finally {
      rmSync(dir, { recursive: true, force: true });
    }
  });
});
