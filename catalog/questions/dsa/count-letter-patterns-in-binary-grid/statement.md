Count the letters H, I and T in a grid of 0s and 1s. The grid is given as a list of rows.

Each letter is a block of 3 by 3 cells. Read row by row from the top, the three shapes are:

- H: `101`, `111`, `101`
- I: `111`, `010`, `111`
- T: `111`, `010`, `010`

The picture below shows the first example's grid and the three shapes.

<figure data-figure="question"></figure>

A matching block counts only if it stands alone. Look at the cells just outside its four sides: three above, three below, three to the left and three to the right. Each of these 12 cells that lies inside the grid must be 0. Cells outside the grid don't matter.

A cell that meets the block only at a corner may be 1. So two letters that meet only at a corner can both count.

Return a list of three counts: how many H, I and T blocks count, in that order. A grid with fewer than 3 rows or columns has no blocks, so its answer is `[0, 0, 0]`.

## Constraints

- `1 <= m, n <= 300`, where `m` is the number of rows and `n` is the number of columns
- Every row has the same length
- Every cell is 0 or 1
