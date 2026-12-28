You are given an array of integers `nums` and a list of queries. Each query is a pair `[l, r]` of indices into `nums`, counted from 0, with `l <= r`.

For each query, look only at the values at positions `l` through `r`, both included. The answer is `true` if those values are all different, and `false` if any value appears more than once in that range.

Return the answers in the same order as the queries.

The picture below shows the fourth example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= queries.length <= 10^5`
- `0 <= nums[i] <= 10^9`
- `0 <= l <= r < nums.length` for every query `[l, r]`
