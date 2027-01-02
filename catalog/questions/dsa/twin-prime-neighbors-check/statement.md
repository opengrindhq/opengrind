A prime number is a whole number greater than 1 whose only divisors are 1 and itself.

You get a list of queries. For each query `n`, the answer is `true` if `n - 1` and `n + 1` are both prime, and `false` otherwise. It doesn't matter whether `n` itself is prime.

<figure data-figure="question"></figure>

Return the answers as a list of booleans, in the same order as the queries. The queries come in any order, and the same number can appear more than once.

## Constraints

- `1 <= queries.length <= 1000`
- `2 <= queries[i] <= 10^6`
