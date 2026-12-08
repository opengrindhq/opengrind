// A laid figure drawn for what is shown (figure.json reveal.whole). The layout places every part of every group, so no
// box moves when a group is shown. Inside a box of compartments (a class, a table) that would leave a blank row for each
// line not shown yet and room under the last: here the shown lines close up in their order, the box ends under its last
// shown line, or under the lowest line that meets its side, and a line that met its lower side is drawn on to it.
// Pure: the Laid is not changed; a copy is returned, with base naming the Laid it came from.

import { itemBounds } from "./frame.js";

const EPS = 0.5;
/** Room kept under a line that meets a box's side, so the line still meets the side and not its corner. */
const SIDE_ROOM = 8;

/** The y of an item's top. */
const topOf = (item) => itemBounds(item)[1];

/**
 * @param {object} laid a Laid
 * @param {Iterable<number>} shown the item indices on view
 * @param {object} resolved the Resolved, for which parts are boxes of compartments and which parts are inside them
 * @returns {object} laid itself when nothing in a box of compartments is hidden, else a copy drawn for what is shown
 */
export function drawnFor(laid, shown, resolved) {
  const on = new Set(shown);
  const parts = resolved?.parts ?? [];
  const holders = new Set(parts.filter((p) => p.kind === "compartment").map((p) => p.parent));
  if (!holders.size || on.size === laid.items.length) return laid;
  const parentOf = new Map(parts.map((p) => [p.key, p.parent]));
  const under = (key, node) => {
    for (let k = parentOf.get(key), n = 0; k && n < 32; k = parentOf.get(k), n += 1) if (k === node) return true;
    return false;
  };

  let items = null;
  let partBoxes = null;
  for (const node of holders) {
    const own = laid.parts[node];
    if (!own) continue;
    const boxAt = own.items.find((i) => laid.items[i]?.t === "box");
    if (boxAt === undefined || !on.has(boxAt)) continue;
    const inner = Object.keys(laid.parts).filter((k) => under(k, node));
    const children = [...new Set(inner.flatMap((k) => laid.parts[k].items))].filter((i) => laid.items[i]);
    const hidden = children.filter((i) => !on.has(i));
    if (!hidden.length) continue;

    const box = itemBounds(laid.items[boxAt]);
    const [top, bottom] = [box[1], box[1] + box[3]];
    const contentBottom = Math.max(...children.map((i) => itemBounds(laid.items[i])).map((b) => b[1] + b[3]));
    const pad = bottom - contentBottom;
    // Each hidden item gives up the rows from its top to the next item's top: its own row and the gap after it.
    const tops = [...new Set(children.map((i) => topOf(laid.items[i])))].sort((a, b) => a - b);
    const nextTop = (y) => tops.find((t) => t > y + EPS) ?? contentBottom;
    const gaps = [...new Set(hidden.map((i) => topOf(laid.items[i])))]
      .filter((y) => !children.some((i) => on.has(i) && Math.abs(topOf(laid.items[i]) - y) <= EPS))
      .map((y) => [y, nextTop(y) - y]);
    const shiftAt = (y) => gaps.reduce((sum, [g, h]) => (g < y - EPS ? sum + h : sum), 0);
    if (!gaps.some(([, h]) => h > EPS)) continue;

    items ??= laid.items.slice();
    partBoxes ??= {};
    for (const i of children) {
      const item = items[i];
      const dy = shiftAt(topOf(item));
      if (dy <= EPS) continue;
      items[i] = item.t === "line" ? { ...item, pts: item.pts.map(([x, y]) => [x, y - dy]) } : { ...item, y: item.y - dy };
    }
    for (const k of inner) {
      const b = laid.parts[k].box;
      const dy = shiftAt(b[1]);
      if (dy > EPS) partBoxes[k] = [b[0], b[1] - dy, b[2], b[3]];
    }

    // The box ends under its last shown line, or under the lowest line of another part that meets its side.
    const shownBottom = Math.max(top, ...children.filter((i) => on.has(i)).map((i) => itemBounds(items[i])).map((b) => b[1] + b[3]));
    let end = shownBottom + pad;
    const meets = (p, side) => Math.abs(p[0] - side) <= EPS && p[1] > top + EPS && p[1] < bottom - EPS;
    for (const [i, item] of laid.items.entries()) {
      if (item.t !== "line" || !on.has(i) || children.includes(i)) continue;
      for (const p of [item.pts[0], item.pts.at(-1)]) {
        if (meets(p, box[0]) || meets(p, box[0] + box[2])) end = Math.max(end, p[1] + SIDE_ROOM);
      }
    }
    end = Math.min(end, bottom);
    if (end >= bottom - EPS) continue;
    items[boxAt] = { ...items[boxAt], h: end - top };
    partBoxes[node] = [own.box[0], own.box[1], own.box[2], own.box[3] - (bottom - end)];
    // A line that met the box's lower side is drawn on to its new one.
    const onBottom = (p) => Math.abs(p[1] - bottom) <= EPS && p[0] >= box[0] - EPS && p[0] <= box[0] + box[2] + EPS;
    for (const [i, item] of items.entries()) {
      if (item.t !== "line" || children.includes(i)) continue;
      let pts = item.pts;
      if (onBottom(pts[0])) pts = [[pts[0][0], end], ...pts];
      if (onBottom(pts.at(-1))) pts = [...pts, [pts.at(-1)[0], end]];
      if (pts !== item.pts) items[i] = { ...item, pts };
    }
  }
  if (!items) return laid;
  const out = { ...laid, items, base: laid.base ?? laid };
  out.parts = Object.fromEntries(Object.entries(laid.parts).map(([k, p]) => [k, partBoxes[k] ? { ...p, box: partBoxes[k] } : p]));
  return out;
}
