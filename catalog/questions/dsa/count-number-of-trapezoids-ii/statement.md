You are given `points`, a list of distinct points on a flat plane. Point `i` is at (`points[i][0]`, `points[i][1]`).

Choose any four of the points. Count the choices that form a convex quadrilateral with at least one pair of parallel sides. A parallelogram also counts. No three of the four chosen points may lie on one line.

Return the number of such choices.

## Constraints

- `3 <= points.length <= 500`
- `points[i].length == 2`
- `-1000 <= points[i][0] <= 1000` and `-1000 <= points[i][1] <= 1000`
- All points are distinct.
