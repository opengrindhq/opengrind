You are given a grid `matrix` of 0s and 1s with `m` rows and `n` columns. Choose any set of columns, possibly none, and flip them. Flipping a column turns every 0 in it into 1 and every 1 into 0, in all the rows.

<figure data-figure="question"></figure>

A row counts if, after the flips, all its values are the same: all 0s or all 1s. Some counted rows may be all 0s while others are all 1s.

Return the largest number of rows that can count at the same time.

## Constraints

- `1 <= m, n <= 300`
- `matrix[i][j]` is either `0` or `1`.
