You are given a list of points on a flat plane. Each point is a pair `[x, y]` of integers, which may be negative. Return the `k` points nearest to the origin, `(0, 0)`.

<figure data-figure="question"></figure>

Distance is measured in a straight line. The squared distance `x² + y²` puts the points in the same order, so you may compare that instead.

- You may return the points in any order.
- A point may appear more than once. Each copy counts as its own point.
- If points tie at the same distance and only some of them fit, any of the tied points may be chosen.

## Constraints

- `1 <= k <= points.length <= 10^4`
- `-10^4 <= x, y <= 10^4`
