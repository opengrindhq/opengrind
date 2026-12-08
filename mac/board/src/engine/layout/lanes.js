// Lanes for the arrows that join boxes standing on one line: the cells of a row, or of a grid's row.
//
// The arrows are laid out together, as brackets are: each leaves its box straight up (or down), runs
// level in a lane and comes straight down into the other box. An arrow that holds another, or whose
// words stand over another's end, runs in a lane further out, and two that share no stretch of the
// line share a lane. Two arrows whose ends interleave would cross on one side, so they go to opposite
// sides of the line. The words of an arrow stand just outside its own run, in its lane, between the
// uprights of the arrows further out; an arrow whose words find no room there goes to the other side
// when it crosses nothing there. On a box's side, the ends of the arrows that go left stand left of
// those that go right, the outer ones nearer the middle, so no end's upright passes through another
// arrow's run; the middle itself stays clear where an index number stands there. On a side with nothing written by the
// boxes, a box whose ends all go one way spreads them over the whole side, so a lone end leaves from its middle and an
// arrow between two neighbours is as long as a box is wide. The first lane runs its corner, an arrowhead and a label's gap
// off its boxes, and the run into a box is one piece, so the head is drawn near full size and the words clear it.
//
// The plan is a pure function of the boxes and the words, so the row layout reserves the room the
// lanes need when a figure stores its arrows, and the mark placer draws them where it reserved.

/** How far an arrow's end stands off its box. */
export const SHORT = 4;
/** Room kept between the lanes' room and what stands next to it. */
export const CLEAR = 3;
/** The least room between two lanes, and between words and a run. */
const STEP = 10;
const GAP = 2;
/** The radius of a lane's corners. */
const CORNER = 6;
/** The longest step between two points of a lane, so a skin's smooth curve through them keeps to the lane. */
const SPACING = 12;

const centre = (box) => box[0] + box[2] / 2;

/** Whether two boxes stand on one line: the same top and the same height. */
export const sameLine = (a, b) => Math.abs(a[1] - b[1]) < 0.5 && Math.abs(a[3] - b[3]) < 0.5;

/**
 * A lane's corners as points about evenly apart: a smooth curve through points far apart overshoots
 * its corners, while one through points a step apart rounds them and runs straight between. The last
 * run, straight into the box, stays one piece: a skin sizes an arrowhead by the last piece (Excalidraw
 * to half its length), and pieces a step long drew heads a few pixels wide.
 */
function path(corners) {
  const out = [corners[0]];
  for (let i = 1; i < corners.length; i += 1) {
    const [p, q] = [corners[i - 1], corners[i]];
    const n = i === corners.length - 1 ? 1 : Math.max(1, Math.ceil(Math.hypot(q[0] - p[0], q[1] - p[1]) / SPACING));
    for (let k = 1; k <= n; k += 1) out.push([p[0] + ((q[0] - p[0]) * k) / n, p[1] + ((q[1] - p[1]) * k) / n]);
  }
  return out.filter((pt, i) => i === 0 || Math.hypot(pt[0] - out[i - 1][0], pt[1] - out[i - 1][1]) > 0.01);
}

/**
 * @param {{key: string, a: number[], b: number[], words?: string}[]} arcs from box a to box b, all on one line, a and b apart
 * @param {{S: object, M: object, inset?: {top: number, bottom: number}, flip?: boolean}} ctx inset: room kept clear next to the line on each side,
 *   as for the index numbers under a row's cells; flip puts the larger set of arrows below, not above
 * @returns {{arcs: Map<string, {side: "top"|"bottom", level: number, pts: number[][], words: number[]|null, lines: string[]}>, room: {top: number, bottom: number}}}
 *   room is how far the lanes and their words reach out from the line on each side.
 */
export function lanePlan(arcs, { S, M, inset = { top: 0, bottom: 0 }, flip = false }) {
  const size = S.sizes.mark;
  const font = { font: "hand", size };
  const blockOf = (words, max) => {
    const lines = words ? M.wrap(words, { ...font, max }) : [];
    return { lines, ww: Math.max(0, ...lines.map((l) => M.text(l, font).w)), wh: lines.reduce((sum, l) => sum + M.text(l, font).h, 0) };
  };
  const one = arcs.map((arc, i) => {
    const [lo, hi] = centre(arc.a) <= centre(arc.b) ? [arc.a, arc.b] : [arc.b, arc.a];
    const block = blockOf(arc.words, S.wrap.note);
    const mid = (centre(lo) + centre(hi)) / 2;
    return { ...arc, i, lo, hi, x0: centre(lo), x1: centre(hi), ...block, mid, foot: [Math.min(lo[0], mid - block.ww / 2), Math.max(hi[0] + hi[2], mid + block.ww / 2)] };
  });

  // Sides: arrows whose ends interleave go to opposite sides, the larger set above.
  const interleave = (p, q) => (p.x0 < q.x0 && q.x0 < p.x1 && p.x1 < q.x1) || (q.x0 < p.x0 && p.x0 < q.x1 && q.x1 < p.x1);
  const colour = new Array(one.length).fill(-1);
  for (let s = 0; s < one.length; s += 1) {
    if (colour[s] >= 0) continue;
    colour[s] = 0;
    const queue = [s];
    while (queue.length) {
      const p = queue.shift();
      for (let q = 0; q < one.length; q += 1) {
        if (q === p || !interleave(one[p], one[q]) || colour[q] >= 0) continue;
        colour[q] = 1 - colour[p];
        queue.push(q);
      }
    }
  }
  const zeros = colour.filter((c) => c === 0).length;
  const top = (zeros >= one.length - zeros) !== flip ? 0 : 1;
  const sides = one.map((arc) => (colour[arc.i] === top ? "top" : "bottom"));

  // An arrow whose words find no room in its lane goes to the other side, when no arrow there
  // interleaves with it, and the plan is made again.
  let plan = planFor(sides);
  for (let tries = 0; tries < one.length && plan.misfits.length; tries += 1) {
    const moved = plan.misfits.find((arc) => !one.some((other) => other !== arc && sides[other.i] !== sides[arc.i] && interleave(arc, other)));
    if (!moved) break;
    sides[moved.i] = sides[moved.i] === "top" ? "bottom" : "top";
    const next = planFor(sides);
    if (next.misfits.length >= plan.misfits.length) {
      sides[moved.i] = sides[moved.i] === "top" ? "bottom" : "top";
      break;
    }
    plan = next;
  }
  return { arcs: plan.arcs, room: plan.room };

  /** The lanes with each arrow on the side given: levels, ends, words, heights and points. */
  function planFor(sideOf) {
    const all = one.map((arc) => ({ ...arc, side: sideOf[arc.i] }));

    // Levels: narrowest first; an arrow runs outside every arrow of its side that it holds, that
    // shares an end going its way, whose ends stand under its words, or whose words meet its words.
    const conflict = (p, q) => {
      if (p.x0 === q.x0 || p.x1 === q.x1) return true;
      if (Math.min(p.x1, q.x1) - Math.max(p.x0, q.x0) > 0.5) return true;
      const under = (arc, other) => arc.ww > 0 && other.x0 < arc.mid + arc.ww / 2 + GAP && other.x1 > arc.mid - arc.ww / 2 - GAP;
      const words = p.ww > 0 && q.ww > 0 && Math.abs(p.mid - q.mid) < (p.ww + q.ww) / 2 + 2 * GAP;
      return under(p, q) || under(q, p) || words;
    };
    const byWidth = [...all].sort((p, q) => p.foot[1] - p.foot[0] - (q.foot[1] - q.foot[0]) || p.i - q.i);
    for (const arc of byWidth) {
      arc.level = 1;
      for (const other of byWidth) {
        if (other === arc) break;
        if (other.side === arc.side && conflict(arc, other)) arc.level = Math.max(arc.level, other.level + 1);
      }
    }

    // Ends on each box's side: those going left on its left, those going right on its right, the
    // outer ones nearer the middle.
    const ends = new Map();
    const endOf = (arc, box, going) => {
      const key = `${box.join(",")}|${arc.side}`;
      if (!ends.has(key)) ends.set(key, { box, side: arc.side, left: [], right: [] });
      ends.get(key)[going].push(arc);
    };
    for (const arc of all) {
      endOf(arc, arc.lo, "right");
      endOf(arc, arc.hi, "left");
    }
    const port = new Map();
    for (const { box, left, right, side } of ends.values()) {
      left.sort((p, q) => p.level - q.level || p.i - q.i);
      right.sort((p, q) => q.level - p.level || p.i - q.i);
      const along = (list, from, to) => list.forEach((arc, k) => port.set(`${arc.i}|${box.join(",")}`, box[0] + box[2] * (from + ((to - from) * (k + 0.5)) / list.length)));
      // The middle stays clear, for what is written under a box's middle, as an index number is. With nothing written
      // there, ends that all go one way take the whole side.
      const whole = !inset[side] && (!left.length || !right.length);
      along(left, 0.1, whole ? 0.9 : 0.4);
      along(right, whole ? 0.1 : 0.6, 0.9);
    }
    const portsOf = (arc) => [port.get(`${arc.i}|${arc.a.join(",")}`), port.get(`${arc.i}|${arc.b.join(",")}`)];

    // Words stand in their own lane, clear of the uprights of the arrows that run further out: moved
    // along between them, and wrapped narrower when they are wider than the room there.
    const misfits = [];
    for (const arc of all) {
      if (!arc.lines.length) continue;
      const [xa, xb] = portsOf(arc);
      const [lo, hi] = [Math.min(xa, xb), Math.max(xa, xb)];
      // The uprights further out cut the lane into stretches; the words take the stretch round
      // their middle when they fit there, else the widest stretch over their run.
      const cuts = [-Infinity, ...all.filter((o) => o.side === arc.side && o.level > arc.level).flatMap(portsOf), Infinity].sort((p, q) => p - q);
      const stretches = cuts.slice(1).map((x, k) => [cuts[k], x]).filter(([a, b]) => b > lo && a < hi);
      const mid = (xa + xb) / 2;
      const room = ([a, b]) => Math.min(b, hi + arc.ww) - Math.max(a, lo - arc.ww);
      const [left, right] = stretches.find(([a, b]) => a <= mid && mid <= b && b - a - 4 * GAP >= arc.ww) ?? stretches.sort((p, q) => room(q) - room(p))[0] ?? [-Infinity, Infinity];
      const [from, to] = [left + 2 * GAP, right - 2 * GAP];
      if (arc.ww > to - from) Object.assign(arc, blockOf(arc.words, to - from));
      if (arc.ww > to - from) misfits.push(arc);
      arc.wx = Math.min(Math.max(mid - arc.ww / 2, from), to - arc.ww);
    }

    // How far out each lane runs: past the room kept clear, then each a step and its words beyond the last.
    const room = { top: 0, bottom: 0 };
    const height = { top: [], bottom: [] };
    for (const side of ["top", "bottom"]) {
      const mine = all.filter((a) => a.side === side);
      const levels = Math.max(0, ...mine.map((a) => a.level));
      // The first lane leaves room for its corner and a last run an arrowhead and a label's gap long, so the head is drawn
      // near full size and the words clear it.
      let h = inset[side] + SHORT + CORNER + S.line.arrow + S.gap.label;
      for (let L = 1; L <= levels; L += 1) {
        height[side][L] = h;
        const words = Math.max(0, ...mine.filter((a) => a.level === L).map((a) => a.wh));
        h += Math.max(STEP, words ? words + 3 * GAP : 0);
      }
      room[side] = levels ? h : 0;
    }

    const out = new Map();
    for (const arc of all) {
      const up = arc.side === "top" ? -1 : 1;
      const edge = (box) => (up < 0 ? box[1] : box[1] + box[3]);
      const [xa, xb] = portsOf(arc);
      const run = edge(arc.a) + up * height[arc.side][arc.level];
      const toward = Math.sign(xb - xa) || 1;
      const r = Math.max(0, Math.min(CORNER, Math.abs(xb - xa) / 2, (height[arc.side][arc.level] - SHORT) / 2));
      const pts = path([
        [xa, edge(arc.a) + up * SHORT],
        [xa, run - up * r],
        [xa + toward * r, run],
        [xb - toward * r, run],
        [xb, run - up * r],
        [xb, edge(arc.b) + up * SHORT],
      ]);
      const words = arc.lines.length ? [arc.wx, up < 0 ? run - GAP - arc.wh : run + GAP, arc.ww, arc.wh] : null;
      out.set(arc.key, { side: arc.side, level: arc.level, pts, words, lines: arc.lines });
    }
    return { arcs: out, room, misfits };
  }
}
