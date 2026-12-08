A graph has `n` nodes, labelled from `0` to `n - 1`. You are given the edges as pairs `[a, b]`. Each edge joins two different nodes in both directions. There are no repeated edges.

Decide whether the edges form a tree. A tree here means that every node is connected to every other node, with no loops. Return `true` if the graph is a tree, and `false` otherwise.

## Constraints

- `1 <= n <= 2000`
- `0 <= edges.length <= 5000`
- `edges[i].length == 2`
- `0 <= a, b < n`
- `a != b` for every edge, and no two edges join the same pair of nodes
