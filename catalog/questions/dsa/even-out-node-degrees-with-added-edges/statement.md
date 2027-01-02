You are given an undirected graph. Its nodes are numbered from `1` to `n`, and each pair `[a, b]` in `edges` is one edge joining nodes `a` and `b`. The graph may be in several separate parts, and some nodes may have no edges.

You may add at most two new edges, or none at all. A new edge must join two different nodes. It must not repeat an edge that is already there, and the two new edges must differ.

A node's degree is the number of edges attached to it. A node with no edges has degree 0, which is even.

Return `true` if you can make every node's degree even, and `false` otherwise.

The picture shows the fourth example, where node 3 has no edges.

<figure data-figure="question"></figure>

## Constraints

- `3 <= n <= 10^5`
- `2 <= edges.length <= 10^5`
- `edges[i].length == 2`
- `1 <= edges[i][0], edges[i][1] <= n`
- `edges[i][0] != edges[i][1]`
- No edge appears twice in `edges`, in either order: `[a, b]` and `[b, a]` never both occur.
