You are given the edges of an undirected graph. Node labels are whole numbers and need not be consecutive. The nodes are exactly the numbers that appear in the edges. An edge may join a node to itself, and the same edge may appear more than once.

Find the connected components: groups of nodes where every node can reach every other node through edges. Ignore every component that has only one node. Return the size of the smallest remaining component and the size of the largest remaining component, as a list `[smallest, largest]`. If only one component remains, both values are its size.

## Constraints

- `1 <= edges.length <= 10^5`
- `edges[i]` holds exactly two node labels, `u` and `v`
- `0 <= u, v <= 10^9`
- At least one edge joins two different nodes, so at least one component remains
