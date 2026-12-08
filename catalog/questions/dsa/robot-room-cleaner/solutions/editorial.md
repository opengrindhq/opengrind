## Walk every branch, and walk back out of it

The robot cannot see the room, so it has to discover it by walking. Keep a record of the cells already cleaned, measured from the start cell, so every cell is recorded once no matter how the robot reaches it.

From the current cell, try the four directions in turn. If the cell in a direction is unrecorded and the robot can move there, record it, clean it, and explore from it. When all four directions are used up, the cell is finished. Step back to the cell the robot came from by turning to face the reverse of the entry direction and moving once. The parent cell then goes on with its next direction.

The walk keeps an explicit stack of cells instead of recursing. A long corridor then cannot overflow the call stack.

Every open cell is entered once, and each entry is undone once, so the robot makes a few commands per cell. Time is O(m * n) and space is O(m * n) for the record of cells and the stack. Turning costs at most three commands each time the robot changes direction, so the total stays linear in the size of the room.

Walk through example-3. The start is the top-left open cell of an L. The robot tries up (a wall), then right, and cleans the cell to the right. From there it finds nothing new and steps back left. It then tries down, cleans the cell below, finds a dead end, and steps back up. Every open cell is cleaned, and the robot ends where it started.
