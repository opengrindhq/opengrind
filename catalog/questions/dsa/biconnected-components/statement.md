You are given an undirected graph with `n` nodes, numbered from 1 to `n`, and a list of `edges`. Each edge joins two nodes.

Two edges are in the same biconnected component when they lie on a common simple cycle, or when a chain of such pairs links them. Every edge belongs to exactly one biconnected component. An edge that lies on no cycle, such as a lone bridge, is a component on its own.

Return how many biconnected components the graph has. Nodes with no edges are not counted.

## Constraints

- `1 <= n <= 10^4`
- `1 <= edges.length <= 10^4`
- each edge is `[u, v]` with `1 <= u, v <= n` and `u != v`
- no pair of nodes is joined by more than one edge
