A rooted tree has one root, and arrows lead from it down to every other node. The root has no parent, and every other node has exactly one.

You are given a graph that was a rooted tree on the nodes `1` to `n`, until one extra edge was added. The extra edge joins two different nodes, and it wasn't in the tree already.

`edges` lists all the graph's edges, in any order. Each is a pair `[u, v]`: an arrow from parent `u` to child `v`.

Return the edge to remove so that the rest is a rooted tree on all `n` nodes. If several edges would work, return the one that comes last in `edges`.

<figure data-figure="question"></figure>

## Constraints

- `3 <= n <= 1000`, where `n` is the number of nodes and also `edges.length`
- `1 <= u, v <= n` and `u != v` for every edge `[u, v]`
- No edge repeats.
