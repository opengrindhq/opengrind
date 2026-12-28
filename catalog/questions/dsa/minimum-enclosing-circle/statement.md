You are given `N` points on a plane. Find the smallest circle that holds all of them. A point on the edge of the circle counts as held.

Point `i` is at (`xs[i]`, `ys[i]`). The same point may appear more than once.

<figure data-figure="question"></figure>

Return a list of three numbers `[cx, cy, r]`: the x and the y of the circle's centre, and its radius. If all the points are in one place, the radius is 0.

An answer counts as correct when its circle holds every point and its radius is the smallest possible, both within a relative tolerance of `10^-5`.

## Constraints

- `1 <= xs.length <= 100000`
- `ys.length` equals `xs.length`
- `-10000 <= xs[i] <= 10000` and `-10000 <= ys[i] <= 10000`
- Every coordinate is an integer.
