// Lays out a row: strips of cells, linked or stacked (formats/figure.json layout.row).
//
// A strip of cells reads left to right with its cells touching; a linked strip leaves room for an
// arrow between each two; a stack stands up, first cell at the bottom. Every cell of a strip is as
// wide as its widest text in any state, so positions line up and nothing moves when a value changes.
// A strip too wide for the room starts a new line, as a written wrap does.
//
// The helpers at the end are shared by the grid, card and scene layouts of the same package.

import { figure as FIGURE } from "../formats.js";
import { frame } from "./frame.js";
import { CLEAR, lanePlan } from "./lanes.js";

export function lay(resolvedList, ctx) {
  const info = statesOf(resolvedList);
  const f = frame(info.base, ctx);
  const S = f.style;
  const body = info.figure.row;
  const style = body.style ?? "cells";
  const strips = info.count("/row/strips");
  const index = body.index === true;
  const outside = ctx.room === "page" ? info.landsOutside : info.needsOutside;
  const budget = budgetWidth(ctx, S);

  const sized = [];
  for (let i = 0; i < strips; i += 1) sized.push(sizeStrip(info, f, `/row/strips/${i}`, { style, index }));
  // The states in which a strip holds nothing: no cell of it is there.
  for (const s of sized) {
    const cell = new RegExp(`^${s.path}/cells/[0-9]+$`);
    s.empty = resolvedList.map((r) => !r.parts.some((p) => cell.test(p.path) && !p.absent));
  }
  const labelW = Math.max(0, ...sized.map((s) => s.labelW));
  const labelCol = labelW ? labelW + 2 * S.gap.label : 0;
  // Strips of as many cells read as columns: the third cell of one is about the third of the next. So
  // they share the widest strip's cell width and their cells stand under each other, unless that
  // would wrap a strip onto more lines than it takes alone: a taller figure is worse than columns
  // that don't line up.
  if (style !== "stack" && sized.length > 1 && sized[0].count > 1 && sized.every((s) => s.count === sized[0].count)) {
    const lines = (s) => Math.ceil(s.count / perLineOf(f, info, s, { style, budget: budget - labelCol, outside }));
    const before = sized.map(lines);
    const kept = sized.map((s) => [s.cw, s.lineW]);
    const cw = Math.max(...sized.map((s) => s.cw));
    for (const s of sized) {
      s.cw = cw;
      s.lineW = (n) => (n > 0 ? n * s.cw + (n - 1) * s.link : 0);
    }
    if (sized.some((s, i) => lines(s) > before[i])) sized.forEach((s, i) => ([s.cw, s.lineW] = kept[i]));
  }

  // The title wraps at the content's width, never narrower than a card's.
  const contentW = style === "stack" ? sized.reduce((sum, s) => sum + Math.max(s.cw, s.labelW) + S.gap.strips, 0) : labelCol + Math.max(0, ...sized.map((s) => s.lineW(s.count)));
  let y = layTitle(f, info, 0, 0, Math.max(S.wrap.card, Math.min(contentW, budget)));

  if (style === "stack") {
    const tallest = Math.max(0, ...sized.map((s) => s.count * s.ch));
    let x = 0;
    for (const s of sized) x = drawStack(f, info, s, { x, top: y, tallest, index, outside }) + S.gap.strips;
    return f.finish({ plan: ctx.plan, texts: info.texts });
  }

  // Strips stand further apart than the lines of a wrapped strip, so a wrapped line reads as its
  // own strip's, never as the next one.
  const wraps = sized.map((s) => perLineOf(f, info, s, { style, budget: budget - labelCol, outside }) < s.count);
  for (let i = 0; i < sized.length; i += 1) {
    const s = sized[i];
    if (i > 0 && (wraps[i - 1] || wraps[i])) y += S.markRoom;
    const out = drawStrip(f, info, s, { x: labelCol, labelX: 0, top: y, style, index, budget: budget - labelCol, back: body.back === true, outside });
    y = out.bottom;
    // A strip's caption stands close under it, so the space after it is wider: it reads as this strip's, never as a lead to the next.
    if (i < sized.length - 1) y += out.caption ? S.gap.figure : S.gap.strips;
  }
  return f.finish({ plan: ctx.plan, texts: info.texts });
}

/** The sizes of one strip: its cells' common width and height, its label, how wide n cells are. */
function sizeStrip(info, f, path, { style, index }) {
  const S = f.style;
  const M = f.measure;
  const count = info.count(`${path}/cells`);
  const words = { font: "hand", size: S.sizes.words };
  const small = { font: "hand", size: S.sizes.small };
  let textW = 0;
  let subH = 0;
  let subW = 0;
  for (let j = 0; j < count; j += 1) {
    for (const t of info.text(`${path}/cells/${j}/text`)) textW = Math.max(textW, M.text(t, words).w);
    for (const t of info.text(`${path}/cells/${j}/sub`)) {
      if (!t) continue;
      const m = M.text(t, small);
      subW = Math.max(subW, m.w);
      subH = Math.max(subH, m.h);
    }
  }
  const lineH = M.text("0", words).h;
  const cw = Math.max(S.min.cell[0], Math.max(textW, subW) + 2 * S.pad.cell[0]);
  const ch = Math.max(S.min.cell[1], lineH + subH + 2 * S.pad.cell[1]);
  const link = style === "linked" ? S.gap.item : 0;
  // A label wraps at the label width, so a long one takes lines, not the row's width.
  const labelFont = { font: "hand", size: S.sizes.label };
  const labelLines = wrapStates(f, info.text(`${path}/label`), { ...labelFont, max: S.wrap.label });
  const labelW = Math.max(0, ...labelLines.flat().filter(Boolean).map((t) => M.text(t, labelFont).w));
  const labelH = labelLines.some((l) => l.some(Boolean)) ? labelLines.length * M.text("0", labelFont).h : 0;
  const indexH = index ? M.text("0", { font: "hand", size: S.sizes.index }).h : 0;
  return {
    path,
    part: info.partAt(path),
    count,
    cw,
    ch,
    link,
    lineH,
    subH,
    labelW,
    labelLines,
    labelH,
    indexH,
    lineW: (n) => (n > 0 ? n * cw + (n - 1) * link : 0),
  };
}

/** Draws one cell: its box, its text, its sub line. Returns nothing; an absent cell holds its slot. */
function drawCell(f, info, s, j, box) {
  const S = f.style;
  const path = `${s.path}/cells/${j}`;
  const part = info.partAt(path);
  if (!part) return null;
  const [x, y, w, h] = box;
  if (part.absent) {
    f.place(part.key, { box });
    return part;
  }
  const fill = toneWord(info.figure && pointer(info.figure, `${path}/tone`));
  const b = f.box(part.key, { x, y, w, h, shape: "rect", ...(fill ? { fill } : {}) });
  if (j === 0) s.firstBox = b;
  const texts = info.text(`${path}/text`);
  const subs = info.text(`${path}/sub`);
  const top = y + (h - s.lineH - s.subH) / 2;
  if (texts.some(Boolean)) info.put(f, part.key, { x, y: top, w: w, text: texts[0], align: "center", within: b }, texts);
  if (subs.some(Boolean)) {
    info.put(f, part.key, { x, y: top + s.lineH, w, text: subs[0], size: S.sizes.small, align: "center", color: "muted", within: b }, subs);
  }
  return part;
}

/** A strip read left to right. Returns its bottom (its `then` caption's lines under it counted) and whether it has a caption. */
function drawStrip(f, info, s, { x, labelX, top, style, index, budget, back, outside }) {
  const S = f.style;
  const M = f.measure;
  const perLine = perLineOf(f, info, s, { style, budget, outside });
  const x0 = outside ? x + s.cw + s.link : x;
  const rowH = s.ch + (index ? S.gap.index + s.indexH : 0);
  // The lines of a wrapped strip are a band apart, so marks on one line have room before the next.
  const between = S.markRoom;
  const lines = s.count ? Math.ceil(s.count / perLine) : 1;
  const lineOf = (j) => Math.floor(j / perLine);
  const colX = (j) => x0 + (j % perLine) * (s.cw + s.link);
  // Each line keeps room above and below for the lanes of the arrows stored between its cells.
  const lanes = laneRoom(f, info, s, { lineOf, colX, lines, index });
  const lineTop = [];
  let y = top;
  for (let l = 0; l < lines; l += 1) {
    y += lanes[l].top;
    lineTop.push(y);
    y += rowH + lanes[l].bottom + (l < lines - 1 ? between : 0);
  }
  const boxes = [];
  for (let j = 0; j < s.count; j += 1) boxes.push([colX(j), lineTop[lineOf(j)], s.cw, s.ch]);
  const bottom = Math.max(y, lineTop[0] + s.labelH);

  const stripKey = s.part?.key;
  // The label sits left of the first line, level with its cells, its lines centred on them.
  if (stripKey && !s.part.absent && s.labelH) {
    const lineH = s.labelH / s.labelLines.length;
    const labelTop = lineTop[0] + Math.max(0, (s.ch - s.labelH) / 2);
    s.labelLines.forEach((perState, k) => {
      const w = Math.max(...perState.map((t) => M.text(t, { font: "hand", size: S.sizes.label }).w));
      info.put(f, stripKey, { x: labelX, y: labelTop + k * lineH, w, h: lineH, text: perState[0], size: S.sizes.label, role: "name", color: "muted" }, perState);
    });
  }

  for (let j = 0; j < s.count; j += 1) {
    const part = drawCell(f, info, s, j, boxes[j]);
    if (!part || part.absent) continue;
    if (index) {
      const [bx, by, bw] = boxes[j];
      const tw = M.text(String(j), { font: "hand", size: S.sizes.index }).w;
      f.text(part.key, { x: bx + (bw - tw) / 2, y: by + s.ch + S.gap.index, w: tw, text: String(j), size: S.sizes.index, align: "center", color: "muted" });
    }
    if (style === "linked" && j > 0) {
      const prev = info.partAt(`${s.path}/cells/${j - 1}`);
      if (prev && !prev.absent) linkCells(f, part.key, boxes[j - 1], boxes[j], { back, midY: lineTop[lineOf(j - 1)] + rowH + lanes[lineOf(j - 1)].bottom + between / 2, turn: S.gap.strips, pair: S.line.pair });
    }
  }

  if (boxes.length) drawEmpty(f, info, s, boxes[0]);
  if (stripKey) {
    const cells = boxes.length ? boxes : [[x0, top, s.cw, s.ch]];
    const left = s.labelW ? labelX : Math.min(...cells.map((b) => b[0]));
    const right = Math.max(...cells.map((b) => b[0] + b[2]));
    const placed = { box: [left, top, right - left, bottom - top] };
    if (outside) {
      const first = cells[0];
      const last = cells[cells.length - 1];
      placed.outside = { before: [first[0] - s.cw - s.link, first[1], s.cw, s.ch], after: [last[0] + last[2] + s.link, last[1], s.cw, s.ch] };
    }
    f.place(stripKey, placed);
  }

  // `then`: a muted caption under the strip, with no arrow.
  const thens = info.text(`${s.path}/then`);
  if (stripKey && !s.part.absent && thens.some(Boolean)) {
    // The words start where the cells do and wrap at the strip's width, or a note's when the strip
    // is narrower, within the room.
    const left = x;
    const right = boxes.length ? Math.max(...boxes.map((b) => b[0] + b[2])) : x0 + s.cw;
    const max = Math.max(1, Math.min(Math.max(right - left, S.wrap.note), budget));
    const font = { font: "hand", size: S.sizes.label };
    const lines = wrapStates(f, thens, { ...font, max });
    const h = M.text("0", font).h;
    const ty = bottom + S.gap.label;
    // The words close the strip, so they come with its last cell, not before the cells they follow.
    const last = s.count ? info.partAt(`${s.path}/cells/${s.count - 1}`) : null;
    const owner = last && !last.absent ? last.key : stripKey;
    lines.forEach((perState, k) => {
      const w = Math.max(...perState.map((t) => M.text(t, font).w));
      info.put(f, owner, { x: left, y: ty + k * h, w, h, text: perState[0], size: S.sizes.label, color: "muted" }, perState);
    });
    return { bottom: ty + lines.length * h, caption: true };
  }
  return { bottom, caption: false };
}

/** The word a strip shows, in its first slot, at the states in which it holds nothing (figure.json layout.row). */
function drawEmpty(f, info, s, box) {
  const key = s.part?.key;
  if (!key || s.part.absent || !s.empty.some(Boolean)) return;
  const S = f.style;
  const font = { font: "hand", size: S.sizes.small };
  const m = f.measure.text(EMPTY, font);
  // Words wider than the slot are left out. They sit within the first cell's box, which is there when the strip holds a cell at any step.
  if (m.w > box[2] - 2) return;
  info.put(f, key, { x: box[0] + (box[2] - m.w) / 2, y: box[1] + (box[3] - m.h) / 2, w: m.w, h: m.h, text: s.empty[0] ? EMPTY : "", size: S.sizes.small, color: "muted", ...(s.firstBox !== undefined ? { within: s.firstBox } : {}) }, s.empty.map((e) => (e ? EMPTY : "")));
}

const EMPTY = "empty";

/** How many cells of a strip stand on one line: as written, else as many as the room holds. */
function perLineOf(f, info, s, { style, budget, outside }) {
  const S = f.style;
  const written = info.figure && pointer(info.figure, `${s.path}/wrap`);
  // Room for the slots just outside when a figure needs them (R7), and for a linked strip's turn
  // between lines, which runs half a gap past each end.
  const room = (outside ? budget - 2 * s.cw - 2 * s.link : budget) - (style === "linked" ? S.gap.strips : 0);
  const fits = Math.max(1, Math.floor((room + s.link) / (s.cw + s.link)));
  return Math.max(1, Math.min(written ?? s.count, fits, s.count || 1));
}

/** The arrow from one linked cell to the next, and with back the arrow the other way; drawn with the later cell. */
function linkCells(f, key, a, b, { back, midY, turn, pair }) {
  const sameLine = Math.abs(a[1] - b[1]) < 1e-6;
  const ay = a[1] + a[3] / 2;
  const by = b[1] + b[3] / 2;
  const off = back ? pair / 2 : 0;
  if (sameLine) {
    f.line(key, { pts: [[a[0] + a[2], ay - off], [b[0], by - off]], end: "arrow" });
    if (back) f.line(key, { pts: [[b[0], by + off], [a[0] + a[2], ay + off]], end: "arrow" });
    return;
  }
  // Across a wrap: out of the right side, down between the lines, back to the left, into the next.
  const outX = a[0] + a[2] + turn / 2;
  const inX = b[0] - turn / 2;
  f.line(key, { pts: [[a[0] + a[2], ay - off], [outX - off, ay - off], [outX - off, midY - off], [inX + off, midY - off], [inX + off, by - off], [b[0], by - off]], end: "arrow" });
  if (back) f.line(key, { pts: [[b[0], by + off], [inX - off, by + off], [inX - off, midY + off], [outX + off, midY + off], [outX + off, ay + off], [a[0] + a[2], ay + off]], end: "arrow" });
}

/**
 * The room each line of a strip keeps above and below for the lanes of the arrows the figure stores
 * between two cells of that line (lanes.js), as the mark placer will draw them: [{top, bottom}].
 */
function laneRoom(f, info, s, { lineOf, colX, lines, index }) {
  const room = Array.from({ length: lines }, () => ({ top: 0, bottom: 0 }));
  const cellOf = new Map();
  for (let j = 0; j < s.count; j += 1) {
    const part = info.partAt(`${s.path}/cells/${j}`);
    if (part) cellOf.set(part.key, j);
  }
  const byLine = new Map();
  for (const mark of info.base.marks) {
    if (mark.kind !== "arrow" || mark.hidden) continue;
    const from = (mark.targets ?? []).flat();
    if (from.length !== 1 || (mark.to ?? []).length !== 1) continue;
    const [a, b] = [cellOf.get(from[0]), cellOf.get(mark.to[0])];
    if (a === undefined || b === undefined || a === b || lineOf(a) !== lineOf(b)) continue;
    const box = (j) => [colX(j), 0, s.cw, s.ch];
    if (!byLine.has(lineOf(a))) byLine.set(lineOf(a), []);
    byLine.get(lineOf(a)).push({ key: mark.id, a: box(a), b: box(b), words: mark.words ?? "" });
  }
  const S = f.style;
  for (const [l, arcs] of byLine) {
    const inset = { top: 0, bottom: index ? S.gap.index + s.indexH + CLEAR : 0 };
    const plan = lanePlan(arcs, { S, M: f.measure, inset });
    room[l] = { top: plan.room.top ? plan.room.top + CLEAR : 0, bottom: plan.room.bottom ? plan.room.bottom - (index ? S.gap.index + s.indexH : 0) + CLEAR : 0 };
  }
  return room;
}

/** A stack: cells upward from a common floor, the first at the bottom. Returns its right edge. */
function drawStack(f, info, s, { x, top, tallest, index, outside }) {
  const S = f.style;
  const M = f.measure;
  const indexW = index ? M.text(String(Math.max(0, s.count - 1)), { font: "hand", size: S.sizes.index }).w + S.gap.index : 0;
  const slot = outside ? s.ch : 0;
  const floor = top + slot + tallest;
  const width = Math.max(s.cw, s.labelW);
  const cx = x + indexW + (width - s.cw) / 2;
  const boxes = [];
  for (let j = 0; j < s.count; j += 1) boxes.push([cx, floor - (j + 1) * s.ch, s.cw, s.ch]);
  for (let j = 0; j < s.count; j += 1) {
    const part = drawCell(f, info, s, j, boxes[j]);
    if (!part || part.absent || !index) continue;
    const m = M.text(String(j), { font: "hand", size: S.sizes.index });
    f.text(part.key, { x: cx - S.gap.index - m.w, y: boxes[j][1] + (s.ch - m.h) / 2, text: String(j), size: S.sizes.index, color: "muted", align: "end" });
  }
  const stripKey = s.part?.key;
  if (boxes.length) drawEmpty(f, info, s, boxes[0]);
  let bottom = floor + slot;
  if (stripKey && !s.part.absent && s.labelH) {
    const lineH = s.labelH / s.labelLines.length;
    s.labelLines.forEach((perState, k) => {
      info.put(f, stripKey, { x: cx + s.cw / 2 - s.labelW / 2, y: bottom + S.gap.label + k * lineH, w: s.labelW, h: lineH, text: perState[0], size: S.sizes.label, align: "center", role: "name", color: "muted" }, perState);
    });
    bottom += S.gap.label + s.labelH;
  }
  if (stripKey) {
    const placed = { box: [x, floor - s.count * s.ch, indexW + width, bottom - (floor - s.count * s.ch)] };
    if (outside) placed.outside = { before: [cx, floor, s.cw, s.ch], after: [cx, floor - (s.count + 1) * s.ch, s.cw, s.ch] };
    f.place(stripKey, placed);
  }
  return x + indexW + width;
}

// ---------------------------------------------------------------------------------------------
// Shared by this package's layouts.

/** The value at a JSON pointer, or undefined. */
export function pointer(doc, path) {
  let node = doc;
  for (const piece of path.split("/").slice(1)) {
    if (node === null || typeof node !== "object") return undefined;
    node = node[piece.replace(/~1/g, "/").replace(/~0/g, "~")];
  }
  return node;
}

const TONES = new Set(FIGURE.open.tone.words);

/** A tone word the skins know, or undefined: an unknown tone is no tone (figure.json open.tone). */
export function toneWord(word) {
  return typeof word === "string" && TONES.has(word) ? word : undefined;
}

/** formats/figure.json's drawing limit `id` for `room`, or undefined. */
export function limitOf(id, room) {
  const found = FIGURE.limits.list.find((l) => l.id === id);
  return found && typeof found[room] === "number" ? found[room] : undefined;
}

/** How wide a figure may be drawn in ctx.room, less the band kept for marks. Infinity for no room. */
export function budgetWidth(ctx, style) {
  const width = limitOf("width", ctx?.room);
  return width ? width - 2 * style.markRoom : Infinity;
}

/**
 * What a layout needs from the states of one figure: the parts of every state by path (the first
 * state's wins), each text in every state, list lengths over every state, and texts by item for
 * Laid.texts when there is more than one state.
 */
export function statesOf(resolvedList) {
  const first = resolvedList[0];
  const many = resolvedList.length > 1;
  // One part for each place, as the states hold it: the first state's, unless that one is absent and a later one is not
  // (a list empty at the start of a run holds a part later). A part is drawn by its place, so a later state's part of
  // the same place under another key (a map's key, written later) is drawn as that place's.
  const byPath = new Map();
  for (const r of resolvedList) {
    for (const p of r.parts) {
      const had = byPath.get(p.path);
      if (!had || (had.absent && !p.absent)) byPath.set(p.path, p);
    }
  }
  const parts = [...byPath.values()];
  const texts = many ? {} : undefined;
  // Room for the slot just outside a list when a mark may stand there at any state (R7).
  // A placeholder alone names an object or the members of a list of a run, never the slot outside (address.targets.run).
  const position = (a) => a.includes("{{") && !/^(?:[a-z][a-z0-9-]*:)?\{\{[^{}]+\}\}$/.test(a);
  const lands = (m) => (m.targets ?? []).flat().some((k) => /@(?:before|after)$/.test(k));
  const needsOutside = resolvedList.some((r) => (r.marks ?? []).some((m) => m.at.some(position) || lands(m)));
  // The reading page lays out every state of a figure at once, so it knows whether a mark ever stands in the slot. Room kept
  // for one that never does would stand empty between a strip's label and its cells, and push the cells off the middle.
  const landsOutside = resolvedList.some((r) => (r.marks ?? []).some(lands));
  return {
    base: { figure: first.figure, parts, marks: first.marks ?? [] },
    figure: first.figure,
    many,
    texts,
    needsOutside,
    landsOutside,
    partAt: (path) => byPath.get(path),
    /** The text at `path` in each state; a missing or null value is "". */
    text: (path) =>
      resolvedList.map((r) => {
        const v = pointer(r.figure, path);
        return v === undefined || v === null ? "" : String(v);
      }),
    /** The longest a list at `path` is in any state. */
    count: (path) => Math.max(0, ...resolvedList.map((r) => (Array.isArray(pointer(r.figure, path)) ? pointer(r.figure, path).length : 0))),
    /** A text item whose words differ by state: drawn with the first, sized by the caller for all. */
    put(f, key, opts, perState) {
      const index = f.text(key, opts);
      if (many && perState) texts[index] = perState.map(String);
      return index;
    },
  };
}

/**
 * The title, wrapped at `max`, at x, y. Returns the y below it and its gap, or y when the figure
 * has no title part.
 */
export function layTitle(f, info, x, y, max) {
  const part = info.partAt("/title");
  if (!part || part.absent) return y;
  const S = f.style;
  const states = info.text("/title");
  const lines = wrapStates(f, states, { font: "hand", size: S.sizes.title, max });
  let top = y;
  for (const perState of lines) {
    const m = f.measure.text(perState[0], { font: "hand", size: S.sizes.title });
    const w = Math.max(...perState.map((t) => f.measure.text(t, { font: "hand", size: S.sizes.title }).w));
    info.put(f, part.key, { x, y: top, w, h: m.h, text: perState[0], size: S.sizes.title, role: "name" }, perState);
    top += m.h;
  }
  return top + S.gap.title;
}

/**
 * Each state's text wrapped at max: one entry per line, holding that line's text in each state
 * ("" where a state has fewer lines).
 */
export function wrapStates(f, states, { font, size, max }) {
  const wrapped = states.map((t) => f.measure.wrap(t, { font, size, max }));
  const n = Math.max(...wrapped.map((w) => w.length));
  const out = [];
  for (let k = 0; k < n; k += 1) out.push(wrapped.map((w) => w[k] ?? ""));
  return out;
}
