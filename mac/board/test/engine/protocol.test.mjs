// window.opengrind.board.call against a fake engine: every op, every error, the post path, and
// calls kept in order.

import assert from "node:assert/strict";
import { describe, test } from "node:test";

import { client } from "../../src/engine/formats.js";
import { createProtocol } from "../../src/engine/protocol.js";
import { IDS, validator } from "./validate.mjs";

const { validate } = validator();
const RESPONSE = { $ref: `${IDS.board}#/$defs/response` };
const REQUEST = { $ref: `${IDS.board}#/$defs/request` };

// The test validator knows neither uniqueItems (client.json's lists) nor prefixItems (the facts'
// pairs), so engine info and facts are checked by equality and left out of the schema check.
const withoutEngine = ({ engine, ...rest }) => rest;

const report = (through) => ({ through, focus: null, figures: [], text: "" });

/** An engine that records what it is asked and answers in the board's shapes. */
function fakeEngine() {
  const calls = [];
  let through = 0;
  return {
    calls,
    open(session) {
      calls.push(["open", session.room]);
      through = 0;
      return { engine: client, report: report(0) };
    },
    apply(tag, seq) {
      calls.push(["apply", seq]);
      through = seq;
      return { results: tag.cues.map((cue) => ({ cue: cue.text, ok: true, did: "shown", effects: [] })), report: report(seq) };
    },
    report() {
      calls.push(["report"]);
      return report(through);
    },
    reply(n, aimed) {
      calls.push(["reply", n, ...(aimed?.length ? [aimed] : [])]);
      return { report: report(through), effects: [] };
    },
    figure(request) {
      calls.push(["figure", request.named ?? null, Boolean(request.trial)]);
      const drawn = { cue: request.cue, ok: true, did: "drew sketch", effects: [{ kind: "made", figure: "sketch" }] };
      return request.trial ? { drawn } : { drawn, report: report(through) };
    },
    through() {
      return through;
    },
    trial(tags, tag, seqs, figures = []) {
      calls.push(["trial", tags.length, ...(seqs ? [seqs] : []), ...(figures.length ? [figures.length] : [])]);
      return [...tags, tag].map((t) => t.cues.map((cue) => ({ cue: cue.text, ok: true, did: "shown", effects: [] })));
    },
    close() {
      calls.push(["close"]);
    },
    trace(run) {
      calls.push(["trace", run.solution, run.test]);
      if (run.solution === "closed") return { ok: false, code: "unbound-name", at: "data.run.steps", hint: "nothing to step" };
      return { solution: run.solution, test: run.test, walk: run.walk ?? { steps: "loop", loop: 0 }, steps: 2, shows: ["nums"] };
    },
    forget() {
      calls.push(["forget"]);
      return { report: report(through) };
    },
    args(cue) {
      calls.push(["args", cue]);
      return { cue, ok: true, solution: "yours", test: "given", held: false, args: { nums: [4, 4] } };
    },
  };
}

const FACTS = {
  kind: null, params: [], class: null, tables: [], example: null, tests: [], solutions: [], wrong: [], assumptions: [], formulas: [],
  stages: [], figures: [], pictures: [], views: { run: [], norun: [] }, see: null, put: null, data: null,
  has: { tests: false, estimates: false, figures: false, stages: false },
};
const OPEN = { v: 1, id: "o", op: "open", room: "lesson", facts: FACTS, figures: [], values: {} };
const TAG = { text: "[BOARD clear]", cues: [{ verb: "clear", text: "clear", args: {} }] };
const CUE = { v: 1, id: "c", op: "cue", seq: 1, tag: TAG };

function setup(extra = {}) {
  const engine = fakeEngine();
  const posted = [];
  const hooks = { prepared: 0, resets: 0 };
  const protocol = createProtocol({
    board: engine,
    post: (message) => posted.push(message),
    prepare: () => {
      hooks.prepared += 1;
    },
    reset: () => {
      hooks.resets += 1;
    },
    ...extra,
  });
  return { engine, posted, hooks, protocol };
}

const valid = (response) => assert.deepEqual(validate(RESPONSE, withoutEngine(response)), [], JSON.stringify(response));

describe("protocol", () => {
  test("the requests these tests send are valid requests", () => {
    for (const request of [CUE, { v: 1, id: "r", op: "report" }, { v: 1, id: "x", op: "close" }]) assert.deepEqual(validate(REQUEST, request), []);
  });

  test("open, cue, report, close", async () => {
    const { engine, hooks, protocol } = setup();
    const opened = await protocol.call(OPEN);
    valid(opened);
    assert.deepEqual(opened, { v: 1, id: "o", ok: true, engine: client, report: report(0) });
    assert.equal(hooks.prepared, 1);
    assert.equal(hooks.resets, 1, "ink from an earlier open is taken away");

    const cued = await protocol.call(CUE);
    valid(cued);
    assert.equal(cued.seq, 1);
    assert.equal(cued.results.length, 1);
    assert.equal(cued.report.through, 1);

    const reported = await protocol.call({ v: 1, id: "r", op: "report" });
    valid(reported);
    assert.equal(reported.report.through, 1);

    const closed = await protocol.call({ v: 1, id: "x", op: "close" });
    valid(closed);
    assert.deepEqual(closed, { v: 1, id: "x", ok: true });
    assert.equal(hooks.resets, 2);
    assert.deepEqual(engine.calls.map((c) => c[0]), ["open", "apply", "report", "close"]);
    assert.equal(protocol.isOpen, false);
  });

  test("reply: the host heard the teacher's reply, and the page answers with its report", async () => {
    const { engine, protocol } = setup();
    assert.equal((await protocol.call({ v: 1, id: "y", op: "reply", reply: 1 })).error.code, "not-open");
    await protocol.call(OPEN);
    const request = { v: 1, id: "y", op: "reply", reply: 2 };
    assert.deepEqual(validate(REQUEST, request), []);
    const replied = await protocol.call(request);
    valid(replied);
    assert.deepEqual(replied, { v: 1, id: "y", ok: true, report: report(0), effects: [] });
    assert.deepEqual(engine.calls.at(-1), ["reply", 2]);
    assert.equal((await protocol.call({ v: 1, id: "y", op: "reply", reply: 0 })).error.code, "bad-request");
    // The addresses of the reply's cues that never reached the page go with it (figure.json marks.ageing).
    const aimed = { v: 1, id: "y", op: "reply", reply: 3, aimed: ["grid:0/0"] };
    assert.deepEqual(validate(REQUEST, aimed), []);
    valid(await protocol.call(aimed));
    assert.deepEqual(engine.calls.at(-1), ["reply", 3, ["grid:0/0"]]);
    assert.equal((await protocol.call({ v: 1, id: "y", op: "reply", reply: 4, aimed: "grid:0/0" })).error.code, "bad-request");
  });

  test("trial: tags not drawn yet and the new one, each tag's results (engine.trial)", async () => {
    const { engine, protocol } = setup();
    const request = { v: 1, id: "t", op: "trial", tags: [TAG], tag: TAG };
    assert.deepEqual(validate(REQUEST, request), []);
    assert.equal((await protocol.call(request)).error.code, "not-open");
    await protocol.call(OPEN);
    const tried = await protocol.call(request);
    valid(tried);
    assert.equal(tried.tried.length, 2);
    assert.deepEqual(engine.calls.at(-1), ["trial", 1]);
    assert.equal(tried.through, 0);
    const withSeqs = { ...request, seqs: [3] };
    assert.deepEqual(validate(REQUEST, withSeqs), []);
    valid(await protocol.call(withSeqs));
    assert.deepEqual(engine.calls.at(-1), ["trial", 1, [3]]);
    assert.equal((await protocol.call({ ...request, seqs: [1, 2] })).error.code, "bad-request");
    assert.equal((await protocol.call({ ...request, seqs: [-1] })).error.code, "bad-request");
    assert.equal((await protocol.call({ v: 1, id: "t", op: "trial", tag: TAG })).error.code, "bad-request");
    // A trial's answer never reaches the post stream.
    const { posted, protocol: poster } = setup();
    await poster.call({ ...OPEN, post: true });
    await poster.call({ ...request, post: true });
    assert.deepEqual(posted.map((m) => m.id), ["o"]);
    assert.equal((await protocol.call({ v: 1, id: "t", op: "trial", tags: [], tag: { text: "x", cues: [] } })).error.code, "bad-request");
  });

  test("figure: the drawer's reply to a draw cue, put up or only tried (engine.drawer)", async () => {
    const { engine, protocol } = setup();
    const reply = { id: "parts", form: "card", card: { lines: [{ text: "words" }] } };
    const request = { v: 1, id: "f", op: "figure", cue: 'draw "the parts" named sketch', named: "sketch", figure: reply };
    assert.deepEqual(validate(REQUEST, request), []);
    assert.equal((await protocol.call(request)).error.code, "not-open");
    await protocol.call(OPEN);
    const got = await protocol.call(request);
    valid(got);
    assert.equal(got.drawn.ok, true);
    assert.ok(got.report);
    assert.deepEqual(engine.calls.at(-1), ["figure", "sketch", false]);
    for (const bad of [{ cue: "show x" }, { named: "Not An Id" }, { said: { n: "three" } }, { figure: undefined }]) {
      const wrong = { ...request, ...bad };
      if (bad.figure === undefined && "figure" in bad) delete wrong.figure;
      assert.equal((await protocol.call(wrong)).error.code, "bad-request", JSON.stringify(bad));
    }
    // With trial it is only tried, and never posted; the trial call takes the figures come and not up yet.
    const { posted, protocol: poster, engine: tried } = setup();
    await poster.call({ ...OPEN, post: true });
    const answer = await poster.call({ ...request, trial: true, post: true });
    valid(answer);
    assert.equal(answer.report, undefined);
    await poster.call({ ...request, id: "g", post: true });
    assert.deepEqual(posted.map((m) => m.id), ["o", "g"]);
    const trial = { v: 1, id: "t", op: "trial", tags: [], tag: TAG, figures: [{ cue: request.cue, named: "sketch", figure: reply }] };
    assert.deepEqual(validate(REQUEST, trial), []);
    valid(await poster.call(trial));
    assert.deepEqual(tried.calls.at(-1), ["trial", 0, 1]);
  });

  test("not-open before open and after close", async () => {
    const { protocol } = setup();
    for (const request of [CUE, { v: 1, id: "r", op: "report" }]) {
      const response = await protocol.call(request);
      valid(response);
      assert.equal(response.error.code, "not-open");
    }
    await protocol.call(OPEN);
    await protocol.call({ v: 1, id: "x", op: "close" });
    assert.equal((await protocol.call(CUE)).error.code, "not-open");
  });

  test("close with nothing open is fine", async () => {
    const { engine, protocol } = setup();
    const response = await protocol.call({ v: 1, id: "x", op: "close" });
    assert.equal(response.ok, true);
    assert.deepEqual(engine.calls, []);
  });

  test("a second open closes the first", async () => {
    const { engine, protocol } = setup();
    await protocol.call(OPEN);
    await protocol.call({ ...OPEN, room: "interview" });
    assert.deepEqual(engine.calls, [["open", "lesson"], ["close"], ["open", "interview"]]);
  });

  test("bad requests", async () => {
    const { engine, protocol } = setup();
    const cases = [
      null,
      "open",
      [],
      { id: "a", op: "open" },
      { v: "1", id: "a", op: "report" },
      { v: 0, id: "a", op: "report" },
      { v: 1, op: "report" },
      { v: 1, id: 3, op: "report" },
      { v: 1, id: "a", op: "draw" },
      { v: 1, id: "a", op: "report", post: "yes" },
      { ...OPEN, room: "kitchen" },
      { ...OPEN, facts: undefined },
      { ...OPEN, figures: {} },
      { ...OPEN, figures: [3] },
      { ...OPEN, values: [] },
      { ...OPEN, figures: [{ format: 0, id: "a" }] },
    ];
    for (const request of cases) {
      const response = await protocol.call(request);
      valid(response);
      assert.equal(response.error?.code, "bad-request", JSON.stringify(request));
      assert.ok(response.error.hint.length > 0);
    }
    assert.equal((await protocol.call({ v: 1, id: 7, op: "report" })).id, "", "an id that is no string comes back empty");
    await protocol.call(OPEN);
    for (const request of [
      { ...CUE, seq: 0 },
      { ...CUE, seq: 1.5 },
      { ...CUE, tag: { text: "[BOARD clear]", cues: [] } },
      { ...CUE, tag: { cues: TAG.cues } },
      { ...CUE, tag: { text: "[BOARD x]", cues: [{ verb: "clear", text: "clear" }] } },
    ]) {
      const response = await protocol.call(request);
      valid(response);
      assert.equal(response.error?.code, "bad-request", JSON.stringify(request));
    }
    assert.deepEqual(engine.calls.map((c) => c[0]), ["open"], "the engine never saw a bad request");
  });

  test("newer-format: a newer protocol or a figure of a newer format", async () => {
    const { engine, protocol } = setup();
    const newer = await protocol.call({ v: 2, id: "n", op: "report" });
    valid(newer);
    assert.equal(newer.error.code, "newer-format");
    assert.equal(newer.id, "n");
    const figure = await protocol.call({ ...OPEN, figures: [{ format: client.figure + 1, id: "a" }] });
    assert.equal(figure.error.code, "newer-format");
    assert.deepEqual(engine.calls, []);
  });

  test("post: true posts the response as a board message too", async () => {
    const { posted, protocol } = setup();
    const quiet = await protocol.call(OPEN);
    assert.equal(posted.length, 0);
    const response = await protocol.call({ ...CUE, id: "p", post: true });
    assert.deepEqual(posted, [{ type: "board", ...response }]);
    const failed = await protocol.call({ v: 9, id: "q", op: "report", post: true });
    assert.deepEqual(posted.at(-1), { type: "board", ...failed });
    assert.equal(quiet.ok, true);
  });

  test("calls run in the order they came, a cue after the open that waits for fonts", async () => {
    let release;
    const fonts = new Promise((resolve) => {
      release = resolve;
    });
    const { engine, protocol } = setup({ prepare: () => fonts });
    const opening = protocol.call(OPEN);
    const cueing = protocol.call(CUE);
    await new Promise((resolve) => setTimeout(resolve, 10));
    assert.deepEqual(engine.calls, [], "nothing runs before the fonts are in");
    release();
    const [opened, cued] = await Promise.all([opening, cueing]);
    assert.equal(opened.ok, true);
    assert.equal(cued.ok, true);
    assert.deepEqual(engine.calls.map((c) => c[0]), ["open", "apply"]);
  });

  test("an engine that throws is answered, never thrown, and the next call still runs", async () => {
    const engine = fakeEngine();
    engine.apply = () => {
      throw new Error("broken");
    };
    const protocol = createProtocol({ board: engine });
    await protocol.call(OPEN);
    const response = await protocol.call(CUE);
    valid(response);
    assert.equal(response.ok, false);
    assert.equal(response.error.code, "bad-request");
    assert.match(response.error.hint, /broken/);
    assert.equal((await protocol.call({ v: 1, id: "r", op: "report" })).ok, true);
  });

  test("trace brings a run without a walk or forget, args reads a try cue (engine.trace, engine.try)", async () => {
    const { engine, protocol } = setup();
    await protocol.call(OPEN);
    const trace = { format: 1, solution: "yours", test: "example-2", frames: [] };
    const run = { solution: "yours", test: "example-2", args: { nums: [5, 1, 4] }, expected: 10, trace };
    for (const request of [{ v: 1, id: "t", op: "trace", run }, { v: 1, id: "f", op: "trace", forget: "yours" }, { v: 1, id: "a", op: "args", cue: "try nums = 4 4" }]) {
      assert.deepEqual(validate(REQUEST, request), [], JSON.stringify(request));
    }
    const held = await protocol.call({ v: 1, id: "t", op: "trace", run });
    valid(held);
    assert.deepEqual(held.held, { solution: "yours", test: "example-2", walk: { steps: "loop", loop: 0 }, steps: 2, shows: ["nums"] });
    const refused = await protocol.call({ v: 1, id: "t2", op: "trace", run: { ...run, solution: "closed", trace: { ...trace, solution: "closed" } } });
    valid(refused);
    assert.equal(refused.ok, true);
    assert.equal(refused.held.code, "unbound-name");
    const forgot = await protocol.call({ v: 1, id: "f", op: "trace", forget: "yours" });
    valid(forgot);
    assert.equal(forgot.ok, true);
    assert.ok(forgot.report, "forget answers with the report");
    const args = await protocol.call({ v: 1, id: "a", op: "args", cue: "try nums = 4 4" });
    valid(args);
    assert.deepEqual(args.args, { cue: "try nums = 4 4", ok: true, solution: "yours", test: "given", held: false, args: { nums: [4, 4] } });
    for (const bad of [
      { v: 1, id: "b1", op: "trace" },
      { v: 1, id: "b2", op: "trace", run, forget: "yours" },
      { v: 1, id: "b3", op: "trace", forget: "all" },
      { v: 1, id: "b4", op: "trace", run: (({ expected: _e, ...rest }) => rest)(run) },
      { v: 1, id: "b5", op: "trace", run: { ...run, walk: { steps: "line" } } },
      { v: 1, id: "b6", op: "args", cue: "run yours" },
      { v: 1, id: "b7", op: "args" },
    ]) {
      const response = await protocol.call(bad);
      assert.equal(response.error?.code, "bad-request", JSON.stringify(bad));
    }
    assert.deepEqual(engine.calls.filter((c) => ["trace", "forget", "args"].includes(c[0])).map((c) => c[0]), ["trace", "trace", "forget", "args"]);
  });

  test("an async engine is awaited", async () => {
    const engine = fakeEngine();
    const sync = engine.apply;
    engine.apply = async (tag, seq) => sync(tag, seq);
    const protocol = createProtocol({ board: engine });
    await protocol.call(OPEN);
    assert.equal((await protocol.call(CUE)).report.through, 1);
  });
});
