You are given an array `nums` of `n` integers. Repeat it forever to get an infinite array: `nums[0]`, `nums[1]`, ..., `nums[n - 1]`, then the same values again, and so on. Positions in the infinite array start at 1, so position 1 holds `nums[0]`.

You are also given a list of queries. Each query is a pair `[L, R]`. Its answer is the sum of the infinite array from position `L` to position `R`, both included, modulo `1000000007`.

<figure data-figure="question"></figure>

Return the answers in the same order as the queries.

## Constraints

- `1 <= nums.length <= 10^5`
- `0 <= nums[i] <= 10^9`
- `1 <= queries.length <= 10^5`
- `1 <= L <= R <= 10^9` for every query `[L, R]`
