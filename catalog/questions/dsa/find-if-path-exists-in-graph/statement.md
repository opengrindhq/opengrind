An undirected graph has `n` vertices, numbered from 0 to `n - 1`, and a list `edges` of pairs. Each pair `[u, v]` is an edge joining vertices `u` and `v`, and an edge can be followed in either direction.

Decide whether a route exists from the vertex `source` to the vertex `destination`, made of edges one after another. Return `true` if one exists and `false` if not. A vertex always has a route to itself.

## Constraints

- `1 <= n <= 2 * 10^5`
- `0 <= edges.length <= 2 * 10^5`
- `edges[i].length == 2`, and for every edge `[u, v]`, `0 <= u, v <= n - 1` with `u != v`
- No two edges join the same pair of vertices, in either order.
- `0 <= source, destination <= n - 1`
