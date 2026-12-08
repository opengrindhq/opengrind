You are given a grid with `m` rows and `n` columns. A diagonal here is a line of cells that starts in the top row or the left column and steps one row down and one column right until it reaches the edge of the grid.

For a cell `(r, c)`, the cells of its diagonal that lie above and to the left of it form one side, and the cells below and to the right of it form the other side. The cell itself is not counted on either side.

Let `up` be the number of distinct values on the side above and to the left, and let `down` be the number of distinct values on the side below and to the right. The answer for the cell is the absolute difference of `up` and `down`.

Return the grid of answers, with the same size as the input.

## Constraints

- `1 <= m, n <= 50`, where `m` is the number of rows and `n` is the number of columns
- `1 <= grid[i][j] <= 50`
