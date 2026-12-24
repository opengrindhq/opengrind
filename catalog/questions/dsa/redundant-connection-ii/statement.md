Start with a rooted tree on the nodes `1` through `n`. One node is the root and has no parent, and every other node can be reached from it by following edges downward. Every other node has exactly one parent. Then one extra directed edge was added between two nodes. The extra edge was not already in the tree, and its two ends are different nodes.

You are given the resulting graph as `edges`, where `[u, v]` is a directed edge from parent `u` to child `v`. The edges come in some order, and the extra edge can be anywhere in that list.

Return one edge that can be removed so that what remains is a rooted tree on all `n` nodes again. If more than one edge can be removed, return the one that appears last in `edges`.

<figure data-figure="question"></figure>

## Constraints

- `n == edges.length`
- `3 <= n <= 1000`
- `edges[i].length == 2`
- `1 <= u, v <= n` for each edge `[u, v]`
- `u != v`
