You get a list of whole numbers, `nums`. For a window of the list, from index `l` to index `r` with both included, the window's minimum absolute difference is the smallest value of `|x - y|` over two entries `x` and `y` in the window that hold different values.

If every entry in the window holds the same value, there is no such pair, and the answer is -1.

You are also given a list of queries. Each query is `[l, r]`, and every query refers to the same `nums`. Return a list with one answer per query, in the same order as the queries.

## Constraints

- `2 <= nums.length <= 10^5`
- `1 <= nums[i] <= 100`
- `1 <= queries.length <= 2 * 10^4`
- Each query `[l, r]` has `0 <= l < r < nums.length`.
