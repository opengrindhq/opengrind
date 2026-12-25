You are given a list of points on a flat plane. Each point is a pair `[x, y]` of integers, and no two points are the same.

<figure data-figure="question"></figure>

A boomerang is three different points `(i, j, k)` where `i` is the middle point. The straight-line distance from `i` to `j` must equal the distance from `i` to `k`.

The order matters: `(i, j, k)` and `(i, k, j)` are two different boomerangs.

Return the number of boomerangs. If there are none, return 0.

## Constraints

- `1 <= points.length <= 500`
- Each `points[i]` holds exactly two integers, `x` and `y`.
- `-10^4 <= x, y <= 10^4`
- All the points are different.
