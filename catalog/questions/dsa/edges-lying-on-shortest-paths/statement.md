You are given an undirected weighted graph with `n` nodes, numbered from `0` to `n - 1`. Each edge joins two nodes and has a positive weight. The edges are given as `edges`, where each entry `[a, b, w]` is one edge between nodes `a` and `b` with weight `w`.

Consider every shortest route from node `0` to node `n - 1`: the routes whose total weight is as small as possible. Return a list of booleans with one entry per edge, in the same order as `edges`. An entry is `true` when that edge is used by at least one of those shortest routes, and `false` otherwise.

The graph may not be connected. If node `n - 1` cannot be reached from node `0`, every entry is `false`.

## Constraints

- `2 <= n <= 5 * 10^4`
- `edges.length` is at least `1` and at most `min(5 * 10^4, n * (n - 1) / 2)`.
- Each edge has `0 <= a, b < n` and `a != b`.
- `1 <= w <= 10^5`
- No two edges join the same pair of nodes.
