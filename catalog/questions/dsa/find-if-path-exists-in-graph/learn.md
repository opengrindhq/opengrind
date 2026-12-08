## Pattern

Explore everything reachable from a starting point, and check whether the target turns up.

## Key insight

A route from the source can be followed one edge at a time. Visiting each vertex once, and following every edge out of it, reaches everything the source can reach, so the answer is whether the destination is among them.

## Questions that lead there

1. Which vertices can you reach in one step from the source?
2. From those, where can you go next?
3. How do you keep from visiting a vertex twice?
4. Does the order you explore in change the answer?
5. When can you stop early?

## Traps

- **Reading edges in one direction only.** Ask: "If an edge is written from 1 to 0, can you go from 0 to 1?" Let them run `reversed-edge`.
- **Looking only a step or two out.** Ask: "How long can a route be?" Let them run `three-hop-path`.

## Prerequisites

- Adjacency lists, with each edge stored at both of its ends.
- A stack or a queue of vertices still to visit.
- Marking vertices as visited.
