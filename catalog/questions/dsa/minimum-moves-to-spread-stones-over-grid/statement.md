A 3 by 3 grid holds exactly 9 stones. Cell `(r, c)` is the cell in row `r` and column `c`, counting from 0, and it holds `grid[r][c]` stones. Several stones can share a cell.

In one move you take a single stone out of its cell and put it into a cell that shares a side with it. Each move carries one stone one cell.

Return the fewest moves needed so that every cell ends up with exactly one stone.

## Constraints

- `grid.length == 3` and `grid[i].length == 3`
- `0 <= grid[i][j] <= 9`
- The stones in the grid add up to 9.
