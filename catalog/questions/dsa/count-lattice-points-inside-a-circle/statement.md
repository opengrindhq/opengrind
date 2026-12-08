You are given `circles`, where `circles[i] = [x, y, r]` describes a circle with its centre at the grid point `(x, y)` and radius `r`.

A lattice point is a point with whole-number coordinates. A point counts as inside a circle when it lies on the circle's edge or within it.

Return the number of lattice points that are inside at least one of the circles. Each point is counted once, however many circles contain it.

## Constraints

- `1 <= circles.length <= 200`
- `circles[i].length == 3`
- `1 <= x, y <= 100`
- `1 <= r <= min(x, y)`
