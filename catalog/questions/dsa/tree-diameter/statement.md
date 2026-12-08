A tree has `n` nodes, labelled from `0` to `n - 1`. It has no cycles, so any two nodes are joined by exactly one path. The tree is given as `edges`: each row `[a, b]` is an edge joining nodes `a` and `b`. An edge works in both directions, and the rows come in no particular order.

The length of a path is the number of edges on it. The diameter of the tree is the greatest length of any path between two of its nodes.

Return the diameter.

## Constraints

- `1 <= n <= 10^4`
- `edges` has `n - 1` rows, each `[a, b]` with `0 <= a, b < n` and `a != b`.
- Every pair of nodes is joined by exactly one path.
