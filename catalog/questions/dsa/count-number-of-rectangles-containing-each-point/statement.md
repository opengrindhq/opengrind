Rectangles are given as pairs `[l, h]`. Rectangle `i` has one corner at the origin, `(0, 0)`, and its opposite corner at `(l, h)`: it is `l` wide and `h` tall.

A list of points is also given. Point `j` is `[x, y]`.

For each point, count how many rectangles contain it. A rectangle contains a point when `x` is at most its `l` and `y` is at most its `h`. A point that sits on a rectangle's edge counts as contained.

Return the counts in the same order as the points.

## Constraints

- `1 <= rectangles.length, points.length <= 5 * 10^4`
- `rectangles[i].length == 2` and `points[j].length == 2`
- `1 <= l, x <= 10^9`
- `1 <= h, y <= 100`
- All rectangles are different.
- All points are different.
