## Pattern

Longest route in a graph with no cycles: order the vertices, then carry a best value along each edge.

## Key insight

With no cycles, the vertices can be lined up so every edge points forward. If you carry the best distance along the edges in that line, each vertex's value is final before anything after it is used.

## Questions that lead there

1. Pick a tiny graph with two routes from the source to one vertex. Which route's length should the answer use?
2. If you knew the longest route to every vertex that points at v, how would you get the longest route to v?
3. Could a vertex's value depend on one that comes later? What would that mean for the order you process vertices in?
4. Is there an order where no later vertex feeds an earlier one, and how would you find one?
5. Once the vertices are in that order, what do you do with each edge as you walk through them?

## Traps

- **Taking the shortest route.** Ask whether the farthest vertex a breadth-first search finds also has the longest route. Let them run `diamond-shortcut`.
- **Following one edge at a time.** Ask what happens when the first edge leads to a dead end. Let them run `first-edge-trap`.
- **Counting vertices.** Ask whether the distance counts the stops or the moves between them. Let them run `two-vertices-edge`.
- **Forgetting the source.** Ask what the answer is when no edge leaves the source. Let them run `source-sink`.

## Prerequisites

- Adjacency lists and a simple breadth-first search.
- Counting in-degrees, and why an order with no cycles must exist.
