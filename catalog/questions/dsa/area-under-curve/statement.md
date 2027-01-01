The curve is drawn through a list of points, `(xs[0], ys[0])` up to `(xs[n - 1], ys[n - 1])`, taken in order. Each point is joined to the next by a straight edge that runs either horizontally or vertically. The curve starts at the first point and ends at the last one.

<figure data-figure="question"></figure>

Return the total area between the curve and the X-axis, the line `y = 0`. Vertical edges have no width, so they add no area.

## Constraints

- `2 <= n <= 100000`, where `n` is the number of points, and `xs` and `ys` both have length `n`
- `0 <= xs[i] <= 1000001`, and `xs` is sorted in non-decreasing order
- `0 <= ys[i] <= 10000`
- No two points are equal, and every edge is horizontal or vertical
- The answer can be larger than a 32-bit integer
