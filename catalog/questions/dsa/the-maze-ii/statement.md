A ball sits in a maze, a grid where each cell is empty (`0`) or a wall (`1`). Rows and columns are numbered from `0`, with row `0` at the top.

The ball can roll up, down, left or right. It keeps rolling until the next cell is a wall, and only then does it stop. From there it can roll in any of the four directions again.

You are given the maze, the ball's `start` cell and a `destination` cell, each cell as `[row, column]`. Return the shortest distance the ball can roll to stop exactly on the destination, or `-1` if it can't stop there. Rolling over the destination does not count.

The distance is the number of cells the ball moves over in all its rolls. The start is not counted, and the last cell is.

<figure data-figure="question"></figure>

## Constraints

- The maze has between `1` and `100` rows, and between `1` and `100` columns.
- Every cell on the border of the maze is a wall.
- The start and the destination are different empty cells.
