## Pattern

Settle the tree from the far end back: each vertex reports whether it has an apple beyond it, and the parent learns it from its children.

## Key insight

The walk crosses an edge twice exactly when some apple lies on the far side of it. Each edge is then paid once, so the answer is two seconds per such edge. The "needed" flag carries the news upward, and each edge is counted only once.

## Questions that lead there

1. Which edges does the walk have to cross at all? Does it cross any of them more than twice?
2. Take one edge. When does a walk from vertex 0 have to cross it?
3. For each vertex, what single yes or no answer about the part of the tree beyond it would decide the edge above it?
4. If every vertex knows its children's answers, in what order must the vertices be visited?
5. Could you do the same thing by walking up from every apple? What happens to the work on a long line?

## Traps

- **Paying only for edges next to an apple.** Ask: "Does the walk to an apple two steps away pass through an edge with no apple at either end?" Let them run `shared-path`.
- **Skipping the edges out of the start.** Ask what happens to an apple far from vertex 0. Let them run `single-far-apple`.

## Prerequisites

- Trees as graphs: a vertex, its neighbours, and a parent when the tree is rooted.
- Breadth-first search to get an order where every parent comes first.
