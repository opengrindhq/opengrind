A grid has `width` columns and `height` rows of cells. The bottom-left cell is `(0, 0)` and the top-right cell is `(width - 1, height - 1)`. A robot starts on `(0, 0)`, facing East.

The robot is told how many steps to take. For each step, it looks at the cell straight ahead:

- If that cell is inside the grid, the robot moves into it.
- If that cell is outside the grid, the step is blocked. The robot turns 90 degrees counterclockwise and then takes the same step in the new direction.

Counterclockwise means East to North, North to West, West to South, and South to East.

The robot turns only when a step is blocked. If its last step ends on a corner, it still faces the way it was moving. It turns there only when it is told to take another step.

<figure data-figure="question"></figure>

Build a `Robot` class with these operations:

- `Robot(width, height)` creates a robot on a grid of that size.
- `step(num)` makes the robot take `num` steps.
- `get_pos()` returns the robot's current cell as `[x, y]`.
- `get_dir()` returns the direction the robot now faces: `"North"`, `"East"`, `"South"` or `"West"`.

## Constraints

- `2 <= width, height <= 100`
- `1 <= num <= 10^5`
- At most `10^4` calls in total are made to `step`, `get_pos` and `get_dir`.
