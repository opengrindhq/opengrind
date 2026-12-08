You are given an undirected tree with `n` nodes, labelled from `1` to `n`. The tree is given as `n` and `edges`, a list of `n - 1` pairs where each pair joins two nodes with an edge.

Take any two different nodes `a` and `b`. The path between them is the sequence of nodes you pass from `a` to `b` along the tree's edges, including both ends. The path counts as valid when it holds exactly one prime number among its node labels.

The path from `a` to `b` and the path from `b` to `a` are the same path, so each one is counted once.

Return the number of valid paths.

## Constraints

- `1 <= n <= 10^5`
- `edges.length == n - 1`
- Each edge joins two node labels from `1` to `n`.
- The edges form a tree: every two nodes are connected by exactly one path.
