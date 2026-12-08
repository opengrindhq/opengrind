An undirected graph has `n` nodes, labelled from 1 to `n`. Every node can reach every other node. Each edge `[u, v, w]` joins nodes `u` and `v` and has weight `w`.

Let `d(x)` be the smallest total weight of any walk from node `x` to node `n`. The total weight of a walk is the sum of the weights of its edges.

A path from node 1 to node `n` is a sequence of nodes in which each consecutive pair is joined by an edge. It is restricted when `d` falls at every step along it: each node on the path is strictly farther from node `n` than the node after it.

Return how many restricted paths there are from node 1 to node `n`. The count can be large, so return it modulo `10^9 + 7`.

## Constraints

- `2 <= n <= 2 * 10^4`
- `n - 1 <= edges.length <= 4 * 10^4`
- `edges[i]` has exactly three numbers: `[u, v, w]`
- `1 <= u, v <= n` and `u != v`
- `1 <= w <= 10^5`
- Each pair of nodes is joined by at most one edge.
- The graph is connected.
