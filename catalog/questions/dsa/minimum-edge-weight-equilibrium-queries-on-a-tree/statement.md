A tree has `n` nodes, labelled from `0` to `n - 1`. Every edge joins two nodes and carries a weight. The edges are given as `edges`, where each `[u, v, w]` joins nodes `u` and `v` with weight `w`.

Each query is a pair of nodes `[a, b]`. For each query, count the fewest edge weights that must change so that every edge on the path from `a` to `b` ends up with the same weight. One change sets one edge to any weight you like. Queries do not affect each other, so every query starts from the original tree. When `a` equals `b`, the path has no edges.

Return the answers in the same order as the queries.

## Constraints

- `2 <= n <= 10^4`
- `edges` has `n - 1` entries and together they form a tree
- `1 <= w <= 26` for every edge weight
- `1 <= queries.length <= 2 * 10^4`
- `0 <= a, b < n` for every query
