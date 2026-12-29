You get a list of integers, `nums`, and a list of queries. Each query is a pair `[l, r]`. It names a window of the list: the entries from index `l` to index `r`, both included.

For each query, look at the different values in its window and find the two that are closest. The answer is their difference, which is always positive.

If every entry in the window holds the same value, the answer is -1.

Return one answer for each query, in the order the queries were given.

<figure data-figure="question"></figure>

## Constraints

- `2 <= nums.length <= 10^5`
- `1 <= nums[i] <= 100`
- `1 <= queries.length <= 2 * 10^4`
- Each query `[l, r]` has `0 <= l < r < nums.length`.
