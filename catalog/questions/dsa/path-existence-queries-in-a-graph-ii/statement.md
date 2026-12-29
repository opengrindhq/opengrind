There are `n` nodes, numbered from 0 to `n - 1`. Node `i` has the value `nums[i]`. The values are sorted in non-decreasing order, and they can repeat.

An edge joins two different nodes when their values differ by at most `max_diff`. Edges work in both directions.

You are given `queries`, where each query is a pair `[u, v]`. For each one, find the fewest edges on a path between node `u` and node `v`:

- If `u` equals `v`, the answer is `0`.
- If no path joins them, the answer is `-1`.

Return the answers in the same order as `queries`.

<figure data-figure="question"></figure>

## Constraints

- `2 <= n <= 10^5`, where `n` is the length of `nums`
- `0 <= nums[i] <= 10^9`
- `0 <= max_diff <= 10^9`
- `1 <= queries.length <= 10^5`
- `0 <= u, v < n` for every query
