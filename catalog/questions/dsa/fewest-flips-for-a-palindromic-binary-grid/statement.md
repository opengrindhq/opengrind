You have a grid `grid` of 0s and 1s, with `m` rows of `n` cells each. One flip changes a single cell from 0 to 1, or from 1 to 0.

Flip cells until all three rules hold:

- Every row reads the same from left to right as from right to left.
- Every column reads the same from top to bottom as from bottom to top.
- The number of 1s in the whole grid is a multiple of 4. Zero counts as a multiple of 4.

Return the fewest flips needed. It can always be done, since a grid of all 0s meets the three rules.

<figure data-figure="question"></figure>

## Constraints

- `1 <= m * n <= 2 * 10^5`
- `m == grid.length`
- `n == grid[i].length`
- `0 <= grid[i][j] <= 1`
