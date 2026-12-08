// Lays out a network with no style, or style free (package P7).
//
// R15: free uses the engine's own layered layout, the one system and flow use, with free's
// spacing. Lines with no direction are ranked by breadth from the first node written: each line runs
// from the node met first to the node met later, so the first node heads the drawing. It runs down:
// figure.json says a free graph takes no direction. A general layout library would replace this
// file and nothing else.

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
  if (net.directed === true) return layLayered(resolvedList, ctx, { name: "free", across: false });

  // Breadth first from the first node written, then from each node not yet met, in written order.
  const index = new Map(nodes.map((node, i) => [node.id, i]));
  const near = nodes.map(() => []);
  for (const e of edges) {
    const a = index.get(e.from);
    const b = index.get(e.to);
    if (a === undefined || b === undefined || a === b) continue;
    near[a].push(b);
    near[b].push(a);
  }
  const met = new Array(nodes.length).fill(-1);
  let count = 0;
  for (let root = 0; root < nodes.length; root += 1) {
    if (met[root] >= 0) continue;
    const queue = [root];
    met[root] = count++;
    for (let i = 0; i < queue.length; i += 1) {
      for (const v of near[queue[i]]) {
        if (met[v] >= 0) continue;
        met[v] = count++;
        queue.push(v);
      }
    }
  }
  const links = edges.map((e) => {
    const a = index.get(e.from);
    const b = index.get(e.to);
    if (a === undefined || b === undefined) return null;
    return met[a] <= met[b] ? { from: a, to: b } : { from: b, to: a };
  });
  return layLayered(resolvedList, ctx, { name: "free", across: false, links, rank: met, first: nodes.length ? 0 : null });
}
