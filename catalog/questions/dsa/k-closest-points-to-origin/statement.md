You are given a list of points on a flat plane. Each point is a pair `[x, y]`. Return the `k` points that are nearest to the origin `(0, 0)`.

Distance is the straight-line distance. Squared distances `x² + y²` order the points in the same way, so you may compare those instead.

A point that appears more than once in the list counts as separate points. You may return the points in any order. If several points sit at the same distance and only some of them fit, any of the tied points may be chosen.

## Constraints

- `1 <= k <= points.length <= 10^4`
- `-10^4 <= x, y <= 10^4`
