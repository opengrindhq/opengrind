You get a grid of 0s and 1s with `m` rows and `n` columns, given as `matrix`, and an integer `num_select`.

Pick exactly `num_select` different columns. A row is covered when every 1 in it lies in a picked column. A row with no 1s is always covered.

Return the largest number of rows that such a choice of columns can cover.

<figure data-figure="question"></figure>

## Constraints

- `1 <= m, n <= 12`
- Each entry of `matrix` is 0 or 1.
- `1 <= num_select <= n`
