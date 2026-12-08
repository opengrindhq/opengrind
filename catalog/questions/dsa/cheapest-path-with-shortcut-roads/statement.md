Your position is a point on a flat grid. Each point is a pair of whole numbers `[x, y]`. Walking from one point to another costs the difference in `x` plus the difference in `y`, each taken as a size. For example, walking from `[2, 6]` to `[5, 1]` costs 8.

You start at `start` and want to reach `goal`. Some one-way shortcut roads are also available. A shortcut is written `[x1, y1, x2, y2, cost]`. It lets you go from the point `[x1, y1]` to the point `[x2, y2]` for `cost`. Shortcuts run one way only. You may use any shortcut as many times as you like, and you may walk between points as much as you like.

Return the least total cost to get from `start` to `goal`.

## Constraints

- `start` and `goal` each hold exactly two numbers.
- `1 <= start[i], goal[i] <= 10^5`
- `1 <= shortcuts.length <= 200`
- Each shortcut holds exactly five numbers, `[x1, y1, x2, y2, cost]`.
- `1 <= x1, y1, x2, y2 <= 10^5`
- `1 <= cost <= 10^5`
