You get a binary array `nums`, which holds only 0s and 1s, and a list of queries. Each query is a range `[l, r]` of positions, both ends included.

For each query, count the zeroes inside its range that have a 1 inside the same range somewhere to their left and a 1 somewhere to their right. Zeroes before the first 1 in the range, and zeroes after the last 1 in the range, do not count.

Return one count per query, in the same order as the queries.

## Constraints

- `1 <= nums.length <= 10^5`
- Each `nums[i]` is 0 or 1.
- `1 <= queries.length <= 10^5`
- Each query is `[l, r]` with `0 <= l <= r < nums.length`.
