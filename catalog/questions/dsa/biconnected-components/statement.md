You are given an undirected graph with `n` nodes, numbered from 1 to `n`, and a list of `edges`. Each edge `[u, v]` joins nodes `u` and `v`, both ways.

A simple cycle leaves a node and comes back to it without using any other node, or any edge, twice. Two edges are in the same biconnected component when some simple cycle uses both of them.

- Every edge belongs to exactly one component.
- An edge that lies on no cycle is a component on its own.
- Two components can share a node, but never an edge.
- A node with no edges is in no component.
- The graph may be in several separate pieces.

Return how many biconnected components the graph has.

The picture shows the fourth example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 10^4`
- `1 <= edges.length <= 10^4`
- each edge is `[u, v]` with `1 <= u, v <= n` and `u != v`
- no pair of nodes is joined by more than one edge
