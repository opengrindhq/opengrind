There are `n` cities in a row, numbered `0` to `n - 1`. At the start, each city before the last has a one-way road to the city right after it.

You are given `queries`, where `queries[i] = [u, v]` adds a one-way road from city `u` to city `v`. The roads are added in order, and each one stays.

After each new road, find the fewest roads you must take to travel from city `0` to city `n - 1`. Return these numbers as a list, one per query, in the same order.

No two new roads cross. Roads `[a, b]` and `[c, d]` would cross if `a < c < b < d`. One road may lie inside another, and two roads may share an end.

The picture shows the first example, with all three of its new roads.

<figure data-figure="question"></figure>

## Constraints

- `3 <= n <= 10^5`
- `1 <= queries.length <= 10^5`
- `queries[i].length == 2`
- `0 <= u < v < n` and `v - u >= 2` for every query `[u, v]`
- No road is added twice.
- No two queries cross.
