// Lays out a card: lines, or names with their values, on one note (figure.json card).
//
// The card is one rounded box drawn with whichever line shows first, so it is there before any
// line and the lines appear inside it. Each line's place is its own band of the card, which is
// what a mark on a line points at. A long line wraps at the card's width.

import { frame } from "./frame.js";
import { layTitle, pointer, statesOf, toneWord, wrapStates } from "./row.js";

export function lay(resolvedList, ctx) {
  const info = statesOf(resolvedList);
  const f = frame(info.base, ctx);
  const S = f.style;
  const M = f.measure;
  const listName = info.count("/card/items") > 0 ? "items" : "lines";
  const n = info.count(`/card/${listName}`);
  const words = { font: "hand", size: S.sizes.words };
  const [padX, padY] = S.pad.card;
  const max = S.wrap.card;

  // Every line wrapped at the card's width; with items, the names share a column. A name column
  // that would leave the values less than half the card wraps its names at half the card, so
  // neither column is cut to a word a line.
  const widest = (lines) => Math.max(0, ...lines.flatMap((perState) => perState.map((t) => M.text(t, words).w)));
  const keyOf = (i) => info.text(`/card/items/${i}/key`);
  const fullKeyW = listName === "items" ? Math.max(0, ...Array.from({ length: n }, (_, i) => Math.max(...keyOf(i).map((t) => M.text(t, words).w)))) : 0;
  const keyMax = fullKeyW > max / 2 ? Math.max(S.min.box[0], max / 2) : fullKeyW;
  const keyLines = listName === "items" ? Array.from({ length: n }, (_, i) => wrapStates(f, keyOf(i), { ...words, max: keyMax })) : [];
  const keyW = Math.max(0, ...keyLines.map(widest));
  const keyGap = keyW ? S.gap.item / 2 : 0;
  const valueMax = Math.max(S.min.box[0], max - keyW - keyGap);
  const lineH0 = M.text("0", words).h;
  const rows = [];
  let innerW = 0;
  for (let i = 0; i < n; i += 1) {
    const path = `/card/${listName}/${i}`;
    const text = listName === "items" ? `${path}/value` : `${path}/text`;
    const lines = wrapStates(f, info.text(text), { ...words, max: valueMax });
    innerW = Math.max(innerW, keyW + keyGap + widest(lines));
    const keys = keyLines[i] ?? [];
    rows.push({ path, part: info.partAt(path), lines, keys, h: Math.max(lines.length, keys.length) * lineH0 });
  }
  const cardW = innerW + 2 * padX;
  let y = layTitle(f, info, 0, 0, Math.max(max, cardW));

  // The card's box goes with the line that shows first.
  const shown = rows.filter((r) => r.part && !r.part.absent);
  const first = shown.length ? shown.reduce((a, b) => (b.part.group < a.part.group || (b.part.group === a.part.group && b.part.order < a.part.order) ? b : a)) : null;
  const top = y;
  const heights = rows.reduce((sum, r) => sum + r.h, 0) + Math.max(0, rows.length - 1) * S.gap.line;
  const box = first ? f.box(first.part.key, { x: 0, y: top, w: cardW, h: heights + 2 * padY, shape: "round", fill: "wash" }) : undefined;

  y = top + padY;
  for (let i = 0; i < rows.length; i += 1) {
    const r = rows[i];
    const band = [0, i === 0 ? top : y - S.gap.line / 2, cardW, r.h + (i === 0 ? padY : S.gap.line / 2) + (i === rows.length - 1 ? padY : S.gap.line / 2)];
    if (r.part) f.place(r.part.key, { box: band });
    if (r.part && !r.part.absent) {
      const color = toneWord(pointer(info.figure, `${r.path}/tone`)) ?? "ink";
      const lineH = M.text("0", words).h;
      r.keys.forEach((perState, k) => {
        if (!perState.some(Boolean)) return;
        const w = Math.max(...perState.map((t) => M.text(t, words).w));
        info.put(f, r.part.key, { x: padX, y: y + k * lineH, w, text: perState[0], color: "muted", role: "name", within: box }, perState);
      });
      r.lines.forEach((perState, k) => {
        if (!perState.some(Boolean)) return;
        const w = Math.max(...perState.map((t) => M.text(t, words).w));
        info.put(f, r.part.key, { x: padX + keyW + keyGap, y: y + k * lineH, w, text: perState[0], color, within: box }, perState);
      });
    }
    y += r.h + S.gap.line;
  }
  return f.finish({ plan: ctx.plan, texts: info.texts });
}
