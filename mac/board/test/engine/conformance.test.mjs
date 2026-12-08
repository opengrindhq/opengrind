// Runs jobs/verify/conformance (or the folder OPENGRIND_CONFORMANCE names) against the engine.
//
// The set is written by the reference reading alone (jobs/verify/conformance.py). This runner takes the
// files the page's engine answers for: number texts, mark ids, folded words, and the reference's
// resolutions, made figures, addresses, reveal orders, board sequences and report texts. The cue
// reader's files (cues, rights, typed numbers) and the sheets are the Swift and Python runners'. A file
// neither side claims fails here, so a new kind of case can't be skipped by accident.
//
// A refusal is compared by code and at (at may be any of the case's problems); a hint only has to be
// there. names and hangs are sets. A case with needs gives what a client that lacks them returns, so this
// client runs every case. An address or reveal case names by `of` the resolve case whose out it works on. A resolve
// case marked build is one the build's format check refuses, so no page holds it: it is the build's, not this runner's.
//
// An address or reveal case runs twice: on the reference's resolution, and end to end on the engine's own resolution
// of the same figure, so a resolve that names parts differently can't hide behind the reference's. The second run
// compares the parts named by their paths, which both resolutions share, not by their keys.

import assert from "node:assert/strict";
import { existsSync, readFileSync } from "node:fs";
import path from "node:path";
import { describe, test } from "node:test";

import { addressed, keyOf, wholeWord } from "../../src/engine/address.js";
import { client, strip } from "../../src/engine/formats.js";
import { made } from "../../src/engine/made.js";
import { markId } from "../../src/engine/marks.js";
import { reportText } from "../../src/engine/report.js";
import { resolve } from "../../src/engine/resolve.js";
import { revealPlan } from "../../src/engine/reveal.js";
import { limitOf } from "../../src/engine/limits.js";
import { chooseSteps, playRun } from "../../src/engine/run.js";
import { runLine } from "../../src/engine/runline.js";
import { runView } from "../../src/engine/runview.js";
import { statesOf } from "../../src/engine/state.js";
import { createProtocol } from "../../src/engine/protocol.js";
import { drawerFigure } from "../../src/engine/drawer.js";
import { prepareRunView, runSession, stateAt } from "../../src/engine/stepping.js";
import { estimateText, fill, numberText } from "../../src/engine/values.js";
import { fakeBoard, fakeLayout } from "./board-fakes.mjs";
import { ROOT } from "./validate.mjs";

const DIR = path.resolve(process.env.OPENGRIND_CONFORMANCE ?? path.join(ROOT, "jobs/verify/conformance"));
const INDEX = path.join(DIR, "index.json");
const load = (name) => JSON.parse(readFileSync(path.join(DIR, name), "utf8"));

/** Files the cue reader's runners and the sheet's take: not the page's. */
const ELSEWHERE = [/^cues\//, /^rights\.json$/, /^typed\.json$/, /^sheets\//, /^runs\/cues/, /^live\/cues/];

/** A double as the set writes it: Python's repr, or Infinity, -Infinity or NaN. */
const double = (text) => ({ Infinity: Infinity, "-Infinity": -Infinity, NaN: NaN })[text] ?? Number(text);

/** The first of these fields a case holds. */
const pick = (c, ...names) => names.map((n) => c[n]).find((v) => v !== undefined);

/** The expectation of a case, which it must hold under one of these fields: a case with none fails. */
function expected(c, where, ...names) {
  const want = pick(c, ...names);
  assert.ok(want !== undefined && want !== null, `${where}: no expectation under ${names.join(", ")}`);
  return want;
}

/** The session of a case: its own, or one made of its room, facts and values. */
const sessionOf = (c) => c.session ?? { room: c.room ?? "lesson", facts: c.facts ?? {}, values: c.values ?? {}, ...(c.figures ? { figures: c.figures } : {}) };

/** A refusal is compared by code and at, or by any of the problems the case gives; a hint only has to be there. */
function sameRefusal(got, want, where, problems) {
  assert.ok(got && got.refuse, `${where}: expected a refusal ${want.code}, got an answer`);
  if (problems?.length) {
    assert.ok(problems.some(([code, at]) => code === got.refuse.code && at === got.refuse.at), `${where}: ${got.refuse.code} at ${got.refuse.at} is none of ${JSON.stringify(problems)}`);
  } else {
    assert.equal(got.refuse.code, want.code, `${where}: code`);
    if (want.at !== undefined) assert.equal(got.refuse.at, want.at, `${where}: at`);
  }
  assert.ok(typeof got.refuse.hint === "string" && got.refuse.hint.length > 0, `${where}: a hint`);
}

const asSet = (list) => [...new Set(list)].sort();

/** Two Resolved: groups, parts and targets in order; names and hangs as sets. */
function sameResolved(got, want, where) {
  if (want.refuse) return sameRefusal(got, want.refuse, where, want.problems);
  assert.ok(!got.refuse, `${where}: refused ${JSON.stringify(got.refuse)}`);
  assert.deepEqual(got.figure, want.figure, `${where}: figure`);
  assert.deepEqual(got.groups, want.groups, `${where}: groups`);
  const part = (p) => ({ ...p, names: asSet(p.names), hangs: asSet(p.hangs) });
  assert.deepEqual(got.parts.map(part), want.parts.map(part), `${where}: parts`);
  assert.deepEqual(got.marks, want.marks, `${where}: marks`);
}

/** The state of a case's figure at its step of its run (a stored run, board.schema.json run). */
const runState = (c, session) => {
  const play = playRun(c.run);
  const runSess = runSession(session, c.run);
  return stateAt(c.figure, runSess, play, c.step ?? 0, new Map());
};

/** Every resolve case of the set, by id, for the cases that name one by `of`. */
let resolveCases = null;
function resolveCase(id) {
  if (!resolveCases) {
    resolveCases = new Map();
    const index = existsSync(INDEX) ? JSON.parse(readFileSync(INDEX, "utf8")) : { files: [] };
    for (const file of index.files.filter((f) => /^resolve\//.test(f))) for (const c of load(file).cases) resolveCases.set(c.id, c);
  }
  return resolveCases.get(id);
}

/** The Resolved a case works on: the out of the resolve case it names, its own, or its figure resolved. */
function resolvedOf(c) {
  if (c.of) {
    const source = resolveCase(c.of);
    assert.ok(source, `${c.id}: no resolve case ${c.of}`);
    return source.out;
  }
  if (c.resolved) return c.resolved;
  const session = sessionOf(c);
  const [state] = statesOf(c.figure, session);
  return resolve(c.figure, session, state);
}

/** The engine's own resolution of the figure an `of` case names, or null when there is none to compare. */
function ownResolvedOf(c) {
  if (!c.of) return null;
  const source = resolveCase(c.of);
  if (!source || source.build || source.out?.refuse) return null;
  const session = sessionOf(source);
  const [state] = source.state ? [source.state] : statesOf(source.figure, session);
  return resolve(source.figure, session, state);
}

/** Part keys as the paths of their parts in one resolution. */
const pathsOf = (resolved, keys) => keys.map((k) => resolved.parts.find((p) => p.key === k)?.path ?? `?${k}`);

/** End to end: the engine's resolution addressed by the engine names the parts the reference names. */
function sameEndToEnd(c, own, run, where) {
  if (!own) return;
  // A figure the engine itself refuses is the resolve case's failure, not this one's.
  if (own.refuse) return;
  const reference = resolvedOf(c);
  const want = run(reference);
  const got = run(own);
  if (want && want.refuse) {
    assert.ok(got && got.refuse, `${where}: end to end the engine answers ${JSON.stringify(got)} where the reference refuses ${want.refuse.code}`);
    assert.equal(got.refuse.code, want.refuse.code, `${where}: end to end, code`);
    return;
  }
  assert.ok(!(got && got.refuse), `${where}: end to end the engine refuses ${JSON.stringify(got?.refuse)}`);
  return [reference, own, want, got];
}

/** A board over the fakes opened through the page's calls (protocol.js), so a trace call the schema refuses is answered as the page answers it. */
async function livePage(c) {
  const gone = new Set();
  const { board } = await fakeBoard({ learner: c.learner ?? [], gone });
  const protocol = createProtocol({ board });
  let n = 0;
  const call = (request) => protocol.call({ v: 1, id: String((n += 1)), ...request });
  const open = c.open ?? sessionOf(c);
  const opened = await call({ op: "open", room: open.room ?? "lesson", facts: open.facts ?? {}, figures: open.figures ?? [], values: open.values ?? {}, runs: open.runs ?? c.runs ?? [] });
  assert.equal(opened.ok, true, `${c.id}: open ${JSON.stringify(opened.error)}`);
  return { board, call, gone };
}

/** A trace call's response against {held}, {refuse} or {error}. Returns whether the run was held. */
function sameTrace(got, want, where) {
  if (want.error) {
    assert.equal(got.ok, false, `${where}: expected the call refused ${want.error.code}, got ${JSON.stringify(got)}`);
    assert.equal(got.error.code, want.error.code, `${where}: error code`);
    return false;
  }
  assert.equal(got.ok, true, `${where}: ${JSON.stringify(got.error)}`);
  if (want.refuse) {
    assert.equal(got.held.ok, false, `${where}: expected a refusal ${want.refuse.code}, got ${JSON.stringify(got.held)}`);
    assert.equal(got.held.code, want.refuse.code, `${where}: code`);
    if (want.refuse.at !== undefined) assert.equal(got.held.at, want.refuse.at, `${where}: at`);
    assert.ok(typeof got.held.hint === "string" && got.held.hint.length > 0, `${where}: a hint`);
    return false;
  }
  assert.deepEqual(got.held, want.held, `${where}: held`);
  return true;
}

/**
 * Cue results by ok, and a refusal by code and at; a done cue's effects and a refusal's fix whole, when the case gives them
 * (figure.json engine.effects, refusal.fixes).
 */
function sameResults(got, want, where) {
  if (!want) return;
  assert.equal(got.length, want.length, `${where}: results`);
  want.forEach((r, j) => {
    assert.equal(got[j].ok, r.ok, `${where} cue ${j}: ${r.cue} ${JSON.stringify(got[j])}`);
    if (!r.ok) {
      assert.equal(got[j].code, r.code, `${where} cue ${j}: code`);
      if (r.at !== undefined) assert.equal(got[j].at, r.at, `${where} cue ${j}: at`);
      assert.deepEqual(got[j].fix, r.fix, `${where} cue ${j}: ${r.cue}: fix`);
    } else if (r.effects !== undefined) assert.deepEqual(got[j].effects, r.effects, `${where} cue ${j}: ${r.cue}: effects`);
  });
}

/** A report whole, its text compared on its own. */
function sameReport(got, want, where) {
  const { text, ...rest } = want;
  const { text: gotText, ...gotRest } = got;
  assert.deepEqual(gotRest, rest, `${where}: report`);
  if (text !== undefined) assert.equal(gotText, text, `${where}: report text`);
}

/** A runner for each kind of file, by its path in the set. */
const RUNNERS = [
  [/^numbers\.json$/, (c) => {
    assert.equal(numberText(double(c.value)), c.out, `${c.id}: ${c.value}`);
    assert.equal(estimateText(double(c.value)), c.estimate, `${c.id}: ${c.value} as an estimate`);
  }],
  [/^grouped\.json$/, (c) => assert.equal(fill(c.text, { state: { given: c.given }, where: "text" }).text, c.out, `${c.id}: ${c.what}`)],
  [/^markids\.json$/, (c) => assert.equal(markId(c.text), c.out, `${c.id}: ${JSON.stringify(c.text)}`)],
  [
    /^keys\.json$/,
    (c) => {
      const folded = keyOf(c.text);
      const wordsFolded = keyOf(c.words);
      assert.equal(folded, c.folded, `${c.id}: folded`);
      assert.equal(wordsFolded, c.wordsFolded, `${c.id}: wordsFolded`);
      assert.equal(folded === wordsFolded, c.exact, `${c.id}: exact`);
      assert.equal(wholeWord(wordsFolded, folded), c.whole, `${c.id}: whole`);
    },
  ],
  [
    /^resolve\//,
    (c) => {
      // The build refuses this figure with the format check, so no page holds it.
      if (c.build) return;
      const session = sessionOf(c);
      const [state] = c.state ? [c.state] : c.run && c.step !== undefined ? [runState(c, session)] : statesOf(c.figure, session);
      sameResolved(resolve(c.figure, session, state), expected(c, c.id, "out", "resolved", "expect"), c.id);
    },
  ],
  // Runs: the files under index.runs, which a client that performs run and step runs before client.json
  // lists both verbs. A session holds the runs the page holds.
  // The page chooses the walk of a run the trace call brings without one, by the build's rule.
  [/^runs\/choose/, (c) => assert.deepEqual(chooseSteps(c.trace, { teach: limitOf("teach", "lesson"), most: limitOf("steps", "lesson") }), c.out, c.id)],
  // The trace call, through the page's calls: the runs brought before it held, then the case's run, or forget.
  [
    /^live\/trace/,
    async (c) => {
      const want = expected(c, c.id, "out");
      const { board, call } = await livePage(c);
      for (const [i, run] of (c.before ?? []).entries()) assert.ok(!("ok" in ((await call({ op: "trace", run })).held ?? { ok: false })), `${c.id}: before[${i}] is held`);
      if (c.forget !== undefined) assert.equal((await call({ op: "trace", forget: c.forget })).ok, true, `${c.id}: forget`);
      else if (!sameTrace(await call({ op: "trace", run: c.run }), want, c.id)) return;
      assert.deepEqual(board.holds(), want.holds, `${c.id}: holds`);
    },
  ],
  // Sequences of tags, replies and the host's calls (trace, forget, args) on a board opened as board/ opens one.
  [
    /^live\/(?:board|args)/,
    async (c) => {
      const { board, call, gone } = await livePage(c);
      for (const [i, step] of c.steps.entries()) {
        const where = `${c.id} step ${i}`;
        const want = step.out ?? {};
        let report = null;
        if (step.trace) {
          sameTrace(await call({ op: "trace", run: step.trace }), want, where);
          report = board.report();
        } else if (step.forget !== undefined) {
          assert.equal((await call({ op: "trace", forget: step.forget })).ok, true, `${where}: forget`);
          report = board.report();
        } else if (step.args !== undefined) {
          const got = await call({ op: "args", cue: step.args });
          assert.equal(got.ok, true, `${where}: ${JSON.stringify(got.error)}`);
          const { hint, ...answer } = got.args;
          if (!answer.ok) assert.ok(typeof hint === "string" && hint.length > 0, `${where}: a hint`);
          const { hint: _h, ...wanted } = want.args;
          if (answer.ok) assert.deepEqual(answer, wanted, `${where}: args`);
          else {
            assert.equal(answer.code, wanted.code, `${where}: code`);
            if (wanted.at !== undefined) assert.equal(answer.at, wanted.at, `${where}: at`);
          }
        } else if (step.trial) {
          // The trial call (figure.json engine.trial): each tag's results, and the board left as it was.
          const got = await call({ op: "trial", tags: step.trial.tags, tag: step.trial.tag });
          assert.equal(got.ok, true, `${where}: ${JSON.stringify(got.error)}`);
          assert.equal(got.tried.length, want.tried.length, `${where}: tried`);
          want.tried.forEach((results, t) => sameResults(got.tried[t], results, `${where} tag ${t}`));
          report = board.report();
        } else {
          if (step.erase) gone.add(step.erase);
          const got = step.reply ? board.reply(step.reply, step.aimed ?? []) : step.erase ? { results: [], report: board.report() } : board.apply(step.tag, step.seq ?? i + 1);
          sameResults(got.results, want.results, where);
          if (step.reply && want.effects) assert.deepEqual(got.effects, want.effects, `${where}: effects`);
          report = got.report;
        }
        if (want.report) sameReport(report, want.report, where);
      }
    },
  ],
  [
    /^(?:runs|live)\/views/,
    (c) => {
      const want = expected(c, c.id, "out", "figure", "expect");
      const session = sessionOf(c);
      const run = (session.runs ?? []).find((r) => r.solution === c.run.solution && r.test === c.run.test);
      assert.ok(run, `${c.id}: the session holds the run`);
      const play = playRun(run);
      const view = runView(run, play, session.facts, session.room);
      const got = prepareRunView({ view, session, play, layout: fakeLayout, check: () => [], room: session.room });
      if (want.refuse) return sameRefusal(got, want.refuse, c.id);
      assert.ok(!got.refuse, `${c.id}: refused ${JSON.stringify(got.refuse)}`);
      assert.deepEqual(got.prep.figure, want.figure, `${c.id}: the run view`);
      assert.deepEqual(got.dropped, want.dropped, `${c.id}: dropped`);
      assert.deepEqual(got.shows, want.shows, `${c.id}: shows`);
    },
  ],
  [
    /^(?:runs|live)\/steps/,
    (c) => {
      const session = sessionOf(c);
      const want = expected(c, c.id, "out", "resolved", "expect");
      const data = c.figure.data ?? {};
      const run = (session.runs ?? []).find((r) => r.solution === data.run?.solution && r.test === (data.run?.test ?? data.test));
      const steps = Array.isArray(want) ? want : [want];
      if (!run) return sameResolved(resolve(c.figure, session, statesOf(c.figure, session)[0]), steps[0], c.id);
      // A figure written with its own walk (data.run) is stepped by it.
      const { solution: _s, test: _t, opens: _o, infinity: _i, ...walk } = data.run;
      const play = playRun(walk.steps ? { ...run, walk } : run);
      const runSess = runSession(session, run);
      const shared = new Map();
      steps.forEach((w, k) => sameResolved(resolve(c.figure, runSess, stateAt(c.figure, runSess, play, k, shared)), w, `${c.id} step ${k}`));
    },
  ],
  [
    /^(?:runs|live)\/lines/,
    async (c) => {
      const session = sessionOf(c);
      const want = expected(c, c.id, "out", "expect");
      const { board } = await fakeBoard({});
      board.open({ room: session.room, facts: session.facts, figures: session.figures ?? [], values: session.values ?? {}, runs: session.runs ?? [] });
      const cue = (text, seq) => board.apply({ text: `[BOARD ${text}]`, cues: [{ verb: text.split(" ")[0], text, args: {} }] }, seq);
      const ran = cue(`run ${c.run.solution} on ${c.run.test}`, 1);
      assert.ok(ran.results[0].ok, `${c.id}: ${JSON.stringify(ran.results[0])}`);
      assert.deepEqual(ran.report.run, want[0], `${c.id} step 0`);
      for (let k = 1; k < want.length; k += 1) assert.deepEqual(cue("step", k + 1).report.run, want[k], `${c.id} step ${k}`);
    },
  ],
  [
    /^made\//,
    (c) => {
      const want = expected(c, c.id, "out", "figure", "expect");
      const session = sessionOf(c);
      const got = made(c.cue, session);
      // out is the made figure and what resolve makes of it, or the made figure alone.
      const figure = want.figure ?? want;
      if (figure.refuse) return sameRefusal(got, figure.refuse, c.id, figure.problems);
      assert.deepEqual(got, figure, `${c.id}: figure`);
      if (want.resolved) sameResolved(resolve(got, session, statesOf(got, session)[0]), want.resolved, `${c.id}: resolved`);
    },
  ],
  [
    /^address\//,
    (c) => {
      const resolved = resolvedOf(c);
      assert.ok(!resolved.refuse, `${c.id}: the figure is refused ${JSON.stringify(resolved.refuse)}`);
      const want = expected(c, c.id, "out", "keys", "expect");
      const got = addressed(resolved, c.address, { near: c.near ?? [] });
      if (want && want.refuse) sameRefusal(got, want.refuse, c.id);
      else assert.deepEqual(got, want, `${c.id}: ${c.address}`);
      const own = ownResolvedOf(c);
      // near names keys of the reference's resolution: carried across by path.
      const nearIn = (r) => (c.near ?? []).map((k) => r.parts.find((p) => p.path === resolved.parts.find((q) => q.key === k)?.path)?.key ?? k);
      const both = sameEndToEnd(c, own, (r) => addressed(r, c.address, { near: nearIn(r) }), c.id);
      if (both) assert.deepEqual(pathsOf(both[1], both[3]), pathsOf(both[0], both[2]), `${c.id}: end to end, ${c.address}`);
    },
  ],
  [
    /^reveal\//,
    (c) => {
      const resolved = resolvedOf(c);
      assert.ok(!resolved.refuse, `${c.id}: the figure is refused ${JSON.stringify(resolved.refuse)}`);
      assert.deepEqual(revealPlan(resolved), expected(c, c.id, "out", "plan", "expect"), c.id);
      const own = ownResolvedOf(c);
      if (!own || own.refuse) return;
      const steps = (r) => revealPlan(r).map((s) => ({ group: s.group, keys: pathsOf(r, s.keys) }));
      assert.deepEqual(steps(own), steps(resolvedOf(c)), `${c.id}: end to end`);
    },
  ],
  [
    /^reports\//,
    (c) => {
      const report = c.report;
      const want = pick(c, "out", "text", "expect") ?? report.text;
      const { text, ...rest } = report;
      assert.equal(reportText(rest), typeof want === "string" ? want : want.text, c.id);
    },
  ],
  // A drawer's reply checked and stamped (figure.json engine.drawer): the stamped figure, or a refusal any of whose problems
  // the page may name.
  [
    /^drawer\/cases/,
    (c) => {
      const want = expected(c, c.id, "out");
      const got = drawerFigure(c.reply, c.session, c.said ?? null);
      if (want.refuse) return sameRefusal(got, want.refuse, c.id, want.problems);
      assert.ok(!got.refuse, `${c.id}: refused ${JSON.stringify(got.refuse)}`);
      assert.deepEqual(got.figure, want.figure, `${c.id}: the stamped figure`);
    },
  ],
  [
    /^(?:board\/|runs\/board|drawer\/board)/,
    async (c) => {
      const gone = new Set();
      const { board } = await fakeBoard({ learner: c.learner ?? [], gone });
      const open = c.open ?? sessionOf(c);
      board.open({ room: open.room ?? "lesson", facts: open.facts ?? {}, figures: open.figures ?? c.figures ?? [], values: open.values ?? {}, runs: open.runs ?? c.runs ?? [] });
      const steps = pick(c, "steps", "tags") ?? [];
      assert.ok(steps.length, `${c.id}: a board case holds steps`);
      for (const [i, step] of steps.entries()) {
        // A step is a tag the reader kept, the learner erasing a figure's ink, or the host hearing the teacher's reply.
        if (step.erase) gone.add(step.erase);
        const want = pick(step, "out", "expect") ?? step;
        if (step.figure) {
          // The figure call (figure.json engine.drawer): the draw cue's result for the drawer's reply.
          const got = board.figure(step.figure);
          sameResults([got.drawn], [want.drawn], `${c.id} step ${i}`);
          sameReport(board.report(), want.report, `${c.id} step ${i}`);
          continue;
        }
        if (step.trial) {
          // The trial call (figure.json engine.trial): each tag's results, and the board left as it was.
          const tried = board.trial(step.trial.tags, step.trial.tag, step.trial.seqs ?? null, step.trial.figures ?? []);
          assert.equal(tried.length, want.tried.length, `${c.id} step ${i}: tried`);
          want.tried.forEach((results, t) => sameResults(tried[t], results, `${c.id} step ${i} tag ${t}`));
          sameReport(board.report(), want.report, `${c.id} step ${i}`);
          continue;
        }
        const got = step.reply ? board.reply(step.reply, step.aimed ?? []) : step.erase ? { results: [], report: board.report() } : board.apply(step.tag, step.seq ?? i + 1);
        // A step holds results or a report to compare, beside its tag or under out or expect.
        assert.ok(want.results || want.report, `${c.id} step ${i}: no results or report to compare`);
        if (want.results) sameResults(got.results, want.results, `${c.id} step ${i}`);
        if (step.reply && want.effects) assert.deepEqual(got.effects, want.effects, `${c.id} step ${i}: effects`);
        if (want.report) {
          const { text, ...rest } = want.report;
          const { text: gotText, ...gotRest } = got.report;
          assert.deepEqual(gotRest, rest, `${c.id} step ${i}: report`);
          if (text !== undefined) assert.equal(gotText, text, `${c.id} step ${i}: report text`);
        }
      }
    },
  ],
];

const runnerOf = (file) => RUNNERS.find(([pattern]) => pattern.test(file))?.[1];
const elsewhere = (file) => ELSEWHERE.some((pattern) => pattern.test(file));

describe("conformance", { skip: existsSync(INDEX) ? false : `no conformance set at ${DIR}` }, () => {
  const index = existsSync(INDEX) ? JSON.parse(readFileSync(INDEX, "utf8")) : { files: [] };

  test("the set's client is this engine's", () => {
    assert.deepEqual(strip("client.json", index.client), client);
  });

  // Every client performs run, step and try (formats/client.json), so every file of the set is listed and run.
  const every = index.files;

  test("every file of the set has a runner, here or in the reader's and the sheet's", () => {
    const orphans = every.filter((file) => !runnerOf(file) && !elsewhere(file));
    assert.deepEqual(orphans, []);
  });

  for (const file of every.filter(runnerOf)) {
    test(file, async () => {
      const run = runnerOf(file);
      const { cases } = load(file);
      assert.ok(Array.isArray(cases) && cases.length, `${file} holds cases`);
      const failures = [];
      for (const c of cases) {
        try {
          await run(c);
        } catch (error) {
          failures.push(error.message.split("\n").slice(0, 6).join("\n"));
        }
      }
      assert.deepEqual(failures, [], `${failures.length} of ${cases.length} cases in ${file}`);
    });
  }
});
