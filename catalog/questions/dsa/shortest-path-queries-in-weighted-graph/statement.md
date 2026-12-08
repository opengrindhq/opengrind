You are given a weighted, undirected graph with `vertices` vertices, numbered from 1 to `vertices`, and a list of edges. Edge `[u, v, w]` joins vertices `u` and `v` in both directions and costs `w`. Two vertices may be joined by more than one edge, and an edge may join a vertex to itself.

You are also given a list of queries. Each query `[u, v]` asks for the least total cost of a path from `u` to `v`, where the cost of a path is the sum of the weights of its edges. If no path exists, the answer is -1. A vertex is at cost 0 from itself.

Return one answer per query, in the same order as the queries.

## Constraints

- `1 <= vertices <= 100`
- `1 <= edges.length <= 5000`
- each edge is `[u, v, w]` with `1 <= u, v <= vertices` and `1 <= w <= 10^6`
- `1 <= queries.length <= 10^5`
- each query is `[u, v]` with `1 <= u, v <= vertices`
