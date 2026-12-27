There are `n` nodes, numbered from 0 to `n - 1`. Each edge `[u, v, distance]` in `edge_list` joins nodes `u` and `v` in both directions. Two nodes may be joined by more than one edge.

Each query `[p, q, limit]` asks one thing. Is there a route from `p` to `q` where every edge has a distance strictly less than `limit`? Only the distance of each single edge matters, not the length of the whole route.

Return a list with one boolean for each query, in the order the queries are given: `true` if such a route exists, `false` if not.

The picture shows the first example.

<figure data-figure="question"></figure>

## Constraints

- `2 <= n <= 10^5`
- `1 <= edge_list.length <= 10^5`
- `1 <= queries.length <= 10^5`
- `0 <= u, v, p, q <= n - 1`
- `u != v` and `p != q`
- `1 <= distance, limit <= 10^9`
