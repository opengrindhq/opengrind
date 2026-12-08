// Lays out a network of style tables: boxes in rows (package P7).
//
// figure.json: boxes in rows, in the order written; how many go in a row is the engine's to choose.
// The engine takes as many as fit the room's width. Columns line up from row to row, so the space
// between two columns and between two rows is clear from end to end, and every line runs in those
// channels with right angles: straight across between neighbours in a row, otherwise down (or up)
// out of its table into the channel by its row, along to the channel beside its far table, and into
// that table from above or below. Runs that share a channel take tracks of their own. A line to its
// own table is a loop on its right (on its left when only its right meets a neighbour's line), one
// under another while they fit, else one round another; the column channel beside it keeps room
// for the loops, so the channel's own runs pass clear of them.

import { figure as FORMAT } from "../formats.js";
import { assignTracks as assign, bestAttempt, directedOf, drawNetwork, edgeWords, endsOf, nodeLook, readNetwork, roomWidth, spacing } from "./network.js";

const range = (n) => Array.from({ length: n }, (_, i) => i);

/**
 * @param {object[]} resolvedList one Resolved per state (one in this build)
 * @param {{room: string, measure: object, style: object, plan: object[], layFor: Function}} ctx
 * @returns {object} a Laid (contracts/laid.schema.json)
 */
export function lay(resolvedList, ctx) {
  // Words that find no clear place get wider channels.
  // The last try is wide enough for the widest of them, so one long word that can't wrap fits a gap.
  const tried = [];
  const S = ctx.style;
  const widest = Math.max(0, ...readNetwork(resolvedList[0]).edges.map((e) => (e.edge.label ? edgeWords(e.edge.label, ctx).w + 2 * S.gap.label : 0)));
  for (let attempt = 0; attempt < 4; attempt += 1) {
    const step = attempt * S.sizes.small * 2;
    tried.push(attemptLayout(resolvedList, ctx, attempt === 3 ? Math.max(step, widest - S.gap.table) : step));
    if (tried[attempt].clean) break;
  }
  return bestAttempt(tried).f.finish({ plan: ctx.plan });
}

function attemptLayout(resolvedList, ctx, more) {
  const resolved = resolvedList[0];
  const model = readNetwork(resolved);
  const S = ctx.style;
  // The example rows of a table stay on the reading page; the board's rooms leave them out, so a schema is tables of columns only.
  if (ctx.room !== "page") for (const nd of model.nodes) for (const c of nd.compartments) if (Array.isArray(c.comp.columns)) c.dropped = true;
  const sp = spacing(S, "tables");
  // On a later attempt, words that found no clear place get room between the ends on a table's side:
  // the ports spread wider, and a table with many lines grows wide enough for them.
  const portStep = sp.port + (more ? Math.max(0, ...model.edges.map((e) => (e.edge.label ? edgeWords(e.edge.label, ctx).w + 2 * S.gap.label : 0))) : 0);
  const touching = model.nodes.map((n) => model.edges.filter((e) => e.from !== e.to && (e.from === n.i || e.to === n.i)).length);
  const sizing = (n) => (more ? { minW: (touching[n.i] - 1) * portStep + 2 * sp.portEdge } : {});
  // `wrap` is what a table's lines are held to when the tables are narrowed to stand two to a row.
  let wrap = {};
  const lookOf = (nd, extra = {}) => nodeLook(nd, ctx, { ...sizing(nd), ...wrap, ...extra });
  let looks = model.nodes.map((nd) => lookOf(nd));
  const n = looks.length;
  const ends = (edge) => endsOf(edge, "tables", directedOf("tables", model.net));
  const gap = S.gap.table + more;

  // As many to a row as fit the room, columns lined up.
  const fit = roomWidth(FORMAT.limits, ctx.room) - 2 * S.markRoom;
  const columnsOf = (ls, k) => range(k).map((j) => Math.max(0, ...range(n).filter((i) => i % k === j).map((i) => ls[i].w)));
  const columnsFor = (k) => columnsOf(looks, k);
  const perRow = (ls) => {
    let k = Math.max(1, Math.min(n, ctx.inRow ?? n));
    while (k > 1) {
      // Counted with the plain gap, so wider channels for words never take a table out of its row.
      if (columnsOf(ls, k).reduce((s, w) => s + w, 0) + S.gap.table * (k - 1) <= fit) break;
      k -= 1;
    }
    return k;
  };
  let k = perRow(looks);
  // In the board's rooms, tables too wide to stand two to a row have their lines' notes wrapped, as little as gets two: from
  // just under the widest table down to half the room, which always holds two.
  if (k < 2 && n > 1 && ctx.room !== "page" && (ctx.inRow ?? n) > 1) {
    const half = Math.floor((fit - S.gap.table) / 2);
    for (let max = Math.floor(Math.max(...looks.map((l) => l.w)) - S.sizes.small); ; max -= 2 * S.sizes.small) {
      const extra = { lineMax: Math.max(max, half) };
      const narrow = model.nodes.map((nd) => lookOf(nd, extra));
      if (perRow(narrow) >= 2 || extra.lineMax === half) {
        if (perRow(narrow) >= 2) {
          wrap = extra;
          looks = narrow;
          k = perRow(narrow);
        }
        break;
      }
    }
  }
  const rowsCount = Math.ceil(n / k);
  const colW = columnsFor(k);
  const rowOf = (i) => Math.floor(i / k);
  const colOf = (i) => i % k;
  const lines = model.edges.filter((e) => e.from !== undefined && e.to !== undefined && e.from !== e.to && !e.absent && !model.nodes[e.from].absent && !model.nodes[e.to].absent);
  const neighbours = (e) => rowOf(e.from) === rowOf(e.to) && Math.abs(colOf(e.from) - colOf(e.to)) === 1;

  // Loops to a table's own self, the side each stands on, and the room each column keeps for them.
  const selfs = new Map();
  for (const e of model.edges) {
    if (e.from === undefined || e.from !== e.to || e.absent || model.nodes[e.from].absent) continue;
    selfs.set(e.from, [...(selfs.get(e.from) ?? []), e]);
  }
  const meets = (i, right) => lines.some((e) => neighbours(e) && (e.from === i || e.to === i) && colOf(e.from === i ? e.to : e.from) > colOf(i) === right);
  const loopSide = new Map([...selfs.keys()].map((i) => [i, meets(i, true) && !meets(i, false) ? "left" : "right"]));
  // A table with loops grows tall enough to hold them one under another below its name, with room
  // under them for a level line to a neighbour on that side.
  for (const [i, es] of selfs) {
    const total = (S.gap.sibling + sp.port) * (es.length - 1) + S.gap.sibling;
    const under = meets(i, loopSide.get(i) === "right") ? 2 * (S.gap.line + 1) + 2 * sp.portEdge : 0;
    const minH = looks[i].head + S.gap.line + total + S.gap.index + under;
    if (looks[i].box[3] < minH) looks[i] = lookOf(model.nodes[i], { minH });
  }
  const rowH = range(rowsCount).map((r) => Math.max(0, ...range(n).filter((i) => rowOf(i) === r).map((i) => looks[i].h)));
  const loopR = new Array(k).fill(0);
  const loopL = new Array(k).fill(0);
  // A loop's words stand beside its outer side, so a loop round another keeps them clear.
  const wordRoom = (e) => (e.edge.label ? edgeWords(e.edge.label, ctx).w + 2 * S.gap.label : 0);
  const outAt = (es, j) => sp.loop + es.slice(0, j).reduce((sum, e) => sum + 2 * sp.pair + wordRoom(e), 0);
  for (const [i, es] of selfs) {
    const room = Math.max(...es.map((e, j) => outAt(es, j) + wordRoom(e)));
    const list = loopSide.get(i) === "left" ? loopL : loopR;
    list[colOf(i)] = Math.max(list[colOf(i)], room);
  }

  // Channels: horizontal h<r> under row r (h-1 above the first), vertical v<j> left of column j.
  let hTracks = new Map();
  let vTracks = new Map();
  let hCount = new Map();
  let vCount = new Map();
  let geo = null;
  for (let pass = 0; pass < 12; pass += 1) {
    const hRoom = (r) => gap + sp.track * Math.max(0, (hCount.get(r) ?? 1) - 1);
    const vCore = (j) => gap + sp.track * Math.max(0, (vCount.get(j) ?? 1) - 1);
    const vRoom = (j) => vCore(j) + (j > 0 ? loopR[j - 1] : 0) + (j < k ? loopL[j] : 0);
    const colX = [];
    let x = vCount.has(0) ? vRoom(0) : loopL[0];
    for (let j = 0; j < k; j += 1) {
      colX.push(x);
      x += colW[j] + (j < k - 1 ? vRoom(j + 1) : 0);
    }
    const rowY = [];
    let y = hCount.has(-1) ? hRoom(-1) : 0;
    for (let r = 0; r < rowsCount; r += 1) {
      rowY.push(y);
      y += rowH[r] + (r < rowsCount - 1 ? hRoom(r) : 0);
    }
    // Tables of a column stand on its left edge, so the column reads as one edge, not a stagger.
    const at = range(n).map((i) => [colX[colOf(i)], rowY[rowOf(i)]]);
    const box = (i) => [at[i][0] + looks[i].box[0], at[i][1] + looks[i].box[1], looks[i].box[2], looks[i].box[3]];
    const bottom = (i) => at[i][1] + looks[i].h;
    const hMid = (r) => (r < 0 ? rowY[0] - hRoom(-1) / 2 : r >= rowsCount - 1 ? rowY[rowsCount - 1] + rowH[rowsCount - 1] + hRoom(r) / 2 : rowY[r] + rowH[r] + hRoom(r) / 2);
    // The middle of a column channel's own room, past the loops that stand in it.
    const vMid = (j) => (j <= 0 ? colX[0] - loopL[0] - vCore(0) / 2 : j >= k ? colX[k - 1] + colW[k - 1] + loopR[k - 1] + vCore(k) / 2 : colX[j] - loopL[j] - vCore(j) / 2);
    const trackOf = (tracks, counts, ch, key) => ((tracks.get(ch)?.get(key) ?? 0) - ((counts.get(ch) ?? 1) - 1) / 2) * sp.track;
    const hAt = (r, key) => hMid(r) + trackOf(hTracks, hCount, r, key);
    const vAt = (j, key) => vMid(j) + trackOf(vTracks, vCount, j, key);

    // Ports on each side of a box, spread in the order of where their lines go.
    const sides = new Map();
    const want = new Map();
    const plan = new Map();
    for (const e of lines) {
      const [a, b] = [e.from, e.to];
      const [ra, rb, ca, cb] = [rowOf(a), rowOf(b), colOf(a), colOf(b)];
      let p;
      if (neighbours(e)) p = { kind: "side", aSide: ca < cb ? "right" : "left", bSide: ca < cb ? "left" : "right" };
      else if (rb === ra + 1 || rb === ra - 1) p = { kind: "near", aSide: rb > ra ? "bottom" : "top", bSide: rb > ra ? "top" : "bottom", h: Math.min(ra, rb) };
      else if (rb === ra) p = { kind: "same", aSide: "bottom", bSide: "bottom", h: ra };
      else {
        const downward = rb > ra;
        const v = cb > ca ? cb : cb < ca ? cb + 1 : ca + 1;
        p = { kind: "far", aSide: downward ? "bottom" : "top", bSide: downward ? "top" : "bottom", h1: downward ? ra : ra - 1, h2: downward ? rb - 1 : rb, v };
      }
      plan.set(e.i, p);
      const other = (i) => box(i)[0] + box(i)[2] / 2;
      const otherY = (i) => box(i)[1] + box(i)[3] / 2;
      for (const [node, side, toward] of [
        [a, p.aSide, p.kind === "far" ? vMid(p.v) : p.kind === "side" ? otherY(b) : other(b)],
        [b, p.bSide, p.kind === "far" ? vMid(p.v) : p.kind === "side" ? otherY(a) : other(a)],
      ]) {
        const key = `${node}:${side}`;
        sides.set(key, [...(sides.get(key) ?? []), { e: e.i, node: node === a ? "a" : "b", toward }]);
      }
    }
    for (const [key, items] of sides) {
      const [node, side] = key.split(":");
      const b = box(Number(node));
      const along = side === "left" || side === "right" ? [b[1] + sp.portEdge, b[1] + b[3] - sp.portEdge] : [b[0] + sp.portEdge, b[0] + b[2] - sp.portEdge];
      items.sort((p, q) => p.toward - q.toward || p.e - q.e);
      const step = items.length > 1 ? Math.min(portStep, Math.max(0, along[1] - along[0]) / (items.length - 1)) : 0;
      const mid = (along[0] + along[1]) / 2;
      items.forEach((it, i) => want.set(`${it.e}:${it.node}`, mid + (i - (items.length - 1) / 2) * step));
    }
    // A table's top and the bottom of the table above it face one channel. Where a line leaves that
    // bottom at the place another line comes into this top, the top's ports move half a step aside,
    // so the two never run down one x.
    const portsOn = (i, side) => (sides.get(`${i}:${side}`) ?? []).map((it) => ({ e: it.e, x: want.get(`${it.e}:${it.node}`), key: `${it.e}:${it.node}` }));
    for (let i = k; i < n; i += 1) {
      const tops = portsOn(i, "top");
      const bottoms = portsOn(i - k, "bottom");
      if (!tops.some((t) => bottoms.some((u) => u.e !== t.e && Math.abs(u.x - t.x) < sp.track / 2))) continue;
      const b = box(i);
      const step = tops.length > 1 ? Math.abs(tops[1].x - tops[0].x) || sp.port : sp.port;
      const most = Math.max(...tops.map((t) => t.x));
      const shift = most + step / 2 <= b[0] + b[2] - sp.portEdge ? step / 2 : -step / 2;
      for (const t of tops) want.set(t.key, t.x + shift);
    }
    // Where the loops on a table's side stand, top to bottom: one under another below its name while
    // they fit, else round its middle.
    const loopBand = (i, side) => {
      const es = selfs.get(i);
      if (!es || loopSide.get(i) !== side) return null;
      const b = box(i);
      const tall = S.gap.sibling;
      const total = (tall + sp.port) * (es.length - 1) + tall;
      const top = b[1] + looks[i].head + S.gap.line;
      if (top + total <= b[1] + b[3] - S.gap.index) return [top, top + total];
      const mid = b[1] + b[3] / 2;
      return [Math.max(b[1] + S.gap.index, mid - tall / 2 - sp.port * (es.length - 1)), Math.min(b[1] + b[3] - S.gap.index, mid + tall / 2 + sp.port * (es.length - 1))];
    };
    const sidePoint = (i, side, along) => {
      const b = box(i);
      if (side === "left") return [b[0], along];
      if (side === "right") return [b[0] + b[2], along];
      if (side === "top") return [along, b[1]];
      return [along, bottom(i)];
    };

    // Routes, and the runs each channel must hold.
    const routes = new Map();
    const hRuns = new Map();
    const vRuns = new Map();
    const run = (map, ch, lo, hi, key, up = [], down = []) => map.set(ch, [...(map.get(ch) ?? []), { lo: Math.min(lo, hi), hi: Math.max(lo, hi), key, up, down }]);
    for (const e of lines) {
      const p = plan.get(e.i);
      const [a, b] = [e.from, e.to];
      const pa = want.get(`${e.i}:a`);
      const pb = want.get(`${e.i}:b`);
      const A = sidePoint(a, p.aSide, pa);
      const B = sidePoint(b, p.bSide, pb);
      let pts;
      if (p.kind === "side") {
        const y = (pa + pb) / 2;
        const ba = box(a);
        const bb = box(b);
        const lo = Math.max(ba[1], bb[1]) + sp.portEdge;
        const hi = Math.min(ba[1] + ba[3], bb[1] + bb[3]) - sp.portEdge;
        // Clear of the loops that stand on either facing side.
        const bands = [loopBand(a, p.aSide), loopBand(b, p.bSide)].filter(Boolean);
        const clearOf = (v) => bands.every(([t, u]) => v < t - S.gap.line || v > u + S.gap.line);
        const near = Math.min(Math.max(y, lo), hi);
        const spots = [near, ...bands.flatMap(([t, u]) => [t - S.gap.line - 1, u + S.gap.line + 1])].filter((v) => v >= lo && v <= hi && clearOf(v));
        const level = lo <= hi ? spots.sort((u, v) => Math.abs(u - y) - Math.abs(v - y))[0] : undefined;
        // No level clear of both: each end at a clear place on its own side, with a jog between.
        const own = (i, at, side) => {
          const bi = box(i);
          const band = loopBand(i, side);
          const range = [bi[1] + sp.portEdge, bi[1] + bi[3] - sp.portEdge];
          const ok = (v) => v >= range[0] && v <= range[1] && (!band || v < band[0] - S.gap.line || v > band[1] + S.gap.line);
          return [at, ...(band ? [band[0] - S.gap.line - 1, band[1] + S.gap.line + 1] : [])].find(ok) ?? at;
        };
        const ya = own(a, A[1], p.aSide);
        const yb = own(b, B[1], p.bSide);
        pts = level !== undefined ? [[A[0], level], [B[0], level]] : Math.abs(ya - yb) < 0.5 ? [[A[0], ya], [B[0], yb]] : [[A[0], ya], [(A[0] + B[0]) / 2, ya], [(A[0] + B[0]) / 2, yb], [B[0], yb]];
      } else if (p.kind === "near" || p.kind === "same") {
        const t = hAt(p.h, e.i);
        pts = Math.abs(A[0] - B[0]) < 0.5 && p.kind === "near" ? [A, B] : [A, [A[0], t], [B[0], t], B];
        // Where it meets the channel's top and its bottom: a line going down leaves by the top.
        const downward = p.kind === "same" || rowOf(b) > rowOf(a);
        if (pts.length > 2) run(hRuns, p.h, A[0], B[0], e.i, p.kind === "same" ? [A[0], B[0]] : downward ? [A[0]] : [B[0]], p.kind === "same" ? [] : downward ? [B[0]] : [A[0]]);
      } else {
        const t1 = hAt(p.h1, `${e.i}:1`);
        const t2 = hAt(p.h2, `${e.i}:2`);
        const x = vAt(p.v, e.i);
        pts = [A, [A[0], t1], [x, t1], [x, t2], [B[0], t2], B];
        const downward = rowOf(b) > rowOf(a);
        run(hRuns, p.h1, A[0], x, `${e.i}:1`, downward ? [A[0]] : [x], downward ? [x] : [A[0]]);
        run(hRuns, p.h2, x, B[0], `${e.i}:2`, downward ? [x] : [B[0]], downward ? [B[0]] : [x]);
        // Across the rows, a run is taken to fill both channels it joins, so the column channels' tracks
        // never wait on the row channels' and the two settle.
        const ext = (r) => [hMid(r) - hRoom(r) / 2, hMid(r) + hRoom(r) / 2];
        run(vRuns, p.v, Math.min(...ext(p.h1), ...ext(p.h2)), Math.max(...ext(p.h1), ...ext(p.h2)), e.i);
      }
      routes.set(e.i, pts);
    }
    geo = { at, routes, plan };

    // Tracks for what each channel holds; lay out again while a channel needs more room than it had.
    // A channel never gives room back, so the room settles, and then the tracks.
    const nextH = new Map();
    const nextHc = new Map();
    for (const [ch, list] of hRuns) {
      const { tracks, count } = assign(list, sp.track);
      nextH.set(ch, tracks);
      nextHc.set(ch, Math.max(count, hCount.get(ch) ?? 0));
    }
    const nextV = new Map();
    const nextVc = new Map();
    for (const [ch, list] of vRuns) {
      const { tracks, count } = assign(list, sp.track);
      nextV.set(ch, tracks);
      nextVc.set(ch, Math.max(count, vCount.get(ch) ?? 0));
    }
    const same = (a, b) => a.size === b.size && [...a].every(([key, v]) => b.get(key) === v);
    const settled = same(nextHc, hCount) && same(nextVc, vCount) && [...nextH].every(([ch, t]) => same(t, hTracks.get(ch) ?? new Map())) && [...nextV].every(([ch, t]) => same(t, vTracks.get(ch) ?? new Map()));
    hTracks = nextH;
    vTracks = nextV;
    hCount = nextHc;
    vCount = nextVc;
    if (settled) break;
  }

  // Loops: on their side, clear of the level lines that meet that side, stacked while they fit.
  for (const [i, es] of selfs) {
    const side = loopSide.get(i);
    const [x, y] = geo.at[i];
    const b = [x + looks[i].box[0], y + looks[i].box[1], looks[i].box[2], looks[i].box[3]];
    const blockers = lines
      .filter((e) => geo.plan.get(e.i)?.kind === "side" && (e.from === i || e.to === i) && (colOf(e.from === i ? e.to : e.from) > colOf(i)) === (side === "right"))
      .map((e) => geo.routes.get(e.i)[0][1]);
    const tall = S.gap.sibling;
    const total = (tall + sp.port) * (es.length - 1) + tall;
    const clear = (top) => blockers.every((by) => by < top - S.gap.line || by > top + total + S.gap.line);
    let y0 = null;
    for (let top = b[1] + looks[i].head + S.gap.line; top + total <= b[1] + b[3] - S.gap.index; top += S.gap.line) {
      if (clear(top)) {
        y0 = top;
        break;
      }
    }
    const edge = side === "right" ? b[0] + b[2] : b[0];
    const dir = side === "right" ? 1 : -1;
    es.forEach((e, j) => {
      let y1;
      let y2;
      let out = sp.loop;
      if (y0 !== null) {
        y1 = y0 + (tall + sp.port) * j;
        y2 = y1 + tall;
      } else {
        const mid = b[1] + b[3] / 2;
        y1 = Math.max(b[1] + S.gap.index, mid - tall / 2 - sp.port * j);
        y2 = Math.min(b[1] + b[3] - S.gap.index, mid + tall / 2 + sp.port * j);
        out = outAt(es, j);
      }
      geo.routes.set(e.i, [[edge, y1], [edge + dir * out, y1], [edge + dir * out, y2], [edge, y2]]);
    });
  }

  return drawNetwork(resolved, model, ctx, { at: geo.at, looks, routes: geo.routes, ends });
}
