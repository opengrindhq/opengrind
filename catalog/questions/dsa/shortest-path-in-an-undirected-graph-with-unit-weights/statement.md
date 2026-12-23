You have an undirected graph with `n` vertices, numbered 0 to `n - 1`. Each entry `[u, v]` in `edges` joins vertices `u` and `v`. You can walk an edge in either direction, and every edge has length 1.

Return a list where entry `i` is the length of the shortest path from vertex 0 to vertex `i`. The entry for vertex 0 is 0. If no path reaches a vertex, its entry is -1.

An edge may appear more than once, and an edge may join a vertex to itself.

The picture shows the fourth example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 10^4`
- `0 <= edges.length <= 1.5 * 10^4`
- `edges[i]` holds two integers, `u` and `v`
- `0 <= u, v < n`
