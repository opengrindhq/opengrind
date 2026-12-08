A square has corners at (0, 0) and (`side`, `side`), so its sides run along the axes.

You are given `points`, a list of distinct points written `[x, y]`. Every point lies on the boundary of the square.

Choose exactly `k` of the points. The distance between two points is the horizontal gap plus the vertical gap between them. The score of a choice is the smallest distance between any two of its chosen points.

Return the highest score you can get by choosing `k` points.

## Constraints

- `1 <= side <= 1000`

- `2 <= k <= points.length`
- Each point is `[x, y]` with `0 <= x <= side` and `0 <= y <= side`, and lies on an edge: `x = 0`, `x = side`, `y = 0` or `y = side`.
- All points are distinct.
