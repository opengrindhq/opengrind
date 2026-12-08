You are given an array `finish_times` of `n` integers, and `q` queries. Each query answers one question: what is the smallest value among the array entries from one index to another?

Each query is a pair `[l, r]`. Its answer is the smallest value among `finish_times[l]` through `finish_times[r]`, with both ends included.

Return one answer per query, in the same order as the queries.

## Constraints

- `1 <= n <= 10000`
- `1 <= q <= 10000`
- `1 <= finish_times[i] < 10^9`
- `0 <= l <= r < n`
