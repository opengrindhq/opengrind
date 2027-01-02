You are given a circle and a rectangle on a plane. The circle has its centre at `(x_center, y_center)` and the given `radius`. The rectangle's sides are parallel to the axes. Its bottom-left corner is `(x1, y1)` and its top-right corner is `(x2, y2)`.

Both shapes are filled in: each one includes its inside and its edge.

<figure data-figure="question"></figure>

Return `true` if the circle and the rectangle share at least one point, and `false` otherwise. Just touching at one point counts.

## Constraints

- `1 <= radius <= 2000`
- `-10^4 <= x_center, y_center <= 10^4`
- `-10^4 <= x1 < x2 <= 10^4`
- `-10^4 <= y1 < y2 <= 10^4`
- All seven values are integers.
