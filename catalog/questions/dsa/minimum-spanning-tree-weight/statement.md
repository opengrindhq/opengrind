A connected, undirected graph has `n` nodes, numbered from `0` to `n - 1`. Each edge `[u, v, w]` joins nodes `u` and `v` and has weight `w`.

A spanning tree is a set of edges that connects all the nodes, directly or through other nodes, and has no loop. Return the smallest total weight a spanning tree of this graph can have.

The picture shows the graph of the fourth example.

<figure data-figure="question"></figure>

## Constraints

- `2 <= n <= 10^3`
- `n - 1 <= edges.length <= 10^4`
- `1 <= w <= 10^5`
- Each edge joins two different nodes, and no two edges join the same pair.
- The graph is connected.
