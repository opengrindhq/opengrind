You are given a connected, undirected graph with `n` nodes, numbered 0 to `n - 1`, and `m` edges, listed in `edges`. No edge joins a node to itself, and no two edges join the same pair of nodes.

An edge is a **bridge** if removing it leaves its two ends with no path between them.

You also get `q` queries. Each query `[A, B, C, D]` works like this:

- Add a temporary edge between `A` and `B`. These two nodes may already have an edge between them. The temporary edge is then a second one.
- Find the largest number of bridges that a simple path from `C` to `D` can use in the changed graph. A simple path visits no node twice. Only edges that are bridges with the temporary edge in place count.
- Take the temporary edge out again. Queries do not affect each other.

Return one answer per query, in the order of the queries.

<figure data-figure="question"></figure>

## Constraints

- `2 <= n <= 10000`
- `n - 1 <= m <= 10000`
- `1 <= q <= 10000`
- Each edge `[u, v]` has `0 <= u, v < n` and `u != v`
- Each query `[A, B, C, D]` has `0 <= A, B, C, D < n` and `A != B`
- `C` and `D` may be equal. The answer is then 0.
- The graph is connected
