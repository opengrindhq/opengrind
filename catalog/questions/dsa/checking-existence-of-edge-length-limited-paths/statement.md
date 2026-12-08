You are given `n` nodes, numbered from 0 to `n - 1`, and a list of edges. Each edge is `[u, v, distance]`. It joins nodes `u` and `v` in both directions, and it has the given distance. Two nodes may be joined by more than one edge.

You are also given a list of queries. Each query is `[p, q, limit]`. It asks whether there is a route from `p` to `q` in which every edge used has a distance strictly less than `limit`.

Return one boolean for each query, in the same order as the queries. The answer is `true` when such a route exists, and `false` otherwise.

## Constraints
- 2 <= `n` <= 10^5
- 1 <= the number of edges <= 10^5
- 1 <= the number of queries <= 10^5
- Each edge has three values `[u, v, distance]`, with 0 <= `u`, `v` <= `n - 1` and `u` != `v`.
- Each query has three values `[p, q, limit]`, with 0 <= `p`, `q` <= `n - 1` and `p` != `q`.
- 1 <= `distance`, `limit` <= 10^9
