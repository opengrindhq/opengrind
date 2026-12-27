You are given a graph with `n` nodes, numbered from `0` to `n - 1`, and a list `edges`. Each entry `[u, v]` is an edge that joins nodes `u` and `v`. An edge can be walked in either direction. No two nodes are joined twice, and no edge joins a node to itself. The graph may be in separate pieces, and some nodes may have no edges.

Return a walk that uses every edge exactly once. A walk is a list of nodes in which every two nodes next to each other are joined by an edge. It may start anywhere, end anywhere and visit a node more than once. If several walks work, return any of them.

If no walk uses every edge exactly once, return `[-1]`.

<figure data-figure="question"></figure>

## Constraints

- `2 <= n <= 100`
- `1 <= edges.length <= min(100, n * (n - 1) / 2)`
- Each `edges[i]` is `[u, v]` with `0 <= u, v <= n - 1` and `u != v`
