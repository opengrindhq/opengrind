You have a binary matrix with `n` rows and `m` columns. Each cell holds 0 or 1. You are also given an integer `k`.

A column toggle flips every cell in one column: each 0 becomes 1 and each 1 becomes 0. You must make exactly `k` column toggles. Each toggle may pick any column, and the same column may be picked again and again.

Return the largest number of rows that are entirely 1 after the `k` toggles.

## Constraints

- `1 <= n <= 10,000`
- `1 <= m <= 20`
- `0 <= k <= 10^9`
- Each cell is 0 or 1.
