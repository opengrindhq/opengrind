Start with an array `nums` of integers and a list of queries. Each query is `[l, r, k, v]`.

Run the queries in the given order. For each query, set `idx` to `l`. While `idx` is at most `r`, replace `nums[idx]` with `nums[idx] * v` modulo 1000000007, then add `k` to `idx`.

After all queries have run, return the bitwise XOR of every value in `nums`.

## Constraints

- `1 <= nums.length <= 10000`
- `0 <= nums[i] <= 10^9`
- `1 <= queries.length <= 10000`
- Each query is `[l, r, k, v]`, with `0 <= l <= r < nums.length`
- `1 <= k <= nums.length`
- `1 <= v <= 100000`
