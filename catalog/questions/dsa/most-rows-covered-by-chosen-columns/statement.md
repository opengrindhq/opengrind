You get a grid of 0s and 1s with `m` rows and `n` columns, given as `matrix`, and an integer `num_select`.

Pick exactly `num_select` different columns. A row counts as covered when every column that holds a 1 in that row is one of the picked columns. A row with no 1s at all is always covered.

Return the largest number of rows that a choice of `num_select` columns can cover.

## Constraints

- `1 <= m, n <= 12`
- Each entry of `matrix` is 0 or 1.
- `1 <= num_select <= n`
