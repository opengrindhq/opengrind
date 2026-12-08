Nodes are numbered from `1` to `n`. The list `edges` describes an undirected graph: each pair `[a, b]` is one edge joining nodes `a` and `b`. The graph may fall apart into several separate parts.

You may add at most two new edges. A new edge must join two different nodes, and it must not repeat an edge that is already there. You may also add no edges at all.

A node's degree counts the edges attached to it.

Return `true` if you can add edges so that every node has an even degree, and `false` otherwise.

## Constraints

- `3 <= n <= 10^5`
- `2 <= edges.length <= 10^5`
- `edges[i].length == 2`
- `1 <= edges[i][0], edges[i][1] <= n`
- `edges[i][0] != edges[i][1]`
- No edge appears twice in `edges`, in either order: `[a, b]` and `[b, a]` never both occur.
