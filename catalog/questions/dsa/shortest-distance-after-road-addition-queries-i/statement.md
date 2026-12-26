There are `n` cities, numbered `0` to `n - 1`. At the start, each city `i` before the last has a one-way road to city `i + 1`. Taking one road is one step.

You are given `queries`, where `queries[i] = [u, v]` adds a one-way road from city `u` to city `v`. The roads are added in order, and each one stays.

After each new road, find the fewest steps from city `0` to city `n - 1`. Return these numbers as a list, one per query, in the same order.

The picture shows the first example, with both of its new roads.

<figure data-figure="question"></figure>

## Constraints

- `3 <= n <= 500`
- `1 <= queries.length <= 500`
- `queries[i].length == 2`
- `0 <= queries[i][0] < queries[i][1] < n`, and `queries[i][1] - queries[i][0] >= 2`
- No road is added twice.
