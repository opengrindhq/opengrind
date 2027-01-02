You have a binary matrix with `n` rows and `m` columns, where every cell is 0 or 1. You also have an integer `k`.

A **column toggle** flips every cell in one column: each 0 becomes 1 and each 1 becomes 0. You must make exactly `k` toggles. You may toggle the same column more than once.

Return the largest number of rows that can be all ones after the `k` toggles. If no row can be, return 0.

The picture shows example 4.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 10,000`
- `1 <= m <= 20`
- `0 <= k <= 10^9`
- Each cell is 0 or 1.
