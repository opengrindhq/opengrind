You are given `matrix`, a grid in which every cell is `0` or `1`.

A square block is a square of cells that are all `1`. A single `1` is a block of side 1. Four `1`s in a 2 by 2 square make a block of side 2, and so on. Blocks may overlap, and each one counts.

Return the number of square blocks in the grid, of every size. If there are none, return 0.

The picture below shows three of the blocks in the third example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= matrix.length <= 300`
- `1 <= matrix[0].length <= 300`
- every row of `matrix` has the same length
- `matrix[i][j]` is `0` or `1`
