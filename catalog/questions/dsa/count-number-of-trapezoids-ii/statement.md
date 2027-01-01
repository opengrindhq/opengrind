You are given `points`, a list of distinct points on a flat plane. Point `i` is at (`points[i][0]`, `points[i][1]`).

Count the sets of four points that are the corners of a convex quadrilateral with at least one pair of parallel sides. A parallelogram also counts, once. No three of the four points may lie on one line.

Return how many such sets there are, or `0` if there are none.

<figure data-figure="question"></figure>

## Constraints

- `3 <= points.length <= 500`
- `points[i].length == 2`
- `-1000 <= points[i][0] <= 1000` and `-1000 <= points[i][1] <= 1000`
- All points are distinct.
