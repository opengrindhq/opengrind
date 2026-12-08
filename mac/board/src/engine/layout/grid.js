// Lays out a grid: a matrix or a table (formats/figure.json layout.align).
//
// Columns are as wide as their widest text in any state, up to a note's width and within the room;
// longer words wrap at the column's width and their row grows to hold them. Cells touch. A matrix
// centres its cells; a table starts its text at the leading edge unless grid.align says otherwise,
// and draws its headings in a band. Row and column numbers sit outside the cells.

import { frame } from "./frame.js";
import { budgetWidth, layTitle, statesOf, toneWord, wrapStates } from "./row.js";

export function lay(resolvedList, ctx) {
  const info = statesOf(resolvedList);
  const f = frame(info.base, ctx);
  const S = f.style;
  const M = f.measure;
  const g = info.figure.grid;
  const table = (g.style ?? "matrix") === "table";
  const index = g.index === true;

  const nRows = info.count("/grid/cells");
  let nCols = info.count("/grid/columns");
  for (let i = 0; i < nRows; i += 1) nCols = Math.max(nCols, info.count(`/grid/cells/${i}`));
  const hasColumns = info.count("/grid/columns") > 0;
  const nRowHeads = info.count("/grid/rows");

  const words = { font: "hand", size: S.sizes.words };
  const heading = { font: "hand", size: S.sizes.heading };
  const small = { font: "hand", size: S.sizes.index };
  const padX = S.pad.cell[0];
  const padY = S.pad.cell[1];
  const textW = (t, font) => M.text(t, font).w;
  // The widest a text is on one line, and its widest word, which no wrap can make narrower.
  const widest = (paths, font) => Math.max(0, ...paths.flatMap((p) => info.text(p).map((t) => textW(t, font))));
  // A text of spaces alone has no word to break at, so it is all one word.
  const widestWord = (paths, font) => Math.max(0, ...paths.flatMap((p) => info.text(p).flatMap((t) => (t.trim() ? t.split(" ") : [t]).map((w) => textW(w, font)))));

  // A column is as wide as its widest text up to a note's width; longer words wrap, and the row
  // grows to hold them. When the grid is still wider than the room, the widest columns give way
  // first, never below their widest word.
  const columnPaths = (j) => {
    const cells = [];
    for (let i = 0; i < nRows; i += 1) cells.push(`/grid/cells/${i}/${j}`);
    return cells;
  };
  const natural = [];
  const least = [];
  for (let j = 0; j < nCols; j += 1) {
    natural.push(Math.max(widest(columnPaths(j), words), widest([`/grid/columns/${j}`], heading)));
    least.push(Math.max(widestWord(columnPaths(j), words), widestWord([`/grid/columns/${j}`], heading)));
  }
  const rowHeads = [];
  for (let i = 0; i < nRowHeads; i += 1) rowHeads.push(`/grid/rows/${i}`);
  const hasHeads = nRowHeads > 0 || info.text("/grid/lead").some(Boolean);
  const headText = hasHeads ? Math.min(Math.max(widest(rowHeads, heading), widest(["/grid/lead"], heading)), Math.max(S.wrap.label, widestWord([...rowHeads, "/grid/lead"], heading))) : 0;
  const headW = hasHeads ? headText + 2 * padX : 0;
  const idxH = index ? M.text("0", small).h : 0;
  const idxW = index ? M.text(String(Math.max(0, nRows - 1)), small).w : 0;
  const left = (index ? idxW + S.gap.index : 0) + headW;
  const budget = budgetWidth(ctx, S);
  const cellW = (t) => Math.max(S.min.gridCell[0], t + 2 * padX);
  let cap = Math.max(S.wrap.note, ...least);
  const widthAt = (c) => left + natural.reduce((sum, w, j) => sum + cellW(Math.max(least[j], Math.min(w, c))), 0);
  cap = Math.min(cap, Math.max(0, ...natural));
  if (widthAt(cap) > budget) {
    // The cap where the grid fits, found by halving; the widest words bound it from below.
    let [lo, hi] = [0, cap];
    for (let k = 0; k < 30; k += 1) {
      const mid = (lo + hi) / 2;
      if (widthAt(mid) > budget) hi = mid;
      else lo = mid;
    }
    cap = lo;
  }
  const textCap = natural.map((w, j) => Math.max(least[j], Math.min(w, cap)));
  const colW = textCap.map(cellW);
  const gridW = colW.reduce((a, b) => a + b, 0);

  // Each text's lines in every state, wrapped at its column's width.
  const lineH = M.text("0", words).h;
  const headLineH = M.text("0", heading).h;
  // A text that fits stays whole, spaces and all; only a longer one is broken at its spaces.
  const linesOf = (path, font, max) => {
    const states = info.text(path);
    if (states.every((t) => M.text(t, font).w <= max + 0.5)) return [states];
    return wrapStates(f, states, { ...font, max: Math.max(1, max) });
  };
  const cellLines = [];
  const rowH = [];
  for (let i = 0; i < nRows; i += 1) {
    cellLines.push([]);
    let most = 1;
    for (let j = 0; j < nCols; j += 1) {
      const lines = linesOf(`/grid/cells/${i}/${j}`, words, textCap[j]);
      cellLines[i].push(lines);
      most = Math.max(most, lines.length);
    }
    const head = i < nRowHeads ? linesOf(`/grid/rows/${i}`, heading, headText) : [[""]];
    rowH.push(Math.max(S.min.gridCell[1], most * lineH + 2 * padY, head.length * headLineH + 2 * padY));
  }
  const headLines = [];
  for (let j = 0; j < nCols; j += 1) headLines.push(linesOf(`/grid/columns/${j}`, heading, textCap[j]));
  const leadLines = linesOf("/grid/lead", heading, headText);
  const headH = hasColumns ? Math.max(...headLines.map((l) => l.length), leadLines.length) * headLineH + 2 * padY : 0;

  let y = layTitle(f, info, 0, 0, Math.max(S.wrap.card, left + gridW));

  const colX = [];
  let cx = left;
  for (const w of colW) {
    colX.push(cx);
    cx += w;
  }
  const rowParts = [];
  for (let i = 0; i < nRows; i += 1) rowParts.push(info.partAt(`/grid/cells/${i}`));
  const firstRow = rowParts.find((p) => p && !p.absent);
  const align = (j) => {
    const list = g.align ?? [];
    return list.length ? list[Math.min(j, list.length - 1)] : table ? "start" : "center";
  };

  // Column numbers go with the heading of their column, else with the first row.
  if (index) {
    for (let j = 0; j < nCols; j += 1) {
      const owner = info.partAt(`/grid/columns/${j}`) ?? firstRow;
      if (!owner || owner.absent) continue;
      const tw = M.text(String(j), small).w;
      f.text(owner.key, { x: colX[j] + (colW[j] - tw) / 2, y, w: tw, text: String(j), size: S.sizes.index, align: "center", color: "muted" });
    }
    y += idxH + S.gap.index;
  }

  // Headings: in a table a band of boxes, in a matrix words over their column.
  const headParts = [];
  if (hasColumns) {
    for (let j = 0; j < nCols; j += 1) {
      const part = info.partAt(`/grid/columns/${j}`);
      headParts.push(part);
      if (!part) continue;
      const box = [colX[j], y, colW[j], headH];
      if (part.absent) {
        f.place(part.key, { box });
        continue;
      }
      const b = table ? f.box(part.key, { x: box[0], y, w: box[2], h: headH, fill: "wash" }) : undefined;
      const a = table ? align(j) : "center";
      putLines(f, info, part.key, headLines[j], heading, box, a, padX, { size: S.sizes.heading, role: "name", color: table ? "ink" : "muted", ...(b === undefined ? {} : { within: b }) });
      if (!table) f.place(part.key, { box });
    }
  }
  // The corner's heading, over the row headings: drawn with the first heading there is.
  const leadOwner = headParts.find((p) => p && !p.absent) ?? (nRowHeads ? info.partAt("/grid/rows/0") : undefined);
  if (headW && hasColumns && leadLines.some((l) => l.some(Boolean)) && leadOwner && !leadOwner.absent) {
    putLines(f, info, leadOwner.key, leadLines, heading, [left - headW, y, headW, headH], "start", padX, { size: S.sizes.heading, role: "name", color: "muted" });
  }
  if (hasColumns) y += headH;

  const tones = Array.isArray(g.tones) ? g.tones : null;
  for (let i = 0; i < nRows; i += 1) {
    const top = y;
    const h = rowH[i];
    y += h;
    const rowPart = rowParts[i];
    // The row's number and heading go with the row.
    if (index && rowPart && !rowPart.absent) {
      const m = M.text(String(i), small);
      f.text(rowPart.key, { x: idxW - m.w, y: top + (h - m.h) / 2, w: m.w, text: String(i), size: S.sizes.index, color: "muted", align: "end" });
    }
    if (i < nRowHeads) {
      const part = info.partAt(`/grid/rows/${i}`);
      const box = [left - headW, top, headW, h];
      if (part && part.absent) f.place(part.key, { box });
      else if (part) {
        const b = table ? f.box(part.key, { x: box[0], y: top, w: headW, h, fill: "wash" }) : undefined;
        putLines(f, info, part.key, linesOf(`/grid/rows/${i}`, heading, headText), heading, box, "start", padX, { size: S.sizes.heading, role: "name", color: table ? "ink" : "muted", ...(b === undefined ? {} : { within: b }) });
        if (!table) f.place(part.key, { box });
      }
    }
    for (let j = 0; j < nCols; j += 1) {
      const path = `/grid/cells/${i}/${j}`;
      const part = info.partAt(path);
      if (!part) continue;
      const box = [colX[j], top, colW[j], h];
      f.place(part.key, { box });
      if (part.absent) continue;
      const texts = info.text(path);
      const fill = toneWord(tones ? toneByValue(tones, texts[0]) : undefined);
      const b = f.box(part.key, { x: box[0], y: top, w: box[2], h, ...(fill ? { fill } : {}) });
      putLines(f, info, part.key, cellLines[i][j], words, box, align(j), padX, { within: b });
    }
    if (rowPart) f.place(rowPart.key, { box: [colX[0] ?? left, top, gridW, h] });
  }
  return f.finish({ plan: ctx.plan, texts: info.texts });
}

/**
 * A text's lines in `box`, aligned, the block centred down the box. lines holds each line's text in
 * every state (wrapStates); each line is as wide as its widest state.
 */
function putLines(f, info, key, lines, font, [x, y, w, h], align, padX, opts) {
  if (!lines.some((l) => l.some(Boolean))) return;
  const M = f.measure;
  const th = M.text("0", font).h;
  const top = y + (h - lines.length * th) / 2;
  lines.forEach((perState, k) => {
    const tw = Math.max(...perState.map((t) => M.text(t, font).w));
    const tx = align === "start" ? x + padX : align === "end" ? x + w - padX - tw : x + (w - tw) / 2;
    info.put(f, key, { x: tx, y: top + k * th, w: tw, h: th, text: perState[0], align, ...opts }, perState);
  });
}

const COMPARE = {
  eq: (a, b) => a === b,
  ne: (a, b) => a !== b,
  lt: (a, b) => a < b,
  gt: (a, b) => a > b,
  le: (a, b) => a <= b,
  ge: (a, b) => a >= b,
};

/**
 * A written grid's tone by value (figure.json tone.byValue): the first entry that holds. Without
 * `by`, a cell's text is the entry's `is`; with `by`, the two compare as numbers when both read as
 * numbers. A comparison this layout can't read (`in`, or a text against a number) holds for none.
 */
export function toneByValue(tones, text) {
  for (const entry of tones) {
    if (!entry.by) {
      if (text === entry.is) return entry.tone;
      continue;
    }
    const a = Number(text);
    const b = Number(entry.is);
    const both = text.trim() !== "" && String(entry.is).trim() !== "" && Number.isFinite(a) && Number.isFinite(b);
    if (both && COMPARE[entry.by]?.(a, b)) return entry.tone;
    if (!both && (entry.by === "eq" || entry.by === "ne") && COMPARE[entry.by](text, entry.is)) return entry.tone;
  }
  return undefined;
}

