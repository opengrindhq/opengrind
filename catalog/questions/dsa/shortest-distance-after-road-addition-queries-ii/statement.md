Picture `n` cities in a row, labelled `0` through `n - 1`. At the start, every city before the last one has a one-way road to the city right after it.

Each query `[u, v]` adds one more one-way road, from city `u` to city `v`. The queries arrive one after another. Once a query is in place, find the fewest roads you must take to travel from the first city to the last one.

Return a list whose `i`-th value is that count once the first `i + 1` queries are in.

Two queries `[a, b]` and `[c, d]` cross when `a < c < b < d`. No two queries cross.

## Constraints

- `3 <= n <= 10^5`
- `1 <= queries.length <= 10^5`
- Each query has exactly two values, `u` and `v`, with `0 <= u < v < n` and `v - u >= 2`
- No road is added twice
- No two queries cross
