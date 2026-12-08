## Test each point against the first two

Two points always make a line. Call the first point `P0` and the second `P1`. The step from `P0` to `P1` is `(dx, dy)`.

A point `P = (x, y)` is on that line exactly when the step from `P0` to `P` runs along the same direction: `(x - x0, y - y0)` is a multiple of `(dx, dy)`, possibly a negative one. Checking that with division would need a slope, and a vertical line has no slope. So compare cross products instead:

`dx * (y - y0) == dy * (x - x0)`

If that holds for every later point, every point is on the line. If one fails, the answer is `false`.

Take `coordinates = [[0, 0], [3, 1], [6, 2], [6, 4]]`. The step to the second point is `dx = 3`, `dy = 1`.

- Point `(6, 2)`: `3 * 2 = 6` and `1 * 6 = 6`. They match, so it is on the line.
- Point `(6, 4)`: `3 * 4 = 12` and `1 * 6 = 6`. They differ, so the answer is `false`.

Each point is checked once with a fixed amount of work, so the time is O(n). Only the two steps are stored, so the space is O(1).
