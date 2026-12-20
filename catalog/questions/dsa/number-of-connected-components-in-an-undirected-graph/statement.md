A graph has `n` nodes, numbered from `0` to `n - 1`. You are given `edges`, where each row `[a, b]` is an edge between nodes `a` and `b`. Edges have no direction, and no edge is listed twice.

Two nodes belong to the same group when you can walk from one to the other along edges. A node with no edges is a group of its own.

Return how many groups the graph has.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 2000`
- `1 <= edges.length <= 5000`
- Each edge is `[a, b]` with `0 <= a < b < n`
- No edge appears more than once.
