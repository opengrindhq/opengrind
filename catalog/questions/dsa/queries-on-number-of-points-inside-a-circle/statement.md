You are given a list of points and a list of circles. Each point is `[x, y]`. Each entry of `queries` is a circle `[x, y, r]`: its center is at `(x, y)` and its radius is `r`.

For each circle, count the points that lie inside it. A point exactly on the edge counts as inside.

Circles may overlap, and a point counts for every circle it is in. If a point is listed more than once, each copy counts.

Return the counts in the order of `queries`.

<figure data-figure="question"></figure>

## Constraints

- `1 <= points.length <= 500`
- `1 <= queries.length <= 500`
- `0 <= x, y <= 500` for every point and every center
- `1 <= r <= 500`
- All values are integers.
