// Lays out a scene: two to four figures side by side, unless place puts one below another
// (formats/figure.json layout.others), and the arrows of its joins. With no place written, a figure
// that would pass the room's width starts a new line.
//
// Each figure is laid out by its own module, as if it stood alone, and then copied in whole: its
// items, its parts' boxes and its slots just outside. A scene adds only its title, the gaps and the
// joins. Only a join with `on` is drawn in this build (R6): an arrow from each row of one grid to
// each row of the other whose named columns hold the same text.

import { frame } from "./frame.js";
import { moduleFor } from "./index.js";
import { budgetWidth, layTitle, limitOf, statesOf } from "./row.js";
import { intersects, lineCrosses } from "./check.js";
import { itemBounds, withValues } from "./frame.js";

export function lay(resolvedList, ctx) {
  const info = statesOf(resolvedList);
  const f = frame(info.base, ctx);
  const S = f.style;
  const figures = info.figure.figures;

  const laids = [];
  for (let i = 0; i < figures.length; i += 1) {
    const out = layChild(resolvedList, i, ctx);
    if (out.refuse) return out;
    laids.push(out);
  }

  // Where each figure sits, from place, else beside the one before.
  const rects = new Map();
  const placed = [];
  const places = new Map((info.figure.place ?? []).map((p) => [p.figure, p]));
  const budget = budgetWidth(ctx, S);
  // rows: the figures of a row stand side by side, the rows one under another from the left; a figure that would pass the
  // room's width starts a new line under what is placed. aside: one figure at the right of every row, level with the first,
  // or under them when the widest figure and it would pass the room's width together.
  const byId = new Map(figures.map((child, i) => [child.id, i]));
  const rowed = (info.figure.rows ?? []).length > 0;
  if (rowed) {
    const aside = info.figure.aside ? laids[byId.get(info.figure.aside)].inner : null;
    const widest = Math.max(0, ...info.figure.rows.flat().map((id) => laids[byId.get(id)].inner[2]));
    const beside = aside !== null && widest + S.gap.figure + aside[2] <= budget;
    const room = beside ? budget - aside[2] - S.gap.figure : budget;
    const bottom = () => (placed.length ? Math.max(...placed.map((r) => r[1] + r[3])) : -S.gap.figure);
    for (const row of info.figure.rows) {
      let next = [0, 0];
      row.forEach((id, k) => {
        const [, , w, h] = laids[byId.get(id)].inner;
        let [x, y] = k === 0 ? [0, bottom() + S.gap.figure] : next;
        if (k > 0 && x + w > room) [x, y] = [0, bottom() + S.gap.figure];
        const rect = [x, y, w, h];
        rects.set(id, rect);
        placed.push(rect);
        next = [x + w + S.gap.figure, y];
      });
    }
    if (aside) {
      const edge = Math.max(0, ...placed.map((r) => r[0] + r[2]));
      const rect = beside ? [edge + S.gap.figure, 0, aside[2], aside[3]] : [0, bottom() + S.gap.figure, aside[2], aside[3]];
      rects.set(info.figure.aside, rect);
      placed.push(rect);
    }
  }
  figures.forEach((child, i) => {
    if (rowed) return;
    const [, , w, h] = laids[i].inner;
    const p = places.get(child.id);
    const refId = p?.below ?? p?.beside ?? (i > 0 ? figures[i - 1].id : null);
    const ref = rects.get(refId) ?? (i > 0 ? rects.get(figures[i - 1].id) : null);
    const below = Boolean(p?.below) && rects.has(p.below);
    let x = ref ? (below ? ref[0] : ref[0] + ref[2] + S.gap.figure) : 0;
    let y = ref ? (below ? ref[1] + ref[3] + S.gap.figure : ref[1]) : 0;
    // With no place written, or beside another, a figure that would pass the room's width starts a new line.
    if ((!p || (p.beside && !below)) && ref && x + w > budget) {
      x = 0;
      y = Math.max(...placed.map((r) => r[1] + r[3])) + S.gap.figure;
    }
    for (let moved = true; moved; ) {
      moved = false;
      for (const r of placed) {
        if (x < r[0] + r[2] + S.gap.figure && r[0] < x + w + S.gap.figure && y < r[1] + r[3] + S.gap.figure && r[1] < y + h + S.gap.figure) {
          if (below) y = r[1] + r[3] + S.gap.figure;
          else x = r[0] + r[2] + S.gap.figure;
          moved = true;
        }
      }
    }
    const rect = [x, y, w, h];
    rects.set(child.id, rect);
    placed.push(rect);
  });

  const contentW = Math.max(0, ...placed.map((r) => r[0] + r[2]));
  const top = layTitle(f, info, 0, 0, Math.max(S.wrap.card, contentW));
  const boxes = new Map();
  // What a join's arrow may not cross: every box and every word of the scene.
  const obstacles = top > 0 ? [[0, 0, Math.max(S.wrap.card, contentW), top - S.gap.title]] : [];
  const axes = [];
  const shapes = {};
  figures.forEach((child, i) => {
    const r = rects.get(child.id);
    r[1] += top;
    const [dx, dy] = [r[0] - laids[i].inner[0], r[1] - laids[i].inner[1]];
    copyIn(f, info, laids[i], dx, dy, boxes, obstacles, shapes);
    for (const a of laids[i].axes ?? []) axes.push(withValues(a, { ...a, scale: [a.scale[0] + dx, a.scale[1]], reach: [a.reach[0] + dx, a.reach[1] + dx], span: [a.span[0] + dy, a.span[1] + dy] }));
  });

  const joined = drawJoins(f, info, figures, boxes, obstacles, ctx);
  if (joined?.refuse) return joined;
  return f.finish({ plan: ctx.plan, texts: info.texts, axes, ...(Object.keys(shapes).length ? { shapes } : {}) });
}

/**
 * The figure at `i` of the scene, laid out alone: its parts with paths from its own root, and the
 * scene's marks that fall on it, so it keeps the slots just outside a list that they need (R7).
 */
function layChild(resolvedList, i, ctx) {
  const prefix = `/figures/${i}`;
  const subList = resolvedList.map((r) => {
    const parts = r.parts.filter((p) => p.path.startsWith(`${prefix}/`));
    const keys = new Set(parts.map((p) => p.key));
    const id = r.figure.figures[i].id;
    const onIt = (key) => keys.has(key) || key.startsWith(`${prefix}/`);
    const marks = (r.marks ?? []).filter((m) => [...(m.targets ?? []).flat(), ...(m.to ?? [])].some(onIt) || (id && m.at.some((a) => a.startsWith(`${id}:`))));
    return { figure: r.figure.figures[i], groups: r.groups, parts: parts.map((p) => ({ ...p, path: p.path.slice(prefix.length) })), marks };
  });
  const name = moduleFor(subList[0].figure);
  if (!name) return { refuse: { code: "newer-format", at: `${prefix}/form`, hint: "this board can't lay out that form" } };
  const keys = [...new Set(subList.flatMap((r) => r.parts.map((p) => p.key)))];
  const plan = [{ group: subList[0].groups[0]?.id ?? "first", keys }];
  const out = ctx.layFor(name)(subList, { ...ctx, plan });
  if (out.refuse) return { refuse: { ...out.refuse, at: `${prefix}${out.refuse.at === "/" ? "" : out.refuse.at}` } };
  return out;
}

/** Copies a laid figure into the scene's frame, moved by dx, dy, keeping every part's box and each box's shape at each state. */
function copyIn(f, info, laid, dx, dy, boxes, obstacles, shapes) {
  const index = new Map();
  laid.items.forEach((item, k) => {
    const { t, part, role } = item;
    let at;
    if (t === "box") at = f.box(part, { x: item.x + dx, y: item.y + dy, w: item.w, h: item.h, shape: item.shape, fill: item.fill, stroke: item.stroke, dash: item.dash, solid: item.solid, role });
    else if (t === "line") at = f.line(part, { pts: item.pts.map(([x, y]) => [x + dx, y + dy]), curved: item.curved, start: item.start, end: item.end, dash: item.dash, stroke: item.stroke, fill: item.fill, solid: item.solid, role });
    else if (t === "pic") at = f.pic(part, { x: item.x + dx, y: item.y + dy, w: item.w, h: item.h, name: item.name, role });
    else {
      const within = item.within === undefined ? undefined : index.get(item.within);
      at = f.text(part, { x: item.x + dx, y: item.y + dy, w: item.w, h: item.h, text: item.text, size: item.size, align: item.align, color: item.color, font: item.font, role, within });
    }
    index.set(k, at);
    if (t !== "line" && !(t === "text" && item.text === "")) {
      const [x, y, w, h] = itemBounds(item);
      obstacles.push([x + dx, y + dy, w, h]);
    }
    if (laid.texts?.[k] && info.texts) info.texts[at] = laid.texts[k];
    if (laid.shapes?.[k]) shapes[at] = laid.shapes[k];
  });
  const move = ([x, y, w, h]) => [x + dx, y + dy, w, h];
  for (const [key, entry] of Object.entries(laid.parts)) {
    boxes.set(key, move(entry.box));
    f.place(key, { box: move(entry.box), ...(entry.outside ? { outside: { before: move(entry.outside.before), after: move(entry.outside.after) } } : {}) });
    if (entry.head) f.head(key, move(entry.head));
  }
}

/**
 * The arrows of every join with `on`, between the rows of two grids. Each arrow leaves its row's own
 * edge, not the edge of the figure round it, since a title or a heading may be wider than the cells.
 * It takes the first route that crosses no box and no words of the scene: straight across when the
 * rows face each other, else round the outside of the two rows, else under or over whatever sits
 * between them. A join with no clear route is refused with overlap, so a writer can place the two
 * figures side by side.
 */
function drawJoins(f, info, figures, boxes, obstacles, ctx) {
  const S = f.style;
  const M = f.measure;
  const at = (id) => figures.findIndex((child) => child.id === id);
  const cap = limitOf("join-arrows", ctx.room) ?? Infinity;
  const joins = info.figure.joins ?? [];
  for (let ji = 0; ji < joins.length; ji += 1) {
    const join = joins[ji];
    if (!join.on) continue;
    const a = at(join.from);
    const b = at(join.to);
    if (a < 0 || b < 0 || a === b) continue;
    const ga = figures[a].grid;
    const gb = figures[b].grid;
    if (!ga || !gb) continue;
    const ca = (ga.columns ?? []).indexOf(join.on.from);
    const cb = (gb.columns ?? []).indexOf(join.on.to);
    if (ca < 0 || cb < 0) continue;
    const pairs = [];
    (ga.cells ?? []).forEach((rowA, ia) => {
      const va = rowA[ca];
      if (va === null || va === undefined || va === "" || va === "NULL") return;
      (gb.cells ?? []).forEach((rowB, ib) => {
        if (rowB[cb] === va) pairs.push([ia, ib]);
      });
    });
    if (pairs.length > cap) return { refuse: { code: "too-many", at: `/joins/${ji}`, have: pairs.length, limit: cap, hint: "the join draws more arrows than the board allows; join fewer rows" } };
    const drawn = [];
    for (const [ia, ib] of pairs) {
      const pa = info.partAt(`/figures/${a}/grid/cells/${ia}`);
      const pb = info.partAt(`/figures/${b}/grid/cells/${ib}`);
      if (!pa || !pb || pa.absent || pb.absent || !boxes.has(pa.key) || !boxes.has(pb.key)) continue;
      drawn.push({ pa, pb, A: boxes.get(pa.key), B: boxes.get(pb.key) });
    }
    // Arrows that share a bend run side by side, a little apart, inside the gap.
    const spacing = Math.min(S.line.pair, (S.gap.figure - 2 * EDGE) / Math.max(1, drawn.length));
    let first = null;
    for (let k = 0; k < drawn.length; k += 1) {
      const { pa, pb, A, B } = drawn[k];
      const route = routeOf(A, B, EDGE + k * spacing, obstacles);
      if (!route) return { refuse: { code: "overlap", at: `/joins/${ji}`, hint: "the join's arrows would run through another figure; place the two joined figures side by side" } };
      // Drawn with whichever end shows later, so an arrow never waits on nothing.
      const owner = pb.group > pa.group || (pb.group === pa.group && pb.order > pa.order) ? pb : pa;
      f.line(owner.key, { pts: route.pts, end: "arrow" });
      if (!first) first = { owner, route };
      else first.last = route;
    }
    if (first && join.label) {
      const m = M.text(join.label, { font: "hand", size: S.sizes.label });
      const rect = labelPlace(first.route, first.last ?? first.route, m, S, obstacles);
      f.text(first.owner.key, { x: rect[0], y: rect[1], text: join.label, size: S.sizes.label, color: "muted" });
      obstacles.push(rect);
    }
  }
  return null;
}

/** How far a bend keeps from what it goes round. */
const EDGE = 4;

/**
 * The first clear route from row box A to row box B: points, the kind of route, and where its bend
 * runs. `off` is how far out this arrow's bend runs. null when every route crosses something.
 */
function routeOf(A, B, off, obstacles) {
  const ya = A[1] + A[3] / 2;
  const yb = B[1] + B[3] / 2;
  const right = (r) => r[0] + r[2];
  const clear = (pts) => !obstacles.some((r) => lineCrosses(pts, r));
  const tries = [];
  if (B[0] >= right(A)) tries.push({ kind: "straight", pts: [[right(A), ya], [B[0], yb]] });
  if (A[0] >= right(B)) tries.push({ kind: "straight", pts: [[A[0], ya], [right(B), yb]] });
  // Round the outside: out of the same side of both rows, past whatever lies between them.
  const lo = Math.min(ya, yb);
  const hi = Math.max(ya, yb);
  const between = obstacles.filter((r) => r[1] < hi && r[1] + r[3] > lo);
  const leftX = Math.min(A[0], B[0], ...between.filter((r) => r[0] < Math.min(A[0], B[0])).map((r) => r[0])) - off;
  const rightX = Math.max(right(A), right(B), ...between.filter((r) => right(r) > Math.max(right(A), right(B))).map(right)) + off;
  const nearLeft = Math.min(A[0], B[0]) - off;
  const nearRight = Math.max(right(A), right(B)) + off;
  for (const x of [nearLeft, leftX]) tries.push({ kind: "left", x, pts: [[A[0], ya], [x, ya], [x, yb], [B[0], yb]] });
  for (const x of [nearRight, rightX]) tries.push({ kind: "right", x, pts: [[right(A), ya], [x, ya], [x, yb], [right(B), yb]] });
  // Under or over what sits between: out of the facing sides, along the gap beside each row.
  const facing = (B[0] + B[2] / 2 >= A[0] + A[2] / 2) ? [right(A) + off, B[0] - off, right(A), B[0]] : [A[0] - off, right(B) + off, A[0], right(B)];
  const [xa, xb, ea, eb] = facing;
  const span = [Math.min(xa, xb), Math.max(xa, xb)];
  const across = obstacles.filter((r) => r[0] < span[1] && right(r) > span[0]);
  const below = Math.max(A[1] + A[3], B[1] + B[3], ...across.filter((r) => r[1] < hi).map((r) => r[1] + r[3])) + off;
  const above = Math.min(A[1], B[1], ...across.filter((r) => r[1] + r[3] > lo).map((r) => r[1])) - off;
  for (const [kind, y] of [["under", below], ["over", above]]) {
    tries.push({ kind, y, pts: [[ea, ya], [xa, ya], [xa, y], [xb, y], [xb, yb], [eb, yb]] });
  }
  return tries.find((t) => clear(t.pts)) ?? null;
}

/**
 * Where a join's label goes: under the middle of a straight route, beside the outermost bend of
 * one round the outside, past the outermost run of one under or over. From there it moves on
 * outward until it sits on nothing.
 */
function labelPlace(route, outer, m, S, obstacles) {
  const g = S.gap.label;
  const ys = route.pts.map((p) => p[1]);
  const xs = route.pts.map((p) => p[0]);
  const midY = (Math.min(...ys) + Math.max(...ys)) / 2 - m.h / 2;
  const midX = (Math.min(...xs) + Math.max(...xs)) / 2 - m.w / 2;
  let rect;
  let move;
  if (route.kind === "straight") [rect, move] = [[midX, Math.max(...ys) + g, m.w, m.h], [0, 1]];
  else if (route.kind === "left") [rect, move] = [[outer.x - g - m.w, midY, m.w, m.h], [-1, 0]];
  else if (route.kind === "right") [rect, move] = [[outer.x + g, midY, m.w, m.h], [1, 0]];
  else if (route.kind === "under") [rect, move] = [[midX, outer.y + g, m.w, m.h], [0, 1]];
  else [rect, move] = [[midX, outer.y - g - m.h, m.w, m.h], [0, -1]];
  for (let hit = true; hit; ) {
    hit = false;
    for (const r of obstacles) {
      if (!intersects(rect, r)) continue;
      hit = true;
      if (move[1] > 0) rect[1] = r[1] + r[3] + g;
      else if (move[1] < 0) rect[1] = r[1] - g - m.h;
      else if (move[0] > 0) rect[0] = r[0] + r[2] + g;
      else rect[0] = r[0] - g - m.w;
    }
  }
  return rect;
}
