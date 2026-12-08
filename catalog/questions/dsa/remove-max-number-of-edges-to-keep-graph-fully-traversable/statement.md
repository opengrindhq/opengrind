A graph has `n` nodes, numbered from `1` to `n`, and some undirected edges. Each edge is one of three kinds:

- kind `1`: only the first traveller may use it,
- kind `2`: only the second traveller may use it,
- kind `3`: both travellers may use it.

Edges are given as `[kind, u, v]`, meaning the edge joins nodes `u` and `v`.

Remove as many edges as you can so that each traveller can still reach every node, using only the edges they are allowed. A traveller reaches every node when, starting from any node, they can get to all the others.

Return the largest number of edges you can remove. If the two travellers cannot both reach every node even with every edge in place, return `-1`.

## Constraints

- `1 <= n <= 10^5`
- `1 <= edges.length <= min(10^5, 3 * n * (n - 1) / 2)`
- Each edge is `[kind, u, v]` with `1 <= kind <= 3` and `1 <= u < v <= n`.
- No two edges are the same `[kind, u, v]`.
