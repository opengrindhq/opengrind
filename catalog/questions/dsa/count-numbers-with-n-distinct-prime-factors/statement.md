Each query gives three integers, `A`, `B` and `N`. Answer every query separately.

For one query, count the integers `x` with `A <= x <= B` that have exactly `N` distinct prime factors. A prime that divides `x` several times counts once. For example, `12 = 2 * 2 * 3` has two distinct prime factors, and `1` has none.

Return one count per query, in the same order as the queries.

The input is three lists of the same length: query `i` is `lows[i]`, `highs[i]` and `counts[i]`.

## Constraints

- `1 <= Q <= 10000`, where `Q` is the number of queries
- `1 <= A <= B <= 10000` for every query
- `1 <= N <= 10` for every query
