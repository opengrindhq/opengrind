There are n cities, numbered 0 to n - 1, joined by n - 1 roads. Each road joins two different cities. Any city can reach any other one, and between any two cities there is exactly one path of roads.

City i has a Pokemon type, types[i].

Each query gives two cities u and v. Walk the path from u to v, including both ends. Count the distinct types on that path: a type that appears on several cities of the path counts once. Every query is separate.

Return one count per query, in the same order as the queries.

## Constraints

- `2 <= n <= 10^4`
- `1 <= len(queries) <= 10^5`
- `1 <= types[i] <= 10^9`
- Each road is `[x, y]` with `0 <= x, y < n` and `x != y`, and the roads form a tree.
- Each query is `[u, v]` with `0 <= u, v < n`.
