A graph has `n` nodes, labelled `0` to `n - 1`. You are given its edges as pairs `[a, b]`. Each edge joins two different nodes, and works in both directions. No two edges join the same pair of nodes.

Return `true` if the edges form a tree, and `false` otherwise. Here a tree means two things: every node can be reached from every other node by following edges, and there is no loop. A single node with no edges is a tree.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 2000`
- `0 <= edges.length <= 5000`
- `edges[i].length == 2`
- `0 <= a, b < n`
- `a != b` for every edge, and no two edges join the same pair of nodes
