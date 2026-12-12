// What the engine asks of the page around it (package P6), and the page's host that answers it.
//
// The host keeps the engine's ink in the scene and nothing else: where each figure sits, which of
// its elements it wrote, and what each looked like. It reaches the page only through the `page`
// object board.jsx gives it, so it runs in node against a fake page.
//
// Rules it keeps:
// - A figure's unrevealed items are not in the scene; Laid holds their place, so nothing moves.
// - An element keeps its id while its part keeps its key (ink.js makes the id). An element that
//   is written again unchanged is left exactly as it is on the board, so a learner's move of one
//   element stands; one the learner erased stays erased until what it shows changes.
// - If the learner moves a figure, its origin follows: the shift most of its elements share.
//   place() of a figure already on the board answers that origin, so a caller turns a figure-local
//   box into the board coordinates laser() takes.
// - A figure placed and not yet written still holds its box, so the next one goes beside it.
// - A new figure goes beside the last one placed that is no note, tops level (view.js placeNext); with none on the board,
//   beside everything drawn. A figure written with a new Laid (made again) after another figure was written goes there too.
// - A note stands against the ink of the figure it belongs to (view.js placeAgainst), and moves to its next place when a
//   write of that figure puts ink where it stands.
// - Every write asks the page to show the figure, with what the write put in.
// - The engine removes only its own elements (customData.engine), and never enters undo:
//   page.commit writes with no history and tells the reporter the interviewer drew.

import { NOTE_GAP, placeAgainst, placeFirst, placeNext } from "../view.js";
import { animate } from "./animate.js";
import { setPlainPen } from "../ink.js";
import { INTERVIEWER, elementId, ink, itemIdentOf, itemIdents } from "./ink.js";

/**
 * place(figureId, width, height, {under, inner}) -> {x, y}  where a new figure goes on the board; against the figure it
 *                                                 belongs to, its ink at inner ([x, y, w, h] in its laid box)
 * write(figureId, laid, markItems, shown, {step})  ink a figure: shown is the set of item indices on view; step marks a
 *                                                 run's step, which the view shows from the scene's top (view.js)
 * remove(figureId)                                take a figure's engine ink away
 * laser(targets)                                  point at boxes [[x, y, w, h], ...] (or points [x, y]) in board coordinates
 * lastLaser() -> [x, y] | null                     where the laser last was
 * learnerTexts() -> [text]                         the words the learner typed on the board
 * alive(figureId) -> bool                          false once the learner removed all of its ink
 * rename(from, to)                                 a figure takes another id where it stands, ink and all
 * column(groups)                                  optional: a lesson's notes column, [{title, lines}] (figure.json engine.column)
 * inset(info)                                     optional: the map the page keeps in view, {figure, lit}, or null (engine.map)
 * room(name)                                      optional: the room a session opens in, or null when it closes (the page's pen and controls)
 */
export const HOST_METHODS = Object.freeze(["place", "write", "remove", "laser", "lastLaser", "learnerTexts", "alive", "rename"]);

/** A laser point is looped as a box this wide. */
const POINT_BOX = 24;
/** The board's own layer: the ink of no figure, the arrows between figures (board.js drawLinks). */
const BOARD = "@board";

/** The laser visits this many points at most in one call, as the old point does. */
const MOST_TARGETS = 16;

/** Whether an element is the engine's ink, and of which figure. */
export const engineFigure = (el) => (el?.customData?.opengrind === INTERVIEWER ? el.customData.engine?.figure ?? null : null);

/** An element's box, from its own fields: a line's from its points. */
export function boundsOf(el) {
  if (Array.isArray(el.points) && el.points.length > 0) {
    const xs = el.points.map((p) => p[0]);
    const ys = el.points.map((p) => p[1]);
    const minX = Math.min(...xs);
    const minY = Math.min(...ys);
    return { x: el.x + minX, y: el.y + minY, width: Math.max(...xs) - minX, height: Math.max(...ys) - minY };
  }
  return { x: el.x, y: el.y, width: el.width ?? 0, height: el.height ?? 0 };
}

/** What an element shows, apart from where it is: the part of its skeleton a move doesn't change. */
const lookOf = (skeleton) => {
  const { x: _x, y: _y, ...rest } = skeleton;
  return JSON.stringify(rest);
};

/** The shift most of `deltas` share, rounded to the pixel; [0, 0] when there are none. */
function sharedShift(deltas) {
  const counts = new Map();
  let best = [0, 0];
  let most = 0;
  for (const [dx, dy] of deltas) {
    const d = [Math.round(dx), Math.round(dy)];
    const key = d.join(",");
    const n = (counts.get(key) ?? 0) + 1;
    counts.set(key, n);
    if (n > most) {
      most = n;
      best = d;
    }
  }
  return best;
}

/**
 * The page's host.
 *
 * @param {object} page what board.jsx lends it:
 *   elements() -> the scene's elements, deleted ones included, as they will be once a reveal ends;
 *   convert(skeletons) -> Excalidraw elements with the skeletons' ids;
 *   commit(elements) -> writes the scene, out of undo, as the interviewer's;
 *   settle() -> puts a reveal still coming in in at once;
 *   reveal({order, timeline, moved}) -> fades in the ids in order, glides the moved;
 *   show(elements, figureId) -> brings the figure into view, with the elements a write just put in (view.js);
 *   view() -> the visible part of the scene {x, y, width, height}, or undefined;
 *   pointAt(rects) -> the laser on [{x, y, width, height}];
 *   lastLaser() -> {x, y} | null;
 *   reducedMotion() -> bool;
 *   move(element, {x, y}) -> the element moved (a new version of it).
 * @returns the host: HOST_METHODS, plus reset() (every figure's ink away) and originOf(figureId)
 */
export function createHost(page) {
  /** figure id → {origin: [x, y], size: [w, h], written: Map<element id, {sig, look, x, y}>} */
  const figures = new Map();

  /** The figure's origin now: where it was put, shifted as far as the learner moved its ink. */
  function follow(id, live) {
    const fig = figures.get(id);
    if (!fig) return null;
    const deltas = [];
    for (const el of live) {
      if (el.isDeleted || engineFigure(el) !== id) continue;
      const rec = fig.written.get(el.id);
      if (rec) deltas.push([el.x - rec.x, el.y - rec.y]);
    }
    const [dx, dy] = sharedShift(deltas);
    if (dx !== 0 || dy !== 0) {
      fig.origin = [fig.origin[0] + dx, fig.origin[1] + dy];
      for (const rec of fig.written.values()) {
        rec.x += dx;
        rec.y += dy;
      }
    }
    return fig.origin;
  }

  /** Whether a figure still holds its place: placed and not yet written, or with ink on the board. */
  function holds(id, fig, live) {
    return fig.written.size === 0 || live.some((el) => !el.isDeleted && engineFigure(el) === id);
  }

  /** What a new figure must not cover: the scene's elements, and the box every other figure holds; `but` is left out too. */
  function obstacles(except, but = null) {
    const live = page.elements();
    const held = [];
    for (const [id, fig] of figures) {
      if (id === except || id === but || !holds(id, fig, live)) continue;
      const [x, y] = follow(id, live);
      held.push({ x, y, width: fig.size[0], height: fig.size[1] });
    }
    return live
      .filter((el) => !el.isDeleted && engineFigure(el) !== except && (but === null || engineFigure(el) !== but))
      .map(boundsOf)
      .concat(held);
  }

  /** The boxes of a figure's ink on the board; its laid box while it has none. */
  function inkOf(id, live = page.elements()) {
    const boxes = live.filter((el) => !el.isDeleted && engineFigure(el) === id).map(boundsOf);
    if (boxes.length) return boxes;
    const fig = figures.get(id);
    if (!fig) return [];
    const [x, y] = follow(id, live);
    return [{ x, y, width: fig.size[0], height: fig.size[1] }];
  }

  /** The shape of the view, less the tool bar and the zoom buttons (about a fifth of its height): 900 × 640 reads as 2. */
  function aspectOf() {
    const view = page.view?.();
    return view?.width > 0 && view?.height > 0 ? view.width / (view.height * 0.7) : 2;
  }

  /** Counts places and writes, so the last of each is known. */
  let clock = 0;
  /** The figure a figure being placed belongs to, while it is placed. */
  const pending = new Map();
  /** The figure written last. */
  let lastWritten = null;

  /**
   * A new place for figure `id`: against the figure it belongs to (a note, view.js placeAgainst), else beside the last
   * figure placed that is no note (view.js placeNext), else beside everything drawn.
   */
  function newPlace(id, width, height, inner = null) {
    const live = page.elements();
    const under = figures.get(id)?.under ?? pending.get(id)?.under;
    const owner = under ? figures.get(under) : null;
    if (owner && holds(under, owner, live)) {
      const ink = inner ?? figures.get(id)?.inner ?? pending.get(id)?.inner ?? [0, 0, width, height];
      const own = inkOf(under, live);
      // Notes pile up (figure.json engine.notes): a later note of the figure stands against the last one placed that stands
      // by the figure (its ink within two gaps of the figure's or of such a note's), under it where that is free, so the
      // cards stay together in a column by the figure. Placed against the figure, a third card had gone under a tall
      // figure and was framed with its foot, the figure's top cut. A note left where its figure stood before the figure
      // was made again elsewhere is no longer by it.
      const near = (a, b) => a.x < b.x + b.width + 2 * NOTE_GAP && b.x < a.x + a.width + 2 * NOTE_GAP && a.y < b.y + b.height + 2 * NOTE_GAP && b.y < a.y + a.height + 2 * NOTE_GAP;
      const notes = [...figures].filter(([other, fig]) => other !== id && fig.under === under && holds(other, fig, live)).map(([other, fig]) => ({ fig, ink: inkOf(other, live) }));
      const by = [...own];
      const kept = [];
      for (let grew = true; grew; ) {
        grew = false;
        for (const note of notes) {
          if (kept.includes(note) || !note.ink.some((a) => by.some((b) => near(a, b)))) continue;
          kept.push(note);
          by.push(...note.ink);
          grew = true;
        }
      }
      const last = kept.reduce((a, b) => (!a || b.fig.placedAt > a.fig.placedAt ? b : a), null);
      if (last) return placeAgainst({ width, height }, ink, last.ink, [...obstacles(id, under), ...own], aspectOf());
      return placeAgainst({ width, height }, ink, own, obstacles(id, under), aspectOf());
    }
    let last = null;
    for (const [other, fig] of figures) {
      if (other === id || fig.under || !holds(other, fig, live) || (last && last.at > fig.placedAt)) continue;
      const [x, y] = follow(other, live);
      last = { at: fig.placedAt, box: { x, y, width: fig.size[0], height: fig.size[1] } };
    }
    const all = obstacles(id);
    return placeNext({ width, height }, last?.box ?? null, all) ?? placeFirst({ width, height }, all, { view: page.view() });
  }

  /** A note of figure `id` that the figure's ink now reaches moves to its next place against that ink. */
  function makeRoom(id) {
    const live = page.elements();
    const ink = inkOf(id, live);
    for (const [note, fig] of figures) {
      if (fig.under !== id || !fig.inner) continue;
      const mine = live.filter((el) => !el.isDeleted && engineFigure(el) === note);
      if (!mine.length) continue;
      const box = mine.map(boundsOf).reduce((a, b) => ({ x: Math.min(a.x, b.x), y: Math.min(a.y, b.y), width: Math.max(a.x + a.width, b.x + b.width) - Math.min(a.x, b.x), height: Math.max(a.y + a.height, b.y + b.height) - Math.min(a.y, b.y) }));
      const reached = ink.some((b) => b.x < box.x + box.width + 2 && box.x < b.x + b.width + 2 && b.y < box.y + box.height + 2 && box.y < b.y + b.height + 2);
      if (!reached) continue;
      const [ox, oy] = follow(note, live);
      const at = placeAgainst({ width: fig.size[0], height: fig.size[1] }, fig.inner, ink, obstacles(note, id), aspectOf());
      const [dx, dy] = [at.x - ox, at.y - oy];
      if (dx === 0 && dy === 0) continue;
      page.settle();
      const moved = new Set(mine.map((el) => el.id));
      page.commit(page.elements().map((el) => (moved.has(el.id) ? page.move(el, { x: el.x + dx, y: el.y + dy }) : el)));
      fig.origin = [at.x, at.y];
      for (const rec of fig.written.values()) {
        rec.x += dx;
        rec.y += dy;
      }
    }
  }

  const host = {
    /** A figure already on the board keeps its place: a replacement is redrawn at its anchor. */
    place(id, width, height, { under = null, inner = null, at: given = null } = {}) {
      if (figures.has(id)) {
        const fig = figures.get(id);
        if (Number.isFinite(width) && Number.isFinite(height)) fig.size = [width, height];
        const [x, y] = follow(id, page.elements());
        return { x, y };
      }
      if (under) pending.set(id, { under, inner });
      // A figure that stands where another stood (a run where the figure it took off was, figure.json engine.run).
      const at = given && Number.isFinite(given.x) && Number.isFinite(given.y) ? { x: given.x, y: given.y } : newPlace(id, width, height, inner);
      pending.delete(id);
      clock += 1;
      figures.set(id, { origin: [at.x, at.y], size: [width ?? 0, height ?? 0], written: new Map(), placedAt: clock, laid: null, under, inner });
      return { x: at.x, y: at.y };
    },

    write(id, laid, markItems = [], shown, { step = false, quiet = false } = {}) {
      page.settle();
      if (!figures.has(id)) host.place(id, laid.width, laid.height);
      const fig = figures.get(id);
      // Made again (a new layout) after another figure was drawn: it goes beside the last one placed, as a new figure
      // would, so a note stands by what it follows. Its ink comes in afresh there.
      // A Laid drawn for what is shown (layout/shown.js) names the Laid it came from: that is the same layout.
      const layoutOf = (l) => l?.base ?? l;
      if (laid.inner) fig.inner = laid.inner;
      // The same layout written again (a later stage, a step): what it no longer draws left, and may fade out.
      const same = Boolean(fig.laid) && layoutOf(laid) === layoutOf(fig.laid);
      if (fig.laid && layoutOf(laid) !== layoutOf(fig.laid) && lastWritten !== null && lastWritten !== id) {
        const at = newPlace(id, laid.width, laid.height);
        clock += 1;
        fig.origin = [at.x, at.y];
        fig.placedAt = clock;
        fig.written = new Map();
      }
      fig.laid = laid;
      lastWritten = id;
      fig.size = [laid.width, laid.height];
      const live = page.elements();
      const origin = follow(id, live);
      const [ox, oy] = origin;
      const skeletons = ink(laid, markItems, { origin, figure: id, shown: shown === undefined ? undefined : [...shown] });

      // Which item each skeleton came from, for the reveal order.
      const keyOf = new Map();
      itemIdents(laid.items).forEach((ident, i) => keyOf.set(ident, `i:${i}`));
      itemIdents(markItems).forEach((ident, i) => keyOf.set(ident, `m:${i}`));

      const byId = new Map(live.map((el) => [el.id, el]));
      const written = new Map();
      const keep = new Map();
      const moved = [];
      const fresh = [];
      for (const s of skeletons) {
        const sig = JSON.stringify({ ...s, x: s.x - ox, y: s.y - oy });
        const look = lookOf(s);
        const rec = fig.written.get(s.id);
        const el = byId.get(s.id);
        written.set(s.id, { sig, look, x: s.x, y: s.y });
        if (rec && el && engineFigure(el) === id) {
          if (rec.sig === sig) {
            // Unchanged: left as the board has it, moved or erased by the learner included.
            keep.set(s.id, el);
            written.get(s.id).x = el.x;
            written.get(s.id).y = el.y;
            continue;
          }
          if (rec.look === look && !el.isDeleted) {
            // The same thing somewhere else: it glides there.
            keep.set(s.id, page.move(el, { x: s.x, y: s.y }));
            moved.push({ id: s.id, from: { x: el.x, y: el.y }, to: { x: s.x, y: s.y } });
            continue;
          }
        }
        fresh.push(s);
      }

      const made = new Map();
      if (fresh.length > 0) {
        const converted = page.convert(fresh);
        const want = new Map(fresh.map((s) => [s.id, s]));
        for (const el of converted) {
          const s = want.get(el.id);
          // Excalidraw measures text itself; the Laid's measure is the one that counts. A library
          // picture's own words have no Laid measure, so they keep the page's.
          const fixed = s && el.type === "text" && s.width !== undefined ? { ...el, x: s.x, y: s.y, width: s.width, height: s.height, autoResize: false, lineHeight: s.lineHeight } : el;
          const old = byId.get(el.id);
          made.set(el.id, old ? { ...fixed, version: (old.version ?? 0) + 1 } : fixed);
        }
      }

      // The scene: everything that isn't this figure's ink stays where it is, in its order; this
      // figure's elements are replaced in place; new ones go in the ink's order among them (a mark's
      // tint under the words it marks), else on top.
      const placed = new Set();
      const next = [];
      const leaving = [];
      for (const el of live) {
        if (engineFigure(el) !== id) {
          if (!made.has(el.id)) next.push(el);
          continue;
        }
        const replacement = keep.get(el.id) ?? made.get(el.id);
        if (!replacement) {
          // What this write no longer draws: a part that left (figure.json reveal.drop) fades out where the board animates;
          // the reveal takes it away at its end. Anything else goes at once.
          if (!el.isDeleted && same && fig.written.has(el.id) && !page.reducedMotion()) leaving.push(el);
          continue;
        }
        next.push(replacement);
        placed.add(el.id);
      }
      const added = [];
      const rank = new Map(skeletons.map((s, i) => [s.id, i]));
      for (const s of skeletons) {
        if (placed.has(s.id)) continue;
        const el = keep.get(s.id) ?? made.get(s.id);
        if (!el) continue;
        const before = next.findIndex((other) => engineFigure(other) === id && rank.get(other.id) > rank.get(s.id));
        if (before < 0) next.push(el);
        else next.splice(before, 0, el);
        added.push(el);
        placed.add(s.id);
      }
      // The figure's elements stand in the ink's order where its elements stand, so a mark's tint that moved to another
      // part, or came in beside words written again, is under the words it marks (a run's step moves tints from cell to cell).
      const mine = [];
      next.forEach((el, i) => {
        if (engineFigure(el) === id && rank.has(el.id)) mine.push(i);
      });
      const inOrder = mine.map((i) => next[i]).sort((a, b) => rank.get(a.id) - rank.get(b.id));
      mine.forEach((i, j) => {
        next[i] = inOrder[j];
      });
      // Leaving elements stay in the scene until their fade ends, under the figure's new ink.
      if (leaving.length) next.unshift(...leaving);
      page.commit(next);
      fig.written = written;
      makeRoom(id);

      const entries = skeletons.map((s) => ({ id: s.id, key: keyOf.get(itemIdentOf(s.customData.engine.ident)) ?? "m:0" }));
      const plan = animate(laid.reveal, entries, { fresh: new Set(made.keys()), moving: moved.length > 0, leaving: leaving.length > 0, reducedMotion: page.reducedMotion() });
      if (plan.timeline) page.reveal({ order: plan.order, timeline: plan.timeline, moved, leaving: leaving.map((el) => el.id) });
      else if (leaving.length) page.commit(next.filter((el) => !leaving.includes(el)));
      // The page shows the figure, and with it what this write changed: what it put in and what glided to a new place (a
      // pointer that follows a run's variable). Nothing changed: the figure itself. The board's own ink (the arrows between
      // figures, under @board) is no figure: written again after every tag, it never takes the view from the figure the
      // tag drew on, which went off to show the run in the first simulated lessons.
      const changed = [...made.values(), ...moved.map((m) => keep.get(m.id))].filter((el) => el && !el.isDeleted);
      if (fig.under !== BOARD && !quiet) page.show(changed, id, { ...(fig.under && figures.has(fig.under) ? { with: fig.under } : {}), ...(step ? { step: true } : {}) });
      return { added: made.size, kept: keep.size - moved.length, moved: moved.length };
    },

    remove(id) {
      figures.delete(id);
      if (lastWritten === id) lastWritten = null;
      const live = page.elements();
      if (!live.some((el) => engineFigure(el) === id)) return;
      page.settle();
      page.commit(page.elements().filter((el) => engineFigure(el) !== id));
    },

    /**
     * Points at [[x, y], ...] or boxes [[x, y, w, h], ...] in board coordinates, a box looped or swept as it is; anything
     * else is passed over.
     */
    laser(points) {
      const rects = [];
      for (const p of points ?? []) {
        if (!Array.isArray(p) || !p.every(Number.isFinite)) continue;
        if (p.length === 2) rects.push({ x: p[0] - POINT_BOX / 2, y: p[1] - POINT_BOX / 2, width: POINT_BOX, height: POINT_BOX });
        else if (p.length === 4 && p[2] >= 0 && p[3] >= 0) rects.push({ x: p[0], y: p[1], width: p[2], height: p[3] });
      }
      if (rects.length > 0) page.pointAt(rects.slice(0, MOST_TARGETS));
    },

    lastLaser() {
      const at = page.lastLaser();
      return at ? [at.x, at.y] : null;
    },

    learnerTexts() {
      return page
        .elements()
        .filter((el) => !el.isDeleted && el.type === "text" && el.customData?.opengrind !== INTERVIEWER)
        .map((el) => el.originalText ?? el.text ?? "");
    },

    alive(id) {
      const fig = figures.get(id);
      if (!fig) return false;
      if (fig.written.size === 0) return true;
      return page.elements().some((el) => !el.isDeleted && engineFigure(el) === id);
    },

    /**
     * A figure takes another id where it stands (figure.json engine.example): its ink keeps its place and look, and each element
     * takes the id the new figure id gives it, so the next write of it finds every element as written.
     */
    rename(from, to) {
      const fig = figures.get(from);
      if (!fig || from === to) return;
      figures.delete(to);
      figures.set(to, fig);
      figures.delete(from);
      if (lastWritten === from) lastWritten = to;
      page.settle();
      const ids = new Map();
      const next = page.elements().map((el) => {
        if (engineFigure(el) !== from) return el;
        const id = elementId(to, el.customData.engine.ident);
        ids.set(el.id, id);
        return { ...el, id, customData: { ...el.customData, engine: { ...el.customData.engine, figure: to } } };
      });
      // What each element was written as names its id and figure: written again under the new id, it is the same.
      const renamed = (text, id) => {
        const s = JSON.parse(text);
        if ("id" in s) s.id = id;
        if (s.customData?.engine) s.customData.engine.figure = to;
        return JSON.stringify(s);
      };
      fig.written = new Map([...fig.written].map(([id, rec]) => {
        const now = ids.get(id) ?? id;
        return [now, { ...rec, sig: renamed(rec.sig, now), look: renamed(rec.look, now) }];
      }));
      if (ids.size) page.commit(next);
    },

    /** Every figure's engine ink away, and the host's memory of them: for open and close. */
    reset() {
      figures.clear();
      lastWritten = null;
      const live = page.elements();
      if (!live.some((el) => el.customData?.engine)) return;
      page.settle();
      page.commit(page.elements().filter((el) => !el.customData?.engine));
    },

    /** The notes column, passed to the page. */
    column(groups) {
      page.column?.(groups);
    },

    /**
     * The room a session opens in, or null when it closes. A lesson, debrief or help room draws the teacher's line work and
     * words in the plain pen (ink.js) and gives the learner the accent for a pen; an interview, and no session, keep the
     * accent family for the interviewer and Excalidraw's own pen for the candidate. Called before any ink of the session.
     */
    room(name) {
      setPlainPen(name != null && name !== "interview");
      page.room?.(name);
    },

    /** The map the page keeps as an inset, passed to the page. */
    inset(info) {
      page.inset?.(info);
    },

    /** The figure a note belongs to, or null. */
    ownerOf(id) {
      return figures.get(id)?.under ?? null;
    },

    /** Where a figure's origin is now, following the learner's moves; null for one not placed. */
    originOf(id) {
      const origin = follow(id, page.elements());
      return origin ? [...origin] : null;
    },
  };
  return host;
}
