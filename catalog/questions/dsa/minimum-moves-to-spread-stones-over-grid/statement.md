A 3 by 3 grid holds exactly 9 stones. Rows and columns count from 0, and cell `(r, c)` holds `grid[r][c]` stones. A cell can hold several stones or none.

In one move, you take one stone and put it in a cell that shares a side with its own.

Return the fewest moves needed so that every cell holds exactly one stone. If every cell already does, return 0.

The picture shows the fourth example at the start, beside the goal.

<figure data-figure="question"></figure>

## Constraints

- `grid.length == 3` and `grid[i].length == 3`
- `0 <= grid[i][j] <= 9`
- The numbers in `grid` add up to 9
