A tree has `n` nodes, labelled from `0` to `n - 1`. Any two nodes are joined by exactly one path. The tree is given as `edges`: each row `[a, b]` is an edge between nodes `a` and `b`. An edge can be crossed either way, and the rows come in any order.

<figure data-figure="question"></figure>

The length of a path is the number of edges on it. The diameter of the tree is the length of its longest path. A tree with one node has no edges, so its diameter is `0`.

Return the diameter.

## Constraints

- `1 <= n <= 10^4`
- `edges` has `n - 1` rows, each `[a, b]` with `0 <= a, b < n` and `a != b`.
- `edges` always forms one tree.
