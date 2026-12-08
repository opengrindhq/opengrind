// Every system diagram of built question pages, laid out in the system look and checked, with pictures to look at.
//
//   node test/tools/system-sheet.mjs --pages DIR --out DIR [--room lesson] [--ids a,b] [--png] [--dark N] [--bundle DIR]
//                                    [--browser PATH]
//
// For each page's network of style system it lays the figure out in the room (lesson by default), runs the gate
// (check.js) and the defect report (defects.mjs), and counts what the look promises: lines crossing, lines through a
// node, words that found no clean place, words past their shape, reading order (lines going back, long loops, a client
// not leftmost or a store left of its caller) and the figure's size against the room. It writes
// OUT/svg/<id>.svg (the test skin), OUT/report.json (a row a diagram) and prints the totals and the worst diagrams.
//
// --png draws each diagram on the real board bundle in a headless browser (board-page.mjs): `show <figure>:all`, then the
// board's own picture (the light rendering the models get) into OUT/png/<id>.png, and a contact sheet OUT/index.html.
// --dark N also takes a screenshot of the board in dark mode for every Nth diagram, into OUT/dark/<id>.png.

import { existsSync, mkdirSync, readFileSync, readdirSync, writeFileSync } from "node:fs";
import path from "node:path";
import { fileURLToPath } from "node:url";

import { defectsOf } from "./defects.mjs";
import { svgOf } from "./laid-svg.mjs";
import { runOne } from "./layout-all.mjs";
import { DEFAULT_BUNDLE, openBoardPage } from "./board-page.mjs";

const here = path.dirname(fileURLToPath(import.meta.url));
const engine = (file) => import(path.join(here, "../../src/engine", file));

/** The system figures of the pages in `dir`: [{id, page, figure}]. */
export function systemFigures(dir, ids = null) {
  const out = [];
  for (const file of readdirSync(dir).filter((f) => f.endsWith(".json")).sort()) {
    const id = path.basename(file, ".json");
    if (ids && !ids.includes(id)) continue;
    const page = JSON.parse(readFileSync(path.join(dir, file), "utf8"));
    for (const figure of page.board?.figures ?? []) if (figure.form === "network" && figure.network?.style === "system") out.push({ id, page, figure });
  }
  return out;
}

/** What the look promises, read from a laid figure: lines crossing, lines through nodes, words past their node, reading order. */
export async function lookCounts(laid, figure) {
  const nodeIds = new Set((figure.network?.nodes ?? []).map((n) => n.id));
  const { itemBounds } = await engine("layout/frame.js");
  const { lineCrosses } = await engine("layout/check.js");
  const items = laid.items;
  const edgeLines = items.filter((it) => it.t === "line" && it.end && it.role === "line" && !nodeIds.has(it.part) && !it.part.endsWith("/title") && it.part !== "/title");
  const nodeParts = Object.entries(laid.parts).filter(([key]) => nodeIds.has(key));
  // Two lines cross where they meet away from both ends (sharing an end node, they may touch near it).
  let crossings = 0;
  const trim = (pts) => {
    const cut = (a, b, by) => {
      const len = Math.hypot(b[0] - a[0], b[1] - a[1]) || 1;
      return [a[0] + ((b[0] - a[0]) * by) / len, a[1] + ((b[1] - a[1]) * by) / len];
    };
    const out = pts.map((p) => [...p]);
    out[0] = cut(out[0], out[1], 4);
    out[out.length - 1] = cut(out[out.length - 1], out[out.length - 2], 4);
    return out;
  };
  // A crossing is two runs passing through each other; lines that run along one another (a shared trunk) don't cross.
  const proper = ([a, b], [c, d]) => {
    const den = (b[0] - a[0]) * (d[1] - c[1]) - (b[1] - a[1]) * (d[0] - c[0]);
    if (Math.abs(den) < 1e-9) return false;
    const t = ((c[0] - a[0]) * (d[1] - c[1]) - (c[1] - a[1]) * (d[0] - c[0])) / den;
    const u = ((c[0] - a[0]) * (b[1] - a[1]) - (c[1] - a[1]) * (b[0] - a[0])) / den;
    return t > 1e-6 && t < 1 - 1e-6 && u > 1e-6 && u < 1 - 1e-6;
  };
  const runs = (pts) => pts.slice(1).map((q, i) => [pts[i], q]);
  for (let i = 0; i < edgeLines.length; i += 1) {
    for (let j = i + 1; j < edgeLines.length; j += 1) {
      if (runs(trim(edgeLines[i].pts)).some((s) => runs(trim(edgeLines[j].pts)).some((o) => proper(s, o)))) crossings += 1;
    }
  }
  // A line through a node it does not end at.
  let through = 0;
  // A line's own two nodes are where it ends (on a slanted side, inside the box): only the others count.
  const endsOf = (part) => {
    const m = /edges#(\d+)$/.exec(part);
    const e = m ? figure.network.edges[Number(m[1])] : null;
    return e ? [e.from, e.to] : [];
  };
  for (const line of edgeLines) {
    for (const [key, part] of nodeParts) {
      if (endsOf(line.part).includes(key)) continue;
      const own = items.filter((it) => it.part === key);
      if (!own.length) continue;
      const box = part.box;
      const trimmed = trim(line.pts);
      if (lineCrosses(trimmed, [box[0] + 2, box[1] + 2, box[2] - 4, box[3] - 4])) through += 1;
    }
  }
  // Words of a node past the node's own drawing (its boxes, lines and other words): cut or spilling.
  let spill = 0;
  for (const [key] of nodeParts) {
    const own = items.filter((it) => it.part === key);
    const shapes = own.filter((it) => it.t !== "text").map(itemBounds);
    if (!shapes.length) continue;
    const u = shapes.reduce((a, b) => [Math.min(a[0], b[0]), Math.min(a[1], b[1]), Math.max(a[0] + a[2], b[0] + b[2]) - Math.min(a[0], b[0]), Math.max(a[1] + a[3], b[1] + b[3]) - Math.min(a[1], b[1])]);
    const client = own.some((it) => it.t === "box" && it.fill === "paper");
    for (const t of own.filter((it) => it.t === "text")) {
      if (client) continue; // a client's name stands under its picture
      if (t.x < u[0] - 0.5 || t.y < u[1] - 0.5 || t.x + t.w > u[0] + u[2] + 0.5 || t.y + t.h > u[1] + u[3] + 0.5) spill += 1;
    }
  }
  // Reading order, left to right: a line that ends left of where it starts (one into a client or the entry is an answer
  // and doesn't count), a line longer than one and a half times the figure is wide, a client not leftmost, a store left
  // of what calls it.
  const kindOf = new Map((figure.network?.nodes ?? []).map((n) => [n.id, n.kind ?? ""]));
  const centre = (key) => {
    const b = laid.parts[key]?.box;
    return b ? b[0] + b[2] / 2 : undefined;
  };
  const figureWidth = Math.max(1, ...items.map((it) => { const b = itemBounds(it); return b[0] + b[2]; }));
  let backward = 0;
  let long = 0;
  for (const line of edgeLines) {
    const [from, to] = endsOf(line.part);
    const pts = line.pts;
    const length = runs(pts).reduce((n, [a, b]) => n + Math.abs(b[0] - a[0]) + Math.abs(b[1] - a[1]), 0);
    if (length > 1.5 * figureWidth) long += 1;
    if (!["client", "edge"].includes(kindOf.get(to)) && pts[pts.length - 1][0] < pts[0][0] - 10 && centre(to) < centre(from) - 10) backward += 1;
  }
  const STORES = new Set(["database", "storage", "cache", "search"]);
  const placed = [...nodeParts.map(([key]) => key)];
  const lefts = new Map(placed.map((key) => [key, laid.parts[key].box[0]]));
  const firstOther = Math.min(...placed.filter((k) => kindOf.get(k) !== "client").map((k) => lefts.get(k)));
  let disorder = placed.filter((k) => kindOf.get(k) === "client" && lefts.get(k) > firstOther + 1).length;
  for (const e of figure.network?.edges ?? []) {
    if (STORES.has(kindOf.get(e.to)) && lefts.has(e.to) && lefts.has(e.from) && centre(e.to) < centre(e.from) - 10) disorder += 1;
  }
  const elbows = edgeLines.map((l) => l.pts.length - 2);
  return { crossings, through, spill, backward, long, disorder, bends: { 0: elbows.filter((b) => b === 0).length, 1: elbows.filter((b) => b === 1).length, more: elbows.filter((b) => b > 1).length } };
}

async function main(argv) {
  const take = (flag) => {
    const i = argv.indexOf(flag);
    return i >= 0 ? argv[i + 1] : undefined;
  };
  const pages = take("--pages");
  const out = take("--out");
  if (!pages || !out) throw new Error("usage: system-sheet.mjs --pages DIR --out DIR [--room lesson] [--ids a,b] [--png] [--dark N]");
  const room = take("--room") ?? "lesson";
  const ids = take("--ids")?.split(",") ?? null;
  const figures = systemFigures(pages, ids);
  mkdirSync(path.join(out, "svg"), { recursive: true });
  const rows = [];
  for (const { id, page, figure } of figures) {
    const b = page.board;
    const session = { room, facts: b.facts ?? null, values: b.values ?? { estimates: {} }, figures: b.figures };
    const got = await runOne(figure, session, room);
    const row = { id, figure: figure.id, nodes: figure.network.nodes.length, edges: (figure.network.edges ?? []).length, stage: got.stage, code: got.code };
    if (got.laid) {
      const look = await lookCounts(got.laid, figure);
      const defects = defectsOf(got.laid, got.markItems).counts;
      const sketch = got.laid.items.some((it) => it.sketch);
      Object.assign(row, {
        look: sketch ? "system" : "layered",
        width: Math.ceil(got.laid.inner[2]),
        height: Math.ceil(got.laid.inner[3]),
        gate: got.problems.map((p) => `${p.code} ${p.at}: ${p.hint}`),
        ...look,
        defects: Object.fromEntries(Object.entries(defects).filter(([, n]) => n)),
      });
      writeFileSync(path.join(out, "svg", `${id}.svg`), svgOf(got.laid, got.markItems));
    }
    rows.push(row);
  }
  writeFileSync(path.join(out, "report.json"), JSON.stringify(rows, null, 1));

  const sum = (k) => rows.reduce((s, r) => s + (r[k] ?? 0), 0);
  const count = (pred) => rows.filter(pred).length;
  console.log(`${rows.length} system diagrams in the ${room} room; ${count((r) => r.look === "system")} in the system look`);
  console.log(`gate: ${count((r) => r.gate?.length)} with a problem (${count((r) => r.gate?.some((g) => g.startsWith("too-big")))} too big)`);
  // The look's own counts are read from the system look's drawing; a figure handed to the layered layout is counted apart.
  const look = rows.filter((r) => r.look === "system");
  const lsum = (k) => look.reduce((n, r) => n + (r[k] ?? 0), 0);
  const lcount = (pred) => look.filter(pred).length;
  console.log(`in the look: crossings ${lsum("crossings")} in ${lcount((r) => r.crossings)} diagrams (none in ${lcount((r) => !r.crossings)}); through a node: ${lsum("through")} in ${lcount((r) => r.through)}; words past their node: ${lsum("spill")} in ${lcount((r) => r.spill)}`);
  console.log(`reading order in the look: lines going back ${lsum("backward")} in ${lcount((r) => r.backward)} diagrams; lines longer than 1.5 widths ${lsum("long")} in ${lcount((r) => r.long)}; out of order ${lsum("disorder")} in ${lcount((r) => r.disorder)}`);
  const all = rows.filter((r) => r.crossings !== undefined);
  const lines = all.reduce((n, r) => n + (r.bends?.[0] ?? 0) + (r.bends?.[1] ?? 0) + (r.bends?.more ?? 0), 0);
  const twice = all.reduce((n, r) => n + (r.bends?.more ?? 0), 0);
  console.log(`over all: crossings ${(all.reduce((n, r) => n + r.crossings, 0) / all.length).toFixed(2)} a diagram, at most ${Math.max(...all.map((r) => r.crossings))}; lines bent twice or more ${((100 * twice) / lines).toFixed(1)}%`);
  console.log(`handed to the layered layout: ${rows.filter((r) => r.look === "layered").map((r) => r.id).join(", ") || "none"}`);
  console.log(`lines in the look: ${look.reduce((n, r) => n + (r.bends?.[0] ?? 0), 0)} straight, ${look.reduce((n, r) => n + (r.bends?.[1] ?? 0), 0)} with one elbow, ${look.reduce((n, r) => n + (r.bends?.more ?? 0), 0)} with more`);
  const kinds = {};
  for (const r of rows) for (const [k, n] of Object.entries(r.defects ?? {})) kinds[k] = (kinds[k] ?? 0) + n;
  console.log(`defects: ${Object.entries(kinds).map(([k, n]) => `${k} ${n}`).join(", ") || "none"}`);
  console.log(`widest ${Math.max(...rows.map((r) => r.width ?? 0))}, tallest ${Math.max(...rows.map((r) => r.height ?? 0))}`);
  for (const r of rows.filter((r) => r.gate?.length).slice(0, 12)) console.log(`  gate ${r.id}: ${r.gate[0]}`);
  for (const r of [...rows].sort((a, b) => (b.crossings ?? 0) + 10 * (b.through ?? 0) - (a.crossings ?? 0) - 10 * (a.through ?? 0)).slice(0, 12)) {
    if ((r.crossings ?? 0) + (r.through ?? 0)) console.log(`  ${r.id}: ${r.crossings} crossings, ${r.through} through a node, ${r.nodes} nodes, ${r.edges} edges`);
  }

  if (argv.includes("--png")) await pictures(figures, rows, out, { bundle: take("--bundle") ?? DEFAULT_BUNDLE, browser: take("--browser"), dark: Number(take("--dark") ?? 0), room });
}

/** The board's own picture of each diagram, a dark screenshot of every Nth, and a contact sheet. */
async function pictures(figures, rows, out, { bundle, browser, dark, room }) {
  mkdirSync(path.join(out, "png"), { recursive: true });
  if (dark) mkdirSync(path.join(out, "dark"), { recursive: true });
  const shoot = async (theme, list) => {
    const page = await openBoardPage({ bundle, browser, theme, size: { width: 1400, height: 1000 } });
    try {
      for (const [k, { id, page: q, figure }] of list.entries()) {
        const b = q.board;
        const opened = await page.call({ v: 1, id: `o${k}`, op: "open", room, facts: b.facts ?? {}, figures: b.figures ?? [], values: b.values ?? {}, runs: b.runs ?? [] });
        if (!opened?.ok) {
          console.log(`  ${id}: the page refused open: ${opened?.error?.hint}`);
          continue;
        }
        const text = `show ${figure.id}:all`;
        const shown = await page.call({ v: 1, id: `s${k}`, op: "cue", seq: 1, tag: { text: `[BOARD ${text}]`, cues: [{ verb: "show", text, args: { figure: figure.id, upto: "all" } }] } });
        if (!shown?.ok || shown.results?.some?.((r) => r.ok === false)) console.log(`  ${id}: ${JSON.stringify(shown).slice(0, 200)}`);
        await page.settle();
        if (theme === "light") {
          const shot = await page.evaluate("window.opengrind.snapshotNow()");
          writeFileSync(path.join(out, "png", `${id}.png`), Buffer.from(shot.png, "base64"));
        } else {
          await page.shot(path.join(out, "dark", `${id}.png`));
        }
      }
    } finally {
      await page.close();
    }
  };
  await shoot("light", figures);
  if (dark) await shoot("dark", figures.filter((_, k) => k % dark === 0));
  const byId = new Map(rows.map((r) => [r.id, r]));
  const cells = figures.map(({ id }) => {
    const r = byId.get(id) ?? {};
    const note = `${r.nodes} nodes, ${r.edges} edges, ${r.width}×${r.height}; ${r.crossings ?? "?"} crossings, ${r.through ?? "?"} through${r.gate?.length ? `; gate: ${r.gate.length}` : ""}`;
    return `<figure><a href="png/${id}.png"><img loading="lazy" src="png/${id}.png"></a><figcaption><b>${id}</b><br>${note}</figcaption></figure>`;
  });
  writeFileSync(
    path.join(out, "index.html"),
    `<!doctype html><meta charset="utf-8"><title>System diagrams</title><style>body{font:13px system-ui;margin:16px;background:#f4f4f6}main{display:grid;grid-template-columns:repeat(auto-fill,minmax(420px,1fr));gap:16px}figure{margin:0;background:#fff;padding:8px;border-radius:8px}img{width:100%}figcaption{color:#555;margin-top:6px}</style><main>${cells.join("")}</main>\n`,
  );
  console.log(`pictures: ${path.join(out, "index.html")}`);
}

if (process.argv[1] && path.resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  main(process.argv.slice(2)).catch((error) => {
    console.error(error);
    process.exitCode = 1;
  });
}
