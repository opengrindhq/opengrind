You are given a graph of `vertices` vertices, numbered from 1 to `vertices`, and a list `edges`. An edge `[u, v, w]` joins vertices `u` and `v` with weight `w`, and it can be walked both ways. Two vertices may be joined by more than one edge, and an edge may join a vertex to itself.

You are also given a list `queries`. Each query `[u, v]` asks for the least cost of a path from `u` to `v`. The cost of a path is the sum of the weights of its edges. A vertex is at cost 0 from itself. If there is no path, the answer is `-1`.

Return one answer for each query, in the order of `queries`.

The picture shows the first example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= vertices <= 100`
- `1 <= edges.length <= 5000`
- each edge is `[u, v, w]` with `1 <= u, v <= vertices` and `1 <= w <= 10^6`
- `1 <= queries.length <= 10^5`
- each query is `[u, v]` with `1 <= u, v <= vertices`
