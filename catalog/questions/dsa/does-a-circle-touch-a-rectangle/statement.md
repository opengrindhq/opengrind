A circle has a centre at `(x_center, y_center)` and a radius. A rectangle has its sides parallel to the axes. Its bottom-left corner is `(x1, y1)` and its top-right corner is `(x2, y2)`.

A point belongs to the circle when its distance from the centre is at most the radius. A point belongs to the rectangle when it lies inside it or on its edges.

Return `true` if the circle and the rectangle share at least one point, and `false` otherwise. A point that lies exactly on the circle's edge or on a rectangle edge counts as shared.

## Constraints

- `1 <= radius <= 2000`
- `-10^4 <= x_center, y_center <= 10^4`
- `-10^4 <= x1 < x2 <= 10^4`
- `-10^4 <= y1 < y2 <= 10^4`
