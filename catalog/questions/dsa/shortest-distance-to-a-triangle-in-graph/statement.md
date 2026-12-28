You are given an undirected graph with `n` nodes, numbered from `0` to `n - 1`. Each pair `[u, v]` in `edges` is an edge that joins nodes `u` and `v`.

The graph has exactly one cycle, and that cycle is a triangle: three nodes, each joined to the other two. You are not told which three. Other nodes may hang off the triangle. The graph may also have separate parts, or single nodes with no edges.

A node's distance to the triangle is the fewest edges on a path from it to any of the three triangle nodes. A triangle node is at distance `0`. A node with no path to the triangle gets `-1`.

Return a list of `n` integers, where position `i` holds the distance of node `i`.

<figure data-figure="question"></figure>

## Constraints

- `3 <= n <= 10^5`
- `3 <= edges.length <= n`
- Each edge is `[u, v]` with `0 <= u, v < n` and `u != v`.
- No two nodes are joined by more than one edge.
- The graph has exactly one cycle, and it has length 3.
