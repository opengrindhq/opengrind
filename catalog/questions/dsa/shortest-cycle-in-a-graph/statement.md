You are given an undirected graph with `n` vertices, numbered from `0` to `n - 1`. Each `edges[i] = [u, v]` is an edge between vertices `u` and `v`. The graph may be in several pieces, with no edge between them.

A **cycle** is a route along edges that ends at the vertex where it began and uses no edge twice. Its length is the number of edges it uses.

Return the length of the shortest cycle in the graph. If there is no cycle, return `-1`.

The picture shows the third example.

<figure data-figure="question"></figure>

## Constraints

- `2 <= n <= 1000`
- `1 <= edges.length <= 1000`
- `edges[i].length == 2`
- `0 <= edges[i][0], edges[i][1] < n`
- `edges[i][0] != edges[i][1]`
- There is at most one edge between any pair of vertices.
