You get a list of integers `nums`, a list of integers `queries`, and an integer `x`.

Each query `q` asks for one copy of `x` in `nums`, counting copies from the left. Query 1 asks for the first copy, query 2 for the second, and so on. The answer is the index of that copy. If `nums` holds fewer than `q` copies of `x`, the answer is -1.

Return one answer for each query, in the same order as `queries`. Queries can come in any order and can repeat. Indices start at 0.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= queries.length <= 10^5`
- `1 <= queries[i] <= 10^5`
- `1 <= nums[i] <= 10^4`
- `1 <= x <= 10^4`
