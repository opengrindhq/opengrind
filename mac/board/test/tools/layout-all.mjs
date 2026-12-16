// Lays out every figure there is and checks it, at page, lesson and interview size (plan section 5).
//
//   node test/tools/layout-all.mjs [--pages DIR] [--examples DIR] [--rooms a,b] [--svg DIR] [--marks]
//                                  [--defects FILE]
//
// --pages is a folder of built question pages (q/<id>.json); each page's board.figures is resolved
// with its own facts and values. --examples is a folder of stored figures (formats/examples/figures);
// a figure that needs a run is refused by resolve (R3) and counted as such. Each figure is resolved,
// laid out, its stored marks placed, and the result checked. Counts are printed by room, form and
// code. The gate is zero overlap and zero clipped, and nothing thrown; too-big is counted and
// reported, since the size limits are first guesses, except that a figure a page stores fails the gate when it is too big
// for a lesson, where the teacher shows it. In an interview a writer's figure is resolved to its example groups alone
// (formats/figure.json reveal.role), and a page's figure that has them fails the gate when they are too big for the
// interview, where the interviewer may put them up; each is listed with its size. A system network drawn plain, not in
// the system look, fails the gate in every room. Exit 1 when the gate fails.
//
// --svg DIR also draws every laid figure (laid-svg.mjs). --marks prints how each mark kind fares
// filled to its keeps with words at its length limit, on a figure of each of this package's forms.
// With --pages and the lesson room, each page's figures are also shown on a live lesson board up to each of their reveal
// groups, as the teacher's cues do, and a refusal fails the gate.
// --defects FILE writes defects.mjs's report of every laid figure as JSON (per figure, counts by
// kind and what was found; a summary by room and form) and prints the summary. It is a measure,
// never part of the gate.
// --replies is taken and ignored: replies are worked-lines.mjs's.

import { existsSync, mkdirSync, readFileSync, readdirSync, writeFileSync } from "node:fs";
import path from "node:path";
import { fileURLToPath } from "node:url";

import { defectsOf, summarize, summaryLines } from "./defects.mjs";
import { contactSheet, simplePlan, svgOf } from "./laid-svg.mjs";

const here = path.dirname(fileURLToPath(import.meta.url));
const board = path.resolve(here, "../..");
const engine = (file) => import(path.join(board, "src/engine", file));

const ROOMS = ["page", "lesson", "interview"];

/** The form a figure is counted under: its form, a network's style, or scene. */
export function formOf(figure) {
  if (Array.isArray(figure?.figures)) return "scene";
  if (figure?.form === "network") return `network/${figure.network?.style ?? "free"}`;
  if (figure?.form === "picture") return figure.picture?.sketch ? "picture/sketch" : "picture";
  return String(figure?.form);
}

/**
 * Resolves, lays out, places marks on and checks one figure in one room. Returns {stage, code,
 * laid?, markItems?, problems}: stage is resolve, layout, error or check.
 */
export async function runOne(figure, session, room) {
  const { statesOf } = await engine("state.js");
  const { joinDrawnMark, resolve } = await engine("resolve.js");
  const { revealPlan } = await engine("reveal.js");
  const { layout } = await engine("layout/index.js");
  const { placeMarks } = await engine("layout/marks.js");
  const { check } = await engine("layout/check.js");
  try {
    const states = statesOf(figure, session);
    const resolvedList = [];
    for (const state of states) {
      const r = resolve(figure, session, state);
      if (r.refuse) return { stage: "resolve", code: r.refuse.code, problems: [] };
      resolvedList.push(r);
    }
    const planned = revealPlan(resolvedList[0]);
    const laid = layout(resolvedList, { room, plan: planned.length || !resolvedList[0].parts.length ? planned : simplePlan(resolvedList[0]) });
    if (laid.refuse) return { stage: "layout", code: laid.refuse.code, problems: [] };
    const joinDrawn = joinDrawnMark(resolvedList[0]);
    const marks = placeMarks(laid, (resolvedList[0].marks ?? []).filter((m) => !joinDrawn(m)), { room });
    const problems = check(laid, marks.items, room, resolvedList);
    for (const r of marks.refused) problems.push({ code: `mark ${r.code}`, at: `mark:${r.id}`, hint: r.hint });
    problems.push(...(await tintsHiding(laid, marks.items, resolvedList[0], room)));
    return { stage: "check", code: problems.length ? null : "ok", laid, markItems: marks.items, problems };
  } catch (error) {
    return { stage: "error", code: String(error.message).split("\n")[0].slice(0, 80), problems: [] };
  }
}

/**
 * A tint drawn over what it should be under (ink.js tintsOver): the figure's stored marks, and a point's soft tint on each of
 * its parts in turn, as the teacher's point leaves one. Each is a "hidden" problem, which fails the gate: an opaque tint
 * drawn over a part hides it.
 */
async function tintsHiding(laid, stored, resolved, room) {
  const { tintsOver } = await engine("ink.js");
  const { placeMarks } = await engine("layout/marks.js");
  const out = [];
  const say = (found, items, what) => {
    for (const { mark, item } of found) out.push({ code: "hidden", at: items[mark].part, hint: `${what} is drawn over ${laid.items[item].part} (${laid.items[item].t}${laid.items[item].text ? ` "${laid.items[item].text}"` : ""})` });
  };
  say(tintsOver(laid, stored), stored, "a stored mark's tint");
  for (const part of resolved.parts ?? []) {
    const point = { id: "point", kind: "highlight", soft: true, at: ["0"], targets: [[part.key]], hidden: false };
    const placed = placeMarks(laid, [point], { room });
    say(tintsOver(laid, placed.items), placed.items, `a point's tint on ${part.key}`);
  }
  return out;
}

/**
 * The size of the ink of a laid figure and its marks, as check.js measures too-big: {inkWidth, inkHeight}.
 * The laid size is larger: it holds the band kept round a figure for marks, which is room, not ink.
 */
export async function inkOf(laid, markItems = []) {
  const { itemBounds, union } = await engine("layout/frame.js");
  const ink = union([...laid.items.map(itemBounds), ...markItems.map(itemBounds)]);
  return { inkWidth: Math.ceil(ink?.[2] ?? 0), inkHeight: Math.ceil(ink?.[3] ?? 0) };
}

/** The heading of the interview list. It says what is measured, so a laid size over the room doesn't read as a miss. */
export function exampleHeader(width, height, fit, all) {
  return `\nexample groups at interview size (${width} by ${height}, measured on the ink, as the gate does): ${fit} of ${all} fit`;
}

/** One line of the interview list: the ink the gate measured, then the laid size with its band kept for marks. */
export function exampleLine(e) {
  const over = e.over.length ? `  over: ${e.over.map((p) => `${p.have} against ${p.limit}`).join(", ")}` : "";
  return `  ${e.source.padEnd(40)} ink ${e.inkWidth} by ${e.inkHeight} (laid ${e.width} by ${e.height} with the band for marks)${over}`;
}

function figuresOfPages(dir) {
  const out = [];
  for (const file of readdirSync(dir).filter((f) => f.endsWith(".json")).sort()) {
    const page = JSON.parse(readFileSync(path.join(dir, file), "utf8"));
    const b = page.board;
    if (!b || !Array.isArray(b.figures)) continue;
    // The page's session: the question's other figures go with it, since of lends their nodes' labels.
    const members = b.figures.flatMap((f) => (Array.isArray(f.figures) ? f.figures : [f]));
    const session = (room) => ({ room, facts: b.facts ?? null, values: b.values ?? { estimates: {} }, figures: members });
    for (const figure of b.figures) out.push({ source: `${path.basename(file, ".json")}/${figure.id}`, figure, session, stored: true });
  }
  return out;
}

/**
 * Each built page's figures shown on a live board in a lesson, every figure up to every one of its reveal groups, as the
 * teacher's show cues do: any refusal is listed. A group a lesson can't name never reaches the teacher's cues.
 */
async function groupWalk(dirs) {
  const { createBoard } = await engine("board.js");
  const { layout } = await engine("layout/index.js");
  const { placeMarks } = await engine("layout/marks.js");
  const { check } = await engine("layout/check.js");
  const { fakeHost } = await import(path.join(board, "test/engine/board-fakes.mjs"));
  const failures = [];
  let shown = 0;
  let seq = 0;
  for (const dir of dirs.filter(existsSync)) {
    for (const file of readdirSync(dir).filter((f) => f.endsWith(".json")).sort()) {
      const b = JSON.parse(readFileSync(path.join(dir, file), "utf8")).board;
      if (!b || !Array.isArray(b.figures) || !b.figures.length) continue;
      const host = fakeHost();
      const live = createBoard({ layout, placeMarks, check, host });
      live.open({ room: "lesson", facts: b.facts ?? {}, figures: b.figures, values: b.values ?? {}, runs: b.runs ?? [] });
      for (const figure of b.figures) {
        const groups = [...new Set((Array.isArray(figure.figures) ? figure.figures : [figure]).flatMap((f) => (f.reveal ?? []).map((g) => g.id)))];
        for (const upto of groups) {
          const cue = { verb: "show", text: "show", args: { figure: figure.id, upto } };
          const got = live.apply({ text: "[BOARD …]", cues: [cue] }, ++seq).results[0];
          shown += 1;
          if (!got.ok) failures.push(`lesson ${path.basename(file, ".json")}/${figure.id}:${upto}: show refused, ${got.code}: ${got.hint}`);
        }
      }
    }
  }
  return { failures, shown };
}

function figuresOfExamples(dir) {
  const out = [];
  for (const file of readdirSync(dir).filter((f) => f.endsWith(".json")).sort()) {
    const figure = JSON.parse(readFileSync(path.join(dir, file), "utf8"));
    out.push({ source: path.basename(file, ".json"), figure, session: (room) => ({ room, facts: null, values: { estimates: {} } }) });
  }
  return out;
}

/** Counts by room, form and code, printed as one table per room. */
function printCounts(counts) {
  for (const room of Object.keys(counts)) {
    console.log(`\n${room}`);
    const rows = Object.entries(counts[room]).sort(([a], [b]) => a.localeCompare(b));
    for (const [form, codes] of rows) {
      const text = Object.entries(codes).sort(([a], [b]) => a.localeCompare(b)).map(([code, n]) => `${code} ${n}`).join(", ");
      console.log(`  ${form.padEnd(18)} ${text}`);
    }
  }
}

/** How each mark kind fares filled to its keeps, words at their length limit (a report, not a gate). */
async function marksReport() {
  const { layout } = await engine("layout/index.js");
  const { placeMarks } = await engine("layout/marks.js");
  const { check } = await engine("layout/check.js");
  const { figure: FIGURE } = await engine("formats.js");
  const { resolvedOf, markOn, words } = await import(path.join(board, "test/engine/layout/written.mjs"));
  const cells = (n) => Array.from({ length: n }, (_, i) => ({ text: words(2, i) }));
  const figures = {
    row: { id: "probe", form: "row", title: "a row", row: { style: "cells", index: true, strips: [{ id: "s", cells: cells(12) }] } },
    grid: { id: "probe", form: "grid", title: "a grid", grid: { style: "matrix", index: true, cells: Array.from({ length: 6 }, () => cells(6).map((c) => c.text)) } },
    card: { id: "probe", form: "card", title: "a card", card: { lines: Array.from({ length: 4 }, (_, i) => ({ text: words(24, i) })) } },
  };
  console.log("\nmarks filled to their keeps, words at their limit: placed of keeps");
  for (const [name, figure] of Object.entries(figures)) {
    for (const room of ROOMS) {
      const r = resolvedOf(figure);
      const laid = layout([r], { room, plan: simplePlan(r) });
      const keys = r.parts.filter((p) => p.parent || p.kind === "cardline").map((p) => p.key);
      const line = [];
      for (const kind of FIGURE.closed.mark) {
        const rule = FIGURE.marks[kind];
        const marks = Array.from({ length: rule.keeps }, (_, i) => {
          const spread = Math.floor((i * keys.length) / rule.keeps);
          return markOn(`m${i}`, kind, [keys[spread]], { to: rule.to ? [keys[Math.min(keys.length - 1, spread + 1)]] : undefined, words: rule.text ? words(rule.text, i) : undefined });
        });
        const placed = placeMarks(laid, marks, { room });
        const problems = check(laid, placed.items, room, r);
        line.push(`${kind} ${rule.keeps - placed.refused.length}/${rule.keeps}${problems.length ? ` (${problems.length} problems)` : ""}`);
      }
      console.log(`  ${name.padEnd(5)} ${room.padEnd(9)} ${line.join(", ")}`);
    }
  }
}

async function main(argv) {
  const take = (flag) => argv.flatMap((a, i) => (a === flag ? [argv[i + 1]] : []));
  const rooms = (take("--rooms")[0] ?? ROOMS.join(",")).split(",");
  const svg = take("--svg")[0];
  const defectsFile = take("--defects")[0];
  const reports = [];
  const sources = [];
  for (const dir of take("--pages")) {
    if (existsSync(dir)) sources.push(...figuresOfPages(dir));
    else console.log(`skipped: no pages at ${dir}`);
  }
  for (const dir of take("--examples")) {
    if (existsSync(dir)) sources.push(...figuresOfExamples(dir));
    else console.log(`skipped: no examples at ${dir}`);
  }
  const counts = {};
  const failures = [];
  const drawn = [];
  const examples = [];
  for (const room of rooms) {
    counts[room] = {};
    for (const { source, figure, session, stored } of sources) {
      const form = formOf(figure);
      const out = await runOne(figure, session(room), room);
      const bucket = (counts[room][form] ??= {});
      const codes = out.stage === "check" ? (out.problems.length ? out.problems.map((p) => p.code) : ["ok"]) : [`${out.stage}: ${out.code}`];
      for (const code of codes) bucket[code] = (bucket[code] ?? 0) + 1;
      // A figure a question stores must be showable in a lesson, where the teacher shows it: too-big fails it there.
      // So must a stored figure's example groups in an interview, where the interviewer may put them up.
      const failing = (p) => p.code === "overlap" || p.code === "clipped" || p.code === "hidden" || (stored && (room === "lesson" || room === "interview") && p.code === "too-big");
      if (stored && room === "interview" && out.laid) examples.push({ source, ...(await inkOf(out.laid, out.markItems)), width:Math.ceil(out.laid.width), height: Math.ceil(out.laid.height), over: out.problems.filter((p) => p.code === "too-big") });
      // A system diagram is always drawn in the system look, never plain.
      const plain = form === "network/system" && out.laid && !out.laid.items.some((it) => it.sketch);
      if (plain) failures.push(`${room} ${source}: plain at /network: the system look can't draw it; drop groups, pictures, loops and counts from it`);
      const gate = out.stage === "error" || out.problems.some(failing);
      if (gate) failures.push(`${room} ${source}: ${out.stage === "error" ? out.code : out.problems.filter(failing).map((p) => `${p.code} at ${p.at}: ${p.hint}`).join("; ")}`);
      if (defectsFile && out.laid) {
        const { counts, found } = defectsOf(out.laid, out.markItems);
        reports.push({ room, source, form, counts, found });
      }
      if (svg && out.laid) drawn.push({ caption: `${room} ${source}${out.problems.length ? ` [${out.problems.map((p) => p.code).join(", ")}]` : ""}`, laid: out.laid, markItems: out.markItems, room, source });
    }
  }
  if (rooms.includes("lesson") && take("--pages").length) {
    const walked = await groupWalk(take("--pages"));
    failures.push(...walked.failures);
    console.log(`groups shown on a live lesson board: ${walked.shown}, refused ${walked.failures.length}`);
  }
  console.log(`${sources.length} figures, ${rooms.join(", ")}`);
  printCounts(counts);
  if (examples.length) {
    const { limitOf } = await engine("limits.js");
    const over = examples.filter((e) => e.over.length);
    console.log(exampleHeader(limitOf("width", "interview"), limitOf("height", "interview"), examples.length - over.length, examples.length));
    for (const e of examples) console.log(exampleLine(e));
  }
  if (svg) {
    mkdirSync(svg, { recursive: true });
    for (const d of drawn) writeFileSync(path.join(svg, `${d.room}-${d.source.replace(/\//g, "--")}.svg`), svgOf(d.laid, d.markItems));
    for (const room of rooms) writeFileSync(path.join(svg, `${room}.svg`), contactSheet(drawn.filter((d) => d.room === room)));
    console.log(`\ndrawn into ${svg}`);
  }
  if (defectsFile) {
    const summary = {};
    for (const room of rooms) summary[room] = summarize(reports.filter((r) => r.room === room));
    writeFileSync(defectsFile, JSON.stringify({ summary, figures: reports }, null, 1));
    console.log("\ndefects (clean/figures, then count in figures):");
    for (const room of rooms) console.log(`${room}\n${summaryLines(summary[room]).join("\n")}`);
    console.log(`written to ${defectsFile}`);
  }
  if (argv.includes("--marks")) await marksReport();
  if (failures.length) {
    console.log(`\nthe gate fails: ${failures.length}`);
    for (const f of failures.slice(0, 50)) console.log(`  ${f}`);
    process.exitCode = 1;
  }
}

if (process.argv[1] && path.resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  main(process.argv.slice(2)).catch((error) => {
    console.error(error.stack ?? error.message);
    process.exit(1);
  });
}
