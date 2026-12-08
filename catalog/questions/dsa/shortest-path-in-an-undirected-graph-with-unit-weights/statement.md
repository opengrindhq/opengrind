You have an undirected graph with `n` vertices, numbered 0 to n-1, given as a list `edges`. Each entry `[u, v]` is an edge joining vertices `u` and `v`. Every edge has length 1, and you can walk an edge in either direction.

Find the length of the shortest path from vertex 0 to each vertex. Return a list where entry `i` is the shortest distance to vertex `i`. The distance to vertex 0 is 0. If a vertex cannot be reached from vertex 0, its entry is -1.

Edges may repeat, and an edge may join a vertex to itself. Neither changes any distance.

## Constraints

- `1 <= n <= 10^4`
- `0 <= edges.length <= 10^4`
- `0 <= edges[i][0], edges[i][1] < n`
