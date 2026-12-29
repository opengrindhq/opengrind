You are given an undirected graph with `n` nodes, numbered 1 to `n`, and a list of edges. Edge `[u, v]` joins nodes `u` and `v` in both directions. No edge joins a node to itself, and no pair of nodes is joined twice.

Three different nodes form a connected trio when every pair among them is joined by an edge. The degree of a trio is the number of edges with exactly one end inside the trio. Edges with both ends inside the trio, or with neither end inside, don't count.

<figure data-figure="question"></figure>

Report the lowest degree among the trios in the graph. If the graph has no trio, the answer is -1.

## Constraints

- `2 <= n <= 400`
- `1 <= edges.length <= n * (n - 1) / 2`
- `edges[i].length == 2`
- `1 <= u, v <= n` and `u != v` for every edge `[u, v]`
- No pair of nodes appears in `edges` more than once
