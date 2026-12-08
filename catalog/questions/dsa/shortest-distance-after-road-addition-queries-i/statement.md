The cities are numbered `0` through `n - 1`. Each city `i` has a one-way road to city `i + 1`, for every `i` below `n - 1`. A trip from city `0` to city `n - 1` takes one step per road it uses.

You are given `queries`, where `queries[i] = [u, v]` adds a new one-way road from city `u` to city `v`. The queries are applied in order. After each one, report the fewest steps needed to travel from city `0` to city `n - 1`.

Return the answers as a list, one per query, in the same order.

## Constraints

- `3 <= n <= 500`
- `1 <= queries.length <= 500`
- `queries[i].length == 2`
- `0 <= queries[i][0] < queries[i][1] < n`, and `queries[i][1] - queries[i][0] >= 2`
- No road is added twice.
