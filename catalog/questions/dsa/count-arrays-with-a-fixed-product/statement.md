You get a list of queries. Each query is a pair `[n, k]`.

For each query, count the arrays of `n` positive integers whose product is `k`. Two arrays are different when some position holds a different number, so `[1, 6]` and `[6, 1]` count as two arrays.

Return one count for each query, in the same order as the queries. Each count is taken modulo `10^9 + 7`.

## Constraints

- `1 <= queries.length <= 10^4`
- `1 <= n <= 10^4` and `1 <= k <= 10^4` for every query `[n, k]`
