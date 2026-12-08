A grid has `width` columns and `height` rows of cells. The bottom-left cell is `(0, 0)` and the top-right cell is `(width - 1, height - 1)`. The four directions are North, East, South and West, and a robot starts at `(0, 0)` facing East.

A robot is told how many steps to take. For each step it looks at the cell straight ahead of it. If that cell is inside the grid, the robot moves into it. If that cell is outside the grid, the robot turns 90 degrees counterclockwise, from East to North, North to West, West to South, or South to East, and then tries the step again.

Robots only turn when a step is blocked. So if a walk ends on the edge of the grid, the robot still faces the way it last moved until another step is blocked.

Build a `Robot` class with these operations:

- `Robot(width, height)` creates a robot on a grid of that size. The robot starts at `(0, 0)`, facing East.
- `step(num)` makes the robot take `num` steps, as described above.
- `get_pos()` returns the robot's current cell as `[x, y]`.
- `get_dir()` returns the direction the robot now faces: "North", "East", "South" or "West".

## Constraints

- `2 <= width, height <= 100`
- `1 <= num <= 10^5`
- At most `10^4` calls in total are made to `step`, `get_pos` and `get_dir`.
