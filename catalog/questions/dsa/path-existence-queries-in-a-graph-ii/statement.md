There are `n` nodes numbered from 0 to `n - 1`, where `n` is the length of `nums`. Node `i` has the value `nums[i]`, and the values are sorted in non-decreasing order.

Two nodes are joined by an undirected edge when their values differ by at most `max_diff`. Two nodes are connected when a chain of edges joins them.

You are given `queries`. Each query is a pair `[u, v]`. For each query, return the fewest edges on a path from node `u` to node `v`. If no path exists, return `-1`. If `u` equals `v`, return `0`.

Return one answer per query, in the same order as `queries`.

## Constraints

- `2 <= n <= 10^5`
- `0 <= nums[i] <= 10^9`
- `nums` is sorted in non-decreasing order
- `0 <= max_diff <= 10^9`
- `1 <= queries.length <= 10^5`
- `0 <= u, v < n` for every query
