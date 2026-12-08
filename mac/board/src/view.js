// Where the board engine's figures go, and where the view goes when a cue draws, marks or points.
//
// The free area is the view less the tool bar across the top and the zoom buttons at the bottom left (and the app's
// dock under them), with a margin: first the band between them; the controls are boxes, so a figure too tall or too wide
// for the band goes whole into a larger free rectangle beside them when one holds it at a readable zoom. The rules, for the teacher's figures only (the interviewer's older drawings and the
// learner's own ink keep their own):
// - After a cue, the figure it drew on is shown whole in the free area, marks and all, at a zoom that keeps its smallest
//   words READABLE px high. The zoom it has is kept when the figure fits at it, unless the figure was just put up: that one
//   is framed at the largest readable zoom up to 1 that fits it.
// - A figure that doesn't fit at that floor is shown at the floor, cut only the way it is too big (one too tall stays whole
//   across when it fits across), and what the cue drew or pointed at is shown with
//   its context: the name of the box round it and that box (a pointed class, a marked cell), the names of the boxes
//   round that, then the figure's title, as many as fit, from the first. A fresh figure that doesn't
//   fit shows its top left. From cue to cue the view moves as little as keeps the cue's part in the free area.
// - A step of a run is such a cue: its part is everything the step changed, what glided included. On a run's scene too
//   tall to show whole, the view holds that part as near the scene's top as it can, so the figures above the change stay
//   in sight and stepping comes back to the top whenever the change allows.
// - Every other figure is either wholly in the free area or wholly out of the view, never cut by an edge or under the
//   tool bar or the zoom buttons, as far as the view can keep it so at the zoom the cue's figure reads at. Figures stand
//   side by side in a row, tops level, GAP apart, so that is mostly possible across: at any zoom the floor allows, GAP is
//   wider on screen than the margin. Over and under it would not be: the chrome takes a fifth of the view's height and
//   more. Where it can't be (a figure that goes into a free rectangle beside the controls), an older figure is left cut
//   rather than the cue's figure shrunk to frame both: the newest figure and the one marked read first.
// - The board's own ink, the arrows between figures, is no figure: it never moves the view (host.js).

/** The least height, in CSS px on screen, of the smallest words a show leaves: the engine's smallest text (14 px) at a zoom of 0.71. */
export const READABLE = 10;
/** Room kept between the free area and the chrome round it, in CSS px on screen. */
export const MARGIN = 8;
/** Room a moved view leaves round what it shows, when there is that much to spare, in CSS px on screen. */
export const COMFORT = 24;
/**
 * Between one figure's laid box and the next, side by side, in scene px. A laid box keeps a 56 px mark band round the
 * figure, so ink stands 136 px apart. At the least floor (0.5, for words no smaller than 20 px) it is 12 px on screen,
 * more than MARGIN, so a neighbour can always be pushed wholly out of view.
 */
export const GAP = 24;
/** Excalidraw's least zoom: the floor for a figure with no words. */
const LEAST_ZOOM = 0.1;
const EPS = 1e-6;
/** How far past an edge, in CSS px on screen, still counts as on it. */
const TOUCH = 0.01;

/**
 * The free area of the view, [left, top, right, bottom] in CSS px of the canvas.
 * @param {{width: number, height: number}} view
 * @param {{top?: number[][], bottom?: number[][], inset?: number, right?: number}} chrome the rects ([left, top, right,
 *   bottom]) of what covers the canvas's top (tool bar, menu button) and bottom (zoom and undo buttons), the app's inset at
 *   the bottom, and the notes column's width at the right
 */
export function freeArea(view, { top = [], bottom = [], inset = 0, right = 0 } = {}) {
  const upper = Math.max(0, ...top.map((r) => r[3])) + MARGIN;
  const lower = Math.min(view.height - inset, ...bottom.map((r) => r[1])) - MARGIN;
  // A pane so short that the chrome meets: the space between the bars, however thin. A lesson's notes column takes the
  // board's right edge (notes.js): the free area ends at it.
  return [MARGIN, upper, Math.max(view.width - right - MARGIN, MARGIN + 1), Math.max(lower, upper + 1)];
}

/**
 * The free rectangles of the view: the board's controls are boxes, not bands. First the
 * band between the bars (freeArea), then each largest rectangle of the board that no control box covers, MARGIN clear of
 * every box and of the board's edges (the app's inset off the bottom), largest first. Before the chrome is laid out, the
 * band alone.
 * @param {{width: number, height: number}} view
 * @param {{top?: number[][], bottom?: number[][], inset?: number}} chrome as freeArea takes it
 * @returns {number[][]}
 */
export function freeAreas(view, chrome = {}) {
  const band = freeArea(view, chrome);
  const { top = [], bottom = [], inset = 0, right = 0 } = chrome;
  const boxes = [...top, ...bottom];
  if (boxes.length === 0 || boxes.some((b) => b[2] - b[0] <= 0 || b[3] - b[1] <= 0)) return [band];
  const bounds = [MARGIN, MARGIN, view.width - right - MARGIN, view.height - inset - MARGIN];
  const kept = boxes.map((b) => [b[0] - MARGIN, b[1] - MARGIN, b[2] + MARGIN, b[3] + MARGIN]);
  const edges = (k) => [...new Set([bounds[k], bounds[k + 2], ...kept.flatMap((b) => [b[k], b[k + 2]])])]
    .filter((v) => v >= bounds[k] && v <= bounds[k + 2]).sort((a, b) => a - b);
  const xs = edges(0);
  const ys = edges(1);
  const clear = (r) => !kept.some((b) => b[0] < r[2] && r[0] < b[2] && b[1] < r[3] && r[1] < b[3]);
  const rects = [];
  for (let a = 0; a < xs.length; a++) for (let b = a + 1; b < xs.length; b++) {
    for (let c = 0; c < ys.length; c++) for (let d = c + 1; d < ys.length; d++) {
      const r = [xs[a], ys[c], xs[b], ys[d]];
      if (clear(r)) rects.push(r);
    }
  }
  const within = (r, s) => r[0] >= s[0] && r[1] >= s[1] && r[2] <= s[2] && r[3] <= s[3];
  const largest = rects.filter((r) => !rects.some((s) => s !== r && within(r, s) && (s[2] - s[0]) * (s[3] - s[1]) > (r[2] - r[0]) * (r[3] - r[1])));
  const others = largest.filter((r) => !within(r, band)).sort((r, s) => width(s) * height(s) - width(r) * height(r) || r[0] - s[0] || r[1] - s[1]);
  return [band, ...others];
}

const width = (b) => b[2] - b[0];
const height = (b) => b[3] - b[1];
const union = (boxes) =>
  boxes.reduce((a, b) => [Math.min(a[0], b[0]), Math.min(a[1], b[1]), Math.max(a[2], b[2]), Math.max(a[3], b[3])]);
const clamp = (v, lo, hi) => Math.min(Math.max(v, lo), hi);

/**
 * Where the view goes after a cue: null to leave it, else its zoom and scroll (Excalidraw's: a scene point p is on screen
 * at (p + scroll) × zoom).
 *
 * @param {object} args
 * @param {{width: number, height: number, zoom: number, scrollX: number, scrollY: number}} args.view
 * @param {number[]} args.free the free area, as freeArea gives it
 * @param {number[][]} [args.frees] every free rectangle, as freeAreas gives them: what doesn't fit the band whole goes
 *   whole into the first of these it fits
 * @param {number[]} args.whole the figure's box in scene coordinates, [x0, y0, x1, y1], marks included
 * @param {number[]} [args.part] what the cue drew or pointed at; the whole figure when omitted
 * @param {number[][]} [args.context] what goes with the part, most needed first (the name of the box round it, that box,
 *   the names of the boxes round that, the figure's title); as many are kept as fit, from the first
 * @param {number[][]} [args.others] the other figures' boxes
 * @param {number[]} [args.floors] the least zoom each other figure's words read at, in the order of others: a run of figures
 *   is framed only where every one reads
 * @param {number} [args.readable] the least height of the smallest words on screen, READABLE unless the figure allows less
 * @param {number|null} [args.smallest] the font size of the figure's smallest words, or null when it has none
 * @param {boolean} [args.fresh] the figure was just put up: one too big shows its top at the floor
 * @param {boolean} [args.top] a run's step: on a figure too big to show whole, the part is held as near the figure's top as
 *   the free area allows, rather than where the view moves least
 * @param {number[][]} [args.words] every figure's words, as scene boxes: none is left under a control when a view can help it
 * @param {number[][]} [args.controls] what the page draws over the canvas, as screen rects: the tool bar, the menu button,
 *   the zoom and undo buttons
 * @param {number[][][]} [args.notes] [note box, its figure's box] for each other figure's note: a note stays out of view
 *   when its figure is, so it never reads as the shown figure's
 * @returns {{zoom: number, scrollX: number, scrollY: number, cuts: number, under: number} | null} null to leave the view;
 *   cuts is how many other figures the view leaves cut, under how many words sit under a control
 */
export function planShow(args) {
  // The band first. What must be in view, too tall or too wide for it at the readable zoom, goes whole into the first
  // larger free rectangle it fits; only when none holds it does the band's rule (the cue's part, the top first) apply.
  const { free, frees = [], whole, smallest = null, fresh = false, readable = READABLE } = args;
  const floor = smallest ? Math.min(1, readable / smallest) : LEAST_ZOOM;
  const fits = (f) => width(whole) * floor <= width(f) + EPS && height(whole) * floor <= height(f) + EPS;
  if (!fits(free)) {
    const room = frees.find((f) => f !== free && fits(f));
    if (room) return planIn({ ...args, free: room });
  } else if (fresh) {
    // A figure just put up goes where it reads largest: the band, unless a free rectangle beside the controls frames it
    // at a larger zoom (a tall figure beside the zoom buttons), so it is never framed smaller than the board allows.
    const larger = frees.filter((f) => f !== free && fits(f)).find((f) => readingZoom(whole, f, floor) > readingZoom(whole, free, floor) + 0.02);
    if (larger) return planIn({ ...args, free: larger });
  }
  return planIn(args);
}

/** The zoom a figure is framed at, fresh, in a free rectangle: as large as fits with room round it, up to 1 (planIn). */
function readingZoom(whole, f, floor) {
  const roomy = Math.min(1, (width(f) - 2 * COMFORT) / Math.max(width(whole), 1), (height(f) - 2 * COMFORT) / Math.max(height(whole), 1));
  if (roomy >= floor) return Math.floor(roomy * 100) / 100;
  // No room round it at the floor: as large as fits whole, without that room.
  const tight = Math.floor(Math.min(1, width(f) / Math.max(width(whole), 1), height(f) / Math.max(height(whole), 1)) * 100) / 100;
  return Math.max(floor, tight);
}

function planIn({ view, free, whole, part = whole, context = [], others = [], floors = [], smallest = null, fresh = false, top = false, words = [], controls = [], notes = [], readable = READABLE }) {
  const fw = width(free);
  const fh = height(free);
  const z0 = view.zoom;
  const floor = smallest ? Math.min(1, readable / smallest) : LEAST_ZOOM;
  const fitsAt = (box, z) => width(box) * z <= fw + EPS && height(box) * z <= fh + EPS;

  let zoom;
  let must;
  if (fitsAt(whole, floor)) {
    must = whole;
    // A figure just put up is framed afresh, as large as it reads up to 1; one already up keeps the zoom it is read at.
    if (!fresh && z0 >= floor - EPS && fitsAt(whole, z0)) zoom = z0;
    else {
      // As large as fits with room round it, up to 1, rounded down to a hundredth; with no room round it at the floor, as
      // large as fits whole, so a big figure's words are not left at the floor when more fits; never under the floor.
      zoom = readingZoom(whole, free, floor);
      if (!fitsAt(whole, zoom)) zoom = floor;
    }
  } else {
    zoom = !fresh && z0 >= floor - EPS && z0 <= 1 + EPS ? z0 : floor;
    const tries = [];
    for (let n = context.length; n >= 0; n--) tries.push(union([part, ...context.slice(0, n)]));
    // Failing all, the part's top left, three quarters of the free area, so the view can still move to keep words
    // clear of the controls.
    must = tries.find((box) => fitsAt(box, zoom))
      ?? [part[0], part[1], Math.min(part[2], part[0] + (0.75 * fw) / zoom), Math.min(part[3], part[1] + (0.75 * fh) / zoom)];
    // Cut only the way it is too big: a figure too tall but narrow enough stays whole across, and one too wide but low
    // enough stays whole up and down, so no view slides it half out sideways to clear a control.
    if (width(whole) * zoom <= fw + EPS) must = [whole[0], must[1], whole[2], must[3]];
    if (height(whole) * zoom <= fh + EPS) must = [must[0], whole[1], must[2], whole[3]];
  }

  const now = [-view.scrollX, -view.scrollY];
  const middle = [(free[0] + free[2]) / 2, (free[1] + free[3]) / 2];

  /** The view at `z` that holds `hold` in the free area, cuts fewest other figures, then moves least. */
  function solve(z, hold) {
    // The view's origin o (the scene point at the canvas's top left, -scroll) holds `hold` in the free area for o in [lo, hi].
    const lo = [hold[2] - free[2] / z, hold[3] - free[3] / z];
    const hi = [hold[0] - free[0] / z, hold[1] - free[1] / z];
    for (const k of [0, 1]) if (lo[k] > hi[k]) lo[k] = hi[k] = (lo[k] + hi[k]) / 2;
    const cut = (box, o) => {
      const s = [(box[0] - o[0]) * z, (box[1] - o[1]) * z, (box[2] - o[0]) * z, (box[3] - o[1]) * z];
      const seen = s[0] < view.width - TOUCH && s[2] > TOUCH && s[1] < view.height - TOUCH && s[3] > TOUCH;
      const held = s[0] >= free[0] - TOUCH && s[1] >= free[1] - TOUCH && s[2] <= free[2] + TOUCH && s[3] <= free[3] + TOUCH;
      return seen && !held;
    };
    const cuts = (o) => others.reduce((n, box) => n + (cut(box, o) ? 1 : 0), 0);
    // Words a control covers: a figure too big for the free area is cut by its edges, and what is past them must not be
    // words under the tool bar, the menu button, the zoom buttons or the dock.
    const under = (o) => {
      let n = 0;
      for (const w of words) {
        const s = [(w[0] - o[0]) * z, (w[1] - o[1]) * z, (w[2] - o[0]) * z, (w[3] - o[1]) * z];
        if (controls.some((c) => s[0] < c[2] - TOUCH && s[2] > c[0] + TOUCH && s[1] < c[3] - TOUCH && s[3] > c[1] + TOUCH)) n += 1;
      }
      return n;
    };
    // Notes in view whose figure is out of it: they would read as the shown figure's.
    const seenAt = (box, o) => (box[0] - o[0]) * z < view.width - TOUCH && (box[2] - o[0]) * z > TOUCH && (box[1] - o[1]) * z < view.height - TOUCH && (box[3] - o[1]) * z > TOUCH;
    const strays = (o) => notes.reduce((n, [note, owner]) => n + (seenAt(note, o) && !(owner && seenAt(owner, o)) ? 1 : 0), 0);
    const near = (k) => now[k] >= lo[k] - 0.5 / z && now[k] <= hi[k] + 0.5 / z;
    // A run's step leaves the view only where it already stands as near the figure's top as the part allows.
    const atTop = !(top && hold !== whole) || Math.abs(now[1] - clamp(whole[1] - free[1] / z, lo[1], hi[1])) * z <= 0.5;
    if (Math.abs(z - z0) < EPS && near(0) && near(1) && atTop && cuts(now) === 0 && strays(now) === 0 && under(now) === 0) return { z, o: now, cuts: 0, under: 0, keep: true };
    // On whole pixels of the screen: a view half a pixel off draws every line and word twice on a 1x screen.
    // Both whole pixels round a place, those that still hold `hold`, else the nearest.
    const snaps = (v, k) => {
      const s = v * z;
      const ok = [Math.floor(s), Math.ceil(s)].filter((p, i, all) => all.indexOf(p) === i && p / z >= lo[k] - EPS && p / z <= hi[k] + EPS);
      return (ok.length ? ok : [Math.round(s)]).map((p) => p / z);
    };
    // Where it would go moving least: the free area's middle stays on the same scene point, then the least move that
    // holds `hold` with room round it (a fresh figure too big for the view: its top at the free area's top, and its
    // left at the free area's left when it is wider than the view).
    const kept = [now[0] + middle[0] / z0 - middle[0] / z, now[1] + middle[1] / z0 - middle[1] / z];
    const prefer = [0, 1].map((k) => {
      if (fresh && hold !== whole && (k === 1 || width(hold) * z >= fw - EPS)) return hi[k];
      // A run's step: the figure's top at the free area's top, or as near it as holding the part allows.
      if (top && hold !== whole && k === 1) return clamp(whole[1] - free[1] / z, lo[k], hi[k]);
      const room = Math.min(COMFORT, ((hi[k] - lo[k]) * z) / 2) / z;
      return clamp(kept[k], lo[k] + room, hi[k] - room);
    });
    // Each other figure is wholly in or wholly out: try the origins that put one of its edges at an edge of the free
    // area or just past the view.
    const tries = [[prefer[0], lo[0], hi[0]], [prefer[1], lo[1], hi[1]]];
    const span = [view.width / z, view.height / z];
    for (const box of others) {
      for (const k of [0, 1]) tries[k].push(box[k + 2] - free[k + 2] / z, box[k] - free[k] / z, box[k + 2] + 1 / z, box[k] - span[k] - 1 / z);
    }
    // Words under a control where the view would go: the places that put each just clear of that control's edge, so the
    // least move that clears them is tried, not only the far end of the range.
    for (const k of [0, 1]) {
      const j = 1 - k;
      for (const w of words) {
        const a = (w[j] - prefer[j]) * z;
        const b = (w[j + 2] - prefer[j]) * z;
        for (const c of controls) {
          if (b <= c[j] || a >= c[j + 2]) continue;
          tries[k].push(w[k + 2] - (c[k] - 1) / z, w[k] - (c[k + 2] + 1) / z);
        }
      }
    }
    let best = null;
    // Fewest figures cut, then fewest notes in view without their figure, then fewest words under a control, then the
    // least move.
    const consider = (o) => {
      const n = cuts(o);
      if (best && n > best.cuts) return;
      const st = strays(o);
      if (best && n === best.cuts && st > best.strays) return;
      const u = under(o);
      const moved = (Math.abs(o[0] - prefer[0]) + Math.abs(o[1] - prefer[1])) * z;
      const better = !best || n < best.cuts || st < best.strays || u < best.under || (u === best.under && moved < best.moved - EPS);
      if (better) best = { z, o, cuts: n, strays: st, under: u, moved };
    };
    const xs = [...new Set(tries[0].flatMap((x) => snaps(clamp(x, lo[0], hi[0]), 0)))];
    const ys = [...new Set(tries[1].flatMap((y) => snaps(clamp(y, lo[1], hi[1]), 1)))];
    for (const x of xs) for (const y of ys) consider([x, y]);
    // Words still under a control: along each way in turn, the places that put a word just clear of a control's edge.
    for (let pass = 0; pass < 2 && best.under > 0; pass++) {
      for (const k of [1, 0]) {
        const j = 1 - k;
        const places = new Set();
        for (const w of words) {
          const a = (w[j] - best.o[j]) * z;
          const b = (w[j + 2] - best.o[j]) * z;
          for (const c of controls) {
            if (b <= c[j] || a >= c[j + 2]) continue;
            places.add(w[k + 2] - (c[k] - 1) / z);
            places.add(w[k] - (c[k + 2] + 1) / z);
          }
        }
        for (const v of places) {
          if (v < lo[k] - EPS || v > hi[k] + EPS) continue;
          for (const p of snaps(v, k)) consider(k === 0 ? [p, best.o[1]] : [best.o[0], p]);
        }
      }
    }
    return best;
  }

  let best = solve(zoom, must);
  if (best.cuts > 0 && must === whole) {
    // No view at this zoom leaves every neighbour whole or out. Frame a run of figures side by side, this one among
    // them, at the zoom that just holds the run, so the view's edges fall in the gaps round it; but never smaller than the
    // zoom this figure reads at. The figure the cue is about reads first: an older one is left cut by the view's edge
    // before this one is shrunk, which framed two figures at 63% and the newest one's words at 10 px in the simulated lessons.
    // Every figure of the run must read too: a run is never framed below the zoom its smallest words need.
    const row = [[whole, zoom], ...others.map((box, k) => [box, floors[k] ?? 0])].sort((a, b) => a[0][0] - b[0][0]);
    const at = row.findIndex(([box]) => box === whole);
    for (let i = 0; i <= at; i++) {
      for (let j = at; j < row.length; j++) {
        const run = union(row.slice(i, j + 1).map(([box]) => box));
        const z = Math.min(1, fw / Math.max(width(run), 1), fh / Math.max(height(run), 1));
        if (z < Math.max(...row.slice(i, j + 1).map(([, f]) => f)) - EPS) continue;
        const tried = solve(z, run);
        if (tried.cuts < best.cuts || (tried.cuts === best.cuts && Math.abs(tried.z - zoom) < Math.abs(best.z - zoom) - EPS)) best = tried;
      }
    }
  }
  if (best.keep) return null;
  return { zoom: best.z, scrollX: -best.o[0], scrollY: -best.o[1], cuts: best.cuts, under: best.under };
}

/**
 * Where the next figure goes: beside the last one placed, tops level, GAP to its right, and further right past anything
 * in the way. Null when there is no figure to go beside (the caller places it by its older rule).
 * @param {{width: number, height: number}} size
 * @param {{x: number, y: number, width: number, height: number} | null} last the last figure placed that is still drawn
 * @param {{x: number, y: number, width: number, height: number}[]} obstacles everything else drawn or held
 */
export function placeNext(size, last, obstacles) {
  if (!last) return null;
  const w = Math.max(size.width ?? 0, 1);
  const h = Math.max(size.height ?? 0, 1);
  const at = { x: last.x + last.width + GAP, y: last.y };
  const half = GAP / 2;
  for (let tries = 0; tries <= obstacles.length; tries++) {
    const hit = obstacles
      .filter((o) => at.x - half < o.x + o.width && o.x < at.x + w + half && at.y - half < o.y + o.height && o.y < at.y + h + half)
      .reduce((far, o) => Math.max(far, o.x + o.width), -Infinity);
    if (hit === -Infinity) break;
    at.x = hit + GAP;
  }
  return { x: Math.round(at.x), y: Math.round(at.y) };
}

/** Between a first figure and what is already drawn, in scene px. */
export const FIRST_GAP = 48;

/**
 * Where a figure goes when there is none to go beside (`placeNext` is null): in free space below or beside everything on the
 * board, never on top of it. Below when what's there is wide, beside when it is tall, so the board stays about the viewport's
 * shape; an empty board puts it near the top left of the view.
 * @param {{width: number, height: number}} size
 * @param {{x: number, y: number, width: number, height: number}[]} obstacles what is drawn now
 * @param {{view?: {x: number, y: number, width: number, height: number}}} [options] the visible part of the scene
 */
export function placeFirst(size, obstacles, { view } = {}) {
  if (obstacles.length === 0) {
    if (!view) return { x: 0, y: 0 };
    return { x: Math.round(view.x + Math.min(80, view.width / 8)), y: Math.round(view.y + Math.min(80, view.height / 8)) };
  }
  const x = Math.min(...obstacles.map((r) => r.x));
  const y = Math.min(...obstacles.map((r) => r.y));
  const w = Math.max(...obstacles.map((r) => r.x + r.width)) - x;
  const h = Math.max(...obstacles.map((r) => r.y + r.height)) - y;
  const aspect = view && view.height > 0 ? view.width / view.height : 1.5;
  const tall = h * aspect > w + size.width;
  return tall ? { x: Math.round(x + w + FIRST_GAP), y: Math.round(y) } : { x: Math.round(x), y: Math.round(y + h + FIRST_GAP) };
}

/** Between a note's ink and its figure's, in scene px: one small gap whichever side the note stands. */
export const NOTE_GAP = 16;

/**
 * Where a note goes: against the figure it belongs to, NOTE_GAP from that figure's nearest ink on the side it takes. Tried
 * right of the ink, tops level; under it, left edges level; left of it; over it. Each side's place is as near as the ink on
 * that side lets it, so a note stands by the class or the cell next to it, not by the figure's far edge. Of the free places,
 * the one that frames the two together at the larger zoom in a view of this shape (width over height) wins, the first on a
 * tie; with none free, the place under the figure, further down past anything in the way.
 * @param {{width: number, height: number}} size the note's laid box
 * @param {number[]} inner the note's ink in its laid box, [x, y, width, height]
 * @param {{x: number, y: number, width: number, height: number}[]} ink the boxes of the ink of the figure it belongs to
 * @param {{x: number, y: number, width: number, height: number}[]} obstacles everything else drawn or held
 * @returns {{x: number, y: number}} where the note's laid box goes
 */
export function placeAgainst(size, inner, ink, obstacles, aspect = 2) {
  const [ix, iy] = inner;
  const iw = Math.max(inner[2] ?? size.width ?? 0, 1);
  const ih = Math.max(inner[3] ?? size.height ?? 0, 1);
  const own = ink.length ? ink : [{ x: 0, y: 0, width: 0, height: 0 }];
  const x0 = Math.min(...own.map((b) => b.x));
  const y0 = Math.min(...own.map((b) => b.y));
  const x1 = Math.max(...own.map((b) => b.x + b.width));
  const y1 = Math.max(...own.map((b) => b.y + b.height));
  const G = NOTE_GAP;
  // The ink a note at [top, bottom) or [left, right) would stand beside, a gap round it.
  const across = (lo, hi) => own.filter((b) => b.y < hi + G && b.y + b.height > lo - G);
  const along = (lo, hi) => own.filter((b) => b.x < hi + G && b.x + b.width > lo - G);
  const places = [
    [Math.max(...across(y0, y0 + ih).map((b) => b.x + b.width)) + G, y0],
    [x0, Math.max(...along(x0, x0 + iw).map((b) => b.y + b.height)) + G],
    [Math.min(...across(y0, y0 + ih).map((b) => b.x)) - G - iw, y0],
    [x0, Math.min(...along(x0, x0 + iw).map((b) => b.y)) - G - ih],
  ];
  const half = G / 2;
  const hits = (x, y, list) => list.some((o) => x - half < o.x + o.width && o.x < x + iw + half && y - half < o.y + o.height && o.y < y + ih + half);
  const zoomFor = (x, y) => Math.min(aspect / (Math.max(x1, x + iw) - Math.min(x0, x)), 1 / (Math.max(y1, y + ih) - Math.min(y0, y)));
  let best = null;
  for (const [x, y] of places) {
    if (!Number.isFinite(x) || !Number.isFinite(y) || hits(x, y, obstacles)) continue;
    const zoom = zoomFor(x, y);
    if (!best || zoom > best.zoom + 1e-9) best = { x, y, zoom };
  }
  if (!best) {
    // Every side taken: under the figure, further down past anything in the way.
    best = { x: x0, y: y1 + G };
    for (let tries = 0; tries <= obstacles.length; tries++) {
      const hit = obstacles
        .filter((o) => best.x - half < o.x + o.width && o.x < best.x + iw + half && best.y - half < o.y + o.height && o.y < best.y + ih + half)
        .reduce((far, o) => Math.max(far, o.y + o.height), -Infinity);
      if (hit === -Infinity) break;
      best.y = hit + G;
    }
  }
  return { x: Math.round(best.x - ix), y: Math.round(best.y - iy) };
}
