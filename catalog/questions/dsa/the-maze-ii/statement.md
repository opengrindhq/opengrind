A ball sits in a grid maze. Each cell is either empty (`0`) or a wall (`1`). Rows and columns are numbered from `0`, with row `0` at the top.

The ball moves by rolling up, down, left or right. Once it starts a roll it keeps going over empty cells until the next cell is a wall, and only then does it stop. From a stop it may choose any of the four directions again. It never stops on a cell it merely rolls over.

Each empty cell the ball rolls onto counts as one unit of distance. The distance of a roll is the number of cells it moves over, not counting the cell it starts from.

Given the maze, the ball's start cell and a destination cell, return the shortest total distance for the ball to come to rest exactly on the destination. Rolling over the destination on the way does not count as stopping there. If the ball cannot stop on the destination, return `-1`.

## Constraints

- The maze has between `1` and `100` rows, and between `1` and `100` columns.
- Every cell on the border of the maze is a wall.
- The start and the destination are different empty cells.
- The maze contains at least two empty cells.
