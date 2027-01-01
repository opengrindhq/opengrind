You are given a list `circles`. Each entry `[x, y, r]` is a circle with its centre at `(x, y)` and radius `r`.

A lattice point is a point whose two coordinates are both integers. It is inside a circle when it lies within the circle or exactly on its edge.

<figure data-figure="question"></figure>

Return the number of lattice points inside at least one circle. Count each point once, however many circles hold it. The same circle may appear more than once.

## Constraints

- `1 <= circles.length <= 200`
- `circles[i].length == 3`
- `1 <= x, y <= 100`
- `1 <= r <= min(x, y)`
