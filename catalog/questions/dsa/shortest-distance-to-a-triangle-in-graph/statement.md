An undirected graph has `n` nodes, numbered from 0 to `n - 1`. Each edge is given as a pair `[u, v]`, one pair per edge.

The graph has exactly one cycle, and that cycle is a triangle: three nodes joined in a ring. Other nodes may hang off the triangle through chains of edges, and the graph may also contain separate pieces that are not connected to the triangle.

For each node, return the fewest edges on a path from that node to the nearest node of the triangle. A triangle node is at distance 0. If a node cannot reach the triangle, its distance is -1.

Return the distances as a list, where position `i` holds the distance of node `i`.

## Constraints

- `3 <= n <= 10^5`
- `3 <= edges.length <= n`
- Each edge is `[u, v]` with `0 <= u, v < n` and `u != v`.
- No pair of nodes is joined by more than one edge.
- The graph has exactly one cycle, and it has length 3.
