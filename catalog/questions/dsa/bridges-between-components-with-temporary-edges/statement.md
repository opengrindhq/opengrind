You are given a connected, undirected graph with `n` nodes, numbered 0 to `n - 1`, and `m` edges. The graph has no self-loops, and no two edges join the same pair of nodes.

An edge is a bridge if removing it leaves its two ends with no path between them.

You also get `q` queries. Each query has four nodes `A`, `B`, `C` and `D`. For that query only, add a temporary edge between `A` and `B`. The temporary edge may join two nodes that already have an edge. Queries do not affect each other.

For each query, find the largest number of bridges that a simple path from `C` to `D` can use in the changed graph. Count only edges that are still bridges after the temporary edge is added.

Return one answer per query, in the same order as the queries.

## Constraints

- `2 <= n <= 10000`
- `n - 1 <= m <= 10000`
- `1 <= q <= 10000`
- Each edge `[u, v]` has `0 <= u, v < n` and `u != v`
- Each query `[A, B, C, D]` has `0 <= A, B, C, D < n` and `A != B`
- `C` and `D` may be equal
- The graph is connected
