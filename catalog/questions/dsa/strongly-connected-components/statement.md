A directed graph has `n` vertices, numbered `0` to `n - 1`. Each entry `[a, b]` in `edges` is a one-way edge from vertex `a` to vertex `b`.

Two vertices are in the same strongly connected component when each can reach the other by following edges in their direction. Every vertex is in exactly one component. A vertex that shares a component with no other is a component of its own.

Return the number of strongly connected components.

The picture shows the fourth example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 5000`
- `0 <= edges.length <= 10^5`
- `0 <= a, b <= n - 1` for each edge
- An edge can lead from a vertex to itself, and an edge can appear more than once.
