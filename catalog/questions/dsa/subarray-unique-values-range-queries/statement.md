You are given an array `nums` and a list of queries. Each query is a pair `[l, r]` of indices into `nums`, with `l <= r`.

For each query, look only at the values at positions `l` through `r`, both included. Return `true` if all of those values are different, and `false` if any value appears twice in that range.

Return one answer per query, in the same order as the queries.

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= queries.length <= 10^5`
- `0 <= nums[i] <= 10^9`
- `0 <= l <= r < nums.length` for every query `[l, r]`
