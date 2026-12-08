A connected, undirected graph has `n` nodes, numbered from `0` to `n - 1`. Each edge is a list `[u, v, w]`: it joins nodes `u` and `v` and has weight `w`. Two nodes are joined by at most one edge, and no edge joins a node to itself.

Choose some of the edges so that every node is still connected to every other node, and the chosen edges form no loop. Such a set is a spanning tree. Return the smallest total weight that any spanning tree of this graph can have.

## Constraints

- `2 <= n <= 10^3`
- The number of edges `E` satisfies `n - 1 <= E <= 10^4`.
- `1 <= w <= 10^5` for every edge weight.
- The graph is connected.
