A directed graph has `n` vertices, numbered from `0` to `n - 1`. Each edge `[u, v]` is a one-way road from vertex `u` to vertex `v`. Two vertices can have several roads between them, and a road can start and end at the same vertex.

A vertex `s` reaches a vertex `t` when you can follow the roads from `s` to `t`. Every vertex reaches itself.

Return the smallest vertex that reaches every vertex of the graph. If no vertex reaches all of them, return `-1`.

The picture below shows the fourth example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 10^5`
- `0 <= edges.length <= 2 * 10^5`
- Each edge is `[u, v]` with `0 <= u < n` and `0 <= v < n`.
