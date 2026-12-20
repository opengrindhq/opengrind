// Tests of a run on the board: run.js's replay against the reference's, the run view by rule
// (runview.js) against formats/examples, the run line (runline.js), and run and step through the board with the real
// layout: the rulings of figure.json engine.run, engine.step, marks.about and marks.ageing.

import assert from "node:assert/strict";
import { execFileSync } from "node:child_process";
import { existsSync, readdirSync, readFileSync } from "node:fs";
import path from "node:path";
import { describe, test } from "node:test";

import { createBoard } from "../../src/engine/board.js";
import { check } from "../../src/engine/layout/check.js";
import { layout } from "../../src/engine/layout/index.js";
import { placeMarks } from "../../src/engine/layout/marks.js";
import { createProtocol } from "../../src/engine/protocol.js";
import { bottomCalls, chooseSteps, classRun, playRun, replay } from "../../src/engine/run.js";
import { runLine } from "../../src/engine/runline.js";
import { runView } from "../../src/engine/runview.js";
import { fakeHost } from "./board-fakes.mjs";
import { EXAMPLES } from "./run-examples.mjs";
import { IDS, ROOT, validator } from "./validate.mjs";

const { validate } = validator();
const example = (name) => EXAMPLES.find((e) => e.name === name);

/** The reference's Python: OPENGRIND_PYTHON, else the first .venv up from the repo (a worktree sits inside the repo). */
function python() {
  if (process.env.OPENGRIND_PYTHON) return process.env.OPENGRIND_PYTHON;
  for (let dir = ROOT; dir !== path.dirname(dir); dir = path.dirname(dir)) {
    const candidate = path.join(dir, ".venv/bin/python");
    if (existsSync(candidate)) return candidate;
  }
  return null;
}

/** A board with the real layout over a fake host, opened on an example's facts and its run. */
function boardOf(e, { room = "lesson", runs = [e.run], figures = [] } = {}) {
  const host = fakeHost();
  const board = createBoard({ layout, placeMarks, check, host });
  board.open({ room, facts: e.facts, figures, values: {}, runs });
  return { board, host };
}

let seq = 0;
/** Applies cues written as text, args read the way the reader leaves them for these verbs. */
function cue(board, ...texts) {
  seq += 1;
  const cues = texts.map((text) => {
    const [verb, ...rest] = text.split(" ");
    const args = {};
    if (verb === "see") args.name = rest[0];
    if (verb === "pointer") Object.assign(args, { where: rest[0], words: rest[1].replace(/"/g, "") });
    if (verb === "highlight") Object.assign(args, { where: [rest[0]], ...(rest[1] === "as" ? { tone: rest[2] } : {}), ...(rest.includes("named") ? { named: rest.at(-1) } : {}) });
    if (verb === "clear" && rest[0]) args.figure = rest[0];
    return { verb, text, args };
  });
  return board.apply({ text: `[BOARD ${texts.join("; ")}]`, cues }, seq);
}

describe("replay", () => {
  const py = python();
  test("plays every example trace at every walk as the reference's figure_format.replay does", { skip: py ? false : "no Python with the reference" }, () => {
    const script = `
import json, sys
from pathlib import Path
sys.path.insert(0, "jobs/verify")
import figure_format as F
out = []
for p in sorted(Path("formats/examples/traces").glob("*.json")):
    t = json.loads(p.read_text())
    loops = sorted({f.get("of", 0) for f in t["frames"] if "loop" in f})
    fns = {}
    for f in t["frames"]:
        if "enter" in f: fns[f["enter"]["fn"]] = fns.get(f["enter"]["fn"], 0) + 1
    walks = [{"steps": "loop"}] + [{"steps": "loop", "loop": k} for k in loops] + [{"steps": "call", "fn": fn} for fn, n in fns.items() if n >= 2]
    for w in walks:
        steps = F.replay(t, w)
        out.append({"trace": p.name, "walk": w, "steps": [{"names": [s["names"] for s in x["stack"]], "heap": x["heap"], "wrote": sorted(x["wrote"]), "read": sorted(x["read"]), "written": sorted(x["written"])} for x in steps]})
print(json.dumps(out))`;
    const want = JSON.parse(execFileSync(py, ["-c", script], { cwd: ROOT, encoding: "utf8", maxBuffer: 1 << 26 }));
    assert.ok(want.length >= 10);
    for (const c of want) {
      const trace = JSON.parse(readFileSync(path.join(ROOT, "formats/examples/traces", c.trace), "utf8"));
      const got = replay(trace, c.walk).map(({ state }) => ({ names: state.stack.map((s) => s.names), heap: state.heap, wrote: [...state.wrote].sort(), read: [...state.read].sort(), written: [...state.written].sort() }));
      assert.equal(got.length, c.steps.length, `${c.trace} ${JSON.stringify(c.walk)}: steps`);
      got.forEach((s, k) => assert.deepEqual(s, c.steps[k], `${c.trace} ${JSON.stringify(c.walk)} step ${k}`));
    }
  });

  test("reads a run's names at a step as figures.yaml says", () => {
    const e = example("daily-temperatures");
    const play = playRun(e.run);
    const read = (k, ...path) => play.read(k, path);
    assert.equal(read(2, "i"), 1);
    assert.equal(read(2, "j"), 0);
    assert.deepEqual([...read(2, "stack")], [1]);
    assert.deepEqual([...read(2, "answer")], [1, 0, 0, 0, 0]);
    assert.deepEqual([...read(4, "stack")], [3]);
    assert.deepEqual([...read(4, "answer")], [1, 2, 1, 0, 0]);
    const d = playRun(example("diameter").run);
    assert.equal(d.read(6, ["$call"]), "depth(9)");
    assert.equal(d.read(13, ["best"]), 3);
  });
});

describe("the run view", () => {
  for (const e of EXAMPLES) {
    test(`${e.name}: the rule makes formats/examples/figures/run-view-${e.name}.json, a figure the schema takes`, () => {
      const play = playRun(e.run);
      const view = runView(e.run, play, e.facts);
      const scene = view.scene(view.figures);
      assert.deepEqual(scene, e.view);
      assert.deepEqual(validate(IDS.figure, scene), []);
    });
  }
});

describe("the run line", () => {
  test("is the example's line at step 2 of the stack walk", () => {
    const e = example("daily-temperatures");
    const play = playRun(e.run);
    const line = runLine(play, 2, runView(e.run, play, e.facts).figures);
    assert.equal(line.text, "Run monotonic-stack on example-1: step 2 of 5, a pass of a loop each. Now: stack [1], answer [1, 0, 0, 0, 0], i 1, t 52, j 0. This step: i 1, t 52, j 0, removed stack[0], answer[0] 1, stack[0] 1. Next: i 2, t 49, stack[1] 2.");
    assert.deepEqual([line.step, line.last], [2, 5]);
  });

  test("says what the run returns at its end, what the test expects for a wrong idea, and fits runMost", () => {
    for (const e of EXAMPLES) {
      const play = playRun(e.run);
      const about = runView(e.run, play, e.facts).figures;
      for (let k = 0; k <= play.last; k += 1) assert.ok([...runLine(play, k, about).text].length <= 320, `${e.name} ${k}`);
      assert.match(runLine(play, play.last, about).text, /At the end it returns /);
      assert.match(runLine(play, 0, about, { wrong: true }).text, /The test expects /);
    }
  });
});

describe("run and step on the board", () => {
  test("run puts up the run view at its start, in focus, with members and a run line in the report", () => {
    const e = example("daily-temperatures");
    const { board } = boardOf(e);
    const out = cue(board, "run monotonic-stack on example-1");
    assert.equal(out.results[0].ok, true, JSON.stringify(out.results[0]));
    assert.equal(out.report.focus, "monotonic-stack");
    const fig = out.report.figures[0];
    assert.deepEqual(fig.members, ["temperatures", "stack", "answer", "variables"]);
    assert.deepEqual([out.report.run.step, out.report.run.last], [0, 5]);
    assert.deepEqual(validate({ $ref: `${IDS.board}#/$defs/report` }, out.report), []);
    assert.deepEqual(validate({ $ref: `${IDS.board}#/$defs/result` }, out.results[0]), []);
  });

  test("step, step N, step back and step end move the run; past either end, or with no run, is bad-target", () => {
    const e = example("daily-temperatures");
    const { board } = boardOf(e);
    const none = cue(board, "step").results[0];
    assert.equal(none.code, "bad-target");
    assert.match(none.hint, /run one first/);
    cue(board, "run monotonic-stack");
    assert.equal(cue(board, "step").report.run.step, 1);
    assert.equal(cue(board, "step 4").report.run.step, 4);
    assert.equal(cue(board, "step back").report.run.step, 3);
    assert.equal(cue(board, "step end").report.run.step, 5);
    const past = cue(board, "step").results[0];
    assert.equal(past.code, "bad-target");
    assert.match(past.hint, /at its end, step 5/);
    assert.equal(cue(board, "step 9").results[0].code, "bad-target");
    cue(board, "step 0");
    assert.equal(cue(board, "step back").results[0].code, "bad-target");
  });

  test("a run the page does not hold is refused with the runs it holds", () => {
    const e = example("two-sum");
    const { board } = boardOf(e);
    const got = cue(board, "run nothing-like-it").results[0];
    assert.equal(got.code, "bad-target");
    assert.match(got.hint, /one-pass-lookup on example-1/);
  });

  test("an interview holds no run", () => {
    const e = example("two-sum");
    const { board } = boardOf(e, { room: "interview" });
    assert.equal(cue(board, "run one-pass-lookup").results[0].code, "bad-target");
  });

  test("the run takes off a see of a parameter it shows, and stands where it stood", () => {
    const e = example("daily-temperatures");
    const { board, host } = boardOf(e);
    assert.equal(cue(board, "see temperatures").results[0].ok, true);
    const before = host.calls.filter(([c, id]) => c === "place" && id === "temperatures").length;
    const out = cue(board, "run monotonic-stack");
    assert.match(out.results[0].did, /took off temperatures/);
    assert.deepEqual(out.report.figures.map((f) => f.id), ["monotonic-stack"]);
    assert.ok(before > 0);
  });

  test("the layout is made once over every step: no part's box changes between steps, and the words are each step's", () => {
    for (const e of EXAMPLES) {
      const { board, host } = boardOf(e);
      cue(board, `run ${e.run.solution}`);
      const id = e.view.id;
      const boxes = (laid) => Object.values(laid.parts).map((p) => p.box.join()).sort().join("|");
      const first = host.written.get(id).laid;
      const last = JSON.stringify(first.items.filter((it) => it.t === "text").map((it) => it.text));
      for (let k = 1; k <= playRun(e.run).last; k += 1) {
        cue(board, "step");
        const laid = host.written.get(id).laid;
        assert.equal(boxes(laid), boxes(first), `${e.name} step ${k}`);
        assert.equal(laid.base, first.base, `${e.name} step ${k}: one layout`);
      }
      assert.notEqual(JSON.stringify(host.written.get(id).laid.items.filter((it) => it.t === "text").map((it) => it.text)), last, `${e.name}: the words change`);
    }
  });

  test("$wrote tints what each step wrote, and keep holds what earlier steps wrote", () => {
    const e = example("daily-temperatures");
    const { board } = boardOf(e);
    cue(board, "run monotonic-stack", "step 2");
    const marks = board.report().figures[0].marks;
    assert.deepEqual(marks.map((m) => m.id), ["step-i", "step-stack", "step-wrote", "step-j", "step-wrote"]);
    assert.ok(marks.every((m) => !m.hidden), JSON.stringify(marks));
  });

  test("a cue's mark never replaces one written with the figure: named so it is refused, a default id takes -2", () => {
    const e = example("daily-temperatures");
    const { board } = boardOf(e);
    cue(board, "run monotonic-stack", "step 1");
    const named = cue(board, "highlight stack:0 named step-wrote").results[0];
    assert.equal(named.code, "bad-mark");
    const pointer = cue(board, 'pointer temperatures:0 "step-i"');
    assert.equal(pointer.results[0].ok, true, JSON.stringify(pointer.results[0]));
    const ids = pointer.report.figures[0].marks.map((m) => m.id);
    assert.ok(ids.includes("step-i") && ids.includes("step-i-2"), ids.join());
  });

  test("a teacher's pointer at @i follows the run and is touched by each step; one on a fixed place ages", () => {
    const e = example("daily-temperatures");
    const { board } = boardOf(e);
    cue(board, "run monotonic-stack", "step 1");
    const set = cue(board, 'pointer temperatures:@i "today"', 'pointer answer:4 "last"');
    assert.ok(set.results.every((r) => r.ok), JSON.stringify(set.results));
    for (let reply = 1; reply <= 4; reply += 1) {
      cue(board, "step");
      board.reply(reply);
    }
    const marks = board.report().figures[0].marks;
    assert.ok(marks.some((m) => m.id === "today"), "the pointer that follows the run stays");
    assert.ok(!marks.some((m) => m.id === "last"), "the fixed one aged out");
  });

  test("a second run takes the first off with its marks; run of the run on the board goes back to its start", () => {
    const d = example("daily-temperatures");
    const t = example("two-sum");
    const { board } = boardOf(d, { runs: [d.run, t.run] });
    cue(board, "run monotonic-stack", "step 3");
    assert.equal(cue(board, "run monotonic-stack").report.run.step, 0);
    const out = cue(board, "run one-pass-lookup on example-1");
    assert.equal(out.results[0].ok, true, JSON.stringify(out.results[0]));
    assert.match(out.results[0].did, /took off monotonic-stack/);
    assert.equal(out.report.run.solution, "one-pass-lookup");
    cue(board, "clear one-pass-lookup");
    assert.equal(board.report().run, undefined);
  });
});

test("the conformance runner's board, over the fake layout, plays a run and steps it", async () => {
  const { fakeBoard } = await import("./board-fakes.mjs");
  for (const e of EXAMPLES) {
    const { board } = await fakeBoard({});
    board.open({ room: "lesson", facts: e.facts, figures: [], values: {}, runs: [e.run] });
    const ran = board.apply({ text: "", cues: [{ verb: "run", text: `run ${e.run.solution}`, args: {} }] }, 1);
    assert.equal(ran.results[0].ok, true, `${e.name}: ${JSON.stringify(ran.results[0])}`);
    const stepped = board.apply({ text: "", cues: [{ verb: "step", text: "step end", args: {} }] }, 2);
    assert.equal(stepped.report.run.step, stepped.report.run.last, e.name);
  }
});

describe("the page's calls", () => {
  test("open takes runs, trace holds one more, args reads a try, and try opens the run at its end (engine.trace, engine.try)", async () => {
    const e = example("two-sum");
    const board = createBoard({ layout, placeMarks, check, host: fakeHost() });
    const protocol = createProtocol({ board });
    const opened = await protocol.call({ v: 1, id: "1", op: "open", room: "lesson", facts: e.facts, figures: [], values: {}, runs: [e.run] });
    assert.equal(opened.ok, true, JSON.stringify(opened.error));
    const bad = await protocol.call({ v: 1, id: "2", op: "trace", run: { solution: "x" } });
    assert.equal(bad.error.code, "bad-request");
    const both = await protocol.call({ v: 1, id: "2b", op: "trace", forget: "yours", run: e.run });
    assert.equal(both.error.code, "bad-request");
    // The args call: a try with values reads them by type, the argument not named from the test in view.
    const args = await protocol.call({ v: 1, id: "3", op: "args", cue: "try nums = 1 8" });
    assert.deepEqual(args.args, { cue: "try nums = 1 8", ok: true, solution: "one-pass-lookup", test: "given", held: false, args: { nums: [1, 8], target: 9 } });
    const unknown = await protocol.call({ v: 1, id: "3b", op: "args", cue: "try size = 3" });
    assert.equal(unknown.args.ok, false);
    assert.equal(unknown.args.code, "bad-target");
    const twice = await protocol.call({ v: 1, id: "3c", op: "args", cue: "try nums = 1 8, nums = 2" });
    assert.equal(twice.args.code, "bad-target");
    const onTest = await protocol.call({ v: 1, id: "3d", op: "args", cue: "try example-1" });
    assert.deepEqual(onTest.args, { cue: "try example-1", ok: true, solution: "one-pass-lookup", test: "example-1", held: true });
    // The trace call brings the run without a walk: it takes the stored run's.
    const { walk: _walk, ...bare } = e.run;
    const given = { ...bare, test: "given", args: { nums: [1, 8], target: 9 }, expected: [0, 1], trace: { ...e.run.trace, test: "given" } };
    const held = await protocol.call({ v: 1, id: "4", op: "trace", run: given });
    assert.equal(held.ok, true, JSON.stringify(held.error));
    assert.deepEqual(held.held.walk, e.run.walk);
    assert.equal(held.held.solution, "one-pass-lookup");
    const again = await protocol.call({ v: 1, id: "5", op: "args", cue: "try nums = 1 8" });
    assert.equal(again.args.held, true);
    const tried = await protocol.call({ v: 1, id: "6", op: "cue", seq: 1, tag: { text: "[BOARD try nums = 1 8]", cues: [{ verb: "try", text: "try nums = 1 8", args: {} }] } });
    assert.equal(tried.results[0].ok, true, JSON.stringify(tried.results[0]));
    assert.equal(tried.report.run.test, "given");
    assert.equal(tried.report.run.step, tried.report.run.last);
    assert.match(tried.report.run.text, /^Run one-pass-lookup on the values given: /);
    // With a run on the board, an argument not named is the run's own, not the test in view's.
    const other = await protocol.call({ v: 1, id: "6b", op: "args", cue: "try target = 3" });
    assert.deepEqual(other.args.args, { nums: [1, 8], target: 3 });
    const missing = await protocol.call({ v: 1, id: "7", op: "cue", seq: 2, tag: { text: "[BOARD try nums = 2 7]", cues: [{ verb: "try", text: "try nums = 2 7", args: {} }] } });
    assert.equal(missing.results[0].code, "bad-target");
    const forgot = await protocol.call({ v: 1, id: "8", op: "trace", forget: "yours" });
    assert.equal(forgot.ok, true);
    assert.ok(forgot.report);
  });

  test("a run of yours: held with a walk chosen on its own trace, replaced by the next, and taken off the board by forget", async () => {
    const e = example("two-sum");
    const board = createBoard({ layout, placeMarks, check, host: fakeHost() });
    board.open({ room: "lesson", facts: e.facts, figures: [], values: {}, runs: [e.run] });
    const yours = { solution: "yours", test: "example-1", args: e.run.args, expected: e.run.expected, trace: { ...e.run.trace, solution: "yours" } };
    const held = board.trace(yours);
    assert.deepEqual(held.walk, chooseSteps(e.run.trace, { teach: 20, most: 200 }));
    assert.deepEqual(board.holds(), [["one-pass-lookup", "example-1"], ["yours", "example-1"]]);
    // A run of yours on given is held beside it, and run yours with no test still names the recorded test's.
    board.trace({ ...yours, test: "given", trace: { ...yours.trace, test: "given" } });
    assert.deepEqual(board.holds(), [["one-pass-lookup", "example-1"], ["yours", "example-1"], ["yours", "given"]]);
    const ran = board.apply({ text: "", cues: [{ verb: "run", text: "run yours", args: {} }] }, 1);
    assert.equal(ran.results[0].ok, true, JSON.stringify(ran.results[0]));
    assert.match(ran.report.run.text, /^Run yours on example-1: step 0/);
    const forgot = board.forget();
    // Its code has changed: the run view comes off, and the report no longer has a run.
    assert.equal(forgot.report.run, undefined);
    assert.ok(!forgot.report.figures.some((f) => f.id === "yours"), JSON.stringify(forgot.report.figures.map((f) => f.id)));
    const stepped = board.apply({ text: "", cues: [{ verb: "step", text: "step", args: {} }] }, 2);
    assert.equal(stepped.results[0].code, "bad-target");
    assert.deepEqual(board.holds(), [["one-pass-lookup", "example-1"]]);
    const gone = board.apply({ text: "", cues: [{ verb: "run", text: "run yours", args: {} }] }, 3);
    assert.equal(gone.results[0].code, "bad-target");
  });
});

describe("the run line's words for yours, errors and given values (sheet.json report.run)", () => {
  const nums = [5, 1, 4];
  const frames = (stop) => {
    const out = [{ line: 2, enter: { fn: "total", text: "total([5, 1, 4])", args: [["nums", { $: "o1" }]] }, new: { o1: { kind: "list", items: nums } }, set: { s: 0 } }];
    let s = 0;
    for (let i = 0; i < stop; i += 1) {
      out.push({ line: 3, loop: i, set: { i } });
      if (i >= nums.length) {
        out.push({ line: 4, read: ["s"], error: "IndexError: list index out of range" });
        return out;
      }
      s += nums[i];
      out.push({ line: 4, set: { s }, read: [`o1[${i}]`, "s"] });
    }
    return [...out, { line: 3 }, { line: 5, exit: s }];
  };
  const runOf = (stop, test = "example-2") => {
    const f = frames(stop);
    const trace = { format: 1, solution: "yours", test, language: "python", runtime: "python 3", entry: "total", roles: { total: { index: { i: ["nums"] } } }, frames: f };
    if (Object.hasOwn(f.at(-1), "exit")) trace.result = f.at(-1).exit;
    return { solution: "yours", test, args: { nums }, expected: 10, walk: { steps: "loop", loop: 0 }, trace };
  };
  const about = [{ role: "param", name: "nums", written: false }, { role: "card", items: ["s", "i"] }];

  test("one pass short: what it returns against what the test expects", () => {
    const play = playRun(runOf(2));
    assert.equal(runLine(play, play.last, about).text, "Run yours on example-2: step 2 of 2, a pass of a loop each. Now: s 6, i 1. This step: i 1, s 6, total returns 6. At the end it returns 6. The test expects 10.");
  });

  test("a run that raised stops at its last step with the error", () => {
    const play = playRun(runOf(4));
    const line = runLine(play, play.last, about).text;
    assert.equal(play.last, 4);
    assert.match(line, / It stops here with IndexError: list index out of range\. The test expects 10\.$/);
    assert.doesNotMatch(line, /At the end/);
  });

  test("given values", () => {
    const given = playRun(runOf(2, "given"));
    assert.match(runLine(given, given.last, about).text, /^Run yours on the values given: .* The right answer is 10\.$/);
  });

  test("a run on values given carries them under its view's data.given (steps.view scene)", () => {
    const run = runOf(2, "given");
    const view = runView(run, playRun(run), { params: [{ name: "nums", type: "list<int>", passed: true }] });
    assert.deepEqual(view.scene(view.figures).data.given, { nums });
    const stored = runOf(2);
    const plain = runView(stored, playRun(stored), { params: [{ name: "nums", type: "list<int>", passed: true }] });
    assert.equal(plain.scene(plain.figures).data.given, undefined);
  });
});

describe("steps.choose (run.js chooseSteps)", () => {
  test("each example's stored walk is the one the page chooses", () => {
    for (const e of EXAMPLES) assert.deepEqual(chooseSteps(e.trace, { teach: 20, most: 200 }), e.run.walk.steps === "loop" && e.run.walk.loop === undefined ? { steps: "loop" } : e.run.walk, e.name);
  });
});

describe("a class run (figure.json steps.choose and steps.view object, sheet.json report.run)", () => {
  const trace = (name) => JSON.parse(readFileSync(path.join(ROOT, "formats/examples/traces", `${name}.json`), "utf8"));
  const py = python();

  test("a trace whose test makes two calls or more is a class run, stepped a call the test makes at a time", () => {
    for (const name of ["trie", "lru-cache"]) {
      assert.ok(classRun(trace(name)), name);
      assert.deepEqual(chooseSteps(trace(name), { teach: 20, most: 200 }), { steps: "call" }, name);
    }
    assert.equal(bottomCalls(trace("diameter")), 1);
    assert.deepEqual(chooseSteps(trace("diameter"), { teach: 20, most: 200 }), { steps: "call", fn: "depth" });
  });

  test("counts the calls the test makes, and words the run line, as the reference does", { skip: py ? false : "no Python with the reference" }, () => {
    const script = `
import json, sys
from pathlib import Path
sys.path.insert(0, "jobs/verify")
import figure_format as F, run_reading as R
out = {"bottom": {}, "lines": {}}
for p in sorted(Path("formats/examples/traces").glob("*.json")):
    out["bottom"][p.stem] = F.bottom_calls(json.loads(p.read_text()))
for name in ("trie", "lru-cache"):
    t = json.loads(Path(f"formats/examples/traces/{name}.json").read_text())
    run = {"solution": t["solution"], "test": t["test"], "args": {}, "expected": t.get("result"), "walk": {"steps": "call"}, "trace": t}
    made = R.view(run, {"params": []})
    out["lines"][name] = [R.run_line(run, k, {"params": []}, made=made) for k in range(made["walked"].last + 1)]
print(json.dumps(out))
`;
    const want = JSON.parse(execFileSync(py, ["-c", script], { cwd: ROOT, encoding: "utf8" }));
    for (const [name, n] of Object.entries(want.bottom)) assert.equal(bottomCalls(trace(name)), n, name);
    for (const [name, lines] of Object.entries(want.lines)) {
      const t = trace(name);
      const run = { solution: t.solution, test: t.test, args: {}, expected: t.result, walk: { steps: "call" }, trace: t };
      const play = playRun(run);
      const about = runView(run, play, { params: [] }).figures;
      lines.forEach((line, k) => assert.equal(runLine(play, k, about).text, line, `${name} step ${k}`));
      assert.match(lines[0], /a call the test makes each/);
    }
  });
});

// The traces under formats/examples are the only ones the page reads in these tests.
test("every example trace is played without a fault", () => {
  for (const file of readdirSync(path.join(ROOT, "formats/examples/traces"))) {
    const trace = JSON.parse(readFileSync(path.join(ROOT, "formats/examples/traces", file), "utf8"));
    assert.ok(replay(trace, { steps: "loop" }).length >= 1, file);
  }
});
