You receive three inputs: an array `nums` of integers, an array `queries` of integers, and a value `x`. Indices start at 0.

For a query `q`, find the `q`th place where `nums` holds `x`, counting from the left, where the first place is 1. The answer for that query is the index of that place. If `x` appears fewer than `q` times, the answer for that query is -1.

Return one answer per query, in the same order as `queries`.

## Constraints
- `1 <= nums.length <= 10^5`
- `1 <= queries.length <= 10^5`
- `1 <= queries[i] <= 10^5`
- `1 <= nums[i] <= 10^4`
- `1 <= x <= 10^4`
