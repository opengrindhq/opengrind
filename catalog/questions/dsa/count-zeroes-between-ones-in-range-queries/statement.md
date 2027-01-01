You get a list `nums` that holds only 0s and 1s, and a list of queries. Positions count from 0. Each query `[l, r]` is the range of positions from `l` to `r`, both ends included.

For each query, count the zeroes in its range that have a 1 somewhere to their left and a 1 somewhere to their right. Both 1s must be inside the same range. They don't have to be next to the zero.

A range with fewer than two 1s gives 0. Queries can repeat and come in any order.

Return one count per query, in the order of the queries.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 10^5`
- Each `nums[i]` is 0 or 1.
- `1 <= queries.length <= 10^5`
- Each query is `[l, r]` with `0 <= l <= r < nums.length`.
