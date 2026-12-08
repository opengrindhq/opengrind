You are given a graph with `n` nodes, numbered from `0` to `n - 1`, and a list `edges`. Each entry `[u, v]` is an edge that joins nodes `u` and `v`, and it can be walked in either direction. No pair of nodes is joined twice, and no edge joins a node to itself.

Return a walk that uses every edge exactly once. A walk is a list of nodes in which each neighbouring pair is joined by an edge. The walk may visit a node many times. Any valid walk is accepted.

If no walk uses every edge exactly once, return `[-1]`.

## Constraints

- `2 <= n <= 100`
- `1 <= edges.length <= min(100, n * (n - 1) / 2)`
- Each `edges[i]` is `[u, v]` with `0 <= u, v <= n - 1` and `u != v`
