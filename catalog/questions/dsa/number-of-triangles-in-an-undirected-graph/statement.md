You are given an undirected graph with `V` vertices, numbered from 0 to `V - 1`. It is given as a `V` by `V` adjacency matrix `adj`, where `adj[i][j]` is 1 when there is an edge between vertex `i` and vertex `j`, and 0 when there is not.

A triangle is three different vertices that are all joined to each other. Return the number of triangles in the graph. A triangle is a set of three vertices, so count each set once, in whatever order you list its vertices.

A diagonal entry, `adj[i][i]`, may be 1. That is a loop on one vertex, and a loop never counts toward a triangle.

## Constraints

- `1 <= V <= 100`
- Each `adj[i][j]` is 0 or 1
- `adj[i][j] == adj[j][i]` for all `i` and `j`
