You are given a connected undirected graph with `n` vertices, numbered 0 to `n - 1`, and a list of edges. Each edge `[u, v, w]` joins vertices `u` and `v` and has weight `w`. Two edges may join the same pair of vertices.

A spanning tree is a set of `n - 1` edges that connects every vertex without forming a cycle. Its cost is the sum of its edge weights. The minimum spanning tree is a spanning tree with the smallest cost.

Return the smallest cost of a spanning tree whose cost is strictly greater than the cost of the minimum spanning tree. If no spanning tree costs more than the minimum, return -1.

## Constraints

- `2 <= n <= 300`
- `n - 1 <= edges.length <= 2000`
- Each edge is `[u, v, w]` with `0 <= u, v < n`, `u != v`, and `0 <= w <= 10^4`
- The graph is connected
