You are at a point on a flat grid, and each point is a pair of whole numbers `[x, y]`. Walking from one point to another costs the difference in `x` plus the difference in `y`, both counted as positive. For example, walking from `[2, 6]` to `[5, 1]` costs 3 + 5 = 8.

You want to get from `start` to `goal`. Some one-way shortcut roads can help. A shortcut `[x1, y1, x2, y2, cost]` takes you from `[x1, y1]` to `[x2, y2]` for `cost`, and never the other way.

You may walk between any points, and use any shortcut any number of times. A shortcut can cost more than walking, and you don't have to use one.

<figure data-figure="question"></figure>

Return the least total cost to get from `start` to `goal`. If they are the same point, the answer is 0.

## Constraints

- `start` and `goal` each hold exactly two numbers.
- `1 <= start[i], goal[i] <= 10^5`
- `1 <= shortcuts.length <= 200`
- Each shortcut holds exactly five numbers, `[x1, y1, x2, y2, cost]`.
- `1 <= x1, y1, x2, y2 <= 10^5`
- `1 <= cost <= 10^5`
