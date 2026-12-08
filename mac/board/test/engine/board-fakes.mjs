// Stand-ins for what the board engine is given: a layout, a mark placer, a check and a host. They
// keep no rules of their own beyond the contracts' shapes, so the state machine's tests and the
// conformance runner see only what board.js decides.

import { revealPlan } from "../../src/engine/reveal.js";

/** A layout that puts each part in a box of its own, left to right, and refuses nothing. */
export function fakeLayout(resolvedList) {
  const resolved = resolvedList[0];
  const items = [];
  const parts = {};
  resolved.parts.forEach((part, i) => {
    const box = [i * 40, 20, 30, 20];
    items.push({ t: "box", x: box[0], y: box[1], w: box[2], h: box[3], shape: "rect", stroke: "ink", part: part.key, role: "box" });
    parts[part.key] = { box, items: [i], anchors: { top: [box[0] + 15, 20], right: [box[0] + 30, 30], bottom: [box[0] + 15, 40], left: [box[0], 30] } };
  });
  const index = new Map(resolved.parts.map((p, i) => [p.key, i]));
  const reveal = revealPlan(resolved).map((step) => step.keys.map((k) => index.get(k)));
  return { id: resolved.figure.id, width: Math.max(40, resolved.parts.length * 40), height: 80, inner: [0, 20, resolved.parts.length * 40, 40], items, parts, reveal };
}

/** A mark placer that gives each shown mark one item and refuses the marks named in `refuse`, but those `unless` takes. */
export function fakePlaceMarks(refuse = new Set(), unless = () => false) {
  const no = (m) => refuse.has(m.id) && !unless(m);
  return (laid, marks) => ({
    items: marks.filter((m) => !no(m)).map((m) => ({ t: "text", x: 0, y: 0, w: 10, h: 10, text: m.words ?? m.id, size: 12, align: "start", color: "ink", font: "hand", part: `mark:${m.id}`, role: "mark" })),
    hidden: [],
    refused: marks.filter(no).map((m) => ({ id: m.id, code: "too-big", hint: "no room" })),
  });
}

/** A host that records every call. */
export function fakeHost({ learner = [], gone = new Set() } = {}) {
  const calls = [];
  const placed = new Map();
  let last = null;
  return {
    calls,
    written: new Map(),
    place(id, width, height) {
      calls.push(["place", id]);
      if (!placed.has(id)) placed.set(id, { x: placed.size * 1000, y: 0 });
      return placed.get(id);
    },
    write(id, laid, markItems, shown) {
      calls.push(["write", id]);
      this.written.set(id, { laid, markItems, shown: [...shown] });
    },
    remove(id) {
      calls.push(["remove", id]);
      placed.delete(id);
      this.written.delete(id);
      gone.delete(id);
    },
    rename(from, to) {
      calls.push(["rename", from, to]);
      if (placed.has(from)) placed.set(to, placed.get(from));
      placed.delete(from);
      if (this.written.has(from)) this.written.set(to, this.written.get(from));
      this.written.delete(from);
    },
    laser(points) {
      calls.push(["laser", points]);
      last = points[points.length - 1];
    },
    lastLaser: () => last,
    learnerTexts: () => learner,
    alive: (id) => !gone.has(id),
  };
}

/** A board over the fakes. */
export async function fakeBoard(options = {}) {
  const { createBoard } = await import("../../src/engine/board.js");
  const host = fakeHost(options);
  const board = createBoard({ layout: fakeLayout, placeMarks: fakePlaceMarks(options.refuseMarks, options.refuseUnless), check: () => [], host });
  return { board, host };
}
