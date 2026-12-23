A directed graph has `n` vertices, numbered from `0` to `n - 1`. Each entry `edges[i] = [u, v, w]` is a one-way edge from vertex `u` to vertex `v` with weight `w`. The graph has no cycles.

The length of a path is the sum of the weights of its edges. The distance to a vertex is the length of the shortest path from vertex `0` to it.

Return a list of `n` integers, where item `v` is the distance to vertex `v`. The distance to vertex `0` is `0`. If no path from vertex `0` reaches a vertex, its distance is `-1`.

The picture shows the fourth example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 5 * 10^4`
- `0 <= edges.length <= 5 * 10^4`, so the list can be empty.
- `0 <= u, v <= n - 1` and `u != v` for each edge `[u, v, w]`
- `1 <= w <= 10^4`, and every `w` is an integer
- Two edges can join the same pair of vertices, in the same direction.
