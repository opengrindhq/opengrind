A robot stands on the origin, cell `(0, 0)`, of an endless grid. It faces north. North is +Y, east is +X, south is -Y and west is -X.

The robot carries out `commands` in order. Each command is one of these:

- `-2`: turn 90 degrees to the left.
- `-1`: turn 90 degrees to the right.
- a number `k` from 1 to 9: step forward `k` cells, one cell at a time.

Each pair `[x, y]` in `obstacles` is a cell that holds a wall. If the next step would enter a wall, the robot stays where it is and drops the rest of that move. It then goes on with the next command.

<figure data-figure="question"></figure>

The same wall may be listed twice. A wall may also be on the origin. The robot still starts there, but once it has left it can't come back in.

Return the largest squared distance from the origin, `x * x + y * y`, over every cell the robot stands on. The origin counts, so the answer is at least 0.

## Constraints

- `1 <= commands.length <= 10^4`
- each command is `-2`, `-1`, or an integer from `1` to `9`
- `0 <= obstacles.length <= 10^4`
- each wall is a pair `[x, y]` with `-3 * 10^4 <= x, y <= 3 * 10^4`
- the answer is less than `2^31`
