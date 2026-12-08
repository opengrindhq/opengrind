// Lays out a network of style states (package P7).
//
// Today's rules: the states across the page in the order things happen, from a start dot; the
// start state first, then the others in the order the lines reach them; a line back runs under the
// states, and a line to the same state is a loop on top of it, its words above the loop. A way back
// beside a way there is drawn as a pair, side by side. Every state is as wide as the widest, as a
// diagram drawn by hand keeps them. With direction down the states run down and loops sit on the right.

import { layLayered } from "./layered.js";

/**
 * @param {object[]} resolvedList one Resolved per state (one in this build)
 * @param {{room: string, measure: object, style: object, plan: object[], layFor: Function}} ctx
 * @returns {object} a Laid (contracts/laid.schema.json)
 */
export function lay(resolvedList, ctx) {
  const net = resolvedList[0].figure.network ?? {};
  const nodes = net.nodes ?? [];
  const edges = net.edges ?? [];
  const index = new Map(nodes.map((node, i) => [node.id, i]));
  const startAt = nodes.findIndex((node) => node.start === true);
  const start = startAt >= 0 ? startAt : nodes.length ? 0 : null;

  // The start first, then the order the lines reach the others, then the rest as written.
  const order = [];
  if (start !== null) order.push(start);
  for (let i = 0; i < order.length; i += 1) {
    for (const e of edges) {
      const a = index.get(e.from);
      const b = index.get(e.to);
      if (a === order[i] && b !== undefined && !order.includes(b)) order.push(b);
    }
  }
  nodes.forEach((_, i) => !order.includes(i) && order.push(i));
  const rank = new Array(nodes.length);
  order.forEach((v, i) => (rank[v] = i));

  // In the system look (look.js): every state a rounded pill at its natural size, a line and its way back as two arcs.
  return layLayered(resolvedList, { ...ctx, look: { kind: "state" } }, {
    name: "states",
    across: net.direction !== "down",
    roots: start !== null ? [start] : [],
    first: start,
    rank,
    dot: start,
    arcs: true,
  });
}
