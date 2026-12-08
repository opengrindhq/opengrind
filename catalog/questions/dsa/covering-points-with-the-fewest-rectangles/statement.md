Each point is given as `[x, y]`. Every point must be covered by a rectangle. A rectangle here stands on the x-axis: its bottom edge lies on the axis, it spans from `x1` to `x2` along the axis, and it may be as tall as needed. A rectangle covers a point when the point lies inside it or on its border.

Every rectangle's width, `x2 - x1`, may be at most `w`. Points can be covered by more than one rectangle, and rectangles can overlap.

Return the fewest rectangles that cover all the points.

## Constraints

- `1 <= points.length <= 10^5`
- `points[i]` holds exactly two integers, `x` then `y`
- `0 <= x <= 10^9` and `0 <= y <= 10^9` for every point
- `0 <= w <= 10^9`
- No two points are the same.
