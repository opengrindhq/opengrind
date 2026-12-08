A palindrome reads the same forwards and backwards. A palindrome never starts with a 0.

You are given an array `queries` and a positive integer `intLength`. For each query `k`, find the `k`-th smallest positive palindrome that has exactly `intLength` digits. If there are fewer than `k` such palindromes, the answer for that query is -1.

Return an array with one answer per query, in the same order as `queries`.

## Constraints

- `1 <= queries.length <= 5 * 10^4`
- `1 <= queries[i] <= 10^9`
- `1 <= intLength <= 15`
