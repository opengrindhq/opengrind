You are given the edges of an undirected graph. Each edge `[u, v]` links nodes `u` and `v` both ways. The nodes are exactly the numbers that appear in the edges, and they need not be consecutive. An edge may join a node to itself, and an edge may be repeated, in either order.

A connected component is a group of nodes that can all reach each other through edges, with no other node reachable from it. Its size is the number of nodes in it.

Ignore every component with only one node. Return a list `[smallest, largest]`: the sizes of the smallest and the largest component that remain. If only one remains, both values are its size.

<figure data-figure="question"></figure>

## Constraints

- `1 <= edges.length <= 10^5`
- `edges[i]` holds exactly two node labels, `u` and `v`
- `0 <= u, v <= 10^9`
- At least one edge joins two different nodes, so at least one component remains
