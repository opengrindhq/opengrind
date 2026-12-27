You are given a connected, undirected graph with `n` vertices, numbered `0` to `n - 1`, and a list `edges`. Each edge `[u, v, w]` joins vertices `u` and `v` and has weight `w`. Two edges may join the same pair of vertices.

A **spanning tree** is a set of `n - 1` edges that connects every vertex. Its cost is the sum of its edges' weights. A **minimum spanning tree** is one with the lowest cost.

Return the lowest cost of a spanning tree that costs strictly more than a minimum spanning tree. If no spanning tree costs more, return `-1`.

The picture shows the fourth example. Its lowest cost is 12, and the answer is 13.

<figure data-figure="question"></figure>

## Constraints

- `2 <= n <= 300`
- `n - 1 <= edges.length <= 2000`
- Each edge is `[u, v, w]` with `0 <= u, v < n`, `u != v`, and `0 <= w <= 10^4`
- The graph is connected.
