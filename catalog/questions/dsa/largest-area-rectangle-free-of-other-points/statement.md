You are given `points`, a list of distinct points on a plane, in any order. `points[i]` is `[x, y]`, and both are integers.

Find the rectangle, or box for short, with the largest area that meets all of these rules:

- Its four corners are four of the given points.
- Its sides run parallel to the axes, and its width and height are both above zero.
- No other given point lies inside it or on its edges.

Return its area, or `-1` if no box meets the rules.

The picture shows the points of the third example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= points.length <= 10`
- `points[i].length == 2`
- `0 <= points[i][0] <= 100` and `0 <= points[i][1] <= 100`
- All points are distinct.
