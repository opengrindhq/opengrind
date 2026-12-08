You get an array `nums` of length `n` and a list of queries. Each query is a pair `[l, r]` that covers the indexes from `l` to `r`, both included.

A query can be used at most once. When it is used, every index it covers goes down by 0 or 1, and the choice is made separately for each index. A query can also be left unused. The array is a zero array when every value in it is 0.

Remove as many queries as you can, so that the queries left over can still turn `nums` into a zero array. Return that number. If `nums` cannot become a zero array even when every query is used, return -1.

## Constraints

- `1 <= nums.length <= 10^5`
- `0 <= nums[i] <= 10^5`
- `1 <= queries.length <= 10^5`
- Each query is `[l, r]` with `0 <= l <= r < nums.length`
