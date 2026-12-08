You get `properties`, a grid of `n` rows with `m` values in each row, and a number `k`. Two different rows overlap by the count of distinct values they both contain. A value that appears more than once in one row counts once.

Join two rows when they overlap by at least `k`. A row can be joined to any other row, and two rows can also be connected through a chain of joins.

Return the number of groups of rows. Two rows are in the same group when a chain of joins connects them.

## Constraints

- `1 <= n <= 100`
- `1 <= m <= 100`
- `1 <= properties[i][j] <= 100`
- `1 <= k <= m`
