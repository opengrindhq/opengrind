You get a tree with `n` vertices, numbered from 0 to `n - 1`. Its `n - 1` edges come as `edges`, where each edge `[a, b]` joins vertices `a` and `b`. Vertex `i` holds a coin when `coins[i]` is 1, and holds no coin when it is 0.

You may start on any vertex. After that you may repeat these two actions in any order:
- Collect every coin on a vertex that is at most two edges away from your current vertex.
- Walk along one edge to a neighbouring vertex.

Return the fewest edges you must walk so that every coin gets collected and you end on the vertex where you started. An edge you walk twice counts twice.

## Constraints

- `n == coins.length`
- `1 <= n <= 3 * 10^4`
- Each `coins[i]` is 0 or 1.
- `edges.length == n - 1`, and each edge `[a, b]` has `0 <= a, b < n` with `a != b`.
- The edges form a tree: they connect every vertex and create no cycle.
