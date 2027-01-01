You get `properties`, a grid of `n` rows with `m` integers in each row, and an integer `k`.

Two different rows are joined when they share at least `k` distinct values. A value that repeats within a row counts once.

Joins can chain. Two rows are in the same group when a chain of joins leads from one to the other. A row joined to no other row is a group of its own.

Return the number of groups.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 100`
- `1 <= m <= 100`
- `1 <= properties[i][j] <= 100`
- `1 <= k <= m`
