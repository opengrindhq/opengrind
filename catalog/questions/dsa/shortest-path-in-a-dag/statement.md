A directed graph has `n` vertices, numbered from `0` to `n - 1`. The graph has no cycles. Edge `i` goes from `edges[i][0]` to `edges[i][1]`, and it has weight `edges[i][2]`.

Find the shortest distance from vertex `0` to every vertex. The distance is the smallest total weight of a path that starts at vertex `0` and follows the edges in their direction. The distance to vertex `0` itself is `0`. If a vertex cannot be reached from vertex `0`, its distance is `-1`.

Return the distances in order of vertex number.

## Constraints

- `1 <= n <= 5 * 10^4`
- `0 <= edges.length <= 5 * 10^4`
- `0 <= edges[i][0], edges[i][1] <= n - 1`
- `1 <= edges[i][2] <= 10^4`
- The graph has no cycles.
