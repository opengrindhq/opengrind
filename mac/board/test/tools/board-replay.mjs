// Plays a simulated session's board calls on the real board bundle in a headless browser and saves a picture for every cue,
// with an index that puts each picture beside the line being said, the cue and the learner's last message.
//
//   node test/tools/board-replay.mjs RUN_DIR [--out DIR] [--bundle DIR] [--size 900x640] [--scale 1] [--theme light|dark]
//                                    [--browser PATH]
//
// RUN_DIR is an `opengrind simulate --out` folder: board-calls.jsonl (every call the app would make, the open
// with the question's board data first) and cues.jsonl (every cue the reader read, with its verdicts). The calls go through
// window.opengrind.board.call, the entry the app's web view calls, in order, on whatever bundle is on disk (the app's by
// default). A reply heard (op reply, which ages marks) and the host's calls of live try (op trace: a run of the learner's, or
// forget; op args) are made where they were written and get no picture of their own, so a run of yours is held when its cue
// comes. The pictures go to RUN_DIR/board-pictures unless --out says otherwise:
//
//   open.png            the board after open
//   call-<seq>.png      after each tag of cues, once the page has settled (drawing in, laser gone, view still, two frames
//                       painted); call-<seq>-laser.png when it points, once the drawing is in, mid-way round the laser's loop
//   cue-<order>.png     one a cue: its tag's picture, or for a cue never drawn (refused, or its line cut off), the board as
//                       it stood when the cue was read
//   index.json          one row a cue: its picture, time, sentence, line, learner, the reader's and the page's verdicts,
//                       whether the replayed page agreed with the page in the session, and what the view showed after its
//                       tag (view-measure.mjs)
//   view.json           the page's numbers after each call (view-measure.mjs PROBE), for measuring again
//   index.html          the same rows, pictures beside them
//
// It prints the view's counts over the run's cues: ink under the tool bar or the zoom buttons, a figure cut by the view's
// edge, an older figure cut, the figure in focus cut though it fits, the cue's part out of the free area, and words under
// 10 px on screen. The pictures are at the scale asked (1 by default); at 1 the browser draws small digits less cleanly
// than the app's 2× screen, so check a doubtful glyph with --scale 2.

import { copyFileSync, existsSync, mkdirSync, readFileSync, writeFileSync } from "node:fs";
import path from "node:path";
import { fileURLToPath } from "node:url";

import { DEFAULT_BUNDLE, DEFAULT_SIZE, openBoardPage, parseSize } from "./board-page.mjs";
import { PROBE, measure, summarize } from "./view-measure.mjs";

/** A JSON-lines file as a list; a missing file is empty. */
export function readLines(file) {
  if (!existsSync(file)) return [];
  return readFileSync(file, "utf8").split("\n").filter((l) => l.trim()).map((l) => JSON.parse(l));
}

/** Whether a tag of cues points: the picture mid-way shows the laser, which is gone once the board settles. */
const points = (request) => (request?.tag?.cues ?? []).some((c) => c.verb === "point");

/**
 * The replay's steps, in order, from the calls and the cues: each call to make, and for each cue, which call's picture is
 * its own. A cue that reached the page takes its tag's picture; any other cue takes the board as it stood when it was read
 * (every call drawn at or before that time made first). Pure, for the test.
 */
export function plan(calls, cues) {
  const requests = calls.map((c) => c.request);
  const open = requests.find((r) => r?.op === "open") ?? null;
  const cueCalls = requests.filter((r) => r?.op === "cue").sort((a, b) => a.seq - b.seq);
  // A reply heard (op reply, the marks' ageing) and the host's own calls of live try (op trace, with a run the app recorded or
  // with forget; op args, what a try cue will run) are made just before the first cue call written after them, in the order
  // written. A drawer's figure (op figure) is put there too, and pictured when it is put up.
  const host = (op) => op === "trace" || op === "args" || op === "trial" || op === "figure";
  const replies = requests.map((r, i) => [r, i]).filter(([r]) => r?.op === "reply" || host(r?.op));
  const at = new Map(requests.map((r, i) => [r, i]));
  const drawnAt = new Map();
  for (const cue of cues) if (cue.seq != null && cue.drawnAt != null && !drawnAt.has(cue.seq)) drawnAt.set(cue.seq, cue.drawnAt);
  const steps = [];
  let next = 0;
  let last = "open";
  const repliesBefore = (index) => {
    while (replies.length && replies[0][1] < index) {
      const request = replies.shift()[0];
      steps.push({ kind: host(request.op) ? request.op : "reply", request });
    }
  };
  const callThrough = (done) => {
    while (next < cueCalls.length && done(cueCalls[next])) {
      const request = cueCalls[next];
      repliesBefore(at.get(request));
      last = `call-${request.seq}`;
      steps.push({ kind: "call", request, picture: last, laser: points(request) ? `${last}-laser` : null });
      next += 1;
    }
  };
  for (const cue of [...cues].sort((a, b) => a.order - b.order)) {
    if (cue.seq != null) callThrough((r) => r.seq <= cue.seq);
    else callThrough((r) => (drawnAt.get(r.seq) ?? Infinity) <= cue.t);
    steps.push({ kind: "cue", cue, picture: cue.seq != null ? `call-${cue.seq}` : last });
  }
  callThrough(() => true);
  repliesBefore(Infinity);
  return { open, steps };
}

/** What a host call of live try (trace, forget, args) and the page's answer came to, as one log line. */
export function hostCallText(request, response) {
  if (request.op === "trial") {
    // The pre-flight: what the tag would do, before its sentence was spoken; the board is left as it was.
    if (!response?.ok) return `trial ${request.tag?.text}: ${response?.error?.code}`;
    const last = response.tried?.at(-1) ?? [];
    return `trial ${request.tag?.text}: ${last.map((r) => (r.ok ? "ok" : `${r.code}${r.fix ? (r.fix.sure ? " (sure fix)" : " (fix)") : ""}`)).join(" ")}`;
  }
  if (request.op === "figure") {
    // A drawer's figure tried before its draw cue's word: the board is left as it was.
    const d = response?.drawn;
    return `figure tried for ${request.cue}: ${d?.ok ? "ok" : d?.code ?? response?.error?.code}`;
  }
  if (request.op === "args") {
    const a = response?.args;
    if (!response?.ok) return `args ${request.cue}: ${response?.error?.code}`;
    return `args ${request.cue}: ${a?.ok === false ? a.code : `${a?.solution} on ${a?.test}${a?.held ? ", held" : ""}`}`;
  }
  if (request.forget !== undefined) return `forget ${request.forget}: ${response?.ok ? "done" : response?.error?.code}`;
  const what = `trace ${request.run?.solution} on ${request.run?.test}`;
  if (!response?.ok) return `${what}: ${response?.error?.code}`;
  const held = response.held;
  return `${what}: ${held?.ok === false ? `not held, ${held.code}` : `held, ${held?.steps} steps`}`;
}

const escape = (text) => String(text ?? "").replace(/[&<>"]/g, (c) => ({ "&": "&amp;", "<": "&lt;", ">": "&gt;", '"': "&quot;" })[c]);
const clock = (t) => (t == null ? "" : `${Math.floor(t / 60)}:${String(Math.floor(t % 60)).padStart(2, "0")}`);

/** The page's verdict as one short line. */
export function verdictText(page) {
  if (!page) return "";
  if (page.ok) return page.did ? `the page drew it: ${page.did}` : "the page drew it";
  return `the page refused it: ${page.code ?? "?"}${page.hint ? ` (${page.hint})` : ""}`;
}

/** index.html: one row a cue, its picture on the left. */
export function indexHTML(rows, title) {
  const body = rows.map((row) => {
    const reader = row.reader === "accepted" ? "the reader accepted it" : `the reader refused it: ${row.code ?? "?"}${row.hint ? ` (${row.hint})` : ""}`;
    const page = row.seq == null ? (row.reader === "accepted" ? "never reached its word" : "") : verdictText(row.replayed ?? row.page);
    const differs = row.agrees === false ? `<p class="warn">The session's page said: ${escape(verdictText(row.page))}</p>` : "";
    const laser = row.laser ? `<a href="${escape(row.laser)}">laser frame</a>` : "";
    return `<tr>
<td class="pic"><a href="${escape(row.picture)}"><img src="${escape(row.picture)}" loading="lazy" alt="board after cue ${row.order}"></a>${laser}</td>
<td><p class="meta">#${row.order} · ${clock(row.t)}${row.seq != null ? ` · seq ${row.seq}` : ""}</p>
<p class="cue"><code>${escape(row.cue || row.tag)}</code></p>
<p class="${row.reader === "accepted" ? "ok" : "warn"}">${escape(reader)}</p>
${page ? `<p class="${(row.replayed ?? row.page)?.ok === false ? "warn" : "ok"}">${escape(page)}</p>` : ""}${differs}
<p class="said"><b>Said:</b> ${escape(row.sentence ?? "")}</p>
${row.run ? `<p class="run"><b>Run line:</b> ${escape(row.run)}</p>` : ""}
${row.line && row.line !== row.sentence ? `<details><summary>Whole line</summary><p>${escape(row.line)}</p></details>` : ""}
<p class="learner"><b>Learner before:</b> ${escape(row.learner ?? "—")}</p></td>
</tr>`;
  });
  return `<!doctype html>
<html lang="en"><head><meta charset="utf-8"><title>${escape(title)}</title>
<style>
body { font: 14px -apple-system, system-ui, sans-serif; margin: 16px; color: #1d1d1f; background: #fff; }
table { border-collapse: collapse; width: 100%; }
td { vertical-align: top; padding: 10px; border-bottom: 1px solid #ddd; }
td.pic { width: 460px; }
td.pic img { width: 450px; border: 1px solid #ccc; display: block; }
p { margin: 4px 0; }
.meta { color: #666; } .ok { color: #2a7a2a; } .warn { color: #b3261e; }
code { white-space: pre-wrap; }
</style></head><body>
<h1>${escape(title)}</h1>
<table>${body.join("\n")}</table>
</body></html>
`;
}

/** Replays RUN_DIR's calls; returns the index rows. */
export async function replay(runDir, { out = path.join(runDir, "board-pictures"), bundle = DEFAULT_BUNDLE, size = DEFAULT_SIZE, scale = 1, theme = "light", browser, log = () => {} } = {}) {
  const calls = readLines(path.join(runDir, "board-calls.jsonl"));
  const cues = readLines(path.join(runDir, "cues.jsonl"));
  const { open, steps } = plan(calls, cues);
  if (!open) throw new Error(`no open call in ${path.join(runDir, "board-calls.jsonl")}`);
  mkdirSync(out, { recursive: true });
  const replayed = new Map();
  /** seq → what the view showed after it (view-measure.mjs). */
  const measured = new Map();
  /** The page's numbers after each call, in order, so the counts can be read again without replaying. */
  const probes = [];
  const page = await openBoardPage({ bundle, size, scale, theme, browser });
  const rows = [];
  let figures = 0;
  try {
    const opened = await page.call(open);
    if (!opened?.ok) throw new Error(`the board did not open: ${opened?.error?.code}: ${opened?.error?.hint}`);
    await page.settle();
    await page.shot(path.join(out, "open.png"));
    let before = await page.evaluate(PROBE);
    for (const step of steps) {
      if (step.kind === "figure" && !step.request.trial) {
        const response = await page.call(step.request);
        const drawn = response?.drawn;
        figures += 1;
        await page.settle();
        await page.shot(path.join(out, `figure-${figures}.png`));
        before = await page.evaluate(PROBE);
        log(`figure for ${step.request.cue}: ${drawn?.ok ? drawn.did : `${drawn?.code ?? response?.error?.code}: ${drawn?.hint ?? response?.error?.hint ?? ""}`} (figure-${figures}.png)`);
        continue;
      }
      if (step.kind === "trace" || step.kind === "args" || step.kind === "trial" || step.kind === "figure") {
        const response = await page.call(step.request);
        log(hostCallText(step.request, response));
        continue;
      }
      if (step.kind === "reply") {
        const response = await page.call(step.request);
        await page.settle();
        before = await page.evaluate(PROBE);
        const aged = response?.report?.aged ?? [];
        log(`reply ${step.request.reply}: ${response?.ok ? (aged.length ? `took off ${aged.map((a) => `${a.id} on ${a.figure}`).join(", ")}` : "nothing aged") : response?.error?.code}`);
        continue;
      }
      if (step.kind === "call") {
        const response = await page.call(step.request);
        replayed.set(step.request.seq, response);
        if (step.laser) {
          await page.laser();
          await page.shot(path.join(out, `${step.laser}.png`));
        }
        await page.settle();
        await page.shot(path.join(out, `${step.picture}.png`));
        const after = await page.evaluate(PROBE);
        // It pointed when a point of the tag was drawn; a refused one leaves the laser where it was.
        const pointed = (response?.results ?? []).some((r) => r.ok && /^point\b/.test(r.cue ?? ""));
        const cue = { focus: response?.report?.focus ?? null, points: Boolean(step.laser) && pointed };
        measured.set(step.request.seq, measure(after, { ...cue, before }));
        probes.push({ seq: step.request.seq, ...cue, probe: after });
        before = after;
        log(`seq ${step.request.seq}: ${response?.ok ? (response.results ?? []).map((r) => (r.ok ? "ok" : r.code)).join(" ") : response?.error?.code}`);
        continue;
      }
      const { cue } = step;
      const name = `cue-${String(cue.order).padStart(3, "0")}.png`;
      copyFileSync(path.join(out, `${step.picture}.png`), path.join(out, name));
      const response = cue.seq != null ? replayed.get(cue.seq) : null;
      const result = response?.ok ? (response.results ?? []).find((r) => r.cue === cue.cue) : null;
      const again = cue.seq == null ? null
        : response?.ok ? (result ? { ok: result.ok, did: result.did, code: result.code, hint: result.hint } : null)
          : { ok: false, code: response?.error?.code ?? "not-open", hint: response?.error?.hint };
      const laserFile = cue.seq != null && points(steps.find((s) => s.kind === "call" && s.request.seq === cue.seq)?.request) ? `call-${cue.seq}-laser.png` : null;
      // Null when there is nothing to compare: no page in the session, or a cue that never reached it.
      const agrees = cue.page && again ? cue.page.ok === again.ok && (cue.page.code ?? null) === (again.code ?? null) : null;
      // The run line the page gave after the cue's tag, when a run is on the board: what the teacher was told next.
      const runText = response?.ok ? response.report?.run?.text ?? null : null;
      rows.push({ ...cue, picture: name, laser: laserFile, replayed: again, agrees, view: cue.seq != null ? measured.get(cue.seq) ?? null : null, ...(runText ? { run: runText } : {}) });
    }
  } finally {
    await page.close();
  }
  writeFileSync(path.join(out, "index.json"), JSON.stringify(rows, null, 1) + "\n");
  writeFileSync(path.join(out, "view.json"), JSON.stringify(probes) + "\n");
  writeFileSync(path.join(out, "index.html"), indexHTML(rows, `Board replay: ${path.basename(path.resolve(runDir))}`));
  return rows;
}

async function main(argv) {
  const take = (flag) => {
    const i = argv.indexOf(flag);
    return i >= 0 ? argv[i + 1] : undefined;
  };
  const runDir = argv.find((a, i) => !a.startsWith("--") && !(i > 0 && argv[i - 1].startsWith("--")));
  if (!runDir) {
    process.stderr.write("usage: node board-replay.mjs RUN_DIR [--out DIR] [--bundle DIR] [--size 900x640] [--scale 1] [--theme light|dark] [--browser PATH]\n");
    process.exit(2);
  }
  const out = take("--out") ? path.resolve(take("--out")) : path.join(path.resolve(runDir), "board-pictures");
  const rows = await replay(path.resolve(runDir), {
    out,
    bundle: take("--bundle") ? path.resolve(take("--bundle")) : DEFAULT_BUNDLE,
    size: take("--size") ? parseSize(take("--size")) : DEFAULT_SIZE,
    scale: Number(take("--scale") ?? 1),
    theme: take("--theme") ?? "light",
    browser: take("--browser"),
    log: (line) => process.stderr.write(line + "\n"),
  });
  const refused = rows.filter((r) => r.reader === "refused").length;
  const pageRefused = rows.filter((r) => r.replayed && !r.replayed.ok).length;
  const differ = rows.filter((r) => r.agrees === false).length;
  // Refused by the page after their word (cues.jsonl page), and each tag's pre-flight verdict once.
  const late = rows.filter((r) => r.page && r.page.ok === false && r.drawnAt != null).length;
  const verdicts = {};
  for (const tag of new Set(rows.filter((r) => r.preflight).map((r) => r.tag))) {
    const v = rows.find((r) => r.tag === tag && r.preflight).preflight.replace(/^refused [^,]*, /, "").replace(/:.*$/, "");
    verdicts[v] = (verdicts[v] ?? 0) + 1;
  }
  const from = rows.filter((r) => r.from).length;
  process.stdout.write(`${rows.length} cues: ${refused} refused by the reader, ${pageRefused} refused by the page${differ ? `, ${differ} answered differently from the session` : ""}. Pictures and index.html in ${out}\n`);
  process.stdout.write(`pre-flight: ${JSON.stringify(verdicts)}; ${from} cues drawn as a fix or a repair; ${late} refused by the page after their word\n`);
  process.stdout.write(`view: ${JSON.stringify(summarize(rows.map((r) => r.view)))}\n`);
}

if (process.argv[1] && path.resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  main(process.argv.slice(2)).catch((error) => {
    process.stderr.write(`board-replay: ${error.message}\n`);
    process.exit(1);
  });
}
