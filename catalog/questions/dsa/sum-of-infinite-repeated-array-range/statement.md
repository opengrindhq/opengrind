You are given an array `nums` of length `n`. Picture the array repeated forever, one copy after another, so the infinite array starts `nums[0]`, `nums[1]`, ..., `nums[n-1]`, then the same values again, and so on. Positions in the infinite array start at 1.

You are also given queries. Each query is a pair `[L, R]`. For it, return the sum of the infinite array from position `L` to position `R`, both included. Reduce each answer modulo `1000000007`, and return the answers in the same order as the queries.

## Constraints

- `1 <= nums.length <= 10^5`
- `0 <= nums[i] <= 10^9`
- `1 <= queries.length <= 10^5`
- `1 <= L <= R <= 10^9` for every query `[L, R]`
