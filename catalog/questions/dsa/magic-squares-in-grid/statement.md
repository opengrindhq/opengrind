A **magic square** here is a 3 by 3 block of numbers where:

- each number from 1 to 9 appears exactly once, and
- every row, every column and both diagonals add up to the same total.

You are given a grid of integers with `rows` rows and `cols` columns. Return how many 3 by 3 blocks of the grid are magic squares.

A block is three rows next to each other and three columns next to each other. Blocks may overlap, and each one counts on its own. The grid may hold 0 and numbers above 9. If it has fewer than three rows or columns, return 0.

<figure data-figure="question"></figure>

## Constraints

- `1 <= rows, cols <= 10`
- `0 <= grid[i][j] <= 15`
