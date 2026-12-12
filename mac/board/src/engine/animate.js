// How what a write adds comes onto the board (package P6): in the Laid's reveal order, one element
// after another behind the pen-tip dot, as the old drawings come in (src/reveal.js keeps the
// timing). Pure planning; board.jsx runs the frames. With reduced motion nothing animates.
//
// The scene always holds the end state at once. Animation only fades in what is new, so a cue's
// call returns when its end state is in the scene, not when the reveal ends.

import { revealTimeline } from "../reveal.js";

/**
 * The order the new elements of one write appear in, and its timeline.
 *
 * @param {number[][]} steps the Laid's reveal: item indices, one list per reveal step
 * @param {{key: string, id: string}[]} entries what was written, in ink order: key is "i:<item index>"
 *   for an item of the Laid and "m:<index>" for a mark item
 * @param {{fresh: Set<string>, moving?: boolean, leaving?: boolean, reducedMotion?: boolean}} options fresh: the ids
 *   of elements that are new to the board; leaving: some of the figure's elements fade out (a part that left)
 * @returns {{order: string[], timeline: object | null}} element ids in the order they appear;
 *   items by reveal step (a shown item no step names after them), then marks
 */
export function animate(steps, entries, { fresh, moving = false, leaving = false, reducedMotion = false }) {
  if (reducedMotion) return { order: [], timeline: null };
  const rank = new Map();
  steps.forEach((step, s) => step.forEach((index, k) => rank.set(`i:${index}`, [s, k])));
  const last = steps.length;
  const placed = entries
    .map((entry, n) => ({ ...entry, n }))
    .filter((entry) => fresh.has(entry.id))
    .map((entry) => {
      const [s, k] = entry.key.startsWith("i:") ? rank.get(entry.key) ?? [last, 0] : [last + 1, 0];
      return { id: entry.id, s, k, n: entry.n };
    })
    .sort((a, b) => a.s - b.s || a.k - b.k || a.n - b.n);
  const order = placed.map((entry) => entry.id);
  if (order.length === 0 && !moving && !leaving) return { order, timeline: null };
  return { order, timeline: revealTimeline(order.length, { moving, leaving }) };
}
