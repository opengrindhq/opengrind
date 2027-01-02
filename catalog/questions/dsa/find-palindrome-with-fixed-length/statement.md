A palindrome reads the same forwards and backwards. It never starts with a 0.

You are given an array `queries` and a positive integer `intLength`. For each query `k`, find the `k`-th smallest positive palindrome with exactly `intLength` digits. Counting starts at 1, so `k = 1` asks for the smallest. If there are fewer than `k` such palindromes, the answer for that query is -1.

Return an array with one answer per query, in the same order as `queries`.

<figure data-figure="question"></figure>

## Constraints

- `1 <= queries.length <= 5 * 10^4`
- `1 <= queries[i] <= 10^9`
- `1 <= intLength <= 15`
