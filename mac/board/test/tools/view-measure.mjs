// What the board's view showed after a cue, from the page's own numbers: the view's zoom and scroll, where the tool bar
// and the zoom buttons sit, and the engine's ink. Used by the board replay (board-replay.mjs) to count, per cue:
//
//   toolbar      ink of a figure that fits the free area is under the tool bar (or the menu button beside it)
//   zoom         ink of a figure that fits the free area is under the zoom and undo buttons
//   edge         a figure is cut by an edge of the view along a way it fits the free area: part of its ink in, part out
//                (one too tall but narrow enough is cut at its left or right side)
//   olderCut     a figure other than the cue's is partly in view but not wholly in the free area
//   newestCut    the cue's figure (the one in focus, or the one pointed at) is not wholly in the free area, though it
//                fits there at a readable zoom
//   cuedOut      what the cue drew or pointed at is not wholly in the free area
//   namesOut     what goes with the cue's part is out of the free area though the two would fit there together: the
//                words of a box round it, the innermost such box whole (a pointed class), or the figure's title
//   zoomLow      the cue put its figure up afresh (every element of it new) and left the zoom below the largest, up to 1,
//                at which it fits the free area with 24 px round it: an older figure's zoom kept for a figure that reads
//                larger
//   wordsUnder   how many of the engine's words, of any figure, too big or not, sit under a control: the tool bar, the
//                menu button, the zoom and undo buttons
//   subpixel     the view is off whole pixels of the screen, which draws lines and words twice on a 1x screen
//   laserOut     the laser came to rest outside its targets, or less than LASER_IN px inside every one
//   smallest     the smallest words of the engine's ink on screen, in CSS px (null when none is in view)
//
// The free area is the board less the tool bar, the menu button, the zoom and undo buttons and the app's dock: boxes, not
// bands (src/view.js freeAreas). A figure fits when it fits the band between the bars or a larger free rectangle beside
// the controls; namesOut and zoomLow still measure against the band. The cue's part is what the call drew or
// changed (new or changed elements), or the laser's targets when it only pointed. "Fits" is at the zoom that keeps the
// figure's smallest words 10 px high; a figure too big for that is cut by some edge whatever the view does, so for it
// only the cue's part and names count.

import { freeAreas } from "../../src/view.js";

/** Words under this height on screen (CSS px) are below the show's readable floor (src/view.js READABLE). */
export const READABLE_PX = 10;
/** How far inside its target, in scene px, the laser comes to rest at the least. */
export const LASER_IN = 2;

/**
 * Evaluated in the board page after a call has settled: the raw numbers measure() reads. Works on any bundle with
 * window.opengrindTest; `pointed` (every laser target of the last point) is read when the bundle reports it.
 */
export const PROBE = `(() => {
  const test = window.opengrindTest;
  const state = test.state();
  const rects = (selector) => [...document.querySelectorAll(selector)]
    .map((el) => el.getBoundingClientRect())
    .filter((r) => r.width > 0 && r.height > 0)
    .map((r) => [r.left, r.top, r.right, r.bottom]);
  const elements = JSON.parse(window.opengrind.getScene()).elements
    .filter((el) => !el.isDeleted && el.customData && el.customData.engine)
    .map((el) => ({ id: el.id, version: el.version, figure: el.customData.engine.figure, part: el.customData.engine.part ?? null,
      type: el.type, x: el.x, y: el.y, width: el.width, height: el.height, points: el.points ?? null,
      fontSize: el.type === "text" ? el.fontSize : null }));
  const laser = test.host && test.host.lastLaser ? test.host.lastLaser() : null;
  const inset = parseFloat(getComputedStyle(document.documentElement).getPropertyValue("--opengrind-bottom-inset")) || 0;
  return {
    view: state.view,
    top: [...rects(".App-toolbar"), ...rects(".main-menu-trigger")],
    bottom: rects(".layer-ui__wrapper__footer-left"),
    notes: rects(".og-notes"),
    inset,
    elements,
    laser,
    pointed: state.pointed ?? null,
  };
})()`;

/** An element's box in scene coordinates, [x0, y0, x1, y1]; a line's from its points. */
export function boxOf(el) {
  if (Array.isArray(el.points) && el.points.length > 0) {
    const xs = el.points.map((p) => p[0]);
    const ys = el.points.map((p) => p[1]);
    return [el.x + Math.min(...xs), el.y + Math.min(...ys), el.x + Math.max(...xs), el.y + Math.max(...ys)];
  }
  return [el.x, el.y, el.x + (el.width ?? 0), el.y + (el.height ?? 0)];
}

const union = (boxes) =>
  boxes.length === 0 ? null : boxes.reduce((a, b) => [Math.min(a[0], b[0]), Math.min(a[1], b[1]), Math.max(a[2], b[2]), Math.max(a[3], b[3])]);

/** Rounding slack, in screen px. */
const SLACK = 0.5;
const overlaps = (a, b) => a[0] < b[2] - SLACK && b[0] < a[2] - SLACK && a[1] < b[3] - SLACK && b[1] < a[3] - SLACK;
const inside = (a, b) => a[0] >= b[0] - SLACK && a[1] >= b[1] - SLACK && a[2] <= b[2] + SLACK && a[3] <= b[3] + SLACK;

/**
 * One cue's measure.
 * @param {object} probe what PROBE answered after the call
 * @param {{focus?: string|null, before?: object|null, points?: boolean}} cue the figure in focus after the call (the
 *   page's report), the probe before the call, and whether the call pointed
 */
export function measure(probe, { focus = null, before = null, points = false } = {}) {
  const { view } = probe;
  const zoom = view.zoom;
  const toScreen = (b) => [(b[0] + view.scrollX) * zoom, (b[1] + view.scrollY) * zoom, (b[2] + view.scrollX) * zoom, (b[3] + view.scrollY) * zoom];
  const topEdge = Math.max(0, ...probe.top.map((r) => r[3]));
  const bottomEdge = Math.min(view.height - (probe.inset ?? 0), ...probe.bottom.map((r) => r[1]));
  // A lesson's notes column takes the board's right edge (src/notes.js): the free area ends at it.
  const right = probe.notes?.length ? Math.max(0, view.width - probe.notes[0][0]) : 0;
  // What stands under the opaque column is out of view.
  const screen = [0, 0, view.width - right, view.height];
  const free = [0, topEdge, view.width - right, bottomEdge];
  const chrome = { top: probe.top, bottom: probe.bottom };
  // The controls are boxes (src/view.js freeAreas): a box is in the free area when it is on the board below the dock's
  // inset and under no control; a figure fits when it fits the band or one of the larger free rectangles beside them.
  const frees = freeAreas(view, { top: probe.top, bottom: probe.bottom, inset: probe.inset ?? 0, right });
  const board = [0, 0, view.width - right, view.height - (probe.inset ?? 0)];
  const boxes = [...probe.top, ...probe.bottom];
  const inFree = (b) => inside(b, board) && !boxes.some((r) => overlaps(b, r));

  const els = probe.elements.map((el) => ({ ...el, box: toScreen(boxOf(el)) }));
  const shown = els.filter((el) => overlaps(el.box, screen));
  const figures = new Map();
  for (const el of els) {
    if (!figures.has(el.figure)) figures.set(el.figure, []);
    figures.get(el.figure).push(el);
  }
  // Whether a figure fits in the free area at the zoom that keeps its smallest words readable. One that doesn't is cut
  // by some edge whatever the view does; what counts for it is its cue's part and names (below).
  const fits = new Map();
  const fitsAcross = new Map();
  const fitsDown = new Map();
  for (const [id, list] of figures) {
    const sizes = list.filter((el) => el.fontSize).map((el) => el.fontSize);
    const floor = sizes.length ? Math.min(1, READABLE_PX / Math.min(...sizes)) : 0.1;
    const scene = union(list.map((el) => boxOf(el)));
    const w = (scene[2] - scene[0]) * floor;
    const h = (scene[3] - scene[1]) * floor;
    const whole = frees.some((f) => w <= f[2] - f[0] && h <= f[3] - f[1]);
    fitsAcross.set(id, w <= free[2] - free[0] || whole);
    fitsDown.set(id, h <= free[3] - free[1] || whole);
    fits.set(id, (w <= free[2] - free[0] && h <= free[3] - free[1]) || whole);
  }
  const under = (rects) => shown.some((el) => fits.get(el.figure) && rects.some((r) => overlaps(el.box, r)));

  // The cue's part: the laser's targets when it pointed, else what it drew or changed.
  let cued = [];
  if (points && probe.pointed?.length) cued = probe.pointed.map((r) => toScreen([r.x, r.y, r.x + r.width, r.y + r.height]));
  else if (points && probe.laser) cued = [toScreen([probe.laser[0] - 12, probe.laser[1] - 12, probe.laser[0] + 12, probe.laser[1] + 12])];
  else {
    const was = new Map((before?.elements ?? []).map((el) => [el.id, el]));
    cued = els.filter((el) => {
      const old = was.get(el.id);
      return !old || old.version !== el.version || old.x !== el.x || old.y !== el.y;
    }).map((el) => el.box);
  }
  const cuedOut = cued.length > 0 && !cued.every((b) => inFree(b));
  const part = cued.length > 0 ? union(cued) : null;
  // The cue's figure: the one in focus, or for a point the one under the laser, which need not be.
  const centre = part && [(part[0] + part[2]) / 2, (part[1] + part[3]) / 2];
  const pointedAt = part && points ? els.find((el) => el.box[0] <= centre[0] && centre[0] <= el.box[2] && el.box[1] <= centre[1] && centre[1] <= el.box[3])?.figure : null;
  const cueFigure = pointedAt ?? focus;

  let edge = false;
  let olderCut = false;
  let newestCut = false;
  for (const [id, list] of figures) {
    const box = union(list.map((el) => el.box));
    const anyIn = list.some((el) => overlaps(el.box, screen));
    const cutAcross = box[0] < screen[0] - SLACK || box[2] > screen[2] + SLACK;
    const cutDown = box[1] < screen[1] - SLACK || box[3] > screen[3] + SLACK;
    if (anyIn && ((fitsAcross.get(id) && cutAcross) || (fitsDown.get(id) && cutDown))) edge = true;
    if (id !== cueFigure && anyIn && !inFree(box)) olderCut = true;
    if (id === cueFigure && fits.get(id) && !inFree(box)) newestCut = true;
  }

  // What goes with the cue's part: the words of each outlined part of the cue's figure round it, the innermost such
  // part's box, and the figure's title, each counted only when it and the cue's part would fit in the free area
  // together at this zoom.
  let namesOut = false;
  if (part && cueFigure !== null && figures.has(cueFigure)) {
    const byPart = new Map();
    for (const el of figures.get(cueFigure)) byPart.set(el.part, [...(byPart.get(el.part) ?? []), el]);
    const names = [];
    let innermost = null;
    for (const [key, list] of byPart) {
      const outline = list.find((el) => OUTLINES.has(el.type));
      const texts = list.filter((el) => el.type === "text");
      if (key === TITLE_PART && texts.length) names.push(union(texts.map((el) => el.box)));
      else if (outline && texts.length && inside(part, outline.box)) {
        names.push(union(texts.map((el) => el.box)));
        const area = (outline.box[2] - outline.box[0]) * (outline.box[3] - outline.box[1]);
        if (!innermost || area < innermost.area) innermost = { area, box: outline.box };
      }
    }
    if (innermost) names.push(innermost.box);
    const room = [free[2] - free[0], free[3] - free[1]];
    namesOut = names.some((name) => {
      const both = union([part, name]);
      return both[2] - both[0] <= room[0] && both[3] - both[1] <= room[1] && !inside(name, free);
    });
  }

  // A figure put up afresh framed at a zoom below the largest it fits at, up to 1 (src/view.js: COMFORT round it).
  let zoomLow = false;
  if (!points && cueFigure !== null && figures.has(cueFigure) && before) {
    const was = new Set((before.elements ?? []).map((el) => el.id));
    const list = figures.get(cueFigure);
    if (list.every((el) => !was.has(el.id))) {
      const scene = union(list.map((el) => boxOf(el)));
      // The show's own room: the free area less its 8 px margin each side, less 24 px round the figure each side.
      const room = 2 * 8 + 2 * 24;
      const best = Math.min(1, (free[2] - free[0] - room) / Math.max(scene[2] - scene[0], 1), (free[3] - free[1] - room) / Math.max(scene[3] - scene[1], 1));
      zoomLow = zoom < Math.floor(best * 100) / 100 - 0.011;
    }
  }

  const sizes = shown.filter((el) => el.fontSize).map((el) => el.fontSize * zoom);
  const smallest = sizes.length ? Math.round(Math.min(...sizes) * 100) / 100 : null;
  const controls = [...chrome.top, ...chrome.bottom];
  const wordsUnder = els.filter((el) => el.type === "text" && controls.some((r) => overlaps(el.box, r))).length;
  const off = (v) => Math.abs(v - Math.round(v)) > 0.01;
  const subpixel = off(view.scrollX * zoom) || off(view.scrollY * zoom);
  // Where the laser rests is where it was last; it should be well inside one of the boxes it pointed at.
  let laserOut = false;
  if (points && probe.laser && probe.pointed?.length) {
    const [x, y] = probe.laser;
    laserOut = !probe.pointed.some((r) => x >= r.x + LASER_IN && x <= r.x + r.width - LASER_IN && y >= r.y + LASER_IN && y <= r.y + r.height - LASER_IN);
  }
  return {
    zoom: Math.round(zoom * 1000) / 1000,
    toolbar: under(chrome.top),
    zoomButtons: under(chrome.bottom),
    edge,
    olderCut,
    newestCut,
    cuedOut,
    namesOut,
    zoomLow,
    wordsUnder,
    subpixel,
    laserOut,
    smallest,
  };
}

/** Element types that outline a part, and the part key of a figure's title (as the page reads them). */
const OUTLINES = new Set(["rectangle", "ellipse", "diamond"]);
const TITLE_PART = "/title";

/** The counts over a run's measured cues: how many cues show each fault, and the least words' height. */
export function summarize(measures) {
  const list = measures.filter(Boolean);
  const count = (key) => list.filter((m) => m[key]).length;
  const sizes = list.map((m) => m.smallest).filter((s) => s !== null);
  return {
    cues: list.length,
    toolbar: count("toolbar"),
    zoomButtons: count("zoomButtons"),
    edge: count("edge"),
    olderCut: count("olderCut"),
    newestCut: count("newestCut"),
    cuedOut: count("cuedOut"),
    namesOut: count("namesOut"),
    zoomLow: count("zoomLow"),
    wordsUnder: count("wordsUnder"),
    wordsUnderTotal: list.reduce((n, m) => n + (m.wordsUnder ?? 0), 0),
    subpixel: count("subpixel"),
    laserOut: count("laserOut"),
    smallText: list.filter((m) => m.smallest !== null && m.smallest < READABLE_PX - 0.05).length,
    smallest: sizes.length ? Math.min(...sizes) : null,
  };
}
