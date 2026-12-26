You are given an undirected graph with `n` nodes, numbered from `1` to `n`. Each `edges[i] = [a, b]` is an edge between nodes `a` and `b`. The graph may be in several pieces, with no edge between them, and a node may have no edges.

Split the nodes into `m` groups, numbered `1` to `m`, so that:

- every node is in exactly one group, and every group holds at least one node;
- for every edge `[a, b]`, the group numbers of `a` and `b` differ by exactly 1.

Return the largest possible `m`. If no split works, return `-1`.

The picture shows the second example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 500`
- `1 <= edges.length <= 10^4`
- `edges[i].length == 2`
- `1 <= edges[i][0], edges[i][1] <= n`
- `edges[i][0] != edges[i][1]`
- There is at most one edge between any pair of nodes.
