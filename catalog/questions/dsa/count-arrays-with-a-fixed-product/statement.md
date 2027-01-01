You get a list of queries. Each query is a pair `[n, k]`.

For each query, count the arrays of exactly `n` positive integers whose product is `k`. Order matters: `[1, 6]` and `[6, 1]` are two different arrays. A number may appear more than once, and `1` is allowed.

Return one count for each query, in the same order as the queries. Each count can be very large, so return it modulo `10^9 + 7`.

<figure data-figure="question"></figure>

## Constraints

- `1 <= queries.length <= 10^4`
- `1 <= n <= 10^4` and `1 <= k <= 10^4` for every query `[n, k]`
