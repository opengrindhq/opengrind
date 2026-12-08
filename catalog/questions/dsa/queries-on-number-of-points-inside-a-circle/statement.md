You are given a list of points and a list of queries. Each point has a whole-number x and y. Each query describes a circle as [x, y, r]: the center's x and y, and the radius r.

For every query, count how many points lie inside its circle. A point that sits exactly on the edge counts as inside. A point that is listed more than once counts once for each copy.

Return one count for each query, in the same order as the queries.

## Constraints

- `1 <= points.length <= 500`
- points[i] has exactly two values: the x and y of the point.
- `0 <= x <= 500` and `0 <= y <= 500` for every point
- `1 <= queries.length <= 500`
- queries[j] has exactly three values: the center x, the center y, and the radius.
- `0 <= x <= 500` and `0 <= y <= 500` for every center
- `1 <= r <= 500`
- Points may share coordinates.
- All coordinates and radii are whole numbers.
