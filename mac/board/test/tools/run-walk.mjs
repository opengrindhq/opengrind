// Walks every stored run of built question pages on the real board bundle in a headless browser, with no model: for each
// page it opens the board as a lesson does (the page's facts, figures, values and runs), then for each run sends
// `run <solution> on <test>` and a plain `step` to its last step, as the app would send them, one tag a call. Each call is
// pictured and measured as the board replay does it (board-replay.mjs), so a page can be checked before any lesson runs
// on it.
//
//   node test/tools/run-walk.mjs CATALOG_DIR [--ids a,b] [--out DIR] [--bundle DIR] [--size 900x640] [--browser PATH]
//                                [--json FILE]
//   node test/tools/run-walk.mjs --yours [CATALOG_DIR] [--cases FILE] [--ids a,b] [--limit N] [--slip OLD=>NEW] [--python PATH]
//                                [--out DIR] [--bundle DIR] [--size 900x640] [--browser PATH] [--json FILE]
//
// CATALOG_DIR is a build's output (q/<id>.json). For each page with board.runs it writes OUT/<id>/board-calls.jsonl and
// cues.jsonl, the same files `opengrind simulate` writes, and replays them into OUT/<id>/board-pictures. It prints, over
// every page: runs walked, calls the page refused, run lines over sheet.json report.runMost, and the view's counts
// (view-measure.mjs) over the run cues and over the steps. --json writes the same with a row a page.
//
// --yours walks the learner's own run instead, as the host and the teacher make it: the page is opened as a lesson
// does, then the host's calls (forget, then the trace call bringing a run named yours, with no walk, as the app records it),
// then `run yours`, then a plain `step` to the run's last step. The run is one of:
//   - with no CATALOG_DIR, each case of --cases (default jobs/verify/conformance/live/trace.json) whose run is yours, with
//     `before` held first. A case expected to be refused is checked against its refusal and not walked;
//   - with a CATALOG_DIR, a copy of each page's own Python solution with one slip, recorded by the Mac app's recorder
//     (record-yours.py): the first of up to --limit slips whose run the page holds is walked.
// It writes OUT/<id>/ the same files as the other mode, and report.json: a row a call, with the cue, the run line the teacher
// would be told and what the view showed (view-measure.mjs). It prints a line a run and the counts over all runs; it exits 1 when
// the page refused a call it should have drawn, held a run other than its case says, or gave no run line.

import { spawnSync } from "node:child_process";
import { existsSync, mkdirSync, readFileSync, readdirSync, writeFileSync } from "node:fs";
import path from "node:path";
import { fileURLToPath } from "node:url";

import { DEFAULT_BUNDLE, DEFAULT_SIZE, openBoardPage, parseSize } from "./board-page.mjs";
import { replay } from "./board-replay.mjs";
import { summarize } from "./view-measure.mjs";

const here = path.dirname(fileURLToPath(import.meta.url));
const SHEET = JSON.parse(readFileSync(path.resolve(here, "../../../../formats/sheet.json"), "utf8"));
/** sheet.json report.runMost: the most code points of a run line. */
export const RUN_MOST = SHEET.report.runMost;

/**
 * The calls and the cue log of walking every run of one page: the open, then for each run `run s on t` and `step` up to its
 * steps (facts.runs), each its own tag. Pure, for the test.
 */
export function walkCalls(page) {
  const board = page.board ?? {};
  const runs = board.facts?.runs ?? [];
  const calls = [{ request: { v: 1, id: "c1", op: "open", room: "lesson", facts: board.facts ?? {}, figures: board.figures ?? [], values: board.values ?? {}, runs: board.runs ?? [] }, response: null }];
  const cues = [];
  let seq = 0;
  const cue = (text, run) => {
    seq += 1;
    const verb = text.split(" ")[0];
    calls.push({ request: { v: 1, id: `c${calls.length + 1}`, op: "cue", seq, tag: { text: `[BOARD ${text}]`, cues: [{ verb, text, args: {} }] } }, response: null });
    cues.push({ order: cues.length + 1, t: seq, tag: `[BOARD ${text}]`, cue: text, verb, reader: "accepted", seq, drawnAt: seq, sentence: `${run.solution} on ${run.test}` });
  };
  for (const run of runs) {
    cue(`run ${run.solution} on ${run.test}`, run);
    for (let k = 1; k <= run.steps; k += 1) cue("step", run);
  }
  return { calls, cues };
}

const length = (text) => [...(text ?? "")].length;

/** Walks one page; returns its row. */
export async function walkPage(page, dir, options) {
  const { calls, cues } = walkCalls(page);
  mkdirSync(dir, { recursive: true });
  writeFileSync(path.join(dir, "board-calls.jsonl"), calls.map((c) => JSON.stringify(c)).join("\n") + "\n");
  writeFileSync(path.join(dir, "cues.jsonl"), cues.map((c) => JSON.stringify(c)).join("\n") + "\n");
  const rows = await replay(dir, options);
  const refused = rows.filter((r) => !r.replayed?.ok);
  const lines = rows.map((r) => length(r.run));
  const missing = rows.filter((r) => r.replayed?.ok && !r.run).length;
  return {
    id: page.id,
    runs: (page.board?.facts?.runs ?? []).length,
    calls: rows.length,
    refused: refused.map((r) => ({ cue: r.cue, code: r.replayed?.code, hint: r.replayed?.hint })),
    noRunLine: missing,
    runLineMost: lines.length ? Math.max(...lines) : 0,
    runLineOver: lines.filter((n) => n > RUN_MOST).length,
    runView: summarize(rows.filter((r) => r.verb === "run").map((r) => r.view)),
    steps: summarize(rows.filter((r) => r.verb === "step").map((r) => r.view)),
  };
}

/** The counts over every page's rows. */
export function totals(pages) {
  const sum = (key) => pages.reduce((n, p) => n + (typeof p[key] === "number" ? p[key] : p[key].length), 0);
  const view = (part) => Object.fromEntries(Object.keys(pages[0]?.[part] ?? {}).filter((k) => k !== "smallest")
    .map((k) => [k, pages.reduce((n, p) => n + (p[part][k] ?? 0), 0)]));
  return {
    pages: pages.length, runs: sum("runs"), calls: sum("calls"), refused: sum("refused"), noRunLine: sum("noRunLine"),
    runLineMost: Math.max(0, ...pages.map((p) => p.runLineMost)), runLineOver: sum("runLineOver"),
    runView: view("runView"), steps: view("steps"),
  };
}

// ------------------------------------------------------------------------------------------------------ the learner's run

const LIVE_TRACE = path.resolve(here, "../../../../jobs/verify/conformance/live/trace.json");
const RECORD_YOURS = path.join(here, "record-yours.py");

/** The open call of a lesson on a case's session. */
const openOf = (session) => ({ v: 1, id: "c1", op: "open", room: session.room ?? "lesson", facts: session.facts ?? {}, figures: session.figures ?? [], values: session.values ?? {}, runs: session.runs ?? [] });

/**
 * The host's calls that bring the learner's run, as the app makes them: the earlier runs of the case held as
 * they were, then forget unless the run is on values given (a try never forgets), then the trace call with the run and no walk.
 */
export function hostCalls(kase) {
  const calls = [];
  const trace = (run) => calls.push({ v: 1, op: "trace", run });
  for (const run of kase.before ?? []) trace(run);
  if (kase.run.test !== "given") calls.push({ v: 1, op: "trace", forget: "yours" });
  trace(kase.run);
  return calls;
}

/**
 * The calls and the cue log of walking the learner's run: the open, the host's calls, `run yours` and then `step` up to the
 * steps the page said it holds, each its own tag. Pure, for the test.
 */
export function yoursCalls(kase, steps) {
  const calls = [{ request: openOf(kase.session), response: null }];
  for (const call of hostCalls(kase)) calls.push({ request: { ...call, id: `c${calls.length + 1}` }, response: null });
  const cues = [];
  let seq = 0;
  const label = `yours on ${kase.run.test}`;
  const cue = (text) => {
    seq += 1;
    calls.push({ request: { v: 1, id: `c${calls.length + 1}`, op: "cue", seq, tag: { text: `[BOARD ${text}]`, cues: [{ verb: text.split(" ")[0], text, args: {} }] } }, response: null });
    cues.push({ order: cues.length + 1, t: seq, tag: `[BOARD ${text}]`, cue: text, verb: text.split(" ")[0], reader: "accepted", seq, drawnAt: seq, sentence: label });
  };
  cue(kase.run.test === "given" ? "run yours on given" : "run yours");
  for (let k = 1; k <= steps; k += 1) cue("step");
  return { calls, cues };
}

/** What the page says of the case's run when the host brings it: its held answer, or the refusal. Opens the page once. */
export async function probe(kase, options) {
  const page = await openBoardPage({ bundle: options.bundle, size: options.size, browser: options.browser });
  try {
    const opened = await page.call(openOf(kase.session));
    if (!opened?.ok) return { opened: false, code: opened?.error?.code, hint: opened?.error?.hint };
    let answer = null;
    for (const [i, call] of hostCalls(kase).entries()) answer = await page.call({ ...call, id: `p${i}` });
    if (!answer?.ok) return { opened: true, call: false, code: answer?.error?.code, hint: answer?.error?.hint };
    return { opened: true, call: true, held: answer.held };
  } finally {
    await page.close();
  }
}

/** The cases of a live conformance file that the walk takes: a run of yours (a forget case has none). */
export function liveCases(file) {
  const cases = JSON.parse(readFileSync(file, "utf8")).cases ?? [];
  return cases.filter((c) => c.run?.solution === "yours" && !c.out?.error);
}

/** Walks one case; returns its row. A case the page does not hold is a row with no calls. */
export async function walkYours(kase, dir, options) {
  const row = { id: kase.id, what: kase.what, slip: kase.slip ?? null, held: false, steps: 0, mismatch: null, calls: 0, refused: [], noRunLine: 0, endClause: null, runLineMost: 0, runLineOver: 0, runView: null, stepView: null };
  const seen = await probe(kase, options);
  if (!seen.opened || !seen.call) {
    row.mismatch = `the page did not take the host's calls: ${seen.code}: ${seen.hint}`;
    return row;
  }
  const held = seen.held;
  const want = kase.out;
  if (held?.ok === false) {
    row.refusal = { code: held.code, at: held.at };
    if (want?.held) row.mismatch = `expected a held run of ${want.held.steps} steps, the page refused it: ${held.code}`;
    else if (want?.refuse && want.refuse.code !== held.code) row.mismatch = `expected the refusal ${want.refuse.code}, the page refused ${held.code}`;
    return row;
  }
  if (want?.refuse) {
    row.mismatch = `expected the refusal ${want.refuse.code}, the page held the run (${held.steps} steps)`;
    return row;
  }
  if (want?.held && want.held.steps !== held.steps) row.mismatch = `expected ${want.held.steps} steps, the page holds ${held.steps}`;
  row.held = true;
  row.steps = held.steps;
  const { calls, cues } = yoursCalls(kase, held.steps);
  mkdirSync(dir, { recursive: true });
  writeFileSync(path.join(dir, "board-calls.jsonl"), calls.map((c) => JSON.stringify(c)).join("\n") + "\n");
  writeFileSync(path.join(dir, "cues.jsonl"), cues.map((c) => JSON.stringify(c)).join("\n") + "\n");
  if (kase.code) writeFileSync(path.join(dir, "yours.py"), kase.code);
  const rows = await replay(dir, { ...options, out: path.join(dir, "board-pictures") });
  const lines = rows.map((r) => length(r.run));
  row.calls = rows.length;
  row.refused = rows.filter((r) => !r.replayed?.ok).map((r) => ({ cue: r.cue, code: r.replayed?.code, hint: r.replayed?.hint }));
  row.noRunLine = rows.filter((r) => r.replayed?.ok && !r.run).length;
  row.runLineMost = lines.length ? Math.max(...lines) : 0;
  row.runLineOver = lines.filter((n) => n > RUN_MOST).length;
  row.runView = summarize(rows.filter((r) => r.verb === "run").map((r) => r.view));
  row.stepView = summarize(rows.filter((r) => r.verb === "step").map((r) => r.view));
  // The last step says where the run ended: what it returned against what the test expects, or the error it stopped with.
  const last = rows.at(-1)?.run ?? "";
  row.endClause = /At the end it returns|It stops here/.test(last);
  row.endLine = last;
  writeFileSync(path.join(dir, "report.json"), JSON.stringify({ id: kase.id, what: kase.what, held, rows: rows.map((r) => ({ cue: r.cue, picture: r.picture, runLine: r.run ?? null, page: r.replayed, view: r.view })) }, null, 1) + "\n");
  return row;
}

/** The counts over every walked run. */
export function yoursTotals(rows) {
  const view = (part) => Object.fromEntries(Object.keys(rows.find((r) => r[part])?.[part] ?? {}).filter((k) => k !== "smallest")
    .map((k) => [k, rows.reduce((n, r) => n + (r[part]?.[k] ?? 0), 0)]));
  return {
    runs: rows.length, held: rows.filter((r) => r.held).length, notHeld: rows.filter((r) => !r.held && !r.mismatch).length,
    mismatch: rows.filter((r) => r.mismatch).length, steps: rows.reduce((n, r) => n + r.steps, 0), calls: rows.reduce((n, r) => n + r.calls, 0),
    refused: rows.reduce((n, r) => n + r.refused.length, 0), noRunLine: rows.reduce((n, r) => n + r.noRunLine, 0),
    noEnd: rows.filter((r) => r.held && !r.endClause).length, runLineMost: Math.max(0, ...rows.map((r) => r.runLineMost)),
    runLineOver: rows.reduce((n, r) => n + r.runLineOver, 0), runView: view("runView"), stepView: view("stepView"),
  };
}

/** The slipped copies of a page's own solution, recorded: record-yours.py's cases. */
function recordSlips(file, { python, limit, slip }) {
  const args = [RECORD_YOURS, file, "--limit", String(limit), ...(slip ? ["--slip", slip] : [])];
  const done = spawnSync(python, args, { encoding: "utf8", maxBuffer: 1 << 28 });
  if (done.status !== 0) throw new Error(`record-yours.py failed: ${done.stderr.slice(-600)}`);
  return JSON.parse(done.stdout);
}

/** The Python for record-yours.py: --python, OPENGRIND_PYTHON, the repository's venv, else python3 on the path. */
function pythonOf(flag) {
  const venv = path.resolve(here, "../../../../.venv/bin/python");
  return flag ?? process.env.OPENGRIND_PYTHON ?? (existsSync(venv) ? venv : "python3");
}

async function mainYours({ take, root, ids, out, options }) {
  const rows = [];
  const say = (row) => process.stderr.write(`${row.id}: ${row.mismatch ? `MISMATCH ${row.mismatch}` : row.refusal ? `not held (${row.refusal.code}), as expected` : `${row.steps} steps, ${row.calls} calls, ${row.refused.length} refused, run line at most ${row.runLineMost}${row.endClause ? "" : ", NO END"}`}${row.slip ? ` (${row.slip})` : ""}\n`);
  if (root) {
    const python = pythonOf(take("--python"));
    const limit = Number(take("--limit") ?? 4);
    for (const file of readdirSync(path.join(root, "q")).filter((f) => f.endsWith(".json")).sort()) {
      const page = JSON.parse(readFileSync(path.join(root, "q", file), "utf8"));
      if (!(page.board?.runs ?? []).length || (ids && !ids.includes(page.id))) continue;
      const cases = recordSlips(path.join(root, "q", file), { python, limit, slip: take("--slip") });
      if (!cases.length) {
        process.stderr.write(`${page.id}: no slip of its solution fails a test the learner would see\n`);
        continue;
      }
      let walked = null;
      for (const kase of cases) {
        const row = await walkYours(kase, path.join(out, kase.id), options);
        if (row.held || row.mismatch) { walked = row; break; }
        process.stderr.write(`${kase.id}: not held (${row.refusal?.code}); trying the next slip\n`);
      }
      if (walked) { rows.push(walked); say(walked); }
      else process.stderr.write(`${page.id}: none of ${cases.length} slips was held by the page\n`);
    }
  } else {
    for (const kase of liveCases(path.resolve(take("--cases") ?? LIVE_TRACE))) {
      if (ids && !ids.includes(kase.id)) continue;
      const row = await walkYours(kase, path.join(out, kase.id), options);
      rows.push(row);
      say(row);
    }
  }
  const all = yoursTotals(rows);
  if (take("--json")) writeFileSync(path.resolve(take("--json")), JSON.stringify({ totals: all, runs: rows }, null, 1) + "\n");
  process.stdout.write(JSON.stringify(all) + "\n");
  if (all.refused || all.mismatch || all.noRunLine || all.noEnd || all.runLineOver || !rows.length) process.exitCode = 1;
}

async function main(args) {
  const yours = args.includes("--yours");
  const argv = args.filter((a) => a !== "--yours");
  const take = (flag) => {
    const i = argv.indexOf(flag);
    return i >= 0 ? argv[i + 1] : undefined;
  };
  const root = argv.find((a, i) => !a.startsWith("--") && !(i > 0 && argv[i - 1].startsWith("--")));
  if (!root && !yours) {
    process.stderr.write("usage: node run-walk.mjs CATALOG_DIR [--ids a,b] [--out DIR] [--bundle DIR] [--size 900x640] [--browser PATH] [--json FILE]\n       node run-walk.mjs --yours [CATALOG_DIR] [--cases FILE] [--ids a,b] [--limit N] [--slip OLD=>NEW] [--python PATH] [--out DIR] ...\n");
    process.exit(2);
  }
  const ids = take("--ids")?.split(",").filter(Boolean);
  const out = path.resolve(take("--out") ?? path.join(root ?? ".", yours ? "run-walk-yours" : "run-walk"));
  const options = {
    bundle: take("--bundle") ? path.resolve(take("--bundle")) : DEFAULT_BUNDLE,
    size: take("--size") ? parseSize(take("--size")) : DEFAULT_SIZE,
    browser: take("--browser"),
  };
  if (yours) return mainYours({ take, root, ids, out, options });
  const files = readdirSync(path.join(root, "q")).filter((f) => f.endsWith(".json")).sort();
  const pages = [];
  for (const file of files) {
    const page = JSON.parse(readFileSync(path.join(root, "q", file), "utf8"));
    if (!(page.board?.runs ?? []).length || (ids && !ids.includes(page.id))) continue;
    const dir = path.join(out, page.id);
    const row = await walkPage(page, dir, { ...options, out: path.join(dir, "board-pictures") });
    pages.push(row);
    process.stderr.write(`${page.id}: ${row.runs} runs, ${row.calls} calls, ${row.refused.length} refused, run line at most ${row.runLineMost}, step cue out of the free area ${row.steps.cuedOut} of ${row.steps.cues}\n`);
  }
  const all = totals(pages);
  if (take("--json")) writeFileSync(path.resolve(take("--json")), JSON.stringify({ totals: all, pages }, null, 1) + "\n");
  process.stdout.write(JSON.stringify(all) + "\n");
  if (all.refused || all.runLineOver || all.noRunLine) process.exitCode = 1;
}

if (process.argv[1] && path.resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  main(process.argv.slice(2)).catch((error) => {
    process.stderr.write(`run-walk: ${error.message}\n`);
    process.exit(1);
  });
}
