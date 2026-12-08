Every positive integer can be written as a sum of powers of two. For `n`, take the fewest powers of two that add up to `n`. That choice is unique, and listing those powers in increasing order gives a 0-indexed array `powers`.

You are given `queries`. Each query is a pair `[left, right]`. For each query, multiply together every value `powers[j]` with `left <= j <= right`.

Return one answer per query, in the same order. Each answer is taken modulo `10^9 + 7`.

## Constraints

- `1 <= n <= 10^9`
- `1 <= queries.length <= 10^5`
- `0 <= left <= right < powers.length`
