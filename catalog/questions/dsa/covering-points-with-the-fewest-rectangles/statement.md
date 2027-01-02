You are given `points`, where each point is `[x, y]`, and an integer `w`. Cover every point with rectangles that stand on the x-axis, and use as few rectangles as you can.

A rectangle's bottom edge lies on the x-axis, from `x1` to `x2`. Its width, `x2 - x1`, may be at most `w`, and it may be as tall as you like. When `w` is `0`, a rectangle is a vertical line.

A rectangle covers the points inside it and the points on its border. Rectangles may overlap, and a point may be covered more than once.

Return the smallest number of rectangles that covers all the points.

The picture below shows the points of the first example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= points.length <= 10^5`
- `points[i]` holds exactly two integers, `x` then `y`
- `0 <= x <= 10^9` and `0 <= y <= 10^9` for every point
- `0 <= w <= 10^9`
- No two points are the same, but several may share an `x`.
- The points come in any order.
