A ball sits in a grid maze. Each cell is either empty (`0`) or a wall (`1`). Rows and columns are numbered from `0`, with row `0` at the top. The maze also has one hole, on an empty cell.

The ball moves by rolling up, down, left or right. Once it starts a roll it keeps going over empty cells until the next cell is a wall, and only then does it stop. From a stop it may choose any of the four directions again. If a roll goes over the hole, the ball drops into it at that cell and the roll ends there.

The distance of a route is the number of empty cells the ball rolls onto along it, not counting its start cell. Each direction is written as one letter: `u` for up, `d` for down, `l` for left, `r` for right.

Given the maze, the ball's start cell and the hole's cell, return the string of directions for a route that drops the ball into the hole with the shortest distance. If several routes have that shortest distance, return the one whose string of letters comes first in alphabetical order. If the ball cannot drop into the hole, return `impossible`.

## Constraints

- The maze has between `1` and `100` rows, and between `1` and `100` columns.
- Every cell on the border of the maze is a wall.
- The ball and the hole are different empty cells.
- The maze contains at least two empty cells.
