You have a grid of positive integers. Choose one or more cells so that:

- no two chosen cells are in the same row, and
- no two chosen cells hold the same value.

Your score is the sum of the chosen values. Return the largest score you can reach.

<figure data-figure="question"></figure>

A value can appear many times in the grid, in one row or in several, but you can choose it only once. A row may be left without a chosen cell. Two chosen cells may share a column.

## Constraints

- `1 <= grid.length, grid[i].length <= 10`
- `1 <= grid[i][j] <= 100`
- Every row has the same number of cells.
