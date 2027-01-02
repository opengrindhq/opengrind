You are given a grid of integers with `m` rows and `n` columns. Each column has a width, which is the number of characters needed to write the widest entry in that column.

Writing an integer takes one character per digit. A negative number takes one more character for its minus sign. So `0` takes one character, and `-4` takes two.

<figure data-figure="question"></figure>

Return a list of `n` widths, one for each column, in column order.

## Constraints

- `1 <= m, n <= 100`
- Every row has `n` entries.
- `-10^9 <= grid[r][c] <= 10^9`
