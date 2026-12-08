You have a grid with two rows and some number of columns. `grid[0][j]` is the top coin in column `j`, and `grid[1][j]` is the bottom coin in that column. Each coin has a value.

Pick some of the coins so that no two picked coins touch. Two coins touch when they sit next to each other in any of the eight directions: left, right, up, down, or diagonally.

Return the largest total value you can pick. Picking no coins is allowed, so the answer is never negative.

## Constraints

- `grid.length` is 2
- `1 <= grid[0].length <= 10^5`, and both rows have the same length
- `0 <= grid[i][j] <= 10^4`
- The answer is at most 500,000,000, so it fits in a 32-bit integer.
