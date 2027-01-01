Rectangles are given as pairs `[l, h]`. Each one has its bottom-left corner at the origin, `(0, 0)`, and its top-right corner at `(l, h)`. So it is `l` long and `h` high.

You are also given a list of points, each as `[x, y]`.

For each point, count the rectangles that contain it. A rectangle contains a point when `x <= l` and `y <= h`, so a point on an edge or a corner counts.

Return the counts in the same order as the points. A point that no rectangle contains gets 0.

The picture below shows the last example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= rectangles.length, points.length <= 5 * 10^4`
- `rectangles[i].length == 2` and `points[j].length == 2`
- `1 <= l, x <= 10^9`
- `1 <= h, y <= 100`
- No two rectangles are the same, and no two points are the same.
