A magic square here is a 3 by 3 block of cells that holds each of the numbers 1 to 9 exactly once, and in which every row, every column and both main diagonals add up to the same total.

You are given a grid of whole numbers with `rows` rows and `cols` columns. Count the 3 by 3 blocks of the grid, taken from consecutive rows and columns, that are magic squares. Numbers in the grid may be bigger than 9, so a block can hold values that no magic square could use.

## Constraints

- `1 <= rows, cols <= 10`
- `0 <= grid[i][j] <= 15`
