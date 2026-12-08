#!/usr/bin/env node
// Every worked line works (plan section 5): for every question with a board and every room, the
// worked lines of its sheet, rendered with this build's verbs, are read by the app's cue reader
// (`opengrind dev cues`) and applied by the board engine in node on that question's facts and
// figures, in the order show, see, put, add, the marks, point, unmark, clear. Each must succeed. This
// proves the sheet never teaches a line the board refuses; it says nothing of how well a model writes.
//
//   node mac/board/test/tools/worked-lines.mjs --pages dist/q [--replies DIR] [--layout fake] [--rooms lesson,interview]
//
// The opengrind command is $OPENGRIND_CLI. --replies replays saved replies as well: every reply under
// DIR/replies/voice/<question>/<room>/<moment>/c.json (the arm with the session sheet) is cut into its
// tags, read and applied in order, and the codes are counted. Replies are read in place, never copied.
// A worked line that marks (a mark, a point, an unmark or a clear) is applied on a board of its own holding what the sheet's
// earlier lines put up, so the sheet's marks never crowd each other out (workedFailures).
// --layout fake swaps the layout, the mark placer and the check for stand-ins that refuse nothing, to
// test the reader and the state machine alone. Exit 1 when a worked line fails; replies only count.

import { spawnSync } from "node:child_process";
import { existsSync, readFileSync, readdirSync, statSync } from "node:fs";
import path from "node:path";
import { pathToFileURL } from "node:url";

import { createBoard } from "../../src/engine/board.js";
import { client, cues as CUES } from "../../src/engine/formats.js";
import { fakeHost, fakeLayout, fakePlaceMarks } from "../engine/board-fakes.mjs";

export const ORDER = ["show", "see", "put", "add", "pointer", "highlight", "bracket", "cross", "arrow", "callout", "note", "picture", "point", "unmark", "clear"];
const TAG = new RegExp(CUES.tag.wrapper, "g");

function options(argv) {
  const out = { pages: null, replies: null, layout: "real", rooms: null, examples: null };
  for (let i = 2; i < argv.length; i++) {
    const [flag, value] = [argv[i], argv[i + 1]];
    if (flag === "--pages") out.pages = value;
    else if (flag === "--replies") out.replies = value;
    else if (flag === "--layout") out.layout = value;
    else if (flag === "--rooms") out.rooms = value.split(",");
    else if (flag === "--examples") out.examples = value;
    else throw new Error(`unknown argument ${flag}`);
    i += 1;
  }
  if (!out.pages) throw new Error("--pages DIR is needed: the built question pages");
  return out;
}

/** Every page with a board, by id. */
export function pages(dir) {
  const out = new Map();
  for (const file of readdirSync(dir).filter((f) => f.endsWith(".json")).sort()) {
    const page = JSON.parse(readFileSync(path.join(dir, file), "utf8"));
    if (page.board) out.set(page.id ?? path.basename(file, ".json"), page.board);
  }
  return out;
}

/** Runs a command over JSON lines: one line in for each of `lines`, the lines it prints back, parsed. */
export function jsonLines(bin, args, lines) {
  const run = spawnSync(bin, args, { input: lines.map((l) => JSON.stringify(l)).join("\n") + "\n", encoding: "utf8", maxBuffer: 1 << 30 });
  if (run.status !== 0) throw new Error(`${path.basename(bin)} ${args.join(" ")}: ${(run.stderr ?? run.error?.message ?? "").trim()}`);
  return run.stdout.split("\n").filter((l) => l.trim()).map((l) => JSON.parse(l));
}

/** Runs an opengrind dev command over JSON lines. */
export function cli(args, lines) {
  const bin = process.env.OPENGRIND_CLI;
  if (!bin || !existsSync(bin)) throw new Error("set OPENGRIND_CLI to the opengrind command");
  return jsonLines(bin, args, lines);
}

/** The pieces the board is given: the real layout or stand-ins. */
export async function pieces(kind) {
  if (kind === "fake") return { layout: fakeLayout, placeMarks: fakePlaceMarks(), check: () => [] };
  const { layout } = await import("../../src/engine/layout/index.js");
  const { placeMarks } = await import("../../src/engine/layout/marks.js");
  const { check } = await import("../../src/engine/layout/check.js");
  return { layout, placeMarks, check };
}

/** A board opened on one question in one room; with `runs`, holding the page's stored runs as well; on `host` when given. */
export function boardFor(parts, data, room, runs, host = fakeHost()) {
  const board = createBoard({ ...parts, host });
  board.open({ room, facts: data.facts, figures: data.figures ?? [], values: data.values ?? {}, ...(runs ? { runs } : {}) });
  return board;
}

/** The worked lines of a sheet: each whole line that is one tag. */
export const workedLines = (text) => text.split("\n").filter((line) => /^\[BOARD [^\[\]]+\]$/.test(line.trim())).map((line) => line.trim());
export const verbOf = (tag) => tag.slice("[BOARD ".length).split(/[\s\]]/)[0];

/** The reader's now for a fresh reply; `extra` adds or replaces fields (said, sentence, turn, inputs). */
export const nowFor = (room, facts, counts = { cues: 0, points: 0 }, extra = {}) => ({ room, has: facts.has, can: client.verbs, held: [], said: [], counts, ...extra });

/** Counts a reply's cues so far as the reader does when it gives no counts back. */
function counted(counts, tag) {
  const out = { ...counts };
  for (const cue of tag?.cues ?? []) {
    if (cue.verb === "point") out.points += (cue.args?.where ?? []).length;
    else out.cues += 1;
  }
  return out;
}

function tally(map, key, example) {
  const entry = map.get(key) ?? { n: 0, examples: [], all: [] };
  entry.n += 1;
  entry.all.push(example);
  if (entry.examples.length < 3) entry.examples.push(example);
  map.set(key, entry);
}

/** One job a sheet: its question's board data and its worked lines in the order they are applied. */
export function workedJobs(sheets, all) {
  const jobs = [];
  for (const sheet of sheets) {
    const data = all.get(sheet.id);
    if (!data) continue;
    const lines = workedLines(sheet.text).filter((tag) => client.verbs.includes(verbOf(tag)));
    lines.sort((a, b) => ORDER.indexOf(verbOf(a)) - ORDER.indexOf(verbOf(b)));
    jobs.push({ id: sheet.id, room: sheet.room, data, lines });
  }
  return jobs;
}

/** The reader's input lines for every worked line of the jobs, in order. */
export const workedReads = (jobs) => jobs.flatMap((job) => job.lines.map((tag) => ({ inner: tag.slice(1, -1), now: nowFor(job.room, job.data.facts) })));

/**
 * Whether the app records a try cue's run while the reply is spoken (formats/cues.json reading.notRun), which no board in node
 * can do: the board holds no run at all, so a try can only run the learner's own code once the app has recorded it, or it reads
 * the cue through the same args call the app makes and holds no such run yet.
 */
export function appRecords(board, cue) {
  if (cue.verb !== "try") return false;
  if (!board.holds().length) return true;
  const answer = board.args(cue.text);
  return answer.ok && !answer.held;
}

/** The verbs whose lines mark or take off what is on the board; every other line puts something up. */
export const MARKING = new Set(["point", "pointer", "highlight", "bracket", "cross", "arrow", "callout", "unmark", "clear"]);

/**
 * The worked lines applied, each sheet's on a board of its question: the codes of those that fail, with every line, how many
 * were read, and how many try cues were left to the app's recording. A line that puts something up is applied in order on one
 * board. A line with a mark, a point, an unmark or a clear is applied alone on a new board that holds what the sheet's earlier
 * lines of the first kind put up, so a sheet's marks never crowd each other out: each is tried as a model would write it, on
 * the board the sheet's other lines leave. With `runs`, each board holds its page's stored runs, as the page the app opens does.
 */
export function workedFailures(jobs, reads, parts, { runs = false } = {}) {
  const failures = new Map();
  let lines = 0;
  let recorded = 0;
  let at = 0;
  for (const job of jobs) {
    const open = () => boardFor(parts, job.data, job.room, runs ? job.data.runs : undefined);
    const board = open();
    const made = [];
    for (const [i, tag] of job.lines.entries()) {
      const read = reads[at++];
      lines += 1;
      for (const drop of read.drops ?? []) tally(failures, `reader ${drop.code}`, `${job.id} ${job.room}: ${tag}`);
      if (!read.tag) continue;
      const marks = read.tag.cues.some((cue) => MARKING.has(cue.verb));
      let target = board;
      if (marks) {
        target = open();
        for (const step of made) target.apply(step.tag, step.reply);
      }
      const left = read.tag.cues.filter((cue) => appRecords(target, cue));
      recorded += left.length;
      const cues = read.tag.cues.filter((cue) => !left.includes(cue));
      if (!cues.length) continue;
      const step = { tag: { ...read.tag, cues }, reply: i + 1 };
      const { results } = target.apply(step.tag, step.reply);
      if (!marks) made.push(step);
      for (const result of results) if (!result.ok) tally(failures, `engine ${result.code}`, `${job.id} ${job.room}: ${tag} (${result.hint})`);
    }
  }
  return { failures, lines, recorded };
}

async function main() {
  const opts = options(process.argv);
  const all = pages(opts.pages);
  const parts = await pieces(opts.layout);
  const facts = [...all].map(([id, data]) => ({ id, facts: data.facts }));
  const sheets = cli(["dev", "sheet", ...(opts.rooms ? opts.rooms.flatMap((r) => ["--room", r]) : [])], facts);
  const jobs = workedJobs(sheets, all);
  const reads = cli(["dev", "cues"], workedReads(jobs));
  // The page the app opens holds the question's stored runs, so the sheet's run, step and try lines are applied with them.
  const { failures, lines, recorded } = workedFailures(jobs, reads, parts, { runs: true });
  if (process.env.OPENGRIND_WORKED_ALL) for (const [code, { all }] of failures) for (const line of all) console.log(`${code}\t${line}`);
  console.log(`worked lines: ${lines} lines of ${jobs.length} sheets; ${recorded} try cues left to the app's recording`);
  for (const [code, { n, examples }] of [...failures].sort((a, b) => b[1].n - a[1].n)) console.log(`  ${code}: ${n}\n    ${examples.join("\n    ")}`);

  if (opts.replies) replay(opts.replies, all, parts);
  process.exitCode = failures.size ? 1 : 0;
}

/** Saved replies of the arm with the sheet, read and applied; codes counted, nothing gated. */
function replay(dir, all, parts) {
  const root = path.join(dir, "replies", "voice");
  if (!existsSync(root)) return void console.log(`replies: nothing under ${root}`);
  const replies = [];
  const walk = (folder, trail) => {
    for (const entry of readdirSync(folder).sort()) {
      const full = path.join(folder, entry);
      if (statSync(full).isDirectory()) walk(full, [...trail, entry]);
      else if (entry === "c.json" && trail.length >= 2) {
        const [id, room] = trail;
        const data = all.get(id);
        if (!data) continue;
        const text = JSON.parse(readFileSync(full, "utf8")).text ?? "";
        replies.push({ id, room, data, tags: [...text.matchAll(TAG)].map((m) => m[0]), counts: { cues: 0, points: 0 }, board: null });
      }
    }
  };
  walk(root, []);
  const codes = new Map();
  let tags = 0;
  const most = Math.max(0, ...replies.map((r) => r.tags.length));
  for (let round = 0; round < most; round++) {
    const live = replies.filter((r) => round < r.tags.length);
    const reads = cli(["dev", "cues"], live.map((r) => ({ inner: r.tags[round].slice(1, -1), now: nowFor(r.room, r.data.facts, r.counts) })));
    live.forEach((reply, i) => {
      const read = reads[i];
      tags += 1;
      reply.counts = read.counts ?? counted(reply.counts, read.tag);
      for (const drop of read.drops ?? []) tally(codes, `reader ${drop.code}`, `${reply.id} ${reply.room}: ${reply.tags[round]}`);
      if (!read.tag) return;
      reply.board ??= boardFor(parts, reply.data, reply.room);
      for (const result of reply.board.apply(read.tag, round + 1).results) tally(codes, result.ok ? "applied" : `engine ${result.code}`, `${reply.id} ${reply.room}: ${result.cue}`);
    });
  }
  console.log(`replies: ${tags} tags in ${replies.length} replies`);
  for (const [code, { n, examples }] of [...codes].sort((a, b) => b[1].n - a[1].n)) console.log(`  ${code}: ${n}${code === "applied" ? "" : `\n    ${examples.join("\n    ")}`}`);
}

if (process.argv[1] && import.meta.url === pathToFileURL(process.argv[1]).href) {
  main().catch((error) => {
    console.error(error.message);
    process.exitCode = 2;
  });
}
