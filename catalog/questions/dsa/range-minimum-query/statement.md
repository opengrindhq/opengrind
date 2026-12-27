You are given a list `finish_times` of `n` integers and a list of `q` queries. Each query is a pair `[l, r]` of indexes.

The answer to a query is the smallest value among `finish_times[l]` through `finish_times[r]`. Both ends are included.

<figure data-figure="question"></figure>

Return one answer per query, in the same order as the queries. The list never changes between queries. Values may repeat, and so may queries.

## Constraints

- `1 <= n <= 10000`
- `1 <= q <= 10000`
- `1 <= finish_times[i] < 10^9`
- `0 <= l <= r < n`
