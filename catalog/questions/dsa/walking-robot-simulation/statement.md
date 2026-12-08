A robot stands at the origin of an endless grid and faces north, which is the +Y direction. It carries out a list of commands in order. Each command is one of these:

- `-2`: turn 90 degrees to the left.
- `-1`: turn 90 degrees to the right.
- a number `k` from 1 to 9: step forward `k` cells, one cell at a time.

Compass directions follow the usual map: north is +Y, east is +X, south is -Y and west is -X.

Some cells hold walls. If the robot's next step would enter a wall cell, it stays where it is, drops the rest of that move, and carries on with the next command, which starts from the cell it stopped in. A wall may sit on the origin. That wall does nothing until the robot has left the origin, and after that it blocks any return to the origin. Walls may be listed more than once.

Return the largest squared distance from the origin, `x * x + y * y`, that the robot occupies at any moment during its walk. The origin itself counts, so the answer is never negative.

## Constraints

- `1 <= commands.length <= 10^4`
- each command is `-2`, `-1`, or an integer from `1` to `9`
- `0 <= obstacles.length <= 10^4`
- each wall is a pair `[x, y]` with `-3 * 10^4 <= x, y <= 3 * 10^4`
- the answer is less than `2^31`
