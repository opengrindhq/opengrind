A graph has `n` nodes, numbered from `1` to `n`, and a list of undirected edges. Two travellers, Alice and Bob, move along the edges.

Each edge is given as `[kind, u, v]`. It joins nodes `u` and `v`, and its kind says who may use it:

- kind `1`: only Alice,
- kind `2`: only Bob,
- kind `3`: both of them.

<figure data-figure="question"></figure>

Remove as many edges as you can, so that Alice and Bob can each still get from any node to every other node.

Return the largest number of edges you can remove. If one of them can't reach every node even with every edge in place, return `-1`.

## Constraints

- `2 <= n <= 10^5`
- `1 <= edges.length <= min(10^5, 3 * n * (n - 1) / 2)`
- Each edge is `[kind, u, v]` with `1 <= kind <= 3` and `1 <= u < v <= n`.
- No two edges are the same `[kind, u, v]`. Edges of different kinds may join the same two nodes.
