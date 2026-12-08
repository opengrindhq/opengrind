You receive `queries`, a list of `Q` queries. Each query is a list `[A, B, K]` of three integers where `A <= B`.

For each query, look for the least integer `P` between `A` and `B` (both included) at which the stretch from `A` through `P` holds `K` or more primes. Here a prime is a whole number above 1 whose only divisors are 1 and the number itself. If no `P` in that span works, the answer for the query is -1.

Return one answer per query, in the same order as the queries.

## Constraints

- `1 <= Q <= 100,000`, where `Q` is the number of queries
- `1 <= A <= B <= 1,000,000`
- `1 <= K <= 1,000,000`