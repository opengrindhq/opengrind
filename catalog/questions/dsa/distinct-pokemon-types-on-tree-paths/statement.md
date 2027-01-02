There are `n` cities, numbered 0 to `n - 1`, joined by `n - 1` two-way roads. Between any two cities there is exactly one path. City `i` has one Pokemon type, `types[i]`.

Each query `[u, v]` asks about the path from city `u` to city `v`, with both of them included. Count the different types on that path. A type that several of its cities share counts once. When `u` and `v` are the same city, the path is that city alone.

Return one count for each query, in the order the queries are given.

<figure data-figure="question"></figure>

## Constraints

- `2 <= n <= 10^4`
- `1 <= len(queries) <= 10^5`
- `1 <= types[i] <= 10^9`
- Each road is `[x, y]` with `0 <= x, y < n` and `x != y`, and the roads form a tree.
- Each query is `[u, v]` with `0 <= u, v < n`.
