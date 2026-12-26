An undirected graph has `n` vertices, numbered from `0` to `n - 1`. Edge `i` joins the vertices `edges[i][0]` and `edges[i][1]`. The graph is connected, so every vertex can reach every other vertex.

An edge is a bridge when removing it leaves some pair of vertices with no path between them.

Return every bridge. Write each one as a pair with the smaller vertex first. List the pairs in ascending order, by first vertex and then by second. If the graph has no bridges, return an empty list.

The picture shows the first example.

<figure data-figure="question"></figure>

## Constraints

- `2 <= n <= 10^4`
- `2 <= edges.length <= 10^4`
- `0 <= edges[i][0], edges[i][1] <= n - 1`
- `edges[i][0] != edges[i][1]`
- The same pair of vertices may appear in more than one edge.
- The graph is connected.
