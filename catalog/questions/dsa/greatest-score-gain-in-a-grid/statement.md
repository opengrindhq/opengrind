You have an `m` by `n` grid of positive whole numbers. Cell `(i, j)` holds `grid[i][j]`, with row 0 at the top and column 0 at the left.

You may move from a cell to any other cell whose row number is at least the current row and whose column number is at least the current column. So a move goes down, right, or both, and the two cells do not need to be next to each other. A move from a cell holding `c1` to a cell holding `c2` scores `c2 - c1`.

Pick any cell to start in and make at least one move. The total score of your moves is the sum of their scores.

Return the highest total score you can get.

## Constraints

- `2 <= m, n <= 1000`
- `4 <= m * n <= 10^5`
- `1 <= grid[i][j] <= 10^5`
