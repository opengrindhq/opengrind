A robot sits on an open cell of a room. The room is a grid, and each cell is either open or a wall. You cannot see the room, and you do not know where the robot stands. Rows count from the top and columns from the left. The outer edge of the room is all walls, and every open cell can be reached from the robot's start.

The robot takes four commands and nothing else:

- `move()` steps forward into the cell it faces. It returns true when that cell was open and the robot moved. It returns false and stays put when the cell is a wall.
- `turnLeft()` turns the robot 90 degrees to the left.
- `turnRight()` turns the robot 90 degrees to the right.
- `clean()` cleans the cell the robot stands on.

The robot starts facing up, toward row 0. Write a function that makes the robot clean every open cell it can reach, using only these four commands. The function returns nothing. The checker looks at which cells were cleaned.

## Constraints

- The room has at most 100 rows and at most 200 columns.
- Each cell is open or a wall.
- The outer edge of the room is all walls.
- The robot starts on an open cell.
- Every open cell is reachable from the robot's start.
- The robot may receive at most 1,000,000 commands in total.
