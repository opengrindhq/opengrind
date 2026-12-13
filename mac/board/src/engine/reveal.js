// The order a resolved figure is shown in (package P3), by formats/figure.json reveal.
//
// A group gives one step, or one step per part when it has each (reveal.each). With each, a message, a
// row of a grid, a cell, a line or an item of a card, a point, a span, a node, an item of a picture and a
// part of a sketch each start a step, and parts made by from are those parts too. Every other part of
// the group comes with the step of the latest part of the group it hangs on (a grid row's cells, a
// node's compartments and lines, an edge with the later of its ends), or with the first step when it
// hangs on none there (a strip, a series, an actor, a heading). A group with each that holds none of
// those parts is one step. Inside a step the keys go name, then boxes and cells, then lines, then words
// (reveal.inside), each kind in written order. The reference reading states the same rulings.

/** The parts that start a step of a group with each. */
const LEADS = new Set(["message", "gridrow", "cell", "cardline", "carditem", "point", "span", "node", "item", "sketchpart"]);

/** Where each kind of part falls inside a step: name, boxes and cells, lines, words. */
const INSIDE = { title: 0, edge: 2, message: 2, heading: 3, line: 3, cardline: 3, carditem: 3 };
const insideOf = (kind) => INSIDE[kind] ?? 1;

/** The keys of a step, in drawing order. */
const ordered = (parts) => [...parts].sort((a, b) => insideOf(a.kind) - insideOf(b.kind) || a.order - b.order).map((p) => p.key);

/**
 * @param {object} resolved a Resolved
 * @returns {{group: string, part?: string, keys: string[]}[]} one entry per reveal step; inside a
 *   step keys go name, boxes, lines, words
 */
/** The ids of the groups of a figure, or of a scene's figures, that drop parts, change values or bring stored marks. */
function actingGroups(fig) {
  const members = Array.isArray(fig.figures) ? fig.figures : [fig];
  const out = new Set();
  for (const m of members) {
    for (const g of m.reveal ?? []) if (g.drop?.length || (g.given && Object.keys(g.given).length)) out.add(g.id);
    for (const mark of m.marks ?? []) if (mark.reveal) out.add(mark.reveal);
  }
  return out;
}

export function revealPlan(resolved) {
  const parts = resolved.parts ?? [];
  const plan = [];
  const acting = actingGroups(resolved.figure ?? {});
  resolved.groups.forEach((group, g) => {
    const mine = parts.filter((p) => p.group === g);
    // A group with no parts of its own is still a step when it does something: drops parts, changes values or brings
    // stored marks (figure.json reveal.drop, reveal.given). Shown, it shows nothing new; the board reads its stage.
    if (!mine.length) {
      if (acting.has(group.id)) plan.push({ group: group.id, keys: [] });
      return;
    }
    if (!group.each || !mine.some((p) => LEADS.has(p.kind))) {
      plan.push({ group: group.id, keys: ordered(mine) });
      return;
    }
    const steps = [];
    const stepOf = new Map();
    const head = [];
    for (const part of mine) {
      const inside = part.hangs.filter((k) => stepOf.has(k)).map((k) => stepOf.get(k));
      if (LEADS.has(part.kind)) {
        stepOf.set(part.key, steps.length);
        steps.push({ part: part.key, parts: [part] });
      } else if (inside.length) {
        const at = Math.max(...inside);
        steps[at].parts.push(part);
        stepOf.set(part.key, at);
      } else if (steps.length) {
        steps[0].parts.push(part);
        stepOf.set(part.key, 0);
      } else head.push(part);
    }
    steps[0].parts.unshift(...head);
    for (const step of steps) plan.push({ group: group.id, part: step.part, keys: ordered(step.parts) });
  });
  return plan;
}

/** How many parts a group with each holds: one per step of the plan. */
export function stepsOf(plan, groupId) {
  return plan.filter((s) => s.group === groupId).length;
}
