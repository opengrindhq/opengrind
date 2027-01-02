You get a square `grid` with `n` rows and `n` columns, where `n` is odd. Each cell holds 0, 1 or 2.

Some cells make up a letter Y:

- the diagonal from the top-left corner down to the centre cell,
- the diagonal from the top-right corner down to the centre cell,
- the centre column, from the centre cell down to the bottom row.

Every other cell is background.

<figure data-figure="question"></figure>

The letter is written on the grid when all three of these hold:

- all the letter's cells hold the same value,
- all the background cells hold the same value,
- those two values are different.

In one change you can set any single cell to 0, 1 or 2. Return the smallest number of changes that writes the letter on the grid. Return 0 if it is already there.

## Constraints

- `3 <= n <= 49`, and `n` is odd
- `grid` has `n` rows of `n` values each
- `0 <= grid[r][c] <= 2`
