An undirected graph has `n` nodes, labelled from 1 to `n`. Each edge `[u, v, w]` joins nodes `u` and `v` and has weight `w`. Every node can reach every other node.

The distance from a node to node `n` is the smallest total weight of any way to get there along the edges.

A path from node 1 to node `n` moves along one edge at a time. It is **restricted** when every step leads to a node with a strictly smaller distance to node `n`. The path itself does not have to be the lightest one.

Return the number of restricted paths from node 1 to node `n`. The count can be large, so return it modulo `10^9 + 7`.

<figure data-figure="question"></figure>

## Constraints

- `2 <= n <= 2 * 10^4`
- `n - 1 <= edges.length <= 4 * 10^4`
- `edges[i]` has exactly three numbers: `[u, v, w]`
- `1 <= u, v <= n` and `u != v`
- `1 <= w <= 10^5`
- Each pair of nodes is joined by at most one edge.
- The graph is connected.
