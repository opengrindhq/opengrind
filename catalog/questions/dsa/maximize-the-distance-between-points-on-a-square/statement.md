A square has its corners at (0, 0), (`side`, 0), (0, `side`) and (`side`, `side`). You are given `points`, a list of different points `[x, y]`. Every point lies on an edge of the square.

Choose exactly `k` of the points. The distance between two points is the horizontal gap plus the vertical gap between them. So (0, 3) and (7, 10) are 7 + 7 = 14 apart.

The score of a choice is the smallest distance between any two of its points. Return the highest score you can get.

<figure data-figure="question"></figure>

## Constraints

- `1 <= side <= 1000`
- `2 <= k <= points.length <= 12`
- Each point is `[x, y]` with `0 <= x <= side` and `0 <= y <= side`, and lies on an edge: `x = 0`, `x = side`, `y = 0` or `y = side`.
- All points are different.
