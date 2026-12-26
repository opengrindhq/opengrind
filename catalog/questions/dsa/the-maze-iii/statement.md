A ball sits in a maze, a grid where each cell is empty (`0`) or a wall (`1`). Rows and columns are numbered from `0`, with row `0` at the top. One empty cell has a hole in it.

The ball can roll up, down, left or right. It keeps rolling until the next cell is a wall, and only then does it stop. From there it can roll in any of the four directions again. If it rolls over the hole, it drops in, even in the middle of a roll.

A route is written as a string with one letter for each roll: `u` for up, `d` for down, `l` for left and `r` for right. Its distance is the number of cells the ball moves over, not the number of rolls. The start is not counted, and the hole is.

You are given the maze, the `ball` cell where it starts and the `hole` cell, each as `[row, column]`. Return the shortest route that drops the ball into the hole. If several are equally short, return the one that comes first in alphabetical order. If the ball can't reach the hole, return `impossible`.

<figure data-figure="question"></figure>

## Constraints

- The maze has at most `100` rows and `100` columns.
- Every cell on the border of the maze is a wall.
- The ball and the hole are on different empty cells.
