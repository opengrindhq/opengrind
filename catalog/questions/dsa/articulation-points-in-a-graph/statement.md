An undirected graph has `n` vertices, numbered from `0` to `n - 1`. Edge `i` joins the vertices `edges[i][0]` and `edges[i][1]`. The graph may be disconnected. An edge may join a vertex to itself, and the same pair of vertices may appear in more than one edge.

Remove a vertex together with every edge that touches it. Find every vertex whose removal increases the number of connected components. A vertex that is alone in its component never qualifies, because removing it lowers the count.

Return the qualifying vertices in ascending order. If no vertex qualifies, return `[-1]`.

## Constraints

- `1 <= n <= 10^4`
- `1 <= edges.length <= 10^4`
- `0 <= edges[i][0], edges[i][1] <= n - 1`
