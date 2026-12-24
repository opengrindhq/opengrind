A robot sits on an open cell of a room. The room is a grid, and each cell is either open or a wall. You cannot see the room, and you do not know where in it the robot stands.

<figure data-figure="question"></figure>

The robot takes four commands and nothing else:

- `move()` steps forward into the cell the robot faces. It returns true when that cell is open and the robot moved. It returns false when the cell is a wall, and the robot stays put.
- `turnLeft()` turns the robot 90 degrees to the left.
- `turnRight()` turns the robot 90 degrees to the right.
- `clean()` cleans the cell the robot stands on.

The robot starts facing up, toward the first row. Write a function that makes the robot clean every open cell, using only these commands. It returns nothing: the checker looks at which cells were cleaned.

A test shows `true` when every open cell was cleaned. The robot may visit or clean a cell more than once, and it may stop anywhere.

In an example, `grid` holds 1 for an open cell and 0 for a wall. `row` and `col`, counted from 0, say where the robot starts. Your function gets only the robot, never these values.

## Constraints

- The room has at most 100 rows and at most 200 columns.
- The outer edge of the room is all walls.
- The robot starts on an open cell.
- Every open cell can be reached from the start by moving up, down, left and right.
- The robot may receive at most 1,000,000 commands in total.
